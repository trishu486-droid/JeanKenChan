using System;
using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Daily
{
    /// <summary>
    /// 知り合った子の好感度（日常の画面の「好感度」。2026-12-07）。ステータスと同じく日常の画面に重ねる、見るだけの画面。
    /// 明るい板に、子ごとの札（丸く切り抜いた笑顔・名前・ハート10個・「52 / 100」・今デートに誘えるなら「デートに誘える」）を横に並べる。
    /// 並びは characters.json の順。まだ知り合っていない子（メーターが開いていない子）は出さない。
    /// とじる：Esc・Backspace・Enter・Space・←、右クリック、外を押す、「とじる」。
    /// </summary>
    public sealed class AffectionPanel
    {
        private const float Slant = 0.2126f; // tan(12°)

        /// <summary>札をいちばん広くしたときの幅と、札のあいだ（並べる幅はステータスの板の中と同じ 1640）。</summary>
        private const float RowWidth = 1640f;
        private const float MaxCardWidth = 380f;
        private const float CardGap = 30f;

        /// <summary>丸い顔の窓の大きさ。</summary>
        private const float FaceMax = 250f;

        /// <summary>
        /// 立ち絵の中で顔のあたりを切り出す正方形（立ち絵の幅・高さに対する割合。元の絵 1696×2528 の x 498・y 60・一辺 700）。
        /// 取り込みで絵が縮む（2048 まで）ので、ピクセルではなく割合で持つ。
        /// </summary>
        private const float FaceLeft = 498f / 1696f;
        private const float FaceTop = 60f / 2528f;
        private const float FaceSide = 700f / 1696f;

        private static readonly Color Ink = new Color32(21, 20, 27, 255);
        private static readonly Color Pink = new Color32(255, 92, 150, 255);
        private static readonly Color PanelFill = new Color32(255, 249, 240, 255);
        private static readonly Color CardFill = Color.white;
        private static readonly Color Shadow = new Color(0, 0, 0, 0.35f);

        private readonly VisualElement _root;
        private readonly VisualElement _cards;
        private readonly Label _empty;

        private Action _onClosed;

        public AffectionPanel()
        {
            _root = new VisualElement();
            _root.AddToClassList("dl-af");
            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 1 || evt.target == _root)
                {
                    Close();
                    evt.StopPropagation();
                }
            });

            var panel = new JkShape
            {
                Slant = 0.04f,
                FillA = PanelFill,
                FillB = PanelFill,
                Border = Ink,
                BorderWidth = 6,
                ShadowOffset = new Vector2(14, 14),
                ShadowColor = Shadow,
            };
            panel.AddToClassList("dl-af-panel");
            _root.Add(panel);

            var title = new JkShape
            {
                Slant = Slant,
                FillA = Pink,
                FillB = Pink,
                Border = Ink,
                BorderWidth = 4,
                ShadowOffset = new Vector2(6, 6),
                ShadowColor = Ink,
                pickingMode = PickingMode.Ignore,
            };
            title.AddToClassList("dl-af-title");
            title.Add(MakeLabel("好感度", "dl-af-title-text", "f-head"));
            panel.Add(title);

            _cards = new VisualElement { pickingMode = PickingMode.Ignore };
            _cards.AddToClassList("dl-af-cards");
            panel.Add(_cards);

            _empty = MakeLabel("まだ、好感度が分かる相手はいない。", "dl-af-empty", "f-bold");
            panel.Add(_empty);

            var close = new Button(Close);
            close.AddToClassList("dl-af-close");
            close.Add(MakeLabel("とじる", "dl-af-close-text", "f-head"));
            panel.Add(close);

            SetVisible(false);
        }

        /// <summary>日常の画面に重ねる要素。</summary>
        public VisualElement Root => _root;

        public bool IsShown { get; private set; }

        /// <summary>開く。開くたびに今の好感度で作り直す。</summary>
        public void Show(GameSession session, ArtLibrary art, Action onClosed)
        {
            if (session == null)
            {
                throw new ArgumentNullException(nameof(session));
            }

            _onClosed = onClosed;
            var progress = session.Progress;
            var max = progress.Calendar.Rules.AffectionMax;
            var invitable = new HashSet<string>(session.AvailableDates().Select(d => d.Heroine), StringComparer.Ordinal);

            var order = session.Database.CharacterList.Select(c => c.Id).ToList();
            var ids = progress.KnownHeroines()
                .OrderBy(id => order.IndexOf(id) < 0 ? int.MaxValue : order.IndexOf(id))
                .ThenBy(id => id, StringComparer.Ordinal)
                .ToList();

            _cards.Clear();
            var cardWidth = ids.Count > 0 ? Mathf.Min(MaxCardWidth, (RowWidth - (ids.Count - 1) * CardGap) / ids.Count) : MaxCardWidth;
            for (var i = 0; i < ids.Count; i++)
            {
                var id = ids[i];
                var card = Card(session.Database.SpeakerName(id) ?? id, progress.AffectionOf(id), max, invitable.Contains(id),
                    art != null ? art.Character(id, "smile") : null, cardWidth);
                if (i < ids.Count - 1)
                {
                    card.style.marginRight = CardGap;
                }

                _cards.Add(card);
            }

            _empty.style.display = ids.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            IsShown = true;
            SetVisible(true);
            SePlayer.Play(SeIds.Cursor);
        }

        public void Close()
        {
            if (!IsShown)
            {
                return;
            }

            IsShown = false;
            SetVisible(false);
            var onClosed = _onClosed;
            _onClosed = null;
            SePlayer.Play(SeIds.Cursor);
            onClosed?.Invoke();
        }

        /// <summary>キー操作（日常の画面の Update から、開いているあいだだけ呼ぶ）。</summary>
        public void HandleKeys(Keyboard keyboard)
        {
            if (!IsShown || keyboard == null)
            {
                return;
            }

            if (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame ||
                keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                keyboard.spaceKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
            {
                Close();
            }
        }

        /// <summary>開発ビルドの自動撮影用（esc / enter / left でとじる）。</summary>
        public void DevKey(string key)
        {
            if (IsShown && (key == "esc" || key == "enter" || key == "left"))
            {
                Close();
            }
        }

        private static VisualElement Card(string name, int value, int max, bool invitable, Texture2D portrait, float width)
        {
            var card = new JkShape
            {
                Slant = 0.03f,
                FillA = CardFill,
                FillB = CardFill,
                Border = Ink,
                BorderWidth = 4,
                ShadowOffset = new Vector2(8, 8),
                ShadowColor = Shadow,
                pickingMode = PickingMode.Ignore,
            };
            card.AddToClassList("dl-af-card");
            card.style.width = width;

            // 丸い顔の窓。立ち絵の顔のあたりを、窓いっぱいに広げて出す
            var face = Mathf.Min(FaceMax, width - 90f);
            var window = new VisualElement { pickingMode = PickingMode.Ignore };
            window.AddToClassList("dl-af-face");
            window.style.width = face;
            window.style.height = face;
            if (portrait != null)
            {
                var scale = face / (FaceSide * portrait.width);
                var image = new VisualElement { pickingMode = PickingMode.Ignore };
                image.AddToClassList("dl-af-face-image");
                image.style.backgroundImage = new StyleBackground(portrait);
                image.style.width = portrait.width * scale;
                image.style.height = portrait.height * scale;
                image.style.left = -FaceLeft * portrait.width * scale;
                image.style.top = -FaceTop * portrait.height * scale;
                window.Add(image);
            }

            card.Add(window);
            card.Add(MakeLabel(name, "dl-af-name", "f-head"));

            var heartSize = Mathf.Min(30f, (width - 50f) / 10f);
            card.Add(new HeartMeter(value, max, heartSize));
            card.Add(MakeLabel(value + " / " + max, "dl-af-value", "f-bold"));
            if (invitable)
            {
                card.Add(MakeLabel("デートに誘える", "dl-af-note", "f-bold"));
            }

            return card;
        }

        private void SetVisible(bool visible)
        {
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static Label MakeLabel(string text, params string[] classes)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            foreach (var name in classes)
            {
                label.AddToClassList(name);
            }

            return label;
        }

        /// <summary>ハート10個のメーター。好感度 10 ごとに1つピンクになる（四捨五入）。字のハートはフォントに無いので線で描く。</summary>
        private sealed class HeartMeter : VisualElement
        {
            private static readonly Color Empty = new Color32(244, 220, 230, 255);

            private readonly int _filled;
            private readonly float _size;

            public HeartMeter(int value, int max, float size)
            {
                pickingMode = PickingMode.Ignore;
                _filled = max > 0 ? Mathf.Clamp(Mathf.RoundToInt(value * 10f / max), 0, 10) : 0;
                _size = size;
                AddToClassList("dl-af-hearts");
                style.width = size * 10;
                style.height = size;
                generateVisualContent += Draw;
            }

            private void Draw(MeshGenerationContext context)
            {
                var painter = context.painter2D;
                painter.lineWidth = Mathf.Max(1.5f, _size * 0.08f);
                painter.strokeColor = Ink;
                painter.lineJoin = LineJoin.Round;
                for (var i = 0; i < 10; i++)
                {
                    var x = i * _size + _size * 0.08f;
                    var w = _size * 0.84f;
                    var y = _size * 0.1f;
                    var h = _size * 0.8f;
                    Vector2 P(float u, float v) => new Vector2(x + u * w, y + v * h);

                    painter.BeginPath();
                    painter.MoveTo(P(0.5f, 0.95f));
                    painter.BezierCurveTo(P(0.12f, 0.68f), P(0f, 0.45f), P(0.02f, 0.28f));
                    painter.BezierCurveTo(P(0.05f, 0.06f), P(0.36f, -0.02f), P(0.5f, 0.2f));
                    painter.BezierCurveTo(P(0.64f, -0.02f), P(0.95f, 0.06f), P(0.98f, 0.28f));
                    painter.BezierCurveTo(P(1f, 0.45f), P(0.88f, 0.68f), P(0.5f, 0.95f));
                    painter.ClosePath();
                    painter.fillColor = i < _filled ? Pink : Empty;
                    painter.Fill();
                    painter.Stroke();
                }
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// レベルアップの演出（decisions.md「レベルアップの演出」。見本は handoff.md の 23 のリンク）。
    /// ひとつの行動で上がった手をまとめて、1回だけ出す（何本の手が上がっても1回）。
    ///   1. 今の画面を少し暗くし、一瞬白く光る
    ///   2. 黄色い光の矢印が5本、左下から右上へ伸びる
    ///   3. 真ん中下に主人公のちびと、うしろに金色の後光
    ///   4. 金色の「レベルアップ！」が大きく出て縮んで止まり、光が左から右へ走る
    ///   5. その下に、上がった手ごとの札「グー　Lv 4 → 5」（→ の先の数字だけ少し遅れてポンと出る）
    ///   6. 3秒ごろから全部すっと消える（全体で約3.6秒）
    /// 決定キー・クリックで飛ばせる（出はじめの0.15秒は受けつけない）。音は se_level_up を始まりに1回。
    /// 攻撃力・最大HPなどの細かい数字は出さない（ステータス画面で見る）。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        private const float LevelUpSeconds = 3.6f;
        private const float ScreenWidth = 1920f;
        private const float ScreenHeight = 1080f;

        /// <summary>「レベルアップ！」の箱の左右の余白（USS の .dlg-lv-title-box と同じ）。</summary>
        private const float TitlePadding = 30f;

        /// <summary>字の上を走る光の幅。</summary>
        private const float ShineWidth = 110f;

        /// <summary>矢印（左の x の割合、上の y の割合、長さ＝画面の幅の割合）。見本と同じ5本。</summary>
        private static readonly Vector3[] LevelUpArrows =
        {
            new Vector3(0.02f, 1.12f, 0.70f),
            new Vector3(0.16f, 1.06f, 0.62f),
            new Vector3(0.34f, 1.12f, 0.54f),
            new Vector3(0.54f, 1.08f, 0.44f),
            new Vector3(0.72f, 1.12f, 0.34f),
        };

        private static readonly Color LevelUpGold = Rgba(255, 211, 77);
        private static readonly Color LevelUpBadgeFill = Rgba(22, 22, 29);

        private VisualElement _levelUpLayer;

        /// <summary>会話の欄の後ろに置く層（暗幕・後光・黄色い矢印）。矢印が会話の欄の上に出ないように分ける（2026-12-08・本人）。</summary>
        private VisualElement _levelUpBack;
        private VisualElement _levelUpDim;
        private VisualElement _levelUpFlash;
        private VisualElement _levelUpAura;
        private VisualElement _levelUpChibi;
        private LevelUpArrow[] _levelUpArrows;
        private VisualElement _levelUpTitle;
        private VisualElement _levelUpTitleBox;
        private VisualElement _levelUpShine;
        private Label _levelUpShineText;
        private VisualElement _levelUpBadges;
        private readonly List<VisualElement> _levelUpBadgeList = new List<VisualElement>();
        private readonly List<VisualElement> _levelUpNumbers = new List<VisualElement>();

        /// <summary>会話の選択肢でもらった経験値で上がった手（DayLoop が行動の終わりに取り出して、演出にまとめる）。</summary>
        private readonly List<HandLevelUp> _choiceLevelUps = new List<HandLevelUp>();

        /// <summary>会話の選択肢で上がった手を取り出す（取り出したら空になる）。</summary>
        public List<HandLevelUp> TakeChoiceLevelUps()
        {
            var list = new List<HandLevelUp>(_choiceLevelUps);
            _choiceLevelUps.Clear();
            return list;
        }

        /// <summary>手の色（札のふちと数字）。グー赤・チョキ黄・パー青。</summary>
        private static Color LevelUpHandColor(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return Rgba(229, 72, 77);
                case Hand.Choki:
                    return Rgba(245, 197, 24);
                default:
                    return Rgba(59, 130, 246);
            }
        }

        /// <summary>レベルアップの演出を流す。ups が空なら何もしない。</summary>
        public IEnumerator PlayLevelUp(IReadOnlyList<HandLevelUp> ups)
        {
            if (ups == null || ups.Count == 0)
            {
                yield break;
            }

            Bind();
            BuildLevelUpParts();
            SetLevelUpBadges(ups);
            SetVisible(_nextIndicator, false);
            _levelUpLayer.BringToFront();
            _levelUpBack.PlaceBehind(_window);
            SetVisible(_levelUpBack, true);
            SetVisible(_levelUpLayer, true);
            SePlayer.Play(SeIds.LevelUp);

            var skip = false;
            _onSystemMessageClicked = () => skip = true;
            for (var t = 0f; t < LevelUpSeconds && !skip; t += Time.unscaledDeltaTime)
            {
                ShowLevelUpAt(t);
                yield return null;

                // 押したのが前の画面のクリックの続きでないように、出はじめは飛ばさない
                if (t < 0.15f)
                {
                    skip = false;
                }
            }

            _onSystemMessageClicked = null;
            SetVisible(_levelUpLayer, false);
            SetVisible(_levelUpBack, false);
        }

        // ---- 1コマ分 ----

        private void ShowLevelUpAt(float t)
        {
            var p = t / LevelUpSeconds;

            // 暗さ（0.2秒で暗くなり、最後の0.6秒で戻る）
            _levelUpDim.style.opacity = Mathf.Clamp01(t / 0.2f) * (1f - Smooth(Mathf.InverseLerp(3.0f, 3.6f, t)));

            // 白い光（0.7 → 0 を 0.43秒で）
            _levelUpFlash.style.opacity = Mathf.Lerp(0.7f, 0f, Mathf.Clamp01(p / 0.12f));

            // 矢印（0.07秒ずつずらして 0.58秒で伸びる。80% から消える）
            for (var i = 0; i < _levelUpArrows.Length; i++)
            {
                var local = Mathf.Max(0f, t - i * 0.07f) / LevelUpSeconds;
                var arrow = _levelUpArrows[i];
                arrow.Progress = EaseOutCubic(Mathf.Clamp01(local / 0.16f));
                var alpha = local <= 0f ? 0f
                    : local < 0.02f ? Mathf.Lerp(0f, 0.9f, local / 0.02f)
                    : local < 0.8f ? Mathf.Lerp(0.9f, 0.8f, (local - 0.02f) / 0.78f)
                    : Mathf.Lerp(0.8f, 0f, (local - 0.8f) / 0.2f);
                arrow.style.opacity = alpha;
                arrow.MarkDirtyRepaint();
            }

            // 後光（14% で広がりきる）
            float auraOpacity;
            float auraScale;
            if (p < 0.14f)
            {
                var k = p / 0.14f;
                auraOpacity = k;
                auraScale = Mathf.Lerp(0.2f, 1f, EaseOutCubic(k));
            }
            else if (p < 0.8f)
            {
                var k = (p - 0.14f) / 0.66f;
                auraOpacity = Mathf.Lerp(1f, 0.8f, k);
                auraScale = Mathf.Lerp(1f, 1.05f, k);
            }
            else
            {
                var k = (p - 0.8f) / 0.2f;
                auraOpacity = Mathf.Lerp(0.8f, 0f, k);
                auraScale = Mathf.Lerp(1.05f, 1.2f, k);
            }

            _levelUpAura.style.opacity = auraOpacity;
            _levelUpAura.style.scale = new Scale(new Vector3(auraScale, auraScale, 1f));
            _levelUpChibi.style.opacity = Mathf.Clamp01(p / 0.1f) * (1f - Mathf.Clamp01((p - 0.82f) / 0.18f));

            // 「レベルアップ！」（1.8倍から縮んで 0.94 → 1 で止まる）
            float titleOpacity;
            float titleScale;
            if (p < 0.1f)
            {
                var k = p / 0.1f;
                titleOpacity = k;
                titleScale = Mathf.Lerp(1.8f, 0.94f, EaseOutCubic(k));
            }
            else if (p < 0.16f)
            {
                titleOpacity = 1f;
                titleScale = Mathf.Lerp(0.94f, 1f, (p - 0.1f) / 0.06f);
            }
            else if (p < 0.82f)
            {
                titleOpacity = 1f;
                titleScale = 1f;
            }
            else
            {
                var k = (p - 0.82f) / 0.18f;
                titleOpacity = 1f - k;
                titleScale = Mathf.Lerp(1f, 1.04f, k);
            }

            _levelUpTitle.style.opacity = titleOpacity;
            _levelUpTitle.style.scale = new Scale(new Vector3(titleScale, titleScale, 1f));

            // 光が左から右へ走る（18% → 36%）。細い窓の中に白い字を重ねて、字の上だけ光らせる
            var shine = Mathf.Clamp01((p - 0.18f) / 0.18f);
            var boxWidth = float.IsNaN(_levelUpTitleBox.layout.width) ? 0f : _levelUpTitleBox.layout.width;
            var x = Mathf.Lerp(-ShineWidth, boxWidth, shine);
            _levelUpShine.style.left = x;
            _levelUpShineText.style.left = TitlePadding - x;
            _levelUpShine.style.display = shine > 0f && shine < 1f ? DisplayStyle.Flex : DisplayStyle.None;

            // 札（0.12秒ずつずらして、16% からポンと出る）と、→ の先の数字（1.05秒＋0.12秒×順番）
            for (var i = 0; i < _levelUpBadgeList.Count; i++)
            {
                var local = Mathf.Max(0f, t - i * 0.12f) / LevelUpSeconds;
                float opacity;
                float scale;
                if (local < 0.16f)
                {
                    opacity = 0f;
                    scale = 0.3f;
                }
                else if (local < 0.22f)
                {
                    var k = (local - 0.16f) / 0.06f;
                    opacity = k;
                    scale = Mathf.Lerp(0.3f, 1.12f, k);
                }
                else if (local < 0.26f)
                {
                    opacity = 1f;
                    scale = Mathf.Lerp(1.12f, 1f, (local - 0.22f) / 0.04f);
                }
                else if (local < 0.82f)
                {
                    opacity = 1f;
                    scale = 1f;
                }
                else
                {
                    opacity = 1f - (local - 0.82f) / 0.18f;
                    scale = 1f;
                }

                var badge = _levelUpBadgeList[i];
                badge.style.opacity = opacity;
                badge.style.scale = new Scale(new Vector3(scale, scale, 1f));

                var n = Mathf.Clamp01((t - (1.05f + i * 0.12f)) / 0.4f);
                var number = _levelUpNumbers[i];
                number.style.opacity = n;
                var numberScale = Mathf.LerpUnclamped(2.2f, 1f, EaseOutBack(n));
                number.style.scale = new Scale(new Vector3(numberScale, numberScale, 1f));
            }
        }

        private static float EaseOutCubic(float x) => 1f - Mathf.Pow(1f - x, 3f);

        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }

        private static float Smooth(float x) => x * x * (3f - 2f * x);

        // ---- 部品 ----

        private void SetLevelUpBadges(IReadOnlyList<HandLevelUp> ups)
        {
            _levelUpBadges.Clear();
            _levelUpBadgeList.Clear();
            _levelUpNumbers.Clear();
            foreach (var up in ups)
            {
                var color = LevelUpHandColor(up.Hand);
                var badge = new VisualElement { pickingMode = PickingMode.Ignore };
                badge.AddToClassList("dlg-lv-badge");
                badge.style.borderTopColor = color;
                badge.style.borderRightColor = color;
                badge.style.borderBottomColor = color;
                badge.style.borderLeftColor = color;

                var name = MakeLevelUpLabel(ArtsText.HandLabel(up.Hand), "dlg-lv-hand");
                name.style.backgroundColor = color;
                badge.Add(name);
                badge.Add(MakeLevelUpLabel("Lv " + up.FromLevel, "dlg-lv-from"));
                badge.Add(MakeLevelUpLabel("→", "dlg-lv-arrow"));
                var number = MakeLevelUpLabel(up.ToLevel.ToString(), "dlg-lv-to");
                number.style.color = color;
                badge.Add(number);

                _levelUpBadges.Add(badge);
                _levelUpBadgeList.Add(badge);
                _levelUpNumbers.Add(number);
            }
        }

        private void BuildLevelUpParts()
        {
            if (_levelUpLayer != null)
            {
                return;
            }

            _levelUpLayer = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpLayer.AddToClassList("dlg-lv");

            // 会話の欄の後ろ：暗幕・後光・黄色い矢印。前：ちび・「レベルアップ！」・手の札・白い光
            _levelUpBack = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpBack.AddToClassList("dlg-lv");

            _levelUpDim = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpDim.AddToClassList("dlg-lv-dim");
            _levelUpBack.Add(_levelUpDim);

            // 後光（まるいぼかしの絵をその場で作る）
            _levelUpAura = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpAura.AddToClassList("dlg-lv-aura");
            _levelUpAura.style.backgroundImage = new StyleBackground(MakeAuraTexture());
            _levelUpBack.Add(_levelUpAura);

            _levelUpChibi = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpChibi.AddToClassList("dlg-lv-chibi");
            var chibi = _art != null ? _art.CharacterExact(DialogueStage.PlayerId, GymTrainingLook.FallbackChibi) : null;
            if (chibi != null)
            {
                _levelUpChibi.style.backgroundImage = new StyleBackground(chibi);
            }

            _levelUpLayer.Add(_levelUpChibi);

            // 黄色い光の矢印（左下から右上へ。約48度）
            _levelUpArrows = new LevelUpArrow[LevelUpArrows.Length];
            for (var i = 0; i < LevelUpArrows.Length; i++)
            {
                var spec = LevelUpArrows[i];
                var arrow = new LevelUpArrow { pickingMode = PickingMode.Ignore, Color = LevelUpGold };
                arrow.AddToClassList("dlg-lv-arrow-band");
                arrow.style.left = spec.x * ScreenWidth;
                arrow.style.top = spec.y * ScreenHeight - LevelUpArrow.Thickness / 2f;
                arrow.style.width = spec.z * ScreenWidth;
                _levelUpArrows[i] = arrow;
                _levelUpBack.Add(arrow);
            }

            // 「レベルアップ！」：金の字。上の半分だけ白っぽい字を重ねて、上が明るいグラデーションに見せる
            _levelUpTitle = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpTitle.AddToClassList("dlg-lv-title");
            var titleBox = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpTitleBox = titleBox;
            titleBox.AddToClassList("dlg-lv-title-box");
            titleBox.Add(MakeLevelUpLabel("レベルアップ！", "dlg-lv-title-text"));
            var top = new VisualElement { pickingMode = PickingMode.Ignore };
            top.AddToClassList("dlg-lv-title-top");
            top.Add(MakeLevelUpLabel("レベルアップ！", "dlg-lv-title-text", "dlg-lv-title-text--light"));
            titleBox.Add(top);
            _levelUpShine = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpShine.AddToClassList("dlg-lv-shine");
            _levelUpShine.style.width = ShineWidth;
            _levelUpShineText = MakeLevelUpLabel("レベルアップ！", "dlg-lv-title-text", "dlg-lv-title-text--shine");
            _levelUpShine.Add(_levelUpShineText);
            titleBox.Add(_levelUpShine);
            _levelUpTitle.Add(titleBox);
            _levelUpLayer.Add(_levelUpTitle);

            _levelUpBadges = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpBadges.AddToClassList("dlg-lv-badges");
            _levelUpLayer.Add(_levelUpBadges);

            _levelUpFlash = new VisualElement { pickingMode = PickingMode.Ignore };
            _levelUpFlash.AddToClassList("dlg-lv-flash");
            _levelUpLayer.Add(_levelUpFlash);

            SetVisible(_levelUpLayer, false);
            SetVisible(_levelUpBack, false);
            _screen.Add(_levelUpLayer);
            _screen.Insert(_screen.IndexOf(_window), _levelUpBack);
        }

        private static Label MakeLevelUpLabel(string text, params string[] classes)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            foreach (var name in classes)
            {
                label.AddToClassList(name);
            }

            return label;
        }

        /// <summary>後光の絵（まん中は金、ふちに向かって明るくなってから消える）。</summary>
        private static Texture2D MakeAuraTexture()
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            var inner = new Color(1f, 0.83f, 0.30f, 0.53f);
            var ring = new Color(1f, 0.95f, 0.69f, 0.6f);
            var clear = new Color(1f, 0.95f, 0.69f, 0f);
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dx = (x + 0.5f) / size * 2f - 1f;
                    var dy = (y + 0.5f) / size * 2f - 1f;
                    var r = Mathf.Sqrt(dx * dx + dy * dy);
                    Color c;
                    if (r < 0.57f)
                    {
                        c = inner;
                    }
                    else if (r < 0.66f)
                    {
                        c = Color.Lerp(inner, ring, (r - 0.57f) / 0.09f);
                    }
                    else if (r < 0.88f)
                    {
                        c = Color.Lerp(ring, clear, (r - 0.66f) / 0.22f);
                    }
                    else
                    {
                        c = clear;
                    }

                    pixels[y * size + x] = c;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        /// <summary>
        /// 黄色い光の矢印（帯）。根元は透明で、先へ行くほど明るく、先は三角。<see cref="Progress"/> の分だけ伸びる。
        /// 左のまん中を軸に -48度回す（USS）。
        /// </summary>
        private sealed class LevelUpArrow : VisualElement
        {
            public const float Thickness = 134f;
            private const float HeadLength = 115f;

            private readonly List<Vertex> _vertices = new List<Vertex>();
            private readonly List<ushort> _indices = new List<ushort>();

            public LevelUpArrow()
            {
                generateVisualContent += OnGenerate;
            }

            public Color Color { get; set; }

            /// <summary>伸び具合（0 〜 1）。</summary>
            public float Progress { get; set; }

            private void OnGenerate(MeshGenerationContext context)
            {
                var full = layout.width;
                var height = layout.height;
                if (float.IsNaN(full) || full <= 0 || height <= 0 || Progress <= 0f)
                {
                    return;
                }

                var length = full * Progress;
                var head = Mathf.Min(HeadLength, length);
                var shaftEnd = length - head;
                var top = height * 0.3f;
                var bottom = height * 0.7f;

                _vertices.Clear();
                _indices.Clear();
                var clear = new Color(Color.r, Color.g, Color.b, 0f);
                var mid = new Color(Color.r, Color.g, Color.b, 0.8f);
                var bright = new Color(1f, 0.9f, 0.5f, 1f);
                var tip = new Color(1f, 0.97f, 0.82f, 1f);
                var knee = shaftEnd * 0.35f;

                // 帯（根元は透明 → 35% で金 → 先で明るく）
                Quad(new Vector2(0, top), new Vector2(knee, top), new Vector2(knee, bottom), new Vector2(0, bottom), clear, mid, mid, clear);
                Quad(new Vector2(knee, top), new Vector2(shaftEnd, top), new Vector2(shaftEnd, bottom), new Vector2(knee, bottom), mid, bright, bright, mid);

                // 先の三角
                var start = (ushort)_vertices.Count;
                _vertices.Add(new Vertex { position = new Vector3(shaftEnd, 0, Vertex.nearZ), tint = bright });
                _vertices.Add(new Vertex { position = new Vector3(length, height / 2f, Vertex.nearZ), tint = tip });
                _vertices.Add(new Vertex { position = new Vector3(shaftEnd, height, Vertex.nearZ), tint = bright });
                _indices.Add(start);
                _indices.Add((ushort)(start + 1));
                _indices.Add((ushort)(start + 2));

                var mesh = context.Allocate(_vertices.Count, _indices.Count);
                mesh.SetAllVertices(_vertices.ToArray());
                mesh.SetAllIndices(_indices.ToArray());
            }

            private void Quad(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Color c0, Color c1, Color c2, Color c3)
            {
                var start = (ushort)_vertices.Count;
                _vertices.Add(new Vertex { position = new Vector3(p0.x, p0.y, Vertex.nearZ), tint = c0 });
                _vertices.Add(new Vertex { position = new Vector3(p1.x, p1.y, Vertex.nearZ), tint = c1 });
                _vertices.Add(new Vertex { position = new Vector3(p2.x, p2.y, Vertex.nearZ), tint = c2 });
                _vertices.Add(new Vertex { position = new Vector3(p3.x, p3.y, Vertex.nearZ), tint = c3 });
                _indices.Add(start);
                _indices.Add((ushort)(start + 1));
                _indices.Add((ushort)(start + 2));
                _indices.Add(start);
                _indices.Add((ushort)(start + 2));
                _indices.Add((ushort)(start + 3));
            }
        }
    }
}

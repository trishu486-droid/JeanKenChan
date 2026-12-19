using System.Collections.Generic;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Battle
{
    /// <summary>
    /// バトル画面の見た目のうち、USS だけでは出せないもの（ななめのカード、ずらした影、色のブロック、線の本数、背景の影）を足す。
    /// 見本: docs/mockups/world_battle.png（元は DevTools/Mockups/world_ui/battle.html）。形はジャケッチの画面と同じ決まりで、色は町の中用（マンガのインク）。
    ///
    /// UXML の部品はそのまま使い、それぞれの下に <see cref="JkShape"/> を敷く。どれを選んでいるかは <see cref="BattleScreen"/> が付けるクラス
    /// （is-cursor / is-selected）を見て、<see cref="Paint"/> で色を変える：いま選んでいる＝黄色、前の列で選んだもの（道すじ）＝クリーム色。
    /// </summary>
    internal sealed class BattleSkin
    {
        private const float Slant = 0f; // 近未来の見た目（handoff 80）は、まっすぐの板。勝負！だけななめ
        private const float GoSlant = 0.2126f; // tan(12°)
        private const string HiddenClass = "is-hidden";
        private const string CursorClass = "is-cursor";
        private const string SelectedClass = "is-selected";

        private static readonly Color Ink = Rgba(21, 20, 27);
        private static readonly Color CardFill = Rgba(6, 14, 26, 0.9f);

        // 近未来の色（handoff 80。見本 docs/mockups/battle_future.png）：ガラスの板に細い光のふち。自分＝水色、相手＝赤
        private static readonly Color Cyan = Rgba(53, 224, 255);
        private static readonly Color Rose = Rgba(255, 61, 110);
        private static readonly Color Line = Rgba(53, 224, 255, 0.3f);
        private static readonly Color Orange = Rgba(255, 128, 60);
        private static readonly Color Cream = Rgba(255, 244, 220);
        private static readonly Color Yellow = Rgba(255, 210, 63);
        private static readonly Color Red = Rgba(255, 77, 94);
        private static readonly Color Shadow = Rgba(0, 0, 0, 0.55f);
        private static readonly Color[] HandColors = { Rgba(255, 77, 94), Rgba(255, 183, 3), Rgba(47, 155, 255) };
        private static readonly Color[] SlotA = { Rgba(31, 165, 143), Rgba(47, 127, 224), Rgba(169, 69, 240) };
        private static readonly Color[] SlotB = { Rgba(31, 165, 143), Rgba(47, 127, 224), Rgba(255, 79, 184) };
        private static readonly string[] HandKeys = { "gu", "choki", "pa" };

        private sealed class Card
        {
            public VisualElement Host;
            public JkShape Shape;
            public Label Arrow;

            /// <summary>選んだときの色（コマンド＝赤、手＝手の色、アーツ＝枠の色）。</summary>
            public Color Tint;

            /// <summary>0 コマンド、1 出す手、2 アーツ。</summary>
            public int Column;
        }

        private sealed class Tab
        {
            public Button Button;
            public JkShape Shape;
            public Label Label;
        }

        private const float Gentle = 0f;
        private static readonly Color SheetFill = Rgba(8, 16, 28, 0.97f);
        private static readonly Color Well = Rgba(14, 13, 19);

        private readonly List<Card> _cards = new List<Card>();
        private readonly List<Tab> _tabs = new List<Tab>();
        /// <summary>アーツの枠の絵（メイン・サブ・スペシャル）。どの手かではなく、枠の格の違いを見せる。</summary>
        private static readonly string[] SlotIcons = { "arts_main", "arts_sub", "arts_special" };
        private readonly VisualElement _detailArt;
        private readonly JkShape _pill;
        private readonly VisualElement _go;
        private readonly Label _hint;

        public BattleSkin(VisualElement root)
        {
            // 背景の下のほうを暗くして、下のメニューを読みやすくする
            var world = root.Q("world");
            var shade = root.Q("shade");
            if (world != null && shade != null)
            {
                var gradient = new VisualElement { pickingMode = PickingMode.Ignore };
                gradient.AddToClassList("bt-ink-shade");
                gradient.style.backgroundImage = new StyleBackground(MakeShadeTexture());
                world.Insert(world.IndexOf(shade), gradient);
            }

            // 上：名前と HP の札（左に色のブロック）、ターン
            root.Query(className: "bt-hud").ForEach(hud =>
            {
                var enemy = hud.ClassListContains("bt-hud--enemy");
                var shape = Back(hud, CardFill, 2, Vector2.zero, Color.clear);
                var tint = enemy ? Rose : Cyan;
                shape.Border = Fade(tint, 0.55f);
                shape.AccentWidth = 4;
                shape.Accent = tint;
            });

            var turn = root.Q(className: "bt-turn");
            if (turn != null)
            {
                // ターンは丸い枠（USS の .bt-turn）。数は2けた
            }

            // 下：コマンド・出す手・アーツ
            // コマンドは左に種類の色のブロックと絵（ButtonIcons）
            string[] commands = { "cmd-fight", "cmd-status", "cmd-log", "cmd-flee" };
            string[] commandIcons = { "fight", "status", "log", "flee" };
            for (var i = 0; i < commands.Length; i++)
            {
                var host = root.Q(commands[i]);
                var card = AddCard(host, 0, i == 3 ? Rgba(150, 160, 180) : Rose);
                var block = ButtonIcons.Attach(card.Shape, commandIcons[i], 58, 50);
                var text = host.Q<Label>(className: "bt-cmd-text");
                if (text != null)
                {
                    text.style.left = 4 + 8 + block + 12;
                }
            }

            for (var i = 0; i < 3; i++)
            {
                var hand = AddCard(root.Q("hand-" + HandKeys[i]), 1, HandColors[i]);
                hand.Shape.BlockWidth = 92;
                hand.Shape.BlockA = hand.Shape.BlockB = Fade(HandColors[i], 0.22f);
                hand.Shape.AccentWidth = 5;
                hand.Shape.Accent = HandColors[i];
            }

            string[] slots = { "slot-main", "slot-sub", "slot-special" };
            for (var i = 0; i < slots.Length; i++)
            {
                var host = root.Q(slots[i]);
                var slot = AddCard(host, 2, SlotA[i]);
                slot.Shape.BlockWidth = 92;
                slot.Shape.BlockA = Fade(SlotA[i], 0.3f);
                slot.Shape.BlockB = Fade(SlotB[i], 0.3f);
                slot.Shape.AccentWidth = 5;
                slot.Shape.Accent = SlotA[i];

                // 色のブロックの中に枠の絵（流れ星。ButtonIcons.uss）、右上に枠の線（メイン1本・サブ2本・スペシャル3本）
                var icon = ButtonIcons.MakeIcon(SlotIcons[i]);
                icon.AddToClassList("bt-slot-icon");
                host.Insert(1, icon);

                var rank = new VisualElement { pickingMode = PickingMode.Ignore };
                rank.AddToClassList("bt-rank");
                for (var m = 0; m <= i; m++)
                {
                    var mark = new JkShape
                    {
                        Slant = Slant,
                        FillA = Cyan,
                        FillB = Cyan,
                        Border = Ink,
                        BorderWidth = 1,
                        pickingMode = PickingMode.Ignore,
                    };
                    mark.AddToClassList("bt-rank-mark");
                    rank.Add(mark);
                }

                // ブロックの右上のふちに寄せる（高さ 72、ふち 4。線の上の辺あたりの、ブロックの右のふち）
                rank.style.left = 4 + 92 + (72 - 4 - 14) * Slant - 8 - (11 + i * 10);
                host.Insert(2, rank);
            }

            // アーツの詳細：地のカード、枠の札、数の箱、「勝負！」
            var detail = root.Q("detail");
            if (detail != null)
            {
                var card = new JkShape
                {
                    Slant = Slant,
                    FillA = CardFill,
                    FillB = CardFill,
                    Border = Fade(Rose, 0.5f),
                    BorderWidth = 2,
                    pickingMode = PickingMode.Ignore,
                };
                card.AddToClassList("bt-detail-card");
                detail.Insert(0, card);
            }

            _detailArt = root.Q("detail-art");
            var pillHost = root.Q("detail-pill");
            if (pillHost != null)
            {
                _pill = Back(pillHost, Color.clear, 2, Vector2.zero, Color.clear);
            }

            root.Query(className: "bt-stat").ForEach(stat =>
            {
                var box = Back(stat, Rgba(4, 10, 20, 0.85f), 0, Vector2.zero, Color.clear);
                box.AccentWidth = 3;
                box.Accent = Cyan;
            });

            _go = root.Q("detail-go");
            _hint = root.Q<Label>("detail-hint");
            if (_go != null)
            {
                var go = Back(_go, Rose, 0, Vector2.zero, Color.clear, GoSlant);
                go.FillB = Orange;
                go.Glow = Fade(Rose, 0.35f);
                go.GlowSize = 14;
            }

            SkinFuture(root);
            SkinOverlays(root);
        }

        /// <summary>近未来の見た目の小物（handoff 80）：列の見出しの英字、HP の目盛り。</summary>
        private static void SkinFuture(VisualElement root)
        {
            string[] heads = { "COMMAND", "HAND", "ARTS" };
            string[] columns = { "commands", "hands", "slots" };
            for (var i = 0; i < columns.Length; i++)
            {
                var row = root.Q(columns[i])?.Q(className: "bt-column-title-row");
                if (row == null)
                {
                    continue;
                }

                var head = new Label("// " + heads[i]) { pickingMode = PickingMode.Ignore };
                head.AddToClassList("bt-future-head");
                head.AddToClassList("f-head");
                row.Insert(0, head);
            }

            // HP のバーを、細かい区切りのある形にする（区切りの線を上に重ねる）
            root.Query(className: "bt-hp-bar").ForEach(bar =>
            {
                var ticks = new VisualElement { pickingMode = PickingMode.Ignore };
                ticks.AddToClassList("bt-hp-ticks");
                ticks.generateVisualContent += context =>
                {
                    var rect = ticks.contentRect;
                    var painter = context.painter2D;
                    painter.fillColor = Rgba(4, 10, 20, 0.95f);
                    const float Step = 26f;
                    for (var x = Step; x < rect.width - 2f; x += Step)
                    {
                        painter.BeginPath();
                        painter.MoveTo(new Vector2(x - 2f, 0));
                        painter.LineTo(new Vector2(x + 2f, 0));
                        painter.LineTo(new Vector2(x + 2f, rect.height));
                        painter.LineTo(new Vector2(x - 2f, rect.height));
                        painter.ClosePath();
                        painter.Fill();
                    }
                };
                var text = bar.Q(className: "bt-hp-text");
                bar.Insert(text != null ? bar.IndexOf(text) : bar.childCount, ticks);
            });
        }

        private static Color Fade(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);

        /// <summary>地の暗い色に、色を少し混ぜる（ふちが透けて見えないよう、ほぼ不透明のまま）。</summary>
        private static Color Mix(Color color, float amount)
        {
            var mixed = Color.Lerp(CardFill, color, amount);
            mixed.a = 0.92f;
            return mixed;
        }

        /// <summary>
        /// 重ねて出す画面（ステータス・バトルログ・逃げるの確認）と、効果の説明、決着の画面。
        /// 大きな板はななめをゆるく（<see cref="Gentle"/>）、ボタンや札は下のメニューと同じ角度にする。
        /// </summary>
        private void SkinOverlays(VisualElement root)
        {
            root.Query(className: "bt-sheet").ForEach(sheet =>
                Back(sheet, SheetFill, 5, new Vector2(12, 12), Rgba(0, 0, 0, 0.6f), Gentle));

            (string name, Color color)[] tabs = { ("tab-player", Cyan), ("tab-enemy", Rose) };
            foreach (var (name, color) in tabs)
            {
                var button = root.Q<Button>(name);
                if (button == null)
                {
                    continue;
                }

                var shape = Back(button, CardFill, 4, new Vector2(6, 6), Shadow);
                shape.BlockWidth = 14;
                shape.BlockA = shape.BlockB = color;
                _tabs.Add(new Tab { Button = button, Shape = shape, Label = TextOnTop(button) });
            }

            var summary = root.Q(className: "bt-summary");
            if (summary != null)
            {
                Back(summary, Well, 3, Vector2.zero, Color.clear, Gentle);
            }

            root.Query<Button>(className: "bt-close").ForEach(button =>
            {
                var ghost = button.ClassListContains("bt-close--ghost");
                var shape = Back(button, ghost ? CardFill : Rose, 2, Vector2.zero, Color.clear, ghost ? 0f : GoSlant);
                if (!ghost)
                {
                    shape.FillB = Orange;
                    shape.Border = Color.clear;
                }
                TextOnTop(button);
            });

            var tip = root.Q("tip");
            if (tip != null)
            {
                Back(tip, SheetFill, 3, new Vector2(6, 6), Shadow);
            }

            // 決着：画面の横いっぱいに墨色の帯を敷き、その上に大きな文字
            var result = root.Q("result");
            if (result != null)
            {
                var band = new JkShape
                {
                    Slant = Gentle,
                    FillA = Rgba(21, 20, 27, 0.9f),
                    FillB = Rgba(21, 20, 27, 0.9f),
                    BlockWidth = 0,
                    pickingMode = PickingMode.Ignore,
                };
                band.AddToClassList("bt-result-band");
                result.Insert(0, band);
            }

            var plate = root.Q("result-sub-plate");
            if (plate != null)
            {
                var shape = Back(plate, CardFill, 2, Vector2.zero, Color.clear);
                shape.Border = Fade(Cyan, 0.6f);
            }
        }

        /// <summary>ステータスの「主人公／相手」のタブ。<see cref="BattleScreen"/> が名前と is-selected を付けたあとに呼ぶ。</summary>
        public void PaintTabs()
        {
            foreach (var tab in _tabs)
            {
                SyncText(tab.Button, tab.Label);
                var selected = tab.Button.ClassListContains(SelectedClass);
                tab.Shape.FillA = tab.Shape.FillB = selected ? Fade(tab.Shape.BlockA, 0.35f) : CardFill;
                tab.Shape.Border = selected ? tab.Shape.BlockA : Line;
                tab.Shape.ShadowColor = Color.clear;
                tab.Shape.Redraw();
                tab.Button.EnableInClassList("bt-ink-cursor", selected);
            }
        }

        /// <summary>ステータスの手のカード（開くたびに作り直されるので、作ったあとに呼ぶ）。</summary>
        public void SkinStatusCards(VisualElement cards)
        {
            cards.Query(className: "bt-card").ForEach(card =>
                Back(card, Rgba(36, 33, 47, 0.98f), 4, new Vector2(8, 8), Rgba(0, 0, 0, 0.5f), Gentle));

            cards.Query(className: "bt-card-head").ForEach(head =>
            {
                var index = 0;
                for (var i = 0; i < HandKeys.Length; i++)
                {
                    if (head.ClassListContains("bt-card-head--" + HandKeys[i]))
                    {
                        index = i;
                    }
                }

                Back(head, HandColors[index], 3, new Vector2(5, 5), Ink);
            });

            cards.Query(className: "bt-card-num").ForEach(num => Back(num, Well, 0, Vector2.zero, Color.clear));
        }

        /// <summary>選んでいるものに合わせて色を変える。<see cref="BattleScreen"/> がクラスを付け替えたあとに呼ぶ。</summary>
        public void Paint(int step, int handIndex, int slotIndex)
        {
            foreach (var card in _cards)
            {
                // アーツの列は is-selected が「いま選んでいる」。ほかの列は is-cursor が「いま」、is-selected が「道すじ」
                var cursor = card.Column == 2 ? card.Host.ClassListContains(SelectedClass) : card.Host.ClassListContains(CursorClass);
                var path = card.Column != 2 && card.Host.ClassListContains(SelectedClass);
                // 近未来：いま選んでいる＝その色で光る、道すじ＝うすくその色
                card.Shape.FillA = cursor ? Mix(card.Tint, 0.4f) : path ? Mix(card.Tint, 0.2f) : CardFill;
                card.Shape.FillB = cursor ? Mix(card.Tint, 0.12f) : path ? Mix(card.Tint, 0.06f) : CardFill;
                card.Shape.Border = cursor ? card.Tint : path ? Fade(card.Tint, 0.6f) : Line;
                card.Shape.Glow = cursor ? Fade(card.Tint, 0.25f) : Color.clear;
                card.Shape.GlowSize = cursor ? 12 : 0;
                card.Shape.Redraw();
                card.Host.EnableInClassList("bt-ink-cursor", cursor);
                card.Host.EnableInClassList("bt-ink-path", path);
                card.Host.style.translate = cursor ? new Translate(14, 0) : new StyleTranslate(StyleKeyword.Null);
                card.Arrow.EnableInClassList(HiddenClass, !cursor);
            }

            if (_detailArt != null)
            {
                var handKey = HandKeys[Mathf.Clamp(handIndex, 0, 2)];
                foreach (var key in HandKeys)
                {
                    _detailArt.EnableInClassList("bt-icon--" + key, key == handKey);
                }
            }

            if (_pill != null)
            {
                var slot = Mathf.Clamp(slotIndex, 0, 2);
                _pill.Border = SlotB[slot];
                _pill.FillA = _pill.FillB = Fade(SlotA[slot], 0.18f);
                _pill.Redraw();
            }

            if (_go != null && _hint != null)
            {
                // 使えないアーツのときは、BattleScreen が案内を隠す。ボタンごと隠す
                _go.EnableInClassList(HiddenClass, _hint.ClassListContains(HiddenClass));
            }
        }

        private Card AddCard(VisualElement host, int column, Color tint)
        {
            var shape = Back(host, CardFill, 2, Vector2.zero, Color.clear);
            shape.Border = Line;
            var arrow = new Label("▶") { pickingMode = PickingMode.Ignore };
            arrow.AddToClassList("bt-ink-arrow");
            arrow.AddToClassList("f-bold");
            arrow.AddToClassList(HiddenClass);
            host.Add(arrow);
            var card = new Card { Host = host, Shape = shape, Arrow = arrow, Column = column, Tint = tint };
            _cards.Add(card);
            return card;
        }

        /// <summary>部品の下に、ななめの地を敷く（部品の中のいちばん下に、ぴったりの大きさで）。</summary>
        private static JkShape Back(VisualElement host, Color fill, float border, Vector2 shadowOffset, Color shadow, float slant = Slant)
        {
            var shape = new JkShape
            {
                Slant = slant,
                FillA = fill,
                FillB = fill,
                Border = border > 0 ? Line : Color.clear,
                BorderWidth = border,
                ShadowOffset = shadowOffset,
                ShadowColor = shadow,
                pickingMode = PickingMode.Ignore,
            };
            shape.AddToClassList("bt-ink-back");
            host.style.overflow = Overflow.Visible;
            host.Insert(0, shape);
            return shape;
        }

        /// <summary>
        /// ボタンの文字を、子の Label に移す（ボタン自身の文字は子より先に描かれるので、敷いた地に隠れてしまうため）。
        /// あとでスクリプトがボタンの text を書き換えたら、<see cref="SyncText"/> で移し直す。
        /// </summary>
        private static Label TextOnTop(Button button)
        {
            var label = new Label(button.text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList("bt-btn-text");
            button.text = string.Empty;
            button.Add(label);
            return label;
        }

        private static void SyncText(Button button, Label label)
        {
            if (!string.IsNullOrEmpty(button.text))
            {
                label.text = button.text;
                button.text = string.Empty;
            }
        }

        /// <summary>背景にかける影の絵（縦1列。上を少し暗く、下のメニューのあたりをしっかり暗く）。画面いっぱいに伸ばして使う。</summary>
        private static Texture2D MakeShadeTexture()
        {
            (float at, float alpha)[] stops = { (0f, 0.45f), (0.2f, 0f), (0.46f, 0f), (0.68f, 0.8f), (1f, 0.92f) };
            const int Size = 256;
            var texture = new Texture2D(1, Size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
            for (var y = 0; y < Size; y++)
            {
                // テクスチャの y は下から。上からの位置に直す
                var t = 1f - (float)y / (Size - 1);
                var alpha = stops[stops.Length - 1].alpha;
                for (var i = 0; i < stops.Length - 1; i++)
                {
                    if (t <= stops[i + 1].at)
                    {
                        alpha = Mathf.Lerp(stops[i].alpha, stops[i + 1].alpha, Mathf.InverseLerp(stops[i].at, stops[i + 1].at, t));
                        break;
                    }
                }

                texture.SetPixel(0, y, new Color(10 / 255f, 10 / 255f, 16 / 255f, alpha));
            }

            texture.Apply();
            return texture;
        }

        private static Color Rgba(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);
    }
}

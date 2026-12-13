using System.Collections.Generic;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Art
{
    /// <summary>
    /// ボタンのアイコン。文字を読まなくても、絵で「何をするボタンか」、色で「どんな種類のボタンか」が分かるようにする。
    /// ボタン（<see cref="JkShape"/>）の左の色のブロックを種類の色で塗り、その上に絵をのせる（見本: docs/mockups/icons_placement.png の C）。
    ///
    /// 絵は Assets/Art/UI/Icons/icon_&lt;id&gt;.png（Gemini で描いてもらい、色のカードを除いて絵だけ切り抜いたもの。
    /// 作り方は DevTools/Mockups/icons/cut_icons.ps1）。絵の割り当ては Assets/UI/Common/ButtonIcons.uss（その画面の UXML で読み込む）。
    /// 黄色は「いま選んでいるもの」に使うので、種類の色には使わない。決めごとは decisions.md の「ボタンのアイコン」。
    /// </summary>
    public static class ButtonIcons
    {
        public static readonly Color Go = Rgba(255, 77, 94);       // 進む・決める・始める
        public static readonly Color Look = Rgba(51, 184, 196);    // 見る・調べる
        public static readonly Color People = Rgba(76, 196, 106);  // 人・つながり
        public static readonly Color Heart = Rgba(255, 126, 182);  // 好感度
        public static readonly Color Gear = Rgba(155, 114, 255);   // 育てる・付けかえる
        public static readonly Color Keep = Rgba(77, 134, 255);    // 残す・つづける
        public static readonly Color Setting = Rgba(255, 154, 60); // 設定
        public static readonly Color Back = Rgba(92, 86, 104);     // もどる・やめる・終わる

        private static readonly Color Ink = Rgba(21, 20, 27);
        private static readonly Color Dim = Rgba(60, 56, 70);

        private static readonly Dictionary<string, Color> Colors = new Dictionary<string, Color>
        {
            { "story", Go }, { "newgame", Go }, { "minigame", Go }, { "ok", Go }, { "goout", Go }, { "fight", Go },
            { "zukan", Look }, { "status", Look }, { "log", Look },
            { "netbattle", People }, { "lime", People },
            { "affection", Heart },
            { "jakecchi", Gear },
            { "continue", Keep }, { "save", Keep }, { "rest", Keep },
            { "settings", Setting }, { "volume", Setting }, { "display", Setting },
            { "quit", Back }, { "cancel", Back }, { "back", Back }, { "erase", Back }, { "flee", Back },
        };

        /// <summary>そのアイコンの種類の色。</summary>
        public static Color ColorOf(string id)
        {
            return id != null && Colors.TryGetValue(id, out var color) ? color : Back;
        }

        /// <summary>絵だけの要素（大きさと位置は呼ぶ側で決める）。</summary>
        public static VisualElement MakeIcon(string id)
        {
            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("jk-icon");
            icon.AddToClassList("jk-icon--" + id);
            return icon;
        }

        /// <summary>
        /// ボタンの左の色のブロックを種類の色で塗り、ブロックのまんなかに絵をのせる。ブロックの右には黒い区切り線。
        /// 戻り値は、ブロックと区切り線で使う幅（文字はこれより右から始める）。
        /// </summary>
        /// <param name="blockWidth">ブロックの見える幅。</param>
        /// <param name="iconSize">絵の大きさ（正方形）。</param>
        /// <param name="disabled">まだ選べないボタン。ブロックを暗くし、絵をうすくする。</param>
        public static float Attach(JkShape shape, string id, float blockWidth, float iconSize, bool disabled = false)
        {
            return Attach(shape, id, ColorOf(id), blockWidth, iconSize, disabled);
        }

        /// <summary>
        /// 種類の色ではなく、決まった色のブロックに絵をのせる（ジムのメニューは、上がるものの色。グーの赤・チョキの黄・パーの青・メモリの紫）。
        /// </summary>
        public static float Attach(JkShape shape, string id, Color color, float blockWidth, float iconSize, bool disabled = false)
        {
            const float Divider = 4f;
            shape.BlockWidth = blockWidth;
            shape.BlockA = shape.BlockB = disabled ? Color.Lerp(color, Dim, 0.75f) : color;
            shape.DividerWidth = Divider;
            shape.Divider = Ink;

            var icon = MakeIcon(id);
            icon.style.position = Position.Absolute;
            icon.style.width = iconSize;
            icon.style.height = iconSize;
            if (disabled)
            {
                icon.style.opacity = 0.4f;
            }

            shape.Add(icon);
            shape.RegisterCallback<GeometryChangedEvent>(_ => Place(shape, icon, blockWidth, iconSize));
            return blockWidth + Divider;
        }

        /// <summary>絵を、ななめのブロックの見た目のまんなかに置く。</summary>
        private static void Place(JkShape shape, VisualElement icon, float blockWidth, float iconSize)
        {
            var height = shape.resolvedStyle.height;
            if (float.IsNaN(height) || height <= 0)
            {
                return;
            }

            var inset = shape.BorderWidth > 0 && shape.Border.a > 0 ? shape.BorderWidth : 0f;
            var centerX = inset + (height - inset * 2) / 2f * shape.Slant + blockWidth / 2f;
            icon.style.left = centerX - iconSize / 2f;
            icon.style.top = (height - iconSize) / 2f;
        }

        private static Color Rgba(byte r, byte g, byte b)
        {
            return new Color32(r, g, b, 255);
        }
    }
}

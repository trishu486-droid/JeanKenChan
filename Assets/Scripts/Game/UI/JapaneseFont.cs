using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.UI
{
    /// <summary>
    /// UI Toolkit の画面に日本語が出せるフォントを当てる。
    ///
    /// 仮の実装: Windows に入っているフォントをそのまま使う。
    /// 製品版では、ライセンスを確認したフォント（Noto Sans JP など）をプロジェクトに入れて差し替える。
    /// </summary>
    public static class JapaneseFont
    {
        private static readonly string[] Candidates =
        {
            "Yu Gothic UI",
            "Yu Gothic",
            "Meiryo UI",
            "Meiryo",
            "MS UI Gothic",
        };

        private static Font _font;

        public static void Apply(VisualElement root)
        {
            if (_font == null)
            {
                _font = Font.CreateDynamicFontFromOSFont(Candidates, 48);
            }

            root.style.unityFontDefinition = new StyleFontDefinition(FontDefinition.FromFont(_font));
        }
    }
}

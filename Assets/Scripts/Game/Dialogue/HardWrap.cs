using System.Text;
using JeanKenChan.Core.Text;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 禁則（<see cref="Kinsoku"/>）を通した文に、折り返す所の改行（\n）を全部入れる（2026-12-13。handoff 67）。
    /// Unity の文字の部品は、<c>&lt;nobr&gt;</c> のかたまりがとなり合うと、まとめて1つのかたまりとして扱うので、
    /// 「まずはさっきの「おかわ／り」だ。左の『チャーム』…」のように、禁則で決めた所より手前で切れてしまう。
    /// 幅の決まった小さい欄（ジャケッチの案内の吹き出しなど）は、これで先に改行を入れておく。
    /// 会話の欄は字の幅を測って改行を入れているので、使わない（DialogueScreen.Wrap）。
    /// </summary>
    public static class HardWrap
    {
        private const string Open = "<nobr>";
        private const string Close = "</nobr>";

        /// <param name="text">もとの文（タグの無いもの）。</param>
        /// <param name="lineWidthEm">欄の幅 ÷ 字の大きさ（全角1字が1）。</param>
        public static string Apply(string text, double lineWidthEm)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            var kinsoku = Kinsoku.Apply(text, lineWidthEm);
            var limit = lineWidthEm - Kinsoku.SafetyEm;
            var result = new StringBuilder();
            var lineWidth = 0.0;
            var i = 0;
            while (i < kinsoku.Length)
            {
                string unit;
                string plain;
                if (string.CompareOrdinal(kinsoku, i, Open, 0, Open.Length) == 0)
                {
                    var end = kinsoku.IndexOf(Close, i, System.StringComparison.Ordinal);
                    end = end < 0 ? kinsoku.Length : end + Close.Length;
                    unit = kinsoku.Substring(i, end - i);
                    plain = unit.Replace(Open, string.Empty).Replace(Close, string.Empty);
                    i = end;
                }
                else
                {
                    var length = char.IsHighSurrogate(kinsoku[i]) && i + 1 < kinsoku.Length ? 2 : 1;
                    unit = kinsoku.Substring(i, length);
                    plain = unit;
                    i += length;
                }

                if (unit == "\n")
                {
                    result.Append('\n');
                    lineWidth = 0;
                    continue;
                }

                var width = Kinsoku.EmWidth(plain);
                if (lineWidth > 0 && lineWidth + width > limit)
                {
                    result.Append('\n');
                    lineWidth = 0;
                }

                result.Append(unit);
                lineWidth += width;
            }

            return result.ToString();
        }
    }
}

using System.Text;

namespace JeanKenChan.Core.Text
{
    /// <summary>
    /// 日本語の禁則（2026-12-08・本人「句読点が次の行の先端になってて読みづらい」）。
    /// 行の頭に来てはいけない字（、。！？」 などや小さい字）は前の字と、行の終わりに来てはいけない字（「（ など）は次の字と、
    /// &lt;nobr&gt; でつないで、その間では改行しないようにする。画面の文に入れる直前に通す。
    /// すでに &lt; を含む文（リッチテキストのタグ）は、こわさないようにそのまま返す。
    /// </summary>
    public static class Kinsoku
    {
        /// <summary>行の頭に来てはいけない字。</summary>
        public const string NotAtLineStart =
            "、。，．,.！？!?‼⁇）)］]｝}」』】〕〉》〙〗’”…‥ー〜～・：；:;" +
            "ぁぃぅぇぉっゃゅょゎゕゖァィゥェォッャュョヮヵヶㇰㇱㇲㇳㇴㇵㇶㇷㇸㇹㇺㇻㇼㇽㇾㇿ々ゝゞヽヾ";

        /// <summary>行の終わりに来てはいけない字。</summary>
        public const string NotAtLineEnd = "（(［[｛{「『【〔〈《〘〖‘“";

        private const string Open = "<nobr>";
        private const string Close = "</nobr>";

        public static string Apply(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('<') >= 0)
            {
                return text;
            }

            var result = new StringBuilder(text.Length + 32);
            var unit = new StringBuilder();
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                var joinsPrevious = unit.Length > 0 &&
                    (NotAtLineStart.IndexOf(c) >= 0 || NotAtLineEnd.IndexOf(unit[unit.Length - 1]) >= 0 ||
                     char.IsLowSurrogate(c));
                if (!joinsPrevious && unit.Length > 0)
                {
                    Flush(result, unit);
                }

                if (c == '\n')
                {
                    Flush(result, unit);
                    result.Append(c);
                    continue;
                }

                unit.Append(c);
            }

            Flush(result, unit);
            return result.ToString();
        }

        private static void Flush(StringBuilder result, StringBuilder unit)
        {
            if (unit.Length == 0)
            {
                return;
            }

            var single = unit.Length == 1 || unit.Length == 2 && char.IsHighSurrogate(unit[0]);
            if (single)
            {
                result.Append(unit);
            }
            else
            {
                result.Append(Open).Append(unit).Append(Close);
            }

            unit.Clear();
        }
    }
}

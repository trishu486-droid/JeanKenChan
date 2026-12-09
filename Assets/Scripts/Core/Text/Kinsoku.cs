using System.Collections.Generic;
using System.Text;

namespace JeanKenChan.Core.Text
{
    /// <summary>
    /// 日本語の禁則（2026-12-08・本人「句読点が次の行の先端になってて読みづらい」）。
    /// 行の頭に来てはいけない字（、。！？」 などや小さい字）は前の字と、行の終わりに来てはいけない字（「（ など）は次の字と、
    /// &lt;nobr&gt; でつないで、その間では改行しないようにする。画面の文に入れる直前に通す。
    /// <para>
    /// 句読点のすぐあとの数文字もつなぐ（2026-12-09・本人「句読点の次の文字で改行されるようなら、ちゃんと句読点で改行されるようにする」）。
    /// 「よし、行\nくぞ」のように句読点のあと1〜2字だけが行の終わりに残るときは、句読点のところで改行される（「よし、\n行くぞ」）。
    /// </para>
    /// 色などのタグ（&lt;color&gt; など）は字に数えずにそのまま残す。すでに &lt;nobr&gt; が入っている文は、二重にしないようにそのまま返す。
    /// </summary>
    public static class Kinsoku
    {
        /// <summary>行の頭に来てはいけない字。</summary>
        public const string NotAtLineStart =
            "、。，．,.！？!?‼⁇）)］]｝}」』】〕〉》〙〗’”…‥ー〜～・：；:;" +
            "ぁぃぅぇぉっゃゅょゎゕゖァィゥェォッャュョヮヵヶㇰㇱㇲㇳㇴㇵㇶㇷㇸㇹㇺㇻㇼㇽㇾㇿ々ゝゞヽヾ";

        /// <summary>行の終わりに来てはいけない字。</summary>
        public const string NotAtLineEnd = "（(［[｛{「『【〔〈《〘〖‘“";

        /// <summary>ここで改行されるのがいちばん自然な字（句読点と、文の終わりの閉じかっこ）。</summary>
        public const string BreakAfter = "、。，．,.！？!?‼⁇」』）)";

        /// <summary>句読点のあと、何字までは切らずに次の行へいっしょに送るか。</summary>
        public const int KeepAfterBreak = 3;

        private const string Open = "<nobr>";
        private const string Close = "</nobr>";

        public static string Apply(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf("<nobr", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return text;
            }

            var lines = text.Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                lines[i] = Render(Group(Units(lines[i])));
            }

            return string.Join("\n", lines);
        }

        private sealed class Unit
        {
            public readonly StringBuilder Text = new StringBuilder();
            public int Visible;
            public char First;
            public char Last;

            public void AddChar(char c)
            {
                if (Visible == 0)
                {
                    First = c;
                }

                Text.Append(c);
                if (!char.IsLowSurrogate(c))
                {
                    Visible++;
                }

                Last = c;
            }

            public void AddUnit(Unit other)
            {
                if (Visible == 0)
                {
                    First = other.First;
                }

                Text.Append(other.Text);
                Visible += other.Visible;
                if (other.Visible > 0)
                {
                    Last = other.Last;
                }
            }
        }

        /// <summary>禁則でつながる字のかたまりに分ける。タグは字に数えず、今のかたまりに入れる。</summary>
        private static List<Unit> Units(string line)
        {
            var units = new List<Unit>();
            var unit = new Unit();
            for (var i = 0; i < line.Length; i++)
            {
                var c = line[i];
                if (c == '<')
                {
                    var end = line.IndexOf('>', i);
                    if (end > i)
                    {
                        unit.Text.Append(line, i, end - i + 1);
                        i = end;
                        continue;
                    }
                }

                var joinsPrevious = unit.Visible > 0 &&
                    (NotAtLineStart.IndexOf(c) >= 0 || NotAtLineEnd.IndexOf(unit.Last) >= 0 || char.IsLowSurrogate(c));
                if (unit.Visible > 0 && !joinsPrevious)
                {
                    units.Add(unit);
                    unit = new Unit();
                }

                unit.AddChar(c);
            }

            if (unit.Text.Length > 0)
            {
                units.Add(unit);
            }

            return units;
        }

        /// <summary>句読点のあとのかたまりを、<see cref="KeepAfterBreak"/> 字になるまでつなぐ（次の句読点を越えない）。</summary>
        private static List<Unit> Group(List<Unit> units)
        {
            var grouped = new List<Unit>();
            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i];
                var afterBreak = grouped.Count > 0 && grouped[grouped.Count - 1].Visible > 0 &&
                                 BreakAfter.IndexOf(grouped[grouped.Count - 1].Last) >= 0;
                if (afterBreak)
                {
                    while (unit.Visible < KeepAfterBreak && BreakAfter.IndexOf(unit.Last) < 0 && i + 1 < units.Count)
                    {
                        unit.AddUnit(units[++i]);
                    }
                }

                grouped.Add(unit);
            }

            return grouped;
        }

        private static string Render(List<Unit> units)
        {
            var result = new StringBuilder();
            foreach (var unit in units)
            {
                if (unit.Visible <= 1)
                {
                    result.Append(unit.Text);
                }
                else
                {
                    result.Append(Open).Append(unit.Text).Append(Close);
                }
            }

            return result.ToString();
        }
    }
}

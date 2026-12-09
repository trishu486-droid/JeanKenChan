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

        /// <summary>文の終わり（ここで切れるのがいちばん読みやすい）。</summary>
        public const string SentenceEnd = "。！？!?‼⁇．.";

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

        /// <summary>行の余白の安全分（em）。実際の字幅とのずれで、思ったより早く折り返されないようにする。</summary>
        public const double SafetyEm = 0.3;

        /// <summary>
        /// 禁則に加えて、<b>行数が変わらないなら、句読点のところで改行する</b>（2026-12-10・本人「行数変わらず見やすくなるんなら句読点で区切って欲しい」）。
        /// 「ジャケッチには、技を入れとけるんだ。グー・チョキ・パー、\n手ごとにな。」のように、文の途中（パーの前など）で切れるより、
        /// 「……入れとけるんだ。\nグー・チョキ・パー、手ごとにな。」のほうが読みやすい。
        /// 画面の文の幅（<paramref name="lineWidthEm"/>：文の幅 ÷ 字の大きさ。全角1字が1）を渡すと、行数がいちばん少なくなる切り方のうち、
        /// 句読点で切れる数がいちばん多いものを選び、そこに改行（<c>\n</c>）を入れて返す。いまの折り返しと同じなら何も足さない。
        /// 字の幅は全角1・英数字は0.55〜0.65 ぐらいの見積もり。ぴったりの幅を測れるときは、<see cref="Apply(string,double,System.Func{string,double})"/> に測る関数を渡す。
        /// </summary>
        public static string Apply(string text, double lineWidthEm)
        {
            return Apply(text, lineWidthEm, EmWidth);
        }

        /// <summary>
        /// <see cref="Apply(string,double)"/> の、字の幅を自分で測る版。<paramref name="measure"/> は文字列の幅を返す（<paramref name="lineWidth"/> と同じ単位）。
        /// 色などのタグをのぞいた字だけを渡す。
        /// </summary>
        public static string Apply(string text, double lineWidth, System.Func<string, double> measure)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf("<nobr", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return text;
            }

            var lines = text.Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                var units = Group(Units(lines[i]));
                lines[i] = Render(units, BalancedBreaks(units, lineWidth - SafetyEm, measure ?? EmWidth));
            }

            return string.Join("\n", lines);
        }

        /// <summary>字の幅の見積もり（全角を1とする）。</summary>
        public static double EmWidth(string plain)
        {
            var total = 0.0;
            foreach (var c in plain)
            {
                if (char.IsLowSurrogate(c))
                {
                    continue;
                }

                if (c == ' ')
                {
                    total += 0.3;
                }
                else if (c >= '0' && c <= '9')
                {
                    total += 0.6;
                }
                else if (c >= 'A' && c <= 'Z')
                {
                    total += 0.65;
                }
                else if (c >= 'a' && c <= 'z')
                {
                    total += 0.55;
                }
                else if (c < 0x80)
                {
                    total += 0.4;
                }
                else if (c >= 0xFF61 && c <= 0xFF9F)
                {
                    total += 0.5;
                }
                else
                {
                    total += 1.0;
                }
            }

            return total;
        }

        /// <summary>
        /// 行数がいちばん少なく、そのなかで切る場所の点（文の終わり3・読点1）の合計がいちばん高く、そのなかで行の余りの2乗の合計がいちばん小さい切り方を探す。
        /// いまの折り返し（上から詰める）より点が高くなるときだけ、切る場所（かたまりの番号。その手前で改行）を返す。そうでなければ空。
        /// </summary>
        private static List<int> BalancedBreaks(List<Unit> units, double capacity, System.Func<string, double> measure)
        {
            var n = units.Count;
            var none = new List<int>();
            if (n < 2 || capacity <= 0)
            {
                return none;
            }

            var prefix = new double[n + 1];
            for (var i = 0; i < n; i++)
            {
                var w = measure(units[i].Plain.ToString());
                if (w > capacity)
                {
                    return none; // 1かたまりが1行に入らないときは、折り返しにまかせる
                }

                prefix[i + 1] = prefix[i] + w;
            }

            if (prefix[n] <= capacity)
            {
                return none;
            }

            // いまの折り返し（上から詰める）
            var greedy = new List<int>();
            var start = 0;
            for (var i = 1; i < n; i++)
            {
                if (prefix[i + 1] - prefix[start] > capacity)
                {
                    greedy.Add(i);
                    start = i;
                }
            }

            var greedyPunct = Score(units, greedy);

            // best[i]：先頭から i 個めのかたまりまでを並べたときの最良（行数・句読点の数・余りの2乗）
            var lines = new int[n + 1];
            var punct = new int[n + 1];
            var cost = new double[n + 1];
            var from = new int[n + 1];
            for (var i = 1; i <= n; i++)
            {
                lines[i] = int.MaxValue;
                for (var j = 0; j < i; j++)
                {
                    var width = prefix[i] - prefix[j];
                    if (width > capacity || lines[j] == int.MaxValue)
                    {
                        continue;
                    }

                    var l = lines[j] + 1;
                    var isLast = i == n;
                    var pc = punct[j] + (isLast ? 0 : BreakScore(units, i));
                    var slack = capacity - width;
                    var c = cost[j] + (isLast ? 0 : slack * slack);
                    if (l < lines[i] || (l == lines[i] && (pc > punct[i] || (pc == punct[i] && c < cost[i] - 1e-9))))
                    {
                        lines[i] = l;
                        punct[i] = pc;
                        cost[i] = c;
                        from[i] = j;
                    }
                }
            }

            if (lines[n] == int.MaxValue || lines[n] > greedy.Count + 1 || punct[n] <= greedyPunct)
            {
                return none;
            }

            var result = new List<int>();
            for (var i = from[n]; i > 0; i = from[i])
            {
                result.Insert(0, i);
            }

            return result;
        }

        /// <summary>ここで切るときの読みやすさの点。文の終わり（。！？）は3点、読点などは1点、それ以外は0点。</summary>
        private static int BreakScore(List<Unit> units, int boundary)
        {
            var last = units[boundary - 1].Last;
            if (SentenceEnd.IndexOf(last) >= 0)
            {
                return 3;
            }

            return BreakAfter.IndexOf(last) >= 0 ? 1 : 0;
        }

        private static int Score(List<Unit> units, List<int> breaks)
        {
            var total = 0;
            foreach (var b in breaks)
            {
                total += BreakScore(units, b);
            }

            return total;
        }

        private sealed class Unit
        {
            public readonly StringBuilder Text = new StringBuilder();
            public readonly StringBuilder Plain = new StringBuilder();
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
                Plain.Append(c);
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
                Plain.Append(other.Plain);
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

        private static string Render(List<Unit> units, List<int> breaks = null)
        {
            var result = new StringBuilder();
            for (var i = 0; i < units.Count; i++)
            {
                if (breaks != null && breaks.Contains(i))
                {
                    result.Append('\n');
                }

                var unit = units[i];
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

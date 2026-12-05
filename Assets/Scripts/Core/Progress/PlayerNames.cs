using System.Globalization;
using System.Text;

namespace JeanKenChan.Core.Progress
{
    /// <summary>
    /// 主人公の名前の決まり（タイトルのあとの名前入力で決める。セーブに入る）。
    /// - 6文字まで（絵文字なども見た目の1文字で数える）
    /// - 何も入れなければ「主人公」
    /// - 会話の文の中の <see cref="Placeholder"/> は、この名前に置きかえる（会話のデータはスマホ側で書くので、そちらで使ってもらう）
    /// </summary>
    public static class PlayerNames
    {
        public const string Default = "主人公";

        public const int MaxLength = 6;

        /// <summary>会話の文で、主人公の名前を入れたいところに書く目印。</summary>
        public const string Placeholder = "{player}";

        /// <summary>
        /// 入力された名前を整える。前後の空白と、改行などの見えない文字、目印に使う { } を除いて、6文字までにする。
        /// 何も残らなければ null（<see cref="Display"/> で「主人公」になる）。
        /// </summary>
        public static string Clean(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return null;
            }

            var builder = new StringBuilder();
            foreach (var c in raw)
            {
                if (!char.IsControl(c) && c != '{' && c != '}')
                {
                    builder.Append(c);
                }
            }

            var text = builder.ToString().Trim();
            if (text.Length == 0)
            {
                return null;
            }

            return Cut(text, MaxLength);
        }

        /// <summary>見た目の文字数（絵文字や結合文字も1文字）。</summary>
        public static int Count(string text)
        {
            return string.IsNullOrEmpty(text) ? 0 : new StringInfo(text).LengthInTextElements;
        }

        /// <summary>見た目の文字で max 文字までにする。</summary>
        public static string Cut(string text, int max)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            var info = new StringInfo(text);
            return info.LengthInTextElements <= max ? text : info.SubstringByTextElements(0, max);
        }

        /// <summary>画面に出す名前。決めていなければ「主人公」。</summary>
        public static string Display(string name)
        {
            return string.IsNullOrEmpty(name) ? Default : name;
        }

        /// <summary>文の中の <see cref="Placeholder"/> を名前に置きかえる。</summary>
        public static string Fill(string text, string name)
        {
            return string.IsNullOrEmpty(text) || text.IndexOf(Placeholder, System.StringComparison.Ordinal) < 0
                ? text
                : text.Replace(Placeholder, Display(name));
        }
    }
}

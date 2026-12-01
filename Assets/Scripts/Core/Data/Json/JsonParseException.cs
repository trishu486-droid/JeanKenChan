using System;

namespace JeanKenChan.Core.Data.Json
{
    /// <summary>JSON の書式エラー。どのファイルの何行目かを含める。</summary>
    public sealed class JsonParseException : Exception
    {
        public JsonParseException(string message, string source, int line, int column)
            : base(Format(message, source, line, column))
        {
            SourceName = source;
            Line = line;
            Column = column;
        }

        /// <summary>エラーが起きたファイル名。</summary>
        public string SourceName { get; }

        public int Line { get; }

        public int Column { get; }

        private static string Format(string message, string source, int line, int column)
        {
            var where = string.IsNullOrEmpty(source) ? string.Empty : source + " ";
            return where + line + "行" + column + "列: " + message;
        }
    }
}

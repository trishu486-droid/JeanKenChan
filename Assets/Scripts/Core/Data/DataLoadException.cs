using System;

namespace JeanKenChan.Core.Data
{
    /// <summary>
    /// 固定データの読み込み・検証に失敗したときの例外。
    /// データ不備は開発中に気づきたいので、黙って既定値にせず必ず投げる。
    /// </summary>
    public sealed class DataLoadException : Exception
    {
        public DataLoadException(string message, string path = null, Exception inner = null)
            : base(string.IsNullOrEmpty(path) ? message : path + ": " + message, inner)
        {
            Path = path;
        }

        public string Path { get; }
    }
}

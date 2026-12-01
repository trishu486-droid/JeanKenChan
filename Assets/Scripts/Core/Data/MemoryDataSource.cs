using System;
using System.Collections.Generic;

namespace JeanKenChan.Core.Data
{
    /// <summary>メモリ上の文字列から読む <see cref="IDataSource"/>。テストで使う。</summary>
    public sealed class MemoryDataSource : IDataSource
    {
        private readonly Dictionary<string, string> _files = new Dictionary<string, string>(StringComparer.Ordinal);

        public MemoryDataSource Add(string relativePath, string text)
        {
            _files[Normalize(relativePath)] = text;
            return this;
        }

        public bool Exists(string relativePath)
        {
            return _files.ContainsKey(Normalize(relativePath));
        }

        public string ReadText(string relativePath)
        {
            var key = Normalize(relativePath);
            if (!_files.TryGetValue(key, out var text))
            {
                throw new DataLoadException("データがありません。", key);
            }

            return text;
        }

        public IEnumerable<string> List(string relativeDirectory, string extension = ".json")
        {
            var prefix = Normalize(relativeDirectory);
            if (prefix.Length > 0 && !prefix.EndsWith("/", StringComparison.Ordinal))
            {
                prefix += "/";
            }

            var result = new List<string>();
            foreach (var path in _files.Keys)
            {
                if (path.StartsWith(prefix, StringComparison.Ordinal) &&
                    path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(path);
                }
            }

            result.Sort(StringComparer.Ordinal);
            return result;
        }

        private static string Normalize(string path)
        {
            return (path ?? string.Empty).Replace('\\', '/').TrimStart('/');
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;

namespace JeanKenChan.Core.Data
{
    /// <summary>
    /// ディレクトリから読む <see cref="IDataSource"/>。
    /// Unity では StreamingAssets のパスを渡して使う（Windows / Mac スタンドアロンではファイルとして読める）。
    /// </summary>
    public sealed class FileDataSource : IDataSource
    {
        private readonly string _root;

        public FileDataSource(string rootDirectory)
        {
            if (string.IsNullOrEmpty(rootDirectory))
            {
                throw new ArgumentException("データのルートディレクトリを指定してください。", nameof(rootDirectory));
            }

            _root = rootDirectory;
        }

        public bool Exists(string relativePath)
        {
            return File.Exists(FullPath(relativePath));
        }

        public string ReadText(string relativePath)
        {
            var path = FullPath(relativePath);
            if (!File.Exists(path))
            {
                throw new DataLoadException("ファイルがありません。", relativePath);
            }

            try
            {
                return File.ReadAllText(path);
            }
            catch (IOException e)
            {
                throw new DataLoadException("ファイルを読めませんでした。", relativePath, e);
            }
        }

        public IEnumerable<string> List(string relativeDirectory, string extension = ".json")
        {
            var directory = FullPath(relativeDirectory);
            if (!Directory.Exists(directory))
            {
                return Array.Empty<string>();
            }

            var files = Directory.GetFiles(directory, "*" + extension);
            Array.Sort(files, StringComparer.Ordinal);
            var result = new List<string>(files.Length);
            var prefix = (relativeDirectory ?? string.Empty).Replace('\\', '/').TrimEnd('/');
            foreach (var file in files)
            {
                var name = Path.GetFileName(file);
                result.Add(prefix.Length == 0 ? name : prefix + "/" + name);
            }

            return result;
        }

        private string FullPath(string relativePath)
        {
            var normalized = (relativePath ?? string.Empty).Replace('\\', '/').TrimStart('/');
            return Path.Combine(_root, normalized);
        }
    }
}

using System.Collections.Generic;

namespace JeanKenChan.Core.Data
{
    /// <summary>
    /// 固定データの読み込み元。Unity の StreamingAssets、ファイル、テスト用のメモリを差し替えられるようにする。
    /// パスはデータルートからの相対パス（例: "weapons.json", "dialogues/dlg_intro.json"）。
    /// </summary>
    public interface IDataSource
    {
        bool Exists(string relativePath);

        /// <summary>テキストを読む。無ければ <see cref="DataLoadException"/>。</summary>
        string ReadText(string relativePath);

        /// <summary>ディレクトリ直下のファイルを列挙する（相対パスで返す）。</summary>
        IEnumerable<string> List(string relativeDirectory, string extension = ".json");
    }
}

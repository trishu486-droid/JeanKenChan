using System.IO;
using JeanKenChan.Core.Data;
using UnityEngine;

namespace JeanKenChan.Game.Data
{
    /// <summary>
    /// StreamingAssets/Data から固定データを読む。
    /// Windows / Mac のスタンドアロンとエディタではファイルとして読めるため、
    /// <see cref="FileDataSource"/> をそのまま使う。
    /// （Android や WebGL に対応するときは UnityWebRequest 版を別に用意する）
    /// </summary>
    public static class StreamingAssetsDataSource
    {
        public const string DataFolder = "Data";

        public static string RootPath => Path.Combine(Application.streamingAssetsPath, DataFolder);

        public static IDataSource Create()
        {
            return new FileDataSource(RootPath);
        }

        /// <summary>固定データを読み込む。データ不備は <see cref="DataLoadException"/> になる。</summary>
        public static GameDatabase LoadDatabase()
        {
            return GameDatabaseLoader.Load(Create());
        }
    }
}

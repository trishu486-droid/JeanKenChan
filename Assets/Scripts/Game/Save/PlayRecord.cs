using System;
using System.IO;
using UnityEngine;

namespace JeanKenChan.Game.Save
{
    /// <summary>
    /// セーブデータとは別に覚えておくこと（セーブ用のフォルダの record.json）。
    /// - ゲームオーバーの回数：セーブの中に入れると、最後のセーブからやり直したときに回数も戻ってしまうので、外に置く
    /// - セーブしていない進みがあるか：セーブせずにゲームを終わらせた（ブチ切り）かを、次に始めたときに見る
    /// - 今の周回でセーブしたか：「はじめから」にしても前の周回のセーブは（次にセーブするまで）残るので、
    ///   ゲームオーバーのときに前の周回のセーブへ戻ってしまわないように見る
    /// 「はじめから」で遊び始めたら、どれも0に戻す。
    /// </summary>
    public sealed class PlayRecord
    {
        private readonly string _path;

        public PlayRecord(string directory, int slot = 1)
        {
            _path = Path.Combine(directory, slot == 1 ? "record.json" : "record02.json");
            Load();
        }

        /// <summary>この周回で、ゲームオーバーになった回数。</summary>
        public int GameOverCount { get; private set; }

        /// <summary>最後にセーブしてから、ゲームが進んでいる（このまま終わるとブチ切り）。</summary>
        public bool HasUnsavedProgress { get; private set; }

        /// <summary>今のセーブが、この周回のもの（この周回でセーブした、またはつづきからで読んだ）。</summary>
        public bool HasRunSave { get; private set; }

        public void StartNewGame()
        {
            GameOverCount = 0;
            HasUnsavedProgress = false;
            HasRunSave = false;
            // 初回の保存までは、同じ枠の前の主人公の記録を残す。
        }

        public void AddGameOver()
        {
            GameOverCount++;
            Write();
        }

        public void MarkUnsaved()
        {
            if (!HasUnsavedProgress)
            {
                HasUnsavedProgress = true;
                Write();
            }
        }

        /// <summary>セーブした、またはセーブを読んだ。</summary>
        public void MarkSaved()
        {
            if (HasUnsavedProgress || !HasRunSave)
            {
                HasUnsavedProgress = false;
                HasRunSave = true;
                Write();
            }
        }

        /// <summary>夏休みが終わって、タイトルに戻る（ブチ切りではない）。</summary>
        public void FinishRun()
        {
            if (HasUnsavedProgress)
            {
                HasUnsavedProgress = false;
                Write();
            }
        }

        [Serializable]
        private sealed class Data
        {
            public int gameOverCount;
            public bool unsaved;
            public bool runSaved;
        }

        private void Load()
        {
            try
            {
                if (File.Exists(_path))
                {
                    var data = JsonUtility.FromJson<Data>(File.ReadAllText(_path));
                    GameOverCount = data.gameOverCount;
                    HasUnsavedProgress = data.unsaved;
                    HasRunSave = data.runSaved;
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("record.json を読めませんでした: " + exception.Message);
            }
        }

        private void Write()
        {
            if (!HasRunSave) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path));
                File.WriteAllText(_path, JsonUtility.ToJson(new Data { gameOverCount = GameOverCount, unsaved = HasUnsavedProgress, runSaved = HasRunSave }));
            }
            catch (Exception exception)
            {
                Debug.LogWarning("record.json を書けませんでした: " + exception.Message);
            }
        }
    }
}

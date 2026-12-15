using System;
using System.IO;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Save;
using UnityEngine;

namespace JeanKenChan.Game.Save
{
    /// <summary>
    /// セーブデータのファイル入出力。
    /// 保存先は <see cref="Application.persistentDataPath"/>（将来 Steam クラウドに対応する際もここだけを変える）。
    /// </summary>
    public sealed class SaveFileRepository
    {
        private readonly string _directory;

        public SaveFileRepository(string directory = null)
        {
            _directory = directory ?? Path.Combine(Application.persistentDataPath, "Saves");
        }

        public string PathOf(int slot)
        {
            return Path.Combine(_directory, "save" + slot.ToString("00") + ".json");
        }

        public bool Exists(int slot)
        {
            return File.Exists(PathOf(slot));
        }

        /// <summary>
        /// 保存する。書き込み中の電源断で元データを壊さないよう、一時ファイルに書いてから置き換える。
        /// </summary>
        public void Save(int slot, GameProgress progress)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            Directory.CreateDirectory(_directory);
            var path = PathOf(slot);
            var temporary = path + ".tmp";
            var json = SaveSerializer.ToJson(progress);
            SaveSerializer.FromJson(json, progress.Calendar.Rules);
            File.WriteAllText(temporary, json);
            if (File.Exists(path))
            {
                // 元の記録を先に削除しない。置換に失敗した場合も元の記録を残す。
                File.Replace(temporary, path, path + ".bak");
            }
            else
            {
                File.Move(temporary, path);
            }
        }

        public GameProgress Load(int slot, GameRules rules = null)
        {
            var path = PathOf(slot);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("セーブデータがありません。", path);
            }

            return SaveSerializer.FromJson(File.ReadAllText(path), rules);
        }

        public void Delete(int slot)
        {
            var path = PathOf(slot);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}

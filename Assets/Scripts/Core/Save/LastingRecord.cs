using System;
using System.Collections.Generic;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Data.Json;
using JeanKenChan.Core.Minigame;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Save
{
    /// <summary>
    /// 周回しても消えない記録（セーブとは別のファイル。2026-12-11）。
    /// 「はじめから」で遊び始めても消さない。今は、一度でも遊んだミニゲームだけ。
    /// </summary>
    public sealed class LastingRecord
    {
        /// <summary>形式のバージョン。形を変えたら上げる。</summary>
        public const int CurrentVersion = 1;

        /// <summary>一度でも遊んだミニゲームの id。</summary>
        public HashSet<string> PlayedMinigameIds { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>
        /// 今の進み具合から、周回しても残すものを取りこむ（ミニゲームを遊んだ印など）。
        /// 新しく増えたら true（そのときだけファイルに書けばよい）。
        /// </summary>
        public bool Absorb(GameProgress progress, GameDatabase database)
        {
            if (progress == null || database == null)
            {
                return false;
            }

            var changed = false;
            foreach (var minigame in database.MinigameList)
            {
                if (progress.Flags.Contains(minigame.PlayedFlag))
                {
                    changed |= PlayedMinigameIds.Add(minigame.Id);
                }
            }

            return changed;
        }

        /// <summary>メニューから遊べるミニゲーム（この記録か、今の進み具合で一度でも遊んだもの）。</summary>
        public List<MinigameDef> PlayableMinigames(GameDatabase database, GameProgress progress = null)
        {
            var list = new List<MinigameDef>();
            if (database == null)
            {
                return list;
            }

            foreach (var minigame in database.MinigameList)
            {
                if (PlayedMinigameIds.Contains(minigame.Id) || (progress != null && progress.Flags.Contains(minigame.PlayedFlag)))
                {
                    list.Add(minigame);
                }
            }

            return list;
        }

        public string ToJson(bool indent = true)
        {
            var root = new Dictionary<string, JsonValue>(StringComparer.Ordinal)
            {
                { "version", JsonValue.FromNumber(CurrentVersion) },
                { "playedMinigames", StringArray(PlayedMinigameIds) },
            };
            return JsonWriter.Write(JsonValue.NewObject(root), indent);
        }

        /// <summary>読む。空・null なら空の記録。</summary>
        public static LastingRecord FromJson(string json)
        {
            var record = new LastingRecord();
            if (string.IsNullOrWhiteSpace(json))
            {
                return record;
            }

            const string path = "周回の記録";
            JsonValue root;
            try
            {
                root = JsonParser.Parse(json, path);
            }
            catch (JsonParseException e)
            {
                throw new DataLoadException(e.Message, path, e);
            }

            foreach (var id in JsonFields.StringList(root, "playedMinigames", path))
            {
                record.PlayedMinigameIds.Add(id);
            }

            return record;
        }

        private static JsonValue StringArray(IEnumerable<string> values)
        {
            var sorted = new List<string>(values);
            sorted.Sort(StringComparer.Ordinal);
            var items = new List<JsonValue>();
            foreach (var value in sorted)
            {
                items.Add(JsonValue.FromString(value));
            }

            return JsonValue.NewArray(items);
        }
    }
}

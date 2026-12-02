using System;
using System.Collections.Generic;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Data.Json;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core.Save
{
    /// <summary>
    /// 進行状況（セーブデータ）と JSON の相互変換。
    /// 固定データは保存しない。IDだけを持ち、読み込み時に固定データ側と突き合わせる。
    /// </summary>
    public static class SaveSerializer
    {
        /// <summary>セーブデータの形式バージョン。形を変えたら上げる。</summary>
        public const int CurrentVersion = 1;

        public static string ToJson(GameProgress progress, bool indent = true)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var hands = new Dictionary<string, JsonValue>(StringComparer.Ordinal);
            foreach (var hand in JankenRule.AllHands())
            {
                var stats = progress.Stats[hand];
                hands[HandId.ToId(hand)] = JsonValue.NewObject(new Dictionary<string, JsonValue>(StringComparer.Ordinal)
                {
                    { "level", JsonValue.FromNumber(stats.Level) },
                    { "exp", JsonValue.FromNumber(stats.Exp) },
                    { "attack", JsonValue.FromNumber(stats.Attack) },
                    { "critical", JsonValue.FromNumber(stats.Critical) },
                    { "haste", JsonValue.FromNumber(stats.Haste) },
                });
            }

            var stats0 = new Dictionary<string, JsonValue>(StringComparer.Ordinal)
            {
                { "costCapacity", JsonValue.FromNumber(progress.Stats.CostCapacity) },
                { "maxHp", JsonValue.FromNumber(progress.Stats.MaxHp) },
                { "hands", JsonValue.NewObject(hands) },
            };

            var root = new Dictionary<string, JsonValue>(StringComparer.Ordinal)
            {
                { "version", JsonValue.FromNumber(CurrentVersion) },
                { "day", JsonValue.FromNumber(progress.Calendar.Day) },
                { "slot", JsonValue.FromString(progress.Calendar.Slot == TimeSlot.Day ? "day" : "night") },
                { "stats", JsonValue.NewObject(stats0) },
                { "flags", StringArray(progress.Flags) },
                { "firedEvents", StringArray(progress.FiredEventIds) },
                { "affection", IntMap(progress.Affection) },
                { "affectionUnlocked", StringArray(progress.AffectionUnlocked) },
                { "ownedWeapons", StringArray(progress.OwnedWeaponIds) },
                { "deck", StringArray(progress.DeckWeaponIds) },
                { "ownedAbilities", StringArray(progress.OwnedAbilityIds) },
                { "ability", progress.EquippedAbilityId == null ? JsonValue.Null : JsonValue.FromString(progress.EquippedAbilityId) },
                { "zukan", StringArray(progress.ZukanWeaponIds) },
            };

            return JsonWriter.Write(JsonValue.NewObject(root), indent);
        }

        public static GameProgress FromJson(string json, GameRules rules = null)
        {
            const string path = "セーブデータ";
            JsonValue root;
            try
            {
                root = JsonParser.Parse(json, path);
            }
            catch (JsonParseException e)
            {
                throw new DataLoadException(e.Message, path, e);
            }

            var version = JsonFields.OptionalInt(root, "version", path, 1);
            if (version > CurrentVersion)
            {
                throw new DataLoadException(
                    "このバージョンのゲームでは読めないセーブデータです（version " + version + "）。", path);
            }

            var progress = new GameProgress(rules);
            var day = JsonFields.OptionalInt(root, "day", path, 1);
            var slot = JsonFields.OptionalString(root, "slot", path, "day") == "night"
                ? TimeSlot.Night
                : TimeSlot.Day;
            progress.SetCalendar(new GameCalendar(rules, day, slot));

            var statsJson = JsonFields.ObjectMember(root, "stats", path);
            if (statsJson != null)
            {
                progress.Stats.CostCapacity = JsonFields.OptionalInt(statsJson, "costCapacity", path, 10);
                progress.Stats.MaxHp = JsonFields.OptionalInt(statsJson, "maxHp", path, 100);
                var handsJson = JsonFields.ObjectMember(statsJson, "hands", path);
                if (handsJson != null)
                {
                    foreach (var hand in JankenRule.AllHands())
                    {
                        var handJson = JsonFields.ObjectMember(handsJson, HandId.ToId(hand), path);
                        if (handJson == null)
                        {
                            continue;
                        }

                        var stats = progress.Stats[hand];
                        stats.Level = JsonFields.OptionalInt(handJson, "level", path, 1);
                        stats.Exp = JsonFields.OptionalInt(handJson, "exp", path);
                        stats.Attack = JsonFields.OptionalInt(handJson, "attack", path);
                        stats.Critical = JsonFields.OptionalInt(handJson, "critical", path);
                        stats.Haste = JsonFields.OptionalInt(handJson, "haste", path);
                    }
                }
            }

            AddAll(JsonFields.StringList(root, "flags", path), progress.Flags);
            AddAll(JsonFields.StringList(root, "firedEvents", path), progress.FiredEventIds);
            AddAll(JsonFields.StringList(root, "affectionUnlocked", path), progress.AffectionUnlocked);
            AddAll(JsonFields.StringList(root, "ownedWeapons", path), progress.OwnedWeaponIds);
            AddAll(JsonFields.StringList(root, "zukan", path), progress.ZukanWeaponIds);
            progress.DeckWeaponIds.AddRange(JsonFields.StringList(root, "deck", path));
            AddAll(JsonFields.StringList(root, "ownedAbilities", path), progress.OwnedAbilityIds);
            progress.EquippedAbilityId = JsonFields.OptionalString(root, "ability", path);

            foreach (var pair in JsonFields.IntMap(root, "affection", path))
            {
                progress.Affection[pair.Key] = pair.Value;
            }

            return progress;
        }

        private static void AddAll(IReadOnlyList<string> source, HashSet<string> target)
        {
            foreach (var item in source)
            {
                target.Add(item);
            }
        }

        private static JsonValue StringArray(IEnumerable<string> values)
        {
            var list = new List<string>();
            foreach (var value in values)
            {
                list.Add(value);
            }

            // 差分を読みやすくするため、保存時に並び順を安定させる。
            list.Sort(StringComparer.Ordinal);
            var items = new List<JsonValue>(list.Count);
            foreach (var value in list)
            {
                items.Add(JsonValue.FromString(value));
            }

            return JsonValue.NewArray(items);
        }

        private static JsonValue IntMap(IReadOnlyDictionary<string, int> map)
        {
            var members = new Dictionary<string, JsonValue>(StringComparer.Ordinal);
            foreach (var pair in map)
            {
                members[pair.Key] = JsonValue.FromNumber(pair.Value);
            }

            return JsonValue.NewObject(members);
        }
    }
}

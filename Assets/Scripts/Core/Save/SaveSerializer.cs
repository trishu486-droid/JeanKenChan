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
                });
            }

            var stats0 = new Dictionary<string, JsonValue>(StringComparer.Ordinal)
            {
                { "costCapacity", JsonValue.FromNumber(progress.Stats.CostCapacity) },
                { "maxHp", JsonValue.FromNumber(progress.Stats.MaxHp) },
                { "critical", JsonValue.FromNumber(progress.Stats.Critical) },
                { "hands", JsonValue.NewObject(hands) },
            };

            var root = new Dictionary<string, JsonValue>(StringComparer.Ordinal)
            {
                { "version", JsonValue.FromNumber(CurrentVersion) },
                { "playerName", progress.PlayerName == null ? JsonValue.Null : JsonValue.FromString(progress.PlayerName) },
                { "day", JsonValue.FromNumber(progress.Calendar.Day) },
                { "slot", JsonValue.FromString(progress.Calendar.Slot == TimeSlot.Day ? "day" : "night") },
                { "stats", JsonValue.NewObject(stats0) },
                { "flags", StringArray(progress.Flags) },
                { "firedEvents", StringArray(progress.FiredEventIds) },
                { "dateSubWeeks", StringArray(progress.DateSubWeeks) },
                { "affection", IntMap(progress.Affection) },
                { "affectionUnlocked", StringArray(progress.AffectionUnlocked) },
                { "ownedWeapons", StringArray(progress.OwnedWeaponIds) },
                { "deck", StringArray(progress.DeckWeaponIds) },
                { "autoDeck", JsonValue.FromBool(progress.AutoDeck) },
                { "ownedAbilities", StringArray(progress.OwnedAbilityIds) },
                { "ability", progress.EquippedAbilityId == null ? JsonValue.Null : JsonValue.FromString(progress.EquippedAbilityId) },
                { "zukan", StringArray(progress.ZukanWeaponIds) },
                { "memos", Memos(progress.Memos) },
                { "stamina", JsonValue.FromNumber(progress.Stamina) },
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

            // 名前の無い古いセーブは「主人公」のまま
            progress.PlayerName = PlayerNames.Clean(JsonFields.OptionalString(root, "playerName", path));

            var statsJson = JsonFields.ObjectMember(root, "stats", path);
            if (statsJson != null)
            {
                progress.Stats.CostCapacity = JsonFields.OptionalInt(statsJson, "costCapacity", path, 10);
                progress.Stats.MaxHp = JsonFields.OptionalInt(statsJson, "maxHp", path, 100);
                var oldCritical = 0;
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

                        // 古いセーブの手ごとの攻撃力・ヘイストは読まない。会心はいちばん高い手の値を全体の会心にする
                        oldCritical = Math.Max(oldCritical, JsonFields.OptionalInt(handJson, "critical", path));
                    }
                }

                progress.Stats.Critical = JsonFields.OptionalInt(statsJson, "critical", path, oldCritical);
            }

            // 体力の無い古いセーブ（2026-12-08 より前）は満タン
            progress.SetStamina(JsonFields.OptionalInt(root, "stamina", path, progress.StaminaMax));

            AddAll(JsonFields.StringList(root, "flags", path), progress.Flags);
            AddAll(JsonFields.StringList(root, "firedEvents", path), progress.FiredEventIds);
            AddAll(JsonFields.StringList(root, "dateSubWeeks", path), progress.DateSubWeeks);
            AddAll(JsonFields.StringList(root, "affectionUnlocked", path), progress.AffectionUnlocked);
            AddAll(JsonFields.StringList(root, "ownedWeapons", path), progress.OwnedWeaponIds);
            AddAll(JsonFields.StringList(root, "zukan", path), progress.ZukanWeaponIds);
            progress.DeckWeaponIds.AddRange(JsonFields.StringList(root, "deck", path));

            // autoDeck の無い古いセーブは、デッキが空なら「おまかせ」だった
            progress.AutoDeck = JsonFields.OptionalBool(root, "autoDeck", path, progress.DeckWeaponIds.Count == 0);
            AddAll(JsonFields.StringList(root, "ownedAbilities", path), progress.OwnedAbilityIds);
            progress.EquippedAbilityId = JsonFields.OptionalString(root, "ability", path);

            foreach (var pair in JsonFields.IntMap(root, "affection", path))
            {
                progress.Affection[pair.Key] = pair.Value;

                // 好感度が上がるとメーターが開くようにする前のセーブ（2026-12-07）でも、好感度のある子は出す
                if (pair.Value > 0 && progress.Calendar.Rules.IsHeroine(pair.Key))
                {
                    progress.AffectionUnlocked.Add(pair.Key);
                }
            }

            // カレンダーのメモ（"日": "文"。無い古いセーブは、メモなし）
            var memos = JsonFields.ObjectMember(root, "memos", path);
            if (memos != null)
            {
                foreach (var pair in memos.Members)
                {
                    if (int.TryParse(pair.Key, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var memoDay) &&
                        pair.Value.Kind == JsonKind.String)
                    {
                        progress.SetMemo(memoDay, pair.Value.AsString);
                    }
                }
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

        private static JsonValue Memos(IReadOnlyDictionary<int, string> memos)
        {
            var members = new Dictionary<string, JsonValue>(StringComparer.Ordinal);
            foreach (var pair in memos)
            {
                members[pair.Key.ToString(System.Globalization.CultureInfo.InvariantCulture)] = JsonValue.FromString(pair.Value);
            }

            return JsonValue.NewObject(members);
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

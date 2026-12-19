using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data.Json;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Minigame;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core.Data
{
    /// <summary>
    /// <see cref="IDataSource"/> から固定データを読み込む。
    /// 読み込みのあとに ID の相互参照を検証し、不備はまとめて1つの例外で報告する。
    /// </summary>
    public static class GameDatabaseLoader
    {
        public const string WeaponsFile = "weapons.json";
        public const string EventsFile = "events.json";
        public const string PlacesFile = "places.json";
        public const string EnemiesFile = "enemies.json";
        public const string CharactersFile = "characters.json";
        public const string AbilitiesFile = "abilities.json";
        public const string DatesFile = "dates.json";
        public const string MinigamesFile = "minigames.json";
        public const string DialoguesDirectory = "dialogues";

        public static GameDatabase Load(IDataSource source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            var weapons = LoadList(source, WeaponsFile, DataMappers.Weapon);
            var events = LoadList(source, EventsFile, DataMappers.Event);
            var places = LoadList(source, PlacesFile, DataMappers.Place);
            var enemies = LoadList(source, EnemiesFile, DataMappers.Enemy);
            var characters = LoadList(source, CharactersFile, DataMappers.Character);
            var abilities = LoadList(source, AbilitiesFile, DataMappers.Ability);
            var dates = LoadList(source, DatesFile, DataMappers.Date);
            var minigames = LoadList(source, MinigamesFile, DataMappers.Minigame);

            var dialogues = new List<DialogueDef>();
            foreach (var path in source.List(DialoguesDirectory))
            {
                var json = ParseFile(source, path);
                dialogues.Add(DataMappers.Dialogue(json, path));
            }

            var database = new GameDatabase(weapons, events, places, dialogues, enemies, characters, abilities, dates, minigames);
            Validate(database);
            return database;
        }

        private static List<T> LoadList<T>(IDataSource source, string path, Func<JsonValue, string, T> map)
        {
            var list = new List<T>();
            if (!source.Exists(path))
            {
                // 制作中はファイルが揃っていないこともあるので、空として扱う。
                return list;
            }

            var json = ParseFile(source, path);
            if (json.Kind != JsonKind.Array)
            {
                throw new DataLoadException("配列（[ ... ]）で書いてください。", path);
            }

            foreach (var item in json.Items)
            {
                list.Add(map(item, path));
            }

            return list;
        }

        private static JsonValue ParseFile(IDataSource source, string path)
        {
            var text = source.ReadText(path);
            try
            {
                return JsonParser.Parse(text, path);
            }
            catch (JsonParseException e)
            {
                throw new DataLoadException(e.Message, path, e);
            }
        }

        /// <summary>ID の相互参照を検証する。</summary>
        public static void Validate(GameDatabase database)
        {
            if (database == null)
            {
                throw new ArgumentNullException(nameof(database));
            }

            var errors = new List<string>();

            foreach (var enemy in database.EnemyList)
            {
                if (enemy.IntroSpeaker != null && database.CharacterList.Count > 0 && !database.Characters.ContainsKey(enemy.IntroSpeaker))
                {
                    errors.Add("対戦相手 " + enemy.Id + ": 紹介のひとことを言う人（introSpeaker）" + enemy.IntroSpeaker + " が characters.json にいません。");
                }
            }

            foreach (var def in database.EventList)
            {
                if (def.FollowUpBattleId != null &&
                    (def.HasBattle || def.DialogueId == null ||
                     (def.Timing != EventTiming.Visit && def.Timing != EventTiming.BeforeAction) ||
                     !database.Events.TryGetValue(def.FollowUpBattleId, out var followUp) ||
                     !followUp.HasBattle || followUp.EndsDay || followUp.Repeatable || followUp.FollowUpBattleId != null))
                {
                    errors.Add("イベント " + def.Id + ": followUpBattle には会話直後の一度きりの対戦を指定してください。");
                }

                if (def.WinFollowUpBattleId != null &&
                    (!def.HasBattle ||
                     !database.Events.TryGetValue(def.WinFollowUpBattleId, out var winFollowUp) ||
                     !winFollowUp.HasBattle || winFollowUp.EndsDay || winFollowUp.Repeatable ||
                     winFollowUp.WinFollowUpBattleId != null || winFollowUp.FollowUpBattleId != null))
                {
                    errors.Add("イベント " + def.Id + ": winFollowUpBattle には、バトルのあるイベントから続ける、一度きりの対戦を指定してください。");
                }

                foreach (var dialogueId in new[] { def.DialogueId, def.WinDialogueId, def.LoseDialogueId }.Concat(def.DialoguePool))
                {
                    if (dialogueId != null && !database.Dialogues.ContainsKey(dialogueId))
                    {
                        errors.Add("イベント " + def.Id + ": 会話 " + dialogueId + " がありません。");
                    }
                }

                if ((def.WinDialogueId != null || def.LoseDialogueId != null) && !def.HasBattle)
                {
                    errors.Add("イベント " + def.Id + ": バトルが無いのに winDialogueId / loseDialogueId があります。");
                }

                if (def.Place != null && !database.Places.ContainsKey(def.Place))
                {
                    errors.Add("イベント " + def.Id + ": ぶらつき先 " + def.Place + " がありません。");
                }

                if (def.PlayAs != null && !database.Enemies.ContainsKey(def.PlayAs))
                {
                    errors.Add("イベント " + def.Id + ": 操作するキャラ（playAs）" + def.PlayAs + " が enemies.json にいません。");
                }

                foreach (var enemyId in def.BattleEnemyIds.Concat(def.BattlePool))
                {
                    if (enemyId == GameDatabase.PlayerAsEnemyId)
                    {
                        if (def.PlayAs == null)
                        {
                            errors.Add("イベント " + def.Id + ": 相手の \"player\"（主人公）は、\"playAs\" のあるイベントにだけ書けます。");
                        }

                        continue;
                    }

                    if (!database.Enemies.ContainsKey(enemyId))
                    {
                        errors.Add("イベント " + def.Id + ": 対戦相手 " + enemyId + " がありません。");
                    }
                }

                foreach (var step in def.BattleGuide)
                {
                    if (database.CharacterList.Count > 0 && !database.Characters.ContainsKey(step.Speaker))
                    {
                        errors.Add("イベント " + def.Id + ": バトルの案内の話し手 " + step.Speaker + " が characters.json にいません。");
                    }
                }

                CheckGrantedWeapons(database, def.Effects, "イベント " + def.Id, errors);
                CheckGrantedWeapons(database, def.WinEffects, "イベント " + def.Id + " の勝ち", errors);
                CheckGrantedWeapons(database, def.LoseEffects, "イベント " + def.Id + " の負け", errors);
            }

            foreach (var enemy in database.EnemyList)
            {
                if (enemy.AbilityId != null && !database.Abilities.ContainsKey(enemy.AbilityId))
                {
                    errors.Add("対戦相手 " + enemy.Id + ": 特殊能力 " + enemy.AbilityId + " がありません。");
                }
            }

            foreach (var ability in database.AbilityList)
            {
                var obtain = ability.Obtain;
                if (obtain != null && obtain.Type == "levelUp")
                {
                    errors.Add("チャーム " + ability.Id + ": チャームはレベルアップでは手に入りません（イベントで渡してください）。");
                }
            }

            foreach (var weapon in database.WeaponList)
            {
                var obtain = weapon.Obtain;
                if (obtain?.EventId != null && !database.Events.ContainsKey(obtain.EventId))
                {
                    errors.Add("ウェポン " + weapon.Id + ": 入手イベント " + obtain.EventId + " がありません。");
                }
            }

            CheckPlaces(database, errors);
            CheckDates(database, errors);
            CheckSpeakers(database, errors);
            foreach (var dialogue in database.DialogueList)
            {
                foreach (var node in dialogue.Nodes)
                {
                    CheckJakecchiGuide(database, dialogue, node, errors);
                }
            }

            foreach (var enemy in database.EnemyList)
            {
                var specials = 0;
                foreach (var weaponId in enemy.DeckWeaponIds)
                {
                    if (!database.Weapons.TryGetValue(weaponId, out var weapon))
                    {
                        errors.Add("対戦相手 " + enemy.Id + ": ウェポン " + weaponId + " がありません。");
                    }
                    else if (weapon.Slot == WeaponSlot.Special)
                    {
                        specials++;
                    }
                }

                var extra = enemy.AbilityId != null && database.Abilities.TryGetValue(enemy.AbilityId, out var ability)
                    ? ability.ExtraSpecialSlots
                    : 0;
                if (specials > Deck.DefaultSpecialLimit + extra)
                {
                    errors.Add("対戦相手 " + enemy.Id + ": スペシャルアーツは " + (Deck.DefaultSpecialLimit + extra) +
                               " つまでです（" + specials + " つ入っています）。");
                }
            }

            foreach (var dialogue in database.DialogueList)
            {
                CheckDialogueLoops(dialogue, errors);
                foreach (var node in dialogue.Nodes)
                {
                    if (node.Next != null && dialogue.Find(node.Next) == null)
                    {
                        errors.Add("会話 " + dialogue.Id + ": ノード " + node.Id + " の next \"" + node.Next +
                                   "\" が見つかりません。");
                    }

                    if (!node.HasChoices)
                    {
                        continue;
                    }

                    foreach (var choice in node.Choices)
                    {
                        if (choice.Next != null && dialogue.Find(choice.Next) == null)
                        {
                            errors.Add("会話 " + dialogue.Id + ": ノード " + node.Id + " の選択肢の next \"" +
                                       choice.Next + "\" が見つかりません。");
                        }

                        CheckGrantedWeapons(
                            database, choice.Effects, "会話 " + dialogue.Id + " のノード " + node.Id, errors);
                    }
                }
            }

            if (errors.Count == 0)
            {
                return;
            }

            var message = new StringBuilder("データの参照に不備があります:");
            foreach (var error in errors)
            {
                message.Append("\n  - ").Append(error);
            }

            throw new DataLoadException(message.ToString());
        }

        /// <summary>
        /// 行き先の親エリアと、行き先を解放するフラグを確かめる。
        /// 誰も立てないフラグを解放条件にすると、その行き先には永久に行けない。
        /// </summary>
        private static void CheckPlaces(GameDatabase database, List<string> errors)
        {
            var settable = SettableFlags(database);
            foreach (var place in database.PlaceList)
            {
                if (!place.IsArea)
                {
                    if (!database.Places.TryGetValue(place.Parent, out var parent))
                    {
                        errors.Add("ぶらつき先 " + place.Id + ": エリア " + place.Parent + " がありません。");
                    }
                    else if (!parent.IsArea)
                    {
                        errors.Add("ぶらつき先 " + place.Id + ": " + place.Parent + " はエリアではありません（2段まで）。");
                    }
                }

                foreach (var flag in place.RequiredFlags)
                {
                    if (!settable.Contains(flag))
                    {
                        errors.Add("ぶらつき先 " + place.Id + ": 解放フラグ " + flag +
                                   " を立てるイベントがありません（永久に行けません）。");
                    }
                }
            }
        }

        /// <summary>デートの相手・行き先・会話と、デートのイベントの行き先を確かめる。</summary>
        private static void CheckDates(GameDatabase database, List<string> errors)
        {
            foreach (var date in database.DateList)
            {
                var name = "デート " + date.Heroine;
                if (database.CharacterList.Count > 0 && !database.Characters.ContainsKey(date.Heroine))
                {
                    errors.Add(name + ": 相手 " + date.Heroine + " が characters.json にいません。");
                }

                if (date.CallDialogueId != null && !database.Dialogues.ContainsKey(date.CallDialogueId))
                {
                    errors.Add(name + ": 電話の会話 " + date.CallDialogueId + " がありません。");
                }

                if (date.CallEndDialogueId != null && !database.Dialogues.ContainsKey(date.CallEndDialogueId))
                {
                    errors.Add(name + ": 電話を切る前の会話 " + date.CallEndDialogueId + " がありません。");
                }

                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var spot in date.Spots)
                {
                    if (!seen.Add(spot.Place))
                    {
                        errors.Add(name + ": 行き先 " + spot.Place + " が2回あります。");
                    }

                    if (!database.Places.ContainsKey(spot.Place))
                    {
                        errors.Add(name + ": 行き先 " + spot.Place + " が places.json にありません。");
                    }

                    if (spot.DialogueId != null && !database.Dialogues.ContainsKey(spot.DialogueId))
                    {
                        errors.Add(name + ": 行き先 " + spot.Place + " の会話 " + spot.DialogueId + " がありません。");
                    }
                }
            }

            foreach (var def in database.EventList)
            {
                if (def.Timing != EventTiming.Date)
                {
                    continue;
                }

                if (!database.Dates.TryGetValue(def.Heroine, out var date))
                {
                    errors.Add("イベント " + def.Id + ": " + def.Heroine + " とのデートが dates.json にありません。");
                }
                else if (def.Place != null && date.Spot(def.Place) == null)
                {
                    errors.Add("イベント " + def.Id + ": 行き先 " + def.Place + " は " + def.Heroine + " とのデートの行き先にありません。");
                }
            }
        }

        /// <summary>会話の話し手が characters.json にいるか確かめる。キャラ定義が無いときは確かめない。</summary>
        private static void CheckSpeakers(GameDatabase database, List<string> errors)
        {
            foreach (var minigame in database.MinigameList)
            {
                foreach (var piece in minigame.Pieces)
                {
                    if (database.CharacterList.Count > 0 &&
                        !database.Characters.ContainsKey(piece.Character))
                    {
                        errors.Add("ミニゲーム " + minigame.Id + ": ちび " + piece.Character + " が characters.json にいません。");
                    }
                }
            }

            if (database.CharacterList.Count == 0)
            {
                return;
            }

            foreach (var dialogue in database.DialogueList)
            {
                foreach (var node in dialogue.Nodes)
                {
                    if (!string.IsNullOrEmpty(node.Speaker) && !database.Characters.ContainsKey(node.Speaker))
                    {
                        errors.Add("会話 " + dialogue.Id + ": ノード " + node.Id + " の話し手 " + node.Speaker +
                                   " が characters.json にいません。");
                    }

                    if (node.Cast != null)
                    {
                        foreach (var entry in node.Cast)
                        {
                            var member = DialogueNode.CastId(entry);
                            if (!database.Characters.ContainsKey(member))
                            {
                                errors.Add("会話 " + dialogue.Id + ": ノード " + node.Id + " の並び（cast）の " + member +
                                           " が characters.json にいません。");
                            }
                        }
                    }

                    if (node.HasMinigame && !database.Minigames.ContainsKey(node.Minigame))
                    {
                        errors.Add("会話 " + dialogue.Id + ": ノード " + node.Id + " のミニゲーム " + node.Minigame +
                                   " が minigames.json にありません。");
                    }

                    if (!string.IsNullOrEmpty(node.Call) && node.Call != DialogueNode.CallEnd &&
                        !database.Characters.ContainsKey(node.Call))
                    {
                        errors.Add("会話 " + dialogue.Id + ": ノード " + node.Id + " の電話の相手 " + node.Call +
                                   " が characters.json にいません（\"call\" はキャラの id か \"end\"）。");
                    }
                }
            }
        }

        /// <summary>
        /// ジャケッチの案内の "id" が、あるチャーム・アーツか。アーツの id を書いて手や枠を省いたら、そのアーツの手と枠にする。
        /// </summary>
        private static void CheckJakecchiGuide(GameDatabase database, DialogueDef dialogue, DialogueNode node, List<string> errors)
        {
            foreach (var step in node.JakecchiGuide)
            {
                if (string.IsNullOrEmpty(step.Id))
                {
                    continue;
                }

                var where = "会話 " + dialogue.Id + ": ノード " + node.Id + " のジャケッチの案内";
                if (step.Task == JakecchiGuideTask.Charm)
                {
                    if (!database.Abilities.ContainsKey(step.Id))
                    {
                        errors.Add(where + "：チャーム " + step.Id + " がありません。");
                    }

                    continue;
                }

                if (!database.Weapons.TryGetValue(step.Id, out var weapon))
                {
                    errors.Add(where + "：アーツ " + step.Id + " がありません。");
                    continue;
                }

                if ((step.HandGiven && step.Hand != weapon.Hand) || (step.SlotGiven && step.Slot != weapon.Slot))
                {
                    errors.Add(where + "：アーツ " + step.Id + " は \"hand\" / \"slot\" の手や枠には入りません。");
                    continue;
                }

                step.Hand = weapon.Hand;
                step.Slot = weapon.Slot;
            }
        }

        /// <summary>イベントか会話の選択肢で立てられるフラグの一覧。</summary>
        private static HashSet<string> SettableFlags(GameDatabase database)
        {
            var flags = new HashSet<string>(StringComparer.Ordinal);
            foreach (var def in database.EventList)
            {
                AddFlags(def.Effects, flags);
                AddFlags(def.WinEffects, flags);
                AddFlags(def.LoseEffects, flags);
            }

            foreach (var dialogue in database.DialogueList)
            {
                foreach (var node in dialogue.Nodes)
                {
                    if (!node.HasChoices)
                    {
                        continue;
                    }

                    foreach (var choice in node.Choices)
                    {
                        AddFlags(choice.Effects, flags);
                    }
                }
            }

            return flags;
        }

        private static void AddFlags(EventEffects effects, HashSet<string> flags)
        {
            if (effects?.SetFlags == null)
            {
                return;
            }

            foreach (var flag in effects.SetFlags)
            {
                flags.Add(flag);
            }
        }

        /// <summary>
        /// 選択肢を挟まずに進み続けると同じノードに戻ってくる会話を見つける。
        /// 「分岐の片方が定義順で次に流れて、そこから戻る」書き間違いは、
        /// 遊んでいると会話が終わらなくなるので、読み込み時に止める。
        /// </summary>
        private static void CheckDialogueLoops(DialogueDef dialogue, List<string> errors)
        {
            foreach (var start in dialogue.Nodes)
            {
                var seen = new HashSet<string>(StringComparer.Ordinal);
                var node = start;
                while (node != null && seen.Add(node.Id))
                {
                    if (node.IsEnd || node.HasChoices)
                    {
                        node = null;
                        break;
                    }

                    if (!string.IsNullOrEmpty(node.Next))
                    {
                        node = dialogue.Find(node.Next);
                        continue;
                    }

                    var index = dialogue.IndexOf(node);
                    node = index >= 0 && index + 1 < dialogue.Nodes.Count ? dialogue.Nodes[index + 1] : null;
                }

                if (node != null)
                {
                    errors.Add("会話 " + dialogue.Id + ": ノード " + start.Id +
                               " から進むと会話が終わりません（" + node.Id + " に戻ってきます）。" +
                               "終わりのノードには \"end\": true を付けてください。");
                    break;
                }
            }
        }

        private static void CheckGrantedWeapons(
            GameDatabase database,
            EventEffects effects,
            string label,
            List<string> errors)
        {
            if (effects?.GrantWeaponIds == null)
            {
                return;
            }

            foreach (var weaponId in effects.GrantWeaponIds)
            {
                if (!database.Weapons.ContainsKey(weaponId))
                {
                    errors.Add(label + ": ウェポン " + weaponId + " がありません。");
                }
            }

            foreach (var abilityId in effects.GrantAbilityIds ?? Array.Empty<string>())
            {
                if (!database.Abilities.ContainsKey(abilityId))
                {
                    errors.Add(label + ": 特殊能力 " + abilityId + " がありません。");
                }
            }

            if (effects.EvolveAbilityIds != null)
            {
                foreach (var pair in effects.EvolveAbilityIds)
                {
                    foreach (var abilityId in new[] { pair.Key, pair.Value })
                    {
                        if (!database.Abilities.ContainsKey(abilityId))
                        {
                            errors.Add(label + ": 特殊能力 " + abilityId + " がありません（evolveAbilities）。");
                        }
                    }
                }
            }
        }
    }
}

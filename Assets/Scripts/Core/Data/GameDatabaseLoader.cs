using System;
using System.Collections.Generic;
using System.Text;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data.Json;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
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

            var dialogues = new List<DialogueDef>();
            foreach (var path in source.List(DialoguesDirectory))
            {
                var json = ParseFile(source, path);
                dialogues.Add(DataMappers.Dialogue(json, path));
            }

            var database = new GameDatabase(weapons, events, places, dialogues, enemies);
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

            foreach (var def in database.EventList)
            {
                if (def.DialogueId != null && !database.Dialogues.ContainsKey(def.DialogueId))
                {
                    errors.Add("イベント " + def.Id + ": 会話 " + def.DialogueId + " がありません。");
                }

                if (def.Place != null && !database.Places.ContainsKey(def.Place))
                {
                    errors.Add("イベント " + def.Id + ": ぶらつき先 " + def.Place + " がありません。");
                }

                if (def.BattleEnemyId != null && !database.Enemies.ContainsKey(def.BattleEnemyId))
                {
                    errors.Add("イベント " + def.Id + ": 対戦相手 " + def.BattleEnemyId + " がありません。");
                }

                CheckGrantedWeapons(database, def.Effects, "イベント " + def.Id, errors);
            }

            foreach (var weapon in database.WeaponList)
            {
                var obtain = weapon.Obtain;
                if (obtain?.EventId != null && !database.Events.ContainsKey(obtain.EventId))
                {
                    errors.Add("ウェポン " + weapon.Id + ": 入手イベント " + obtain.EventId + " がありません。");
                }
            }

            foreach (var enemy in database.EnemyList)
            {
                foreach (var weaponId in enemy.DeckWeaponIds)
                {
                    if (!database.Weapons.ContainsKey(weaponId))
                    {
                        errors.Add("対戦相手 " + enemy.Id + ": ウェポン " + weaponId + " がありません。");
                    }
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
        }
    }
}

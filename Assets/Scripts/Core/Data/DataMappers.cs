using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data.Json;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Minigame;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core.Data
{
    /// <summary>JSON から固定データのクラスへ変換する。</summary>
    public static class DataMappers
    {
        /// <summary>"timePass"：true（すずの動きは画面で選ぶ）か、動きの名前（TimePassMotions）。</summary>
        private static (bool, string) TimePass(JsonValue nodeJson, string path)
        {
            var value = nodeJson["timePass"];
            if (value == null || value.IsNull)
            {
                return (false, null);
            }

            if (value.Kind == JsonKind.Bool)
            {
                return (value.AsBool, null);
            }

            if (value.Kind == JsonKind.String && IsTimePassMotion(value.AsString))
            {
                return (true, value.AsString);
            }

            throw new DataLoadException("\"timePass\" は true か、すずの動きの名前（" + string.Join("・", TimePassMotions.All) + "）にしてください。", path);
        }

        private static bool IsTimePassMotion(string name)
        {
            foreach (var motion in TimePassMotions.All)
            {
                if (motion == name)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>"battleGuide": [{ "enemyHand": "gu", "text": "…", "speaker": "aki" }, …]。</summary>
        private static IReadOnlyList<BattleGuideStep> BattleGuide(JsonValue json, string path)
        {
            var steps = new List<BattleGuideStep>();
            var members = JsonFields.ArrayMembers(json, "battleGuide", path);
            for (var i = 0; i < members.Count; i++)
            {
                var stepPath = path + " battleGuide[" + i + "]";
                steps.Add(new BattleGuideStep
                {
                    EnemyHand = ParseHand(JsonFields.RequiredString(members[i], "enemyHand", stepPath), stepPath, "enemyHand"),
                    Speaker = JsonFields.OptionalString(members[i], "speaker", stepPath, "aki"),
                    Text = JsonFields.OptionalString(members[i], "text", stepPath),
                });
            }

            return steps;
        }

        /// <summary>
        /// 会話のノードの "jakecchiGuide": [{ "task": "charm" }, { "task": "art", "hand": "gu", "slot": "main", "text": "…" }, { "task": "close" }]。
        /// </summary>
        private static IReadOnlyList<JakecchiGuideStep> JakecchiGuide(JsonValue json, string path)
        {
            var steps = new List<JakecchiGuideStep>();
            var members = JsonFields.ArrayMembers(json, "jakecchiGuide", path);
            for (var i = 0; i < members.Count; i++)
            {
                var stepPath = path + " jakecchiGuide[" + i + "]";
                var taskId = JsonFields.RequiredString(members[i], "task", stepPath);
                JakecchiGuideTask task;
                switch (taskId)
                {
                    case "charm":
                        task = JakecchiGuideTask.Charm;
                        break;
                    case "art":
                        task = JakecchiGuideTask.Art;
                        break;
                    case "close":
                        task = JakecchiGuideTask.Close;
                        break;
                    default:
                        throw new DataLoadException(
                            "\"task\" は charm / art / close のいずれかにしてください（指定値: " + taskId + "）。", stepPath);
                }

                var step = new JakecchiGuideStep
                {
                    Task = task,
                    Id = JsonFields.OptionalString(members[i], "id", stepPath),
                    Speaker = JsonFields.OptionalString(members[i], "speaker", stepPath, "aki"),
                    Text = JsonFields.OptionalString(members[i], "text", stepPath),
                    SelectText = JsonFields.OptionalString(members[i], "selectText", stepPath),
                    DoneText = JsonFields.OptionalString(members[i], "doneText", stepPath),
                };

                if (task == JakecchiGuideTask.Close && (step.Id != null || step.SelectText != null || step.DoneText != null))
                {
                    throw new DataLoadException("\"close\" の歩に書けるのは \"text\" と \"speaker\" だけです。", stepPath);
                }

                var handId = JsonFields.OptionalString(members[i], "hand", stepPath);
                var slotId = JsonFields.OptionalString(members[i], "slot", stepPath);
                if (task != JakecchiGuideTask.Art && (handId != null || slotId != null))
                {
                    throw new DataLoadException("\"hand\" と \"slot\" は \"task\": \"art\" の歩にだけ書けます。", stepPath);
                }

                if (handId != null)
                {
                    step.Hand = ParseHand(handId, stepPath);
                    step.HandGiven = true;
                }

                if (slotId != null)
                {
                    if (!WeaponSlotId.TryParse(slotId, out var slot))
                    {
                        throw new DataLoadException(
                            "\"slot\" は main / sub / special のいずれかにしてください（指定値: " + slotId + "）。", stepPath);
                    }

                    step.Slot = slot;
                    step.SlotGiven = true;
                }

                steps.Add(step);
            }

            return steps;
        }

        public static Hand ParseHand(string id, string path, string field = "hand")
        {
            if (!HandId.TryParse(id, out var hand))
            {
                throw new DataLoadException(
                    "\"" + field + "\" は gu / choki / pa のいずれかにしてください（指定値: " + id + "）。", path);
            }

            return hand;
        }

        public static TimeSlot ParseTimeSlot(string id, string path, string field = "timeSlot")
        {
            switch (id)
            {
                case "day":
                    return TimeSlot.Day;
                case "night":
                    return TimeSlot.Night;
                default:
                    throw new DataLoadException(
                        "\"" + field + "\" は day / night のいずれかにしてください（指定値: " + id + "）。", path);
            }
        }

        public static WeaponDef Weapon(JsonValue json, string path)
        {
            var id = JsonFields.RequiredString(json, "id", path);
            var itemPath = path + " [" + id + "]";
            var slotId = JsonFields.RequiredString(json, "slot", itemPath);
            if (!WeaponSlotId.TryParse(slotId, out var slot))
            {
                throw new DataLoadException(
                    "\"slot\" は main / sub / special のいずれかにしてください（指定値: " + slotId + "）。", itemPath);
            }

            var weapon = new WeaponDef
            {
                Id = id,
                Hand = ParseHand(JsonFields.RequiredString(json, "hand", itemPath), itemPath),
                Slot = slot,
                Name = JsonFields.RequiredString(json, "name", itemPath),
                Cost = JsonFields.OptionalInt(json, "cost", itemPath),
                Power = JsonFields.OptionalInt(json, "power", itemPath),
                Cooldown = JsonFields.OptionalInt(json, "cooldown", itemPath),
                GaugeCost = JsonFields.OptionalInt(json, "gaugeCost", itemPath),
                Effects = WeaponEffects(json, itemPath),
                Obtain = Obtain(JsonFields.ObjectMember(json, "obtain", itemPath), itemPath),
            };

            if (weapon.Cost < 0)
            {
                throw new DataLoadException("\"cost\" は 0 以上にしてください。", itemPath);
            }

            if (weapon.Slot == WeaponSlot.Sub && weapon.Cooldown <= 0)
            {
                throw new DataLoadException("サブウェポンには 1 以上の \"cooldown\" が必要です。", itemPath);
            }

            return weapon;
        }

        public static AbilityDef Ability(JsonValue json, string path)
        {
            var id = JsonFields.RequiredString(json, "id", path);
            var itemPath = path + " [" + id + "]";
            var triggerId = JsonFields.RequiredString(json, "trigger", itemPath);
            if (!AbilityTriggers.TryGetValue(triggerId, out var trigger))
            {
                throw new DataLoadException(
                    "\"trigger\" が分かりません（\"" + triggerId + "\"）。使えるのは " +
                    string.Join(" / ", AbilityTriggers.Keys) + "。", itemPath);
            }

            var ability = new AbilityDef
            {
                Id = id,
                Name = JsonFields.RequiredString(json, "name", itemPath),
                Description = JsonFields.OptionalString(json, "description", itemPath, ""),
                Cost = JsonFields.OptionalInt(json, "cost", itemPath),
                Trigger = trigger,
                Amount = JsonFields.OptionalInt(json, "amount", itemPath),
                Percent = JsonFields.OptionalInt(json, "percent", itemPath),
                Max = JsonFields.OptionalInt(json, "max", itemPath),
                ExtraSpecialSlots = JsonFields.OptionalInt(json, "extraSpecialSlots", itemPath),
                RefillAfterSpecial = JsonFields.OptionalInt(json, "refillAfterSpecial", itemPath),
                Obtain = Obtain(JsonFields.ObjectMember(json, "obtain", itemPath), itemPath),
            };

            if (ability.Cost < 0)
            {
                throw new DataLoadException("\"cost\" は 0 以上にしてください。", itemPath);
            }

            if (ability.Trigger == AbilityTrigger.RandomCharms && (ability.Amount < 1 || ability.Amount > 5))
            {
                throw new DataLoadException("\"randomCharms\" の \"amount\"（いくつ発動するか）は 1〜5 にしてください。", itemPath);
            }

            if (ability.ExtraSpecialSlots < 0 || ability.ExtraSpecialSlots > 2)
            {
                throw new DataLoadException("\"extraSpecialSlots\" は 0〜2 にしてください（スペシャルアーツは手の数の3つまで）。", itemPath);
            }

            return ability;
        }

        private static readonly Dictionary<string, AbilityTrigger> AbilityTriggers =
            new Dictionary<string, AbilityTrigger>(StringComparer.Ordinal)
            {
                { "drawHeal", AbilityTrigger.DrawHeal },
                { "drawGauge", AbilityTrigger.DrawGauge },
                { "comeback", AbilityTrigger.Comeback },
                { "afterDraw", AbilityTrigger.AfterDraw },
                { "firstStrike", AbilityTrigger.FirstStrike },
                { "lowHpPower", AbilityTrigger.LowHpPower },
                { "streak", AbilityTrigger.Streak },
                { "criticalUp", AbilityTrigger.CriticalUp },
                { "winHeal", AbilityTrigger.WinHeal },
                { "loseGuard", AbilityTrigger.LoseGuard },
                { "startGauge", AbilityTrigger.StartGauge },
                { "randomCharms", AbilityTrigger.RandomCharms },
                { "lastStand", AbilityTrigger.LastStand },
            };

        private static IReadOnlyList<WeaponEffect> WeaponEffects(JsonValue json, string path)
        {
            var members = JsonFields.ArrayMembers(json, "effects", path);
            if (members.Count == 0)
            {
                return Array.Empty<WeaponEffect>();
            }

            var effects = new List<WeaponEffect>(members.Count);
            foreach (var member in members)
            {
                var typeId = JsonFields.RequiredString(member, "type", path);
                var type = ParseEffectType(typeId, path);
                var targetHandId = JsonFields.OptionalString(member, "targetHand", path);
                Hand? targetHand = targetHandId == null ? (Hand?)null : ParseHand(targetHandId, path, "targetHand");
                effects.Add(new WeaponEffect(
                    type,
                    JsonFields.OptionalInt(member, "amount", path),
                    JsonFields.OptionalInt(member, "duration", path),
                    targetHand));
            }

            return effects;
        }

        private static WeaponEffectType ParseEffectType(string id, string path)
        {
            switch (id)
            {
                case "attackBuff":
                    return WeaponEffectType.AttackBuff;
                case "sealHand":
                    return WeaponEffectType.SealHand;
                case "gaugeGain":
                    return WeaponEffectType.GaugeGain;
                case "heal":
                    return WeaponEffectType.Heal;
                default:
                    throw new DataLoadException(
                        "\"effects[].type\" は attackBuff / sealHand / gaugeGain / heal のいずれかにしてください" +
                        "（指定値: " + id + "）。", path);
            }
        }

        private static WeaponObtain Obtain(JsonValue json, string path)
        {
            if (json == null)
            {
                // 書き忘れた強い技が初日から手に入らないよう、書いていなければ「入手しない」扱いにする
                // （対戦相手だけが使う技はこれでよい）
                return new WeaponObtain { Type = "none" };
            }

            var handId = JsonFields.OptionalString(json, "hand", path);
            return new WeaponObtain
            {
                Type = JsonFields.OptionalString(json, "type", path, "none"),
                Hand = handId == null ? (Hand?)null : ParseHand(handId, path),
                Level = JsonFields.OptionalInt(json, "level", path),
                EventId = JsonFields.OptionalString(json, "eventId", path),
            };
        }

        public static EventDef Event(JsonValue json, string path)
        {
            var id = JsonFields.RequiredString(json, "id", path);
            var itemPath = path + " [" + id + "]";
            var timeSlotId = JsonFields.OptionalString(json, "timeSlot", itemPath);
            var def = new EventDef
            {
                Id = id,
                Type = JsonFields.OptionalString(json, "type", itemPath, "story"),
                Heroine = JsonFields.OptionalString(json, "heroine", itemPath),
                Place = JsonFields.OptionalString(json, "place", itemPath),
                TimeSlot = timeSlotId == null ? (TimeSlot?)null : ParseTimeSlot(timeSlotId, itemPath),
                Timing = ParseTiming(JsonFields.OptionalString(json, "timing", itemPath), itemPath),
                EndsDay = JsonFields.OptionalBool(json, "endsDay", itemPath),
                FollowUpBattleId = JsonFields.OptionalString(json, "followUpBattle", itemPath),
                WinFollowUpBattleId = JsonFields.OptionalString(json, "winFollowUpBattle", itemPath),
                Weekdays = ParseWeekdays(JsonFields.StringList(json, "weekdays", itemPath), itemPath),
                DayMin = JsonFields.OptionalInt(json, "dayMin", itemPath, 1),
                DayMax = JsonFields.OptionalInt(json, "dayMax", itemPath, int.MaxValue),
                EveryDays = JsonFields.OptionalInt(json, "everyDays", itemPath, 1),
                Priority = JsonFields.OptionalInt(json, "priority", itemPath),
                ByAffection = JsonFields.OptionalBool(json, "byAffection", itemPath),
                DialogueId = JsonFields.OptionalString(json, "dialogueId", itemPath),
                DialoguePool = JsonFields.StringList(json, "dialoguePool", itemPath),
                WinDialogueId = JsonFields.OptionalString(json, "winDialogueId", itemPath),
                LoseDialogueId = JsonFields.OptionalString(json, "loseDialogueId", itemPath),
                BattleEnemyIds = BattleSequence(json, itemPath),
                BattlePool = JsonFields.StringList(json, "battlePool", itemPath),
                BattleMusic = JsonFields.OptionalString(json, "battleMusic", itemPath),
                PlayAs = JsonFields.OptionalString(json, "playAs", itemPath),
                BattleGuide = BattleGuide(json, itemPath),
                WinEffects = Effects(JsonFields.ObjectMember(json, "onWin", itemPath), itemPath),
                LoseEffects = Effects(JsonFields.ObjectMember(json, "onLose", itemPath), itemPath),
                Repeatable = JsonFields.OptionalBool(json, "repeatable", itemPath),
                GameOverOnLose = JsonFields.OptionalBool(json, "gameOverOnLose", itemPath),
                Conditions = Conditions(JsonFields.ObjectMember(json, "conditions", itemPath), itemPath),
                Effects = Effects(JsonFields.ObjectMember(json, "effects", itemPath), itemPath),
            };

            if (def.BattleMusic != null && !def.HasBattle)
            {
                throw new DataLoadException("\"battleMusic\" はバトルのあるイベントにだけ書けます。", itemPath);
            }

            if (def.IsDateSub && (def.Timing != EventTiming.Date || def.Heroine == null || def.Repeatable || def.HasBattle))
            {
                throw new DataLoadException(
                    "デートの小さいイベント（\"type\": \"dateSub\"）は \"timing\": \"date\" と \"heroine\" が要ります（くり返し・バトルは無し）。", itemPath);
            }

            if (def.PlayAs != null && !def.HasBattle)
            {
                throw new DataLoadException("\"playAs\" はバトルのあるイベントにだけ書けます。", itemPath);
            }

            if (def.BattleGuide.Count > 0 && !def.HasBattle)
            {
                throw new DataLoadException("\"battleGuide\" はバトルのあるイベントにだけ書けます。", itemPath);
            }

            if (def.DayMin > def.DayMax)
            {
                throw new DataLoadException("\"dayMin\" が \"dayMax\" を超えています。", itemPath);
            }

            if (def.EveryDays < 1)
            {
                throw new DataLoadException("\"everyDays\" は1以上で書きます。", itemPath);
            }

            if (def.ByAffection && string.IsNullOrEmpty(def.Heroine))
            {
                throw new DataLoadException("\"byAffection\" を使うときは \"heroine\" も書きます。", itemPath);
            }

            if (def.DialogueId != null && def.DialoguePool.Count > 0)
            {
                throw new DataLoadException("\"dialogueId\" と \"dialoguePool\" は同時に使えません。", itemPath);
            }

            if (def.BattleEnemyIds.Count > 0 && def.BattlePool.Count > 0)
            {
                throw new DataLoadException("\"battle\"/\"battles\" と \"battlePool\" は同時に使えません。", itemPath);
            }

            if (def.Timing != EventTiming.Visit && def.Timing != EventTiming.Date && def.Place != null)
            {
                throw new DataLoadException("行動の前後に起きるイベントには \"place\" を書けません。", itemPath);
            }

            if (def.Timing == EventTiming.Date && string.IsNullOrEmpty(def.Heroine))
            {
                throw new DataLoadException("デートのイベント（\"timing\": \"date\"）には \"heroine\" が要ります。", itemPath);
            }

            if (def.EndsDay && def.Timing != EventTiming.BeforeAction)
            {
                throw new DataLoadException("\"endsDay\" は \"timing\": \"before\" のイベントにだけ書けます。", itemPath);
            }

            return def;
        }

        private static readonly string[] WeekdayIds = { "mon", "tue", "wed", "thu", "fri", "sat", "sun" };

        private static IReadOnlyList<int> ParseWeekdays(IReadOnlyList<string> ids, string path)
        {
            var list = new List<int>();
            foreach (var id in ids)
            {
                var index = Array.IndexOf(WeekdayIds, id);
                if (index < 0)
                {
                    throw new DataLoadException(
                        "\"weekdays\" は mon / tue / wed / thu / fri / sat / sun で書きます（\"" + id + "\"）。", path);
                }

                list.Add(index);
            }

            return list;
        }

        private static EventTiming ParseTiming(string id, string path)
        {
            switch (id)
            {
                case null:
                case "visit":
                    return EventTiming.Visit;
                case "before":
                    return EventTiming.BeforeAction;
                case "after":
                    return EventTiming.AfterAction;
                case "date":
                    return EventTiming.Date;
                default:
                    throw new DataLoadException(
                        "\"timing\" は \"before\" / \"visit\" / \"after\" / \"date\" のどれかです（\"" + id + "\"）。", path);
            }
        }

        /// <summary>"battle"（1人）と "battles"（連戦）を、戦う順の一覧にまとめる。</summary>
        private static IReadOnlyList<string> BattleSequence(JsonValue json, string path)
        {
            var list = new List<string>();
            var single = JsonFields.OptionalString(json, "battle", path);
            if (single != null)
            {
                list.Add(single);
            }

            list.AddRange(JsonFields.StringList(json, "battles", path));
            return list;
        }

        private static EventConditions Conditions(JsonValue json, string path)
        {
            if (json == null)
            {
                return new EventConditions();
            }

            return new EventConditions
            {
                FlagsRequired = JsonFields.StringList(json, "flagsRequired", path),
                FlagsForbidden = JsonFields.StringList(json, "flagsForbidden", path),
                AffectionMin = JsonFields.OptionalNullableInt(json, "affectionMin", path),
            };
        }

        /// <summary>minigames.json の1件（落としてくっつけるミニゲーム）。</summary>
        public static MinigameDef Minigame(JsonValue json, string path)
        {
            var id = JsonFields.RequiredString(json, "id", path);
            var itemPath = path + " ミニゲーム \"" + id + "\"";
            var pieces = new List<MinigamePiece>();
            foreach (var pieceJson in JsonFields.ArrayMembers(json, "pieces", itemPath))
            {
                var piece = new MinigamePiece
                {
                    Character = JsonFields.RequiredString(pieceJson, "character", itemPath),
                    Size = JsonFields.RequiredInt(pieceJson, "size", itemPath),
                };
                if (piece.Size <= 0 || (pieces.Count > 0 && piece.Size <= pieces[pieces.Count - 1].Size))
                {
                    throw new DataLoadException("ちびは小さい順に並べてください（\"size\" は 1 以上で、だんだん大きく）。", itemPath);
                }

                pieces.Add(piece);
            }

            if (pieces.Count < 2)
            {
                throw new DataLoadException("ちびは2つ以上書いてください。", itemPath);
            }

            var dropCount = JsonFields.RequiredInt(json, "dropCount", itemPath);
            if (dropCount < 1 || dropCount > pieces.Count)
            {
                throw new DataLoadException("\"dropCount\" は 1 〜 ちびの数にしてください。", itemPath);
            }

            var ranks = new List<MinigameRank>();
            foreach (var rankJson in JsonFields.ArrayMembers(json, "ranks", itemPath))
            {
                var rank = new MinigameRank
                {
                    Id = JsonFields.RequiredString(rankJson, "id", itemPath),
                    MinPiece = JsonFields.RequiredInt(rankJson, "minPiece", itemPath),
                    Flag = JsonFields.OptionalString(rankJson, "flag", itemPath),
                    Effects = Effects(JsonFields.ObjectMember(rankJson, "effects", itemPath), itemPath),
                };
                if (rank.MinPiece < 0 || rank.MinPiece >= pieces.Count || (ranks.Count > 0 && rank.MinPiece <= ranks[ranks.Count - 1].MinPiece))
                {
                    throw new DataLoadException("ランクの \"minPiece\" は、ちびの番号（0 から）で、低い順に並べてください。", itemPath);
                }

                ranks.Add(rank);
            }

            return new MinigameDef
            {
                Id = id,
                Name = JsonFields.RequiredString(json, "name", itemPath),
                Pieces = pieces,
                DropCount = dropCount,
                LimitLine = JsonFields.OptionalInt(json, "limitLine", itemPath, 85),
                Ranks = ranks,
            };
        }

        public static EventEffects Effects(JsonValue json, string path)
        {
            if (json == null)
            {
                return new EventEffects();
            }

            return new EventEffects
            {
                SetFlags = JsonFields.StringList(json, "setFlags", path),
                ClearFlags = JsonFields.StringList(json, "clearFlags", path),
                UnlockAffectionMeter = JsonFields.OptionalString(json, "unlockAffectionMeter", path),
                Affection = JsonFields.IntMap(json, "affection", path),
                GrantWeaponIds = JsonFields.StringList(json, "grantWeapons", path),
                GrantAbilityIds = JsonFields.StringList(json, "grantAbilities", path),
                EvolveAbilityIds = JsonFields.StringMap(json, "evolveAbilities", path),
                EvolveOnlyIfEquipped = JsonFields.OptionalBool(json, "evolveOnlyIfEquipped", path),
                Trains = TrainEffects(json, path),
                Stamina = JsonFields.OptionalInt(json, "stamina", path),
            };
        }

        /// <summary>"train" はオブジェクト1つでも、その配列でもよい。</summary>
        private static IReadOnlyList<TrainEffect> TrainEffects(JsonValue owner, string path)
        {
            var value = owner["train"];
            if (value == null || value.IsNull)
            {
                return Array.Empty<TrainEffect>();
            }

            var items = value.Kind == JsonKind.Array ? value.Items : new[] { value };
            var list = new List<TrainEffect>();
            foreach (var item in items)
            {
                if (item.Kind != JsonKind.Object)
                {
                    throw new DataLoadException("\"train\" はオブジェクトか、その配列にしてください。", path);
                }

                var hand = JsonFields.OptionalString(item, "hand", path);
                if (hand != null && hand != TrainEffect.TopHand && !HandId.TryParse(hand, out _))
                {
                    throw new DataLoadException(
                        "\"train\" の \"hand\" は gu / choki / pa / top のいずれかにしてください（指定値: " + hand + "）。", path);
                }

                list.Add(new TrainEffect { Hand = hand, Gain = TrainGain(item, path) });
            }

            return list;
        }

        private static TrainingGain TrainGain(JsonValue json, string path)
        {
            return new TrainingGain
            {
                Exp = JsonFields.OptionalInt(json, "exp", path),
                Critical = JsonFields.OptionalInt(json, "critical", path),
                Cost = JsonFields.OptionalInt(json, "cost", path),
            };
        }

        public static EnemyDef Enemy(JsonValue json, string path)
        {
            var id = JsonFields.RequiredString(json, "id", path);
            var itemPath = path + " [" + id + "]";
            var hands = new Dictionary<Hand, HandStats>();
            var handsJson = JsonFields.ObjectMember(json, "hands", itemPath);
            var oldCritical = 0;
            if (handsJson != null)
            {
                foreach (var pair in handsJson.Members)
                {
                    var hand = ParseHand(pair.Key, itemPath, "hands");
                    var level = JsonFields.OptionalInt(pair.Value, "level", itemPath, 0);
                    if (level <= 0)
                    {
                        // 古い形（手ごとの attack だけ）のデータは、同じくらいのダメージになるレベルに直して読む。
                        // スマホ側でレベルの形に直したら、この読みかえは要らなくなる
                        var attack = JsonFields.OptionalInt(pair.Value, "attack", itemPath);
                        level = Math.Max(1, (attack + LevelCurve.AttackPerLevel / 2) / LevelCurve.AttackPerLevel);
                    }

                    hands[hand] = new HandStats { Level = level };
                    oldCritical = Math.Max(oldCritical, JsonFields.OptionalInt(pair.Value, "critical", itemPath));
                }
            }

            return new EnemyDef
            {
                Id = id,
                Name = JsonFields.RequiredString(json, "name", itemPath),
                MaxHp = JsonFields.OptionalInt(json, "maxHp", itemPath, 100),
                Hands = hands,
                // 会心は全体で1つ。古い形（手ごとの critical）なら、いちばん高い手の値を使う
                Critical = JsonFields.OptionalInt(json, "critical", itemPath, oldCritical),
                DeckWeaponIds = JsonFields.StringList(json, "deck", itemPath),
                Strategy = JsonFields.OptionalString(json, "strategy", itemPath, "simple"),
                AbilityId = JsonFields.OptionalString(json, "ability", itemPath),
                Barks = Barks(json, itemPath),
                BarkCharacterId = JsonFields.OptionalString(json, "barkCharacter", itemPath),
                Title = JsonFields.OptionalString(json, "title", itemPath),
            };
        }

        /// <summary>
        /// 対戦相手の "barks": { "start": ["…", { "text": "…", "face": "angry" }], "hit": [...] } と
        /// "barkFaces": { "all": "blank", "hurt": "angry" }。
        /// </summary>
        private static EnemyBarks Barks(JsonValue json, string path)
        {
            var barksJson = JsonFields.ObjectMember(json, "barks", path);
            var faces = JsonFields.StringMap(json, "barkFaces", path);
            foreach (var key in faces.Keys)
            {
                if (key != BattleBarks.AllFaces && !BattleBarks.TryParse(key, out _))
                {
                    throw new DataLoadException("\"barkFaces\" の場面 " + key + " はありません（" + BattleBarks.AllFaces + " / " +
                        string.Join(" / ", BattleBarks.SituationNames) + "）。", path);
                }
            }

            if (barksJson == null)
            {
                return faces.Count == 0 ? EnemyBarks.Empty : new EnemyBarks { Faces = faces };
            }

            var lines = new Dictionary<BarkSituation, IReadOnlyList<BarkLine>>();
            foreach (var pair in barksJson.Members)
            {
                if (!BattleBarks.TryParse(pair.Key, out var situation))
                {
                    throw new DataLoadException("\"barks\" の場面 " + pair.Key + " はありません（" +
                        string.Join(" / ", BattleBarks.SituationNames) + "）。", path);
                }

                var linePath = path + " barks." + pair.Key;
                if (pair.Value.Kind != JsonKind.Array)
                {
                    throw new DataLoadException("ひとことは配列で書いてください。", linePath);
                }

                var list = new List<BarkLine>();
                foreach (var item in pair.Value.Items)
                {
                    var line = item.Kind == JsonKind.String
                        ? new BarkLine { Text = item.AsString }
                        : new BarkLine
                        {
                            Text = JsonFields.RequiredString(item, "text", linePath),
                            Face = JsonFields.OptionalString(item, "face", linePath),
                        };
                    if (string.IsNullOrWhiteSpace(line.Text))
                    {
                        throw new DataLoadException("空のひとことがあります。", linePath);
                    }

                    list.Add(line);
                }

                if (list.Count > 0)
                {
                    lines[situation] = list;
                }
            }

            return new EnemyBarks { Lines = lines, Faces = faces };
        }

        public static PlaceDef Place(JsonValue json, string path)
        {
            var id = JsonFields.RequiredString(json, "id", path);
            var itemPath = path + " [" + id + "]";
            var handId = JsonFields.OptionalString(json, "trainsHand", itemPath);
            var slots = new List<TimeSlot>();
            foreach (var slotId in JsonFields.StringList(json, "timeSlots", itemPath))
            {
                slots.Add(ParseTimeSlot(slotId, itemPath, "timeSlots"));
            }

            var gainJson = JsonFields.ObjectMember(json, "gain", itemPath);
            return new PlaceDef
            {
                Id = id,
                Name = JsonFields.RequiredString(json, "name", itemPath),
                Parent = JsonFields.OptionalString(json, "parent", itemPath),
                RequiredFlags = JsonFields.StringList(json, "requiredFlags", itemPath),
                ForbiddenFlags = JsonFields.StringList(json, "forbiddenFlags", itemPath),
                DayMin = JsonFields.OptionalInt(json, "dayMin", itemPath, 1),
                DayMax = JsonFields.OptionalInt(json, "dayMax", itemPath, int.MaxValue),
                DateOnly = JsonFields.OptionalBool(json, "dateOnly", itemPath),
                StaminaCost = JsonFields.OptionalInt(json, "staminaCost", itemPath),
                TrainsHand = handId == null ? (Hand?)null : ParseHand(handId, itemPath, "trainsHand"),
                TimeSlots = slots,
                Gain = gainJson == null
                    ? new TrainingGain()
                    : new TrainingGain
                    {
                        Exp = JsonFields.OptionalInt(gainJson, "exp", itemPath),
                        SideExp = JsonFields.OptionalInt(gainJson, "sideExp", itemPath),
                        HandExp = JsonFields.IntMap(gainJson, "handExp", itemPath),
                        Critical = JsonFields.OptionalInt(gainJson, "critical", itemPath),
                        Cost = JsonFields.OptionalInt(gainJson, "cost", itemPath),
                    },
            };
        }

        /// <summary>汎用のデートの好感度と経験値の合計の既定値（仮。2026-12-06）。</summary>
        public const int DefaultDateAffection = 2;

        public const int DefaultDateExp = 6;

        /// <summary>汎用のデートで戻る体力の既定値（2026-12-08）。</summary>
        public const int DefaultDateStamina = 10;

        /// <summary>dates.json の1要素（1人の子とのデート）。</summary>
        public static DateDef Date(JsonValue json, string path)
        {
            var heroine = JsonFields.RequiredString(json, "heroine", path);
            var itemPath = path + " [" + heroine + "]";
            var spots = new List<DateSpot>();
            foreach (var spotJson in JsonFields.ArrayMembers(json, "spots", itemPath))
            {
                var spot = new DateSpot
                {
                    Place = JsonFields.RequiredString(spotJson, "place", itemPath),
                    DialogueId = JsonFields.OptionalString(spotJson, "dialogueId", itemPath),
                    Affection = JsonFields.OptionalInt(spotJson, "affection", itemPath, DefaultDateAffection),
                    Exp = JsonFields.OptionalInt(spotJson, "exp", itemPath, DefaultDateExp),
                    Stamina = JsonFields.OptionalInt(spotJson, "stamina", itemPath, DefaultDateStamina),
                    RequiredFlags = JsonFields.StringList(spotJson, "requiredFlags", itemPath),
                    ForbiddenFlags = JsonFields.StringList(spotJson, "forbiddenFlags", itemPath),
                    AffectionMin = JsonFields.OptionalInt(spotJson, "affectionMin", itemPath, 0),
                    DayMin = JsonFields.OptionalInt(spotJson, "dayMin", itemPath, 1),
                    DayMax = JsonFields.OptionalInt(spotJson, "dayMax", itemPath, int.MaxValue),
                };
                if (spot.Affection < 0 || spot.Exp < 0)
                {
                    throw new DataLoadException("デートの行き先 " + spot.Place + " の \"affection\" と \"exp\" は 0 以上にしてください。", itemPath);
                }

                spots.Add(spot);
            }

            if (spots.Count == 0)
            {
                throw new DataLoadException("デートの行き先（\"spots\"）が1つもありません。", itemPath);
            }

            return new DateDef
            {
                Heroine = heroine,
                RequiredFlags = JsonFields.StringList(json, "requiredFlags", itemPath),
                ForbiddenFlags = JsonFields.StringList(json, "forbiddenFlags", itemPath),
                CallDialogueId = JsonFields.OptionalString(json, "callDialogueId", itemPath),
                CallEndDialogueId = JsonFields.OptionalString(json, "callEndDialogueId", itemPath),
                Spots = spots,
            };
        }

        public static CharacterDef Character(JsonValue json, string path)
        {
            var id = JsonFields.RequiredString(json, "id", path);
            var itemPath = path + " [" + id + "]";
            return new CharacterDef
            {
                Id = id,
                Name = JsonFields.RequiredString(json, "name", itemPath),
                FullName = JsonFields.OptionalString(json, "fullName", itemPath),
                Romanceable = JsonFields.OptionalBool(json, "romanceable", itemPath),
                BattleTitles = CharacterBattleTitles(json, itemPath),
            };
        }

        /// <summary>主人公の "battleTitle": { "gu": "…", "choki": "…", "pa": "…", "even": "…" }。</summary>
        private static IReadOnlyDictionary<string, string> CharacterBattleTitles(JsonValue json, string path)
        {
            var map = JsonFields.StringMap(json, "battleTitle", path);
            foreach (var key in map.Keys)
            {
                if (key != BattleIntro.EvenKey && !HandId.TryParse(key, out _))
                {
                    throw new DataLoadException("\"battleTitle\" のキーは gu / choki / pa / " + BattleIntro.EvenKey + " にしてください（" + key + "）。", path);
                }
            }

            return map;
        }

        public static DialogueDef Dialogue(JsonValue json, string path)
        {
            var id = JsonFields.RequiredString(json, "id", path);
            var itemPath = path + " [" + id + "]";
            var nodes = new List<DialogueNode>();
            var nodeJsons = JsonFields.ArrayMembers(json, "nodes", itemPath);
            if (nodeJsons.Count == 0)
            {
                throw new DataLoadException("\"nodes\" が空です。", itemPath);
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var nodeJson in nodeJsons)
            {
                var nodeId = JsonFields.RequiredString(nodeJson, "id", itemPath);
                if (!seen.Add(nodeId))
                {
                    throw new DataLoadException("ノードID \"" + nodeId + "\" が重複しています。", itemPath);
                }

                var choices = new List<DialogueChoice>();
                foreach (var choiceJson in JsonFields.ArrayMembers(nodeJson, "choices", itemPath))
                {
                    choices.Add(new DialogueChoice
                    {
                        Text = JsonFields.RequiredString(choiceJson, "text", itemPath),
                        Next = JsonFields.OptionalString(choiceJson, "next", itemPath),
                        Effects = Effects(JsonFields.ObjectMember(choiceJson, "effects", itemPath), itemPath),
                        FlagsRequired = JsonFields.StringList(choiceJson, "flagsRequired", itemPath),
                        FlagsForbidden = JsonFields.StringList(choiceJson, "flagsForbidden", itemPath),
                    });
                }

                var se = JsonFields.OptionalString(nodeJson, "se", itemPath);
                if (se != null && !SeIds.IsSe(se))
                {
                    throw new DataLoadException("効果音 \"" + se + "\" はありません（SeIds にある id を書く）。", itemPath);
                }

                var ambience = JsonFields.OptionalString(nodeJson, "ambience", itemPath);
                if (ambience != null && !SeIds.IsAmbience(ambience))
                {
                    throw new DataLoadException("背景の音 \"" + ambience + "\" はありません（SeIds.Ambience にある id か \"none\" を書く）。", itemPath);
                }

                var music = JsonFields.OptionalString(nodeJson, "music", itemPath);
                if (music != null && !MusicIds.IsDialogueMusic(music))
                {
                    throw new DataLoadException("曲 \"" + music + "\" は会話に書けません（MusicIds.Dialogue にある id か \"day\" を書く）。", itemPath);
                }

                var isNotice = JsonFields.OptionalBool(nodeJson, "notice", itemPath);
                if (isNotice && JsonFields.OptionalString(nodeJson, "speaker", itemPath) != null)
                {
                    throw new DataLoadException("\"notice\" のノードには \"speaker\" を書けません。", itemPath + " ノード \"" + nodeId + "\"");
                }

                var transition = JsonFields.OptionalString(nodeJson, "transition", itemPath);
                if (transition != null)
                {
                    if (transition != DialogueNode.TransitionDash)
                    {
                        throw new DataLoadException("\"transition\" は \"dash\" だけ書けます。", itemPath + " ノード \"" + nodeId + "\"");
                    }
                    if (JsonFields.OptionalString(nodeJson, "background", itemPath) == null)
                    {
                        throw new DataLoadException("\"transition\" は \"background\" のあるノードにだけ書けます。", itemPath + " ノード \"" + nodeId + "\"");
                    }
                }

                var (isTimePass, timePassMotion) = TimePass(nodeJson, itemPath + " ノード \"" + nodeId + "\"");
                if (isTimePass && (isNotice || choices.Count > 0
                    || JsonFields.OptionalString(nodeJson, "speaker", itemPath) != null
                    || !string.IsNullOrEmpty(JsonFields.OptionalString(nodeJson, "text", itemPath))))
                {
                    throw new DataLoadException("\"timePass\" のノードには speaker・text・notice・choices を書けません（「・・・・」は画面で出す）。", itemPath + " ノード \"" + nodeId + "\"");
                }

                var minigame = JsonFields.OptionalString(nodeJson, "minigame", itemPath);
                if (minigame != null && (choices.Count > 0 || isTimePass))
                {
                    throw new DataLoadException("\"minigame\" は選択肢・timePass のノードには書けません。", itemPath + " ノード \"" + nodeId + "\"");
                }

                var movie = JsonFields.OptionalString(nodeJson, "movie", itemPath);
                if (movie != null && (choices.Count > 0 || isTimePass || isNotice || minigame != null
                    || JsonFields.OptionalString(nodeJson, "speaker", itemPath) != null
                    || !string.IsNullOrEmpty(JsonFields.OptionalString(nodeJson, "text", itemPath))))
                {
                    throw new DataLoadException("\"movie\" のノードには speaker・text・notice・choices・timePass・minigame を書けません（映像だけを流す）。", itemPath + " ノード \"" + nodeId + "\"");
                }

                var jakecchiGuide = JakecchiGuide(nodeJson, itemPath + " ノード \"" + nodeId + "\"");
                if (jakecchiGuide.Count > 0 && choices.Count > 0)
                {
                    throw new DataLoadException("\"jakecchiGuide\" は選択肢のあるノードには書けません。", itemPath + " ノード \"" + nodeId + "\"");
                }

                IReadOnlyList<string> cast = null;
                if (nodeJson.TryGet("cast", out var castJson) && !castJson.IsNull)
                {
                    cast = JsonFields.StringList(nodeJson, "cast", itemPath);
                    if (cast.Count > DialogueNode.MaxCast)
                    {
                        throw new DataLoadException("\"cast\" に並べられるのは " + DialogueNode.MaxCast + " 人までです。", itemPath + " ノード \"" + nodeId + "\"");
                    }
                    var castIds = new List<string>();
                    foreach (var entry in cast)
                    {
                        castIds.Add(DialogueNode.CastId(entry));
                    }
                    if (new HashSet<string>(castIds).Count != cast.Count)
                    {
                        throw new DataLoadException("\"cast\" に同じ人が2回あります。", itemPath + " ノード \"" + nodeId + "\"");
                    }
                    foreach (var member in castIds)
                    {
                        if (member == DialogueStage.PlayerId || DialogueStage.IsVoice(member) || DialogueStage.HasNoPortrait(member))
                        {
                            throw new DataLoadException("\"cast\" に立ち絵の無い人（" + member + "）は書けません。", itemPath + " ノード \"" + nodeId + "\"");
                        }
                    }
                }

                nodes.Add(new DialogueNode
                {
                    JakecchiGuide = jakecchiGuide,
                    Cast = cast,
                    Id = nodeId,
                    Speaker = JsonFields.OptionalString(nodeJson, "speaker", itemPath),
                    IsNotice = isNotice,
                    IsTimePass = isTimePass,
                    TimePassMotion = timePassMotion,
                    Text = JsonFields.OptionalString(nodeJson, "text", itemPath, string.Empty),
                    Expression = JsonFields.OptionalString(nodeJson, "expression", itemPath),
                    Background = JsonFields.OptionalString(nodeJson, "background", itemPath),
                    Transition = transition,
                    Se = se,
                    Ambience = ambience,
                    Music = music,
                    Call = JsonFields.OptionalString(nodeJson, "call", itemPath),
                    Minigame = minigame,
                    Movie = movie,
                    Next = JsonFields.OptionalString(nodeJson, "next", itemPath),
                    IsEnd = JsonFields.OptionalBool(nodeJson, "end", itemPath),
                    Choices = choices,
                    FlagsRequired = JsonFields.StringList(nodeJson, "flagsRequired", itemPath),
                    FlagsForbidden = JsonFields.StringList(nodeJson, "flagsForbidden", itemPath),
                    CharmEquipped = JsonFields.OptionalString(nodeJson, "charmEquipped", itemPath),
                    CharmNotEquipped = JsonFields.OptionalString(nodeJson, "charmNotEquipped", itemPath),
                });
            }

            return new DialogueDef(id, nodes);
        }
    }
}

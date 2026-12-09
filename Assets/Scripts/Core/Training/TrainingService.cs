using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Training
{
    /// <summary>トレーニング1回の結果。</summary>
    public sealed class TrainingResult
    {
        public string PlaceId { get; internal set; }

        public Hand? Hand { get; internal set; }

        public int ExpGained { get; internal set; }

        public int LevelsGained { get; internal set; }

        public int NewLevel { get; internal set; }

        /// <summary>会心率（全体）の上昇値。</summary>
        public int CriticalGained { get; internal set; }

        public int CostGained { get; internal set; }

        /// <summary>レベルアップで増えた最大HP。</summary>
        public int MaxHpGained { get; internal set; }

        public bool LeveledUp => LevelsGained > 0;

        /// <summary>上がる前のレベル。</summary>
        public int OldLevel => NewLevel - LevelsGained;

        /// <summary>
        /// ほかの手にも少し入った経験値（2026-12-07。<see cref="TrainingGain.SideExp"/>）。手ごとに1件。
        /// 鍛える手が無い場所（ランニング）では3つの手全部。無ければ空。
        /// </summary>
        public List<TrainingResult> SideResults { get; } = new List<TrainingResult>();

        /// <summary>この結果と <see cref="SideResults"/> のうち、手に経験値が入ったもの（鍛える手が先）。</summary>
        public List<TrainingResult> HandResults()
        {
            var list = new List<TrainingResult>();
            if (Hand.HasValue && ExpGained > 0)
            {
                list.Add(this);
            }

            list.AddRange(SideResults);
            return list;
        }

        /// <summary>この結果か <see cref="SideResults"/> のどれかで、レベルが上がった。</summary>
        public bool AnyLeveledUp => HandResults().Exists(r => r.LeveledUp);

        /// <summary>この結果で上がった手（ほかの手の分も含む。グー・チョキ・パーの順）。演出の札に使う。</summary>
        public List<HandLevelUp> LevelUps()
        {
            return LevelUpSummary.Collect(new[] { this });
        }
    }

    /// <summary>ぶらつき先でのトレーニングをステータスに反映する。</summary>
    public static class TrainingService
    {
        public static TrainingResult Train(GameProgress progress, PlaceDef place)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            if (place == null)
            {
                throw new ArgumentNullException(nameof(place));
            }

            var gain = place.Gain ?? new TrainingGain();
            var result = new TrainingResult
            {
                PlaceId = place.Id,
                Hand = place.TrainsHand,
                ExpGained = gain.Exp,
                CostGained = gain.Cost,
                CriticalGained = gain.Critical,
            };

            progress.Stats.CostCapacity += gain.Cost;
            progress.Stats.Critical += gain.Critical;
            if (gain.HandExp != null && gain.HandExp.Count > 0)
            {
                return TrainByHandExp(progress, place, gain, result);
            }

            if (!place.TrainsHand.HasValue)
            {
                // 手を問わない練習（ジムのランニングなど）。exp は入らず、sideExp が3つの手全部に入る
                result.ExpGained = 0;
            }
            else
            {
                GainExp(progress, place.TrainsHand.Value, gain.Exp, result);
            }

            if (gain.SideExp > 0)
            {
                foreach (var hand in JankenRule.AllHands())
                {
                    if (hand == place.TrainsHand)
                    {
                        continue;
                    }

                    var side = new TrainingResult { PlaceId = place.Id, Hand = hand, ExpGained = gain.SideExp };
                    GainExp(progress, hand, gain.SideExp, side);
                    result.SideResults.Add(side);
                }
            }

            return result;
        }

        /// <summary>手ごとの経験値（<see cref="TrainingGain.HandExp"/>）で鍛える。いちばん多い手が結果の Hand、ほかは SideResults。</summary>
        private static TrainingResult TrainByHandExp(GameProgress progress, PlaceDef place, TrainingGain gain, TrainingResult result)
        {
            Hand? main = null;
            var mainExp = 0;
            foreach (var hand in JankenRule.AllHands())
            {
                var exp = HandExpOf(gain, hand);
                if (exp > mainExp)
                {
                    main = hand;
                    mainExp = exp;
                }
            }

            result.Hand = main;
            result.ExpGained = 0;
            foreach (var hand in JankenRule.AllHands())
            {
                var exp = HandExpOf(gain, hand);
                if (exp <= 0)
                {
                    continue;
                }

                if (hand == main)
                {
                    result.ExpGained = exp;
                    GainExp(progress, hand, exp, result);
                }
                else
                {
                    var side = new TrainingResult { PlaceId = place.Id, Hand = hand, ExpGained = exp };
                    GainExp(progress, hand, exp, side);
                    result.SideResults.Add(side);
                }
            }

            return result;
        }

        private static int HandExpOf(TrainingGain gain, Hand hand)
        {
            return gain.HandExp.TryGetValue(HandId.ToId(hand), out var exp) ? exp : 0;
        }

        /// <summary>
        /// 3つの手すべてに経験値を入れる（野良試合や大会のごほうび）。
        /// 手ごとの結果を返す。コストと会心は1回だけ上がる（最初の手の結果に入れる）。
        /// </summary>
        public static List<TrainingResult> ApplyToAllHands(GameProgress progress, TrainingGain gain)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var results = new List<TrainingResult>();
            if (gain == null)
            {
                return results;
            }

            progress.Stats.CostCapacity += gain.Cost;
            progress.Stats.Critical += gain.Critical;
            var first = true;
            foreach (var hand in JankenRule.AllHands())
            {
                var result = new TrainingResult
                {
                    Hand = hand,
                    ExpGained = gain.Exp,
                    CriticalGained = first ? gain.Critical : 0,
                    CostGained = first ? gain.Cost : 0,
                };
                first = false;
                GainExp(progress, hand, gain.Exp, result);
                results.Add(result);
            }

            return results;
        }

        /// <summary>1つの手に経験値を入れる。コストと会心も上がる。</summary>
        public static TrainingResult ApplyToHand(GameProgress progress, Hand hand, TrainingGain gain)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            gain = gain ?? new TrainingGain();
            progress.Stats.CostCapacity += gain.Cost;
            progress.Stats.Critical += gain.Critical;
            var result = new TrainingResult
            {
                Hand = hand,
                ExpGained = gain.Exp,
                CriticalGained = gain.Critical,
                CostGained = gain.Cost,
            };
            GainExp(progress, hand, gain.Exp, result);
            return result;
        }

        /// <summary>経験値を入れ、溜まった分だけレベルを上げる。レベルが上がると最大HPも増える。</summary>
        private static void GainExp(GameProgress progress, Hand hand, int exp, TrainingResult result)
        {
            var stats = progress.Stats[hand];
            stats.Exp += exp;
            while (stats.Level < LevelCurve.MaxLevel && stats.Exp >= LevelCurve.ExpToNext(stats.Level))
            {
                stats.Exp -= LevelCurve.ExpToNext(stats.Level);
                stats.Level++;
                result.LevelsGained++;
                // レベルが上がると、最大HP・メモリ・会心が必ず上がる（2026-12-10。ジムでは経験値だけが入る）
                result.CostGained += LevelCurve.CostForLevelUp(stats.Level);
                result.CriticalGained += LevelCurve.CriticalForLevelUp(stats.Level);
                progress.Stats.CostCapacity += LevelCurve.CostForLevelUp(stats.Level);
                progress.Stats.Critical += LevelCurve.CriticalForLevelUp(stats.Level);
            }

            if (stats.Level >= LevelCurve.MaxLevel)
            {
                stats.Exp = 0;
            }

            if (result.LevelsGained > 0)
            {
                result.MaxHpGained = result.LevelsGained * LevelCurve.MaxHpPerLevel;
                progress.Stats.MaxHp += result.MaxHpGained;
            }

            result.NewLevel = stats.Level;
        }
    }
}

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

        public int AttackGained { get; internal set; }

        public int CriticalGained { get; internal set; }

        public int HasteGained { get; internal set; }

        public int CostGained { get; internal set; }

        /// <summary>レベルアップで増えた最大HP。</summary>
        public int MaxHpGained { get; internal set; }

        public bool LeveledUp => LevelsGained > 0;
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
            };

            if (gain.Cost != 0)
            {
                progress.Stats.CostCapacity += gain.Cost;
            }

            if (!place.TrainsHand.HasValue)
            {
                // 手を問わない練習（ゲーセンでの反射神経など）は3つの手すべてに効く。経験値は入らない
                foreach (var hand in JankenRule.AllHands())
                {
                    var all = progress.Stats[hand];
                    all.Attack += gain.Attack;
                    all.Critical += gain.Critical;
                    all.Haste += gain.Haste;
                }

                result.AttackGained = gain.Attack;
                result.CriticalGained = gain.Critical;
                result.HasteGained = gain.Haste;
                return result;
            }

            var stats = progress.Stats[place.TrainsHand.Value];
            stats.Attack += gain.Attack;
            stats.Critical += gain.Critical;
            stats.Haste += gain.Haste;
            result.AttackGained = gain.Attack;
            result.CriticalGained = gain.Critical;
            result.HasteGained = gain.Haste;

            GainExp(progress, place.TrainsHand.Value, gain.Exp, result);
            return result;
        }

        /// <summary>
        /// 3つの手すべてに経験値とステータスを入れる（野良試合や大会のごほうび）。
        /// 手ごとの結果を返す。コストは1回だけ上がる。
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
            var first = true;
            foreach (var hand in JankenRule.AllHands())
            {
                var stats = progress.Stats[hand];
                stats.Attack += gain.Attack;
                stats.Critical += gain.Critical;
                stats.Haste += gain.Haste;

                var result = new TrainingResult
                {
                    Hand = hand,
                    ExpGained = gain.Exp,
                    AttackGained = gain.Attack,
                    CriticalGained = gain.Critical,
                    HasteGained = gain.Haste,
                    CostGained = first ? gain.Cost : 0,
                };
                first = false;
                GainExp(progress, hand, gain.Exp, result);
                results.Add(result);
            }

            return results;
        }

        /// <summary>1つの手に経験値とステータスを入れる。コストも上がる。</summary>
        public static TrainingResult ApplyToHand(GameProgress progress, Hand hand, TrainingGain gain)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            gain = gain ?? new TrainingGain();
            progress.Stats.CostCapacity += gain.Cost;
            var stats = progress.Stats[hand];
            stats.Attack += gain.Attack;
            stats.Critical += gain.Critical;
            stats.Haste += gain.Haste;

            var result = new TrainingResult
            {
                Hand = hand,
                ExpGained = gain.Exp,
                AttackGained = gain.Attack,
                CriticalGained = gain.Critical,
                HasteGained = gain.Haste,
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

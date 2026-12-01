using System;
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

            stats.Exp += gain.Exp;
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
            return result;
        }
    }
}

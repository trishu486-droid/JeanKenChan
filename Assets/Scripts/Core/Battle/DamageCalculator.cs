using System;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// ダメージ・クリティカル率・ゲージ上昇量の計算。状態を持たない純粋な計算のみ。
    /// </summary>
    public static class DamageCalculator
    {
        /// <summary>クリティカルを考慮しない素のダメージ。</summary>
        public static int BaseDamage(WeaponDef weapon, HandStats stats, int attackBuff)
        {
            if (weapon == null)
            {
                throw new ArgumentNullException(nameof(weapon));
            }

            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            return weapon.Power + stats.Attack + attackBuff;
        }

        /// <summary>最終ダメージ。</summary>
        public static int Damage(
            WeaponDef weapon,
            HandStats stats,
            int attackBuff,
            bool isCritical,
            BattleRules rules = null)
        {
            rules = rules ?? BattleRules.Default;
            var damage = BaseDamage(weapon, stats, attackBuff);
            if (isCritical)
            {
                damage = damage * rules.CriticalPercent / 100;
            }

            return Math.Max(rules.MinimumDamage, damage);
        }

        /// <summary>クリティカル率（%）。上限で頭打ちにする。</summary>
        public static int CriticalRate(HandStats stats, BattleRules rules = null)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            rules = rules ?? BattleRules.Default;
            return Math.Max(0, Math.Min(rules.CriticalRateCap, stats.Critical));
        }

        /// <summary>じゃんけんに勝ったときのゲージ上昇量。ヘイストで増える。</summary>
        public static int GaugeGainOnWin(HandStats stats, BattleRules rules = null)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            rules = rules ?? BattleRules.Default;
            var multiplierPercent = 100 + Math.Max(0, stats.Haste) * rules.HasteGaugePercentPerPoint / 100;
            return rules.GaugeGainOnWin * multiplierPercent / 100;
        }
    }
}

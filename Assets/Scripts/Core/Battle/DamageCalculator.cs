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

        /// <summary>クリティカル率（%）。手ごとではなく戦う人全体の値。上限で頭打ちにする。</summary>
        public static int CriticalRate(FighterStats stats, BattleRules rules = null)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            rules = rules ?? BattleRules.Default;
            return Math.Max(0, Math.Min(rules.CriticalRateCap, stats.Critical));
        }

        /// <summary>バトル中の会心率（%）。全体の会心に、会心が上がるチャームの分を足す。</summary>
        public static int CriticalRateOf(Fighter fighter, BattleRules rules = null)
        {
            if (fighter == null)
            {
                throw new ArgumentNullException(nameof(fighter));
            }

            var rate = CriticalRate(fighter.Stats, rules);
            var criticalUp = fighter.AbilityOf(AbilityTrigger.CriticalUp);
            if (criticalUp != null)
            {
                rate = Math.Min(100, rate + criticalUp.Amount);
            }

            return rate;
        }

        /// <summary>じゃんけんに勝ったときのゲージ上昇量。誰でも同じ（ヘイストは 2026-12-06 に無くした）。</summary>
        public static int GaugeGainOnWin(BattleRules rules = null)
        {
            rules = rules ?? BattleRules.Default;
            return rules.GaugeGainOnWin;
        }
    }
}

using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>ウェポンの追加効果の種類。</summary>
    public enum WeaponEffectType
    {
        /// <summary>自分の攻撃力に一定ターンだけ上乗せする。</summary>
        AttackBuff = 0,

        /// <summary>相手の特定の手を一定ターン使えなくする（封じ）。</summary>
        SealHand = 1,

        /// <summary>スペシャルゲージを即時に増やす。</summary>
        GaugeGain = 2,

        /// <summary>自分のHPを回復する。</summary>
        Heal = 3,
    }

    /// <summary>
    /// ウェポンの追加効果。発動するのは「じゃんけんに勝ったとき」だけ。
    /// </summary>
    public sealed class WeaponEffect
    {
        public WeaponEffect(WeaponEffectType type, int amount, int duration = 0, Hand? targetHand = null)
        {
            Type = type;
            Amount = amount;
            Duration = duration;
            TargetHand = targetHand;
        }

        public WeaponEffectType Type { get; }

        /// <summary>効果量。バフ値・ゲージ量・回復量など。</summary>
        public int Amount { get; }

        /// <summary>持続ターン数。即時効果では 0。</summary>
        public int Duration { get; }

        /// <summary><see cref="WeaponEffectType.SealHand"/> で封じる手。未指定なら相手が直前に出した手。</summary>
        public Hand? TargetHand { get; }
    }
}

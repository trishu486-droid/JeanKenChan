using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Game.Jakecchi
{
    /// <summary>
    /// アーツ（中のデータでは「ウェポン」）とチャーム（中では「特殊能力」）を、画面に出す言葉にする。
    /// 画面の言葉は docs/decisions.md の「アーツ・チャーム・ジャケッチ」に合わせる。
    /// </summary>
    public static class ArtsText
    {
        public static string HandLabel(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "グー";
                case Hand.Choki:
                    return "チョキ";
                default:
                    return "パー";
            }
        }

        /// <summary>枠の名前（メインアーツ・サブアーツ・スペシャルアーツ）。</summary>
        public static string SlotLabel(WeaponSlot slot)
        {
            switch (slot)
            {
                case WeaponSlot.Main:
                    return "メインアーツ";
                case WeaponSlot.Sub:
                    return "サブアーツ";
                default:
                    return "スペシャルアーツ";
            }
        }

        public static string EffectLabel(WeaponEffect effect)
        {
            switch (effect.Type)
            {
                case WeaponEffectType.AttackBuff:
                    return "勝つと攻撃力 +" + effect.Amount + "（" + effect.Duration + "ターン）";
                case WeaponEffectType.SealHand:
                    var target = effect.TargetHand.HasValue ? "「" + HandLabel(effect.TargetHand.Value) + "」" : "出した手";
                    return "勝つと相手の" + target + "を " + effect.Duration + " ターン封じる";
                case WeaponEffectType.GaugeGain:
                    return "勝つとゲージ +" + effect.Amount;
                case WeaponEffectType.Heal:
                    return "勝つと HP を " + effect.Amount + " 回復";
                default:
                    return effect.Type.ToString();
            }
        }

        /// <summary>アーツの効果をまとめた文（枠ごとの決まりと、追加の効果）。</summary>
        public static string ArtEffects(WeaponDef weapon)
        {
            var parts = new System.Collections.Generic.List<string>();
            switch (weapon.Slot)
            {
                case WeaponSlot.Main:
                    parts.Add("何回でも使える");
                    break;
                case WeaponSlot.Sub:
                    parts.Add("使ったあと " + weapon.Cooldown + " ターン使えない");
                    break;
                default:
                    parts.Add("スペシャルゲージを使う。勝つと発動、負けると不発");
                    break;
            }

            foreach (var effect in weapon.Effects)
            {
                parts.Add(EffectLabel(effect));
            }

            return string.Join("\n", parts);
        }

        /// <summary>アーツの覚え方。</summary>
        public static string ArtObtain(WeaponDef weapon)
        {
            var obtain = weapon.Obtain;
            switch (obtain?.Type)
            {
                case "initial":
                    return "はじめから覚えている";
                case "levelUp":
                    return (obtain.Hand.HasValue ? HandLabel(obtain.Hand.Value) : HandLabel(weapon.Hand)) + " Lv" + obtain.Level + " で覚える";
                case "event":
                    return "イベントでもらうアーツチップで覚える";
                default:
                    return "―";
            }
        }

        /// <summary>チャームの手に入れ方。</summary>
        public static string CharmObtain(AbilityDef ability)
        {
            var obtain = ability.Obtain;
            switch (obtain?.Type)
            {
                case "initial":
                    return "はじめから持っている";
                case "levelUp":
                    return (obtain.Hand.HasValue ? HandLabel(obtain.Hand.Value) + " " : string.Empty) + "Lv" + obtain.Level + " で手に入る";
                case "event":
                    return "イベントで手に入る";
                default:
                    return "―";
            }
        }
    }
}

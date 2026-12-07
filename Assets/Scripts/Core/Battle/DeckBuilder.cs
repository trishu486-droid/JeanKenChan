using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// 所持ウェポンから、コスト上限に収まるデッキを自動で組む（「おまかせ編成」）。
    /// 手で組む場合も、最初の叩き台として使う。
    ///
    /// 組み方:
    ///   1. 各手のメインウェポンを先に確保する（威力の高いもの）
    ///   2. 特殊能力を1つ付ける（コストが高い＝強いものから、残りコストに収まるもの）
    ///   3. 残ったコストで、威力の高いサブ・スペシャルから詰める（スペシャルは <see cref="Deck.SpecialLimit"/> の数まで）
    /// 威力が同じときはID順。同じ所持品なら毎回同じデッキになる。
    /// equipped を渡すと、特殊能力はそれに決める（そのコストも上限から払う）。
    /// </summary>
    public static class DeckBuilder
    {
        public static Deck BuildWithinCost(
            IEnumerable<WeaponDef> owned,
            int costCapacity,
            IEnumerable<AbilityDef> ownedAbilities = null,
            AbilityDef equipped = null)
        {
            if (owned == null)
            {
                throw new ArgumentNullException(nameof(owned));
            }

            var candidates = new List<WeaponDef>(owned);
            candidates.Sort(Compare);

            var deck = new Deck();
            var cost = 0;

            foreach (var hand in JankenRule.AllHands())
            {
                foreach (var weapon in candidates)
                {
                    if (weapon.Hand != hand || weapon.Slot != WeaponSlot.Main)
                    {
                        continue;
                    }

                    // メインが無いとその手を出せないので、コスト上限より優先して入れる
                    deck.Set(weapon);
                    cost += weapon.Cost;
                    break;
                }
            }

            if (equipped != null)
            {
                deck.Ability = equipped;
                cost += equipped.Cost;
            }
            else if (ownedAbilities != null)
            {
                var abilities = new List<AbilityDef>(ownedAbilities);
                abilities.Sort((a, b) =>
                {
                    var byCost = b.Cost.CompareTo(a.Cost);
                    return byCost != 0 ? byCost : string.CompareOrdinal(a.Id, b.Id);
                });
                foreach (var ability in abilities)
                {
                    if (cost + ability.Cost <= costCapacity)
                    {
                        deck.Ability = ability;
                        cost += ability.Cost;
                        break;
                    }
                }
            }

            foreach (var weapon in candidates)
            {
                if (weapon.Slot == WeaponSlot.Main ||
                    deck.Get(weapon.Hand, weapon.Slot) != null ||
                    (weapon.Slot == WeaponSlot.Special && deck.SpecialCount >= deck.SpecialLimit) ||
                    cost + weapon.Cost > costCapacity)
                {
                    continue;
                }

                deck.Set(weapon);
                cost += weapon.Cost;
            }

            return deck;
        }

        private static int Compare(WeaponDef a, WeaponDef b)
        {
            var byPower = b.Power.CompareTo(a.Power);
            return byPower != 0 ? byPower : string.CompareOrdinal(a.Id, b.Id);
        }
    }
}

using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class DeckBuilderTests
    {
        private static List<WeaponDef> Owned()
        {
            return new List<WeaponDef>
            {
                TestFactory.Weapon("wp_gu_jab", Hand.Gu, WeaponSlot.Main, power: 10, cost: 2),
                TestFactory.Weapon("wp_gu_hook", Hand.Gu, WeaponSlot.Main, power: 14, cost: 3),
                TestFactory.Weapon("wp_choki_cut", Hand.Choki, WeaponSlot.Main, power: 9, cost: 2),
                TestFactory.Weapon("wp_pa_push", Hand.Pa, WeaponSlot.Main, power: 11, cost: 2),
                TestFactory.Weapon("wp_gu_straight", Hand.Gu, WeaponSlot.Sub, power: 26, cost: 5, cooldown: 2),
                TestFactory.Weapon("wp_gu_knuckle", Hand.Gu, WeaponSlot.Special, power: 60, cost: 8),
            };
        }

        [Test]
        public void 各手のメインが入る()
        {
            var deck = DeckBuilder.BuildWithinCost(Owned(), 10);

            Assert.That(deck.Get(Hand.Gu, WeaponSlot.Main), Is.Not.Null);
            Assert.That(deck.Get(Hand.Choki, WeaponSlot.Main), Is.Not.Null);
            Assert.That(deck.Get(Hand.Pa, WeaponSlot.Main), Is.Not.Null);
            Assert.That(deck.Validate(10).IsValid, Is.True);
        }

        [Test]
        public void 同じ手のメインは威力の高い方が選ばれる()
        {
            var deck = DeckBuilder.BuildWithinCost(Owned(), 10);

            Assert.That(deck.Get(Hand.Gu, WeaponSlot.Main).Id, Is.EqualTo("wp_gu_hook"));
        }

        [Test]
        public void 残ったコストで強いものから詰める()
        {
            // メインで 3 + 2 + 2 = 7。上限 12 なら残り 5 でストレート（コスト5）が入る
            var deck = DeckBuilder.BuildWithinCost(Owned(), 12);

            Assert.That(deck.Get(Hand.Gu, WeaponSlot.Sub), Is.Not.Null);
            Assert.That(deck.Get(Hand.Gu, WeaponSlot.Special), Is.Null, "スペシャルはコストが足りない");
            Assert.That(deck.TotalCost, Is.LessThanOrEqualTo(12));
        }

        [Test]
        public void コストに余裕があれば全部入る()
        {
            var deck = DeckBuilder.BuildWithinCost(Owned(), 100);

            Assert.That(deck.Get(Hand.Gu, WeaponSlot.Special), Is.Not.Null);
            Assert.That(deck.Validate(100).IsValid, Is.True);
        }

        [Test]
        public void 同じ所持品なら毎回同じデッキになる()
        {
            var first = DeckBuilder.BuildWithinCost(Owned(), 12);
            var second = DeckBuilder.BuildWithinCost(Owned(), 12);

            Assert.That(first.TotalCost, Is.EqualTo(second.TotalCost));
            foreach (var hand in JankenRule.AllHands())
            {
                foreach (var slot in new[] { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special })
                {
                    Assert.That(first.Get(hand, slot)?.Id, Is.EqualTo(second.Get(hand, slot)?.Id));
                }
            }
        }

        [Test]
        public void 所持品が空でも落ちない()
        {
            var deck = DeckBuilder.BuildWithinCost(new List<WeaponDef>(), 10);

            Assert.That(deck.TotalCost, Is.EqualTo(0));
            Assert.That(deck.Validate(10).IsValid, Is.False);
        }
    }
}

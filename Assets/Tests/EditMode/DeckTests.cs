using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class DeckTests
    {
        [Test]
        public void ウェポンは定義どおりの位置に入る()
        {
            var weapon = TestFactory.Weapon("wp_gu_jab", Hand.Gu, WeaponSlot.Main);
            var deck = Deck.Build(new[] { weapon });

            Assert.That(deck.Get(Hand.Gu, WeaponSlot.Main), Is.SameAs(weapon));
            Assert.That(deck.Get(Hand.Gu, WeaponSlot.Sub), Is.Null);
            Assert.That(deck.Get(Hand.Pa, WeaponSlot.Main), Is.Null);
        }

        [Test]
        public void コストは合計される()
        {
            var deck = Deck.Build(new[]
            {
                TestFactory.Weapon("a", Hand.Gu, WeaponSlot.Main, cost: 2),
                TestFactory.Weapon("b", Hand.Gu, WeaponSlot.Sub, cost: 5, cooldown: 2),
            });

            Assert.That(deck.TotalCost, Is.EqualTo(7));
        }

        [Test]
        public void メインウェポンが欠けていると検証に失敗する()
        {
            var deck = Deck.Build(new[] { TestFactory.Weapon("a", Hand.Gu, WeaponSlot.Main) });

            var validation = deck.Validate(10);

            Assert.That(validation.IsValid, Is.False);
            Assert.That(validation.Errors.Count, Is.EqualTo(2)); // choki と pa
        }

        [Test]
        public void コスト上限を超えると検証に失敗する()
        {
            var deck = TestFactory.MainOnlyDeck("wp");

            Assert.That(deck.Validate(10).IsValid, Is.True);
            Assert.That(deck.Validate(5).IsValid, Is.False);
            Assert.That(deck.Validate(5).Errors[0], Does.Contain("メモリ"));
        }
    }
}

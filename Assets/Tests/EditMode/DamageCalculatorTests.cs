using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Training;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class DamageCalculatorTests
    {
        [Test]
        public void 攻撃力はレベルの3倍()
        {
            Assert.That(new HandStats { Level = 1 }.Attack, Is.EqualTo(3));
            Assert.That(new HandStats { Level = 5 }.Attack, Is.EqualTo(15));
        }

        [Test]
        public void ダメージは威力と攻撃力とバフの合計()
        {
            var weapon = TestFactory.Weapon("wp", Hand.Gu, power: 10);
            var stats = new HandStats { Level = 5 };

            Assert.That(DamageCalculator.BaseDamage(weapon, stats, 3), Is.EqualTo(28));
            Assert.That(DamageCalculator.Damage(weapon, stats, 3, false), Is.EqualTo(28));
        }

        [Test]
        public void クリティカルは1倍半で切り捨て()
        {
            var weapon = TestFactory.Weapon("wp", Hand.Gu, power: 10);
            var stats = new HandStats { Level = 5 };

            Assert.That(DamageCalculator.Damage(weapon, stats, 0, true), Is.EqualTo(37));
        }

        [Test]
        public void ダメージは最低1()
        {
            var weapon = TestFactory.Weapon("wp", Hand.Gu, power: 0);
            var stats = new HandStats();

            Assert.That(DamageCalculator.Damage(weapon, stats, -10, false), Is.EqualTo(1));
        }

        [Test]
        public void 素手は威力0なので攻撃力だけ入る()
        {
            var bare = WeaponDef.BareHand(Hand.Gu);

            Assert.That(bare.Name, Is.EqualTo("素手"));
            Assert.That(bare.Cost, Is.EqualTo(0));
            Assert.That(bare.IsBareHand, Is.True);
            Assert.That(DamageCalculator.BaseDamage(bare, new HandStats { Level = 1 }, 0), Is.EqualTo(3));
        }

        [Test]
        public void クリティカル率は全体で1つで上限がある()
        {
            Assert.That(DamageCalculator.CriticalRate(new FighterStats { Critical = 30 }), Is.EqualTo(30));
            Assert.That(DamageCalculator.CriticalRate(new FighterStats { Critical = 999 }), Is.EqualTo(80));
            Assert.That(DamageCalculator.CriticalRate(new FighterStats { Critical = -5 }), Is.EqualTo(0));
        }

        [Test]
        public void ゲージの上がり方は誰でも同じ()
        {
            Assert.That(DamageCalculator.GaugeGainOnWin(), Is.EqualTo(20));
        }
    }
}

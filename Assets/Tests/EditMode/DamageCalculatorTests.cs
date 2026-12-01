using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Training;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class DamageCalculatorTests
    {
        [Test]
        public void ダメージは威力と攻撃力とバフの合計()
        {
            var weapon = TestFactory.Weapon("wp", Hand.Gu, power: 10);
            var stats = new HandStats { Attack = 5 };

            Assert.That(DamageCalculator.BaseDamage(weapon, stats, 3), Is.EqualTo(18));
            Assert.That(DamageCalculator.Damage(weapon, stats, 3, false), Is.EqualTo(18));
        }

        [Test]
        public void クリティカルは1倍半()
        {
            var weapon = TestFactory.Weapon("wp", Hand.Gu, power: 10);
            var stats = new HandStats { Attack = 10 };

            Assert.That(DamageCalculator.Damage(weapon, stats, 0, true), Is.EqualTo(30));
        }

        [Test]
        public void ダメージは最低1()
        {
            var weapon = TestFactory.Weapon("wp", Hand.Gu, power: 0);
            var stats = new HandStats();

            Assert.That(DamageCalculator.Damage(weapon, stats, 0, false), Is.EqualTo(1));
        }

        [Test]
        public void クリティカル率には上限がある()
        {
            Assert.That(DamageCalculator.CriticalRate(new HandStats { Critical = 30 }), Is.EqualTo(30));
            Assert.That(DamageCalculator.CriticalRate(new HandStats { Critical = 999 }), Is.EqualTo(80));
            Assert.That(DamageCalculator.CriticalRate(new HandStats { Critical = -5 }), Is.EqualTo(0));
        }

        [Test]
        public void ヘイストでゲージ上昇量が増える()
        {
            Assert.That(DamageCalculator.GaugeGainOnWin(new HandStats()), Is.EqualTo(20));
            Assert.That(DamageCalculator.GaugeGainOnWin(new HandStats { Haste = 50 }), Is.EqualTo(30));
            Assert.That(DamageCalculator.GaugeGainOnWin(new HandStats { Haste = 100 }), Is.EqualTo(40));
        }
    }
}

using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class WeaponUnlockServiceTests
    {
        private static List<WeaponDef> Catalog()
        {
            var initial = TestFactory.Weapon("wp_gu_jab", Hand.Gu);
            initial.Obtain = new WeaponObtain { Type = "initial" };

            var level3 = TestFactory.Weapon("wp_gu_straight", Hand.Gu, WeaponSlot.Sub, cooldown: 2);
            level3.Obtain = new WeaponObtain { Type = "levelUp", Hand = Hand.Gu, Level = 3 };

            var otherHand = TestFactory.Weapon("wp_pa_harite", Hand.Pa, WeaponSlot.Sub, cooldown: 2);
            otherHand.Obtain = new WeaponObtain { Type = "levelUp", Hand = Hand.Pa, Level = 3 };

            var fromEvent = TestFactory.Weapon("wp_gu_lovepunch", Hand.Gu, WeaponSlot.Special);
            fromEvent.Obtain = new WeaponObtain { Type = "event", EventId = "ev_a" };

            return new List<WeaponDef> { initial, level3, otherHand, fromEvent };
        }

        [Test]
        public void 初期ウェポンだけが最初に手に入る()
        {
            var progress = new GameProgress();

            var granted = WeaponUnlockService.GrantInitial(Catalog(), progress);

            Assert.That(granted.Count, Is.EqualTo(1));
            Assert.That(progress.OwnedWeaponIds, Is.EquivalentTo(new[] { "wp_gu_jab" }));
        }

        [Test]
        public void レベルが足りないと手に入らない()
        {
            var progress = new GameProgress();
            progress.Stats[Hand.Gu].Level = 2;

            Assert.That(WeaponUnlockService.GrantByLevel(Catalog(), progress).Count, Is.EqualTo(0));
        }

        [Test]
        public void レベルに達した手のウェポンだけ手に入る()
        {
            var progress = new GameProgress();
            progress.Stats[Hand.Gu].Level = 3;

            var granted = WeaponUnlockService.GrantByLevel(Catalog(), progress);

            Assert.That(granted.Count, Is.EqualTo(1));
            Assert.That(granted[0].Id, Is.EqualTo("wp_gu_straight"));
            Assert.That(progress.OwnedWeaponIds.Contains("wp_pa_harite"), Is.False, "パーはまだレベル1");
        }

        [Test]
        public void 二度目は手に入らない()
        {
            var progress = new GameProgress();
            progress.Stats[Hand.Gu].Level = 3;
            var catalog = Catalog();

            WeaponUnlockService.GrantByLevel(catalog, progress);

            Assert.That(WeaponUnlockService.GrantByLevel(catalog, progress).Count, Is.EqualTo(0));
        }

        [Test]
        public void イベント入手のウェポンはレベルでは手に入らない()
        {
            var progress = new GameProgress();
            progress.Stats[Hand.Gu].Level = 20;

            WeaponUnlockService.GrantByLevel(Catalog(), progress);

            Assert.That(progress.OwnedWeaponIds.Contains("wp_gu_lovepunch"), Is.False);
        }
    }
}

using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>ランダムにいくつものチャームが発動するチャーム（決勝の井上「チャンピオン」。2026-12-19）。</summary>
    public class RandomCharmTests
    {
        private static readonly BattleAction Gu = new BattleAction(Hand.Gu, WeaponSlot.Main);
        private static readonly BattleAction Choki = new BattleAction(Hand.Choki, WeaponSlot.Main);

        private static AbilityDef Charm(string id, AbilityTrigger trigger, int amount = 0, int percent = 0)
        {
            return new AbilityDef { Id = id, Name = id, Trigger = trigger, Amount = amount, Percent = percent };
        }

        private static readonly AbilityDef Full = Charm("ab_full", AbilityTrigger.RandomCharms, amount: 3);

        [Test]
        public void 効果の種類がかぶらないように選び_自分と同じ種類は選ばない()
        {
            var pool = new[]
            {
                Charm("a_heal1", AbilityTrigger.WinHeal, amount: 5),
                Charm("a_heal2", AbilityTrigger.WinHeal, percent: 35),
                Charm("b_gauge", AbilityTrigger.StartGauge, amount: 50),
                Charm("c_guard", AbilityTrigger.LoseGuard, percent: 25),
                Full,
            };

            for (var seed = 1; seed <= 30; seed++)
            {
                var picked = RandomCharms.Pick(pool, 3, new XorShiftRandom(seed));
                Assert.That(picked.Count, Is.EqualTo(3), "seed " + seed);
                Assert.That(picked.Select(charm => charm.Trigger).Distinct().Count(), Is.EqualTo(3), "seed " + seed);
                Assert.That(picked, Has.None.Matches<AbilityDef>(charm => charm.Trigger == AbilityTrigger.RandomCharms));
            }

            Assert.That(RandomCharms.Pick(pool.Take(2), 3, new XorShiftRandom(1)).Count, Is.EqualTo(1), "足りなければあるだけ");
        }

        [Test]
        public void 上乗せのチャームはどれも効く()
        {
            var deck = TestFactory.MainOnlyDeck("e", power: 17);
            deck.Ability = Full;
            var enemy = new Fighter("井上", TestFactory.Stats(), deck);
            RandomCharms.Apply(enemy, new[]
            {
                Charm("b_gauge", AbilityTrigger.StartGauge, amount: 50),
                Charm("c_guard", AbilityTrigger.LoseGuard, percent: 50),
                Charm("d_heal", AbilityTrigger.WinHeal, amount: 5),
            }, new XorShiftRandom(7));
            Assert.That(enemy.BonusCharms.Count, Is.EqualTo(3));
            Assert.That(enemy.Has(AbilityTrigger.LoseGuard) && enemy.Has(AbilityTrigger.WinHeal) && enemy.Has(AbilityTrigger.StartGauge), Is.True);

            var engine = new BattleEngine(TestFactory.NoCritical());
            var player = new Fighter("主人公", TestFactory.Stats(), TestFactory.MainOnlyDeck("p", power: 17));
            var state = engine.Start(player, enemy);
            Assert.That(enemy.Gauge, Is.EqualTo(50), "ゲージが溜まった状態で始まる");

            var win = engine.ResolveTurn(state, Gu, Choki); // 主人公が勝つ：20 → 半分の 10
            Assert.That(enemy.Hp, Is.EqualTo(90));
            Assert.That(win.EnemyActivatedCharms.Select(charm => charm.Id), Is.EqualTo(new[] { "c_guard" }));

            engine.ResolveTurn(state, Choki, Gu); // 相手が勝つ：20 ダメージを与えて 5 回復
            Assert.That(enemy.Hp, Is.EqualTo(95));
        }

        [Test]
        public void 紹介の札にはチャンピオンだけが出る()
        {
            var deck = TestFactory.MainOnlyDeck("e");
            deck.Ability = new AbilityDef { Id = "ab_full", Name = "チャンピオン", Trigger = AbilityTrigger.RandomCharms, Amount = 3 };
            var enemy = new Fighter("井上", TestFactory.Stats(), deck);
            enemy.EquipBonusCharms(new[] { Charm("根性", AbilityTrigger.LastStand), Charm("背水", AbilityTrigger.LowHpPower) });

            var card = BattleIntro.ForEnemy(enemy, new EnemyDef { Id = "en_inoue", Name = "井上 一花" });
            Assert.That(card.CharmName, Is.EqualTo("チャンピオン"));
            Assert.That(enemy.BonusCharms.Count, Is.EqualTo(2), "上乗せの3つはバトルが始まってから見せる（Fighter.BonusCharms）");
            Assert.That(card.HidesSpecials, Is.True, "スペシャルは伏せたまま");
        }

        [Test]
        public void 同梱データ_決勝の井上はチャームが3つ上乗せで発動する()
        {
            var database = GameDataFilesTests.Load();
            var inoue = database.BuildEnemyFighter("en_inoue", new XorShiftRandom(3));
            Assert.That(inoue.Ability.Trigger, Is.EqualTo(AbilityTrigger.RandomCharms));
            Assert.That(inoue.BonusCharms.Count, Is.EqualTo(3));
            Assert.That(inoue.BonusCharms.Select(charm => charm.Trigger).Distinct().Count(), Is.EqualTo(3));

            var yankee = database.BuildEnemyFighter("en_yankee");
            Assert.That(yankee.BonusCharms, Is.Empty);
        }
    }
}

using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>宇宙人の「手を読む」AI と、ジャケッチのカバー。</summary>
    public class MindReadingStrategyTests
    {
        [Test]
        public void 手を知らされたらそれに勝つ手を出す()
        {
            var engine = new BattleEngine(new XorShiftRandom(1));
            var player = TestFactory.Fighter("主人公", maxHp: 9999);
            var enemy = TestFactory.Fighter("宇宙人", maxHp: 9999);
            var state = engine.Start(player, enemy);
            var strategy = new MindReadingStrategy(new SimpleStrategy(new XorShiftRandom(3)));

            foreach (var hand in JankenRule.AllHands())
            {
                for (var i = 0; i < 20; i++)
                {
                    strategy.SeeOpponentAction(new BattleAction(hand, WeaponSlot.Main));
                    Assert.That(strategy.Choose(engine, state, enemy, player).Hand, Is.EqualTo(JankenRule.WinnerAgainst(hand)));
                }
            }
        }

        [Test]
        public void 読んだ手は1回きりで知らされなければ元のAIのまま()
        {
            var engine = new BattleEngine(new XorShiftRandom(1));
            var player = TestFactory.Fighter("主人公", maxHp: 9999);
            var enemy = TestFactory.Fighter("宇宙人", maxHp: 9999);
            var state = engine.Start(player, enemy);
            var strategy = new MindReadingStrategy(new SimpleStrategy(new XorShiftRandom(5)));

            strategy.SeeOpponentAction(new BattleAction(Hand.Gu, WeaponSlot.Main));
            Assert.That(strategy.Choose(engine, state, enemy, player).Hand, Is.EqualTo(Hand.Pa));

            var pa = 0;
            for (var i = 0; i < 300; i++)
            {
                if (strategy.Choose(engine, state, enemy, player).Hand == Hand.Pa)
                {
                    pa++;
                }
            }

            Assert.That(pa, Is.LessThan(150), "知らされていないのにパーが " + pa + "/300");
        }

        [Test]
        public void カバーが無いと宇宙人だけが手を読む()
        {
            Assert.That(AlienRules.ReadsHands("en_alien", new string[0]), Is.True);
            Assert.That(AlienRules.ReadsHands("en_alien", new[] { "jakecchi_cover" }), Is.False);
            Assert.That(AlienRules.ReadsHands("en_koyama", new string[0]), Is.False, "洗脳されている人は読まない");
            Assert.That(AlienRules.ReadsHands("en_wafuwafu", new string[0]), Is.False, "洗脳されている人は読まない");

            var alien = new EnemyDef { Id = "en_alien", Strategy = "simple" };
            Assert.That(AlienRules.CreateStrategy(alien, new string[0], new XorShiftRandom(1)), Is.InstanceOf<MindReadingStrategy>());
            Assert.That(AlienRules.CreateStrategy(alien, new[] { "jakecchi_cover" }, new XorShiftRandom(1)), Is.InstanceOf<SimpleStrategy>());
        }

        [Test]
        public void カバーが無いと宇宙人には勝てない()
        {
            var engine = new BattleEngine(new XorShiftRandom(1));
            var player = TestFactory.Fighter("主人公", maxHp: 100);
            var enemy = TestFactory.Fighter("宇宙人", maxHp: 100);
            var state = engine.Start(player, enemy);
            var alien = new MindReadingStrategy(new SimpleStrategy(new XorShiftRandom(2)));
            var me = new SimpleStrategy(new XorShiftRandom(9));

            for (var turn = 0; turn < 200 && !state.IsFinished; turn++)
            {
                var mine = me.Choose(engine, state, player, enemy);
                alien.SeeOpponentAction(mine);
                var result = engine.ResolveTurn(state, mine, alien.Choose(engine, state, enemy, player));
                Assert.That(result.Outcome, Is.EqualTo(JankenOutcome.Lose));
            }

            Assert.That(state.Status, Is.EqualTo(BattleStatus.EnemyWin));
        }
    }
}

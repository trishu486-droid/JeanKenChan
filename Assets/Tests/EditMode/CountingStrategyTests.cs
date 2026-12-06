using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>準決勝の数見の「数える」AI。</summary>
    public class CountingStrategyTests
    {
        private static int CountChosen(BattleState state, BattleEngine engine, Fighter enemy, Fighter player, Hand hand, int seed)
        {
            var strategy = new CountingStrategy(new XorShiftRandom(seed));
            return Enumerable.Range(0, 200).Count(_ => strategy.Choose(engine, state, enemy, player).Hand == hand);
        }

        [Test]
        public void 同じ手ばかり出すと数見はそれに勝つ手を多く出す()
        {
            var engine = new BattleEngine(new XorShiftRandom(1));
            var player = TestFactory.Fighter("主人公", maxHp: 9999);
            var enemy = TestFactory.Fighter("数見", maxHp: 9999);
            var state = engine.Start(player, enemy);
            for (var i = 0; i < 5; i++)
            {
                engine.ResolveTurn(state, new BattleAction(Hand.Gu, WeaponSlot.Main), new BattleAction(Hand.Choki, WeaponSlot.Main));
            }

            Assert.That(state.PlayerHands, Is.EqualTo(Enumerable.Repeat(Hand.Gu, 5)));
            Assert.That(state.HandsOf(player), Is.SameAs(state.PlayerHands));

            // 7割は数えた結果（グーに勝つパー）、残りはランダム → パーはだいたい8割
            var pa = CountChosen(state, engine, enemy, player, Hand.Pa, 7);
            Assert.That(pa, Is.GreaterThan(140), "パーが " + pa + "/200");
        }

        [Test]
        public void 数が足りないうちや偏りが無いときは決めつけない()
        {
            Assert.That(CountingStrategy.MostUsed(new[] { Hand.Gu, Hand.Pa }), Is.Null);
            Assert.That(CountingStrategy.MostUsed(new[] { Hand.Gu, Hand.Choki, Hand.Pa }), Is.Null);
            Assert.That(CountingStrategy.MostUsed(new[] { Hand.Gu, Hand.Pa, Hand.Pa }), Is.EqualTo(Hand.Pa));

            var engine = new BattleEngine(new XorShiftRandom(1));
            var player = TestFactory.Fighter("主人公", maxHp: 9999);
            var enemy = TestFactory.Fighter("数見", maxHp: 9999);
            var state = engine.Start(player, enemy);
            engine.ResolveTurn(state, new BattleAction(Hand.Gu, WeaponSlot.Main), new BattleAction(Hand.Choki, WeaponSlot.Main));
            engine.ResolveTurn(state, new BattleAction(Hand.Gu, WeaponSlot.Main), new BattleAction(Hand.Choki, WeaponSlot.Main));

            // 2手だけでは数えない（ランダムなので、パーが極端に多くならない）
            var pa = CountChosen(state, engine, enemy, player, Hand.Pa, 7);
            Assert.That(pa, Is.LessThan(100), "パーが " + pa + "/200");
        }

        [Test]
        public void データのstrategyからAIを作る()
        {
            Assert.That(BattleStrategies.Create("counting", new XorShiftRandom(1)), Is.InstanceOf<CountingStrategy>());
            Assert.That(BattleStrategies.Create("simple", new XorShiftRandom(1)), Is.InstanceOf<SimpleStrategy>());
            Assert.That(BattleStrategies.Create(null, new XorShiftRandom(1)), Is.InstanceOf<SimpleStrategy>());
        }
    }
}

using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class BattleEngineTests
    {
        private static BattleEngine Engine(IRandomSource random = null)
        {
            return new BattleEngine(random ?? TestFactory.NoCritical());
        }

        [Test]
        public void 勝った側だけがダメージを与える()
        {
            var engine = Engine();
            var player = TestFactory.Fighter("主人公", level: 2);
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Choki, WeaponSlot.Main));

            Assert.That(result.Outcome, Is.EqualTo(JankenOutcome.Win));
            Assert.That(result.Damage, Is.EqualTo(16)); // 威力10 ＋ Lv2 × 3
            Assert.That(enemy.Hp, Is.EqualTo(84));
            Assert.That(player.Hp, Is.EqualTo(100));
        }

        [Test]
        public void 負けると相手にダメージを受ける()
        {
            var engine = Engine();
            var player = TestFactory.Fighter("主人公");
            var enemy = TestFactory.Fighter("ヤンキー", level: 4);
            var state = engine.Start(player, enemy);

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Pa, WeaponSlot.Main));

            Assert.That(result.Outcome, Is.EqualTo(JankenOutcome.Lose));
            Assert.That(result.Damage, Is.EqualTo(22)); // 威力10 ＋ Lv4 × 3
            Assert.That(player.Hp, Is.EqualTo(78));
            Assert.That(enemy.Hp, Is.EqualTo(100));
        }

        [Test]
        public void あいこは両者のダメージを足して半分を両者が受ける_ゲージは増えない()
        {
            var engine = Engine();
            var player = new Fighter("主人公", TestFactory.Stats(), TestFactory.MainOnlyDeck("p", power: 17)); // 攻撃力 3 と合わせて 20
            var enemy = new Fighter("ヤンキー", TestFactory.Stats(), TestFactory.MainOnlyDeck("e", power: 7)); // 10
            var state = engine.Start(player, enemy);

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Pa, WeaponSlot.Main),
                new BattleAction(Hand.Pa, WeaponSlot.Main));

            Assert.That(result.Outcome, Is.EqualTo(JankenOutcome.Draw));
            Assert.That(result.DrawDamage, Is.EqualTo(15), "(20 + 10) / 2");
            Assert.That(result.PlayerDrawDamage, Is.EqualTo(15));
            Assert.That(result.EnemyDrawDamage, Is.EqualTo(15));
            Assert.That(player.Hp, Is.EqualTo(85));
            Assert.That(enemy.Hp, Is.EqualTo(85));
            Assert.That(result.Damage, Is.EqualTo(0), "勝ったときのダメージではない");
            Assert.That(result.AttackWeapon, Is.Null);
            Assert.That(result.IsCritical, Is.False);
            Assert.That(player.Gauge, Is.EqualTo(0));
            Assert.That(enemy.Gauge, Is.EqualTo(0));
        }

        [Test]
        public void あいこのダメージを0にすると前のルールになる()
        {
            var engine = new BattleEngine(TestFactory.NoCritical(), new BattleRules { DrawDamagePercent = 0 });
            var player = TestFactory.Fighter("主人公");
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            var result = engine.ResolveTurn(state, new BattleAction(Hand.Gu, WeaponSlot.Main), new BattleAction(Hand.Gu, WeaponSlot.Main));
            Assert.That(result.DrawDamage, Is.EqualTo(0));
            Assert.That(player.Hp, Is.EqualTo(100));
        }

        [Test]
        public void あいこで両方倒れたら両者ダウン()
        {
            var engine = Engine();
            var player = new Fighter("主人公", TestFactory.Stats(maxHp: 10), TestFactory.MainOnlyDeck("p", power: 17));
            var enemy = new Fighter("ヤンキー", TestFactory.Stats(maxHp: 10), TestFactory.MainOnlyDeck("e", power: 17));
            var state = engine.Start(player, enemy);

            var result = engine.ResolveTurn(state, new BattleAction(Hand.Gu, WeaponSlot.Main), new BattleAction(Hand.Gu, WeaponSlot.Main));
            Assert.That(result.Status, Is.EqualTo(BattleStatus.DoubleKnockOut));
        }

        [Test]
        public void 勝つとゲージが溜まる()
        {
            var engine = Engine();
            var player = TestFactory.Fighter("主人公");
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Choki, WeaponSlot.Main));

            Assert.That(player.Gauge, Is.EqualTo(20)); // 誰でも同じだけ溜まる
            Assert.That(enemy.Gauge, Is.EqualTo(0));
        }

        [Test]
        public void クリティカルが乗る()
        {
            var engine = Engine(TestFactory.AlwaysCritical());
            var player = TestFactory.Fighter("主人公", level: 4, critical: 50);
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Choki, WeaponSlot.Main));

            Assert.That(result.IsCritical, Is.True);
            Assert.That(result.Damage, Is.EqualTo(33)); // (10 ＋ 12) × 1.5
        }

        [Test]
        public void サブウェポンは指定ターン数だけ使えなくなる()
        {
            var engine = Engine();
            var deck = TestFactory.MainOnlyDeck("p");
            deck.Set(TestFactory.Weapon("p_sub", Hand.Gu, WeaponSlot.Sub, power: 30, cooldown: 2));
            var player = new Fighter("主人公", TestFactory.Stats(), deck);
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);
            var sub = new BattleAction(Hand.Gu, WeaponSlot.Sub);
            var main = new BattleAction(Hand.Gu, WeaponSlot.Main);
            var enemyMain = new BattleAction(Hand.Choki, WeaponSlot.Main);

            engine.ResolveTurn(state, sub, enemyMain);
            Assert.That(engine.CanAct(player, sub).IsAvailable, Is.False, "使った直後は使えない");

            engine.ResolveTurn(state, main, enemyMain);
            Assert.That(engine.CanAct(player, sub).IsAvailable, Is.False, "1ターン後もまだ使えない");

            engine.ResolveTurn(state, main, enemyMain);
            Assert.That(engine.CanAct(player, sub).IsAvailable, Is.True, "2ターン経てば使える");
        }

        [Test]
        public void スペシャルはゲージが満タンでないと使えない()
        {
            var engine = Engine();
            var deck = TestFactory.MainOnlyDeck("p");
            deck.Set(TestFactory.Weapon("p_special", Hand.Gu, WeaponSlot.Special, power: 50));
            var player = new Fighter("主人公", TestFactory.Stats(), deck);
            var special = new BattleAction(Hand.Gu, WeaponSlot.Special);

            Assert.That(engine.CanAct(player, special).IsAvailable, Is.False);
            Assert.That(engine.CanAct(player, special).Reason, Does.Contain("ゲージ"));
        }

        [Test]
        public void スペシャルで負けると不発になりゲージだけ減る()
        {
            var engine = Engine();
            var deck = TestFactory.MainOnlyDeck("p");
            deck.Set(TestFactory.Weapon("p_special", Hand.Gu, WeaponSlot.Special, power: 50, gaugeCost: 20));
            var player = new Fighter("主人公", TestFactory.Stats(), deck);
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            // まず1勝してゲージを 20 溜める
            engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Choki, WeaponSlot.Main));
            Assert.That(player.Gauge, Is.EqualTo(20));

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Special),
                new BattleAction(Hand.Pa, WeaponSlot.Main));

            Assert.That(result.PlayerSpecialFizzled, Is.True);
            Assert.That(player.Gauge, Is.EqualTo(0));
            Assert.That(enemy.Hp, Is.EqualTo(87), "最初の1勝の 13 だけ。不発なのでスペシャルのダメージは入らない");
        }

        [Test]
        public void スペシャルを発動したことが結果に出る()
        {
            var engine = Engine();
            var deck = TestFactory.MainOnlyDeck("p");
            deck.Set(TestFactory.Weapon("p_special", Hand.Gu, WeaponSlot.Special, power: 50, gaugeCost: 20));
            var player = new Fighter("主人公", TestFactory.Stats(), deck);
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            var first = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Choki, WeaponSlot.Main));
            Assert.That(first.PlayerUsedSpecial, Is.False);

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Special),
                new BattleAction(Hand.Choki, WeaponSlot.Main));

            Assert.That(result.PlayerUsedSpecial, Is.True);
            Assert.That(result.EnemyUsedSpecial, Is.False);
        }

        [Test]
        public void あいこならスペシャルのゲージは消費しない()
        {
            var engine = Engine();
            var deck = TestFactory.MainOnlyDeck("p");
            deck.Set(TestFactory.Weapon("p_special", Hand.Gu, WeaponSlot.Special, power: 50, gaugeCost: 20));
            var player = new Fighter("主人公", TestFactory.Stats(), deck);
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Choki, WeaponSlot.Main));

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Special),
                new BattleAction(Hand.Gu, WeaponSlot.Main));

            Assert.That(result.Outcome, Is.EqualTo(JankenOutcome.Draw));
            Assert.That(player.Gauge, Is.EqualTo(20));
            Assert.That(result.PlayerSpecialFizzled, Is.False);
            Assert.That(result.PlayerUsedSpecial, Is.False, "あいこではスペシャルを発動しない");
            Assert.That(result.DrawDamage, Is.EqualTo(13), "スペシャルの分は同じ手のメインで数える：(13 + 13) / 2");
        }

        [Test]
        public void 封じ効果で相手の手が使えなくなる()
        {
            var engine = Engine();
            var deck = TestFactory.MainOnlyDeck("p");
            deck.Set(TestFactory.Weapon(
                "p_seal",
                Hand.Gu,
                WeaponSlot.Sub,
                power: 5,
                cooldown: 3,
                effects: new List<WeaponEffect>
                {
                    new WeaponEffect(WeaponEffectType.SealHand, 0, 1, Hand.Choki),
                }));
            var player = new Fighter("主人公", TestFactory.Stats(), deck);
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Sub),
                new BattleAction(Hand.Choki, WeaponSlot.Main));

            Assert.That(enemy.IsHandSealed(Hand.Choki), Is.True);
            Assert.That(engine.CanAct(enemy, new BattleAction(Hand.Choki, WeaponSlot.Main)).IsAvailable, Is.False);
            Assert.That(engine.CanAct(enemy, new BattleAction(Hand.Gu, WeaponSlot.Main)).IsAvailable, Is.True);

            engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Gu, WeaponSlot.Main));

            Assert.That(enemy.IsHandSealed(Hand.Choki), Is.False, "1ターンで封じが解ける");
        }

        [Test]
        public void HPが0になると決着する()
        {
            var engine = Engine();
            var player = TestFactory.Fighter("主人公", level: 30);
            var enemy = TestFactory.Fighter("ヤンキー", maxHp: 30);
            var state = engine.Start(player, enemy);

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Choki, WeaponSlot.Main));

            Assert.That(result.Status, Is.EqualTo(BattleStatus.PlayerWin));
            Assert.That(state.IsFinished, Is.True);
            Assert.That(enemy.Hp, Is.EqualTo(0));
            Assert.That(
                () => engine.ResolveTurn(
                    state,
                    new BattleAction(Hand.Gu, WeaponSlot.Main),
                    new BattleAction(Hand.Choki, WeaponSlot.Main)),
                Throws.InvalidOperationException);
        }

        [Test]
        public void 使えない選択は例外になる()
        {
            var engine = Engine();
            var player = TestFactory.Fighter("主人公");
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            Assert.That(
                () => engine.ResolveTurn(
                    state,
                    new BattleAction(Hand.Gu, WeaponSlot.Sub),
                    new BattleAction(Hand.Choki, WeaponSlot.Main)),
                Throws.InvalidOperationException);
        }

        [Test]
        public void 相手AIは手を固定しない()
        {
            // スペシャルがグーにしか無い相手でも、毎ターン同じ手を出し続けないこと。
            // （固定されると、同じ手を返す相手とあいこのまま永久に終わらなくなる）
            var engine = Engine();
            var deck = TestFactory.MainOnlyDeck("e");
            deck.Set(TestFactory.Weapon("e_special", Hand.Gu, WeaponSlot.Special, power: 50, gaugeCost: 0));
            var enemy = new Fighter("相手", TestFactory.Stats(), deck);
            var player = TestFactory.Fighter("主人公");
            var state = engine.Start(player, enemy);
            var strategy = new SimpleStrategy(new XorShiftRandom(99));

            var hands = new HashSet<Hand>();
            for (var i = 0; i < 40; i++)
            {
                hands.Add(strategy.Choose(engine, state, enemy, player).Hand);
            }

            Assert.That(hands.Count, Is.GreaterThan(1), "毎回同じ手しか出していない");
        }

        [Test]
        public void 簡易AI同士の戦いは必ず決着する()
        {
            // あいこが延々と続いて終わらない組み合わせが無いことを確かめる
            for (var seed = 1; seed <= 20; seed++)
            {
                var random = new XorShiftRandom(seed);
                var engine = new BattleEngine(random);
                var deck = TestFactory.MainOnlyDeck("e");
                deck.Set(TestFactory.Weapon("e_special", Hand.Gu, WeaponSlot.Special, power: 50, gaugeCost: 0));
                var player = new Fighter("主人公", TestFactory.Stats(), deck);
                var enemy = new Fighter("相手", TestFactory.Stats(), TestFactory.MainOnlyDeck("f"));
                var state = engine.Start(player, enemy);
                var playerStrategy = new SimpleStrategy(random);
                var enemyStrategy = new SimpleStrategy(random);

                while (!state.IsFinished && state.TurnNumber < 300)
                {
                    engine.ResolveTurn(
                        state,
                        playerStrategy.Choose(engine, state, player, enemy),
                        enemyStrategy.Choose(engine, state, enemy, player));
                }

                Assert.That(state.IsFinished, Is.True, "seed " + seed + " で決着しなかった");
            }
        }

        [Test]
        public void 相手AIは使える選択だけを選ぶ()
        {
            var engine = Engine();
            var random = new XorShiftRandom(12345);
            var strategy = new SimpleStrategy(random);
            var player = TestFactory.Fighter("主人公");
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            for (var i = 0; i < 20; i++)
            {
                var action = strategy.Choose(engine, state, enemy, player);
                Assert.That(engine.CanAct(enemy, action).IsAvailable, Is.True);
            }
        }

        [Test]
        public void メインアーツが空の手は素手で戦える()
        {
            var engine = Engine();
            var player = new Fighter("主人公", TestFactory.Stats(), new Deck());
            var enemy = TestFactory.Fighter("ヤンキー");
            var state = engine.Start(player, enemy);

            Assert.That(engine.CanAct(player, new BattleAction(Hand.Gu, WeaponSlot.Main)).IsAvailable, Is.True);
            Assert.That(engine.CanAct(player, new BattleAction(Hand.Gu, WeaponSlot.Sub)).IsAvailable, Is.False, "サブはセットしないと使えない");
            Assert.That(engine.CanAct(player, new BattleAction(Hand.Gu, WeaponSlot.Special)).IsAvailable, Is.False);

            var result = engine.ResolveTurn(
                state,
                new BattleAction(Hand.Gu, WeaponSlot.Main),
                new BattleAction(Hand.Choki, WeaponSlot.Main));

            Assert.That(result.AttackWeapon.Name, Is.EqualTo("素手"));
            Assert.That(result.Damage, Is.EqualTo(3), "威力0 ＋ Lv1 × 3");
        }
    }
}

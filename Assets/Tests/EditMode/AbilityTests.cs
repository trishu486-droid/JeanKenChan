using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class AbilityTests
    {
        private static readonly BattleAction Gu = new BattleAction(Hand.Gu, WeaponSlot.Main);
        private static readonly BattleAction Choki = new BattleAction(Hand.Choki, WeaponSlot.Main);
        private static readonly BattleAction Pa = new BattleAction(Hand.Pa, WeaponSlot.Main);

        private static AbilityDef Ability(AbilityTrigger trigger, int amount = 0, int percent = 0, int max = 0, int cost = 3)
        {
            return new AbilityDef
            {
                Id = "ab_test", Name = "テスト", Cost = cost, Trigger = trigger, Amount = amount, Percent = percent, Max = max,
            };
        }

        private static Fighter With(AbilityDef ability, int maxHp = 100)
        {
            // Lv1 の攻撃力 3 を足して、ちょうど 20 ダメージになる威力
            var deck = TestFactory.MainOnlyDeck("p", power: 17);
            deck.Ability = ability;
            return new Fighter("主人公", TestFactory.Stats(maxHp), deck);
        }

        private static BattleEngine Engine()
        {
            return new BattleEngine(TestFactory.NoCritical());
        }

        [Test]
        public void 特殊能力のコストはデッキのコストに入る()
        {
            var deck = TestFactory.MainOnlyDeck("p");
            Assert.That(deck.TotalCost, Is.EqualTo(6));
            deck.Ability = Ability(AbilityTrigger.DrawHeal, cost: 3);
            Assert.That(deck.TotalCost, Is.EqualTo(9));
            Assert.That(deck.Validate(8).IsValid, Is.False, "コスト上限を超える");
        }

        [Test]
        public void あいこで回復する()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.DrawHeal, amount: 6));
            var enemy = TestFactory.Fighter("相手", TestFactory.MainOnlyDeck("e", power: 17));
            var state = engine.Start(player, enemy);

            engine.ResolveTurn(state, Choki, Gu); // 負けて 20 ダメージ
            engine.ResolveTurn(state, Gu, Gu); // あいこ（(20 + 20) / 2 = 20 ダメージを受けてから 6 回復）

            Assert.That(player.Hp, Is.EqualTo(66));
        }

        [Test]
        public void あいこでゲージが溜まる()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.DrawGauge, amount: 15));
            var plain = TestFactory.Fighter("相手");
            var state = engine.Start(player, plain);

            engine.ResolveTurn(state, Gu, Gu);

            Assert.That(player.Gauge - plain.Gauge, Is.EqualTo(15));
        }

        [Test]
        public void 負けた次に勝つと威力が上がる()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.Comeback, percent: 50));
            var enemy = TestFactory.Fighter("相手", TestFactory.MainOnlyDeck("e", power: 1));
            var state = engine.Start(player, enemy);

            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(20), "負けていないときは普通");
            engine.ResolveTurn(state, Choki, Gu); // 負け
            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(30), "負けた次の勝ちは +50%");
            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(20), "その次は普通");
        }

        [Test]
        public void あいこの次に勝つとクリティカル確定にできる()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.AfterDraw, amount: 1, percent: 50));
            var enemy = TestFactory.Fighter("相手");
            var state = engine.Start(player, enemy);

            engine.ResolveTurn(state, Gu, Gu);
            var hit = engine.ResolveTurn(state, Gu, Choki);

            Assert.That(hit.IsCritical, Is.True);
            Assert.That(hit.Damage, Is.EqualTo(20 * BattleRules.Default.CriticalPercent / 100 * 150 / 100));
        }

        [Test]
        public void 一ターン目に勝つと威力が上がる()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.FirstStrike, percent: 60));
            var state = engine.Start(player, TestFactory.Fighter("相手"));

            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(32));
            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(20));
        }

        [Test]
        public void HPが少ないと威力が上がる()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.LowHpPower, amount: 30, percent: 40));
            var enemy = TestFactory.Fighter("相手", TestFactory.MainOnlyDeck("e", power: 72));
            var state = engine.Start(player, enemy);

            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(20));
            engine.ResolveTurn(state, Choki, Gu); // 75 ダメージで残り 25
            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(28));
        }

        [Test]
        public void 連勝するたびに威力が上がり上限で止まる()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.Streak, percent: 25, max: 50));
            var enemy = TestFactory.Fighter("相手", maxHp: 1000);
            var state = engine.Start(player, enemy);

            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(20));
            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(25));
            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(30));
            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(30), "上限 +50%");
            engine.ResolveTurn(state, Gu, Gu); // あいこで連勝が切れる
            Assert.That(engine.ResolveTurn(state, Gu, Choki).Damage, Is.EqualTo(20));
        }

        [Test]
        public void 勝つと回復し与えたダメージの一部も回復する()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.WinHeal, amount: 5, percent: 50));
            var enemy = TestFactory.Fighter("相手", TestFactory.MainOnlyDeck("e", power: 27));
            var state = engine.Start(player, enemy);

            engine.ResolveTurn(state, Choki, Gu); // 30 ダメージで 70
            engine.ResolveTurn(state, Gu, Choki); // 20 与えて 5 + 10 回復

            Assert.That(player.Hp, Is.EqualTo(85));
        }

        [Test]
        public void 負けたときのダメージが減る()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.LoseGuard, percent: 25));
            var enemy = TestFactory.Fighter("相手", TestFactory.MainOnlyDeck("e", power: 37));
            var state = engine.Start(player, enemy);

            Assert.That(engine.ResolveTurn(state, Choki, Gu).Damage, Is.EqualTo(30));
        }

        [Test]
        public void ゲージが溜まった状態で始まる()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.StartGauge, amount: 100));

            engine.Start(player, TestFactory.Fighter("相手"));

            Assert.That(player.Gauge, Is.EqualTo(BattleRules.Default.GaugeMax));
        }

        [Test]
        public void 一回だけ倒れずに耐えて回復できる()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.LastStand, percent: 50));
            var enemy = TestFactory.Fighter("相手", TestFactory.MainOnlyDeck("e", power: 150));
            var state = engine.Start(player, enemy);

            engine.ResolveTurn(state, Choki, Gu);
            Assert.That(player.Hp, Is.EqualTo(50), "HP 1 で耐えて、最大の 50% まで回復");
            Assert.That(state.Status, Is.EqualTo(BattleStatus.InProgress));

            engine.ResolveTurn(state, Choki, Gu);
            Assert.That(player.IsDefeated, Is.True, "2回目は耐えない");
        }

        [Test]
        public void おまかせ編成ではいちばん強い特殊能力を付ける()
        {
            var weapons = new List<WeaponDef>();
            foreach (var hand in JankenRule.AllHands())
            {
                weapons.Add(TestFactory.Weapon("m_" + HandId.ToId(hand), hand, WeaponSlot.Main, cost: 2));
            }

            var cheap = Ability(AbilityTrigger.DrawHeal, cost: 2);
            cheap.Id = "ab_cheap";
            var strong = Ability(AbilityTrigger.Streak, cost: 6);
            strong.Id = "ab_strong";

            Assert.That(DeckBuilder.BuildWithinCost(weapons, 12, new[] { cheap, strong }).Ability.Id, Is.EqualTo("ab_strong"));
            Assert.That(DeckBuilder.BuildWithinCost(weapons, 10, new[] { cheap, strong }).Ability.Id, Is.EqualTo("ab_cheap"), "入らなければ次");
        }

        [Test]
        public void 実データの特殊能力が読み込めて入手できる()
        {
            var database = GameDataFilesTests.Load();
            Assert.That(database.AbilityList.Count, Is.GreaterThanOrEqualTo(10));

            var progress = new GameProgress();
            AbilityUnlockService.GrantInitial(database.AbilityList, progress);
            Assert.That(progress.OwnedAbilityIds, Does.Contain("ab_hitoiki"));
            Assert.That(progress.OwnedAbilityIds, Does.Not.Contain("ab_okawari"), "イベントでもらうチャームは最初は持っていない");

            foreach (var hand in new[] { Hand.Gu, Hand.Choki, Hand.Pa })
            {
                progress.Stats[hand].Level = 10;
            }

            Assert.That(AbilityUnlockService.GrantByLevel(database.AbilityList, progress), Is.Empty, "チャームはレベルアップでは手に入らない");
            Assert.That(database.AbilityList.Where(a => a.Obtain?.Type == "levelUp"), Is.Empty);
        }

        [Test]
        public void レベルアップで手に入るチャームは読み込みでエラーになる()
        {
            var database = GameDataFilesTests.Load();
            database.Ability("ab_hitoiki").Obtain = new WeaponObtain { Type = "levelUp", Hand = Hand.Gu, Level = 5 };
            Assert.That(() => GameDatabaseLoader.Validate(database), Throws.Exception.With.Message.Contains("ab_hitoiki"));
        }

        [Test]
        public void 特殊能力はセーブして読み直せる()
        {
            var progress = new GameProgress();
            progress.OwnedAbilityIds.Add("ab_hitoiki");
            progress.EquippedAbilityId = "ab_hitoiki";

            var loaded = Core.Save.SaveSerializer.FromJson(Core.Save.SaveSerializer.ToJson(progress));

            Assert.That(loaded.OwnedAbilityIds, Does.Contain("ab_hitoiki"));
            Assert.That(loaded.EquippedAbilityId, Is.EqualTo("ab_hitoiki"));
        }

        [Test]
        public void 発動した特殊能力がどちらのものか結果に出る()
        {
            var engine = Engine();
            var player = With(Ability(AbilityTrigger.LoseGuard, percent: 25));
            var enemy = TestFactory.Fighter("相手", TestFactory.MainOnlyDeck("e", power: 40));
            var state = engine.Start(player, enemy);

            var guarded = engine.ResolveTurn(state, Choki, Gu); // 負けて、ダメージを減らす
            Assert.That(guarded.PlayerAbilityActivated, Is.True);
            Assert.That(guarded.EnemyAbilityActivated, Is.False);

            var won = engine.ResolveTurn(state, Gu, Choki); // 勝ったときは発動しない
            Assert.That(won.PlayerAbilityActivated, Is.False);
            Assert.That(won.EnemyAbilityActivated, Is.False);
        }

        [Test]
        public void 相手の特殊能力が発動したことも結果に出る()
        {
            var engine = Engine();
            var player = TestFactory.Fighter("主人公", TestFactory.MainOnlyDeck("p", power: 20));
            var enemy = With(Ability(AbilityTrigger.DrawGauge, amount: 15));
            var state = engine.Start(player, enemy);

            var result = engine.ResolveTurn(state, Gu, Gu);

            Assert.That(result.EnemyAbilityActivated, Is.True);
            Assert.That(result.PlayerAbilityActivated, Is.False);
        }
        [Test]
        public void スペシャルを撃ったあと一回だけゲージが戻る()
        {
            var engine = Engine();
            var ability = Ability(AbilityTrigger.StartGauge, amount: 100);
            ability.RefillAfterSpecial = 50;
            var player = With(ability);
            var max = BattleRules.Default.GaugeMax;
            player.Deck.Set(TestFactory.Weapon("p_special", Hand.Gu, WeaponSlot.Special, power: 50, gaugeCost: max));
            var enemy = TestFactory.Fighter("相手", TestFactory.MainOnlyDeck("e", power: 1), maxHp: 1000);
            var state = engine.Start(player, enemy);
            var special = new BattleAction(Hand.Gu, WeaponSlot.Special);
            var choki = new BattleAction(Hand.Choki, WeaponSlot.Main);

            var first = engine.ResolveTurn(state, special, choki);
            Assert.That(first.PlayerUsedSpecial, Is.True);
            Assert.That(player.Gauge, Is.GreaterThanOrEqualTo(50), "撃ったあと、ゲージが半分まで戻る");
            Assert.That(first.LogLines, Has.Some.Contains("ゲージが戻った"));

            var gu = new BattleAction(Hand.Gu, WeaponSlot.Main);
            for (var i = 0; i < 20 && player.Gauge < max; i++)
            {
                engine.ResolveTurn(state, gu, choki);
            }

            var second = engine.ResolveTurn(state, special, choki);
            Assert.That(second.PlayerUsedSpecial, Is.True);
            Assert.That(player.Gauge, Is.LessThan(50), "2回目は戻らない");
        }
    }
}

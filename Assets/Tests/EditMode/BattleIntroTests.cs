using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>バトル前の紹介（enemies.json の "intro"、characters.json の player の "battleIntro"。2026-12-19）。</summary>
    public class BattleIntroTests
    {
        private static Fighter Fighter(int gu, int choki, int pa)
        {
            var stats = TestFactory.Stats();
            stats[Hand.Gu].Level = gu;
            stats[Hand.Choki].Level = choki;
            stats[Hand.Pa].Level = pa;
            var deck = TestFactory.MainOnlyDeck("p");
            deck.Set(TestFactory.Weapon("p_pa_special", Hand.Pa, WeaponSlot.Special));
            deck.Ability = new AbilityDef { Id = "ab_first", Name = "最初の一手のお守り" };
            return new Fighter("主人公", stats, deck);
        }

        private static readonly CharacterDef Player = new CharacterDef
        {
            Id = "player",
            Name = "主人公",
            BattleIntro = new Dictionary<string, IReadOnlyList<string>>
            {
                { "pa", new[] { "{player}、パーが得意。" } },
                { "even", new[] { "{player}、すきがない。" } },
            },
        };

        [Test]
        public void 主人公の札は得意な手の紹介とスペシャルとチャームを出す()
        {
            var card = BattleIntro.ForPlayer(Fighter(2, 3, 7), "たろう", Player, new QueuedRandom(0));
            Assert.That(card.Name, Is.EqualTo("たろう"));
            Assert.That(card.IsOwnSide, Is.True);
            Assert.That(card.Levels[Hand.Pa], Is.EqualTo(7));
            Assert.That(card.BestHand, Is.EqualTo(Hand.Pa));
            Assert.That(card.Line, Is.EqualTo("{player}、パーが得意。"));
            Assert.That(card.Speaker, Is.EqualTo("commentator"));
            Assert.That(card.SpecialHands, Is.EqualTo(new[] { Hand.Pa }));
            Assert.That(card.CharmName, Is.EqualTo("最初の一手のお守り"));
            Assert.That(card.HidesSpecials, Is.False);
        }

        [Test]
        public void いちばんが2つなら得意な手は無く_evenの紹介()
        {
            var card = BattleIntro.ForPlayer(Fighter(5, 5, 1), "たろう", Player, new QueuedRandom(0));
            Assert.That(card.BestHand, Is.Null);
            Assert.That(card.Line, Is.EqualTo("{player}、すきがない。"));
        }

        [Test]
        public void 相手の札はスペシャルとチャームを伏せる()
        {
            var enemy = new EnemyDef { Id = "en_yankee", Name = "ヤンキー", IntroLines = new[] { "駅前のヤンキーだ！" } };
            var card = BattleIntro.ForEnemy(Fighter(6, 2, 2), enemy, new QueuedRandom(0));
            Assert.That(card.Name, Is.EqualTo("ヤンキー"));
            Assert.That(card.IsOwnSide, Is.False);
            Assert.That(card.BestHand, Is.EqualTo(Hand.Gu));
            Assert.That(card.HidesSpecials, Is.True);
            Assert.That(card.SpecialHands, Is.Empty);
            Assert.That(card.CharmName, Is.Null);
            Assert.That(card.Line, Is.EqualTo("駅前のヤンキーだ！"));
        }

        [Test]
        public void 紹介を言う人がいなければエラー_キーのまちがいもエラー()
        {
            MemoryDataSource Source(string enemyExtra, string playerExtra) => new MemoryDataSource()
                .Add("characters.json", @"[ { ""id"": ""player"", ""name"": ""主人公"" " + playerExtra + @" }, { ""id"": ""commentator"", ""name"": ""実況"" } ]")
                .Add("enemies.json", @"[ { ""id"": ""en_yankee"", ""name"": ""ヤンキー"" " + enemyExtra + @" } ]");

            var ok = GameDatabaseLoader.Load(Source(@", ""intro"": [""来た！""]", @", ""battleIntro"": { ""gu"": [""グー！""] }"));
            Assert.That(ok.Enemy("en_yankee").IntroLines, Is.EqualTo(new[] { "来た！" }));
            Assert.That(ok.Characters["player"].BattleIntro["gu"], Is.EqualTo(new[] { "グー！" }));

            Assert.That(() => GameDatabaseLoader.Load(Source(@", ""introSpeaker"": ""nobody""", string.Empty)), Throws.InstanceOf<DataLoadException>());
            Assert.That(() => GameDatabaseLoader.Load(Source(string.Empty, @", ""battleIntro"": { ""rock"": [""x""] }")), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 同梱データ_相手はみんな紹介があり_主人公は4通りある()
        {
            var database = GameDataFilesTests.Load();
            foreach (var enemy in database.EnemyList)
            {
                Assert.That(enemy.IntroLines, Is.Not.Empty, enemy.Id);
            }

            foreach (var key in new[] { "gu", "choki", "pa", "even" })
            {
                Assert.That(database.Characters["player"].BattleIntro[key], Is.Not.Empty, key);
            }
        }
    }
}

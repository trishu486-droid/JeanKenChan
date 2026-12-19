using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>バトル前の紹介（enemies.json の "title"、characters.json の player の "battleTitle"。2026-12-19）。</summary>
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
            BattleTitles = new Dictionary<string, string>
            {
                { "pa", "包みこむパー" },
                { "even", "すきのない三拍子" },
            },
        };

        [Test]
        public void 主人公の札は得意な手の二つ名とスペシャルとチャームを出す()
        {
            var card = BattleIntro.ForPlayer(Fighter(2, 3, 7), "たろう", Player);
            Assert.That(card.Name, Is.EqualTo("たろう"));
            Assert.That(card.IsOwnSide, Is.True);
            Assert.That(card.Levels[Hand.Pa], Is.EqualTo(7));
            Assert.That(card.BestHand, Is.EqualTo(Hand.Pa));
            Assert.That(card.Title, Is.EqualTo("包みこむパー"));
            Assert.That(card.SpecialHands, Is.EqualTo(new[] { Hand.Pa }));
            Assert.That(card.CharmName, Is.EqualTo("最初の一手のお守り"));
            Assert.That(card.HidesSpecials, Is.False);
        }

        [Test]
        public void いちばんが2つなら得意な手は無く_evenの二つ名()
        {
            var card = BattleIntro.ForPlayer(Fighter(5, 5, 1), "たろう", Player);
            Assert.That(card.BestHand, Is.Null);
            Assert.That(card.Title, Is.EqualTo("すきのない三拍子"));
        }

        [Test]
        public void 相手の札はスペシャルを伏せ_チャームは出す()
        {
            var enemy = new EnemyDef { Id = "en_yankee", Name = "ヤンキー", Title = "駅前の暴れん坊" };
            var card = BattleIntro.ForEnemy(Fighter(6, 2, 2), enemy);
            Assert.That(card.Name, Is.EqualTo("ヤンキー"));
            Assert.That(card.IsOwnSide, Is.False);
            Assert.That(card.BestHand, Is.EqualTo(Hand.Gu));
            Assert.That(card.HidesSpecials, Is.True);
            Assert.That(card.SpecialHands, Is.Empty);
            Assert.That(card.CharmName, Is.EqualTo("最初の一手のお守り"), "2026-12-19：相手のチャームも出す（決勝の井上）");
            Assert.That(card.Title, Is.EqualTo("駅前の暴れん坊"));
        }

        [Test]
        public void 二つ名を読み_主人公のキーのまちがいはエラー()
        {
            MemoryDataSource Source(string enemyExtra, string playerExtra) => new MemoryDataSource()
                .Add("characters.json", @"[ { ""id"": ""player"", ""name"": ""主人公"" " + playerExtra + @" } ]")
                .Add("enemies.json", @"[ { ""id"": ""en_yankee"", ""name"": ""ヤンキー"" " + enemyExtra + @" } ]");

            var ok = GameDatabaseLoader.Load(Source(@", ""title"": ""駅前の暴れん坊""", @", ""battleTitle"": { ""gu"": ""まっすぐなグー"" }"));
            Assert.That(ok.Enemy("en_yankee").Title, Is.EqualTo("駅前の暴れん坊"));
            Assert.That(ok.Characters["player"].BattleTitles["gu"], Is.EqualTo("まっすぐなグー"));

            Assert.That(() => GameDatabaseLoader.Load(Source(string.Empty, @", ""battleTitle"": { ""rock"": ""x"" }")), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 同梱データ_相手はみんな二つ名があり_主人公は4通りある()
        {
            var database = GameDataFilesTests.Load();
            foreach (var enemy in database.EnemyList)
            {
                Assert.That(enemy.Title, Is.Not.Null.And.Not.Empty, enemy.Id);
            }

            foreach (var key in new[] { "gu", "choki", "pa", "even" })
            {
                Assert.That(database.Characters["player"].BattleTitles[key], Is.Not.Empty, key);
            }
        }
    }
}

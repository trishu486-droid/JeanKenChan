using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>チュートリアルのバトルの案内（events.json の "battleGuide"。2026-12-07）。</summary>
    public class BattleGuideTests
    {
        private static MemoryDataSource Source(string guide, string battle = @"""battle"": ""en_yankee"",")
        {
            return new MemoryDataSource()
                .Add("weapons.json", @"[
                  { ""id"": ""wp_gu_jab"", ""hand"": ""gu"", ""slot"": ""main"", ""name"": ""ジャブ"", ""cost"": 2, ""power"": 10 }
                ]")
                .Add("characters.json", @"[ { ""id"": ""aki"", ""name"": ""あき"" }, { ""id"": ""ribbon"", ""name"": ""りぼん"" } ]")
                .Add("enemies.json", @"[
                  { ""id"": ""en_yankee"", ""name"": ""ヤンキー"", ""maxHp"": 10, ""hands"": { ""gu"": { ""level"": 1 } }, ""deck"": [""wp_gu_jab""] }
                ]")
                .Add("events.json", @"[ { ""id"": ""ev_tutorial"", " + battle + @" ""battleGuide"": " + guide + @" } ]");
        }

        [Test]
        public void 案内は相手の手と一言を順に読み_勧める手は相手に勝つ手()
        {
            var database = GameDatabaseLoader.Load(Source(@"[
              { ""enemyHand"": ""gu"", ""text"": ""あいつは最初グーだ。パーを出せ！"" },
              { ""enemyHand"": ""pa"", ""speaker"": ""ribbon"" }
            ]"));

            var guide = database.Events["ev_tutorial"].BattleGuide;
            Assert.That(guide.Count, Is.EqualTo(2));
            Assert.That(guide[0].EnemyHand, Is.EqualTo(Hand.Gu));
            Assert.That(guide[0].PlayerHand, Is.EqualTo(Hand.Pa));
            Assert.That(guide[0].Speaker, Is.EqualTo("aki"));
            Assert.That(guide[0].Text, Is.EqualTo("あいつは最初グーだ。パーを出せ！"));
            Assert.That(guide[1].PlayerHand, Is.EqualTo(Hand.Choki));
            Assert.That(guide[1].Speaker, Is.EqualTo("ribbon"));
            Assert.That(guide[1].Text, Is.Null);
        }

        [Test]
        public void 書かなければ案内は無い()
        {
            var database = GameDatabaseLoader.Load(Source("[]"));
            Assert.That(database.Events["ev_tutorial"].BattleGuide, Is.Empty);
        }

        [Test]
        public void バトルの無いイベントに案内は書けない()
        {
            Assert.That(
                () => GameDatabaseLoader.Load(Source(@"[ { ""enemyHand"": ""gu"" } ]", battle: string.Empty)),
                Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 相手の手の書きまちがいはエラー()
        {
            Assert.That(
                () => GameDatabaseLoader.Load(Source(@"[ { ""enemyHand"": ""rock"" } ]")),
                Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 案内する人は_charactersにいないとエラー()
        {
            Assert.That(
                () => GameDatabaseLoader.Load(Source(@"[ { ""enemyHand"": ""gu"", ""speaker"": ""nobody"" } ]")),
                Throws.InstanceOf<DataLoadException>());
        }
    }
}

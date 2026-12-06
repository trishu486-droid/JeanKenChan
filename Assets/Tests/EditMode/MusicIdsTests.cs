using JeanKenChan.Core.Data;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class MusicIdsTests
    {
        [TestCase(1, "daily_morning")]
        [TestCase(56, "daily_morning")]
        [TestCase(57, "summer_end")]
        [TestCase(59, "summer_end")]
        [TestCase(60, "summer_end")]
        public void 朝の曲は決勝の3日前から夏の終わりになる(int day, string expected)
        {
            Assert.That(MusicIds.Morning(new GameCalendar(day: day)), Is.EqualTo(expected));
        }

        [Test]
        public void 夏の終わりの日数はルールで変えられる()
        {
            var rules = new GameRules { SummerEndDays = 5 };
            Assert.That(MusicIds.Morning(new GameCalendar(rules, 54)), Is.EqualTo(MusicIds.DailyMorning));
            Assert.That(MusicIds.Morning(new GameCalendar(rules, 55)), Is.EqualTo(MusicIds.SummerEnd));
        }

        [Test]
        public void バトルの曲はイベントで選び_書かなければ野良試合の曲()
        {
            Assert.That(MusicIds.Battle(null), Is.EqualTo("battle_normal"));
            Assert.That(MusicIds.Battle(new EventDef { Id = "ev" }), Is.EqualTo("battle_normal"));
            Assert.That(MusicIds.Battle(new EventDef { Id = "ev", BattleMusic = "battle_alien" }), Is.EqualTo("battle_alien"));
        }

        [TestCase("ev_street_match_1", "battle_normal")]
        [TestCase("ev_street_cup_2", "battle_cup")]
        [TestCase("ev_qualifier", "battle_cup")]
        [TestCase("ev_tournament_round1", "battle_finals")]
        [TestCase("ev_finals", "battle_finals")]
        [TestCase("ev_finals_inoue", "battle_inoue")]
        [TestCase("ev_alien_invasion", "battle_alien")]
        public void 大会や決勝は専用のバトルの曲(string eventId, string expected)
        {
            var database = GameDataFilesTests.Load();
            Assert.That(MusicIds.Battle(database.Events[eventId]), Is.EqualTo(expected));
        }

        [Test]
        public void バトルの無いイベントにバトルの曲は書けない()
        {
            var source = new MemoryDataSource()
                .Add("events.json", @"[ { ""id"": ""ev_x"", ""battleMusic"": ""battle_cup"" } ]");
            Assert.That(() => GameDatabaseLoader.Load(source), Throws.InstanceOf<DataLoadException>());
        }

        [TestCase(1)]
        [TestCase(58)]
        public void 夜の曲はいつも1日の終わりの曲(int day)
        {
            Assert.That(MusicIds.Night(new GameCalendar(day: day)), Is.EqualTo("daily_night"));
        }
    }
}

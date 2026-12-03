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

        [TestCase(1)]
        [TestCase(58)]
        public void 夜の曲はいつも1日の終わりの曲(int day)
        {
            Assert.That(MusicIds.Night(new GameCalendar(day: day)), Is.EqualTo("daily_night"));
        }
    }
}

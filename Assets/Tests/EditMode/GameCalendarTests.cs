using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class GameCalendarTests
    {
        [Test]
        public void 初期値は1日目の昼()
        {
            var calendar = new GameCalendar();
            Assert.That(calendar.Day, Is.EqualTo(1));
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Day));
            Assert.That(calendar.RemainingActions, Is.EqualTo(120));
        }

        [Test]
        public void 昼から夜翌日の昼へ進む()
        {
            var calendar = new GameCalendar();
            Assert.That(calendar.Advance(), Is.True);
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Night));
            Assert.That(calendar.Day, Is.EqualTo(1));

            Assert.That(calendar.Advance(), Is.True);
            Assert.That(calendar.Day, Is.EqualTo(2));
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Day));
        }

        [Test]
        public void 全部で120行動して終わる()
        {
            var calendar = new GameCalendar();
            var actions = 1; // 初期状態の1行動分
            while (calendar.Advance())
            {
                actions++;
            }

            Assert.That(actions, Is.EqualTo(120));
            Assert.That(calendar.Day, Is.EqualTo(60));
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Night));
            Assert.That(calendar.IsFinished, Is.True);
            Assert.That(calendar.RemainingActions, Is.EqualTo(0));
        }

        [Test]
        public void 決勝日と宇宙人の日を判定できる()
        {
            var rules = new GameRules();
            Assert.That(new GameCalendar(rules, 60).IsFinalsDay, Is.True);
            Assert.That(new GameCalendar(rules, 59).IsAlienDay, Is.True);
            Assert.That(new GameCalendar(rules, 59).IsFinalsDay, Is.False);
        }

        [Test]
        public void 期間外の日付は作れない()
        {
            Assert.That(() => new GameCalendar(GameRules.Default, 61), Throws.InstanceOf<System.ArgumentOutOfRangeException>());
            Assert.That(() => new GameCalendar(GameRules.Default, 0), Throws.InstanceOf<System.ArgumentOutOfRangeException>());
        }
    }
}

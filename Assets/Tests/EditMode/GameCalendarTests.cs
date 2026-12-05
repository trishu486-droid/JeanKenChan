using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class GameCalendarTests
    {
        [Test]
        public void 初期値は1日目()
        {
            var calendar = new GameCalendar();
            Assert.That(calendar.Day, Is.EqualTo(1));
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Day));
            Assert.That(calendar.RemainingActions, Is.EqualTo(60));
        }

        [Test]
        public void 標準は1日1行動で翌日へ進む()
        {
            var calendar = new GameCalendar();
            Assert.That(calendar.Advance(), Is.True);
            Assert.That(calendar.Day, Is.EqualTo(2));
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Day));
            Assert.That(calendar.ToString(), Is.EqualTo("2日目（金）"));
        }

        [Test]
        public void 全部で60行動して終わる()
        {
            var calendar = new GameCalendar();
            var actions = 1; // 初期状態の1行動分
            while (calendar.Advance())
            {
                actions++;
            }

            Assert.That(actions, Is.EqualTo(60));
            Assert.That(calendar.Day, Is.EqualTo(60));
            Assert.That(calendar.IsFinished, Is.True);
            Assert.That(calendar.RemainingActions, Is.EqualTo(0));
            Assert.That(calendar.Advance(), Is.False);
        }

        [Test]
        public void 昼夜の2行動制にもできる()
        {
            var rules = new GameRules { SlotsPerDay = 2 };
            var calendar = new GameCalendar(rules);
            Assert.That(calendar.RemainingActions, Is.EqualTo(120));
            Assert.That(calendar.Advance(), Is.True);
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Night));
            Assert.That(calendar.Day, Is.EqualTo(1));
            Assert.That(calendar.Advance(), Is.True);
            Assert.That(calendar.Day, Is.EqualTo(2));
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Day));

            var last = new GameCalendar(rules, 60, TimeSlot.Night);
            Assert.That(last.RemainingActions, Is.EqualTo(1));
            Assert.That(last.Advance(), Is.False);
            Assert.That(last.IsFinished, Is.True);
        }

        [Test]
        public void 一日一行動では夜を指定しても昼として扱う()
        {
            var calendar = new GameCalendar(null, 12, TimeSlot.Night);
            Assert.That(calendar.Slot, Is.EqualTo(TimeSlot.Day));
            Assert.That(calendar.RemainingActions, Is.EqualTo(49));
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

        [Test]
        public void 日付は8月1日の木曜から数える()
        {
            Assert.That(new GameCalendar().DateLabel, Is.EqualTo("8/1（木）"));
            Assert.That(new GameCalendar(GameRules.Default, 14).DateLabel, Is.EqualTo("8/14（水）"));
            Assert.That(new GameCalendar(GameRules.Default, 32).DateLabel, Is.EqualTo("9/1（日）"));
            Assert.That(new GameCalendar(GameRules.Default, 60).DateLabel, Is.EqualTo("9/29（日）"));
        }

        [Test]
        public void 残りの日数は今日を含まない()
        {
            Assert.That(new GameCalendar(GameRules.Default, 14).DaysLeft, Is.EqualTo(46));
            Assert.That(new GameCalendar(GameRules.Default, 60).DaysLeft, Is.EqualTo(0));
        }
    }
}

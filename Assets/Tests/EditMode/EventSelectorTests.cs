using System.Collections.Generic;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class EventSelectorTests
    {
        private static EventDef Event(
            string id,
            string place = "convenience_store",
            int priority = 0,
            int dayMin = 1,
            int dayMax = 60,
            TimeSlot? slot = null,
            string heroine = null,
            EventConditions conditions = null,
            bool repeatable = false)
        {
            return new EventDef
            {
                Id = id,
                Place = place,
                Priority = priority,
                DayMin = dayMin,
                DayMax = dayMax,
                TimeSlot = slot,
                Heroine = heroine,
                Repeatable = repeatable,
                Conditions = conditions ?? new EventConditions(),
            };
        }

        [Test]
        public void 場所が違うイベントは発生しない()
        {
            var selector = new EventSelector(new List<EventDef> { Event("ev_a", "gym") });

            Assert.That(selector.Select("convenience_store", new GameProgress()), Is.Null);
            Assert.That(selector.Select("gym", new GameProgress()).Id, Is.EqualTo("ev_a"));
        }

        [Test]
        public void 場所指定なしのイベントはどこでも発生する()
        {
            var selector = new EventSelector(new List<EventDef> { Event("ev_any", place: null) });

            Assert.That(selector.Select("gym", new GameProgress()).Id, Is.EqualTo("ev_any"));
        }

        [Test]
        public void 期間外の日には発生しない()
        {
            var selector = new EventSelector(new List<EventDef> { Event("ev_a", dayMin: 3, dayMax: 20) });
            var progress = new GameProgress();

            Assert.That(selector.Select("convenience_store", progress), Is.Null);

            progress.SetCalendar(new GameCalendar(null, 3));
            Assert.That(selector.Select("convenience_store", progress).Id, Is.EqualTo("ev_a"));

            progress.SetCalendar(new GameCalendar(null, 21));
            Assert.That(selector.Select("convenience_store", progress), Is.Null);
        }

        [Test]
        public void everyDaysの日だけ起き_ほかの日は次の候補になる()
        {
            var shal = Event("ev_shal", priority: 10, dayMin: 7, repeatable: true);
            shal.EveryDays = 3;
            var match = Event("ev_match", priority: 5, repeatable: true);
            var selector = new EventSelector(new List<EventDef> { shal, match });
            var progress = new GameProgress();

            foreach (var day in new[] { 7, 10, 13 })
            {
                progress.SetCalendar(new GameCalendar(null, day));
                Assert.That(selector.Select("convenience_store", progress).Id, Is.EqualTo("ev_shal"), "day " + day);
            }

            foreach (var day in new[] { 1, 6, 8, 9, 11, 12 })
            {
                progress.SetCalendar(new GameCalendar(null, day));
                Assert.That(selector.Select("convenience_store", progress).Id, Is.EqualTo("ev_match"), "day " + day);
            }
        }

        [Test]
        public void 昼夜の2行動制では昼夜の指定を守る()
        {
            var selector = new EventSelector(new List<EventDef> { Event("ev_night", slot: TimeSlot.Night) });
            var progress = new GameProgress(new GameRules { SlotsPerDay = 2 });

            Assert.That(selector.Select("convenience_store", progress), Is.Null);

            progress.Calendar.Advance();
            Assert.That(selector.Select("convenience_store", progress).Id, Is.EqualTo("ev_night"));
        }

        [Test]
        public void フラグ条件を見る()
        {
            var selector = new EventSelector(new List<EventDef>
            {
                Event("ev_a", conditions: new EventConditions
                {
                    FlagsRequired = new[] { "met_heroine1" },
                    FlagsForbidden = new[] { "dated_heroine1" },
                }),
            });
            var progress = new GameProgress();

            Assert.That(selector.Select("convenience_store", progress), Is.Null, "必須フラグが無い");

            progress.Flags.Add("met_heroine1");
            Assert.That(selector.Select("convenience_store", progress).Id, Is.EqualTo("ev_a"));

            progress.Flags.Add("dated_heroine1");
            Assert.That(selector.Select("convenience_store", progress), Is.Null, "禁止フラグが立っている");
        }

        [Test]
        public void 好感度の下限を見る()
        {
            var selector = new EventSelector(new List<EventDef>
            {
                Event("ev_a", heroine: "heroine1", conditions: new EventConditions { AffectionMin = 30 }),
            });
            var progress = new GameProgress();

            Assert.That(selector.Select("convenience_store", progress), Is.Null);

            progress.AddAffection("heroine1", 30);
            Assert.That(selector.Select("convenience_store", progress).Id, Is.EqualTo("ev_a"));
        }

        [Test]
        public void 優先度の高い順同値ならID順に並ぶ()
        {
            var selector = new EventSelector(new List<EventDef>
            {
                Event("ev_b", priority: 5),
                Event("ev_c", priority: 10),
                Event("ev_a", priority: 5),
            });

            var candidates = selector.Candidates("convenience_store", new GameProgress());

            Assert.That(candidates[0].Id, Is.EqualTo("ev_c"));
            Assert.That(candidates[1].Id, Is.EqualTo("ev_a"));
            Assert.That(candidates[2].Id, Is.EqualTo("ev_b"));
        }

        [Test]
        public void 一度発生したイベントは繰り返さない()
        {
            var selector = new EventSelector(new List<EventDef>
            {
                Event("ev_once"),
                Event("ev_repeat", repeatable: true),
            });
            var progress = new GameProgress();
            progress.FiredEventIds.Add("ev_once");
            progress.FiredEventIds.Add("ev_repeat");

            var candidates = selector.Candidates("convenience_store", progress);

            Assert.That(candidates.Count, Is.EqualTo(1));
            Assert.That(candidates[0].Id, Is.EqualTo("ev_repeat"));
        }
    }
}

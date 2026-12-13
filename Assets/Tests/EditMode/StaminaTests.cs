using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Save;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>体力（2026-12-08）。HP とは別で、ジムで過ごすのに払う。休むと戻る。</summary>
    public class StaminaTests
    {
        private static GameSession Session(int day = 20)
        {
            var session = new GameSession(GameDataFilesTests.Load());
            session.Progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "aki_guide_done", "town_tour_done", "met_shal", "met_fly",
                         "met_inoue", "met_ribbon", "met_mea", "met_run", "met_wafu", "wafu_second", "knows_wafu_cafe" })
            {
                session.Progress.Flags.Add(flag);
            }

            return session;
        }

        private static void NextDay(GameSession session)
        {
            if (session.Phase == DayPhase.AfterAction)
            {
                session.EndDay();
            }
        }

        [Test]
        public void はじめは満タンで_ジムで過ごすたびに30減り_足りなければジムに行けない()
        {
            var session = Session();
            Assert.That(session.Progress.Stamina, Is.EqualTo(100));

            for (var i = 0; i < 3; i++)
            {
                var gym = session.ReadyToAct().Visit("gym_bench");
                Assert.That(gym.Training, Is.Not.Null);
                Assert.That(gym.StaminaChange, Is.EqualTo(-30));
                NextDay(session);
            }

            Assert.That(session.Progress.Stamina, Is.EqualTo(10), "夜に寝るだけでは戻らない");
            session.ReadyToAct();
            Assert.That(session.AvailablePlaces().Select(p => p.Id), Does.Not.Contain("training"));
            Assert.That(session.TooTiredPlaces().Select(p => p.Id), Is.EqualTo(new[] { "training" }), "画面で暗くして出す用");
            Assert.That(session.TooTiredPlaces("training").Count, Is.EqualTo(4));
            Assert.That(() => session.Visit("gym_running"), Throws.InvalidOperationException);
            Assert.That(session.AvailablePlaces().Select(p => p.Id), Does.Contain("denkigai"), "ほかの場所には行ける");
        }

        [Test]
        public void 休むと体力が50戻り_その日の行動は終わる()
        {
            var session = Session();
            session.Progress.SetStamina(10);
            var rest = session.ReadyToAct().Rest();
            Assert.That(rest.Rested, Is.True);
            Assert.That(rest.StaminaChange, Is.EqualTo(50));
            Assert.That(session.Progress.Stamina, Is.EqualTo(60));
            Assert.That(session.Phase, Is.EqualTo(DayPhase.AfterAction));

            NextDay(session);
            var full = session.ReadyToAct().Rest();
            Assert.That(full.StaminaChange, Is.EqualTo(40), "上限の100を超えない");
            Assert.That(session.Progress.Stamina, Is.EqualTo(100));
        }

        [Test]
        public void 野良試合で減り_0より下にはならないがバトルはふつうに起きる()
        {
            var session = Session();
            var match = session.ReadyToAct().ChooseArea("street_square").Result;
            Assert.That(match.Event.Id, Does.StartWith("ev_street_match"));
            Assert.That(match.StaminaChange, Is.EqualTo(-10));

            NextDay(session);
            session.Progress.SetStamina(5);
            var tired = session.ReadyToAct().ChooseArea("street_square").Result;
            Assert.That(tired.HasBattle, Is.True, "体力が0でもイベントは起きる");
            Assert.That(tired.StaminaChange, Is.EqualTo(-5));
            Assert.That(session.Progress.Stamina, Is.EqualTo(0));
        }

        [Test]
        public void デートで少し戻る()
        {
            var generic = 0;
            foreach (var place in GameDataFilesTests.Load().Dates["ribbon"].Spots.Select(s => s.Place))
            {
                var session = Session();
                session.Progress.Flags.Add("lime_ribbon");
                session.Progress.SetStamina(40);
                var invite = session.ReadyToAct().InviteDate("ribbon");
                if (!invite.NeedsSpotChoice || invite.Spots.All(s => s.Place != place))
                {
                    continue;
                }

                var date = session.GoOnDate("ribbon", place);
                if (date.RouteEvent == null && date.Event?.Id != "ev_date_mea_05")
                {
                    generic++;
                    Assert.That(date.StaminaChange, Is.EqualTo(10), place);
                    Assert.That(session.Progress.Stamina, Is.EqualTo(50), place);
                }
            }

            Assert.That(generic, Is.GreaterThan(0), "イベントの起きない、ふつうのデートが1つも無かった");
        }

        [Test]
        public void 体力はセーブに残り_体力の無い古いセーブは満タン()
        {
            var progress = new GameProgress();
            progress.AddStamina(-70);
            var loaded = SaveSerializer.FromJson(SaveSerializer.ToJson(progress));
            Assert.That(loaded.Stamina, Is.EqualTo(30));

            Assert.That(SaveSerializer.FromJson("{ \"version\": 1, \"day\": 5 }").Stamina, Is.EqualTo(100));
        }

        [Test]
        public void バトルのあるイベントはどれも体力が減り_大会は多めに減る()
        {
            var database = GameDataFilesTests.Load();
            foreach (var def in database.EventList.Where(e => (e.BattleEnemyIds?.Count ?? 0) > 0 || (e.BattlePool?.Count ?? 0) > 0))
            {
                Assert.That(def.Effects.Stamina, Is.LessThan(0), def.Id);
            }

            Assert.That(database.Events["ev_street_match_1"].Effects.Stamina, Is.EqualTo(-10));
            Assert.That(database.Events["ev_finals"].Effects.Stamina, Is.EqualTo(-20));
            Assert.That(database.Events["ev_street_cup_2"].Effects.Stamina, Is.EqualTo(-20));
            Assert.That(database.Events["ev_fly_meet"].Effects.Stamina, Is.EqualTo(-10));
        }

        [Test]
        public void ジムのメニューごとに体力の減りが違う()
        {
            var database = GameDataFilesTests.Load();
            Assert.That(database.Place("training").StaminaCost, Is.EqualTo(30));
            Assert.That(database.Place("gym_bench").StaminaCost, Is.EqualTo(30));
            Assert.That(database.Place("gym_sandbag").StaminaCost, Is.EqualTo(30));
            Assert.That(database.Place("gym_sparring").StaminaCost, Is.EqualTo(40));
            Assert.That(database.Place("gym_running").StaminaCost, Is.EqualTo(20));
        }
    }
}

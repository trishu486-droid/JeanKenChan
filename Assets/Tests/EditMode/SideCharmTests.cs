using JeanKenChan.Core;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>彼女以外（あき・しゃる・フライ・ワフワフさん・エドガー）の、連続イベントの最後にもらうチャーム。</summary>
    public class SideCharmTests
    {
        private static GameSession SessionAt(int day, params string[] flags)
        {
            var session = new GameSession(GameDataFilesTests.Load());
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "aki_guide_done", "town_tour_done" })
            {
                session.Progress.Flags.Add(flag);
            }

            foreach (var flag in flags)
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.SetCalendar(new GameCalendar(null, day));
            return session;
        }

        [Test]
        public void あきの話は朝のノートと夜の電話と本気の勝負の順で最後にチャームをもらう()
        {
            var session = SessionAt(10, "aki_check_told");
            Assert.That(session.BeginDay().Event.Event.Id, Is.EqualTo("ev_aki_note"));

            session.Progress.SetCalendar(new GameCalendar(null, 19));
            session.ReadyToAct().Visit("gym_bench");
            Assert.That(session.EndDay().Event?.Event.Id, Is.Not.EqualTo("ev_aki_past"), "夜の電話は20日目から");

            session.Progress.SetCalendar(new GameCalendar(null, 20));
            session.ReadyToAct().Visit("gym_bench");
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_aki_past"));

            session.Progress.SetCalendar(new GameCalendar(null, 30));
            var match = session.BeginDay();
            Assert.That(match.Event.Event.Id, Is.EqualTo("ev_aki_match"));
            Assert.That(match.Event.BattleEnemyId, Is.EqualTo("en_aki"));
            Assert.That(match.SkipsAction, Is.True);
            var lose = session.FinishBattle(match.Event, false);
            Assert.That(lose.Dialogue.Id, Is.EqualTo("dlg_aki_match_lose"));
            Assert.That(session.Progress.OwnedAbilityIds, Does.Contain("ab_hatsute"), "負けてもチャームはもらえる");
        }

        [Test]
        public void あきとの勝負は日曜には起きない()
        {
            var session = SessionAt(32, "aki_check_told", "aki_note", "aki_past"); // 32日目は日曜（カップの日）
            Assert.That(session.BeginDay().Event?.Event.Id, Is.Not.EqualTo("ev_aki_match"));
        }

        [Test]
        public void 男子のチャームは連続イベントの最後でもらう()
        {
            var database = GameDataFilesTests.Load();
            Assert.That(database.Events["ev_shal_meet"].Effects.GrantAbilityIds, Does.Not.Contain("ab_tension"), "しゃるのテンションは出会いではもらわない");
            Assert.That(database.Events["ev_shal_cook5"].Effects.GrantAbilityIds, Does.Contain("ab_tension"));
            Assert.That(database.Events["ev_fly_ufo"].Effects.GrantAbilityIds, Does.Contain("ab_nigeashi"));
            Assert.That(database.Events["ev_wafu_visit"].Effects.GrantAbilityIds, Does.Contain("ab_tanuki"));
            Assert.That(database.Events["ev_edgar_found"].Effects.GrantAbilityIds, Does.Contain("ab_chousei"));
        }

        [Test]
        public void イベントでもらうチャームは入手のイベントがデータにある()
        {
            var database = GameDataFilesTests.Load();
            foreach (var ability in database.AbilityList)
            {
                if (ability.Obtain?.Type == "event" && ability.Obtain.EventId != null)
                {
                    Assert.That(database.Events.ContainsKey(ability.Obtain.EventId), Is.True, ability.Id + " の入手イベント " + ability.Obtain.EventId + " が無い");
                }
            }
        }
    }
}

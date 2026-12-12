using JeanKenChan.Core;
using JeanKenChan.Core.Events;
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
        public void あきの話は駅前広場で5つ続いて最後にチャームをもらう()
        {
            var session = SessionAt(8, "aki_check_told", "met_fly", "met_shal");
            Assert.That(session.BeginDay().Event?.Event.Id, Is.Not.EqualTo("ev_aki_note"), "朝の強制イベントではない");
            Assert.That(session.ReadyToAct().Visit("street_square").Event.Id, Is.EqualTo("ev_aki_note"));

            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 9));
            var spar = session.ReadyToAct().Visit("street_square");
            Assert.That(spar.Event.Id, Is.EqualTo("ev_aki_spar"));
            Assert.That(spar.BattleEnemyId, Is.EqualTo("en_street_regular"));
            Assert.That(session.FinishBattle(spar, false).Dialogue.Id, Is.EqualTo("dlg_aki_spar_lose"));
            Assert.That(session.Progress.Flags.Contains("aki_spar"), Is.True, "負けても先へ進む");

            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 15));
            Assert.That(session.ReadyToAct().Visit("street_square").Event.Id, Is.EqualTo("ev_aki_past"));

            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 20));
            Assert.That(session.ReadyToAct().Visit("street_square").Event.Id, Is.EqualTo("ev_aki_old"));

            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 28));
            var match = session.ReadyToAct().Visit("street_square");
            Assert.That(match.Event.Id, Is.EqualTo("ev_aki_match"));
            Assert.That(match.BattleEnemyId, Is.EqualTo("en_aki"));
            var lose = session.FinishBattle(match, false);
            Assert.That(lose.Dialogue.Id, Is.EqualTo("dlg_aki_match_lose"));
            Assert.That(session.Progress.OwnedAbilityIds, Does.Contain("ab_hatsute"), "負けてもチャームはもらえる");
        }

        [Test]
        public void 仲間の続きの話はどれも行動で5つ続く()
        {
            var database = GameDataFilesTests.Load();
            var chains = new[]
            {
                new[] { "ev_aki_note", "ev_aki_spar", "ev_aki_past", "ev_aki_old", "ev_aki_match" },
                new[] { "ev_edgar_robo1", "ev_edgar_robo2", "ev_edgar_robo3", "ev_edgar_robo4", "ev_edgar_robo5" },
                new[] { "ev_fly_coffee", "ev_fly_rematch", "ev_fly_sky", "ev_fly_dumped", "ev_fly_dawn" },
                new[] { "ev_wafu_balloon", "ev_wafu_heat", "ev_wafu_rps", "ev_wafu_toyshop", "ev_wafu_name" },
            };
            foreach (var chain in chains)
            {
                for (var i = 0; i < chain.Length; i++)
                {
                    var def = database.Events[chain[i]];
                    Assert.That(def.Timing, Is.EqualTo(EventTiming.Visit), def.Id + " は行動のイベント");
                    Assert.That(def.Place, Is.Not.Null, def.Id);
                    if (i > 0)
                    {
                        var before = database.Events[chain[i - 1]].Effects.SetFlags;
                        Assert.That(def.Conditions.FlagsRequired, Does.Contain(before[0]), def.Id + " は前の話のあと");
                    }
                }
            }
        }

        [Test]
        public void エドガーのロボの最後は盗難の調査のあと()
        {
            var session = SessionAt(20, "aki_check_told", "edgar_checked", "edgar_robo1", "edgar_robo2", "edgar_robo3", "edgar_robo4", "theft_news", "thief_kigurumi", "edgar_asked", "edgar_waited");
            session.Progress.SetCalendar(new GameCalendar(null, 43));
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_found"));
            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 44));
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_robo5"));
        }

        [Test]
        public void 男子のチャームは連続イベントの最後でもらう()
        {
            var database = GameDataFilesTests.Load();
            Assert.That(database.Events["ev_shal_meet"].Effects.GrantAbilityIds, Does.Not.Contain("ab_tension"), "しゃるのテンションは出会いではもらわない");
            Assert.That(database.Events["ev_shal_cook5"].Effects.GrantAbilityIds, Does.Contain("ab_tension"));
            Assert.That(database.Events["ev_fly_dawn"].Effects.GrantAbilityIds, Does.Contain("ab_nigeashi"));
            Assert.That(database.Events["ev_wafu_name"].Effects.GrantAbilityIds, Does.Contain("ab_tanuki"));
            Assert.That(database.Events["ev_edgar_robo5"].Effects.GrantAbilityIds, Does.Contain("ab_chousei"));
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

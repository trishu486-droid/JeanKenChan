using JeanKenChan.Core;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>好感度70で起きる、チャームが進化するイベント。</summary>
    public class CharmEvolutionTests
    {
        private static GameSession SessionWith(int day, int affection, string heroine, params string[] flags)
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

            session.Progress.AddAffection(heroine, affection);
            session.Progress.SetCalendar(new GameCalendar(null, day));
            return session;
        }

        private static GameSession WithCharm(GameSession session, string abilityId)
        {
            session.Progress.OwnedAbilityIds.Add(abilityId);
            session.Progress.EquippedAbilityId = abilityId;
            return session;
        }

        private static VisitResult Invite(GameSession session, string heroine, string place = null)
        {
            var invite = session.ReadyToAct().InviteDate(heroine);
            if (!invite.NeedsSpotChoice)
            {
                return invite.Result;
            }

            return session.GoOnDate(heroine, place ?? invite.Spots[0].Place);
        }

        [Test]
        public void 進化するとチャームが入れ替わり付けていたら付け替わる()
        {
            var progress = new GameProgress();
            progress.OwnedAbilityIds.Add("ab_onpu");
            progress.EquippedAbilityId = "ab_onpu";
            var effects = new EventEffects { EvolveAbilityIds = new System.Collections.Generic.Dictionary<string, string> { ["ab_onpu"] = "ab_fullcombo" } };
            var outcome = new EventOutcome();

            EffectsApplier.Apply(effects, progress, outcome);

            Assert.That(progress.OwnedAbilityIds, Does.Contain("ab_fullcombo"));
            Assert.That(progress.OwnedAbilityIds, Does.Not.Contain("ab_onpu"));
            Assert.That(progress.EquippedAbilityId, Is.EqualTo("ab_fullcombo"));
            Assert.That(outcome.EvolvedAbilities[0].Key, Is.EqualTo("ab_onpu"));
            Assert.That(outcome.EvolvedAbilities[0].Value, Is.EqualTo("ab_fullcombo"));
        }

        [Test]
        public void もとのチャームを持っていなくても進化したほうは手に入る()
        {
            var progress = new GameProgress();
            var effects = new EventEffects { EvolveAbilityIds = new System.Collections.Generic.Dictionary<string, string> { ["ab_onpu"] = "ab_fullcombo" } };
            var outcome = new EventOutcome();

            EffectsApplier.Apply(effects, progress, outcome);

            Assert.That(progress.OwnedAbilityIds, Does.Contain("ab_fullcombo"));
            Assert.That(progress.EquippedAbilityId, Is.Null, "付けていないものは付けない");
            Assert.That(outcome.EvolvedAbilities[0].Key, Is.Null);
        }

        [Test]
        public void りぼんは約束のあと好感度70で河川敷に行くとチャームが進化する()
        {
            var session = WithCharm(SessionWith(44, 70, "ribbon", "met_ribbon", "lime_ribbon", "ribbon_promise", "couple_ribbon"), "ab_onpu");

            var date = Invite(session, "ribbon", "riverbank");

            Assert.That(date.Event.Id, Is.EqualTo("ev_ribbon_number1"));
            Assert.That(session.Progress.EquippedAbilityId, Is.EqualTo("ab_fullcombo"));
        }

        [Test]
        public void りぼんの好感度が70に届かないと河川敷でも進化しない()
        {
            var session = WithCharm(SessionWith(44, 69, "ribbon", "met_ribbon", "lime_ribbon", "ribbon_promise", "couple_ribbon"), "ab_onpu");

            var date = Invite(session, "ribbon", "riverbank");

            Assert.That(date.Event?.Id, Is.Not.EqualTo("ev_ribbon_number1"));
            Assert.That(session.Progress.OwnedAbilityIds, Does.Contain("ab_onpu"));
        }

        [Test]
        public void めあは恋人になったあと好感度70で誘うとママの退院でチャームが覚醒する()
        {
            var session = WithCharm(SessionWith(44, 70, "mea", "met_mea", "lime_mea", "couple_mea"), "ab_heavylove");

            var date = Invite(session, "mea");

            Assert.That(date.Event.Id, Is.EqualTo("ev_mea_discharge"));
            Assert.That(session.Progress.EquippedAbilityId, Is.EqualTo("ab_heavyheavy"));
        }

        [Test]
        public void なーちゃんは全部やりきって好感度70で誘うと彼女になりチャンピオンのチャームになる()
        {
            var session = WithCharm(SessionWith(44, 70, "nana", "met_nana", "lime_nana", "nana_hospital",
                "nana_maid_done", "nana_goods_done", "nana_cup_won"), "ab_isshou");

            var date = Invite(session, "nana");

            Assert.That(date.Event.Id, Is.EqualTo("ev_nana_couple"), "一生のお願いと、そのおかわりは1つの場面");
            Assert.That(session.Progress.Flags.Contains("couple_nana"), Is.True);
            Assert.That(session.Progress.EquippedAbilityId, Is.EqualTo("ab_champion"));
        }

        [Test]
        public void るいとデンキ街に行くと山場の前にチャームをもらえる()
        {
            var session = SessionWith(22, 30, "run", "met_run", "run_goods", "lime_rui");

            var date = Invite(session, "run", "denkigai");

            Assert.That(date.Event.Id, Is.EqualTo("ev_rui_charm"));
            Assert.That(session.Progress.OwnedAbilityIds, Does.Contain("ab_centerpiece"));
        }
    }
}

using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>めあのルート（docs/heroines.md）を、同梱データで通しで確かめる。</summary>
    public class MeaRouteTests
    {
        private static GameSession MeaSession(int day, int affection, params string[] flags)
        {
            var session = new GameSession(GameDataFilesTests.Load());
            session.Progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "aki_guide_done", "town_tour_done", "met_shal", "met_fly",
                         // デンキ街で先に起きる、ほかの子の出会いは済ませておく
                         "met_inoue", "met_ribbon", "met_run", "met_wafu", "wafu_second", "knows_wafu_cafe" }.Concat(flags))
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.AddAffection("mea", affection);
            return session; // 朝のまま（BeginDay の前）
        }

        private static void NextDay(GameSession session, int day)
        {
            if (session.Phase == DayPhase.AfterAction)
            {
                session.EndDay();
            }

            session.Progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
        }

        private static void Play(GameSession session, VisitResult result, int choice = 0)
        {
            var player = session.CreateDialoguePlayer(result.Dialogue);
            var steps = 0;
            while (!player.IsFinished)
            {
                if (player.IsWaitingForChoice)
                {
                    player.Choose(System.Math.Min(choice, player.Current.Choices.Count - 1));
                }
                else
                {
                    player.Advance();
                }

                Assert.That(++steps, Is.LessThan(500), "会話 " + result.Dialogue.Id + " が終わらない");
            }
        }

        private static VisitResult DateAt(GameSession session, string place)
        {
            var invite = session.InviteDate("mea");
            Assert.That(invite.NeedsSpotChoice, Is.True, "誘ったときに別のイベントが起きた: " + invite.Result?.Event?.Id);
            return session.GoOnDate("mea", place);
        }

        private static string InviteEvent(GameSession session)
        {
            var invite = session.InviteDate("mea");
            Assert.That(invite.NeedsSpotChoice, Is.False, "誘ったときのイベントが起きない");
            return invite.Result.Event.Id;
        }

        [Test]
        public void 貴族のメイドを見かけて水曜のメイドカフェで内緒にしてと頼まれる()
        {
            var session = MeaSession(13, 0).ReadyToAct();
            Assert.That(session.Visit("maid_cafe").Event.Id, Is.EqualTo("ev_mea_meet"));

            NextDay(session, 14);
            var cafe = session.ReadyToAct().Visit("maid_cafe");
            Assert.That(session.Progress.Calendar.Weekday, Is.EqualTo(2), "14日目は水曜");
            Assert.That(cafe.Event.Id, Is.EqualTo("ev_mea_cafe"));
            Assert.That(session.Progress.Flags.Contains("mea_secret"), Is.True);

            NextDay(session, 15);
            Assert.That(session.ReadyToAct().Visit("maid_cafe").Event.Id, Is.EqualTo("ev_mea_offday"), "めあが出るのは水曜だけ");
        }

        [Test]
        public void じゃんけんチェキは負けないとLIMEを交換できない()
        {
            var session = MeaSession(21, 3, "met_mea", "mea_secret").ReadyToAct();
            var won = session.Visit("maid_cafe");
            Assert.That(won.Event.Id, Is.EqualTo("ev_mea_cheki"));
            Assert.That(won.BattleEnemyId, Is.EqualTo("en_mea"));
            Assert.That(session.FinishBattle(won, true).Dialogue.Id, Is.EqualTo("dlg_mea_cheki_win"), "強いじゃん、教えることない");
            Assert.That(session.Progress.Flags.Contains("lime_mea"), Is.False);

            NextDay(session, 28);
            var lost = session.ReadyToAct().Visit("maid_cafe");
            Assert.That(lost.Event.Id, Is.EqualTo("ev_mea_cheki"), "次の水曜にまた挑める");
            Assert.That(session.FinishBattle(lost, false).Dialogue.Id, Is.EqualTo("dlg_mea_cheki_lose"));
            Assert.That(session.Progress.Flags.Contains("lime_mea"), Is.True, "コツを教えてもらう");
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Does.Contain("mea"));
        }

        [Test]
        public void 外出禁止になったらしゃるの犬で連れ出してご主人様にジャンブレで勝つと彼女になる()
        {
            var session = MeaSession(22, 45, "met_mea", "mea_secret", "lime_mea").ReadyToAct();
            Assert.That(DateAt(session, "street_square").Event.Id, Is.EqualTo("ev_mea_dog"), "しゃるとすずに会って、ご主人様は犬が大好きと知る");
            NextDay(session, 23);
            Assert.That(DateAt(session.ReadyToAct(), "street_square").Event.Id, Is.EqualTo("ev_mea_bruise"));
            NextDay(session, 24);
            Assert.That(session.ReadyToAct().InviteDate("mea").NeedsSpotChoice, Is.True, "お見舞いの話は5週目から");
            NextDay(session, 29);
            Assert.That(InviteEvent(session.ReadyToAct()), Is.EqualTo("ev_mea_mother"));
            NextDay(session, 30);
            Assert.That(session.ReadyToAct().InviteDate("mea").NeedsSpotChoice, Is.True, "山場（外出禁止）は6週目から");
            NextDay(session, 36);
            session.ReadyToAct().Visit("gym_bench");
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_mea_mansion"), "先に、屋敷でご主人様に責められる夜");
            NextDay(session, 37);
            Assert.That(InviteEvent(session.ReadyToAct()), Is.EqualTo("ev_mea_grounded"));
            NextDay(session, 38);
            Assert.That(InviteEvent(session.ReadyToAct()), Is.EqualTo("ev_mea_noanswer"), "外出禁止のあいだは電話に出ない");

            NextDay(session, 39);
            Assert.That(session.ReadyToAct().ChooseArea("street_square").Result.Event.Id, Is.EqualTo("ev_mea_ask_aki"), "次の行動で、あきに電話で相談する");
            NextDay(session, 40);
            Assert.That(session.ReadyToAct().ChooseArea("street_square").Result.Event.Id, Is.EqualTo("ev_mea_suzu"));
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_mea_rescue"), "その夜に屋敷へ");

            var master = session.BeginDay();
            Assert.That(master.Event.Event.Id, Is.EqualTo("ev_mea_master"));
            Play(session, master.Event, 1);
            Assert.That(session.Progress.Flags.Contains("mea_bad"), Is.False);

            var duel = session.StartFollowUpBattle(master.Event);
            Assert.That(session.Calendar.Day, Is.EqualTo(master.Day));
            Assert.That(duel.Event.Id, Is.EqualTo("ev_mea_duel"));
            Assert.That(duel.BattleEnemyId, Is.EqualTo("en_master"));
            Assert.That(session.FinishBattle(duel, true).Dialogue.Id, Is.EqualTo("dlg_mea_duel_win"));
            Assert.That(session.StartFollowUpBattle(master.Event), Is.Null);
            Assert.That(session.Progress.Flags.Contains("couple_mea"), Is.True);
            Assert.That(session.Phase, Is.EqualTo(DayPhase.Action));
            session.Rest();
            session.EndDay();
            Assert.That(session.BeginDay().Event?.Event?.Id, Is.Not.EqualTo("ev_mea_duel"));
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_heavylove"), Is.False, "ヘビーラブは4週目からのデートでもらう");
        }

        [Test]
        public void 四週目からデンキ街のデートでヘビーラブをもらう()
        {
            var session = MeaSession(21, 30, "lime_mea");
            Assert.That(DateAt(session.ReadyToAct(), "denkigai").RouteEvent, Is.Null, "3週目まではふつうのデート");
            NextDay(session, 22);
            var charm = DateAt(session.ReadyToAct(), "denkigai");
            Assert.That(charm.Event.Id, Is.EqualTo("ev_mea_charm"));
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_heavylove"), Is.True);
        }

        [Test]
        public void ご主人様を信じてめあを返すとBADに入る()
        {
            var session = MeaSession(28, 60, "met_mea", "mea_secret", "lime_mea", "mea_grounded", "mea_suzu", "mea_rescued");
            var master = session.BeginDay();
            Assert.That(master.Event.Event.Id, Is.EqualTo("ev_mea_master"));
            Play(session, master.Event, 0);
            Assert.That(session.StartFollowUpBattle(master.Event), Is.Null);

            Assert.That(session.Progress.Flags.Contains("mea_bad"), Is.True);
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Does.Not.Contain("mea"));
            session.ReadyToAct().Visit("gym_bench");
            session.EndDay();
            Assert.That(session.BeginDay().Event?.Event?.Id, Is.Not.EqualTo("ev_mea_duel"));
        }

        [Test]
        public void 古いセーブで対戦だけ残っていてもご主人様と戦える()
        {
            var session = MeaSession(28, 60, "met_mea", "mea_secret", "lime_mea", "mea_grounded", "mea_suzu", "mea_rescued", "mea_master_done");
            var duel = session.BeginDay();
            Assert.That(duel.Event.Event.Id, Is.EqualTo("ev_mea_duel"));
            Assert.That(session.FinishBattle(duel.Event, false).Dialogue.Id, Is.EqualTo("dlg_mea_duel_lose"));
            Assert.That(session.Phase, Is.EqualTo(DayPhase.Action));
            Assert.That(session.Progress.Flags.Contains("mea_bad"), Is.True);
            Assert.That(session.Progress.Flags.Contains("couple_mea"), Is.False);
        }

        [Test]
        public void ご主人様にその場で負けても同じ日に出かけられる()
        {
            var session = MeaSession(38, 60, "met_mea", "lime_mea", "mea_rescued");
            var morning = session.BeginDay();
            Play(session, morning.Event, 1);
            var battle = session.StartFollowUpBattle(morning.Event);
            Assert.That(session.FinishBattle(battle, false).Dialogue.Id, Is.EqualTo("dlg_mea_duel_lose"));
            Assert.That(session.Progress.Flags.Contains("mea_bad"), Is.True);
            Assert.That(session.Calendar.Day, Is.EqualTo(38));
            session.Visit("gym_bench");
            Assert.That(session.Phase, Is.EqualTo(DayPhase.AfterAction));
        }
    }
}

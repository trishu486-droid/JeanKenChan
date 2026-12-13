using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>井上のルート（docs/heroines.md）を、同梱データで通しで確かめる。</summary>
    public class InoueRouteTests
    {
        private static GameSession InoueSession(int day, int affection, params string[] flags)
        {
            var session = new GameSession(GameDataFilesTests.Load());
            session.Progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "aki_guide_done", "town_tour_done", "met_inoue", "met_fly",
                         // デンキ街で先に起きる、ほかの子の出会いは済ませておく
                         "met_ribbon", "met_mea", "met_run", "met_wafu", "wafu_second", "knows_wafu_cafe" }.Concat(flags))
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.AddAffection("inoue", affection);
            return session;
        }

        private static GameSession NextDay(GameSession session, int day)
        {
            if (session.Phase == DayPhase.AfterAction)
            {
                session.EndDay();
            }

            session.Progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
            return session.ReadyToAct();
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

        private static VisitResult Invite(GameSession session)
        {
            var invite = session.InviteDate("inoue");
            Assert.That(invite.NeedsSpotChoice, Is.False, "誘ったときのイベントが起きない");
            return invite.Result;
        }

        [Test]
        public void 会計をおごるとスイーツのお返しにLIMEを交換する()
        {
            var session = InoueSession(15, 3).ReadyToAct();
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Does.Not.Contain("inoue"));
            var bill = session.Visit("family_restaurant");
            Assert.That(bill.Event.Id, Is.EqualTo("ev_inoue_bill"));
            Assert.That(session.Progress.Flags.Contains("lime_inoue"), Is.True);

            NextDay(session, 16);
            var invite = session.InviteDate("inoue");
            Assert.That(invite.CallDialogue.Id, Is.EqualTo("dlg_inoue_date_call"));
            Assert.That(invite.Spots.Select(s => s.Place), Is.EqualTo(new[] { "denkigai", "riverbank", "family_restaurant" }), "人の多い駅前広場には行かない");
            Assert.That(session.GoOnDate("inoue", "denkigai").Dialogue.Id, Is.EqualTo("dlg_inoue_sweets"), "はじめてのデートは、スプーンが立つプリン");
        }

        [TestCase(1, "賞金が欲しいからだよ")]
        [TestCase(2, "……なんとなく")]
        public void 出る理由をごまかすと駅前カップに見に来ない(int choice, string label)
        {
            var session = InoueSession(22, 30, "lime_inoue", "inoue_bill_done").ReadyToAct();
            var story = session.Visit("family_restaurant");
            Assert.That(story.Event.Id, Is.EqualTo("ev_inoue_story"));
            Play(session, story, choice);
            Assert.That(session.Progress.Flags.Contains("inoue_honest"), Is.False, label);

            NextDay(session, 32);
            Assert.That(session.ChooseArea("street_square").Result.Event.Id, Is.EqualTo("ev_street_cup_5"), label);
        }

        [Test]
        public void 振られたと正直に話すと予選に見に来て_正体がばれて逃げる()
        {
            var session = InoueSession(22, 30, "lime_inoue", "inoue_bill_done").ReadyToAct();
            Play(session, session.Visit("family_restaurant"), 0);
            Assert.That(session.Progress.Flags.Contains("inoue_honest"), Is.True);

            NextDay(session, 32);
            var normal = session.ChooseArea("street_square").Result;
            Assert.That(normal.Event.Id, Is.EqualTo("ev_street_cup_5"), "5週目のカップには来ない（6週目の予選に来る）");
            session.FinishBattle(normal, true);

            session.Progress.AddAffection("inoue", 50);
            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 39, TimeSlot.Day));
            var start = session.BeginDay();
            Assert.That(start.Event.Event.Id, Is.EqualTo("ev_qualifier_inoue"));
            Assert.That(start.Event.BattleEnemyIds.Last(), Is.EqualTo("en_yankee_rival"), "予選の流れはふつうと同じ。最後はヤンキー");
            Assert.That(session.FinishBattle(start.Event, true).Dialogue.Id, Is.EqualTo("dlg_qualifier_inoue_win"));
            Assert.That(session.Progress.Flags.Contains("inoue_seen"), Is.True);
            Assert.That(session.Progress.Flags.Contains("qualifier_won"), Is.True);

            NextDay(session, 40);
            Assert.That(session.Visit("family_restaurant").Event.Id, Is.EqualTo("ev_inoue_empty"), "ファミレスに来なくなる");
        }

        [Test]
        public void 好感度が50に届かないと予選には見に来ない()
        {
            var session = InoueSession(39, 49, "lime_inoue", "inoue_bill_done", "inoue_story_done", "inoue_honest");
            Assert.That(session.BeginDay().Event.Event.Id, Is.EqualTo("ev_qualifier"));
        }

        [TestCase(1)]
        [TestCase(2)]
        public void 記事を見て井上を疑うとBADに入る(int choice)
        {
            var session = InoueSession(26, 50, "lime_inoue", "inoue_bill_done", "inoue_story_done", "inoue_honest", "inoue_seen").ReadyToAct();
            var article = Invite(session);
            Assert.That(article.Event.Id, Is.EqualTo("ev_inoue_article"));
            Play(session, article, choice);

            Assert.That(session.Progress.Flags.Contains("inoue_bad"), Is.True);
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Does.Not.Contain("inoue"));
        }

        [TestCase(0, true, false, "ネットで言い返してやる")]
        [TestCase(2, false, false, "もう、ジャンブレのことは忘れろ")]
        [TestCase(1, false, true, "周りのやつらの言うことなんて、気にすんな")]
        public void ファミレスで全部知ったと伝える(int choice, bool bad, bool resolved, string label)
        {
            var session = InoueSession(28, 50, "lime_inoue", "inoue_bill_done", "inoue_story_done", "inoue_honest", "inoue_seen",
                "inoue_article_done", "inoue_believe", "inoue_video", "inoue_past_seen").ReadyToAct();
            var face = session.Visit("family_restaurant");
            Assert.That(face.Event.Id, Is.EqualTo("ev_inoue_face"));
            Play(session, face, choice);

            Assert.That(session.Progress.Flags.Contains("inoue_bad"), Is.EqualTo(bad), label);
            Assert.That(session.Progress.Flags.Contains("inoue_resolved"), Is.EqualTo(resolved), label);
        }

        [Test]
        public void 記事を信じてしゃるから元の動画をもらい_決勝で井上に負けてもゲームオーバーにならない()
        {
            var session = InoueSession(26, 50, "lime_inoue", "inoue_bill_done", "inoue_story_done", "inoue_honest", "inoue_seen", "met_shal").ReadyToAct();
            var article = Invite(session);
            Play(session, article, 0);
            Assert.That(session.Progress.Flags.Contains("inoue_believe"), Is.True);

            NextDay(session, 27);
            Assert.That(Invite(session).Event.Id, Is.EqualTo("ev_inoue_noanswer"), "まだ電話に出ない");
            NextDay(session, 35);
            Assert.That(session.ChooseArea("denkigai").Result?.Event?.Id, Is.Not.EqualTo("ev_inoue_shal"), "山場は6週目（36日目）から");
            NextDay(session, 36);
            Assert.That(session.ChooseArea("denkigai").Result.Event.Id, Is.EqualTo("ev_inoue_shal"));
            Assert.That(session.Progress.Flags.Contains("inoue_video"), Is.True);

            NextDay(session, 37);
            Play(session, session.Visit("family_restaurant"), 1);
            Assert.That(session.Progress.Flags.Contains("inoue_resolved"), Is.True);
            NextDay(session, 38);
            Assert.That(session.InviteDate("inoue").NeedsSpotChoice, Is.True, "向き合ったあとも、ふつうにデートできる");
            Assert.That(session.GoOnDate("inoue", "riverbank").RouteEvent, Is.Null);

            // 準決勝は王者、決勝は井上
            session.Progress.Flags.Add("round1_won");
            session.Progress.AddAffection("inoue", 20);
            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 53));
            var semi = session.BeginDay();
            Assert.That(semi.Event.Event.Id, Is.EqualTo("ev_tournament_semi_inoue"));
            session.FinishBattle(semi.Event, true);
            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 60));
            var finals = session.BeginDay();
            Assert.That(finals.Event.Event.Id, Is.EqualTo("ev_finals_inoue"));
            Assert.That(finals.Event.Event.GameOverOnLose, Is.False);
            Assert.That(session.FinishBattle(finals.Event, false).Dialogue.Id, Is.EqualTo("dlg_inoue_rival"), "井上が優勝してライバルのまま");
            Assert.That(session.Progress.Flags.Contains("inoue_rival"), Is.True);
            Assert.That(session.Progress.Flags.Contains("couple_inoue"), Is.False);
        }
    }
}

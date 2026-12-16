using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>なーちゃんのルート（docs/design/heroines.md）を、同梱データで通しで確かめる。</summary>
    public class NanaRouteTests
    {
        private static GameSession NanaSession(int day, int affection, params string[] flags)
        {
            var session = new GameSession(GameDataFilesTests.Load());
            session.Progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "aki_guide_done", "town_tour_done", "met_inoue", "met_shal",
                // デンキ街で先に起きる、ほかの子の出会いは済ませておく
                "met_ribbon", "met_mea", "met_run", "met_wafu", "wafu_second", "knows_wafu_cafe", "met_fly",
                "wafu_side1", "wafu_side2", "wafu_side3", "wafu_side4", "wafu_side5" }.Concat(flags))
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.AddAffection("nana", affection);
            return session.ReadyToAct();
        }

        private static void NextDay(GameSession session, int day)
        {
            if (session.Phase == DayPhase.AfterAction)
            {
                session.EndDay();
            }

            session.Progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
            session.ReadyToAct();
        }

        /// <summary>会話を最後まで流す。選択肢は choice 番目（無ければ 0 番目）を選ぶ。</summary>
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
            var invite = session.InviteDate("nana");
            Assert.That(invite.NeedsSpotChoice, Is.True, "誘ったときに別のイベントが起きた: " + invite.Result?.Event?.Id);
            Assert.That(invite.Spots.Select(s => s.Place), Does.Contain(place));
            return session.GoOnDate("nana", place);
        }

        [Test]
        public void アニメショップで世界チャンピオンを名乗る子に負けると次に来たときにまた挑まれる()
        {
            var session = NanaSession(5, 0);
            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "anime_shop"), Is.False, "アニメショップはデンキ街の中");
            Assert.That(session.ChooseArea("denkigai").Spots.Select(s => s.Id), Does.Contain("anime_shop"));

            var lost = session.Visit("anime_shop");
            Assert.That(lost.Event.Id, Is.EqualTo("ev_nana_meet"));
            Assert.That(lost.BattleEnemyId, Is.EqualTo("en_nana"));
            Assert.That(session.FinishBattle(lost, false).Dialogue.Id, Is.EqualTo("dlg_nana_meet_lose"));
            Assert.That(session.Progress.Flags.Contains("met_nana"), Is.False, "負けたら話は進まない");

            Assert.That(session.Progress.Flags.Contains("nana_lost"), Is.True);

            NextDay(session, 6);
            var again = session.Visit("anime_shop");
            Assert.That(again.Event.Id, Is.EqualTo("ev_nana_rematch"), "2回目からは初対面の会話ではなく再戦の会話");
            Assert.That(again.BattleEnemyId, Is.EqualTo("en_nana"));
            Assert.That(session.FinishBattle(again, false).Dialogue.Id, Is.EqualTo("dlg_nana_rematch_lose"));
            Assert.That(session.Progress.Flags.Contains("met_nana"), Is.False);

            NextDay(session, 7);
            var won = session.Visit("anime_shop");
            Assert.That(won.Event.Id, Is.EqualTo("ev_nana_rematch"), "勝つまで何回でも挑まれる");
            Assert.That(session.FinishBattle(won, true).Dialogue.Id, Is.EqualTo("dlg_nana_rematch_win"));
            Assert.That(session.Progress.Flags.Contains("met_nana"), Is.True);
        }

        [Test]
        public void 嘘を3回聞いて仕方ないなと答えるとLIMEを交換する()
        {
            var session = NanaSession(7, 3, "met_nana");
            Assert.That(session.Visit("anime_shop").Event?.Id, Is.Not.EqualTo("ev_nana_goods"), "2週目（8日目）から");
            NextDay(session, 8);
            var goods = session.Visit("anime_shop");
            Assert.That(goods.Event.Id, Is.EqualTo("ev_nana_goods"));
            Play(session, goods, 1);

            NextDay(session, 9);
            var maid = session.Visit("hokoten");
            Assert.That(maid.Event.Id, Is.EqualTo("ev_nana_maid"));
            Play(session, maid, 1);

            NextDay(session, 10);
            Assert.That(session.Visit("hokoten")?.Event?.Id, Is.Not.EqualTo("ev_nana_alone"), "LIME は3週目（15日目）から");
            NextDay(session, 15);
            var alone = session.Visit("hokoten");
            Assert.That(alone.Event.Id, Is.EqualTo("ev_nana_alone"));
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Does.Not.Contain("nana"));
            Play(session, alone, 2);

            Assert.That(session.Progress.Flags.Contains("lime_nana"), Is.True);
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Does.Contain("nana"));
            NextDay(session, 16);
            var invite = session.InviteDate("nana");
            Assert.That(invite.CallDialogue.Id, Is.EqualTo("dlg_nana_date_call"));
            Assert.That(invite.Spots.Select(s => s.Place), Is.EqualTo(new[] { "denkigai", "riverbank", "street_square" }),
                "デンキ街の中の店（アニメショップ・メイドカフェ）は、デートではデンキ街にまとめる（2026-12-15 本人）");
        }

        [TestCase("ev_nana_goods", "anime_shop")]
        [TestCase("ev_nana_maid", "hokoten")]
        public void 嘘の話を無視するとルートが終わる(string eventId, string place)
        {
            var session = eventId == "ev_nana_goods"
                ? NanaSession(8, 3, "met_nana")
                : NanaSession(9, 6, "met_nana", "nana_goods_heard");
            var result = session.Visit(place);
            Assert.That(result.Event.Id, Is.EqualTo(eventId));
            Play(session, result, 0);

            Assert.That(session.Progress.Flags.Contains("nana_closed"), Is.True);
            NextDay(session, 10);
            Assert.That(session.Visit("hokoten")?.Event?.Id ?? "", Does.Not.StartWith("ev_nana"));
            NextDay(session, 11);
            Assert.That(session.Visit("anime_shop").Event?.Id ?? "", Does.Not.StartWith("ev_nana"));
        }

        [TestCase(0, "嫌だね")]
        [TestCase(1, "はぁ")]
        public void 仕方ないな以外だとLIMEを交換せずルートが終わる(int choice, string label)
        {
            var session = NanaSession(15, 6, "met_nana", "nana_goods_heard", "nana_maid_heard");
            var alone = session.Visit("hokoten");
            Assert.That(alone.Event.Id, Is.EqualTo("ev_nana_alone"));
            Play(session, alone, choice);

            Assert.That(session.Progress.Flags.Contains("nana_closed"), Is.True, label);
            Assert.That(session.Progress.Flags.Contains("lime_nana"), Is.False, label);
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Does.Not.Contain("nana"));
        }

        [Test]
        public void 入院の電話を嘘だと決めつけるとBADに入る()
        {
            var session = NanaSession(29, 50, "met_nana", "lime_nana");
            var call = session.InviteDate("nana");
            Assert.That(call.NeedsSpotChoice, Is.False);
            Assert.That(call.Result.Event.Id, Is.EqualTo("ev_nana_hospital"));
            Play(session, call.Result, 1);

            Assert.That(session.Progress.Flags.Contains("nana_bad"), Is.True);
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Does.Not.Contain("nana"));
        }

        [Test]
        public void 夏祭りまでは入院の電話は来ない()
        {
            var session = NanaSession(28, 30, "met_nana", "lime_nana");
            Assert.That(session.InviteDate("nana").NeedsSpotChoice, Is.True);
        }

        [Test]
        public void 確かめに行って全部やりきると彼女になる()
        {
            var session = NanaSession(29, 50, "met_nana", "lime_nana");
            var call = session.InviteDate("nana");
            Assert.That(call.Result.Event.Id, Is.EqualTo("ev_nana_hospital"));
            Play(session, call.Result, 0);
            Assert.That(session.Progress.Flags.Contains("nana_hospital"), Is.True);

            // やりきる3：駅前カップ。なーちゃんを操作して、決勝の相手は主人公
            NextDay(session, 32);
            var cup = session.ChooseArea("street_square").Result;
            Assert.That(cup.Event.Id, Is.EqualTo("ev_nana_cup_5"));
            Assert.That(cup.PlayAsEnemyId, Is.EqualTo("en_nana_cup"));
            Assert.That(cup.BattleEnemyIds.Last(), Is.EqualTo(GameDatabase.PlayerAsEnemyId));
            var me = session.Database.BuildOpponentFighter(cup.BattleEnemyIds.Last(), session.Progress);
            Assert.That(me, Is.Not.Null, "決勝の相手は主人公（今の装備）");
            Assert.That(session.FinishBattle(cup, false).Dialogue.Id, Is.EqualTo("dlg_nana_cup_lose"));

            // 前段：アニメショップで、すぴかとメイドの理由を聞く（聞くまでメイドの日は来ない）
            // デートの行き先はデンキ街にまとめた（2026-12-15）ので、チャームと理由の話はデンキ街のデートで続けて起きる
            NextDay(session, 34);
            Assert.That(DateAt(session, "denkigai").Event.Id, Is.EqualTo("ev_nana_charm"), "チャームが先");
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_isshou"), Is.True, "チャーム「一生のお願い」");
            NextDay(session, 35);
            Assert.That(DateAt(session, "denkigai").Event.Id, Is.EqualTo("ev_nana_why"));
            NextDay(session, 36);
            Assert.That(DateAt(session, "denkigai").RouteEvent, Is.Null, "メイドの日はめあが出る水曜だけ（36日目は木曜）");

            NextDay(session, 38);
            var again = session.ChooseArea("street_square").Result;
            Assert.That(again.Event.Id, Is.EqualTo("ev_nana_cup_6"), "負けたら次の土曜にまた出る（大会の前の日）");
            Assert.That(session.FinishBattle(again, true).Dialogue.Id, Is.EqualTo("dlg_nana_cup_win"));
            Assert.That(session.Progress.Flags.Contains("nana_cup_won"), Is.True);

            // やりきる1：メイドになる（めあが出る水曜だけ。めあのサイン入りチェキ）
            NextDay(session, 42);
            var work = DateAt(session, "denkigai");
            Assert.That(work.Event.Id, Is.EqualTo("ev_nana_maid_work"));
            Assert.That(session.Progress.Flags.Contains("nana_item_cheki"), Is.True);

            // やりきる2：限定アクスタを持つオタクとジャンブレ（負けたら次のデートでもう一度）
            NextDay(session, 43);
            var otaku = DateAt(session, "denkigai");
            Assert.That(otaku.Event.Id, Is.EqualTo("ev_nana_trade_otaku"));
            Assert.That(session.FinishBattle(otaku, false).Dialogue.Id, Is.EqualTo("dlg_nana_trade_otaku_lose"));
            Assert.That(session.Progress.Flags.Contains("nana_goods_done"), Is.False);
            Assert.That(session.EndDay().Event, Is.Null, "まだ全部やりきっていない");

            NextDay(session, 44);
            var otaku2 = DateAt(session, "denkigai");
            Assert.That(otaku2.Event.Id, Is.EqualTo("ev_nana_trade_otaku"));
            Assert.That(session.FinishBattle(otaku2, true).Dialogue.Id, Is.EqualTo("dlg_nana_trade_otaku_win"));
            Assert.That(session.Progress.Flags.Contains("nana_goods_done"), Is.True);
            Assert.That(session.EndDay().Event, Is.Null, "彼女になるのは、誘ったときの場面");

            // 一生のお願いと、そのおかわり（好感度70で誘ったとき。チャームが進化する）
            session.Progress.AddAffection("nana", 100);
            NextDay(session, 45);
            var couple = session.InviteDate("nana");
            Assert.That(couple.Result.Event.Id, Is.EqualTo("ev_nana_couple"));
            Assert.That(session.Progress.Flags.Contains("couple_nana"), Is.True);
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_champion"), Is.True, "チャンピオンのお願い");
        }

        [Test]
        public void 主人公を相手にするバトルはplayAsのあるイベントにだけ書ける()
        {
            var database = GameDataFilesTests.Load();
            foreach (var def in database.EventList)
            {
                if (def.BattleEnemyIds != null && def.BattleEnemyIds.Contains(GameDatabase.PlayerAsEnemyId))
                {
                    Assert.That(def.PlayAs, Is.Not.Null, def.Id);
                }
            }

            Assert.That(() => GameDatabaseLoader.Load(WithExtraEvent(@"{ ""id"": ""ev_x"", ""place"": ""anime_shop"", ""battle"": ""player"" }")),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("playAs"));
            Assert.That(() => GameDatabaseLoader.Load(WithExtraEvent(@"{ ""id"": ""ev_y"", ""place"": ""anime_shop"", ""battle"": ""player"", ""playAs"": ""en_nobody"" }")),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("en_nobody"));
            Assert.That(() => GameDatabaseLoader.Load(WithExtraEvent(@"{ ""id"": ""ev_z"", ""place"": ""anime_shop"", ""playAs"": ""en_nana_cup"" }")),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("playAs"));
        }

        /// <summary>同梱データの events.json の最後にイベントを1つ足したもの。</summary>
        private static IDataSource WithExtraEvent(string eventJson)
        {
            var files = new FileDataSource(GameDataFilesTests.FindDataDirectory());
            var events = files.ReadText("events.json").TrimEnd();
            events = events.Substring(0, events.Length - 1).TrimEnd() + ",\n" + eventJson + "\n]";
            return new OverrideSource(files, "events.json", events);
        }

        private sealed class OverrideSource : IDataSource
        {
            private readonly IDataSource _inner;
            private readonly string _path;
            private readonly string _text;

            public OverrideSource(IDataSource inner, string path, string text)
            {
                _inner = inner;
                _path = path;
                _text = text;
            }

            public bool Exists(string relativePath) => relativePath == _path || _inner.Exists(relativePath);

            public string ReadText(string relativePath) => relativePath == _path ? _text : _inner.ReadText(relativePath);

            public System.Collections.Generic.IEnumerable<string> List(string relativeDirectory, string extension = ".json")
                => _inner.List(relativeDirectory, extension);
        }
    }
}

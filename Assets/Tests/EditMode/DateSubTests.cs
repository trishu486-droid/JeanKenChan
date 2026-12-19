using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Save;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>
    /// デートの小さいイベント（2026-12-13・本人）。
    /// 同じ話は出さない。1週間に4回まで。出せなかった週の分はくりこす。話の時期が合わない週はくりこさない。
    /// </summary>
    public class DateSubTests
    {
        private static string Subs(int count, string extra = "")
        {
            var items = Enumerable.Range(1, count).Select(i =>
                @"{ ""id"": ""sub_" + i.ToString("00") + @""", ""type"": ""dateSub"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""dialogueId"": ""dlg_sub"" }");
            return string.Join(",", items) + extra;
        }

        private static GameSession Session(string events)
        {
            var source = new MemoryDataSource()
                .Add("characters.json", @"[ { ""id"": ""ribbon"", ""name"": ""りぼん"", ""romanceable"": true } ]")
                .Add("places.json", @"[
                  { ""id"": ""game_center"", ""name"": ""ゲーセン"" },
                  { ""id"": ""riverbank"", ""name"": ""河原"" }
                ]")
                .Add("dates.json", @"[
                  { ""heroine"": ""ribbon"", ""requiredFlags"": [""lime_ribbon""],
                    ""spots"": [ { ""place"": ""game_center"" }, { ""place"": ""riverbank"" } ] }
                ]")
                .Add("events.json", "[" + events + "]")
                .Add("dialogues/dlg_sub.json", @"{ ""id"": ""dlg_sub"", ""nodes"": [ { ""id"": ""n1"", ""text"": ""小さい話。"" } ] }");
            var progress = new GameProgress();
            progress.Flags.Add("lime_ribbon");
            var session = new GameSession(GameDatabaseLoader.Load(source), progress, new QueuedRandom());
            session.BeginDay();
            return session;
        }

        /// <summary>その日にデートして（または休んで）、次の日へ進む。デートなら結果の小さいイベントの id（無ければ null）。</summary>
        private static string Day(GameSession session, bool date, string place = "game_center")
        {
            string sub = null;
            if (date)
            {
                session.InviteDate("ribbon");
                var result = session.GoOnDate("ribbon", place);
                sub = result.Event?.Id;
            }
            else
            {
                session.Rest();
            }

            session.EndDay();
            session.BeginDay();
            return sub;
        }

        [Test]
        public void 一週間に4回まで_5回目からは汎用のデート()
        {
            var session = Session(Subs(20));
            var subs = Enumerable.Range(0, 7).Select(_ => Day(session, true)).ToList();
            Assert.That(subs.Count(s => s != null), Is.EqualTo(4));
            Assert.That(subs.Take(4), Has.All.Not.Null, "週のはじめから4回");
            Assert.That(subs.Distinct().Count(), Is.EqualTo(5), "4つとも別の話（残りの3回は null）");
        }

        [Test]
        public void 汎用のデートでも好感度は入る_小さいイベントでも同じだけ入る()
        {
            var session = Session(Subs(1));
            session.InviteDate("ribbon");
            var first = session.GoOnDate("ribbon", "game_center");
            Assert.That(first.Event.Id, Is.EqualTo("sub_01"));
            Assert.That(first.Dialogue.Id, Is.EqualTo("dlg_sub"));
            Assert.That(first.DateSpot.Place, Is.EqualTo("game_center"));
            Assert.That(session.Progress.AffectionOf("ribbon"), Is.EqualTo(DataMappers.DefaultDateAffection));
            session.EndDay();
            session.BeginDay();

            session.InviteDate("ribbon");
            var second = session.GoOnDate("ribbon", "game_center");
            Assert.That(second.Event, Is.Null, "同じ話は二度と出ない");
            Assert.That(session.Progress.AffectionOf("ribbon"), Is.EqualTo(DataMappers.DefaultDateAffection * 2));
        }

        [Test]
        public void 出さなかった週の分はくりこす()
        {
            var session = Session(Subs(20));
            for (var i = 0; i < 7; i++)
            {
                Day(session, false);
            }

            Assert.That(session.Calendar.Week, Is.EqualTo(1));
            Assert.That(session.DateSubCredit("ribbon"), Is.EqualTo(8), "先週の4回 ＋ 今週の4回");
            var subs = Enumerable.Range(0, 7).Select(_ => Day(session, true)).ToList();
            Assert.That(subs.Count(s => s != null), Is.EqualTo(7), "今週は7回とも小さいイベント");
            Assert.That(session.DateSubCredit("ribbon"), Is.EqualTo(5), "残り1回 ＋ 次の週の4回");
        }

        [Test]
        public void 話の時期が合わない週はくりこさない()
        {
            // 15日目（3週目）からの話しか無い
            var later = @"{ ""id"": ""sub_late"", ""type"": ""dateSub"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""dialogueId"": ""dlg_sub"", ""dayMin"": 15 }";
            var session = Session(later);
            Assert.That(session.DateSubCredit("ribbon"), Is.EqualTo(0));
            for (var i = 0; i < 14; i++)
            {
                Day(session, false);
            }

            Assert.That(session.Calendar.Day, Is.EqualTo(15));
            Assert.That(session.DateSubCredit("ribbon"), Is.EqualTo(4), "出せる話の無かった2週はくりこさない");
        }

        [Test]
        public void 会えない日しかない週はくりこさない()
        {
            var events = Subs(10, @", { ""id"": ""ev_noanswer"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""repeatable"": true,
                ""dialogueId"": ""dlg_sub"", ""dayMax"": 7 }");
            var session = Session(events);
            for (var i = 0; i < 7; i++)
            {
                Day(session, false);
            }

            Assert.That(session.DateSubCredit("ribbon"), Is.EqualTo(4), "電話に出なかった1週目は数えない");
        }

        [Test]
        public void ルートの話が先_小さいイベントの回数は減らない()
        {
            var events = Subs(10, @", { ""id"": ""ev_route"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""place"": ""riverbank"", ""dialogueId"": ""dlg_sub"" }");
            var session = Session(events);
            Assert.That(Day(session, true, "riverbank"), Is.EqualTo("ev_route"));
            Assert.That(session.DateSubCredit("ribbon"), Is.EqualTo(4));
        }

        [Test]
        public void 行き先の決まった話はその場所でだけ_ほかより先に出る()
        {
            var events = Subs(5, @", { ""id"": ""sub_river"", ""type"": ""dateSub"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""place"": ""riverbank"", ""dialogueId"": ""dlg_sub"" }");
            var session = Session(events);
            Assert.That(Day(session, true, "game_center"), Is.Not.EqualTo("sub_river"));
            Assert.That(Day(session, true, "riverbank"), Is.EqualTo("sub_river"));
        }

        [Test]
        public void 優先度の高い話から出る()
        {
            var events = Subs(5, @", { ""id"": ""sub_first"", ""type"": ""dateSub"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""priority"": 1, ""dialogueId"": ""dlg_sub"" }");
            var session = Session(events);
            Assert.That(Day(session, true), Is.EqualTo("sub_first"));
        }

        [Test]
        public void 出せた週はセーブに残る()
        {
            var session = Session(Subs(10));
            Day(session, false);
            var loaded = SaveSerializer.FromJson(SaveSerializer.ToJson(session.Progress));
            Assert.That(loaded.DateSubWeeks, Does.Contain("ribbon:0"));
        }

        [Test]
        public void 小さいイベントの書き間違いは読み込みで分かる()
        {
            var noTiming = @"{ ""id"": ""sub_x"", ""type"": ""dateSub"", ""heroine"": ""ribbon"" }";
            Assert.That(() => Session(noTiming), Throws.InstanceOf<DataLoadException>().With.Message.Contains("dateSub"));
        }

        [Test]
        public void 本番のデータ_5人分の小さいイベントがそろっていて_出る条件のフラグはどれもどこかで立つ()
        {
            var database = GameDataFilesTests.Load();
            var subs = database.EventList.Where(e => e.IsDateSub).ToList();
            var expected = new[] { ("mea", 16), ("run", 19), ("ribbon", 15), ("inoue", 18), ("nana", 16) };
            foreach (var (heroine, count) in expected)
            {
                Assert.That(subs.Count(e => e.Heroine == heroine), Is.EqualTo(count), heroine);
            }

            var setSomewhere = new System.Collections.Generic.HashSet<string>();
            foreach (var def in database.EventList)
            {
                foreach (var effects in new[] { def.Effects, def.WinEffects, def.LoseEffects })
                {
                    setSomewhere.UnionWith(effects.SetFlags);
                }
            }

            foreach (var dialogue in database.Dialogues.Values)
            {
                foreach (var node in dialogue.Nodes)
                {
                    foreach (var choice in node.Choices)
                    {
                        if (choice.Effects != null)
                        {
                            setSomewhere.UnionWith(choice.Effects.SetFlags);
                        }
                    }
                }
            }

            foreach (var def in subs)
            {
                foreach (var flag in def.Conditions.FlagsRequired)
                {
                    Assert.That(setSomewhere, Does.Contain(flag), def.Id + " の " + flag);
                }
            }
        }
    }
}

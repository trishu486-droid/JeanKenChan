using System;
using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>LIME でデートに誘う流れ（2026-12-06）。</summary>
    public class DateTests
    {
        private static MemoryDataSource Source(string extraEvents = "")
        {
            return new MemoryDataSource()
                .Add("characters.json", @"[ { ""id"": ""ribbon"", ""name"": ""りぼん"", ""romanceable"": true } ]")
                .Add("places.json", @"[
                  { ""id"": ""denkigai"", ""name"": ""デンキ街"" },
                  { ""id"": ""game_center"", ""name"": ""ゲーセン"", ""parent"": ""denkigai"", ""gain"": { ""exp"": 4 }, ""trainsHand"": ""pa"" },
                  { ""id"": ""suburb"", ""name"": ""郊外"", ""dayMin"": 99 },
                  { ""id"": ""riverbank"", ""name"": ""河原"", ""parent"": ""suburb"" },
                  { ""id"": ""aquarium"", ""name"": ""水族館"", ""dateOnly"": true },
                  { ""id"": ""beach"", ""name"": ""海"", ""dateOnly"": true }
                ]")
                .Add("dates.json", @"[
                  { ""heroine"": ""ribbon"", ""requiredFlags"": [""lime_ribbon""], ""forbiddenFlags"": [""ribbon_bad""],
                    ""callDialogueId"": ""dlg_call"",
                    ""spots"": [
                      { ""place"": ""game_center"", ""dialogueId"": ""dlg_gc"", ""affection"": 3, ""exp"": 6 },
                      { ""place"": ""riverbank"" },
                      { ""place"": ""aquarium"", ""dayMin"": 10 },
                      { ""place"": ""beach"", ""affectionMin"": 60, ""forbiddenFlags"": [""beach_done""] }
                    ] }
                ]")
                .Add("events.json", @"[
                  { ""id"": ""ev_busy"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""dialogueId"": ""dlg_busy"",
                    ""conditions"": { ""flagsRequired"": [""wrist""] } },
                  { ""id"": ""ev_river"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""place"": ""riverbank"",
                    ""dialogueId"": ""dlg_river"", ""effects"": { ""setFlags"": [""river_done""] } },
                  { ""id"": ""ev_beach"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""place"": ""beach"",
                    ""dialogueId"": ""dlg_river"", ""effects"": { ""setFlags"": [""beach_done""] } }
                  " + extraEvents + @"
                ]")
                .Add("dialogues/dlg_call.json", @"{ ""id"": ""dlg_call"", ""nodes"": [ { ""id"": ""n1"", ""call"": ""ribbon"", ""text"": ""りぼんに電話した。"" } ] }")
                .Add("dialogues/dlg_gc.json", @"{ ""id"": ""dlg_gc"", ""nodes"": [ { ""id"": ""n1"", ""text"": ""ゲーセンで遊んだ。"" } ] }")
                .Add("dialogues/dlg_busy.json", @"{ ""id"": ""dlg_busy"", ""nodes"": [ { ""id"": ""n1"", ""call"": ""ribbon"", ""text"": ""忙しいらしい。"" } ] }")
                .Add("dialogues/dlg_river.json", @"{ ""id"": ""dlg_river"", ""nodes"": [ { ""id"": ""n1"", ""text"": ""河原。"" } ] }");
        }

        private static GameSession Session(GameProgress progress = null, IRandomSource random = null)
        {
            var session = new GameSession(GameDatabaseLoader.Load(Source()), progress, random ?? new QueuedRandom(0, 1, 2, 2, 2, 0));
            session.BeginDay();
            return session;
        }

        [Test]
        public void LIMEを交換した子だけ誘える()
        {
            var session = Session();
            Assert.That(session.AvailableDates(), Is.Empty);
            Assert.That(() => session.InviteDate("ribbon"), Throws.InvalidOperationException);

            session.Progress.Flags.Add("lime_ribbon");
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Is.EqualTo(new[] { "ribbon" }));

            session.Progress.Flags.Add("ribbon_bad");
            Assert.That(session.AvailableDates(), Is.Empty, "BAD のあとは誘えない");
        }

        [Test]
        public void 誘うと電話のあとに行き先を選ぶ_普段行けない場所も選べる()
        {
            var session = Session();
            session.Progress.Flags.Add("lime_ribbon");

            var invite = session.InviteDate("ribbon");
            Assert.That(invite.NeedsSpotChoice, Is.True);
            Assert.That(invite.CallDialogue.Id, Is.EqualTo("dlg_call"));
            Assert.That(invite.Spots.Select(s => s.Place), Is.EqualTo(new[] { "game_center", "riverbank" }),
                "河原は普段は行けない（郊外は99日目から）が、デートなら選べる。水族館は10日目から");
            Assert.That(session.Phase, Is.EqualTo(DayPhase.Action), "行き先を選ぶまで行動は終わらない");
        }

        [Test]
        public void 海は好感度60から選べて_一度行くともう出ない()
        {
            var session = Session();
            session.Progress.Flags.Add("lime_ribbon");
            session.Progress.AddAffection("ribbon", 59);
            Assert.That(session.InviteDate("ribbon").Spots.Select(s => s.Place), Has.No.Member("beach"), "59 ではまだ");
            Assert.That(() => session.GoOnDate("ribbon", "beach"), Throws.InvalidOperationException);

            session.Progress.AddAffection("ribbon", 1);
            Assert.That(session.InviteDate("ribbon").Spots.Select(s => s.Place), Has.Member("beach"), "60 で出る");

            var result = session.GoOnDate("ribbon", "beach");
            Assert.That(result.Event.Id, Is.EqualTo("ev_beach"));
            session.EndDay();
            session.BeginDay();
            Assert.That(session.InviteDate("ribbon").Spots.Select(s => s.Place), Has.No.Member("beach"), "行くのは1回だけ");
        }

        [Test]
        public void デート専用の場所は普段のお出かけには出ない()
        {
            var session = Session();
            Assert.That(session.AvailablePlaces().Select(p => p.Id), Has.No.Member("aquarium"));
            Assert.That(() => session.Visit("aquarium"), Throws.InvalidOperationException);
        }

        [Test]
        public void 電話イベントがある日は行き先を直接指定しても話を飛ばせない()
        {
            var session = Session();
            session.Progress.Flags.Add("lime_ribbon");
            session.Progress.Flags.Add("wrist");

            Assert.That(() => session.GoOnDate("ribbon", "riverbank"), Throws.InvalidOperationException);
            Assert.That(session.Progress.Flags.Contains("river_done"), Is.False);
            Assert.That(session.Phase, Is.EqualTo(DayPhase.Action));
            Assert.That(session.InviteDate("ribbon").Result.Event.Id, Is.EqualTo("ev_busy"));
        }

        [Test]
        public void 誘ったときのイベントがあれば電話の場面で行動が終わる()
        {
            var session = Session();
            session.Progress.Flags.Add("lime_ribbon");
            session.Progress.Flags.Add("wrist");

            var invite = session.InviteDate("ribbon");
            Assert.That(invite.NeedsSpotChoice, Is.False);
            Assert.That(invite.Result.Event.Id, Is.EqualTo("ev_busy"));
            Assert.That(invite.Result.Dialogue.Id, Is.EqualTo("dlg_busy"));
            Assert.That(invite.Result.DateHeroine, Is.EqualTo("ribbon"));
            Assert.That(session.Phase, Is.EqualTo(DayPhase.AfterAction));
        }

        [Test]
        public void 行き先のイベントがあればそれが起きる()
        {
            var session = Session();
            session.Progress.Flags.Add("lime_ribbon");
            session.InviteDate("ribbon");

            var result = session.GoOnDate("ribbon", "riverbank");
            Assert.That(result.Event.Id, Is.EqualTo("ev_river"));
            Assert.That(result.DateSpot, Is.Null);
            Assert.That(session.Progress.Flags, Does.Contain("river_done"));
            Assert.That(session.Phase, Is.EqualTo(DayPhase.AfterAction));
        }

        [Test]
        public void イベントが無ければ汎用のデートで好感度と経験値が入る()
        {
            var session = Session();
            session.Progress.Flags.Add("lime_ribbon");
            session.InviteDate("ribbon");

            var result = session.GoOnDate("ribbon", "game_center");
            Assert.That(result.Event, Is.Null);
            Assert.That(result.DateSpot.Place, Is.EqualTo("game_center"));
            Assert.That(result.Dialogue.Id, Is.EqualTo("dlg_gc"));
            Assert.That(result.DateHeroine, Is.EqualTo("ribbon"));
            Assert.That(session.Progress.AffectionOf("ribbon"), Is.EqualTo(3));
            Assert.That(result.EventOutcome.TrainingResults.Sum(r => r.ExpGained), Is.EqualTo(6), "合計は決まっている");
            Assert.That(result.EventOutcome.TrainingResults.Count, Is.EqualTo(3),
                "乱数 0,1,2,2,2,0 → グー2・チョキ1・パー3 に分かれる");
            Assert.That(result.Training, Is.Null, "場所のトレーニングはしない");
        }

        [Test]
        public void 好感度と経験値を書かなければ仮の値になる()
        {
            var session = Session();
            session.Progress.Flags.Add("lime_ribbon");
            var db = session.Database;
            var spot = db.Dates["ribbon"].Spot("riverbank");
            Assert.That(spot.Affection, Is.EqualTo(DataMappers.DefaultDateAffection));
            Assert.That(spot.Exp, Is.EqualTo(DataMappers.DefaultDateExp));
            Assert.That(spot.DialogueId, Is.Null);
        }

        [Test]
        public void 選べない行き先は選べない()
        {
            var session = Session();
            session.Progress.Flags.Add("lime_ribbon");
            session.InviteDate("ribbon");
            Assert.That(() => session.GoOnDate("ribbon", "aquarium"), Throws.InvalidOperationException, "10日目から");
            Assert.That(() => session.GoOnDate("ribbon", "denkigai"), Throws.InvalidOperationException, "行き先に無い");
        }

        [Test]
        public void デートのイベントの書き間違いは読み込みで分かる()
        {
            var noSpot = Source(@", { ""id"": ""ev_x"", ""heroine"": ""ribbon"", ""timing"": ""date"", ""place"": ""denkigai"" }");
            Assert.That(() => GameDatabaseLoader.Load(noSpot),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("デートの行き先にありません"));

            var noHeroine = Source(@", { ""id"": ""ev_y"", ""timing"": ""date"" }");
            Assert.That(() => GameDatabaseLoader.Load(noHeroine), Throws.InstanceOf<DataLoadException>());

            var noDate = Source(@", { ""id"": ""ev_z"", ""heroine"": ""mea"", ""timing"": ""date"" }");
            Assert.That(() => GameDatabaseLoader.Load(noDate),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("dates.json にありません"));
        }
    }
}

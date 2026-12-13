using JeanKenChan.Core.Data;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class MusicIdsTests
    {
        [TestCase(1, "daily_morning")]
        [TestCase(45, "daily_morning")]
        [TestCase(46, "daily_tournament")]
        [TestCase(56, "daily_tournament")]
        [TestCase(57, "summer_end")]
        [TestCase(59, "summer_end")]
        [TestCase(60, "summer_end")]
        public void 朝の曲は本戦の1回戦から勢いのある曲_決勝の3日前から夏の終わりになる(int day, string expected)
        {
            Assert.That(MusicIds.Morning(new GameCalendar(day: day)), Is.EqualTo(expected));
        }

        [Test]
        public void 夏の終わりの日数はルールで変えられる()
        {
            var rules = new GameRules { SummerEndDays = 5 };
            Assert.That(MusicIds.Morning(new GameCalendar(rules, 54)), Is.EqualTo(MusicIds.DailyTournament));
            Assert.That(MusicIds.Morning(new GameCalendar(rules, 55)), Is.EqualTo(MusicIds.SummerEnd));
        }

        [Test]
        public void バトルの曲はイベントで選び_書かなければ野良試合の曲()
        {
            Assert.That(MusicIds.Battle(null), Is.EqualTo("battle_normal"));
            Assert.That(MusicIds.Battle(new EventDef { Id = "ev" }), Is.EqualTo("battle_normal"));
            Assert.That(MusicIds.Battle(new EventDef { Id = "ev", BattleMusic = "battle_alien" }), Is.EqualTo("battle_alien"));
        }

        [TestCase("ev_street_match_1", "battle_normal")]
        [TestCase("ev_street_cup_2", "battle_cup")]
        [TestCase("ev_qualifier", "battle_cup")]
        [TestCase("ev_tournament_round1", "battle_finals")]
        [TestCase("ev_finals", "battle_finals")]
        [TestCase("ev_finals_inoue", "battle_inoue")]
        [TestCase("ev_alien_invasion", "battle_alien")]
        public void 大会や決勝は専用のバトルの曲(string eventId, string expected)
        {
            var database = GameDataFilesTests.Load();
            Assert.That(MusicIds.Battle(database.Events[eventId]), Is.EqualTo(expected));
        }

        [Test]
        public void バトルの無いイベントにバトルの曲は書けない()
        {
            var source = new MemoryDataSource()
                .Add("events.json", @"[ { ""id"": ""ev_x"", ""battleMusic"": ""battle_cup"" } ]");
            Assert.That(() => GameDatabaseLoader.Load(source), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 本戦の曲に変わる日は1回戦のイベントの日と同じ()
        {
            var database = GameDataFilesTests.Load();
            var round1 = database.Events["ev_tournament_round1"];
            Assert.That(round1.DayMin, Is.EqualTo(GameRules.Default.TournamentStartDay));
            Assert.That(MusicIds.Morning(new GameCalendar(day: round1.DayMin - 1)), Is.EqualTo(MusicIds.DailyMorning));
            Assert.That(MusicIds.Morning(new GameCalendar(day: round1.DayMin)), Is.EqualTo(MusicIds.DailyTournament));
        }

        [Test]
        public void 会話の曲はノードに書ける()
        {
            var source = new MemoryDataSource()
                .Add("dialogues/dlg_a.json", @"{ ""id"": ""dlg_a"", ""nodes"": [
                    { ""id"": ""n1"", ""text"": ""デート。"", ""music"": ""date"" },
                    { ""id"": ""n2"", ""text"": ""……。"", ""music"": ""talk_sad"" },
                    { ""id"": ""n3"", ""text"": ""もどる。"", ""music"": ""day"" },
                    { ""id"": ""n4"", ""text"": ""そのまま。"" } ] }");
            var dialogue = GameDatabaseLoader.Load(source).Dialogues["dlg_a"];

            Assert.That(dialogue.Nodes[0].Music, Is.EqualTo(MusicIds.Date));
            Assert.That(dialogue.Nodes[1].Music, Is.EqualTo(MusicIds.TalkSad));
            Assert.That(dialogue.Nodes[2].Music, Is.EqualTo(MusicIds.DayMusic));
            Assert.That(dialogue.Nodes[3].Music, Is.Null);
        }

        [TestCase("battle_cup")]
        [TestCase("daily_morning")]
        [TestCase("dat")]
        public void 会話に書けない曲は読み込みでエラーになる(string music)
        {
            var source = new MemoryDataSource()
                .Add("dialogues/dlg_a.json", @"{ ""id"": ""dlg_a"", ""nodes"": [ { ""id"": ""n1"", ""text"": ""あ"", ""music"": """ + music + @""" } ] }");
            Assert.That(() => GameDatabaseLoader.Load(source), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void ふつうのデートの会話はデートの曲で始まる()
        {
            var database = GameDataFilesTests.Load();
            var count = 0;
            foreach (var heroine in database.Dates.Values)
            {
                foreach (var spot in heroine.Spots)
                {
                    if (spot.DialogueId == null)
                    {
                        continue;
                    }

                    var expected = spot.Place == "riverbank" ? MusicIds.Date : MusicIds.DateLively;
                    Assert.That(database.Dialogues[spot.DialogueId].Nodes[0].Music, Is.EqualTo(expected), spot.DialogueId);
                    count++;
                }
            }

            // デートの小さいイベントも、ふつうのデートの曲（2026-12-13）
            foreach (var def in database.EventList)
            {
                if (def.IsDateSub)
                {
                    Assert.That(database.Dialogues[def.DialogueId].Nodes[0].Music, Is.EqualTo(MusicIds.Date).Or.EqualTo(MusicIds.DateLively), def.Id);
                    count++;
                }
            }

            Assert.That(count, Is.GreaterThan(0));
        }

        [Test]
        public void 曲のファイルはどれも曲の_id_の名前になっている()
        {
            // 曲が無い id は今の曲のまま流れる決まりなので、作り直し中の曲は無くてよい。
            // 置いてあるファイルは、どれも MusicIds にある id の名前でないといけない（名前の付け間違いで鳴らないのを防ぐ）
            var assets = System.IO.Directory.GetParent(GameDataFilesTests.FindDataDirectory()).Parent.FullName;
            foreach (var file in System.IO.Directory.GetFiles(System.IO.Path.Combine(assets, "Audio", "Music"), "*.mp3"))
            {
                var id = System.IO.Path.GetFileNameWithoutExtension(file);
                Assert.That(MusicIds.All, Does.Contain(id), id);
            }

            Assert.That(System.Linq.Enumerable.Count(System.Linq.Enumerable.Distinct(MusicIds.All)), Is.EqualTo(MusicIds.All.Count));
        }

        [TestCase(1)]
        [TestCase(58)]
        public void 夜の曲はいつも1日の終わりの曲(int day)
        {
            Assert.That(MusicIds.Night(new GameCalendar(day: day)), Is.EqualTo("daily_night"));
        }
    }
}

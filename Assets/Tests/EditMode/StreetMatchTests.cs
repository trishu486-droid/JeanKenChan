using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>野良試合（ランダムな相手）と大会（連戦）、勝敗による結果の反映。</summary>
    public class StreetMatchTests
    {
        private static GameDatabase Database()
        {
            var source = new MemoryDataSource()
                .Add("weapons.json", @"[
                  { ""id"": ""wp_gu_jab"", ""hand"": ""gu"", ""slot"": ""main"", ""name"": ""ジャブ"",
                    ""power"": 10, ""obtain"": { ""type"": ""initial"" } },
                  { ""id"": ""wp_gu_straight"", ""hand"": ""gu"", ""slot"": ""sub"", ""name"": ""ストレート"",
                    ""power"": 26, ""cooldown"": 2, ""obtain"": { ""type"": ""levelUp"", ""hand"": ""gu"", ""level"": 2 } },
                  { ""id"": ""wp_prize"", ""hand"": ""pa"", ""slot"": ""main"", ""name"": ""賞品"", ""power"": 12,
                    ""obtain"": { ""type"": ""event"", ""eventId"": ""ev_cup"" } }
                ]")
                .Add("places.json", @"[ { ""id"": ""square"", ""name"": ""駅前広場"" }, { ""id"": ""bench"", ""name"": ""ベンチ"" } ]")
                .Add("enemies.json", @"[
                  { ""id"": ""en_a"", ""name"": ""A"", ""deck"": [""wp_gu_jab""] },
                  { ""id"": ""en_b"", ""name"": ""B"", ""deck"": [""wp_gu_jab""] },
                  { ""id"": ""en_c"", ""name"": ""C"", ""deck"": [""wp_gu_jab""] }
                ]")
                .Add("events.json", @"[
                  { ""id"": ""ev_match"", ""place"": ""square"", ""priority"": 5, ""repeatable"": true,
                    ""battlePool"": [""en_a"", ""en_b"", ""en_c""],
                    ""onWin"": { ""train"": [ { ""exp"": 3, ""critical"": 1 }, { ""hand"": ""top"", ""exp"": 2 } ] },
                    ""onLose"": { ""train"": { ""exp"": 1 } } },
                  { ""id"": ""ev_talk"", ""place"": ""bench"", ""priority"": 5, ""repeatable"": true,
                    ""effects"": { ""train"": { ""hand"": ""pa"", ""exp"": 4, ""critical"": 2 } } },
                  { ""id"": ""ev_cup"", ""place"": ""square"", ""dayMin"": 7, ""dayMax"": 7, ""priority"": 100,
                    ""battles"": [""en_a"", ""en_b"", ""en_c""],
                    ""onWin"": { ""setFlags"": [""cup_won""], ""train"": { ""exp"": 10, ""cost"": 1 },
                                ""grantWeapons"": [""wp_prize""] },
                    ""onLose"": { ""train"": { ""exp"": 2 } } }
                ]");
            return GameDatabaseLoader.Load(source);
        }

        [Test]
        public void 野良試合の相手は候補の中から選ばれる()
        {
            var session = new GameSession(Database(), random: new QueuedRandom(2));

            var result = session.ReadyToAct().ChooseArea("square").Result;

            Assert.That(result.Event.Id, Is.EqualTo("ev_match"));
            Assert.That(result.BattleEnemyIds.Count, Is.EqualTo(1));
            Assert.That(result.BattleEnemyId, Is.EqualTo("en_c"));
        }

        [Test]
        public void 大会は並んだ順に連戦する()
        {
            var session = new GameSession(Database());
            session.Progress.SetCalendar(new GameCalendar(null, 7));

            var result = session.ReadyToAct().ChooseArea("square").Result;

            Assert.That(result.Event.Id, Is.EqualTo("ev_cup"));
            Assert.That(result.BattleEnemyIds, Is.EqualTo(new[] { "en_a", "en_b", "en_c" }));
        }

        [Test]
        public void 勝つと3つの手すべてに経験値が入る()
        {
            var session = new GameSession(Database());
            var result = session.ReadyToAct().ChooseArea("square").Result;

            var finish = session.FinishBattle(result, true);

            Assert.That(finish.Won, Is.True);
            foreach (var hand in JankenRule.AllHands())
            {
                Assert.That(session.Progress.Stats[hand].Exp, Is.EqualTo(3));
            }

            Assert.That(session.Progress.Stats.Critical, Is.EqualTo(1), "会心は全体に1回だけ入る");

            Assert.That(finish.Outcome.TrainingResults.Count, Is.EqualTo(3));
        }

        [Test]
        public void いちばん勝った手にだけ上乗せの経験値が入る()
        {
            var session = new GameSession(Database());
            var result = session.ReadyToAct().ChooseArea("square").Result;

            session.FinishBattle(result, true, Hand.Choki);

            Assert.That(session.Progress.Stats[Hand.Choki].Exp, Is.EqualTo(5));
            Assert.That(session.Progress.Stats[Hand.Gu].Exp, Is.EqualTo(3));
            Assert.That(session.Progress.Stats[Hand.Pa].Exp, Is.EqualTo(3));
        }

        [Test]
        public void 一度も勝っていなければいちばん勝った手のごほうびは入らない()
        {
            var session = new GameSession(Database());
            var result = session.ReadyToAct().ChooseArea("square").Result;

            session.FinishBattle(result, true, null);

            foreach (var hand in JankenRule.AllHands())
            {
                Assert.That(session.Progress.Stats[hand].Exp, Is.EqualTo(3));
            }
        }

        [Test]
        public void 手を指定したごほうびはその手にだけ入る()
        {
            var session = new GameSession(Database());

            session.ReadyToAct().ChooseArea("bench");

            Assert.That(session.Progress.Stats[Hand.Pa].Exp, Is.EqualTo(4));
            Assert.That(session.Progress.Stats.Critical, Is.EqualTo(2));
            Assert.That(session.Progress.Stats[Hand.Gu].Exp, Is.EqualTo(0));
        }

        [Test]
        public void バトルの記録はいちばん勝った手を数える()
        {
            var record = new BattleRecord();
            Assert.That(record.TopHand, Is.Null, "まだ勝っていない");

            record.Add(new TurnResult { PlayerHand = Hand.Gu, Outcome = JankenOutcome.Win });
            record.Add(new TurnResult { PlayerHand = Hand.Pa, Outcome = JankenOutcome.Win });
            record.Add(new TurnResult { PlayerHand = Hand.Pa, Outcome = JankenOutcome.Win });
            record.Add(new TurnResult { PlayerHand = Hand.Choki, Outcome = JankenOutcome.Lose });

            Assert.That(record.TopHand, Is.EqualTo(Hand.Pa));
            Assert.That(record.WinsWith(Hand.Pa), Is.EqualTo(2));
            Assert.That(record.TimesUsed(Hand.Choki), Is.EqualTo(1));
            Assert.That(record.Turns, Is.EqualTo(4));
        }

        [Test]
        public void 手の指定の綴り間違いは読み込みで止まる()
        {
            var source = new MemoryDataSource()
                .Add("events.json", @"[ { ""id"": ""ev_a"", ""effects"": { ""train"": { ""hand"": ""rock"", ""exp"": 1 } } } ]");

            Assert.That(() => GameDatabaseLoader.Load(source), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 負けても少しだけ経験値が入る()
        {
            var session = new GameSession(Database());
            var result = session.ReadyToAct().ChooseArea("square").Result;

            session.FinishBattle(result, false);

            Assert.That(session.Progress.Stats[Hand.Pa].Exp, Is.EqualTo(1));
            Assert.That(session.Progress.Stats.Critical, Is.EqualTo(0));
        }

        [Test]
        public void 大会で優勝すると賞品とフラグが入りレベルアップで技も覚える()
        {
            var session = new GameSession(Database());
            session.Progress.SetCalendar(new GameCalendar(null, 7));
            var result = session.ReadyToAct().ChooseArea("square").Result;

            var finish = session.FinishBattle(result, true);

            Assert.That(session.Progress.Flags.Contains("cup_won"), Is.True);
            Assert.That(session.Progress.Stats.CostCapacity, Is.EqualTo(17), "賞品の+1 と、3つの手がレベル2になったときの+2×3");
            Assert.That(session.Progress.Stats[Hand.Gu].Level, Is.EqualTo(2), "経験値10でレベル2");
            var ids = new System.Collections.Generic.List<string>();
            foreach (var weapon in finish.UnlockedWeapons)
            {
                ids.Add(weapon.Id);
            }

            Assert.That(ids, Does.Contain("wp_prize"), "賞品");
            Assert.That(ids, Does.Contain("wp_gu_straight"), "レベルアップで覚える技");
        }

        [Test]
        public void 結果は1回しか反映できない()
        {
            var session = new GameSession(Database());
            var result = session.ReadyToAct().ChooseArea("square").Result;
            session.FinishBattle(result, true);

            Assert.That(() => session.FinishBattle(result, true), Throws.InvalidOperationException);
        }

        [Test]
        public void バトルの無い行動に結果は反映できない()
        {
            var source = new MemoryDataSource().Add("places.json", @"[ { ""id"": ""town"", ""name"": ""町"" } ]");
            var session = new GameSession(GameDatabaseLoader.Load(source));
            var result = session.ReadyToAct().ChooseArea("town").Result;

            Assert.That(() => session.FinishBattle(result, true), Throws.InvalidOperationException);
        }

        [Test]
        public void 存在しない相手を候補に入れると読み込みで止まる()
        {
            var source = new MemoryDataSource()
                .Add("events.json", @"[ { ""id"": ""ev_a"", ""battlePool"": [""en_missing""] } ]");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("en_missing"));
        }

        [Test]
        public void 決まった相手とランダムな相手は同時に指定できない()
        {
            var source = new MemoryDataSource()
                .Add("events.json", @"[ { ""id"": ""ev_a"", ""battle"": ""en_a"", ""battlePool"": [""en_b""] } ]");

            Assert.That(() => GameDatabaseLoader.Load(source), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 会話の候補があると_その中から1つがランダムに流れる()
        {
            var source = new MemoryDataSource()
                .Add("places.json", @"[ { ""id"": ""square"", ""name"": ""駅前広場"" } ]")
                .Add("dialogues/dlg_a.json", @"{ ""id"": ""dlg_a"", ""nodes"": [ { ""id"": ""a"", ""text"": ""A"" } ] }")
                .Add("dialogues/dlg_b.json", @"{ ""id"": ""dlg_b"", ""nodes"": [ { ""id"": ""a"", ""text"": ""B"" } ] }")
                .Add("events.json", @"[ { ""id"": ""ev_talk"", ""place"": ""square"", ""repeatable"": true,
                    ""dialoguePool"": [""dlg_a"", ""dlg_b""] } ]");
            var session = new GameSession(GameDatabaseLoader.Load(source), random: new QueuedRandom(1));

            var result = session.ReadyToAct().ChooseArea("square").Result;

            Assert.That(result.Dialogue.Id, Is.EqualTo("dlg_b"));
        }

        [Test]
        public void 決まった会話と会話の候補は同時に指定できない()
        {
            var source = new MemoryDataSource()
                .Add("dialogues/dlg_a.json", @"{ ""id"": ""dlg_a"", ""nodes"": [ { ""id"": ""a"", ""text"": ""A"" } ] }")
                .Add("events.json", @"[ { ""id"": ""ev_a"", ""dialogueId"": ""dlg_a"", ""dialoguePool"": [""dlg_a""] } ]");

            Assert.That(() => GameDatabaseLoader.Load(source), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 会話の候補に無い会話を入れると読み込みで止まる()
        {
            var source = new MemoryDataSource()
                .Add("events.json", @"[ { ""id"": ""ev_a"", ""dialoguePool"": [""dlg_missing""] } ]");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("dlg_missing"));
        }

        [Test]
        public void 曜日は1日目を木曜として数える()
        {
            Assert.That(new GameCalendar(null, 1).WeekdayLabel, Is.EqualTo("木"));
            Assert.That(new GameCalendar(null, 4).WeekdayLabel, Is.EqualTo("日"));
            Assert.That(new GameCalendar(null, 4).IsSunday, Is.True);
            Assert.That(new GameCalendar(null, 8).WeekdayLabel, Is.EqualTo("木"));
        }

        [Test]
        public void 一日目を木曜にすると宇宙人の日が土曜で決勝が日曜になる()
        {
            var rules = new GameRules { StartWeekday = 3 };
            Assert.That(new GameCalendar(rules, 1).WeekdayLabel, Is.EqualTo("木"));
            Assert.That(new GameCalendar(rules, 4).IsSunday, Is.True);
            Assert.That(new GameCalendar(rules, 59).WeekdayLabel, Is.EqualTo("土"), "宇宙人の日は土曜");
            Assert.That(new GameCalendar(rules, 60).IsSunday, Is.True, "決勝は日曜");
        }
    }
}

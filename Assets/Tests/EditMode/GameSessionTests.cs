using JeanKenChan.Core;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class GameSessionTests
    {
        private static GameDatabase Database()
        {
            var source = new MemoryDataSource()
                .Add("weapons.json", @"[
                  { ""id"": ""wp_gu_jab"", ""hand"": ""gu"", ""slot"": ""main"", ""name"": ""ジャブ"",
                    ""power"": 10, ""obtain"": { ""type"": ""initial"" } },
                  { ""id"": ""wp_gu_straight"", ""hand"": ""gu"", ""slot"": ""sub"", ""name"": ""ストレート"",
                    ""power"": 26, ""cooldown"": 2,
                    ""obtain"": { ""type"": ""levelUp"", ""hand"": ""gu"", ""level"": 2 } }
                ]")
                .Add("places.json", @"[
                  { ""id"": ""boxing_gym"", ""name"": ""ボクシングジム"", ""trainsHand"": ""gu"",
                    ""timeSlots"": [""day""], ""gain"": { ""exp"": 6, ""attack"": 2 } },
                  { ""id"": ""convenience_store"", ""name"": ""コンビニ"", ""gain"": {} }
                ]")
                .Add("events.json", @"[
                  { ""id"": ""ev_meet"", ""type"": ""romance"", ""heroine"": ""heroine1"",
                    ""place"": ""convenience_store"", ""priority"": 10, ""dialogueId"": ""dlg_meet"",
                    ""conditions"": { ""flagsForbidden"": [""met_heroine1""] },
                    ""effects"": { ""setFlags"": [""met_heroine1""], ""unlockAffectionMeter"": ""heroine1"" } },
                  { ""id"": ""ev_fight"", ""type"": ""story"", ""place"": ""boxing_gym"", ""priority"": 50,
                    ""battle"": ""en_yankee"",
                    ""conditions"": { ""flagsRequired"": [""ready_to_fight""], ""flagsForbidden"": [""fought""] },
                    ""effects"": { ""setFlags"": [""fought""] } }
                ]")
                .Add("enemies.json", @"[
                  { ""id"": ""en_yankee"", ""name"": ""ヤンキー"", ""maxHp"": 60, ""deck"": [""wp_gu_jab""] }
                ]")
                .Add("dialogues/dlg_meet.json", @"{
                  ""id"": ""dlg_meet"",
                  ""nodes"": [
                    { ""id"": ""n1"", ""speaker"": ""heroine1"", ""text"": ""あ。"" },
                    { ""id"": ""n2"", ""text"": ""どうする？"", ""choices"": [
                      { ""text"": ""譲る"", ""next"": ""n3"", ""effects"": { ""affection"": { ""heroine1"": 5 } } },
                      { ""text"": ""食べる"", ""next"": ""n3"", ""effects"": { ""affection"": { ""heroine1"": -3 } } }
                    ] },
                    { ""id"": ""n3"", ""speaker"": ""heroine1"", ""text"": ""ふうん。"" }
                  ]
                }");
            return GameDatabaseLoader.Load(source);
        }

        [Test]
        public void イベントが無ければトレーニングになる()
        {
            var session = new GameSession(Database());

            var result = session.Visit("boxing_gym");

            Assert.That(result.Event, Is.Null);
            Assert.That(result.Training, Is.Not.Null);
            Assert.That(session.Progress.Stats[Hand.Gu].Attack, Is.EqualTo(2));
            Assert.That(session.Calendar.Slot, Is.EqualTo(TimeSlot.Night), "1行動進む");
        }

        [Test]
        public void イベントが起きるとトレーニングはしない()
        {
            var session = new GameSession(Database());

            var result = session.Visit("convenience_store");

            Assert.That(result.Event.Id, Is.EqualTo("ev_meet"));
            Assert.That(result.Training, Is.Null);
            Assert.That(result.EventOutcome.UnlockedAffectionHeroine, Is.EqualTo("heroine1"));
            Assert.That(session.Progress.Flags.Contains("met_heroine1"), Is.True);
        }

        [Test]
        public void 同じイベントは二度起きない()
        {
            var session = new GameSession(Database());

            session.Visit("convenience_store");
            var second = session.Visit("convenience_store");

            Assert.That(second.Event, Is.Null);
        }

        [Test]
        public void 行動枠で行ける場所が変わる()
        {
            var session = new GameSession(Database());

            Assert.That(session.AvailablePlaces().Count, Is.EqualTo(2));

            session.Visit("convenience_store"); // 昼 → 夜
            var night = session.AvailablePlaces();

            Assert.That(night.Count, Is.EqualTo(1));
            Assert.That(night[0].Id, Is.EqualTo("convenience_store"));
            Assert.That(() => session.Visit("boxing_gym"), Throws.InvalidOperationException);
        }

        [Test]
        public void 下見ではイベントは発生しない()
        {
            var session = new GameSession(Database());

            Assert.That(session.PeekEvent("convenience_store").Id, Is.EqualTo("ev_meet"));
            Assert.That(session.Progress.Flags.Count, Is.EqualTo(0));
            Assert.That(session.PeekEvent("boxing_gym"), Is.Null);
        }

        [Test]
        public void 最初から持っているウェポンが配られる()
        {
            var session = new GameSession(Database());

            Assert.That(session.Progress.OwnedWeaponIds, Is.EquivalentTo(new[] { "wp_gu_jab" }));
        }

        [Test]
        public void 鍛えてレベルが上がると新しいウェポンが手に入る()
        {
            var session = new GameSession(Database());

            // 昼のボクシングジムは経験値6。2回でレベル2に上がる
            session.Visit("boxing_gym");
            session.Visit("convenience_store"); // 夜はジムに行けないので別の場所で1行動
            var result = session.Visit("boxing_gym");

            Assert.That(result.Training.LeveledUp, Is.True);
            Assert.That(result.UnlockedWeapons.Count, Is.EqualTo(1));
            Assert.That(result.UnlockedWeapons[0].Id, Is.EqualTo("wp_gu_straight"));
            Assert.That(session.Progress.OwnedWeaponIds.Contains("wp_gu_straight"), Is.True);
        }

        [Test]
        public void 会話つきイベントでは会話が返ってくる()
        {
            var session = new GameSession(Database());

            var result = session.Visit("convenience_store");

            Assert.That(result.HasDialogue, Is.True);
            Assert.That(result.Dialogue.Id, Is.EqualTo("dlg_meet"));
            Assert.That(result.HasBattle, Is.False);
        }

        [Test]
        public void 会話の選択肢が好感度に反映される()
        {
            var session = new GameSession(Database());
            var result = session.Visit("convenience_store");

            var player = session.CreateDialoguePlayer(result.Dialogue);
            player.Advance();          // n1 → n2（選択肢）
            player.Choose(0);          // 「譲る」
            while (!player.IsFinished)
            {
                player.Advance();
            }

            Assert.That(session.Progress.AffectionOf("heroine1"), Is.EqualTo(5));
        }

        [Test]
        public void バトルつきイベントでは相手が返ってくる()
        {
            var session = new GameSession(Database());
            session.Progress.Flags.Add("ready_to_fight");

            var result = session.Visit("boxing_gym");

            Assert.That(result.HasBattle, Is.True);
            Assert.That(result.BattleEnemyId, Is.EqualTo("en_yankee"));
            Assert.That(session.Database.BuildEnemyFighter(result.BattleEnemyId).Name, Is.EqualTo("ヤンキー"));
            Assert.That(result.Training, Is.Null, "イベントが起きた行動ではトレーニングしない");
        }

        [Test]
        public void 存在しない場所は例外()
        {
            var session = new GameSession(Database());

            Assert.That(() => session.Visit("nowhere"), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 夏休みが終わると行動できない()
        {
            var session = new GameSession(Database());
            while (session.Visit("convenience_store").HasNextAction)
            {
            }

            Assert.That(session.Calendar.IsFinished, Is.True);
            Assert.That(() => session.Visit("convenience_store"), Throws.InvalidOperationException);
        }
    }
}

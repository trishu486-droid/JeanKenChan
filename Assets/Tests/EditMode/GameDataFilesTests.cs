using System.IO;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>
    /// 実際の StreamingAssets/Data の中身を検証する。
    /// データを書き換えて壊したときに、ゲームを起動する前に気づけるようにしておく。
    /// </summary>
    public class GameDataFilesTests
    {
        private static string FindDataDirectory()
        {
            var candidates = new[] { Directory.GetCurrentDirectory(), System.AppContext.BaseDirectory };
            foreach (var start in candidates)
            {
                var directory = new DirectoryInfo(start);
                while (directory != null)
                {
                    var data = Path.Combine(directory.FullName, "Assets", "StreamingAssets", "Data");
                    if (Directory.Exists(data))
                    {
                        return data;
                    }

                    directory = directory.Parent;
                }
            }

            return null;
        }

        private static GameDatabase Load()
        {
            var directory = FindDataDirectory();
            if (directory == null)
            {
                Assert.Ignore("Assets/StreamingAssets/Data が見つかりませんでした。");
            }

            return GameDatabaseLoader.Load(new FileDataSource(directory));
        }

        [Test]
        public void 同梱データを読み込めて参照も通っている()
        {
            var database = Load();

            Assert.That(database.WeaponList.Count, Is.GreaterThan(0));
            Assert.That(database.EventList.Count, Is.GreaterThan(0));
            Assert.That(database.PlaceList.Count, Is.GreaterThan(0));
            Assert.That(database.DialogueList.Count, Is.GreaterThan(0));
            Assert.That(database.EnemyList.Count, Is.GreaterThan(0));
        }

        [Test]
        public void 初期ウェポンだけでデッキが成立する()
        {
            var database = Load();
            var deck = new Deck();
            foreach (var weapon in database.WeaponList)
            {
                if (weapon.Obtain != null && weapon.Obtain.Type == "initial")
                {
                    deck.Set(weapon);
                }
            }

            var validation = deck.Validate(new GameProgress().Stats.CostCapacity);

            Assert.That(validation.IsValid, Is.True, string.Join(" / ", validation.Errors));
        }

        [Test]
        public void チュートリアル戦の相手を組み立てられる()
        {
            var database = Load();

            var yankee = database.BuildEnemyFighter("en_yankee");

            Assert.That(yankee.Deck.Validate(100).IsValid, Is.True);
        }

        [Test]
        public void プロローグから順に進める導線がある()
        {
            var database = Load();
            var selector = new EventSelector(database.EventList);
            var progress = new GameProgress();

            var prologue = selector.Select(null, progress);
            Assert.That(prologue, Is.Not.Null, "1日目の昼に発生するイベントが無い");
            Assert.That(prologue.Id, Is.EqualTo("ev_prologue"));
            EventRunner.Apply(prologue, progress);

            var tutorial = selector.Select(null, progress);
            Assert.That(tutorial, Is.Not.Null, "プロローグのあとに続くイベントが無い");
            Assert.That(tutorial.Id, Is.EqualTo("ev_tutorial_yankee"));
            EventRunner.Apply(tutorial, progress);

            // 3日目の夜、コンビニでヒロインと出会える
            progress.SetCalendar(new GameCalendar(null, 3, TimeSlot.Night));
            var meet = selector.Select("convenience_store", progress);
            Assert.That(meet, Is.Not.Null);
            Assert.That(meet.Id, Is.EqualTo("ev_heroine1_meet"));

            var outcome = EventRunner.Apply(meet, progress);
            Assert.That(outcome.UnlockedAffectionHeroine, Is.EqualTo("heroine1"));
            Assert.That(database.Dialogues.ContainsKey(outcome.DialogueId), Is.True);
        }

        [Test]
        public void チュートリアルと裏ボスにはバトルが紐づいている()
        {
            var database = Load();

            Assert.That(database.Events["ev_tutorial_yankee"].BattleEnemyId, Is.EqualTo("en_yankee"));
            Assert.That(database.Events["ev_alien_invasion"].BattleEnemyId, Is.EqualTo("en_alien"));
        }

        [Test]
        public void 通い続ければ夏休みのうちに彼女にできる()
        {
            var session = new GameSession(Load());

            // 毎回コンビニに行き、選択肢は常に好感度が上がる方（先頭）を選ぶ
            while (true)
            {
                var result = session.Visit("convenience_store");
                if (result.HasDialogue)
                {
                    var player = session.CreateDialoguePlayer(result.Dialogue);
                    var steps = 0;
                    while (!player.IsFinished)
                    {
                        if (player.IsWaitingForChoice)
                        {
                            player.Choose(0);
                        }
                        else
                        {
                            player.Advance();
                        }

                        Assert.That(++steps, Is.LessThan(500), "会話 " + result.Dialogue.Id + " が終わらない");
                    }
                }

                if (!result.HasNextAction)
                {
                    break;
                }
            }

            Assert.That(session.Progress.Flags.Contains("met_heroine1"), Is.True, "出会えていない");
            Assert.That(session.Progress.Flags.Contains("dated_heroine1"), Is.True, "デートまで行けていない");
            Assert.That(session.Progress.Flags.Contains("couple_heroine1"), Is.True, "彼女にできていない");
            Assert.That(
                session.Progress.OwnedWeaponIds.Contains("wp_gu_lovepunch"),
                Is.True,
                "彼女になると手に入るウェポンが入手できていない");
        }

        [Test]
        public void 裏ボスは決勝の前日に発生する()
        {
            var database = Load();
            var alien = database.Events["ev_alien_invasion"];
            var rules = GameRules.Default;

            Assert.That(alien.DayMin, Is.EqualTo(rules.AlienDay));
            Assert.That(alien.DayMax, Is.EqualTo(rules.AlienDay));
            Assert.That(rules.AlienDay, Is.EqualTo(rules.FinalsDay - 1));
        }
    }
}

using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>夏祭りの、落としてくっつけるミニゲーム（ころころちび）。</summary>
    public class MinigameTests
    {
        private static readonly string[] FestivalDialogues =
        {
            "dlg_festival_mea", "dlg_festival_run", "dlg_festival_inoue", "dlg_festival_nana", "dlg_festival_ribbon", "dlg_summer_festival",
        };

        [Test]
        public void 同じちびがくっつくと1つ大きくなりいちばん大きいのは消える()
        {
            var game = GameDataFilesTests.Load().Minigame("festival_drop");

            Assert.That(game.MergeOf(0), Is.EqualTo(1));
            Assert.That(game.MergeOf(game.Pieces.Count - 1), Is.EqualTo(-1));
            Assert.That(game.DropCount, Is.LessThan(game.Pieces.Count));
            for (var i = 1; i < game.Pieces.Count; i++)
            {
                Assert.That(game.ScoreOf(i), Is.GreaterThan(game.ScoreOf(i - 1)), "大きいちびほど点が高い");
            }
        }

        [Test]
        public void いちばん大きいちびは一緒に来た子でいなければあき()
        {
            var game = GameDataFilesTests.Load().Minigame("festival_drop");
            var last = game.Pieces.Count - 1;

            Assert.That(game.CharacterOf(last, "ribbon"), Is.EqualTo("ribbon"));
            Assert.That(game.CharacterOf(last, null), Is.EqualTo("aki"));
            Assert.That(game.CharacterOf(0, "ribbon"), Is.EqualTo("suzu"));
        }

        [Test]
        public void 点数でランクが決まる()
        {
            var game = GameDataFilesTests.Load().Minigame("festival_drop");

            Assert.That(game.RankFor(0).Id, Is.EqualTo("c"));
            Assert.That(game.RankFor(299).Id, Is.EqualTo("c"));
            Assert.That(game.RankFor(300).Id, Is.EqualTo("b"));
            Assert.That(game.RankFor(5000).Id, Is.EqualTo("s"));
        }

        [Test]
        public void 夏祭りの会話は全部ころころちびを遊んで点数で一言が変わる()
        {
            var database = GameDataFilesTests.Load();
            foreach (var id in FestivalDialogues)
            {
                foreach (var (score, rank) in new[] { (0, "c"), (300, "b"), (700, "a"), (1200, "s") })
                {
                    var progress = new GameProgress();
                    var player = new DialoguePlayer(database.Dialogue(id), progress);
                    var guard = 0;
                    while (!player.IsWaitingForMinigame)
                    {
                        Assert.That(player.IsFinished, Is.False, id + " にミニゲームが無い");
                        player.Advance();
                        Assert.That(++guard, Is.LessThan(100));
                    }

                    Assert.That(() => player.Advance(), Throws.InvalidOperationException, "ミニゲームは飛ばせない");
                    var result = player.FinishMinigame(database.Minigame(player.Current.Minigame), score, "mea");

                    Assert.That(result.Rank.Id, Is.EqualTo(rank));
                    Assert.That(progress.Flags.Contains("festival_drop_" + rank), Is.True);
                    Assert.That(player.Current.Id, Is.EqualTo("drop_" + rank), id + "：ランクの一言が出る");
                    player.Advance();
                    Assert.That(player.Current?.Id ?? "", Does.Not.StartWith("drop_"), id + "：ほかのランクの一言は出ない");
                }
            }
        }

        [Test]
        public void ご褒美の好感度は一緒に来た子に入りもう一度遊ぶとランクのフラグが入れ替わる()
        {
            var database = GameDataFilesTests.Load();
            var progress = new GameProgress();
            var game = database.Minigame("festival_drop");

            Play(database, progress, 1200, "nana");
            Assert.That(progress.AffectionOf("nana"), Is.EqualTo(3));
            Assert.That(progress.Flags.Contains("festival_drop_s"), Is.True);

            Play(database, progress, 0, null);
            Assert.That(progress.AffectionOf("nana"), Is.EqualTo(3), "あきと来たときは好感度は入らない");
            Assert.That(progress.Flags.Contains("festival_drop_s"), Is.False);
            Assert.That(progress.Flags.Contains("festival_drop_c"), Is.True);
            Assert.That(game.Ranks.Count, Is.EqualTo(4));
        }

        private static void Play(GameDatabase database, GameProgress progress, int score, string partner)
        {
            var player = new DialoguePlayer(database.Dialogue("dlg_festival_nana"), progress);
            while (!player.IsWaitingForMinigame)
            {
                player.Advance();
            }

            player.FinishMinigame(database.Minigame("festival_drop"), score, partner);
        }

        [Test]
        public void 無いミニゲームを書くと読み込みでエラーになる()
        {
            var database = GameDataFilesTests.Load();
            var node = database.Dialogue("dlg_festival_mea").Find("drop");
            var saved = node.Minigame;
            try
            {
                node.Minigame = "no_such_game";
                Assert.That(() => GameDatabaseLoader.Validate(database), Throws.Exception.With.Message.Contains("no_such_game"));
            }
            finally
            {
                node.Minigame = saved;
            }
        }
    }
}

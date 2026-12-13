using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>夏祭りの、落としてくっつけるミニゲーム（たぬきゲーム）。</summary>
    public class MinigameTests
    {
        private static readonly string[] FestivalDialogues =
        {
            "dlg_festival_mea", "dlg_festival_run", "dlg_festival_inoue", "dlg_festival_nana", "dlg_festival_ribbon", "dlg_summer_festival",
        };

        [Test]
        public void 同じちびがくっつくと1つ大きくなりたぬきが最後()
        {
            var game = GameDataFilesTests.Load().Minigame("tanuki_game");

            Assert.That(game.Name, Is.EqualTo("たぬきゲーム"));
            var order = new string[game.Pieces.Count];
            for (var i = 0; i < order.Length; i++) order[i] = game.Pieces[i].Character;
            Assert.That(order, Is.EqualTo(new[]
            {
                "player", "ribbon", "mea", "inoue", "run", "nana", "aki", "shal", "fly", "edgar", "wafuwafu",
            }), "イベント台本のタブの11人。最後がたぬき");
            for (var i = 1; i < game.Pieces.Count; i++)
                Assert.That(game.Pieces[i].Size, Is.GreaterThan(game.Pieces[i - 1].Size), "大きい順に並ぶ");
            Assert.That(game.MergeOf(0), Is.EqualTo(1));
            Assert.That(game.MergeOf(10), Is.EqualTo(-1), "たぬきはそれ以上くっつかない");
        }

        [Test]
        public void どこまで作れたかでランクが決まる()
        {
            var game = GameDataFilesTests.Load().Minigame("tanuki_game");

            Assert.That(game.RankFor(0).Id, Is.EqualTo("c"));
            Assert.That(game.RankFor(1).Id, Is.EqualTo("c"));
            Assert.That(game.RankFor(5).Id, Is.EqualTo("c"));
            Assert.That(game.RankFor(6).Id, Is.EqualTo("b"), "あきまで");
            Assert.That(game.RankFor(8).Id, Is.EqualTo("a"), "フライまで");
            Assert.That(game.RankFor(9).Id, Is.EqualTo("a"));
            Assert.That(game.RankFor(10).Id, Is.EqualTo("s"), "たぬきまで");
        }

        [Test]
        public void 夏祭りの会話は全部たぬきゲームを遊んでどこまで作れたかで一言が変わる()
        {
            var database = GameDataFilesTests.Load();
            foreach (var id in FestivalDialogues)
            {
                foreach (var (reached, rank) in new[] { (1, "c"), (6, "b"), (8, "a"), (10, "s") })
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
                    var result = player.FinishMinigame(database.Minigame(player.Current.Minigame), reached, "mea");

                    Assert.That(result.Rank.Id, Is.EqualTo(rank));
                    Assert.That(progress.Flags.Contains("tanuki_game_" + rank), Is.True);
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
            var game = database.Minigame("tanuki_game");

            Play(database, progress, 10, "nana");
            Assert.That(progress.AffectionOf("nana"), Is.EqualTo(3));
            Assert.That(progress.Flags.Contains("tanuki_game_s"), Is.True);

            Play(database, progress, 0, null);
            Assert.That(progress.AffectionOf("nana"), Is.EqualTo(3), "あきと来たときは好感度は入らない");
            Assert.That(progress.Flags.Contains("tanuki_game_s"), Is.False);
            Assert.That(progress.Flags.Contains("tanuki_game_c"), Is.True);
            Assert.That(game.Ranks.Count, Is.EqualTo(4));
        }

        [Test]
        public void 一度遊ぶとメニューからいつでも遊べる()
        {
            var session = new Core.GameSession(GameDataFilesTests.Load());
            Assert.That(session.PlayableMinigames(), Is.Empty, "遊ぶ前はメニューに無い");

            Play(session.Database, session.Progress, 0, "mea");

            var list = session.PlayableMinigames();
            Assert.That(list.Count, Is.EqualTo(1));
            Assert.That(list[0].Id, Is.EqualTo("tanuki_game"));
        }

        [Test]
        public void 遊んだ記録は周回しても残る()
        {
            var first = new Core.GameSession(GameDataFilesTests.Load());
            Play(first.Database, first.Progress, 0, null);
            var record = new Core.Save.LastingRecord();
            Assert.That(record.Absorb(first.Progress, first.Database), Is.True, "新しく増えたら true");
            Assert.That(record.Absorb(first.Progress, first.Database), Is.False, "同じものは増えない");

            var saved = Core.Save.LastingRecord.FromJson(record.ToJson());

            var second = new Core.GameSession(first.Database); // はじめから
            Assert.That(second.PlayableMinigames(), Is.Empty, "セーブには残っていない");
            Assert.That(second.PlayableMinigames(saved).Count, Is.EqualTo(1), "周回の記録があればメニューに出る");
            Assert.That(Core.Save.LastingRecord.FromJson(null).PlayedMinigameIds, Is.Empty, "ファイルが無ければ空");
        }

        private static void Play(GameDatabase database, GameProgress progress, int reached, string partner)
        {
            var player = new DialoguePlayer(database.Dialogue("dlg_festival_nana"), progress);
            while (!player.IsWaitingForMinigame)
            {
                player.Advance();
            }

            player.FinishMinigame(database.Minigame("tanuki_game"), reached, partner);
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

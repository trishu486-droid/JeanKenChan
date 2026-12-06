using System.Collections.Generic;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class DialoguePlayerTests
    {
        private static DialogueDef Sample()
        {
            return new DialogueDef("dlg_test", new List<DialogueNode>
            {
                new DialogueNode { Id = "n1", Speaker = "heroine1", Text = "こんにちは。" },
                new DialogueNode
                {
                    Id = "n2",
                    Text = "どう答える？",
                    Choices = new List<DialogueChoice>
                    {
                        new DialogueChoice
                        {
                            Text = "挨拶を返す",
                            Next = "n_good",
                            Effects = new EventEffects
                            {
                                Affection = new Dictionary<string, int> { { "heroine1", 5 } },
                            },
                        },
                        new DialogueChoice
                        {
                            Text = "無視する",
                            Next = "n_bad",
                            Effects = new EventEffects
                            {
                                Affection = new Dictionary<string, int> { { "heroine1", -5 } },
                            },
                        },
                    },
                },
                new DialogueNode { Id = "n_good", Text = "いい雰囲気になった。", IsEnd = true },
                new DialogueNode { Id = "n_bad", Text = "気まずくなった。", IsEnd = true },
            });
        }

        [Test]
        public void 定義順に進み最後で終わる()
        {
            var def = new DialogueDef("dlg_simple", new List<DialogueNode>
            {
                new DialogueNode { Id = "a", Text = "1" },
                new DialogueNode { Id = "b", Text = "2" },
            });
            var player = new DialoguePlayer(def, new GameProgress());

            Assert.That(player.Current.Id, Is.EqualTo("a"));
            player.Advance();
            Assert.That(player.Current.Id, Is.EqualTo("b"));
            player.Advance();
            Assert.That(player.IsFinished, Is.True);
        }

        [Test]
        public void 選択肢で分岐し効果が反映される()
        {
            var progress = new GameProgress();
            var player = new DialoguePlayer(Sample(), progress);

            player.Advance();
            Assert.That(player.IsWaitingForChoice, Is.True);

            player.Choose(0);

            Assert.That(player.Current.Id, Is.EqualTo("n_good"));
            Assert.That(progress.AffectionOf("heroine1"), Is.EqualTo(5));
        }

        [Test]
        public void 間違った選択肢では好感度が下がる()
        {
            var progress = new GameProgress();
            progress.AddAffection("heroine1", 20);
            var player = new DialoguePlayer(Sample(), progress);

            player.Advance();
            player.Choose(1);

            Assert.That(player.Current.Id, Is.EqualTo("n_bad"));
            Assert.That(progress.AffectionOf("heroine1"), Is.EqualTo(15));
        }

        [Test]
        public void 終わりの印がある分岐は次のノードに流れない()
        {
            var player = new DialoguePlayer(Sample(), new GameProgress());

            player.Advance();
            player.Choose(0);

            Assert.That(player.Current.Id, Is.EqualTo("n_good"));
            player.Advance();

            Assert.That(player.IsFinished, Is.True, "n_bad に流れてしまっている");
        }

        [Test]
        public void フラグの条件を満たさないセリフは飛ばす()
        {
            var def = new DialogueDef("dlg_flags", new List<DialogueNode>
            {
                new DialogueNode { Id = "a", Text = "1", FlagsRequired = new[] { "prince_fanclub" } },
                new DialogueNode { Id = "b", Text = "2" },
                new DialogueNode { Id = "c", Text = "3", FlagsForbidden = new[] { "prince_fanclub" } },
                new DialogueNode { Id = "d", Text = "4", FlagsRequired = new[] { "prince_fanclub" }, IsEnd = true },
                new DialogueNode { Id = "e", Text = "流れてはいけない" },
            });

            var plain = new DialoguePlayer(def, new GameProgress());
            Assert.That(plain.Current.Id, Is.EqualTo("b"), "最初のノードも飛ばす");
            plain.Advance();
            Assert.That(plain.Current.Id, Is.EqualTo("c"));
            plain.Advance();
            Assert.That(plain.IsFinished, Is.True, "end のノードを飛ばしたら会話は終わる");

            var progress = new GameProgress();
            progress.Flags.Add("prince_fanclub");
            var fan = new DialoguePlayer(def, progress);
            Assert.That(fan.Current.Id, Is.EqualTo("a"));
            fan.Advance();
            fan.Advance();
            Assert.That(fan.Current.Id, Is.EqualTo("d"), "c は飛ばす");
            fan.Advance();
            Assert.That(fan.IsFinished, Is.True);
        }

        [Test]
        public void 選択肢待ちでAdvanceを呼ぶと例外()
        {
            var player = new DialoguePlayer(Sample(), new GameProgress());
            player.Advance();

            Assert.That(() => player.Advance(), Throws.InvalidOperationException);
            Assert.That(() => player.Choose(5), Throws.InstanceOf<System.ArgumentOutOfRangeException>());
        }
    }
}

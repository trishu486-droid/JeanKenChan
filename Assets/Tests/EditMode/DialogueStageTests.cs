using JeanKenChan.Core.Dialogue;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class DialogueStageTests
    {
        private static DialogueNode Line(string speaker, string expression = null)
        {
            return new DialogueNode { Speaker = speaker, Expression = expression, Text = "…" };
        }

        [Test]
        public void 最初は誰の立ち絵も出ていない()
        {
            var stage = new DialogueStage();

            Assert.That(stage.PortraitCharacterId, Is.Null);
            Assert.That(stage.PortraitExpression, Is.Null);
        }

        [Test]
        public void 主人公以外が話すとその人の立ち絵になる()
        {
            var stage = new DialogueStage();

            stage.Show(Line("aki", "grin"));

            Assert.That(stage.PortraitCharacterId, Is.EqualTo("aki"));
            Assert.That(stage.PortraitExpression, Is.EqualTo("grin"));
            Assert.That(stage.SpeakerId, Is.EqualTo("aki"));
            Assert.That(stage.PlayerFaceExpression, Is.Null);
        }

        [Test]
        public void 主人公が話しても立ち絵はそのままで顔アイコンが出る()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", "grin"));

            stage.Show(Line("player", "shock"));

            Assert.That(stage.PortraitCharacterId, Is.EqualTo("aki"));
            Assert.That(stage.PortraitExpression, Is.EqualTo("grin"));
            Assert.That(stage.SpeakerId, Is.EqualTo("player"));
            Assert.That(stage.PlayerFaceExpression, Is.EqualTo("shock"));
        }

        [Test]
        public void ナレーションでは立ち絵はそのままで話し手が消える()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", "serious"));

            stage.Show(Line(null));

            Assert.That(stage.IsNarration, Is.True);
            Assert.That(stage.PortraitCharacterId, Is.EqualTo("aki"));
            Assert.That(stage.PlayerFaceExpression, Is.Null);
        }

        [Test]
        public void 表情の指定が無ければ直前の表情を引き継ぐ()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", "serious"));
            stage.Show(Line("player", "shock"));

            stage.Show(Line("aki"));
            Assert.That(stage.PortraitExpression, Is.EqualTo("serious"));

            stage.Show(Line("player"));
            Assert.That(stage.PlayerFaceExpression, Is.EqualTo("shock"));
        }

        [Test]
        public void 初登場で表情の指定が無ければ通常顔()
        {
            var stage = new DialogueStage();

            stage.Show(Line("ribbon"));
            stage.Show(Line("player"));

            Assert.That(stage.PortraitExpression, Is.EqualTo(DialogueStage.DefaultExpression));
            Assert.That(stage.PlayerFaceExpression, Is.EqualTo(DialogueStage.DefaultExpression));
        }

        [Test]
        public void 立ち絵を消しても表情の記憶は残る()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", "smile"));

            stage.ClearPortrait();
            Assert.That(stage.PortraitCharacterId, Is.Null);

            stage.Show(Line("aki"));
            Assert.That(stage.PortraitExpression, Is.EqualTo("smile"));
        }

        [Test]
        public void 背景が変わるノードでは前の場面の立ち絵を消す()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", "smile"));

            stage.Show(new DialogueNode { Id = "n1", Text = "その夜。", Background = "denkigai_night" });
            Assert.That(stage.PortraitCharacterId, Is.Null);

            stage.Show(new DialogueNode { Id = "n2", Speaker = "yankee", Text = "おい。", Background = "denkigai_night" });
            Assert.That(stage.PortraitCharacterId, Is.EqualTo("yankee"), "背景と同じノードで話す人は出す");
        }

        [Test]
        public void 元カノは立ち絵を出さずに名前と文だけ()
        {
            var stage = new DialogueStage();
            stage.Show(Line("ex_girlfriend"));

            Assert.That(stage.PortraitCharacterId, Is.Null);
            Assert.That(stage.SpeakerId, Is.EqualTo("ex_girlfriend"));
            Assert.That(stage.IsNarration, Is.False);
        }
    }
}

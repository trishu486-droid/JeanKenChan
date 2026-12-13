using System.Linq;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Data.Json;
using JeanKenChan.Core.Dialogue;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>立ち絵を2〜3人並べる（"cast"。2026-12-13）。</summary>
    public class DialogueCastTests
    {
        private static DialogueNode Line(string speaker, string expression = null, params string[] cast)
        {
            return new DialogueNode
            {
                Speaker = speaker, Expression = expression, Text = "…",
                Cast = cast.Length == 0 ? null : cast,
            };
        }

        private static string Dims(DialogueStage stage) =>
            string.Join(",", stage.Cast.Select(m => m.Id + (m.IsDimmed ? "-" : "+")));

        [Test]
        public void 並べた人のうち話している人だけ明るい()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", "grin", "aki", "shalu"));

            Assert.That(stage.HasCast, Is.True);
            Assert.That(stage.PortraitCharacterId, Is.Null);
            Assert.That(Dims(stage), Is.EqualTo("aki+,shalu-"));
            Assert.That(stage.Cast[0].Expression, Is.EqualTo("grin"));
            Assert.That(stage.Cast[1].Expression, Is.EqualTo("normal"));

            stage.Show(Line("shalu", "smile"));
            Assert.That(Dims(stage), Is.EqualTo("aki-,shalu+"));
            Assert.That(stage.Cast[0].Expression, Is.EqualTo("grin"));
            Assert.That(stage.Cast[1].Expression, Is.EqualTo("smile"));
        }

        [Test]
        public void 並びに表情を書くとその表情で並ぶ()
        {
            var stage = new DialogueStage();
            stage.Show(Line("shalu", null, "mea:casual_smile", "shalu"));

            Assert.That(stage.Cast[0].Id, Is.EqualTo("mea"));
            Assert.That(stage.Cast[0].Expression, Is.EqualTo("casual_smile"));

            stage.Show(Line("mea"));
            Assert.That(stage.Cast[0].Expression, Is.EqualTo("casual_smile"));
        }

        [Test]
        public void 主人公とお知らせと名前の無い声のときは全員明るい()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", null, "aki", "shalu", "mea"));
            stage.Show(Line("player"));
            Assert.That(Dims(stage), Is.EqualTo("aki+,shalu+,mea+"));

            stage.Show(Line("mea"));
            stage.Show(new DialogueNode { IsNotice = true, Text = "…" });
            Assert.That(Dims(stage), Is.EqualTo("aki+,shalu+,mea+"));

            stage.Show(Line("mea"));
            stage.Show(Line("crowd"));
            Assert.That(Dims(stage), Is.EqualTo("aki+,shalu+,mea+"));
        }

        [Test]
        public void 並びから外された人は立ち去る()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", null, "aki", "shalu"));
            stage.Show(Line("shalu", null, "shalu"));

            Assert.That(stage.CastLeaving, Is.EqualTo(new[] { "aki" }));
            Assert.That(Dims(stage), Is.EqualTo("shalu+"));

            stage.Show(Line("shalu"));
            Assert.That(stage.CastLeaving, Is.Empty);
        }

        [Test]
        public void 一人で出ていた人を並びに入れなければ立ち去る()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki"));
            stage.Show(Line("shalu", null, "shalu", "mea"));

            Assert.That(stage.CastLeaving, Is.EqualTo(new[] { "aki" }));
        }

        [Test]
        public void 空の並びで一人ずつに戻る()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", null, "aki", "shalu"));
            stage.Show(new DialogueNode { Speaker = "aki", Text = "…", Cast = new string[0] });

            Assert.That(stage.HasCast, Is.False);
            Assert.That(stage.CastLeaving, Is.EqualTo(new[] { "aki", "shalu" }));
            Assert.That(stage.PortraitCharacterId, Is.EqualTo("aki"));
        }

        [Test]
        public void 場面転換と電話で並びは消える()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", null, "aki", "shalu"));
            stage.Show(new DialogueNode { Speaker = "player", Text = "…", Background = "room" });
            Assert.That(stage.HasCast, Is.False);

            stage.Show(Line("aki", null, "aki", "shalu"));
            stage.Show(new DialogueNode { Speaker = "mea", Text = "…", Call = "mea" });
            Assert.That(stage.HasCast, Is.False);
        }

        [Test]
        public void 並んでいない人が話したら並びをやめてその人を出す()
        {
            var stage = new DialogueStage();
            stage.Show(Line("aki", null, "aki", "shalu"));
            stage.Show(Line("mea", "smile"));

            Assert.That(stage.CastBroken, Is.True);
            Assert.That(stage.HasCast, Is.False);
            Assert.That(stage.PortraitCharacterId, Is.EqualTo("mea"));
        }

        [Test]
        public void 並びは3人までで立ち絵のある人だけ()
        {
            Assert.That(() => Load("[\"aki\", \"shalu\", \"mea\", \"nana\"]"), Throws.TypeOf<DataLoadException>());
            Assert.That(() => Load("[\"aki\", \"aki\"]"), Throws.TypeOf<DataLoadException>());
            Assert.That(() => Load("[\"aki:grin\", \"aki\"]"), Throws.TypeOf<DataLoadException>());
            Assert.That(() => Load("[\"player:smile\"]"), Throws.TypeOf<DataLoadException>());
            Assert.That(() => Load("[\"aki\", \"player\"]"), Throws.TypeOf<DataLoadException>());
            Assert.That(() => Load("[\"aki\", \"crowd\"]"), Throws.TypeOf<DataLoadException>());
            Assert.That(Load("[\"aki\", \"shalu\"]").Nodes[0].Cast, Is.EqualTo(new[] { "aki", "shalu" }));
            Assert.That(Load("[]").Nodes[0].Cast, Is.Empty);
        }

        [Test]
        public void 台本の並びに書きもれが無い()
        {
            var database = GameDataFilesTests.Load();
            foreach (var dialogue in database.DialogueList)
            {
                var stage = new DialogueStage();
                foreach (var node in dialogue.Nodes)
                {
                    stage.Show(node);
                    Assert.That(stage.CastBroken, Is.False, dialogue.Id + " " + node.Id + "：並んでいない人が話している");
                }
            }
        }

        private static DialogueDef Load(string cast)
        {
            var json = "{\"id\":\"d\",\"nodes\":[{\"id\":\"n1\",\"speaker\":\"aki\",\"text\":\"…\",\"cast\":" + cast + ",\"end\":true}]}";
            return DataMappers.Dialogue(JsonParser.Parse(json, "test"), "test");
        }
    }
}

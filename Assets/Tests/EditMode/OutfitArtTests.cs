using System.IO;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>服違いの立ち絵（なーちゃんの入院着など）を、その場面の会話で使っているか。</summary>
    public class OutfitArtTests
    {
        [Test]
        public void 病室のなーちゃんは入院着の絵で出る()
        {
            var database = GameDataFilesTests.Load();
            var characters = Directory.GetParent(GameDataFilesTests.FindDataDirectory()).Parent.FullName;
            characters = Path.Combine(characters, "Art", "Characters", "nana");
            var count = 0;
            foreach (var dialogue in database.Dialogues.Values)
            {
                string background = null;
                foreach (var node in dialogue.Nodes)
                {
                    background = node.Background ?? background;
                    if (node.Speaker != "nana" || background != "hospital_room")
                    {
                        continue;
                    }

                    var where = dialogue.Id + " " + node.Id;
                    Assert.That(node.Expression, Does.StartWith("hospital_"), where);
                    Assert.That(File.Exists(Path.Combine(characters, "nana_" + node.Expression + ".png")), Is.True, where);
                    count++;
                }
            }

            Assert.That(count, Is.GreaterThan(0));
        }
    }
}

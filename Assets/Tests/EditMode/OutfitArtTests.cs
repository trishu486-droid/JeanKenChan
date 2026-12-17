using System.IO;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>服違いの立ち絵（なーちゃんの入院着など）を、その場面の会話で使っているか。病室では入院着か、すぴかの衣装。</summary>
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
                    Assert.That(node.Expression, Does.StartWith("hospital_").Or.StartWith("spika_"), where);
                    Assert.That(File.Exists(Path.Combine(characters, "nana_" + node.Expression + ".png")), Is.True, where);
                    count++;
                }
            }

            Assert.That(count, Is.GreaterThan(0));
        }

        /// <summary>デート・屋敷の外・独り立ちのあとの会話のめあは私服。お店・お屋敷の中・決着の場面はいつもの服。</summary>
        private static readonly string[] MeaCasualDialogues =
        {
            "dlg_mea_bruise", "dlg_mea_dog", "dlg_mea_date_call", "dlg_mea_date_river",
            "dlg_mea_master", "dlg_mea_mother", "dlg_epilogue_mea_true",
        };

        [Test]
        public void 店の外のめあは私服の絵で出る()
        {
            var database = GameDataFilesTests.Load();
            var characters = Directory.GetParent(GameDataFilesTests.FindDataDirectory()).Parent.FullName;
            characters = Path.Combine(characters, "Art", "Characters", "mea");
            var ids = new System.Collections.Generic.List<string>(MeaCasualDialogues);
            foreach (var id in database.Dialogues.Keys)
            {
                // デートの小さいイベントのめあも、全部私服
                if (id.StartsWith("dlg_date_mea_", System.StringComparison.Ordinal))
                {
                    ids.Add(id);
                }
            }

            Assert.That(ids.Count, Is.GreaterThan(MeaCasualDialogues.Length));
            foreach (var id in ids)
            {
                Assert.That(database.Dialogues.ContainsKey(id), Is.True, id);
                var count = 0;
                foreach (var node in database.Dialogues[id].Nodes)
                {
                    if (node.Speaker != "mea")
                    {
                        continue;
                    }

                    var where = id + " " + node.Id;
                    // 海の水着（swim_。2026-12-17）は、絵ができるまで無くてよい
                    if (id == "dlg_date_mea_beach" && node.Expression.StartsWith("swim_", System.StringComparison.Ordinal))
                    {
                        continue;
                    }

                    Assert.That(node.Expression, Does.StartWith("casual_"), where);
                    Assert.That(File.Exists(Path.Combine(characters, "mea_" + node.Expression + ".png")), Is.True, where);
                    count++;
                }

                Assert.That(count, Is.GreaterThan(0), id);
            }
        }
    }
}

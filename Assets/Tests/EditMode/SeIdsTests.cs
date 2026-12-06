using System.IO;
using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class SeIdsTests
    {
        [Test]
        public void 技の音は手とスロットで決まる()
        {
            Assert.That(SeIds.Attack(Hand.Gu, WeaponSlot.Main), Is.EqualTo(SeIds.GuMain));
            Assert.That(SeIds.Attack(Hand.Gu, WeaponSlot.Sub), Is.EqualTo(SeIds.GuSub));
            Assert.That(SeIds.Attack(Hand.Choki, WeaponSlot.Main), Is.EqualTo(SeIds.ChokiMain));
            Assert.That(SeIds.Attack(Hand.Choki, WeaponSlot.Sub), Is.EqualTo(SeIds.ChokiSub));
            Assert.That(SeIds.Attack(Hand.Choki, WeaponSlot.Special), Is.EqualTo(SeIds.ChokiSpecial));
        }

        [Test]
        public void グーとパーのスペシャルとパーのメインとサブは同じ音()
        {
            Assert.That(SeIds.Attack(Hand.Gu, WeaponSlot.Special), Is.EqualTo(SeIds.GuPaSpecial));
            Assert.That(SeIds.Attack(Hand.Pa, WeaponSlot.Special), Is.EqualTo(SeIds.GuPaSpecial));
            Assert.That(SeIds.Attack(Hand.Pa, WeaponSlot.Main), Is.EqualTo(SeIds.PaMainSub));
            Assert.That(SeIds.Attack(Hand.Pa, WeaponSlot.Sub), Is.EqualTo(SeIds.PaMainSub));
        }

        [Test]
        public void 効果音と背景の音のファイルが全部ある()
        {
            var assets = Directory.GetParent(GameDataFilesTests.FindDataDirectory()).Parent.FullName;
            foreach (var id in SeIds.All)
            {
                Assert.That(File.Exists(Path.Combine(assets, "Audio", "SE", id + ".wav")), Is.True, id);
            }

            foreach (var id in SeIds.Ambience)
            {
                Assert.That(File.Exists(Path.Combine(assets, "Audio", "Ambience", id + ".ogg")), Is.True, id);
            }

            Assert.That(SeIds.All.Distinct().Count(), Is.EqualTo(SeIds.All.Count));
        }

        [Test]
        public void 会話の効果音はノードに書ける()
        {
            var source = new MemoryDataSource()
                .Add("dialogues/dlg_a.json", @"{ ""id"": ""dlg_a"", ""nodes"": [
                    { ""id"": ""n1"", ""text"": ""雨。"", ""ambience"": ""amb_prologue_rain"" },
                    { ""id"": ""n2"", ""text"": ""ばたり。"", ""se"": ""se_fall"", ""ambience"": ""none"" },
                    { ""id"": ""n3"", ""text"": ""……。"" } ] }");
            var dialogue = GameDatabaseLoader.Load(source).Dialogues["dlg_a"];

            Assert.That(dialogue.Nodes[0].Ambience, Is.EqualTo(SeIds.PrologueRain));
            Assert.That(dialogue.Nodes[0].Se, Is.Null);
            Assert.That(dialogue.Nodes[1].Se, Is.EqualTo(SeIds.Fall));
            Assert.That(dialogue.Nodes[1].Ambience, Is.EqualTo(SeIds.AmbienceStop));
            Assert.That(dialogue.Nodes[2].Se, Is.Null);
            Assert.That(dialogue.Nodes[2].Ambience, Is.Null);
        }

        [Test]
        public void 無い効果音の書き間違いは読み込みで分かる()
        {
            var bad = new MemoryDataSource()
                .Add("dialogues/dlg_a.json", @"{ ""id"": ""dlg_a"", ""nodes"": [ { ""id"": ""n1"", ""text"": ""あ"", ""se"": ""se_fal"" } ] }");
            Assert.That(() => GameDatabaseLoader.Load(bad), Throws.InstanceOf<DataLoadException>());

            var badAmbience = new MemoryDataSource()
                .Add("dialogues/dlg_a.json", @"{ ""id"": ""dlg_a"", ""nodes"": [ { ""id"": ""n1"", ""text"": ""あ"", ""ambience"": ""rain"" } ] }");
            Assert.That(() => GameDatabaseLoader.Load(badAmbience), Throws.InstanceOf<DataLoadException>());
        }
    }
}

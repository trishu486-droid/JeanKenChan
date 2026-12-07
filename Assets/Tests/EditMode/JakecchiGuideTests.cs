using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>会話のノードに書くジャケッチの案内（"jakecchiGuide"。2026-12-07）。</summary>
    public class JakecchiGuideTests
    {
        private static GameDatabase Load(string node)
        {
            return GameDatabaseLoader.Load(new MemoryDataSource()
                .Add("weapons.json", @"[ { ""id"": ""wp_choki_cut"", ""hand"": ""choki"", ""slot"": ""main"", ""name"": ""カット"", ""power"": 10 } ]")
                .Add("abilities.json", @"[ { ""id"": ""ab_okawari"", ""name"": ""おかわり"", ""trigger"": ""criticalUp"", ""amount"": 5 } ]")
                .Add("characters.json", @"[ { ""id"": ""aki"", ""name"": ""あき"" }, { ""id"": ""ribbon"", ""name"": ""りぼん"" } ]")
                .Add("dialogues/dlg_tutorial.json", @"{ ""id"": ""dlg_tutorial"", ""nodes"": [ " + node + @", { ""id"": ""n2"", ""speaker"": ""aki"", ""text"": ""よし。"" } ] }"));
        }

        [Test]
        public void 案内は歩ごとにやることと一言を読む()
        {
            var database = Load(@"{ ""id"": ""n1"", ""speaker"": ""aki"", ""text"": ""開いてみろ。"", ""jakecchiGuide"": [
              { ""task"": ""charm"", ""text"": ""まずチャームだ。"" },
              { ""task"": ""art"", ""hand"": ""choki"", ""slot"": ""sub"", ""speaker"": ""ribbon"" },
              { ""task"": ""art"" },
              { ""task"": ""close"" }
            ] }");

            var node = database.Dialogue("dlg_tutorial").Find("n1");
            Assert.That(node.HasJakecchiGuide, Is.True);
            var guide = node.JakecchiGuide;
            Assert.That(guide.Count, Is.EqualTo(4));
            Assert.That(guide[0].Task, Is.EqualTo(JakecchiGuideTask.Charm));
            Assert.That(guide[0].Text, Is.EqualTo("まずチャームだ。"));
            Assert.That(guide[0].Speaker, Is.EqualTo("aki"));
            Assert.That(guide[1].Task, Is.EqualTo(JakecchiGuideTask.Art));
            Assert.That(guide[1].Hand, Is.EqualTo(Hand.Choki));
            Assert.That(guide[1].Slot, Is.EqualTo(WeaponSlot.Sub));
            Assert.That(guide[1].Speaker, Is.EqualTo("ribbon"));
            Assert.That(guide[1].Text, Is.Null);
            Assert.That(guide[2].Hand, Is.EqualTo(Hand.Gu), "省くとグー");
            Assert.That(guide[2].Slot, Is.EqualTo(WeaponSlot.Main), "省くとメイン");
            Assert.That(guide[3].Task, Is.EqualTo(JakecchiGuideTask.Close));
        }

        [Test]
        public void 書かなければ案内は無い()
        {
            var node = Load(@"{ ""id"": ""n1"", ""text"": ""ふつうのセリフ。"" }").Dialogue("dlg_tutorial").Find("n1");
            Assert.That(node.HasJakecchiGuide, Is.False);
        }

        [Test]
        public void やることの書きまちがいはエラー()
        {
            Assert.That(() => Load(@"{ ""id"": ""n1"", ""jakecchiGuide"": [ { ""task"": ""equip"" } ] }"),
                Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 手と枠はアーツの歩にだけ書ける()
        {
            Assert.That(() => Load(@"{ ""id"": ""n1"", ""jakecchiGuide"": [ { ""task"": ""charm"", ""hand"": ""gu"" } ] }"),
                Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 選択肢のあるノードには書けない()
        {
            Assert.That(() => Load(@"{ ""id"": ""n1"", ""text"": ""どうする？"", ""choices"": [ { ""text"": ""うん"" } ], ""jakecchiGuide"": [ { ""task"": ""charm"" } ] }"),
                Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 選んでほしいものと一言を書ける_アーツの手と枠はアーツに合わせる()
        {
            var guide = Load(@"{ ""id"": ""n1"", ""jakecchiGuide"": [
              { ""task"": ""charm"", ""id"": ""ab_okawari"", ""selectText"": ""おかわりを選べ"", ""doneText"": ""よし！"" },
              { ""task"": ""art"", ""id"": ""wp_choki_cut"" }
            ] }").Dialogue("dlg_tutorial").Find("n1").JakecchiGuide;

            Assert.That(guide[0].Id, Is.EqualTo("ab_okawari"));
            Assert.That(guide[0].SelectText, Is.EqualTo("おかわりを選べ"));
            Assert.That(guide[0].DoneText, Is.EqualTo("よし！"));
            Assert.That(guide[1].Hand, Is.EqualTo(Hand.Choki), "カットの手");
            Assert.That(guide[1].Slot, Is.EqualTo(WeaponSlot.Main));
        }

        [Test]
        public void 無いものや入らない枠を書くとエラー()
        {
            Assert.That(() => Load(@"{ ""id"": ""n1"", ""jakecchiGuide"": [ { ""task"": ""charm"", ""id"": ""ab_none"" } ] }"),
                Throws.InstanceOf<DataLoadException>());
            Assert.That(() => Load(@"{ ""id"": ""n1"", ""jakecchiGuide"": [ { ""task"": ""art"", ""id"": ""wp_choki_cut"", ""hand"": ""gu"" } ] }"),
                Throws.InstanceOf<DataLoadException>());
            Assert.That(() => Load(@"{ ""id"": ""n1"", ""jakecchiGuide"": [ { ""task"": ""close"", ""doneText"": ""x"" } ] }"),
                Throws.InstanceOf<DataLoadException>());
        }
    }
}

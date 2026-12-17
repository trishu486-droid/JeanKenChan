using System.IO;
using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>バトル中の相手の顔とひとこと（enemies.json の "barks"。2026-12-17）。</summary>
    public class BattleBarkTests
    {
        private static GameDatabase Load(string barks)
        {
            return GameDatabaseLoader.Load(new MemoryDataSource()
                .Add("weapons.json", @"[
                  { ""id"": ""wp_gu_jab"", ""hand"": ""gu"", ""slot"": ""main"", ""name"": ""ジャブ"", ""cost"": 2, ""power"": 10 }
                ]")
                .Add("enemies.json", @"[
                  { ""id"": ""en_yankee_rival"", ""name"": ""ヤンキー"", ""maxHp"": 30, ""hands"": { ""gu"": { ""level"": 1 } }, ""deck"": [""wp_gu_jab""] " + barks + @" }
                ]"));
        }

        private static BarkPlanner Planner(string barks, BarkFrequency frequency, params int[] randoms)
        {
            var enemy = Load(barks).Enemy("en_yankee_rival");
            return new BarkPlanner(enemy, new QueuedRandom(randoms), frequency);
        }

        private const string Full = @", ""barkCharacter"": ""yankee"",
          ""barkFaces"": { ""hurt"": ""angry"" },
          ""barks"": {
            ""start"": [""来いよ。""],
            ""hit"": [""へっ。"", ""どうした。""],
            ""hurt"": [""ってえ。""],
            ""draw"": [""ちっ。""],
            ""special"": [{ ""text"": ""これで終わりだ！"", ""face"": ""grin"" }],
            ""pinch"": [""まだだ……！""],
            ""win"": [""出直してこい。""],
            ""lose"": [""くそ。""]
          }";

        [Test]
        public void ひとことと表情と顔のキャラを読む()
        {
            var enemy = Load(Full).Enemy("en_yankee_rival");
            Assert.That(enemy.Barks.For(BarkSituation.Hit).Select(l => l.Text), Is.EqualTo(new[] { "へっ。", "どうした。" }));
            Assert.That(enemy.Barks.For(BarkSituation.Special)[0].Face, Is.EqualTo("grin"));
            Assert.That(BattleBarks.CharacterIdOf(enemy), Is.EqualTo("yankee"));
        }

        [Test]
        public void 書かなければひとことは無く_顔のキャラはIDからen_を取ったもの()
        {
            var enemy = Load(string.Empty).Enemy("en_yankee_rival");
            Assert.That(enemy.Barks.IsEmpty, Is.True);
            Assert.That(BattleBarks.CharacterIdOf(enemy), Is.EqualTo("yankee_rival"));
            Assert.That(new BarkPlanner(enemy, new QueuedRandom(0)).Begin(), Is.Null);
        }

        [Test]
        public void 場面の名前のまちがいはエラー()
        {
            Assert.That(() => Load(@", ""barks"": { ""attack"": [""おら。""] }"), Throws.InstanceOf<DataLoadException>());
            Assert.That(() => Load(@", ""barkFaces"": { ""attack"": ""angry"" }"), Throws.InstanceOf<DataLoadException>());
            Assert.That(() => Load(@", ""barks"": { ""hit"": [""""] }"), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 表情は行_相手の場面_場面の決まり_normalの順()
        {
            var planner = Planner(Full, BarkFrequency.EveryTurn, 0, 0, 0);
            var special = planner.AfterTurn(JankenOutcome.Lose, true, 30, BattleStatus.InProgress);
            Assert.That(special.Situation, Is.EqualTo(BarkSituation.Special));
            Assert.That(special.FaceCandidates.First(), Is.EqualTo("grin"));
            Assert.That(special.FaceCandidates.Last(), Is.EqualTo("normal"));
            Assert.That(special.CharacterId, Is.EqualTo("yankee"));

            var hurt = planner.AfterTurn(JankenOutcome.Win, false, 25, BattleStatus.InProgress);
            Assert.That(hurt.Text, Is.EqualTo("ってえ。"));
            Assert.That(hurt.FaceCandidates.First(), Is.EqualTo("angry"));
        }

        [Test]
        public void 場面はターンの結果から決まり_ピンチは1回だけ()
        {
            var planner = Planner(Full, BarkFrequency.EveryTurn, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            Assert.That(planner.Begin().Text, Is.EqualTo("来いよ。"));
            Assert.That(planner.AfterTurn(JankenOutcome.Draw, false, 30, BattleStatus.InProgress).Situation, Is.EqualTo(BarkSituation.Draw));
            Assert.That(planner.AfterTurn(JankenOutcome.Lose, false, 30, BattleStatus.InProgress).Situation, Is.EqualTo(BarkSituation.Hit));
            Assert.That(planner.AfterTurn(JankenOutcome.Win, false, 10, BattleStatus.InProgress).Situation, Is.EqualTo(BarkSituation.Pinch));
            Assert.That(planner.AfterTurn(JankenOutcome.Win, false, 5, BattleStatus.InProgress).Situation, Is.EqualTo(BarkSituation.Hurt));
            Assert.That(planner.AfterTurn(JankenOutcome.Win, false, 0, BattleStatus.PlayerWin).Situation, Is.EqualTo(BarkSituation.Lose));
            Assert.That(Planner(Full, BarkFrequency.EveryTurn, 0)
                .AfterTurn(JankenOutcome.Lose, false, 30, BattleStatus.EnemyWin).Situation, Is.EqualTo(BarkSituation.Win));
            Assert.That(Planner(Full, BarkFrequency.EveryTurn, 0)
                .AfterTurn(JankenOutcome.Draw, false, 0, BattleStatus.DoubleKnockOut).Situation, Is.EqualTo(BarkSituation.Lose));
        }

        [Test]
        public void 同じひとことは続けて出さない()
        {
            // 乱数が2回とも0でも、2回目は別のひとことになる
            var planner = Planner(Full, BarkFrequency.EveryTurn, 0, 0, 0);
            var first = planner.AfterTurn(JankenOutcome.Lose, false, 30, BattleStatus.InProgress).Text;
            var second = planner.AfterTurn(JankenOutcome.Lose, false, 30, BattleStatus.InProgress).Text;
            Assert.That(second, Is.Not.EqualTo(first));
        }

        [Test]
        public void 大事な場面だけなら勝ち負けあいこは出さない()
        {
            var planner = Planner(Full, BarkFrequency.KeyMoments, 0, 0, 0);
            Assert.That(planner.AfterTurn(JankenOutcome.Lose, false, 30, BattleStatus.InProgress), Is.Null);
            Assert.That(planner.AfterTurn(JankenOutcome.Draw, false, 30, BattleStatus.InProgress), Is.Null);
            Assert.That(planner.AfterTurn(JankenOutcome.Lose, true, 30, BattleStatus.InProgress), Is.Not.Null);
        }

        [Test]
        public void ときどきは2回続けて休んだら出し_2回続けて出したら休む()
        {
            // 1を引くと休み、0を引くと出す
            var rest = Planner(Full, BarkFrequency.Sometimes, 1, 1, 0);
            Assert.That(rest.AfterTurn(JankenOutcome.Draw, false, 30, BattleStatus.InProgress), Is.Null);
            Assert.That(rest.AfterTurn(JankenOutcome.Draw, false, 30, BattleStatus.InProgress), Is.Null);
            Assert.That(rest.AfterTurn(JankenOutcome.Draw, false, 30, BattleStatus.InProgress), Is.Not.Null);

            var talk = Planner(Full, BarkFrequency.Sometimes, 0, 0, 0, 0, 0);
            Assert.That(talk.AfterTurn(JankenOutcome.Draw, false, 30, BattleStatus.InProgress), Is.Not.Null);
            Assert.That(talk.AfterTurn(JankenOutcome.Draw, false, 30, BattleStatus.InProgress), Is.Not.Null);
            Assert.That(talk.AfterTurn(JankenOutcome.Draw, false, 30, BattleStatus.InProgress), Is.Null);

            // 決着はいつも出る
            Assert.That(Planner(Full, BarkFrequency.Sometimes, 1, 0)
                .AfterTurn(JankenOutcome.Win, false, 0, BattleStatus.PlayerWin), Is.Not.Null);
        }
        [Test]
        public void 同梱データ_相手はみんなはじめと決着のひとことがあり_書いた表情の絵がある()
        {
            var database = GameDataFilesTests.Load();
            var characters = Path.Combine(GameDataFilesTests.FindDataDirectory(), "..", "..", "Art", "Characters");
            foreach (var enemy in database.EnemyList)
            {
                if (enemy.Id == "en_nana_cup")
                {
                    // 操作キャラ（playAs）だけで使う。相手にはならない
                    continue;
                }

                foreach (var situation in new[] { BarkSituation.Start, BarkSituation.Win, BarkSituation.Lose })
                {
                    Assert.That(enemy.Barks.For(situation), Is.Not.Empty, enemy.Id + " の " + BattleBarks.NameOf(situation));
                }

                var character = BattleBarks.CharacterIdOf(enemy);
                var folder = Path.Combine(characters, character);
                Assert.That(File.Exists(Path.Combine(folder, character + "_chibi.png")), enemy.Id + " の顔のキャラ " + character + " の絵がありません。");

                var written = enemy.Barks.Faces.Values
                    .Concat(enemy.Barks.Lines.Values.SelectMany(lines => lines).Select(line => line.Face))
                    .Where(face => face != null);
                foreach (var face in written)
                {
                    Assert.That(File.Exists(Path.Combine(folder, character + "_" + face + ".png")), enemy.Id + " の表情 " + face + " の絵がありません。");
                }
            }
        }
    }
}

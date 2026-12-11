using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class GameDatabaseLoaderTests
    {
        private static MemoryDataSource MinimumSource()
        {
            return new MemoryDataSource()
                .Add("weapons.json", @"[
                  { ""id"": ""wp_gu_jab"", ""hand"": ""gu"", ""slot"": ""main"", ""name"": ""ジャブ"",
                    ""cost"": 2, ""power"": 10 },
                  { ""id"": ""wp_choki_bind"", ""hand"": ""choki"", ""slot"": ""sub"", ""name"": ""しばり縫い"",
                    ""cost"": 5, ""power"": 12, ""cooldown"": 3,
                    ""effects"": [ { ""type"": ""sealHand"", ""duration"": 1 } ] }
                ]")
                .Add("places.json", @"[
                  { ""id"": ""gym"", ""name"": ""ジム"", ""timeSlots"": [""day"", ""night""],
                    ""gain"": { ""cost"": 1 } },
                  { ""id"": ""boxing_gym"", ""name"": ""ボクシングジム"", ""trainsHand"": ""gu"",
                    ""gain"": { ""exp"": 6, ""critical"": 2 } }
                ]")
                .Add("events.json", @"[
                  { ""id"": ""ev_a"", ""type"": ""romance"", ""heroine"": ""heroine1"", ""place"": ""gym"",
                    ""timeSlot"": ""night"", ""dayMin"": 3, ""dayMax"": 20, ""priority"": 10,
                    ""dialogueId"": ""dlg_a"",
                    ""conditions"": { ""flagsForbidden"": [""met_heroine1""] },
                    ""effects"": { ""setFlags"": [""met_heroine1""], ""unlockAffectionMeter"": ""heroine1"",
                                   ""grantWeapons"": [""wp_gu_jab""] } }
                ]")
                .Add("enemies.json", @"[
                  { ""id"": ""en_yankee"", ""name"": ""ヤンキー"", ""maxHp"": 60,
                    ""hands"": { ""gu"": { ""level"": 2 } }, ""critical"": 15, ""deck"": [""wp_gu_jab""] }
                ]")
                .Add("dialogues/dlg_a.json", @"{
                  ""id"": ""dlg_a"",
                  ""nodes"": [
                    { ""id"": ""n1"", ""speaker"": ""heroine1"", ""text"": ""こんにちは。"" },
                    { ""id"": ""n2"", ""text"": ""どうする？"", ""choices"": [
                      { ""text"": ""挨拶する"", ""next"": ""n1"", ""effects"": { ""affection"": { ""heroine1"": 5 } } }
                    ] }
                  ]
                }");
        }

        [Test]
        public void 一式を読み込める()
        {
            var database = GameDatabaseLoader.Load(MinimumSource());

            Assert.That(database.Weapons.Count, Is.EqualTo(2));
            Assert.That(database.Weapon("wp_gu_jab").Hand, Is.EqualTo(Hand.Gu));
            Assert.That(database.Weapon("wp_gu_jab").Slot, Is.EqualTo(WeaponSlot.Main));
            Assert.That(database.Weapon("wp_choki_bind").Cooldown, Is.EqualTo(3));
            Assert.That(database.Weapon("wp_choki_bind").Effects[0].Type, Is.EqualTo(WeaponEffectType.SealHand));
            Assert.That(database.Place("boxing_gym").TrainsHand, Is.EqualTo(Hand.Gu));
            Assert.That(database.Place("gym").TrainsHand, Is.Null);
            Assert.That(database.Dialogue("dlg_a").Nodes.Count, Is.EqualTo(2));

            var def = database.Events["ev_a"];
            Assert.That(def.TimeSlot, Is.EqualTo(TimeSlot.Night));
            Assert.That(def.Conditions.FlagsForbidden, Is.EquivalentTo(new[] { "met_heroine1" }));
            Assert.That(def.Effects.UnlockAffectionMeter, Is.EqualTo("heroine1"));
        }

        [Test]
        public void 対戦相手から戦闘用の状態を組み立てられる()
        {
            var database = GameDatabaseLoader.Load(MinimumSource());

            var fighter = database.BuildEnemyFighter("en_yankee");

            Assert.That(fighter.Name, Is.EqualTo("ヤンキー"));
            Assert.That(fighter.MaxHp, Is.EqualTo(60));
            Assert.That(fighter.Stats[Hand.Gu].Level, Is.EqualTo(2));
            Assert.That(fighter.Stats[Hand.Gu].Attack, Is.EqualTo(6));
            Assert.That(fighter.Stats.Critical, Is.EqualTo(15));
            Assert.That(fighter.Deck.Get(Hand.Gu, WeaponSlot.Main).Id, Is.EqualTo("wp_gu_jab"));
        }

        [Test]
        public void 古い形の対戦相手は攻撃力からレベルに読みかえる()
        {
            var source = new MemoryDataSource()
                .Add("weapons.json", @"[ { ""id"": ""wp_gu_jab"", ""hand"": ""gu"", ""slot"": ""main"", ""name"": ""ジャブ"", ""power"": 10 } ]")
                .Add("enemies.json", @"[
                  { ""id"": ""en_old"", ""name"": ""古い"",
                    ""hands"": { ""gu"": { ""attack"": 9, ""critical"": 10, ""haste"": 30 }, ""pa"": { ""attack"": 1, ""critical"": 25 } },
                    ""deck"": [""wp_gu_jab""] }
                ]");
            var database = GameDatabaseLoader.Load(source);

            var fighter = database.BuildEnemyFighter("en_old");

            Assert.That(fighter.Stats[Hand.Gu].Level, Is.EqualTo(3), "攻撃力9 → レベル3（攻撃力9）");
            Assert.That(fighter.Stats[Hand.Pa].Level, Is.EqualTo(1), "レベルは1より下にしない");
            Assert.That(fighter.Stats.Critical, Is.EqualTo(25), "会心は手ごとのいちばん高い値");
        }

        [Test]
        public void ファイルが無くても空として読める()
        {
            var database = GameDatabaseLoader.Load(new MemoryDataSource());

            Assert.That(database.WeaponList.Count, Is.EqualTo(0));
            Assert.That(database.EventList.Count, Is.EqualTo(0));
        }

        [Test]
        public void 存在しない会話を参照していると例外になる()
        {
            var source = new MemoryDataSource()
                .Add("events.json", @"[ { ""id"": ""ev_a"", ""dialogueId"": ""dlg_missing"" } ]");

            var exception = Assert.Throws<DataLoadException>(() => GameDatabaseLoader.Load(source));

            Assert.That(exception.Message, Does.Contain("dlg_missing"));
        }

        [Test]
        public void 存在しないウェポンを配るイベントは例外になる()
        {
            var source = new MemoryDataSource()
                .Add("events.json", @"[ { ""id"": ""ev_a"", ""effects"": { ""grantWeapons"": [""wp_missing""] } } ]");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("wp_missing"));
        }

        [Test]
        public void 終わらない会話は読み込み時に弾かれる()
        {
            // b は定義順で c に流れ、c は b に戻る → 選択肢を挟まずに無限に回る
            var source = new MemoryDataSource().Add("dialogues/dlg_loop.json", @"{
              ""id"": ""dlg_loop"",
              ""nodes"": [
                { ""id"": ""a"", ""text"": ""1"" },
                { ""id"": ""b"", ""text"": ""2"" },
                { ""id"": ""c"", ""text"": ""3"", ""next"": ""b"" }
              ]
            }");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("終わりません"));
        }

        [Test]
        public void 終わりの印があれば弾かれない()
        {
            var source = new MemoryDataSource().Add("dialogues/dlg_ok.json", @"{
              ""id"": ""dlg_ok"",
              ""nodes"": [
                { ""id"": ""a"", ""text"": ""1"", ""end"": true },
                { ""id"": ""b"", ""text"": ""2"", ""next"": ""a"" }
              ]
            }");

            Assert.That(GameDatabaseLoader.Load(source).Dialogue("dlg_ok").Nodes[0].IsEnd, Is.True);
        }

        [Test]
        public void 場面転換のダッシュを読める()
        {
            var source = new MemoryDataSource().Add("dialogues/dlg_dash.json", @"{
              ""id"": ""dlg_dash"",
              ""nodes"": [
                { ""id"": ""a"", ""text"": ""1"" },
                { ""id"": ""b"", ""text"": ""2"", ""background"": ""riverbank"", ""transition"": ""dash"" }
              ]
            }");

            Assert.That(GameDatabaseLoader.Load(source).Dialogue("dlg_dash").Nodes[1].Transition, Is.EqualTo("dash"));
        }

        [Test]
        public void 背景の無いノードに場面転換を書くと例外になる()
        {
            var source = new MemoryDataSource().Add("dialogues/dlg_dash.json", @"{
              ""id"": ""dlg_dash"",
              ""nodes"": [
                { ""id"": ""a"", ""text"": ""1"", ""transition"": ""dash"" }
              ]
            }");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("background"));
        }

        [Test]
        public void 時間の経過のノードを読める()
        {
            var source = new MemoryDataSource().Add("dialogues/dlg_tp.json", @"{
              ""id"": ""dlg_tp"",
              ""nodes"": [
                { ""id"": ""a"", ""speaker"": ""player"", ""text"": ""1"" },
                { ""id"": ""b"", ""timePass"": true },
                { ""id"": ""c"", ""speaker"": ""player"", ""text"": ""2"" }
              ]
            }");

            var nodes = GameDatabaseLoader.Load(source).Dialogue("dlg_tp").Nodes;
            Assert.That(nodes[1].IsTimePass, Is.True);
            Assert.That(nodes[1].Text, Is.Empty);
            Assert.That(nodes[0].IsTimePass, Is.False);
        }

        [Test]
        public void 時間の経過のノードにすずの動きを書ける()
        {
            var source = new MemoryDataSource().Add("dialogues/dlg_tp.json", @"{
              ""id"": ""dlg_tp"",
              ""nodes"": [
                { ""id"": ""a"", ""timePass"": ""crash"" },
                { ""id"": ""b"", ""timePass"": true }
              ]
            }");

            var nodes = GameDatabaseLoader.Load(source).Dialogue("dlg_tp").Nodes;
            Assert.That(nodes[0].IsTimePass, Is.True);
            Assert.That(nodes[0].TimePassMotion, Is.EqualTo(TimePassMotions.Crash));
            Assert.That(nodes[1].IsTimePass, Is.True);
            Assert.That(nodes[1].TimePassMotion, Is.Null);
        }

        [Test]
        public void 時間の経過のすずの動きの名前がちがうと例外になる()
        {
            var source = new MemoryDataSource().Add("dialogues/dlg_tp.json", @"{
              ""id"": ""dlg_tp"",
              ""nodes"": [
                { ""id"": ""a"", ""timePass"": ""dance"" }
              ]
            }");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("timePass"));
        }

        [Test]
        public void 時間の経過のノードに本文を書くと例外になる()
        {
            var source = new MemoryDataSource().Add("dialogues/dlg_tp.json", @"{
              ""id"": ""dlg_tp"",
              ""nodes"": [
                { ""id"": ""a"", ""speaker"": ""player"", ""text"": ""1"", ""timePass"": true }
              ]
            }");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("timePass"));
        }

        [Test]
        public void 行き先の親エリアが無いと例外になる()
        {
            var source = new MemoryDataSource().Add("places.json", @"[
              { ""id"": ""arcade"", ""name"": ""ゲーセン"", ""parent"": ""nowhere"" }
            ]");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("nowhere"));
        }

        [Test]
        public void 誰も立てないフラグで解放される行き先は例外になる()
        {
            var source = new MemoryDataSource().Add("places.json", @"[
              { ""id"": ""town"", ""name"": ""商店街"" },
              { ""id"": ""arcade"", ""name"": ""ゲーセン"", ""parent"": ""town"", ""requiredFlags"": [""met_typo""] }
            ]");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("永久に行けません"));
        }

        [Test]
        public void キャラ定義に無い話し手は例外になる()
        {
            var source = new MemoryDataSource()
                .Add("characters.json", @"[ { ""id"": ""ribbon"", ""name"": ""りぼん"" } ]")
                .Add("dialogues/dlg_a.json", @"{
                  ""id"": ""dlg_a"",
                  ""nodes"": [ { ""id"": ""n1"", ""speaker"": ""ribon"", ""text"": ""……"" } ]
                }");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("ribon"));
        }

        [Test]
        public void 電話の相手がキャラ定義に無いと例外になる()
        {
            var source = new MemoryDataSource()
                .Add("characters.json", @"[ { ""id"": ""aki"", ""name"": ""あき"" } ]")
                .Add("dialogues/dlg_a.json", @"{
                  ""id"": ""dlg_a"",
                  ""nodes"": [
                    { ""id"": ""n1"", ""call"": ""akii"", ""text"": ""着信だ。"" },
                    { ""id"": ""n2"", ""call"": ""end"", ""text"": ""切れた。"" }
                  ]
                }");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("akii"));
        }

        [Test]
        public void 電話の相手と切る印を読める()
        {
            var source = new MemoryDataSource()
                .Add("characters.json", @"[ { ""id"": ""aki"", ""name"": ""あき"" } ]")
                .Add("dialogues/dlg_a.json", @"{
                  ""id"": ""dlg_a"",
                  ""nodes"": [
                    { ""id"": ""n1"", ""call"": ""aki"", ""text"": ""着信だ。"" },
                    { ""id"": ""n2"", ""speaker"": ""aki"", ""text"": ""よう。"" },
                    { ""id"": ""n3"", ""call"": ""end"", ""text"": ""切れた。"" }
                  ]
                }");

            var nodes = GameDatabaseLoader.Load(source).Dialogues["dlg_a"].Nodes;
            Assert.That(nodes[0].Call, Is.EqualTo("aki"));
            Assert.That(nodes[1].Call, Is.Null);
            Assert.That(nodes[2].Call, Is.EqualTo(DialogueNode.CallEnd));
        }

        [Test]
        public void IDが重複していると例外になる()
        {
            var source = new MemoryDataSource().Add("places.json", @"[
              { ""id"": ""gym"", ""name"": ""ジム"" },
              { ""id"": ""gym"", ""name"": ""ジム2"" }
            ]");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("重複"));
        }

        [Test]
        public void 必須項目が欠けていると場所がわかる例外になる()
        {
            var source = new MemoryDataSource()
                .Add("weapons.json", @"[ { ""id"": ""wp_a"", ""hand"": ""gu"", ""slot"": ""main"" } ]");

            var exception = Assert.Throws<DataLoadException>(() => GameDatabaseLoader.Load(source));

            Assert.That(exception.Message, Does.Contain("wp_a"));
            Assert.That(exception.Message, Does.Contain("name"));
        }

        [Test]
        public void 手やスロットの綴り間違いは例外になる()
        {
            var source = new MemoryDataSource()
                .Add("weapons.json", @"[ { ""id"": ""wp_a"", ""hand"": ""rock"", ""slot"": ""main"", ""name"": ""a"" } ]");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("gu / choki / pa"));
        }

        [Test]
        public void サブウェポンにクールダウンが無いと例外になる()
        {
            var source = new MemoryDataSource()
                .Add("weapons.json", @"[ { ""id"": ""wp_a"", ""hand"": ""gu"", ""slot"": ""sub"", ""name"": ""a"" } ]");

            Assert.That(
                () => GameDatabaseLoader.Load(source),
                Throws.InstanceOf<DataLoadException>().With.Message.Contains("cooldown"));
        }
    }
}

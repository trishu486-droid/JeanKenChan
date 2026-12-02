using System.IO;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>
    /// 実際の StreamingAssets/Data の中身を検証する。
    /// データを書き換えて壊したときに、ゲームを起動する前に気づけるようにしておく。
    /// </summary>
    public class GameDataFilesTests
    {
        private static string FindDataDirectory()
        {
            var candidates = new[] { Directory.GetCurrentDirectory(), System.AppContext.BaseDirectory };
            foreach (var start in candidates)
            {
                var directory = new DirectoryInfo(start);
                while (directory != null)
                {
                    var data = Path.Combine(directory.FullName, "Assets", "StreamingAssets", "Data");
                    if (Directory.Exists(data))
                    {
                        return data;
                    }

                    directory = directory.Parent;
                }
            }

            return null;
        }

        private static GameDatabase Load()
        {
            var directory = FindDataDirectory();
            if (directory == null)
            {
                Assert.Ignore("Assets/StreamingAssets/Data が見つかりませんでした。");
            }

            return GameDatabaseLoader.Load(new FileDataSource(directory));
        }

        [Test]
        public void 同梱データを読み込めて参照も通っている()
        {
            var database = Load();

            Assert.That(database.WeaponList.Count, Is.GreaterThan(0));
            Assert.That(database.EventList.Count, Is.GreaterThan(0));
            Assert.That(database.PlaceList.Count, Is.GreaterThan(0));
            Assert.That(database.DialogueList.Count, Is.GreaterThan(0));
            Assert.That(database.EnemyList.Count, Is.GreaterThan(0));
        }

        [Test]
        public void 初期ウェポンだけでデッキが成立する()
        {
            var database = Load();
            var deck = new Deck();
            foreach (var weapon in database.WeaponList)
            {
                if (weapon.Obtain != null && weapon.Obtain.Type == "initial")
                {
                    deck.Set(weapon);
                }
            }

            var validation = deck.Validate(new GameProgress().Stats.CostCapacity);

            Assert.That(validation.IsValid, Is.True, string.Join(" / ", validation.Errors));
        }

        [Test]
        public void チュートリアル戦の相手を組み立てられる()
        {
            var database = Load();

            var yankee = database.BuildEnemyFighter("en_yankee");

            Assert.That(yankee.Deck.Validate(100).IsValid, Is.True);
        }

        [Test]
        public void プロローグから順に進める導線がある()
        {
            var database = Load();
            var selector = new EventSelector(database.EventList);
            var progress = new GameProgress();

            var prologue = selector.Select(null, progress);
            Assert.That(prologue, Is.Not.Null, "1日目の昼に発生するイベントが無い");
            Assert.That(prologue.Id, Is.EqualTo("ev_prologue"));
            EventRunner.Apply(prologue, progress);

            var tutorial = selector.Select(null, progress);
            Assert.That(tutorial, Is.Not.Null, "プロローグのあとに続くイベントが無い");
            Assert.That(tutorial.Id, Is.EqualTo("ev_tutorial_yankee"));
            EventRunner.Apply(tutorial, progress);

            // 5日目の昼、商店街を選んだ時点でりぼんと出会える
            progress.SetCalendar(new GameCalendar(null, 5, TimeSlot.Day));
            var meet = selector.Select("shopping_street", progress);
            Assert.That(meet, Is.Not.Null);
            Assert.That(meet.Id, Is.EqualTo("ev_ribbon_meet"));

            var outcome = EventRunner.Apply(meet, progress);
            Assert.That(outcome.UnlockedAffectionHeroine, Is.EqualTo("ribbon"));
            Assert.That(database.Dialogues.ContainsKey(outcome.DialogueId), Is.True);
        }

        [Test]
        public void チュートリアルと裏ボスにはバトルが紐づいている()
        {
            var database = Load();

            Assert.That(database.Events["ev_tutorial_yankee"].BattleEnemyId, Is.EqualTo("en_yankee"));
            Assert.That(database.Events["ev_alien_invasion"].BattleEnemyId, Is.EqualTo("en_alien"));
        }

        [Test]
        public void 通い続ければ夏休みのうちにりぼんを彼女にできる()
        {
            var session = new GameSession(Load());

            // 毎回商店街に行き、ゲーセンが選べるならゲーセンへ。選択肢は好感度がいちばん上がるものを選ぶ
            while (true)
            {
                var choice = session.ChooseArea("shopping_street");
                var result = choice.Result;
                if (choice.NeedsSpotChoice)
                {
                    var spot = choice.Spots[0];
                    foreach (var candidate in choice.Spots)
                    {
                        if (candidate.Id == "game_center")
                        {
                            spot = candidate;
                        }
                    }

                    result = session.Visit(spot.Id);
                }

                PlayDialogueWithBestChoices(session, result);
                if (!result.HasNextAction)
                {
                    break;
                }
            }

            var flags = session.Progress.Flags;
            Assert.That(flags.Contains("met_ribbon"), Is.True, "出会えていない");
            Assert.That(flags.Contains("ribbon_gamer_known"), Is.True, "夜のゲーセンの顔を知れていない");
            Assert.That(flags.Contains("ribbon_closing_known"), Is.True, "閉店を知れていない");
            Assert.That(flags.Contains("ribbon_promise"), Is.True, "手首の山場で約束できていない");
            Assert.That(flags.Contains("ribbon_bad"), Is.False, "正解を選んでいるのに BAD に入っている");
            Assert.That(flags.Contains("couple_ribbon"), Is.True, "彼女にできていない");
            Assert.That(
                session.Progress.OwnedWeaponIds.Contains("wp_pa_fullcombo"),
                Is.True,
                "彼女になると手に入るウェポンが入手できていない");
        }

        [Test]
        public void りぼんの山場で選択を誤るとBADに入る()
        {
            var session = new GameSession(Load());
            session.Progress.SetCalendar(new GameCalendar(null, 45, TimeSlot.Night));
            session.Progress.Flags.Add("met_ribbon");
            session.Progress.Flags.Add("ribbon_gamer_known");
            session.Progress.Flags.Add("ribbon_closing_known");
            session.Progress.AddAffection("ribbon", 60);

            var wrist = session.Visit("game_center");
            Assert.That(wrist.Event.Id, Is.EqualTo("ev_ribbon_wrist"));

            var player = session.CreateDialoguePlayer(wrist.Dialogue);
            while (!player.IsWaitingForChoice)
            {
                player.Advance();
            }

            player.Choose(1); // 「がんばれ」と背中を押す

            Assert.That(session.Progress.Flags.Contains("ribbon_bad"), Is.True);
            var next = session.Visit("game_center");
            Assert.That(next.Event.Id, Is.EqualTo("ev_ribbon_bad"));
        }

        [Test]
        public void 出会うとエリアの行き先が増える()
        {
            var session = new GameSession(Load());
            session.Progress.SetCalendar(new GameCalendar(null, 5, TimeSlot.Day));
            session.Progress.Flags.Add("prologue_done");
            session.Progress.Flags.Add("tutorial_done");

            Assert.That(SpotIds(session, "shopping_street"), Does.Not.Contain("game_center"));

            var choice = session.ChooseArea("shopping_street");
            Assert.That(choice.NeedsSpotChoice, Is.False, "出会いはエリアを選んだ時点で起きる");
            Assert.That(choice.Result.Event.Id, Is.EqualTo("ev_ribbon_meet"));

            session.Progress.SetCalendar(new GameCalendar(null, 6, TimeSlot.Day));
            Assert.That(SpotIds(session, "shopping_street"), Does.Contain("game_center"));
        }

        [Test]
        public void ゲーセンは閉店日を過ぎると行けなくなる()
        {
            var session = new GameSession(Load());
            session.Progress.Flags.Add("met_ribbon");

            session.Progress.SetCalendar(new GameCalendar(null, 57, TimeSlot.Night));
            Assert.That(SpotIds(session, "shopping_street"), Does.Contain("game_center"));

            session.Progress.SetCalendar(new GameCalendar(null, 58, TimeSlot.Day));
            Assert.That(SpotIds(session, "shopping_street"), Does.Not.Contain("game_center"));
        }

        private static System.Collections.Generic.List<string> SpotIds(GameSession session, string areaId)
        {
            var ids = new System.Collections.Generic.List<string>();
            foreach (var spot in session.AvailableSpots(areaId))
            {
                ids.Add(spot.Id);
            }

            return ids;
        }

        /// <summary>会話を最後まで進める。選択肢では好感度がいちばん上がるものを選ぶ。</summary>
        private static void PlayDialogueWithBestChoices(GameSession session, VisitResult result)
        {
            if (!result.HasDialogue)
            {
                return;
            }

            var player = session.CreateDialoguePlayer(result.Dialogue);
            var steps = 0;
            while (!player.IsFinished)
            {
                if (player.IsWaitingForChoice)
                {
                    var best = 0;
                    var bestScore = int.MinValue;
                    for (var i = 0; i < player.Current.Choices.Count; i++)
                    {
                        var score = 0;
                        var effects = player.Current.Choices[i].Effects;
                        if (effects?.Affection != null)
                        {
                            foreach (var pair in effects.Affection)
                            {
                                score += pair.Value;
                            }
                        }

                        if (score > bestScore)
                        {
                            best = i;
                            bestScore = score;
                        }
                    }

                    player.Choose(best);
                }
                else
                {
                    player.Advance();
                }

                Assert.That(++steps, Is.LessThan(500), "会話 " + result.Dialogue.Id + " が終わらない");
            }
        }

        [Test]
        public void 駅前じゃんけんカップは毎週日曜の昼に開かれる()
        {
            var database = Load();
            var selector = new EventSelector(database.EventList);
            var progress = new GameProgress();
            progress.Flags.Add("tutorial_done");

            var cups = 0;
            for (var day = 1; day <= 60; day++)
            {
                progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
                var def = selector.Select("street_square", progress);
                Assert.That(def, Is.Not.Null, day + "日目の駅前広場で何も起きない");
                if (def.Place == null)
                {
                    continue; // プロローグや決勝など、どこを選んでも起きる物語のイベントが優先される日
                }

                var isCup = def.Id.StartsWith("ev_street_cup_");
                Assert.That(isCup, Is.EqualTo(progress.Calendar.IsSunday), day + "日目");
                if (isCup)
                {
                    cups++;
                    Assert.That(def.BattleEnemyIds.Count, Is.EqualTo(3), "3人抜き");
                }
                else
                {
                    Assert.That(def.BattlePool.Count, Is.GreaterThan(0), "野良試合の相手がいない");
                }
            }

            Assert.That(cups, Is.EqualTo(8));
        }

        [Test]
        public void 野良試合の相手は時期で強くなる()
        {
            var database = Load();
            var selector = new EventSelector(database.EventList);
            var progress = new GameProgress();
            progress.Flags.Add("tutorial_done");

            int MaxHpAt(int day)
            {
                progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Night));
                var max = 0;
                foreach (var id in selector.Select("street_square", progress).BattlePool)
                {
                    max = System.Math.Max(max, database.Enemy(id).MaxHp);
                }

                return max;
            }

            Assert.That(MaxHpAt(10), Is.LessThan(MaxHpAt(30)));
            Assert.That(MaxHpAt(30), Is.LessThan(MaxHpAt(50)));
        }

        [Test]
        public void 裏ボスは決勝の前日に発生する()
        {
            var database = Load();
            var alien = database.Events["ev_alien_invasion"];
            var rules = GameRules.Default;

            Assert.That(alien.DayMin, Is.EqualTo(rules.AlienDay));
            Assert.That(alien.DayMax, Is.EqualTo(rules.AlienDay));
            Assert.That(rules.AlienDay, Is.EqualTo(rules.FinalsDay - 1));
        }
    }
}

using System.IO;
using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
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
        internal static string FindDataDirectory()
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

        internal static GameDatabase Load()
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

            var prologue = selector.Select(EventTiming.BeforeAction, progress);
            Assert.That(prologue, Is.Not.Null, "1日目の朝に発生するイベントが無い");
            Assert.That(prologue.Id, Is.EqualTo("ev_prologue"));
            EventRunner.Apply(prologue, progress);

            // プロローグの最後にヤンキーに絡まれて、そのままチュートリアルのバトルになる
            Assert.That(prologue.BattleEnemyId, Is.EqualTo("en_yankee"));
            Assert.That(progress.Flags, Does.Contain("tutorial_done"));

            // 5日目、デンキ街を選んだ時点でりぼんと出会える（井上とはもう会っている）
            progress.SetCalendar(new GameCalendar(null, 5, TimeSlot.Day));
            progress.Flags.Add("met_inoue");
            var meet = selector.Select("denkigai", progress);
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

            Assert.That(database.Events["ev_prologue"].BattleEnemyId, Is.EqualTo("en_yankee"));
            Assert.That(database.Events["ev_alien_invasion"].BattleEnemyId, Is.EqualTo("en_alien"));
        }

        [Test]
        public void 通い続ければ夏休みのうちにりぼんを彼女にできる()
        {
            var session = new GameSession(Load());

            // 毎日デンキ街に行き、ゲーセンが選べるならゲーセンへ。選択肢は好感度がいちばん上がるものを選ぶ
            PlayWholeSummer(session, () =>
            {
                var choice = session.ChooseArea("denkigai");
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

                return result;
            });

            var flags = session.Progress.Flags;
            Assert.That(flags.Contains("met_ribbon"), Is.True, "出会えていない");
            Assert.That(flags.Contains("ribbon_gamer_known"), Is.True, "夜のゲーセンの顔を知れていない");
            Assert.That(flags.Contains("ribbon_closing_known"), Is.True, "閉店を知れていない");
            Assert.That(flags.Contains("ribbon_promise"), Is.True, "手首の山場で約束できていない");
            Assert.That(flags.Contains("ribbon_bad"), Is.False, "正解を選んでいるのに BAD に入っている");
            Assert.That(flags.Contains("couple_ribbon"), Is.True, "彼女にできていない");
            Assert.That(
                session.Progress.OwnedAbilityIds.Contains("ab_fullcombo"),
                Is.True,
                "彼女になると手に入る特殊能力が入手できていない");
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

            var wrist = session.ReadyToAct().Visit("game_center");
            Assert.That(wrist.Event.Id, Is.EqualTo("ev_ribbon_wrist"));

            var player = session.CreateDialoguePlayer(wrist.Dialogue);
            while (!player.IsWaitingForChoice)
            {
                player.Advance();
            }

            player.Choose(1); // 「がんばれ」と背中を押す

            Assert.That(session.Progress.Flags.Contains("ribbon_bad"), Is.True);
            var next = session.ReadyToAct().Visit("game_center");
            Assert.That(next.Event.Id, Is.EqualTo("ev_ribbon_bad"));
        }

        [Test]
        public void 出会うとエリアの行き先が増える()
        {
            var session = new GameSession(Load());
            session.Progress.SetCalendar(new GameCalendar(null, 5, TimeSlot.Day));
            session.Progress.Flags.Add("prologue_done");
            session.Progress.Flags.Add("tutorial_done");
            session.Progress.Flags.Add("met_inoue");

            Assert.That(SpotIds(session, "denkigai"), Does.Not.Contain("game_center"));

            var choice = session.ReadyToAct().ChooseArea("denkigai");
            Assert.That(choice.NeedsSpotChoice, Is.False, "出会いはエリアを選んだ時点で起きる");
            Assert.That(choice.Result.Event.Id, Is.EqualTo("ev_ribbon_meet"));

            session.Progress.SetCalendar(new GameCalendar(null, 6, TimeSlot.Day));
            Assert.That(SpotIds(session, "denkigai"), Does.Contain("game_center"));
        }

        [Test]
        public void ゲーセンは閉店日を過ぎると行けなくなる()
        {
            var session = new GameSession(Load());
            session.Progress.Flags.Add("met_ribbon");

            session.Progress.SetCalendar(new GameCalendar(null, 57, TimeSlot.Night));
            Assert.That(SpotIds(session, "denkigai"), Does.Contain("game_center"));

            session.Progress.SetCalendar(new GameCalendar(null, 58, TimeSlot.Day));
            Assert.That(SpotIds(session, "denkigai"), Does.Not.Contain("game_center"));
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
        /// <summary>
        /// 夏休みを最後まで1日ずつ進める。行動の前後のイベントも含め、会話は好感度がいちばん上がる選択肢を選び、バトルは勝ったことにする。
        /// </summary>
        private static void PlayWholeSummer(GameSession session, System.Func<VisitResult> action)
        {
            while (true)
            {
                var start = session.BeginDay();
                if (start.Event != null)
                {
                    PlayAndWin(session, start.Event);
                }

                if (!start.SkipsAction)
                {
                    PlayAndWin(session, action());
                }

                var end = session.EndDay();
                if (end.Event != null)
                {
                    PlayAndWin(session, end.Event);
                }

                if (!end.HasNextDay)
                {
                    break;
                }
            }
        }

        private static void PlayAndWin(GameSession session, VisitResult result)
        {
            PlayDialogueWithBestChoices(session, result);
            if (result.HasBattle && !result.BattleFinished)
            {
                var finish = session.FinishBattle(result, true);
                if (finish.Dialogue != null)
                {
                    var player = session.CreateDialoguePlayer(finish.Dialogue);
                    while (!player.IsFinished)
                    {
                        if (player.IsWaitingForChoice)
                        {
                            player.Choose(0);
                        }
                        else
                        {
                            player.Advance();
                        }
                    }
                }
            }
        }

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

        // ---------------- るんのルート ----------------

        private static GameSession RunSession(int day, TimeSlot slot, int affection, params string[] flags)
        {
            var session = new GameSession(Load());
            session.Progress.SetCalendar(new GameCalendar(null, day, slot));
            session.Progress.Flags.Add("prologue_done");
            session.Progress.Flags.Add("tutorial_done");
            session.Progress.Flags.Add("aki_guide_done");
            foreach (var flag in flags)
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.AddAffection("run", affection);
            return session;
        }

        [Test]
        public void るんを出待ちから助けると連絡先を交換して電話できる()
        {
            var session = RunSession(20, TimeSlot.Night, 15, "met_run");

            var stalker = session.ReadyToAct().Visit("live_house");
            Assert.That(stalker.Event.Id, Is.EqualTo("ev_run_stalker"));
            Assert.That(stalker.BattleEnemyId, Is.EqualTo("en_otaku"), "厄介オタとジャンブレ");
            session.FinishBattle(stalker, true);
            Assert.That(session.Progress.AffectionOf("run"), Is.EqualTo(20));

            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "phone"), Is.False, "まだ電話はできない");

            session.Progress.SetCalendar(new GameCalendar(null, 21, TimeSlot.Night));
            var contact = session.ReadyToAct().Visit("live_house");
            Assert.That(contact.Event.Id, Is.EqualTo("ev_run_contact"));
            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "phone"), Is.True, "連絡先を交換すると電話できる");
            Assert.That(session.AvailableSpots("phone")[0].Id, Is.EqualTo("call_run"));
        }

        [Test]
        public void ライブで正体が明かされるとライブハウスは閉じて電話に出なくなる()
        {
            var session = RunSession(30, TimeSlot.Night, 45, "met_run", "run_stalker_done", "run_contact");

            var reveal = session.ReadyToAct().Visit("live_house");
            Assert.That(reveal.Event.Id, Is.EqualTo("ev_run_reveal"));
            Assert.That(session.Progress.Flags.Contains("run_revealed"), Is.True);

            session.Progress.SetCalendar(new GameCalendar(null, 31, TimeSlot.Night));
            Assert.That(SpotIds(session, "denkigai"), Does.Not.Contain("live_house"), "活動休止");

            var call = session.ReadyToAct().Visit("call_run");
            Assert.That(call.Event.Id, Is.EqualTo("ev_run_noanswer"));
            Assert.That(session.Progress.AffectionOf("run"), Is.EqualTo(51), "出なくても、かけることで好感度が上がる");
        }

        [Test]
        public void 電話をかけ続けると外で再会し正しく向き合えば引退ライブのあと恋人になる()
        {
            var session = RunSession(44, TimeSlot.Day, 57, "met_run", "run_stalker_done", "run_contact", "run_revealed");

            var call = session.ReadyToAct().ChooseArea("phone");
            Assert.That(call.NeedsSpotChoice, Is.True);
            PlayDialogueWithBestChoices(session, session.Visit("call_run"));
            Assert.That(session.Progress.AffectionOf("run"), Is.GreaterThanOrEqualTo(60));

            // その日の行動のあと（帰り道）に、外でるいに出会う
            var outside = session.EndDay().Event;
            Assert.That(outside.Event.Id, Is.EqualTo("ev_run_outside"));
            PlayDialogueWithBestChoices(session, outside);
            Assert.That(session.Progress.Flags.Contains("run_good"), Is.True);
            Assert.That(session.Progress.Flags.Contains("run_bad"), Is.False);

            session.Progress.SetCalendar(new GameCalendar(null, 45, TimeSlot.Day));
            Assert.That(SpotIds(session, "outskirts"), Does.Contain("riverbank"), "河原がふたりの場所になる");

            session.Progress.SetCalendar(new GameCalendar(null, 50, TimeSlot.Night));
            var farewell = session.ReadyToAct().ChooseArea("denkigai");
            Assert.That(farewell.Result.Event.Id, Is.EqualTo("ev_run_farewell"), "引退ライブ");
            Assert.That(session.Progress.Flags.Contains("couple_run"), Is.True);
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_centerpiece"), Is.True);
            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "phone"), Is.False);
        }

        [Test]
        public void 通い続ければ夏休みのうちにるんと恋人になれる()
        {
            var session = new GameSession(Load());

            // 出会うまではデンキ街、ライブハウスがあればライブハウス、閉じたあとは電話、再会したら河原、
            // 引退ライブの時期はデンキ街、それ以外はトレーニング
            PlayWholeSummer(session, () =>
            {
                var areas = new System.Collections.Generic.List<string>();
                foreach (var place in session.AvailablePlaces())
                {
                    areas.Add(place.Id);
                }

                string area;
                string spot;
                if (SpotIds(session, "denkigai").Contains("live_house"))
                {
                    area = "denkigai";
                    spot = "live_house";
                }
                else if (areas.Contains("phone") && !session.Progress.Flags.Contains("run_outside_met"))
                {
                    area = "phone";
                    spot = "call_run";
                }
                else if ((!session.Progress.Flags.Contains("met_run") || session.Calendar.Day >= 48) && areas.Contains("denkigai"))
                {
                    area = "denkigai";
                    spot = null;
                }
                else if (SpotIds(session, "outskirts").Contains("riverbank"))
                {
                    area = "outskirts";
                    spot = "riverbank";
                }
                else
                {
                    area = "training";
                    spot = "boxing_gym";
                }

                var choice = session.ChooseArea(area);
                var result = choice.Result;
                if (choice.NeedsSpotChoice)
                {
                    var target = choice.Spots[0];
                    foreach (var candidate in choice.Spots)
                    {
                        if (candidate.Id == spot)
                        {
                            target = candidate;
                        }
                    }

                    result = session.Visit(target.Id);
                }

                return result;
            });

            var flags = session.Progress.Flags;
            Assert.That(flags.Contains("met_run"), Is.True, "出会えていない");
            Assert.That(flags.Contains("run_contact"), Is.True, "連絡先を交換できていない");
            Assert.That(flags.Contains("run_revealed"), Is.True, "正体が明かされていない");
            Assert.That(flags.Contains("run_outside_met"), Is.True, "外で再会できていない");
            Assert.That(flags.Contains("couple_run"), Is.True, "恋人になれていない");
        }

        [Test]
        public void るいの性別をなかったことにするとBADに入る()
        {
            var session = RunSession(44, TimeSlot.Day, 60, "met_run", "run_stalker_done", "run_contact", "run_revealed");

            session.ReadyToAct().Visit("boxing_gym");
            var outside = session.EndDay().Event;
            Assert.That(outside.Event.Id, Is.EqualTo("ev_run_outside"));
            var player = session.CreateDialoguePlayer(outside.Dialogue);
            while (!player.IsWaitingForChoice)
            {
                player.Advance();
            }

            player.Choose(1); // 「男でも女でも、関係ないって」

            Assert.That(session.Progress.Flags.Contains("run_bad"), Is.True);
            session.ReadyToAct().Visit("boxing_gym");
            var bad = session.EndDay().Event;
            Assert.That(bad.Event.Id, Is.EqualTo("ev_run_bad"));
            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "phone"), Is.False, "電話番号はもう使われていない");
            session.Progress.SetCalendar(new GameCalendar(null, 46, TimeSlot.Day));
            Assert.That(SpotIds(session, "outskirts"), Does.Not.Contain("riverbank"));
        }

        [Test]
        public void 駅前ジャンブレカップは毎週日曜の昼に開かれる()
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

        private static void ChooseInDialogue(GameSession session, VisitResult result, int choice)
        {
            var player = session.CreateDialoguePlayer(result.Dialogue);
            while (!player.IsWaitingForChoice)
            {
                player.Advance();
            }

            player.Choose(choice);
        }

        private static GameSession InoueAtStory()
        {
            var session = new GameSession(Load());
            session.Progress.SetCalendar(new GameCalendar(null, 30));
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "met_inoue", "inoue_bill_done" })
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.AddAffection("inoue", 50);
            return session;
        }

        [Test]
        public void 井上に本音を話すと主人公の知らないところで決心する()
        {
            var session = InoueAtStory();
            var story = session.ReadyToAct().Visit("family_restaurant");
            Assert.That(story.Event.Id, Is.EqualTo("ev_inoue_story"));
            ChooseInDialogue(session, story, 2); // 負けても相手のこと考えるのが楽しい
            Assert.That(session.Progress.Flags.Contains("inoue_resolved"), Is.True);

            Assert.That(session.Progress.AffectionOf("inoue"), Is.EqualTo(60));
            Assert.That(story.Dialogue, Is.Not.Null);
        }

        [Test]
        public void 決勝では条件を満たした井上が王者の代わりに出てくる()
        {
            var session = InoueAtStory();
            session.Progress.Flags.Add("inoue_resolved");
            session.Progress.AddAffection("inoue", 10);
            session.Progress.SetCalendar(new GameCalendar(null, 60));

            var start = session.BeginDay();

            Assert.That(start.Event.Event.Id, Is.EqualTo("ev_finals_inoue"));
            Assert.That(start.Event.BattleEnemyId, Is.EqualTo("en_inoue"));
            Assert.That(start.SkipsAction, Is.True);

            var finish = session.FinishBattle(start.Event, true);
            Assert.That(session.Progress.Flags.Contains("couple_inoue"), Is.True);
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_yomikiri"), Is.True);
            Assert.That(finish.Dialogue.Id, Is.EqualTo("dlg_inoue_confess"), "勝ったあとに告白");

            Assert.That(session.EndDay().HasNextDay, Is.False);
        }

        [Test]
        public void 他の子と付き合っていたり好感度が足りないと決勝は王者になる()
        {
            var dating = InoueAtStory();
            dating.Progress.Flags.Add("inoue_resolved");
            dating.Progress.Flags.Add("couple_ribbon");
            dating.Progress.AddAffection("inoue", 30);
            dating.Progress.SetCalendar(new GameCalendar(null, 60));
            Assert.That(dating.BeginDay().Event.Event.Id, Is.EqualTo("ev_finals"));

            var cold = new GameSession(Load());
            cold.Progress.Flags.Add("tutorial_done");
            cold.Progress.Flags.Add("inoue_resolved");
            cold.Progress.AddAffection("inoue", 40);
            cold.Progress.SetCalendar(new GameCalendar(null, 60));
            var start = cold.BeginDay();
            Assert.That(start.Event.Event.Id, Is.EqualTo("ev_finals"));
            Assert.That(start.Event.BattleEnemyId, Is.EqualTo("en_champion"));
        }

        [Test]
        public void 井上に無理にジャンブレを勧めるとファミレスに来なくなる()
        {
            var session = InoueAtStory();
            var story = session.ReadyToAct().Visit("family_restaurant");
            ChooseInDialogue(session, story, 1); // 井上もやればいいのに

            Assert.That(session.Progress.Flags.Contains("inoue_bad"), Is.True);
            Assert.That(SpotIds(session, "denkigai"), Does.Not.Contain("family_restaurant"));
        }

        [Test]
        public void ワフワフさんを調べると峠で手がかりが見つかり宇宙人が来る()
        {
            var session = new GameSession(Load());
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "ufo_seen", "met_wafu", "wafu_strange", "wafu_arrested" })
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.SetCalendar(new GameCalendar(null, 50));
            var start = session.BeginDay();
            Assert.That(start.Event.Event.Id, Is.EqualTo("ev_wafu_interrogation"));
            Assert.That(start.SkipsAction, Is.True, "警察署で1日が終わる");
            ChooseInDialogue(session, start.Event, 0); // 峠、調べてみます
            session.EndDay();

            var clue = session.ReadyToAct().ChooseArea("outskirts");
            Assert.That(clue.Result.Event.Id, Is.EqualTo("ev_wafu_clue"));
            Assert.That(session.Progress.Flags.Contains("alien_trace"), Is.True);

            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 59));
            session.BeginDay();
            session.Visit("boxing_gym");
            var alien = session.EndDay().Event;
            Assert.That(alien.Event.Id, Is.EqualTo("ev_alien_invasion"));

            var finish = session.FinishBattle(alien, true);
            Assert.That(finish.Dialogue.Id, Is.EqualTo("dlg_alien_defeated"));
            Assert.That(session.Progress.Flags.Contains("alien_defeated"), Is.True);

            // 夏休み最後の日の夜、ワフワフさんが釈放されて子どもたちのところに戻ってくる
            session.BeginDay();
            var end = session.EndDay();
            Assert.That(end.Event.Event.Id, Is.EqualTo("ev_wafu_epilogue"));
            Assert.That(session.Progress.Flags.Contains("wafu_released"), Is.True);
        }

        [Test]
        public void 宇宙人に負けるとワフワフさんの後日談は起きない()
        {
            var session = new GameSession(Load());
            session.Progress.Flags.Add("tutorial_done");
            session.Progress.Flags.Add("alien_trace");
            session.Progress.Flags.Add("ufo_seen");
            session.Progress.SetCalendar(new GameCalendar(null, 59));
            session.ReadyToAct().Visit("boxing_gym");
            var alien = session.EndDay().Event;
            Assert.That(session.FinishBattle(alien, false).Dialogue, Is.Null);

            session.BeginDay();
            var end = session.EndDay();
            Assert.That(end.Event == null || end.Event.Event.Id != "ev_wafu_epilogue", Is.True);
        }

        [Test]
        public void ワフワフさんを調べなければ宇宙人は来ない()
        {
            var session = new GameSession(Load());
            session.Progress.Flags.Add("tutorial_done");
            session.Progress.SetCalendar(new GameCalendar(null, 59));

            session.ReadyToAct().Visit("boxing_gym");
            var end = session.EndDay();

            Assert.That(end.Event == null || end.Event.Event.Id != "ev_alien_invasion", Is.True);
        }

        [Test]
        public void ワフワフさんは出会いのあと夜に様子がおかしくなり逮捕される()
        {
            var session = new GameSession(Load());
            session.Progress.Flags.Add("tutorial_done");
            session.Progress.Flags.Add("met_wafu");
            session.Progress.Flags.Add("ufo_seen"); // 峠で UFO を見たあとから、ワフワフさんの様子がおかしくなる
            session.Progress.SetCalendar(new GameCalendar(null, 40));

            session.ReadyToAct().Visit("boxing_gym");
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_wafu_strange"));
            session.ReadyToAct().Visit("boxing_gym");
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_wafu_incident"));
            Assert.That(session.Progress.Flags.Contains("wafu_arrested"), Is.True);
        }

        [Test]
        public void ファミレスに通い続ければ決勝で井上と戦って彼女にできる()
        {
            var session = new GameSession(Load());

            PlayWholeSummer(session, () =>
            {
                var choice = session.ChooseArea("denkigai");
                if (!choice.NeedsSpotChoice)
                {
                    return choice.Result;
                }

                var spot = choice.Spots[0];
                foreach (var candidate in choice.Spots)
                {
                    if (candidate.Id == "family_restaurant")
                    {
                        spot = candidate;
                    }
                }

                return session.Visit(spot.Id);
            });

            var flags = session.Progress.Flags;
            Assert.That(flags.Contains("inoue_resolved"), Is.True, "井上が決心していない");
            Assert.That(flags.Contains("finals_inoue"), Is.True, "決勝の相手が井上になっていない");
            Assert.That(flags.Contains("couple_inoue"), Is.True, "彼女にできていない");
        }

        [Test]
        public void 峠でフライと流れ星を追うと土曜の夜にUFOを見る()
        {
            var session = new GameSession(Load());
            session.Progress.Flags.Add("prologue_done");
            session.Progress.Flags.Add("tutorial_done");
            session.Progress.SetCalendar(new GameCalendar(null, 9)); // 9日目は火曜

            var meet = session.ReadyToAct().Visit("touge");
            Assert.That(meet.Event.Id, Is.EqualTo("ev_fly_meet"));
            Assert.That(meet.BattleEnemyId, Is.EqualTo("en_fly"));
            session.FinishBattle(meet, true);

            var star = session.ReadyToAct().Visit("touge");
            Assert.That(star.Event.Id, Is.EqualTo("ev_fly_star"), "2回目で流れ星の話");

            var weekday = session.ReadyToAct().Visit("touge");
            Assert.That(weekday.Event.Id, Is.EqualTo("ev_fly_talk"), "土曜でなければ何も起きない");

            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 13)); // 土曜
            var flee = session.ReadyToAct().Visit("touge");
            Assert.That(flee.Event.Id, Is.EqualTo("ev_fly_ufo_flee"), "光が現れて全力で逃げる");

            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 20)); // 次の土曜
            var seen = session.ReadyToAct().Visit("touge");
            Assert.That(seen.Event.Id, Is.EqualTo("ev_fly_ufo_seen"), "山の上で本当に UFO を見る");
            Assert.That(session.Progress.Flags.Contains("ufo_seen"), Is.True);

            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 27));
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_talk"), "それ以降は起きない");
        }

        [Test]
        public void UFOを見ていなければワフワフさんの様子はおかしくならない()
        {
            var session = new GameSession(Load());
            session.Progress.Flags.Add("tutorial_done");
            session.Progress.Flags.Add("met_wafu");
            session.Progress.SetCalendar(new GameCalendar(null, 40));

            session.ReadyToAct().Visit("boxing_gym");
            var end = session.EndDay();

            Assert.That(end.Event == null || end.Event.Event.Id != "ev_wafu_strange", Is.True);
        }

        [Test]
        public void 曜日の書き間違いは読み込みで分かる()
        {
            var source = new MemoryDataSource()
                .Add("places.json", @"[ { ""id"": ""gym"", ""name"": ""ジム"" } ]")
                .Add("events.json", @"[ { ""id"": ""ev"", ""place"": ""gym"", ""weekdays"": [""saturday""] } ]");
            Assert.That(() => GameDatabaseLoader.Load(source), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 流れ星とワフワフさんの両方を追えば夏休みのうちに宇宙人と戦える()
        {
            var session = new GameSession(Load());

            PlayWholeSummer(session, () =>
            {
                var flags = session.Progress.Flags;
                if (!flags.Contains("met_wafu"))
                {
                    var town = session.ChooseArea("denkigai");
                    return town.NeedsSpotChoice ? session.Visit(town.Spots[0].Id) : town.Result;
                }

                if (!flags.Contains("ufo_seen"))
                {
                    var outskirts = session.ChooseArea("outskirts");
                    return outskirts.NeedsSpotChoice ? session.Visit("touge") : outskirts.Result;
                }

                if (flags.Contains("wafu_investigate") && !flags.Contains("alien_trace"))
                {
                    var clue = session.ChooseArea("outskirts");
                    return clue.NeedsSpotChoice ? session.Visit("touge") : clue.Result;
                }

                var training = session.ChooseArea("training");
                return training.NeedsSpotChoice ? session.Visit("boxing_gym") : training.Result;
            });

            var done = session.Progress.Flags;
            Assert.That(done.Contains("ufo_seen"), Is.True, "峠で UFO を見ていない");
            Assert.That(done.Contains("wafu_arrested"), Is.True, "ワフワフさんの事件が起きていない");
            Assert.That(done.Contains("alien_trace"), Is.True, "峠で手がかりを見つけていない");
            Assert.That(done.Contains("alien_done"), Is.True, "宇宙人と戦っていない");
            Assert.That(done.Contains("wafu_released"), Is.True, "後日談が起きていない");
        }

        [Test]
        public void プロローグは雨の場面から夜のデンキ街に背景が切り替わる()
        {
            var database = Load();
            var prologue = database.Dialogues["dlg_prologue"];

            Assert.That(prologue.Nodes[0].Background, Is.EqualTo("prologue_rain"));
            Assert.That(prologue.Nodes, Has.Some.Matches<DialogueNode>(node => node.Background == "denkigai_night"));
        }

        [Test]
        public void チュートリアルのバトルのあとは家の場面で1日目が終わる()
        {
            var database = Load();
            var prologue = database.Events["ev_prologue"];

            Assert.That(prologue.EndsDay, Is.True, "1日目はプロローグで終わる");
            foreach (var id in new[] { prologue.WinDialogueId, prologue.LoseDialogueId })
            {
                Assert.That(database.Dialogues.ContainsKey(id), Is.True, id);
                Assert.That(database.Dialogues[id].Nodes[0].Background, Is.EqualTo("room"), id);
            }

            // 勝ったほうが経験値が多い
            int Exp(EventEffects effects) => effects.Trains.Sum(t => t.Gain.Exp);
            Assert.That(Exp(prologue.WinEffects), Is.GreaterThan(Exp(prologue.LoseEffects)));

            // 2日目の朝に、あきの LIME（アーツの付け方）が必ず来る
            var guide = database.Events["ev_aki_guide"];
            Assert.That(guide.Timing, Is.EqualTo(EventTiming.BeforeAction));
            Assert.That(guide.DayMin, Is.EqualTo(2));
            Assert.That(guide.DayMax, Is.EqualTo(2));
        }
    }
}

using System.IO;
using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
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
        public void チュートリアルのバトルはあきの案内でグーを読んだパーから始まる()
        {
            var database = Load();
            var guide = database.Events["ev_prologue"].BattleGuide;
            Assert.That(guide.Count, Is.EqualTo(3));
            Assert.That(guide[0].EnemyHand, Is.EqualTo(Hand.Pa), "dlg_prologue の k5「最初は絶対グー…読まれてるぞ」に合わせる");
            Assert.That(guide[0].PlayerHand, Is.EqualTo(Hand.Choki));
            Assert.That(new[] { guide[0].PlayerHand, guide[1].PlayerHand, guide[2].PlayerHand },
                Is.EquivalentTo(new[] { Hand.Gu, Hand.Choki, Hand.Pa }), "3つの手を1回ずつ勧める");

            // 素手（レベル1で3ダメージ）で3回勝っても、ヤンキーは HP 1 で残る。最後の1回は自分で読む
            Assert.That(database.Enemies["en_yankee"].MaxHp - guide.Count * 3, Is.EqualTo(1));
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
            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "riverbank"), Is.True, "河原がふたりの場所になる");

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
                else if (areas.Contains("riverbank"))
                {
                    area = "riverbank";
                    spot = null;
                }
                else
                {
                    area = "training";
                    spot = "gym_bench";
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

            session.ReadyToAct().Visit("gym_bench");
            var outside = session.EndDay().Event;
            Assert.That(outside.Event.Id, Is.EqualTo("ev_run_outside"));
            var player = session.CreateDialoguePlayer(outside.Dialogue);
            while (!player.IsWaitingForChoice)
            {
                player.Advance();
            }

            player.Choose(1); // 「男でも女でも、関係ないって」

            Assert.That(session.Progress.Flags.Contains("run_bad"), Is.True);
            session.ReadyToAct().Visit("gym_bench");
            var bad = session.EndDay().Event;
            Assert.That(bad.Event.Id, Is.EqualTo("ev_run_bad"));
            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "phone"), Is.False, "電話番号はもう使われていない");
            session.Progress.SetCalendar(new GameCalendar(null, 46, TimeSlot.Day));
            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "riverbank"), Is.False);
        }

        [Test]
        public void 駅前ジャンブレカップはRSPトーナメントの前の日曜に開かれる()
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

                // 最初の日曜（4日目）は王者が飛び入りする強制イベント、39・46・53・60日目は RSPトーナメントなので、カップは無い
                var isCup = def.Id.StartsWith("ev_street_cup_");
                Assert.That(isCup, Is.EqualTo(day == 11 || day == 18 || day == 25 || day == 32), day + "日目");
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

            Assert.That(cups, Is.EqualTo(4));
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
        public void 条件を満たすと準決勝で王者と当たり決勝は井上になる()
        {
            var session = InoueAtStory();
            session.Progress.Flags.Add("inoue_resolved");
            session.Progress.Flags.Add("round1_won");
            session.Progress.AddAffection("inoue", 10);
            session.Progress.SetCalendar(new GameCalendar(null, 53));

            var semi = session.BeginDay();
            Assert.That(semi.Event.Event.Id, Is.EqualTo("ev_tournament_semi_inoue"));
            Assert.That(semi.Event.BattleEnemyId, Is.EqualTo("en_champion"), "準決勝で王者");
            session.FinishBattle(semi.Event, true);
            session.EndDay();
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
            dating.Progress.Flags.Add("round1_won");
            dating.Progress.AddAffection("inoue", 30);
            dating.Progress.SetCalendar(new GameCalendar(null, 53));
            Assert.That(dating.BeginDay().Event.Event.Id, Is.EqualTo("ev_tournament_semi"));

            var cold = new GameSession(Load());
            cold.Progress.Flags.Add("tutorial_done");
            cold.Progress.Flags.Add("inoue_resolved");
            cold.Progress.Flags.Add("round1_won");
            cold.Progress.AddAffection("inoue", 40);
            cold.Progress.SetCalendar(new GameCalendar(null, 53));
            var semi = cold.BeginDay();
            Assert.That(semi.Event.Event.Id, Is.EqualTo("ev_tournament_semi"));
            cold.FinishBattle(semi.Event, true);
            cold.EndDay();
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
        public void 曜日の書き間違いは読み込みで分かる()
        {
            var source = new MemoryDataSource()
                .Add("places.json", @"[ { ""id"": ""gym"", ""name"": ""ジム"" } ]")
                .Add("events.json", @"[ { ""id"": ""ev"", ""place"": ""gym"", ""weekdays"": [""saturday""] } ]");
            Assert.That(() => GameDatabaseLoader.Load(source), Throws.InstanceOf<DataLoadException>());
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
        public void プロローグの雨の音は雨の場面だけで流れる()
        {
            var prologue = Load().Dialogues["dlg_prologue"];
            var denkigai = prologue.Nodes.First(node => node.Background == "denkigai_night");

            Assert.That(prologue.Nodes[0].Ambience, Is.EqualTo(SeIds.PrologueRain));
            Assert.That(denkigai.Ambience, Is.EqualTo(SeIds.AmbienceStop), "デンキ街に変わったら雨の音を止める");
        }

        [Test]
        public void あきからの連絡は全部電話でかかってきて大会の会場に着く前に切れる()
        {
            var database = Load();
            foreach (var id in new[] { "dlg_aki_guide", "dlg_aki_check", "dlg_cup_champion" })
            {
                Assert.That(database.Dialogues[id].Nodes[0].Call, Is.EqualTo("aki"), id);
            }

            var cup = database.Dialogues["dlg_cup_champion"];
            var square = cup.Nodes.First(node => node.Background == "street_square");
            Assert.That(square.Call, Is.EqualTo(DialogueNode.CallEnd));

            foreach (var dialogue in database.DialogueList)
            {
                Assert.That(dialogue.Nodes, Has.None.Matches<DialogueNode>(node => node.Se == SeIds.LimeMessage),
                    dialogue.Id + "：LIME のメッセージは使わない（やりとりは電話だけ。2026-12-06）");
            }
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

        private const string GymSpot = "gym_bench";

        private static bool IsSaturday(GameSession session) => session.Progress.Calendar.Weekday == 5;

        private static VisitResult GoTo(GameSession session, string area, string spot)
        {
            var choice = session.ChooseArea(area);
            if (!choice.NeedsSpotChoice)
            {
                return choice.Result;
            }

            foreach (var candidate in choice.Spots)
            {
                if (candidate.Id == spot)
                {
                    return session.Visit(spot);
                }
            }

            return session.Visit(choice.Spots[0].Id);
        }

        private static GameSession SessionWith(int day, params string[] flags)
        {
            var session = new GameSession(Load());
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "aki_guide_done", "semi_won" })
            {
                session.Progress.Flags.Add(flag);
            }

            foreach (var flag in flags)
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.SetCalendar(new GameCalendar(null, day));
            return session;
        }

        private static void SkipTo(GameSession session, int day)
        {
            if (session.Phase == DayPhase.AfterAction)
            {
                session.EndDay();
            }

            session.Progress.SetCalendar(new GameCalendar(null, day));
        }

        [Test]
        public void 峠の3回目の光る物を見に行くのだけは土曜の夜()
        {
            var session = SessionWith(8); // 8日目は木曜

            var meet = session.ReadyToAct().Visit("touge");
            Assert.That(meet.Event.Id, Is.EqualTo("ev_fly_meet"));
            session.FinishBattle(meet, true);

            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_star"), "1回目は流れ星を楽しむ（曜日は問わない）");
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_light"), "2回目は土曜の夜に光る物の話");
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_talk"), "土曜でなければ光る物は見に行けない");

            SkipTo(session, 17); // 土曜
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_ufo"), "土曜の夜に、おじさんと UFO");
            Assert.That(session.Progress.Flags.Contains("ufo_seen"), Is.True);
            Assert.That(session.Progress.Flags.Contains("met_koyama"), Is.True);

            SkipTo(session, 24);
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_talk"), "それ以降は起きない");
        }

        [Test]
        public void エドガーの店で点検してから盗難のあとに行くと泥棒は着ぐるみと分かる()
        {
            var session = SessionWith(10, "aki_check_told");
            Assert.That(SpotIds(session.ReadyToAct(), "denkigai"), Does.Contain("junk_shop"));
            Assert.That(session.Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_check"));

            SkipTo(session, 24);
            session.ReadyToAct().Visit(GymSpot);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_theft_news_known"), "点検に来ていれば「心配だな」");

            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_closed"));
            Assert.That(session.Progress.Flags.Contains("thief_kigurumi"), Is.True);
        }

        [Test]
        public void 盗難より前にエドガーの店へ行っていないと真ルートは閉じる()
        {
            var session = SessionWith(24, "aki_check_told");
            session.ReadyToAct().Visit(GymSpot);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_theft_news"), "知らない店なら「物騒だなぁ」");

            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_stranger"), "休業中で入れない");

            SkipTo(session, 43);
            session.ReadyToAct().Visit(GymSpot);
            var end = session.EndDay();
            Assert.That(end.Event == null || end.Event.Event.Id != "ev_wafu_arrest_news", Is.True, "逮捕のニュースも出ない");
        }

        [Test]
        public void メイド喫茶で張り込んでたぬきに勝つと次の日に面会する()
        {
            var session = SessionWith(26, "met_wafu", "wafu_second", "knows_wafu_cafe",
                "aki_check_told", "edgar_checked", "theft_news", "thief_kigurumi");

            var girl = session.ReadyToAct().ChooseArea("denkigai");
            Assert.That(girl.Result.Event.Id, Is.EqualTo("ev_girl_tanuki"), "最近たぬきさん、いないの");

            var stakeout = session.ReadyToAct().Visit("maid_cafe");
            Assert.That(stakeout.Event.Id, Is.EqualTo("ev_tanuki_stakeout"));
            Assert.That(stakeout.BattleEnemyId, Is.EqualTo("en_wafuwafu"));
            Assert.That(session.FinishBattle(stakeout, false).Dialogue.Id, Is.EqualTo("dlg_tanuki_lose"));

            var again = session.ReadyToAct().Visit("maid_cafe");
            Assert.That(again.Event.Id, Is.EqualTo("ev_tanuki_stakeout"), "負けても期限までは、また張り込める");
            Assert.That(session.FinishBattle(again, true).Dialogue.Id, Is.EqualTo("dlg_tanuki_win"));
            session.EndDay();

            Assert.That(session.BeginDay().Event.Event.Id, Is.EqualTo("ev_wafu_visit"), "次の日の朝に面会");
        }

        [Test]
        public void 期限を過ぎると警察が捕まえて女の子にせがまれて面会する()
        {
            var session = SessionWith(43, "aki_check_told", "edgar_checked", "theft_news", "thief_kigurumi", "girl_tanuki");
            session.ReadyToAct().Visit(GymSpot);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_wafu_arrest_news"));

            var crying = session.ReadyToAct().ChooseArea("denkigai");
            Assert.That(crying.Result.Event.Id, Is.EqualTo("ev_girl_crying"));
            session.EndDay();
            Assert.That(session.BeginDay().Event.Event.Id, Is.EqualTo("ev_wafu_visit"));
        }

        [Test]
        public void 面会のあとエドガーに相談するとロボの顔のカバーをもらえる()
        {
            var session = SessionWith(45, "aki_check_told", "edgar_checked", "theft_news", "thief_kigurumi", "wafu_visit_due", "wafu_visited", "met_fly");
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_ask"));
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_wait"), "何日かかかる");
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_found"));
            Assert.That(session.Progress.Flags.Contains("jakecchi_cover"), Is.True);
            Assert.That(session.Progress.Flags.Contains("jakecchi_suspect"), Is.True);

            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_touge_receiver"), "峠の奥に組みかけの受信機");
        }

        [Test]
        public void 五十九日目の峠で小山と宇宙人に勝つと真エンド()
        {
            var session = SessionWith(59, "ufo_seen", "jakecchi_suspect", "jakecchi_cover");
            var koyama = session.ReadyToAct().Visit("touge");
            Assert.That(koyama.Event.Id, Is.EqualTo("ev_touge_koyama"));
            Assert.That(koyama.BattleEnemyId, Is.EqualTo("en_koyama"));
            Assert.That(session.FinishBattle(koyama, true).Dialogue.Id, Is.EqualTo("dlg_touge_koyama_win"));

            var alien = session.EndDay().Event;
            Assert.That(alien.Event.Id, Is.EqualTo("ev_alien_invasion"));
            Assert.That(alien.BattleEnemyId, Is.EqualTo("en_alien"));
            Assert.That(session.FinishBattle(alien, true).Dialogue.Id, Is.EqualTo("dlg_alien_defeated"));

            var finals = session.BeginDay();
            Assert.That(finals.Event.Event.Id, Is.EqualTo("ev_finals"));
            session.FinishBattle(finals.Event, true);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_end_true"));
        }

        [Test]
        public void 五十九日目に負けると夢オチで通常エンド()
        {
            var session = SessionWith(59, "ufo_seen", "jakecchi_suspect");
            var koyama = session.ReadyToAct().Visit("touge");
            Assert.That(session.FinishBattle(koyama, false).Dialogue.Id, Is.EqualTo("dlg_touge_lost"));
            var night = session.EndDay();
            Assert.That(night.Event == null || night.Event.Event.Id != "ev_alien_invasion", Is.True);

            var finals = session.BeginDay();
            session.FinishBattle(finals.Event, true);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_end_normal"));
        }

        [Test]
        public void 五十九日目に峠へ行かなければ気づかないエンド()
        {
            var session = SessionWith(59, "ufo_seen", "jakecchi_suspect", "jakecchi_cover");
            session.ReadyToAct().Visit(GymSpot);
            var night = session.EndDay();
            Assert.That(night.Event == null || night.Event.Event.Id != "ev_alien_invasion", Is.True);

            var finals = session.BeginDay();
            session.FinishBattle(finals.Event, true);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_end_unaware"));
        }

        [Test]
        public void 自分で足を運べば夏休みのうちに真エンドまで行ける()
        {
            var session = new GameSession(Load());

            PlayWholeSummer(session, () =>
            {
                var f = session.Progress.Flags;
                var day = session.Progress.Calendar.Day;
                if (day == 59)
                {
                    return GoTo(session, "touge", null);
                }

                if (f.Contains("aki_check_told") && !f.Contains("edgar_checked") && !f.Contains("theft_news"))
                {
                    return GoTo(session, "denkigai", "junk_shop");
                }

                if (!f.Contains("met_fly") || (!f.Contains("ufo_seen") && IsSaturday(session)))
                {
                    return GoTo(session, "touge", null);
                }

                if (!f.Contains("knows_wafu_cafe") && !f.Contains("theft_news"))
                {
                    return GoTo(session, "denkigai", "junk_shop");
                }

                if (f.Contains("theft_news") && !f.Contains("thief_kigurumi"))
                {
                    return GoTo(session, "denkigai", "junk_shop");
                }

                if (f.Contains("thief_kigurumi") && !f.Contains("girl_tanuki"))
                {
                    return GoTo(session, "denkigai", "junk_shop");
                }

                if (f.Contains("girl_tanuki") && !f.Contains("tanuki_caught"))
                {
                    return GoTo(session, "denkigai", "maid_cafe");
                }

                if (f.Contains("wafu_visited") && !f.Contains("jakecchi_cover"))
                {
                    return GoTo(session, "denkigai", "junk_shop");
                }

                return GoTo(session, "training", GymSpot);
            });

            var done = session.Progress.Flags;
            Assert.That(done.Contains("edgar_checked"), Is.True, "盗難より前にエドガーの店へ行っていない");
            Assert.That(done.Contains("ufo_seen"), Is.True, "峠で UFO を見ていない");
            Assert.That(done.Contains("knows_wafu_cafe"), Is.True, "ワフワフさんの行きつけを知らない");
            Assert.That(done.Contains("tanuki_caught"), Is.True, "張り込みでたぬきを捕まえていない");
            Assert.That(done.Contains("jakecchi_cover"), Is.True, "ロボの顔のカバーをもらっていない");
            Assert.That(done.Contains("alien_defeated"), Is.True, "宇宙人に勝っていない");
            Assert.That(done.Contains("end_true"), Is.True, "真エンドになっていない");
        }

        [Test]
        public void 最初の日曜は駅前のカップに王者が飛び入りして負けても続く()
        {
            var session = SessionWith(4);
            var start = session.BeginDay();
            Assert.That(start.Event.Event.Id, Is.EqualTo("ev_cup_champion"));
            Assert.That(start.Event.BattleEnemyId, Is.EqualTo("en_champion"));
            Assert.That(start.SkipsAction, Is.True);
            Assert.That(start.Event.Event.GameOverOnLose, Is.False, "負けてもゲームオーバーにならない");
            Assert.That(session.FinishBattle(start.Event, false).Dialogue.Id, Is.EqualTo("dlg_cup_champion_lose"));

            var lucky = SessionWith(4);
            var again = lucky.BeginDay();
            Assert.That(lucky.FinishBattle(again.Event, true).Dialogue.Id, Is.EqualTo("dlg_cup_champion_win"));
            Assert.That(lucky.Progress.Flags.Contains("champion_remembers"), Is.True, "お前の名前、覚えたからな");
        }

        [Test]
        public void RSPトーナメントは予選から決勝まで負けたらゲームオーバー()
        {
            var database = Load();
            var stages = new[] { ("ev_qualifier", 39), ("ev_tournament_round1", 46), ("ev_tournament_semi", 53), ("ev_tournament_semi_inoue", 53), ("ev_finals", 60), ("ev_finals_inoue", 60) };
            foreach (var (id, day) in stages)
            {
                var def = database.Events[id];
                Assert.That(def.DayMin, Is.EqualTo(day), id);
                Assert.That(def.GameOverOnLose, Is.True, id);
                Assert.That(new GameCalendar(null, day).IsSunday, Is.True, id + " は日曜");
            }

            // 予選の最後はヤンキー
            Assert.That(database.Events["ev_qualifier"].BattleEnemyIds.Last(), Is.EqualTo("en_yankee_rival"));

            // 本戦1回戦はジャン王子、準決勝は数見（井上のルートでは準決勝が王者）
            Assert.That(database.Events["ev_tournament_round1"].BattleEnemyIds.Single(), Is.EqualTo("en_prince"));
            Assert.That(database.Events["ev_tournament_semi"].BattleEnemyIds.Single(), Is.EqualTo("en_kazumi"));
            Assert.That(database.Events["ev_tournament_semi_inoue"].BattleEnemyIds.Single(), Is.EqualTo("en_champion"));

            // 数見は手を数える AI
            Assert.That(database.Enemy("en_kazumi").Strategy, Is.EqualTo(BattleStrategies.Counting));
        }

        [Test]
        public void 王子のファンクラブを考えておくと決勝の客席に応援に来る()
        {
            var database = Load();
            var choice = database.Dialogues["dlg_tournament_round1_win"].Nodes.Single(node => node.Id == "w8").Choices[1];
            Assert.That(choice.Effects.SetFlags, Does.Contain("prince_fanclub"));

            foreach (var id in new[] { "dlg_finals", "dlg_finals_inoue" })
            {
                var plain = new DialoguePlayer(database.Dialogues[id], new GameProgress());
                plain.Advance();
                Assert.That(plain.Current.Speaker, Is.Not.EqualTo("prince"), id);

                var progress = new GameProgress();
                progress.Flags.Add("prince_fanclub");
                var fan = new DialoguePlayer(database.Dialogues[id], progress);
                fan.Advance();
                fan.Advance();
                Assert.That(fan.Current.Speaker, Is.EqualTo("prince"), id);
            }
        }
    }
}

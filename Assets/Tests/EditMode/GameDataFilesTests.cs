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
        public void お知らせのノードには話し手がいない()
        {
            var database = Load();
            foreach (var dialogue in database.DialogueList)
            {
                foreach (var node in dialogue.Nodes)
                {
                    if (node.IsNotice)
                    {
                        Assert.That(node.Speaker, Is.Null, dialogue.Id + " " + node.Id);
                    }
                }
            }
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

            // 5日目、デンキ街を選んだ時点でりぼんと出会える（井上とめあとはもう会っている）
            progress.SetCalendar(new GameCalendar(null, 5, TimeSlot.Day));
            progress.Flags.Add("met_inoue");
            progress.Flags.Add("met_mea");
            var meet = selector.Select("game_center", progress);
            Assert.That(meet, Is.Not.Null);
            Assert.That(meet.Id, Is.EqualTo("ev_ribbon_meet"));

            var outcome = EventRunner.Apply(meet, progress);
            // 好感度の画面には、好感度が初めて上がったときに出る（「追加されました」のお知らせは出さない。2026-12-13）
            Assert.That(outcome.UnlockedAffectionHeroine, Is.Null);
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
        public void 通い続ければ夏休みのうちにりぼんと約束できる()
        {
            var session = new GameSession(Load());

            // LIME を交換するまでは、デンキ街のゲーセンへ。交換したら、毎日りぼんをデートに誘う（行ったことの無い行き先から）
            PlayWholeSummer(session, () =>
            {
                if (session.AvailableDates().Exists(d => d.Heroine == "ribbon"))
                {
                    return Date(session, "ribbon", "riverbank", "game_center");
                }

                return GoTo(session, "denkigai", "game_center");
            });

            var flags = session.Progress.Flags;
            Assert.That(flags.Contains("met_ribbon"), Is.True, "出会えていない");
            Assert.That(flags.Contains("ribbon_gamer_known"), Is.True, "りぼんがランキング1位だと知れていない");
            Assert.That(flags.Contains("lime_ribbon"), Is.True, "LIME を交換できていない");
            Assert.That(flags.Contains("ribbon_river_date"), Is.True, "河川敷のデートをしていない");
            Assert.That(flags.Contains("ribbon_charm"), Is.True, "チャームをもらえていない");
            Assert.That(flags.Contains("ribbon_wrist"), Is.True, "手首の場面で休むと約束できていない");
            Assert.That(flags.Contains("ribbon_promise"), Is.True, "河川敷で約束できていない");
            Assert.That(flags.Contains("ribbon_bad"), Is.False, "正解を選んでいるのに BAD に入っている");
            Assert.That(flags.Contains("couple_ribbon"), Is.True, "約束のあとは彼女として扱う（告白はエピローグの大会のあと）");
            Assert.That(flags.Contains("festival_done"), Is.True, "夏祭りに行けていない");
            var owned = session.Progress.OwnedAbilityIds;
            if (session.Progress.AffectionOf("ribbon") >= 70)
            {
                Assert.That(owned.Contains("ab_fullcombo"), Is.True, "好感度70なら河川敷でチャームが「フルコンボ」に進化する");
                Assert.That(owned.Contains("ab_onpu"), Is.False, "進化したら元のチャームは消える");
            }
            else
            {
                Assert.That(owned.Contains("ab_onpu"), Is.True, "音符のチャームをもらえていない");
            }
        }

        [Test]
        public void りぼんはゲーセンに5回通うとLIMEを交換してデートに誘える()
        {
            var session = RibbonSession(5, 0, "met_mea");
            Assert.That(session.ReadyToAct().Visit("game_center").Event.Id, Is.EqualTo("ev_ribbon_meet"));
            Assert.That(session.AvailableDates(), Is.Empty);
            Assert.That(session.ReadyToAct().Visit("game_center").Event, Is.Null, "2週目（8日目）までは何も起きない");
            session.EndDay();
            session.Progress.SetCalendar(new GameCalendar(null, 15, TimeSlot.Day));

            foreach (var id in new[] { "ev_ribbon_coins", "ev_ribbon_after_hours", "ev_ribbon_neighbor", "ev_ribbon_lime" })
            {
                var result = session.ReadyToAct().Visit("game_center");
                Assert.That(result.Event.Id, Is.EqualTo(id));
                PlayDialogueWithBestChoices(session, result);
            }

            Assert.That(session.AvailableDates().Select(d => d.Heroine), Is.EqualTo(new[] { "ribbon" }));
            session.EndDay();
            session.BeginDay();
            var invite = session.InviteDate("ribbon");
            Assert.That(invite.NeedsSpotChoice, Is.True);
            Assert.That(invite.CallDialogue.Id, Is.EqualTo("dlg_ribbon_date_call"));
            Assert.That(invite.Spots.Select(s => s.Place), Is.EqualTo(new[] { "denkigai", "riverbank" }), "ゲーセンはデンキ街にまとめる");
            Assert.That(session.AvailablePlaces().Exists(p => p.Id == "riverbank"), Is.False, "河原はデートでしか行けない");
        }

        [Test]
        public void デートの電話は行き先を決めたら相手のひと言を聞いて切る()
        {
            var database = Load();
            foreach (var date in database.Dates.Values)
            {
                Assert.That(date.CallEndDialogueId, Is.Not.Null, date.Heroine + "：電話を切る前のひと言が無い");
                var end = database.Dialogue(date.CallEndDialogueId);
                Assert.That(end.Nodes.Count, Is.GreaterThan(0));
                Assert.That(end.Nodes[0].Speaker, Is.Not.EqualTo("player"), date.Heroine + "：最後は相手が話して切る");
                foreach (var spot in date.Spots)
                {
                    Assert.That(new[] { "game_center", "anime_shop", "maid_cafe", "family_restaurant" }, Does.Not.Contain(spot.Place),
                        date.Heroine + "：デンキ街の中の店は、デートの行き先ではデンキ街にまとめる");
                }
            }
        }

        [TestCase(0, "もう音ゲーなんかやめろ")]
        [TestCase(1, "テーピングして、叩けよ")]
        public void りぼんの手首の場面で夢を否定するか止めないとBADに入る(int choice, string label)
        {
            var session = RibbonSession(36, 55, "met_ribbon", "ribbon_coins", "ribbon_after_hours", "ribbon_gamer_known",
                "lime_ribbon", "ribbon_river_date", "ribbon_charm");

            var wrist = session.InviteDate("ribbon");
            Assert.That(wrist.NeedsSpotChoice, Is.False, "誘ったときに「ゲーセンがいい」");
            Assert.That(wrist.Result.Event.Id, Is.EqualTo("ev_ribbon_wrist"));
            ChooseAt(session, wrist.Result, choice);

            Assert.That(session.Progress.Flags.Contains("ribbon_bad"), Is.True, label);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_ribbon_bad"));
            Assert.That(session.AvailableDates(), Is.Empty, "BAD のあとは誘えない");
        }

        [TestCase(0, "ゲーセンで待つ")]
        [TestCase(1, "デンキ街を探す")]
        public void りぼんを河川敷以外に探しに行くとBADに入る(int choice, string label)
        {
            var session = RibbonSession(27, 50, "met_ribbon", "ribbon_coins", "ribbon_after_hours", "ribbon_gamer_known",
                "lime_ribbon", "ribbon_river_date", "ribbon_charm", "ribbon_wrist");

            var visit = session.Visit("game_center");
            Assert.That(visit.Event.Id, Is.EqualTo("ev_ribbon_rest"), "休んでいるあいだ、ゲーセンにはいない");
            session.EndDay();
            session.BeginDay();

            var search = session.InviteDate("ribbon");
            Assert.That(search.Result.Event.Id, Is.EqualTo("ev_ribbon_search"), "電話の向こうで、あの台の曲が鳴っている");
            PlayDialogueWithBestChoices(session, search.Result);
            session.EndDay();
            session.BeginDay();
            Assert.That(session.AvailableDates().Exists(d => d.Heroine == "ribbon"), Is.False, "見つけるまでは誘えない");

            var found = session.ReadyToAct().Visit("game_center");
            Assert.That(found.Event.Id, Is.EqualTo("ev_ribbon_found"), "次の日、ゲーセンでりぼんを見つける");
            ChooseAt(session, found, choice);

            Assert.That(session.Progress.Flags.Contains("ribbon_bad"), Is.True, label);
            Assert.That(session.Progress.Flags.Contains("ribbon_promise"), Is.False);
        }

        private static GameSession RibbonSession(int day, int affection, params string[] flags)
        {
            var session = new GameSession(Load());
            session.Progress.SetCalendar(new GameCalendar(null, day, TimeSlot.Day));
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "aki_guide_done", "town_tour_done", "met_inoue" }.Concat(flags))
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.AddAffection("ribbon", affection);
            return session.ReadyToAct();
        }

        /// <summary>会話を最初の選択肢まで進めて、index 番目を選ぶ。</summary>
        private static void ChooseAt(GameSession session, VisitResult result, int index)
        {
            var player = session.CreateDialoguePlayer(result.Dialogue);
            while (!player.IsWaitingForChoice)
            {
                player.Advance();
            }

            player.Choose(index);
        }

        /// <summary>
        /// LIME でデートに誘う。誘ったときのイベントが起きればそれを返す。起きなければ電話の会話を流し、
        /// spots のうち選べる最初の行き先（無ければ一覧の最初）へ行く。
        /// </summary>
        private static VisitResult Date(GameSession session, string heroine, params string[] spots)
        {
            var invite = session.InviteDate(heroine);
            if (!invite.NeedsSpotChoice)
            {
                return invite.Result;
            }

            if (invite.CallDialogue != null)
            {
                PlayDialogueWithBestChoices(session, invite.CallDialogue);
            }

            var place = invite.Spots[0].Place;
            foreach (var spot in spots)
            {
                if (invite.Spots.Any(s => s.Place == spot) && NotYetOnDate(session, heroine, spot))
                {
                    place = spot;
                    break;
                }
            }

            return session.GoOnDate(heroine, place);
        }

        /// <summary>その行き先で、まだ起きていない一度きりのデートのイベントがあるか（無ければ次の候補を見る）。</summary>
        private static bool NotYetOnDate(GameSession session, string heroine, string place)
        {
            foreach (var def in session.Database.EventList)
            {
                if (def.Timing == EventTiming.Date && def.Heroine == heroine && def.Place == place && !def.Repeatable &&
                    !session.Progress.FiredEventIds.Contains(def.Id) &&
                    (def.Conditions?.FlagsRequired == null || def.Conditions.FlagsRequired.All(session.Progress.Flags.Contains)))
                {
                    return true;
                }
            }

            return false;
        }

        [Test]
        public void デンキ街を初めて選ぶと井上に会い_そのあとは行き先を選ぶ()
        {
            var session = new GameSession(Load());
            session.Progress.SetCalendar(new GameCalendar(null, 5, TimeSlot.Day));
            session.Progress.Flags.Add("prologue_done");
            session.Progress.Flags.Add("tutorial_done");
            session.Progress.Flags.Add("town_tour_done");

            // 井上との出会いは、デンキ街を押した時点で起きる（2026-12-13、本人）
            var first = session.ReadyToAct().ChooseArea("denkigai");
            Assert.That(first.NeedsSpotChoice, Is.False);
            Assert.That(first.Result.Event.Id, Is.EqualTo("ev_inoue_meet"));
            session.EndDay();

            session.Progress.SetCalendar(new GameCalendar(null, 6, TimeSlot.Day));
            var next = session.ReadyToAct().ChooseArea("denkigai");
            Assert.That(next.NeedsSpotChoice, Is.True, "2回目からは行き先を選ぶ");
            // ゲーセンとライブハウスは最初から選べる。ほかの子との出会いは、それぞれの行き先で起きる
            Assert.That(SpotIds(session, "denkigai"), Is.SupersetOf(new[] { "hokoten", "game_center", "live_house", "anime_shop", "maid_cafe" }));
            Assert.That(session.Visit("game_center").Event.Id, Is.EqualTo("ev_ribbon_meet"));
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
                    // 土曜（3日目）にあきと町を回るまでは、出かけられるのはジムだけ
                    var townOpen = session.Progress.Flags.Contains("town_tour_done");
                    PlayAndWin(session, townOpen ? action() : GoTo(session, "training", "gym_bench"));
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
                        else if (player.IsWaitingForMinigame)
                        {
                            player.FinishMinigame(session.Database.Minigame(player.Current.Minigame), 0, null);
                        }
                        else
                        {
                            player.Advance();
                        }
                    }
                }

                // 勝ったらそのまま続く対戦（59日目の夜の峠：小山 → 宇宙人）
                if (finish.FollowUp != null)
                {
                    PlayAndWin(session, finish.FollowUp);
                }
            }
        }

        private static void PlayDialogueWithBestChoices(GameSession session, VisitResult result)
        {
            if (result.HasDialogue)
            {
                PlayDialogueWithBestChoices(session, result.Dialogue);
            }
        }

        private static void PlayDialogueWithBestChoices(GameSession session, DialogueDef dialogue)
        {
            var player = session.CreateDialoguePlayer(dialogue);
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
                else if (player.IsWaitingForMinigame)
                {
                    player.FinishMinigame(session.Database.Minigame(player.Current.Minigame), 0, null);
                }
                else
                {
                    player.Advance();
                }

                Assert.That(++steps, Is.LessThan(500), "会話 " + dialogue.Id + " が終わらない");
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
            session.Progress.Flags.Add("town_tour_done");
            foreach (var flag in flags)
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.AddAffection("run", affection);
            return session;
        }

        [Test]
        public void るんのグッズ売りを手伝うと次に会うるいとLIMEを交換する()
        {
            var session = RunSession(20, TimeSlot.Day, 0, "met_run");

            var goods = session.ReadyToAct().Visit("live_house");
            Assert.That(goods.Event.Id, Is.EqualTo("ev_run_goods"));
            PlayDialogueWithBestChoices(session, goods);
            Assert.That(session.Progress.Flags.Contains("run_help"), Is.True);

            Assert.That(session.Progress.AffectionOf("run"), Is.EqualTo(5), "手伝って +5");
            Assert.That(session.AvailableDates(), Is.Empty, "まだ LIME を知らない");
            var otaku = session.StartFollowUpBattle(goods);
            Assert.That(otaku.Event.Id, Is.EqualTo("ev_run_otaku"), "助けたら、その場で厄介オタと勝負");
            session.FinishBattle(otaku, true);
            Assert.That(session.EndDay().Event?.Event.Id, Is.Not.EqualTo("ev_run_otaku"));

            var boy = session.ReadyToAct().Visit("live_house");
            Assert.That(boy.Event.Id, Is.EqualTo("ev_run_boy"));
            Assert.That(session.AvailableDates().Select(d => d.Heroine), Is.EqualTo(new[] { "run" }), "るいとしてデートに誘える");

            session.ReadyToAct();
            var invite = session.InviteDate("run");
            Assert.That(invite.NeedsSpotChoice, Is.True);
            Assert.That(invite.CallDialogue.Id, Is.EqualTo("dlg_run_date_call"));
            Assert.That(invite.Spots.Select(s => s.Place), Is.EqualTo(new[] { "denkigai" }));
        }

        [TestCase(true, true, "ev_festival_ribbon")]
        [TestCase(true, false, "ev_summer_festival")]
        [TestCase(false, false, "ev_summer_festival")]
        public void 物販で助けても見送ってもその夜の夏祭りは残る(bool help, bool win, string festival)
        {
            var session = RunSession(28, TimeSlot.Day, 0, "met_run");
            if (festival == "ev_festival_ribbon")
            {
                session.Progress.Flags.Add("lime_ribbon");
                session.Progress.AddAffection("ribbon", 45);
            }
            var goods = session.ReadyToAct().Visit("live_house");
            var player = session.CreateDialoguePlayer(goods.Dialogue);
            while (!player.IsFinished)
            {
                if (player.IsWaitingForChoice) player.Choose(help ? 0 : 1);
                else player.Advance();
            }
            var battle = session.StartFollowUpBattle(goods);
            Assert.That(battle != null, Is.EqualTo(help));
            if (help)
            {
                Assert.That(battle.BattleEnemyId, Is.EqualTo("en_otaku"));
                Assert.That(session.FinishBattle(battle, win).Dialogue.Id,
                    Is.EqualTo(win ? "dlg_run_otaku_win" : "dlg_run_otaku_lose"));
            }
            Assert.That(session.StartFollowUpBattle(goods), Is.Null);
            Assert.That(session.Calendar.Day, Is.EqualTo(28));
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo(festival));
            Assert.That(session.Calendar.Day, Is.EqualTo(29));
        }

        [Test]
        public void るいを32日目から誘うと断られた日にライブの事件が起きてライブハウスは閉じる()
        {
            var flags = new[] { "met_run", "run_goods", "run_help", "lime_rui" };

            var early = RunSession(31, TimeSlot.Day, 10, flags);
            Assert.That(early.ReadyToAct().InviteDate("run").NeedsSpotChoice, Is.True, "31日目までは普通にデートできる");

            var session = RunSession(32, TimeSlot.Day, 50, flags);
            var reveal = session.ReadyToAct().InviteDate("run");
            Assert.That(reveal.NeedsSpotChoice, Is.False, "断られる");
            Assert.That(reveal.Result.Event.Id, Is.EqualTo("ev_run_reveal"));
            Assert.That(session.Progress.Flags.Contains("run_revealed"), Is.True);

            session.ReadyToAct();
            Assert.That(SpotIds(session, "denkigai"), Does.Not.Contain("live_house"), "活動休止");

            var call = session.InviteDate("run");
            Assert.That(call.Result.Event.Id, Is.EqualTo("ev_run_noanswer"));
            PlayDialogueWithBestChoices(session, call.Result);
            Assert.That(session.Progress.AffectionOf("run"), Is.EqualTo(56), "出なくても、かけることで好感度が上がる");
        }

        [Test]
        public void 電話をかけ続けると外で再会し正しく向き合えばデートを重ねて引退ライブのあと恋人になる()
        {
            var session = RunSession(44, TimeSlot.Day, 57, "met_run", "run_goods", "lime_rui", "run_revealed");

            var call = session.ReadyToAct().InviteDate("run");
            Assert.That(call.Result.Event.Id, Is.EqualTo("ev_run_noanswer"));
            PlayDialogueWithBestChoices(session, call.Result);
            Assert.That(session.Progress.AffectionOf("run"), Is.GreaterThanOrEqualTo(60));

            // その日の行動のあと（帰り道）に、外でるいに出会う
            var outside = session.EndDay().Event;
            Assert.That(outside.Event.Id, Is.EqualTo("ev_run_outside"));
            PlayDialogueWithBestChoices(session, outside);
            Assert.That(session.Progress.Flags.Contains("run_good"), Is.True);
            Assert.That(session.Progress.Flags.Contains("run_bad"), Is.False);

            var date1 = Date(session.ReadyToAct(), "run", "denkigai");
            Assert.That(date1.Event.Id, Is.EqualTo("ev_date_run_21"), "電話に出るようになり、デンキ街でデート（まずは、グッズ売り場にいたわけ）");
            Assert.That(date1.Dialogue.Id, Is.EqualTo("dlg_rui_date1"));
            PlayDialogueWithBestChoices(session, date1);

            Assert.That(session.Progress.Flags.Contains("couple_run"), Is.False, "引退ライブは無く、解散したあとも友だちのまま");

            // 好感度70で、貸切のライブハウスに呼ばれる（その日の行動のあと）
            session.Progress.OwnedAbilityIds.Add("ab_centerpiece");
            session.Progress.AddAffection("run", 70 - session.Progress.AffectionOf("run"));
            // デートの日の夜（44日目）に呼ばれる
            var live = session.EndDay().Event;
            Assert.That(live.Event.Id, Is.EqualTo("ev_run_private_live"), "貸切の引退ライブ");
            Assert.That(session.Progress.Flags.Contains("couple_run"), Is.True);
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_encore"), Is.True, "チャームが「アンコール」に進化する");
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_centerpiece"), Is.False);
        }

        [Test]
        public void 好感度が70に届かないとるんの貸切ライブは起きず恋人にもならない()
        {
            var session = RunSession(50, TimeSlot.Day, 69, "met_run", "run_goods", "lime_rui", "run_revealed", "run_good");
            session.Progress.Flags.Add("prologue_done");
            PlayDialogueWithBestChoices(session, GoTo(session.ReadyToAct(), "training", GymSpot));
            var end = session.EndDay();
            Assert.That(end.Event?.Event.Id, Is.Not.EqualTo("ev_run_private_live"));
            Assert.That(session.Progress.Flags.Contains("couple_run"), Is.False);
        }

        [Test]
        public void 通い続ければ夏休みのうちにるんと恋人になれる()
        {
            var session = new GameSession(Load());

            // 出会うまではデンキ街。LIME を交換したら毎日るいをデートに誘い、交換するまではライブハウス。
            // 引退ライブの時期はデンキ街、それ以外はトレーニング
            PlayWholeSummer(session, () =>
            {
                var flags = session.Progress.Flags;
                if (session.AvailableDates().Exists(d => d.Heroine == "run"))
                {
                    return Date(session, "run", "denkigai");
                }

                if (SpotIds(session, "denkigai").Contains("live_house"))
                {
                    return GoTo(session, "denkigai", "live_house");
                }

                if (!flags.Contains("met_run"))
                {
                    return GoTo(session, "denkigai", null);
                }

                return GoTo(session, "training", "gym_bench");
            });

            var result = session.Progress.Flags;
            Assert.That(result.Contains("met_run"), Is.True, "出会えていない");
            Assert.That(result.Contains("lime_rui"), Is.True, "るいと LIME を交換できていない");
            Assert.That(result.Contains("run_revealed"), Is.True, "正体が明かされていない");
            Assert.That(result.Contains("run_outside_met"), Is.True, "外で再会できていない");
            Assert.That(result.Contains("rui_charm"), Is.True, "山場の前にチャームをもらえていない");
            var owned = session.Progress.OwnedAbilityIds;
            if (session.Progress.AffectionOf("run") >= 70)
            {
                Assert.That(result.Contains("couple_run"), Is.True, "好感度70なら貸切ライブのあと恋人になる");
                Assert.That(owned.Contains("ab_encore"), Is.True);
            }
            else
            {
                Assert.That(result.Contains("couple_run"), Is.False, "好感度70に届かなければ恋人にならない");
                Assert.That(owned.Contains("ab_centerpiece"), Is.True);
            }
        }

        [Test]
        public void るいの性別をなかったことにするとBADに入る()
        {
            var session = RunSession(44, TimeSlot.Day, 60, "met_run", "run_goods", "lime_rui", "run_revealed");

            session.ReadyToAct().Visit("gym_bench");
            var outside = session.EndDay().Event;
            Assert.That(outside.Event.Id, Is.EqualTo("ev_run_outside"));
            ChooseAt(session, outside, 1); // 「男でも女でも、関係ないって」

            Assert.That(session.Progress.Flags.Contains("run_bad"), Is.True);
            session.ReadyToAct().Visit("gym_bench");
            var bad = session.EndDay().Event;
            Assert.That(bad.Event.Id, Is.EqualTo("ev_run_bad"));
            Assert.That(session.AvailableDates(), Is.Empty, "もう誘えない");
        }

        [Test]
        public void 駅前ジャンブレカップはRSPトーナメントの前の日曜に開かれる()
        {
            var database = Load();
            var selector = new EventSelector(database.EventList);
            var progress = new GameProgress();
            progress.Flags.Add("tutorial_done");
            progress.Flags.Add("met_shal"); // 出会う前は、7日目以降の最初の駅前広場がしゃるとの出会いになる（下の別のテスト）

            var cups = 0;
            var shalTalks = 0;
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
                if (def.Id == "ev_shal_talk" || def.Id.StartsWith("ev_shal_video") || def.Id.StartsWith("ev_shal_cook"))
                {
                    // しゃるの撮影は3日に1回（1・4・7…日目）。大会の日は大会が先
                    Assert.That((day - 1) % 3, Is.EqualTo(0), day + "日目にしゃるの会話");
                    shalTalks++;
                }
                else if (isCup)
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
            Assert.That(shalTalks, Is.GreaterThan(10));
        }

        [Test]
        public void しゃるとは7日目以降の駅前広場で出会い_そのあとは3日に1回撮影の会話になる()
        {
            var database = Load();
            var selector = new EventSelector(database.EventList);
            var progress = new GameProgress();
            progress.Flags.Add("tutorial_done");

            progress.SetCalendar(new GameCalendar(null, 6, TimeSlot.Day));
            Assert.That(selector.Select("street_square", progress).Id, Does.StartWith("ev_street_match_"), "6日目はまだ出会わない");

            progress.SetCalendar(new GameCalendar(null, 8, TimeSlot.Day));
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_meet"));
            Assert.That(database.Places.ContainsKey("park"), Is.False, "公園はやめた");

            progress.Flags.Add("met_shal");
            progress.SetCalendar(new GameCalendar(null, 9, TimeSlot.Day));
            Assert.That(selector.Select("street_square", progress).Id, Does.StartWith("ev_street_match_"));
            progress.SetCalendar(new GameCalendar(null, 10, TimeSlot.Day));
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_video1"), "最初の3回は動画の企画を順番に");
            progress.Flags.Add("shal_video1");
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_video2"));
            progress.Flags.Add("shal_video2");
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_video3"));
            progress.Flags.Add("shal_video3");
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_cook1"), "そのあと料理配信の話");
            progress.Flags.Add("shal_cook_why");
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_cook2"));
            progress.Flags.Add("shal_cook_note");
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_cook3"), "味見は、しゃるの味でいいと言うまでくり返す");
            progress.Flags.Add("shal_own_taste");
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_cook4"));
            progress.Flags.Add("shal_cook_stream");
            Assert.That(selector.Select("street_square", progress).Id, Is.EqualTo("ev_shal_cook5"), "最後に店を開ける");
            progress.Flags.Add("shal_cafe_reopen");
            var talk = selector.Select("street_square", progress);
            Assert.That(talk.Id, Is.EqualTo("ev_shal_talk"), "そのあとは料理・解説・インタビューからランダム");
            Assert.That(talk.DialoguePool.Count, Is.EqualTo(3));
        }

        [Test]
        public void 野良試合の相手は時期で強くなる()
        {
            var database = Load();
            var selector = new EventSelector(database.EventList);
            var progress = new GameProgress();
            progress.Flags.Add("tutorial_done");
            progress.Flags.Add("met_shal");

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

            // しゃるの撮影（3日に1回）にならない日で比べる
            Assert.That(MaxHpAt(12), Is.LessThan(MaxHpAt(30)));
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
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "town_tour_done", "met_inoue", "inoue_bill_done" })
            {
                session.Progress.Flags.Add(flag);
            }

            session.Progress.AddAffection("inoue", 50);
            return session;
        }

        [Test]
        public void 条件を満たすと準決勝で王者と当たり決勝は井上になる()
        {
            var session = InoueAtStory();
            session.Progress.Flags.Add("inoue_resolved");
            session.Progress.Flags.Add("round1_won");
            session.Progress.AddAffection("inoue", 20);
            session.Progress.OwnedAbilityIds.Add("ab_yomikiri");
            session.Progress.EquippedAbilityId = "ab_yomikiri";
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
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_mikiri"), Is.True, "決勝でチャームが「見切り」に進化する");
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_yomikiri"), Is.False);
            Assert.That(finish.Dialogue.Id, Is.EqualTo("dlg_inoue_confess"), "勝ったあとに告白");

            Assert.That(session.EndDay().HasNextDay, Is.False);
        }

        [Test]
        public void 井上との決勝で負けるとライバルの結末を迎える()
        {
            var session = InoueAtStory();
            session.Progress.Flags.Add("semi_won");
            session.Progress.Flags.Add("inoue_finals");
            session.Progress.SetCalendar(new GameCalendar(null, 60));

            var start = session.BeginDay();
            Assert.That(start.Event.Event.Id, Is.EqualTo("ev_finals_inoue"));
            Assert.That(start.Event.Event.GameOverOnLose, Is.False);

            var finish = session.FinishBattle(start.Event, false);
            Assert.That(finish.Dialogue.Id, Is.EqualTo("dlg_inoue_rival"));
            Assert.That(session.Progress.Flags, Does.Contain("inoue_end"));
            Assert.That(session.Progress.Flags, Does.Contain("inoue_rival"));
            Assert.That(session.Progress.Flags, Does.Not.Contain("couple_inoue"));
            Assert.That(session.EndDay().HasNextDay, Is.False);
        }

        [TestCase("ev_ribbon_found", "ribbon")]
        [TestCase("ev_mea_duel", "mea")]
        [TestCase("ev_run_private_live", "run")]
        [TestCase("ev_nana_couple", "nana")]
        [TestCase("ev_finals_inoue", "inoue")]
        public void 交際成立イベントはほかの四人との交際中に発生しない(string eventId, string heroine)
        {
            var forbidden = Load().Events[eventId].Conditions.FlagsForbidden;
            foreach (var partner in new[] { "ribbon", "mea", "run", "nana", "inoue" }.Where(id => id != heroine))
            {
                Assert.That(forbidden, Does.Contain("couple_" + partner), eventId);
            }
        }

        [TestCase("couple_ribbon")]
        [TestCase("couple_mea")]
        [TestCase("couple_run")]
        [TestCase("couple_nana")]
        public void 交際中は井上の決勝条件を満たしていても井上戦にならない(string partnerFlag)
        {
            var session = InoueAtStory();
            session.Progress.Flags.Add("semi_won");
            session.Progress.Flags.Add("inoue_finals");
            session.Progress.Flags.Add(partnerFlag);
            session.Progress.SetCalendar(new GameCalendar(null, 60));

            Assert.That(session.BeginDay().Event.Event.Id, Is.EqualTo("ev_finals"));
            Assert.That(session.Progress.Flags, Does.Contain(partnerFlag));
            Assert.That(session.Progress.Flags, Does.Not.Contain("couple_inoue"));
        }

        [Test]
        public void 決勝で読み切りを付けていなければチャームの場面は無く進化もしない()
        {
            var session = InoueAtStory();
            session.Progress.Flags.Add("inoue_resolved");
            session.Progress.Flags.Add("semi_won");
            session.Progress.Flags.Add("inoue_finals");
            session.Progress.OwnedAbilityIds.Add("ab_yomikiri");
            session.Progress.SetCalendar(new GameCalendar(null, 60));

            var start = session.BeginDay();
            Assert.That(start.Event.Event.Id, Is.EqualTo("ev_finals_inoue"));
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_mikiri"), Is.False, "付けていないので覚醒しない");
            Assert.That(session.Progress.OwnedAbilityIds.Contains("ab_yomikiri"), Is.True);

            var player = session.CreateDialoguePlayer(start.Event.Dialogue);
            var ids = new System.Collections.Generic.List<string>();
            while (!player.IsFinished)
            {
                ids.Add(player.Current.Id);
                player.Advance();
            }

            Assert.That(ids, Does.Not.Contain("f8b"), "「そのチャーム、まだ付けてくれてるんだ」は出ない");
            Assert.That(ids, Does.Contain("f9"));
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
                Assert.That(database.Dialogues[id].Nodes[0].Background, Is.EqualTo("room_night"), id + "（持ち帰った焼き鳥を食べる夜の部屋）");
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
            foreach (var flag in new[] { "prologue_done", "tutorial_done", "aki_guide_done", "town_tour_done", "semi_won" })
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

            Assert.That(session.AvailablePlaces().Exists(a => a.Id == "touge"), Is.False, "峠はフライに会うまで行けない");
            var meet = session.ReadyToAct().Visit("street_square");
            Assert.That(meet.Event.Id, Is.EqualTo("ev_fly_meet"), "フライには駅前広場の野良試合で会う");
            var fly = session.Database.Events["ev_fly_meet"];
            var match = session.Database.Events["ev_street_match_1"];
            Assert.That(fly.Effects.Trains, Is.Empty, "経験値はバトルの前には入らない");
            Assert.That(fly.WinEffects.Trains.Select(t => t.Gain.Exp), Is.EqualTo(match.WinEffects.Trains.Select(t => t.Gain.Exp)), "勝ったときは野良試合と同じ");
            Assert.That(fly.LoseEffects.Trains.Select(t => t.Gain.Exp), Is.EqualTo(match.LoseEffects.Trains.Select(t => t.Gain.Exp)), "負けたときも野良試合と同じ");
            session.FinishBattle(meet, true);

            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_star"), "1回目は流れ星を楽しむ（曜日は問わない）");
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_light"), "2回目は土曜の夜に光る物の話");
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.Not.EqualTo("ev_fly_ufo"), "土曜でなければ光る物は見に行けない");

            SkipTo(session, 17); // 土曜
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_fly_ufo"), "土曜の夜に、おじさんと UFO");
            Assert.That(session.Progress.Flags.Contains("ufo_seen"), Is.True);
            Assert.That(session.Progress.Flags.Contains("met_koyama"), Is.True);

            SkipTo(session, 24);
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.Not.EqualTo("ev_fly_ufo"), "それ以降は起きない");
        }

        [Test]
        public void エドガーの店で点検してから盗難のあとに行くと泥棒は着ぐるみと分かる()
        {
            var session = SessionWith(10, "aki_check_told");
            Assert.That(SpotIds(session.ReadyToAct(), "denkigai"), Does.Contain("junk_shop"));
            Assert.That(session.Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_check"));

            SkipTo(session, 28);
            session.ReadyToAct().Visit(GymSpot);
            Assert.That(session.EndDay().Event?.Event.Id, Is.Not.EqualTo("ev_theft_news_known"), "盗難のニュースは5週目から");
            SkipTo(session, 29);
            session.ReadyToAct().Visit(GymSpot);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_theft_news_known"), "点検に来ていれば「心配だな」");

            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_closed"));
            Assert.That(session.Progress.Flags.Contains("thief_kigurumi"), Is.True);
        }

        [Test]
        public void 盗難より前にエドガーの店へ行っていないと真ルートは閉じる()
        {
            var session = SessionWith(29, "aki_check_told");
            session.ReadyToAct().Visit(GymSpot);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_theft_news"), "知らない店なら「物騒だなぁ」");

            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_stranger"), "休業中で入れない");

            SkipTo(session, 36);
            session.ReadyToAct().Visit(GymSpot);
            var end = session.EndDay();
            Assert.That(end.Event == null || end.Event.Event.Id != "ev_wafu_arrest_news", Is.True, "逮捕のニュースも出ない");
        }

        [Test]
        public void メイドカフェで張り込んでたぬきに勝つと次の日に面会する()
        {
            var session = SessionWith(30, "met_wafu", "wafu_second", "knows_wafu_cafe",
                "aki_check_told", "edgar_checked", "theft_news", "thief_kigurumi");

            var girl = session.ReadyToAct().Visit("hokoten");
            Assert.That(girl.Event.Id, Is.EqualTo("ev_girl_tanuki"), "最近たぬきさん、いないの");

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
            var session = SessionWith(36, "aki_check_told", "edgar_checked", "theft_news", "thief_kigurumi", "girl_tanuki", "knows_wafu_cafe");
            Assert.That(session.ReadyToAct().Visit("maid_cafe").Event?.Id, Is.Not.EqualTo("ev_tanuki_stakeout"), "張り込めるのは5週目（35日目）まで");
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_wafu_arrest_news"));

            var crying = session.ReadyToAct().Visit("hokoten");
            Assert.That(crying.Event.Id, Is.EqualTo("ev_girl_crying"));
            session.EndDay();
            Assert.That(session.BeginDay().Event.Event.Id, Is.EqualTo("ev_wafu_visit"));
        }

        [Test]
        public void 面会のあとエドガーに相談するとロボの顔のカバーをもらえる()
        {
            var session = SessionWith(35, "aki_check_told", "edgar_checked", "theft_news", "thief_kigurumi", "wafu_visit_due", "wafu_visited", "met_fly");
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event?.Id, Is.Not.EqualTo("ev_edgar_ask"), "調べはじめるのは6週目から");
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_ask"));
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_wait"), "何日かかかる");
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event?.Id, Is.Not.EqualTo("ev_edgar_found"), "結果が出るのは7週目");
            SkipTo(session, 43);
            Assert.That(session.ReadyToAct().Visit("junk_shop").Event.Id, Is.EqualTo("ev_edgar_found"));
            Assert.That(session.Progress.Flags.Contains("jakecchi_cover"), Is.True);
            Assert.That(session.Progress.Flags.Contains("jakecchi_suspect"), Is.True);

            Assert.That(session.ReadyToAct().Visit("touge").Event?.Id, Is.Not.EqualTo("ev_touge_receiver"), "受信機は8週目から");
            SkipTo(session, 50);
            Assert.That(session.ReadyToAct().Visit("touge").Event.Id, Is.EqualTo("ev_touge_receiver"), "峠の奥に組みかけの受信機");
        }

        [Test]
        public void 五十九日目の夜に峠で小山と宇宙人に勝つと真エンド()
        {
            var session = SessionWith(59, "met_fly", "ufo_seen", "jakecchi_suspect", "jakecchi_cover");
            session.ReadyToAct().Visit(GymSpot);
            var koyama = session.EndDay().Event;
            Assert.That(koyama.Event.Id, Is.EqualTo("ev_touge_koyama"), "条件がそろっていれば、59日目の夜に必ず起きる");
            Assert.That(koyama.BattleEnemyId, Is.EqualTo("en_koyama"));
            var beaten = session.FinishBattle(koyama, true);
            Assert.That(beaten.Dialogue.Id, Is.EqualTo("dlg_touge_koyama_win"));

            var alien = beaten.FollowUp;
            Assert.That(alien, Is.Not.Null, "小山に勝ったら、そのまま宇宙人と戦う");
            Assert.That(alien.Event.Id, Is.EqualTo("ev_alien_invasion"));
            Assert.That(alien.BattleEnemyId, Is.EqualTo("en_alien"));
            var defeated = session.FinishBattle(alien, true);
            Assert.That(defeated.Dialogue.Id, Is.EqualTo("dlg_alien_defeated"));
            Assert.That(defeated.FollowUp, Is.Null);

            var finals = session.BeginDay();
            Assert.That(finals.Event.Event.Id, Is.EqualTo("ev_finals"));
            session.FinishBattle(finals.Event, true);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_end_true"));
        }

        [Test]
        public void 五十九日目に小山に負けると夢オチで通常エンド()
        {
            var session = SessionWith(59, "met_fly", "ufo_seen", "jakecchi_suspect");
            session.ReadyToAct().Visit(GymSpot);
            var koyama = session.EndDay().Event;
            var lost = session.FinishBattle(koyama, false);
            Assert.That(lost.Dialogue.Id, Is.EqualTo("dlg_touge_lost"));
            Assert.That(lost.FollowUp, Is.Null, "負けたら宇宙人戦は無い");

            var finals = session.BeginDay();
            session.FinishBattle(finals.Event, true);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_end_normal"));
        }

        [Test]
        public void 峠の夜の条件がそろっていなければ気づかないエンド()
        {
            var session = SessionWith(59, "met_fly", "ufo_seen");
            session.ReadyToAct().Visit(GymSpot);
            var night = session.EndDay();
            Assert.That(night.Event == null || night.Event.Event.Id != "ev_touge_koyama", Is.True);

            var finals = session.BeginDay();
            session.FinishBattle(finals.Event, true);
            Assert.That(session.EndDay().Event.Event.Id, Is.EqualTo("ev_end_unaware"));
        }

        [Test]
        public void 峠の夜は話を最後まで見た人だけを連れて行ける()
        {
            var database = Load();
            var dialogue = database.Dialogues["dlg_touge_koyama"];
            var choiceNode = dialogue.Nodes.Single(node => node.HasChoices);

            var alone = new DialoguePlayer(dialogue, new GameProgress());
            while (!alone.IsFinished && !alone.IsWaitingForChoice && alone.Current.Id != "o1")
            {
                alone.Advance();
            }

            Assert.That(alone.Current.Id, Is.EqualTo("o1"), "だれもいなければ選ばずに1人で行く");

            var progress = new GameProgress();
            progress.Flags.Add("fly_side5");
            progress.Flags.Add("touge_partner_ok");
            var player = new DialoguePlayer(dialogue, progress);
            while (!player.IsWaitingForChoice)
            {
                player.Advance();
            }

            Assert.That(player.Current.Choices.Select(c => c.Text), Is.EqualTo(new[] { "フライを呼ぶ", "1人で行く" }));
            player.Choose(0);
            Assert.That(progress.Flags.Contains("touge_with_fly"), Is.True);
            Assert.That(choiceNode.Choices.Count, Is.EqualTo(10));
        }

        [Test]
        public void 自分で足を運べば夏休みのうちに真エンドまで行ける()
        {
            var session = new GameSession(Load());

            PlayWholeSummer(session, () =>
            {
                var f = session.Progress.Flags;
                var day = session.Progress.Calendar.Day;
                if (f.Contains("aki_check_told") && !f.Contains("edgar_checked") && !f.Contains("theft_news"))
                {
                    return GoTo(session, "denkigai", "junk_shop");
                }

                if (!f.Contains("met_fly"))
                {
                    return GoTo(session, "street_square", null);
                }

                if (!f.Contains("ufo_seen") && IsSaturday(session))
                {
                    return GoTo(session, "touge", null);
                }

                if (!f.Contains("knows_wafu_cafe") && !f.Contains("theft_news"))
                {
                    return GoTo(session, "denkigai", "hokoten");
                }

                if (f.Contains("theft_news") && !f.Contains("thief_kigurumi"))
                {
                    return GoTo(session, "denkigai", "junk_shop");
                }

                if (f.Contains("thief_kigurumi") && !f.Contains("girl_tanuki"))
                {
                    return GoTo(session, "denkigai", "hokoten");
                }

                if (f.Contains("girl_tanuki") && !f.Contains("tanuki_caught"))
                {
                    return GoTo(session, "denkigai", "maid_cafe");
                }

                if (f.Contains("wafu_visited") && !f.Contains("jakecchi_cover"))
                {
                    return GoTo(session, "denkigai", "junk_shop");
                }

                // ジムに行く体力が無ければ休む（2026-12-08）
                return session.Progress.Stamina >= 30 ? GoTo(session, "training", GymSpot) : session.Rest();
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
        public void チュートリアルは金曜にジャケッチとジム_土曜にあきと町を回って行き先が開く()
        {
            var session = new GameSession(Load());
            session.Progress.SetCalendar(new GameCalendar(null, 2));
            session.Progress.Flags.Add("prologue_done");
            session.Progress.Flags.Add("tutorial_done");

            // 金曜：あきが家に来て、ジャケッチの使い方を1つずつ。チャームは案内より前に持っている
            var friday = session.BeginDay();
            Assert.That(friday.Event.Event.Id, Is.EqualTo("ev_aki_guide"));
            Assert.That(friday.SkipsAction, Is.False);
            Assert.That(session.Progress.OwnedAbilityIds, Does.Contain("ab_okawari"), "焼き鳥屋のチャーム「おかわり」");
            var guide = friday.Event.Dialogue.Nodes.Single(n => n.HasJakecchiGuide);
            Assert.That(guide.JakecchiGuide.Select(s => s.Task), Is.EqualTo(new[] { JakecchiGuideTask.Charm, JakecchiGuideTask.Art, JakecchiGuideTask.Close }));

            // 出かけられるのはジムだけ
            Assert.That(session.AvailablePlaces().Select(p => p.Id), Is.EqualTo(new[] { "training" }));
            session.Visit(GymSpot);
            session.EndDay();

            // 土曜：あきと駅前広場とデンキ街を回って、その日は終わる
            var saturday = session.BeginDay();
            Assert.That(saturday.Event.Event.Id, Is.EqualTo("ev_aki_tour"));
            Assert.That(saturday.SkipsAction, Is.True);
            Assert.That(session.Progress.Flags.Contains("town_tour_done"), Is.True);
            var places = session.AvailablePlaces().Select(p => p.Id).ToList();
            Assert.That(places, Does.Contain("street_square"));
            Assert.That(places, Does.Contain("denkigai"));
            Assert.That(places, Does.Not.Contain("touge"), "峠はフライに会ってから");
            session.EndDay();

            // 日曜：駅前カップ
            Assert.That(session.BeginDay().Event.Event.Id, Is.EqualTo("ev_cup_champion"));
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
            var stages = new[] { ("ev_qualifier", 39), ("ev_tournament_round1", 46), ("ev_tournament_semi", 53), ("ev_tournament_semi_inoue", 53), ("ev_finals", 60) };
            foreach (var (id, day) in stages)
            {
                var def = database.Events[id];
                Assert.That(def.DayMin, Is.EqualTo(day), id);
                Assert.That(def.GameOverOnLose, Is.True, id);
                Assert.That(new GameCalendar(null, day).IsSunday, Is.True, id + " は日曜");
            }

            // 井上のルートの決勝だけは、負けてもゲームオーバーにならない（井上が優勝するノーマルエンド）
            Assert.That(database.Events["ev_finals_inoue"].GameOverOnLose, Is.False);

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

        [Test]
        public void 会話で流す映像は_StreamingAssetsのMoviesにそろっている()
        {
            var database = Load();
            var streamingAssets = Path.GetDirectoryName(FindDataDirectory());
            var count = 0;
            foreach (var dialogue in database.DialogueList)
            {
                foreach (var node in dialogue.Nodes)
                {
                    if (!node.HasMovie)
                    {
                        continue;
                    }

                    count++;
                    var path = Path.Combine(streamingAssets, DialogueNode.MoviePath(node.Movie));
                    Assert.That(File.Exists(path), Is.True, dialogue.Id + " ノード " + node.Id + " の映像 " + path);
                }
            }

            Assert.That(count, Is.GreaterThan(0));
        }

        private static string FestivalWith(params (string heroine, int affection, string[] flags)[] girls)
        {
            var database = Load();
            var selector = new JeanKenChan.Core.Events.EventSelector(database.EventList);
            var progress = new GameProgress();
            progress.SetCalendar(new GameCalendar(null, 28, TimeSlot.Day));
            foreach (var (heroine, affection, flags) in girls)
            {
                progress.AddAffection(heroine, affection);
                foreach (var flag in flags)
                {
                    progress.Flags.Add(flag);
                }
            }

            return selector.Select(JeanKenChan.Core.Events.EventTiming.AfterAction, progress)?.Id;
        }

        [Test]
        public void 夏祭りは好感度40以上でいちばん高い子と行く()
        {
            Assert.That(FestivalWith(("ribbon", 45, new[] { "lime_ribbon" }), ("mea", 50, new[] { "lime_mea" }), ("nana", 40, new[] { "lime_nana" })),
                Is.EqualTo("ev_festival_mea"));
            Assert.That(FestivalWith(("ribbon", 45, new[] { "lime_ribbon" }), ("inoue", 41, new[] { "lime_inoue" })), Is.EqualTo("ev_festival_ribbon"));
            Assert.That(FestivalWith(("run", 45, new[] { "lime_rui" })), Is.EqualTo("ev_festival_run"));
            Assert.That(FestivalWith(("nana", 40, new[] { "lime_nana" })), Is.EqualTo("ev_festival_nana"), "40ちょうどでも行く");
        }

        [Test]
        public void 夏祭りに行ける子がいなければあきと行く()
        {
            Assert.That(FestivalWith(), Is.EqualTo("ev_summer_festival"));
            Assert.That(FestivalWith(("ribbon", 39, new[] { "lime_ribbon" }), ("mea", 39, new[] { "lime_mea" })), Is.EqualTo("ev_summer_festival"), "40に届かない");
            Assert.That(FestivalWith(("inoue", 60, new string[0])), Is.EqualTo("ev_summer_festival"), "LIME を知らない子とは行かない");
        }

        [Test]
        public void 夏祭りでいちばん好感度が高い子が行けないときは次に高い子と行く()
        {
            Assert.That(FestivalWith(("run", 60, new[] { "lime_rui", "run_revealed" }), ("ribbon", 42, new[] { "lime_ribbon" })),
                Is.EqualTo("ev_festival_ribbon"), "正体が分かったあとのるいは電話に出ない");
            Assert.That(FestivalWith(("inoue", 60, new[] { "lime_inoue", "inoue_seen" })), Is.EqualTo("ev_summer_festival"), "駅前カップのあとの井上は来ない");
        }
    }
}

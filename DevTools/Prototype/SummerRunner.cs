using System;
using System.Collections.Generic;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Prototype
{
    /// <summary>
    /// 夏休みを頭から通しで遊ぶ。
    /// ぶらつき先を選ぶ → イベント（会話・バトル）かトレーニング → 次の行動、を繰り返す。
    /// </summary>
    public static class SummerRunner
    {
        public static int Run(GameDatabase database, int seed)
        {
            var random = new XorShiftRandom(seed);
            var session = new GameSession(database);

            Console.WriteLine("=== ジャンブレ！（試作版）===");
            Console.WriteLine("夏休みは " + session.Calendar.Rules.TotalDays + "日、1日1行動で合計 " +
                              session.Calendar.Rules.TotalActions + " 行動。");
            Console.WriteLine("q でいつでもやめられます。");

            try
            {
                while (!session.Calendar.IsFinished)
                {
                    if (!PlayOneDay(database, session, random))
                    {
                        break;
                    }
                }
            }
            catch (Ui.QuitException)
            {
                Console.WriteLine();
                Console.WriteLine("中断しました。");
                PrintSummary(session);
                return 0;
            }

            Ui.Rule("夏休み終了");
            PrintSummary(session);
            return 0;
        }

        private static bool PlayOneDay(GameDatabase database, GameSession session, IRandomSource random)
        {
            var calendar = session.Calendar;
            Ui.Rule(calendar.Day + "日目（" + calendar.WeekdayLabel + "）" +
                    "（残り " + calendar.RemainingActions + " 日）");

            var start = session.BeginDay();
            if (start.Event != null)
            {
                Console.WriteLine();
                Console.WriteLine("〔朝〕");
                PlayEventResult(database, session, start.Event, random);
            }

            if (!start.SkipsAction)
            {
                PlayOneAction(database, session, random);
            }

            var end = session.EndDay();
            if (end.Event != null)
            {
                Console.WriteLine();
                Console.WriteLine("〔夜〕");
                PlayEventResult(database, session, end.Event, random);
            }

            return end.HasNextDay;
        }

        private static void PlayEventResult(GameDatabase database, GameSession session, VisitResult result, IRandomSource random)
        {
            Console.WriteLine("【イベント】" + result.Event.Id);
            if (result.HasDialogue)
            {
                PlayDialogue(database, session, result.Dialogue);
            }

            PrintEventOutcome(database, result);
            if (result.HasBattle)
            {
                PlayBattles(database, session, result, random);
            }
        }

        private static void PlayOneAction(GameDatabase database, GameSession session, IRandomSource random)
        {
            PrintStatus(session);

            var areas = session.AvailablePlaces();
            Console.WriteLine();
            Console.WriteLine("どこへ行く？");
            for (var i = 0; i < areas.Count; i++)
            {
                Console.WriteLine("  " + (i + 1) + ") " + areas[i].Name);
            }

            var area = areas[Ui.ReadChoice(areas.Count) - 1];
            var unlockedBefore = new HashSet<string>();
            foreach (var spot in UnlockedSpots(database, session))
            {
                unlockedBefore.Add(spot.Id);
            }

            var choice = session.ChooseArea(area.Id);
            var place = area;
            var result = choice.Result;

            if (choice.NeedsSpotChoice)
            {
                Console.WriteLine();
                Console.WriteLine(area.Name + "。今日はどこに行こう？");
                for (var i = 0; i < choice.Spots.Count; i++)
                {
                    Console.WriteLine("  " + (i + 1) + ") " + choice.Spots[i].Name + TrainsLabel(choice.Spots[i]));
                }

                place = choice.Spots[Ui.ReadChoice(choice.Spots.Count) - 1];
                result = session.Visit(place.Id);
            }

            Console.WriteLine();
            if (result.Event != null)
            {
                PlayEventResult(database, session, result, random);
            }
            else if (result.Training != null)
            {
                PrintTraining(place, result);
            }

            foreach (var spot in UnlockedSpots(database, session))
            {
                if (!unlockedBefore.Contains(spot.Id))
                {
                    Console.WriteLine("  ＊ 行き先が増えた: " + database.Place(spot.Parent).Name + "の「" + spot.Name + "」");
                }
            }
        }

        /// <summary>
        /// イベントのバトルを戦う。連戦（大会）は負けたところで終わる。
        /// 終わったら勝敗をゲームに反映し、ごほうびを表示する。
        /// </summary>
        private static void PlayBattles(GameDatabase database, GameSession session, VisitResult result, IRandomSource random)
        {
            var rounds = result.BattleEnemyIds;
            if (result.Event.BattlePool.Count > 0)
            {
                Console.WriteLine("野良試合の相手は「" + database.Enemy(rounds[0]).Name + "」。");
            }

            var won = true;
            var record = new BattleRecord();
            for (var i = 0; i < rounds.Count; i++)
            {
                if (rounds.Count > 1)
                {
                    Console.WriteLine();
                    Console.WriteLine(rounds.Count == i + 1 ? "―― 決勝 ――" : "―― " + (i + 1) + "回戦 ――");
                }

                // 試合ごとにHPは全快で始まる
                var player = BattleRunner.FromProgress(database, session.Progress, "主人公");
                if (i == 0)
                {
                    Console.WriteLine(BattleRunner.DescribeStats(player));
                }

                if (BattleRunner.Play(database, player, rounds[i], random, record) != BattleStatus.PlayerWin)
                {
                    won = false;
                    if (rounds.Count > 1)
                    {
                        Console.WriteLine((i + 1) + "回戦で敗退。");
                    }

                    break;
                }
            }

            if (won && rounds.Count > 1)
            {
                Console.WriteLine("*** 優勝！ ***");
            }

            var finish = session.FinishBattle(result, won, record.TopHand);
            PrintRewards(finish);
            if (finish.Dialogue != null)
            {
                PlayDialogue(database, session, finish.Dialogue);
            }
        }

        private static void PrintRewards(BattleFinish finish)
        {
            PrintTrainingResults(finish.Outcome.TrainingResults);

            foreach (var weapon in finish.UnlockedWeapons)
            {
                Console.WriteLine("  ＊ ウェポン「" + weapon.Name + "」を手に入れた！");
            }
        }

        /// <summary>ごほうびで伸びたものを、手ごとにまとめて表示する。</summary>
        private static void PrintTrainingResults(IReadOnlyList<TrainingResult> results)
        {
            var byHand = new Dictionary<Hand, List<string>>();
            var cost = 0;
            var levelUps = new List<TrainingResult>();
            foreach (var t in results)
            {
                cost += t.CostGained;
                if (!t.Hand.HasValue)
                {
                    continue;
                }

                if (!byHand.TryGetValue(t.Hand.Value, out var parts))
                {
                    parts = new List<string>();
                    byHand[t.Hand.Value] = parts;
                }

                if (t.ExpGained != 0) parts.Add("経験値+" + t.ExpGained);
                if (t.AttackGained != 0) parts.Add("攻撃+" + t.AttackGained);
                if (t.CriticalGained != 0) parts.Add("会心+" + t.CriticalGained);
                if (t.HasteGained != 0) parts.Add("速さ+" + t.HasteGained);
                if (t.LeveledUp) levelUps.Add(t);
            }

            var lines = new List<string>();
            foreach (var hand in JankenRule.AllHands())
            {
                if (byHand.TryGetValue(hand, out var parts) && parts.Count > 0)
                {
                    lines.Add(Ui.HandLabel(hand) + " " + string.Join(" ", parts));
                }
            }

            if (cost != 0)
            {
                lines.Add("コスト上限+" + cost);
            }

            if (lines.Count > 0)
            {
                Console.WriteLine("  ＊ " + string.Join(" ／ ", lines));
            }

            foreach (var t in levelUps)
            {
                Console.WriteLine("  ＊ " + Ui.HandLabel(t.Hand.Value) + " がレベル " + t.NewLevel +
                                  " になった！（最大HP +" + t.MaxHpGained + "）");
            }
        }

        /// <summary>解放条件を満たしている行き先（昼夜や日付は問わない）。</summary>
        private static List<PlaceDef> UnlockedSpots(GameDatabase database, GameSession session)
        {
            var spots = new List<PlaceDef>();
            foreach (var place in database.PlaceList)
            {
                if (place.IsArea || place.RequiredFlags.Count == 0)
                {
                    continue;
                }

                var unlocked = true;
                foreach (var flag in place.RequiredFlags)
                {
                    unlocked &= session.Progress.Flags.Contains(flag);
                }

                if (unlocked)
                {
                    spots.Add(place);
                }
            }

            return spots;
        }

        private static void PlayDialogue(GameDatabase database, GameSession session, DialogueDef dialogue)
        {
            var player = session.CreateDialoguePlayer(dialogue);
            while (!player.IsFinished)
            {
                var node = player.Current;
                if (node.HasChoices)
                {
                    if (!string.IsNullOrEmpty(node.Text))
                    {
                        Console.WriteLine("  " + node.Text);
                    }

                    for (var i = 0; i < node.Choices.Count; i++)
                    {
                        Console.WriteLine("    " + (i + 1) + ") " + node.Choices[i].Text);
                    }

                    player.Choose(Ui.ReadChoice(node.Choices.Count) - 1);
                    continue;
                }

                var speaker = database.SpeakerName(node.Speaker);
                Console.WriteLine(speaker == null
                    ? "  " + node.Text
                    : "  " + speaker + "「" + node.Text + "」");
                player.Advance();
            }
        }

        private static void PrintEventOutcome(GameDatabase database, VisitResult result)
        {
            var outcome = result.EventOutcome;
            if (outcome == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(outcome.UnlockedAffectionHeroine))
            {
                Console.WriteLine("  ＊ " + database.SpeakerName(outcome.UnlockedAffectionHeroine) + " の好感度メーターが解放された！");
            }

            PrintTrainingResults(outcome.TrainingResults);
            foreach (var weapon in result.UnlockedWeapons)
            {
                Console.WriteLine("  ＊ ウェポン「" + weapon.Name + "」を手に入れた！");
            }
        }

        private static void PrintTraining(PlaceDef place, VisitResult result)
        {
            var training = result.Training;
            var parts = new List<string>();
            if (training.AttackGained != 0)
            {
                parts.Add("攻撃 +" + training.AttackGained);
            }

            if (training.CriticalGained != 0)
            {
                parts.Add("クリティカル +" + training.CriticalGained);
            }

            if (training.HasteGained != 0)
            {
                parts.Add("ヘイスト +" + training.HasteGained);
            }

            if (training.CostGained != 0)
            {
                parts.Add("コスト上限 +" + training.CostGained);
            }

            if (parts.Count == 0)
            {
                Console.WriteLine(place.Name + "をぶらぶらした。特に何もなかった。");
            }
            else
            {
                var scope = training.Hand.HasValue ? "" : "（全部の手）";
                Console.WriteLine(place.Name + "で過ごした。" + string.Join("、", parts) + scope);
            }

            if (training.LeveledUp)
            {
                Console.WriteLine("  ＊ " + Ui.HandLabel(training.Hand.Value) + " がレベル " + training.NewLevel +
                                  " になった！（最大HP +" + training.MaxHpGained + "）");
            }

            foreach (var weapon in result.UnlockedWeapons)
            {
                Console.WriteLine("  ＊ 新しいウェポン「" + weapon.Name + "」を覚えた！");
            }
        }

        private static void PrintStatus(GameSession session)
        {
            var stats = session.Progress.Stats;
            var parts = new List<string>();
            foreach (var hand in JankenRule.AllHands())
            {
                var hand0 = stats[hand];
                parts.Add(Ui.HandLabel(hand) + " Lv" + hand0.Level + "(攻" + hand0.Attack + ")");
            }

            Console.WriteLine("HP " + stats.MaxHp + "  コスト上限 " + stats.CostCapacity + "  " + string.Join("  ", parts));

            if (session.Progress.AffectionUnlocked.Count > 0)
            {
                var affection = new List<string>();
                foreach (var heroine in session.Progress.AffectionUnlocked)
                {
                    affection.Add(session.Database.SpeakerName(heroine) + " " + session.Progress.AffectionOf(heroine));
                }

                Console.WriteLine("好感度: " + string.Join("  ", affection));
            }
        }

        private static string TrainsLabel(PlaceDef place)
        {
            if (place.TrainsHand.HasValue)
            {
                return "（" + Ui.HandLabel(place.TrainsHand.Value) + "）";
            }

            return place.Gain != null && place.Gain.Cost > 0 ? "（コスト）" : "";
        }

        private static void PrintSummary(GameSession session)
        {
            var progress = session.Progress;
            Console.WriteLine(session.Calendar.Day + "日目まで進んだ。");
            foreach (var hand in JankenRule.AllHands())
            {
                var stats = progress.Stats[hand];
                Console.WriteLine("  " + Ui.HandLabel(hand) + " Lv" + stats.Level + " 攻" + stats.Attack +
                                  " 会" + stats.Critical + " 速" + stats.Haste);
            }

            Console.WriteLine("  最大HP " + progress.Stats.MaxHp + " / コスト上限 " + progress.Stats.CostCapacity);
            Console.WriteLine("  所持ウェポン " + progress.OwnedWeaponIds.Count + " 種");
            foreach (var heroine in progress.AffectionUnlocked)
            {
                Console.WriteLine("  " + session.Database.SpeakerName(heroine) + " 好感度 " + progress.AffectionOf(heroine) +
                                  (progress.Flags.Contains("couple_" + heroine) ? "（恋人）" : ""));
            }
        }
    }
}

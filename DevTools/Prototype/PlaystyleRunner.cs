using System;
using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Prototype
{
    /// <summary>
    /// 遊び方ごとに夏休みを丸ごと自動で回し、最後に決勝と裏ボスに何割勝てるかを測る。
    /// 「どの遊び方でも勝負にはなるが、組み合わせるのが一番強い」になっているかを確かめるためのもの。
    /// </summary>
    public static class PlaystyleRunner
    {
        private static readonly string[] TrainingRotation = { "gym_bench", "gym_sandbag", "gym_sparring", "gym_running" };

        public static int Run(GameDatabase database, string playstyle, int summers, int seed)
        {
            var styles = playstyle == "all"
                ? new[] { "janken", "event", "training", "hybrid" }
                : new[] { playstyle };

            Console.WriteLine("夏休みを " + summers + " 回ずつ自動で回し、最後に決勝・裏ボスと 200 戦ずつ戦わせた結果");
            Console.WriteLine("（バトルは両者とも簡易AI。勝率は下限の目安）");
            Console.WriteLine("（ミニゲームは最小のちびで終了した扱い）");
            Console.WriteLine();
            Console.WriteLine(string.Format("{0,-16}{1,8}{2,8}{3,7}{4,7}{5,7}{6,8}{7,8}{8,8}",
                "遊び方", "決勝", "裏ボス", "Lv平均", "攻平均", "HP", "コスト", "大会優勝", "彼女"));

            foreach (var style in styles)
            {
                var finals = 0.0;
                var alien = 0.0;
                var level = 0.0;
                var attack = 0.0;
                var hp = 0.0;
                var cost = 0.0;
                var cups = 0.0;
                var couples = 0.0;
                for (var i = 0; i < summers; i++)
                {
                    var random = new XorShiftRandom(seed + i * 7919);
                    var progress = PlaySummer(database, style, random);
                    finals += WinRate(database, progress, "en_champion", 200, seed + i);
                    alien += WinRate(database, progress, "en_alien", 200, seed + i);
                    foreach (var hand in JankenRule.AllHands())
                    {
                        level += progress.Stats[hand].Level / 3.0;
                        attack += progress.Stats[hand].Attack / 3.0;
                    }

                    hp += progress.Stats.MaxHp;
                    cost += progress.Stats.CostCapacity;
                    cups += progress.Flags.Count(f => f.StartsWith("street_cup_", StringComparison.Ordinal));
                    couples += progress.Flags.Any(f => f.StartsWith("couple_", StringComparison.Ordinal)) ? 1 : 0;
                }

                Console.WriteLine(string.Format("{0,-16}{1,7:0.0}%{2,7:0.0}%{3,7:0.0}{4,7:0.0}{5,7:0}{6,8:0.0}{7,8:0.0}{8,7:0}%",
                    Label(style), finals * 100 / summers, alien * 100 / summers, level / summers, attack / summers,
                    hp / summers, cost / summers, cups / summers, couples * 100 / summers));
            }

            return 0;
        }

        private static string Label(string style)
        {
            switch (style)
            {
                case "janken":
                    return "ジャンブレ一筋";
                case "event":
                    return "イベント一筋";
                case "training":
                    return "トレーニング一筋";
                default:
                    return "ハイブリッド";
            }
        }

        /// <summary>遊び方に沿って夏休みを最後まで進め、終わったときの進行状況を返す。</summary>
        public static GameProgress PlaySummer(GameDatabase database, string style, IRandomSource random)
        {
            var session = new GameSession(database, null, random);
            var trainingTurn = 0;
            while (!session.Calendar.IsFinished)
            {
                var start = session.BeginDay();
                if (start.Event != null)
                {
                    PlayResult(database, session, start.Event, random);
                }

                if (!start.SkipsAction)
                {
                    PlayAction(database, session, style, random, ref trainingTurn);
                }

                var end = session.EndDay();
                if (end.Event != null)
                {
                    PlayResult(database, session, end.Event, random);
                }

                if (!end.HasNextDay)
                {
                    break;
                }
            }

            return session.Progress;
        }

        private static void PlayAction(
            GameDatabase database, GameSession session, string style, IRandomSource random, ref int trainingTurn)
        {
            var calendar = session.Calendar;
            string area;
            switch (style)
            {
                case "janken":
                    area = "street_square";
                    break;
                case "training":
                    area = "training";
                    break;
                case "event":
                    area = PickEventArea(session);
                    break;
                default:
                    // ハイブリッド: 日曜は大会、出会いが待っていればそちら、それ以外は練習とヒロインを1日おき
                    if (calendar.IsSunday)
                    {
                        area = "street_square";
                    }
                    else if (HasPendingMeeting(session) || calendar.Day % 2 == 0)
                    {
                        area = PickEventArea(session);
                    }
                    else
                    {
                        area = "training";
                    }

                    break;
            }

            if (!session.AvailablePlaces().Any(p => p.Id == area))
            {
                area = session.AvailablePlaces()[0].Id;
            }

            var choice = session.ChooseArea(area);
            var result = choice.Result;
            if (choice.NeedsSpotChoice)
            {
                var spot = area == "training"
                    ? PickTrainingSpot(choice.Spots, ref trainingTurn)
                    : PickEventSpot(session, choice.Spots);
                result = session.Visit(spot.Id);
            }

            PlayResult(database, session, result, random);
        }

        private static void PlayResult(GameDatabase database, GameSession session, VisitResult result, IRandomSource random)
        {
            PlayDialogue(session, result.Dialogue);
            var followUp = session.StartFollowUpBattle(result);
            if (followUp != null)
            {
                PlayResult(database, session, followUp, random);
            }
            if (result.HasBattle)
            {
                var record = new BattleRecord();
                var won = AutoBattles(database, session.Progress, result.BattleEnemyIds, random, record);
                var finish = session.FinishBattle(result, won, record.TopHand);
                if (finish.Dialogue != null)
                {
                    PlayDialogue(session, finish.Dialogue);
                }
            }
        }

        /// <summary>出会いやルートの山場など、1回きりのイベントが今どこかで待っているか。</summary>
        private static bool HasPendingMeeting(GameSession session)
        {
            foreach (var area in session.AvailablePlaces())
            {
                if (area.Id == "training" || area.Id == "street_square")
                {
                    continue;
                }

                var def = session.PeekEvent(area.Id);
                if (def != null && !def.Repeatable && def.Place != null)
                {
                    return true;
                }

                // 行き先で話が進むイベント（ルートの山場など）が待っている
                foreach (var spot in session.AvailableSpots(area.Id))
                {
                    var spotEvent = session.PeekEvent(spot.Id);
                    if (spotEvent != null && !spotEvent.Repeatable)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>イベントのあるエリアを選ぶ。りぼん（ルートが最後まである）を本命にする。</summary>
        private static string PickEventArea(GameSession session)
        {
            var areas = session.AvailablePlaces().Where(p => p.Id != "training" && p.Id != "street_square").ToList();
            var forced = areas.FirstOrDefault(a => session.PeekEvent(a.Id) != null);
            if (forced != null)
            {
                return forced.Id;
            }

            PlaceDef best = null;
            var bestScore = int.MinValue;
            foreach (var area in areas)
            {
                foreach (var spot in session.AvailableSpots(area.Id))
                {
                    var score = EventScore(session.PeekEvent(spot.Id));
                    if (score > bestScore)
                    {
                        best = area;
                        bestScore = score;
                    }
                }
            }

            return (best ?? areas.FirstOrDefault())?.Id ?? "training";
        }

        private static PlaceDef PickEventSpot(GameSession session, IReadOnlyList<PlaceDef> spots)
        {
            return spots.OrderByDescending(s => EventScore(session.PeekEvent(s.Id))).First();
        }

        private static int EventScore(Core.Events.EventDef def)
        {
            if (def == null)
            {
                return 0;
            }

            var score = def.Repeatable ? 10 : 100;
            if (def.Heroine == "ribbon")
            {
                score += 50;
            }

            return score;
        }

        private static PlaceDef PickTrainingSpot(IReadOnlyList<PlaceDef> spots, ref int turn)
        {
            for (var i = 0; i < TrainingRotation.Length; i++)
            {
                var id = TrainingRotation[(turn + i) % TrainingRotation.Length];
                var spot = spots.FirstOrDefault(s => s.Id == id);
                if (spot != null)
                {
                    turn = turn + i + 1;
                    return spot;
                }
            }

            return spots[0];
        }

        /// <summary>会話を最後まで進める。選択肢は好感度がいちばん上がるもの。</summary>
        private static void PlayDialogue(GameSession session, Core.Dialogue.DialogueDef dialogue)
        {
            if (dialogue == null)
            {
                return;
            }

            var player = session.CreateDialoguePlayer(dialogue);
            while (!player.IsFinished)
            {
                if (player.IsWaitingForMinigame)
                {
                    // Unity の会話画面でミニゲームを省く場合と同じ結果にする。
                    var game = session.Database.Minigame(player.Current.Minigame);
                    player.FinishMinigame(game, reachedPiece: 0, partnerHeroine: null);
                    continue;
                }

                if (!player.IsWaitingForChoice)
                {
                    player.Advance();
                    continue;
                }

                var choices = player.Current.Choices;
                var best = 0;
                var bestScore = int.MinValue;
                for (var i = 0; i < choices.Count; i++)
                {
                    var score = choices[i].Effects?.Affection?.Values.Sum() ?? 0;
                    if (score > bestScore)
                    {
                        best = i;
                        bestScore = score;
                    }
                }

                player.Choose(best);
            }
        }

        /// <summary>連戦を簡易AI同士で戦わせ、全員に勝ったかを返す。</summary>
        private static bool AutoBattles(
            GameDatabase database, GameProgress progress, IReadOnlyList<string> enemies, IRandomSource random, BattleRecord record)
        {
            foreach (var enemyId in enemies)
            {
                if (!AutoBattle(database, progress, enemyId, random, record))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool AutoBattle(
            GameDatabase database, GameProgress progress, string enemyId, IRandomSource random, BattleRecord record = null)
        {
            var engine = new BattleEngine(random);
            var player = BattleRunner.FromProgress(database, progress, "主人公", quiet: true);
            var enemy = database.BuildEnemyFighter(enemyId);
            var ai = new SimpleStrategy(random);
            var state = engine.Start(player, enemy);
            while (!state.IsFinished && state.TurnNumber < 200)
            {
                var turn = engine.ResolveTurn(state, ai.Choose(engine, state, player, enemy), ai.Choose(engine, state, enemy, player));
                record?.Add(turn);
            }

            return state.Status == BattleStatus.PlayerWin;
        }

        private static double WinRate(GameDatabase database, GameProgress progress, string enemyId, int count, int seed)
        {
            var wins = 0;
            for (var i = 0; i < count; i++)
            {
                if (AutoBattle(database, progress, enemyId, new XorShiftRandom(seed * 31 + i)))
                {
                    wins++;
                }
            }

            return wins / (double)count;
        }
    }
}

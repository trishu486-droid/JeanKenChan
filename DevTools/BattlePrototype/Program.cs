using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Prototype
{
    /// <summary>
    /// チュートリアルのヤンキー戦を、ターミナルで遊ぶための試作版。
    /// 「面白いか」「数値が妥当か」を Unity より先に確かめるために置いている。
    /// </summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var simulations = 0;
            var seed = Environment.TickCount;
            var enemyId = "en_yankee";
            var trainActions = 0;
            var playerHp = 0;

            for (var i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--sim":
                        simulations = i + 1 < args.Length ? int.Parse(args[++i]) : 1000;
                        break;
                    case "--seed":
                        seed = i + 1 < args.Length ? int.Parse(args[++i]) : seed;
                        break;
                    case "--train":
                        trainActions = i + 1 < args.Length ? int.Parse(args[++i]) : 0;
                        break;
                    case "--hp":
                        playerHp = i + 1 < args.Length ? int.Parse(args[++i]) : 0;
                        break;
                    case "--enemy":
                        enemyId = i + 1 < args.Length ? args[++i] : enemyId;
                        break;
                    case "--help":
                    case "-h":
                        PrintUsage();
                        return 0;
                }
            }

            GameDatabase database;
            try
            {
                database = GameDatabaseLoader.Load(new FileDataSource(FindDataDirectory()));
            }
            catch (DataLoadException e)
            {
                Console.Error.WriteLine("データを読めませんでした: " + e.Message);
                return 1;
            }

            return simulations > 0
                ? Simulate(database, enemyId, simulations, seed, trainActions, playerHp)
                : Play(database, enemyId, seed, trainActions, playerHp);
        }

        private static void PrintUsage()
        {
            Console.WriteLine("使い方:");
            Console.WriteLine("  dotnet run --project DevTools/BattlePrototype");
            Console.WriteLine("  dotnet run --project DevTools/BattlePrototype -- --sim 1000");
            Console.WriteLine();
            Console.WriteLine("  --sim <回数>   自動対戦して勝率を出す（バランス調整用）");
            Console.WriteLine("  --train <回数> 先に鍛えてから戦う（1回＝1行動。夏休みは全部で120行動）");
            Console.WriteLine("  --hp <数>      主人公の最大HPを変えて試す（バランス検証用）");
            Console.WriteLine("  --seed <数>    乱数の種を固定する");
            Console.WriteLine("  --enemy <ID>   対戦相手を変える（既定: en_yankee）");
        }

        /// <summary>
        /// 主人公を作る。<paramref name="trainActions"/> 回ぶん鍛えてから戦う（0なら初期状態）。
        /// 鍛え方は「グー・チョキ・パー・コストを順番に」という単純なもの。
        /// </summary>
        private static Fighter CreatePlayer(GameDatabase database, int trainActions, int playerHp)
        {
            var progress = new GameProgress();
            if (playerHp > 0)
            {
                progress.Stats.MaxHp = playerHp;
            }

            WeaponUnlockService.GrantInitial(database.WeaponList, progress);

            var rotation = new List<PlaceDef>();
            foreach (var id in new[] { "boxing_gym", "sewing_class", "sumo_dojo", "gym" })
            {
                if (database.Places.TryGetValue(id, out var place))
                {
                    rotation.Add(place);
                }
            }

            for (var i = 0; i < trainActions && rotation.Count > 0; i++)
            {
                TrainingService.Train(progress, rotation[i % rotation.Count]);
                WeaponUnlockService.GrantByLevel(database.WeaponList, progress);
            }

            var owned = new List<WeaponDef>();
            foreach (var id in progress.OwnedWeaponIds)
            {
                owned.Add(database.Weapon(id));
            }

            var deck = DeckBuilder.BuildWithinCost(owned, progress.Stats.CostCapacity);
            var validation = deck.Validate(progress.Stats.CostCapacity);
            if (!validation.IsValid)
            {
                throw new InvalidOperationException("デッキが成立していません: " + string.Join(" / ", validation.Errors));
            }

            return new Fighter("主人公", progress.Stats, deck);
        }

        private static int Play(GameDatabase database, string enemyId, int seed, int trainActions, int playerHp)
        {
            var random = new XorShiftRandom(seed);
            var engine = new BattleEngine(random);
            var player = CreatePlayer(database, trainActions, playerHp);
            var enemy = database.BuildEnemyFighter(enemyId);
            var enemyStrategy = new SimpleStrategy(random);
            var state = engine.Start(player, enemy);

            Console.WriteLine("=== " + enemy.Name + "戦 ===");
            Console.WriteLine("（勝った側だけが攻撃できる。あいこは何も起きない）");
            if (trainActions > 0)
            {
                Console.WriteLine("主人公は " + trainActions + " 行動ぶん鍛えた状態: " + DescribeStats(player));
            }

            while (!state.IsFinished)
            {
                Console.WriteLine();
                PrintStatus(player, enemy, state.TurnNumber + 1);

                var choices = AvailableActions(engine, player);
                if (choices.Count == 0)
                {
                    Console.WriteLine("出せる手が無い！ 1ターン様子を見るしかない……");
                    return 0;
                }

                for (var i = 0; i < choices.Count; i++)
                {
                    Console.WriteLine("  " + (i + 1) + ") " + Describe(player, choices[i]));
                }

                Console.Write("> ");
                var input = Console.ReadLine();
                if (input == null || input == "x" || input == "q")
                {
                    Console.WriteLine("中断した。");
                    return 0;
                }

                if (!int.TryParse(input.Trim(), out var number) || number < 1 || number > choices.Count)
                {
                    Console.WriteLine("1〜" + choices.Count + " の番号を入れてください。");
                    continue;
                }

                var result = engine.ResolveTurn(state, choices[number - 1], enemyStrategy.Choose(engine, state, enemy, player));
                Console.WriteLine();
                foreach (var line in result.Log)
                {
                    Console.WriteLine("  " + line);
                }
            }

            Console.WriteLine();
            Console.WriteLine("=== " + (state.Status == BattleStatus.PlayerWin ? "勝利！" : "敗北……") +
                              "（" + state.TurnNumber + "ターン） ===");
            return 0;
        }

        private static string DescribeStats(Fighter fighter)
        {
            var parts = new List<string>();
            foreach (var hand in JankenRule.AllHands())
            {
                var stats = fighter.Stats[hand];
                parts.Add(HandLabel(hand) + " Lv" + stats.Level + "/攻" + stats.Attack + "/会" + stats.Critical +
                          "/速" + stats.Haste);
            }

            parts.Add("コスト " + fighter.Deck.TotalCost + "/" + fighter.Stats.CostCapacity);
            return string.Join("  ", parts);
        }

        private static int Simulate(
            GameDatabase database, string enemyId, int count, int seed, int trainActions, int playerHp)
        {
            var wins = 0;
            var losses = 0;
            var draws = 0;
            var totalTurns = 0;
            var longest = 0;
            var remainingHpOnWin = 0;

            for (var i = 0; i < count; i++)
            {
                var random = new XorShiftRandom(seed + i);
                var engine = new BattleEngine(random);
                var player = CreatePlayer(database, trainActions, playerHp);
                var enemy = database.BuildEnemyFighter(enemyId);
                var playerStrategy = new SimpleStrategy(random);
                var enemyStrategy = new SimpleStrategy(random);
                var state = engine.Start(player, enemy);

                while (!state.IsFinished && state.TurnNumber < 200)
                {
                    engine.ResolveTurn(
                        state,
                        playerStrategy.Choose(engine, state, player, enemy),
                        enemyStrategy.Choose(engine, state, enemy, player));
                }

                totalTurns += state.TurnNumber;
                longest = Math.Max(longest, state.TurnNumber);
                if (state.Status == BattleStatus.PlayerWin)
                {
                    wins++;
                    remainingHpOnWin += player.Hp;
                }
                else if (state.Status == BattleStatus.EnemyWin)
                {
                    losses++;
                }
                else
                {
                    draws++;
                }
            }

            Console.WriteLine("=== 自動対戦 " + count + " 回（相手: " + enemyId + "、鍛えた行動数: " + trainActions +
                              "、両者とも簡易AI） ===");
            Console.WriteLine("勝ち: " + wins + " (" + (wins * 100.0 / count).ToString("0.0") + "%)");
            Console.WriteLine("負け: " + losses + " (" + (losses * 100.0 / count).ToString("0.0") + "%)");
            Console.WriteLine("決着つかず: " + draws);
            Console.WriteLine("平均ターン数: " + (totalTurns * 1.0 / count).ToString("0.0") + "（最長 " + longest + "）");
            if (wins > 0)
            {
                Console.WriteLine("勝ったときの残りHP平均: " + (remainingHpOnWin * 1.0 / wins).ToString("0.0"));
            }

            return 0;
        }

        private static List<BattleAction> AvailableActions(BattleEngine engine, Fighter fighter)
        {
            var actions = new List<BattleAction>();
            foreach (var hand in JankenRule.AllHands())
            {
                foreach (var slot in new[] { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special })
                {
                    var action = new BattleAction(hand, slot);
                    if (engine.CanAct(fighter, action).IsAvailable)
                    {
                        actions.Add(action);
                    }
                }
            }

            return actions;
        }

        private static string Describe(Fighter fighter, BattleAction action)
        {
            var weapon = fighter.Deck.Get(action.Hand, action.Slot);
            var stats = fighter.Stats[action.Hand];
            var damage = DamageCalculator.BaseDamage(weapon, stats, fighter.AttackBuff);
            return HandLabel(action.Hand) + " / " + SlotLabel(action.Slot) + "「" + weapon.Name + "」" +
                   " 攻撃 " + damage;
        }

        private static void PrintStatus(Fighter player, Fighter enemy, int turn)
        {
            Console.WriteLine("--- " + turn + "ターン目 ---");
            Console.WriteLine(Bar(player) + "   " + Bar(enemy));
        }

        private static string Bar(Fighter fighter)
        {
            return fighter.Name + " HP " + fighter.Hp + "/" + fighter.MaxHp + " ゲージ " + fighter.Gauge;
        }

        private static string HandLabel(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "グー";
                case Hand.Choki:
                    return "チョキ";
                default:
                    return "パー";
            }
        }

        private static string SlotLabel(WeaponSlot slot)
        {
            switch (slot)
            {
                case WeaponSlot.Main:
                    return "メイン";
                case WeaponSlot.Sub:
                    return "サブ";
                default:
                    return "スペシャル";
            }
        }

        private static string FindDataDirectory()
        {
            foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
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

            throw new DataLoadException("Assets/StreamingAssets/Data が見つかりません。");
        }
    }
}

using System;
using System.Text;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;

namespace JeanKenChan.Prototype
{
    /// <summary>
    /// Unity を起動せずにゲームを触るための試作版。
    /// 「面白いか」「数値が妥当か」を、見た目を作る前に確かめるために使う。
    /// </summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var mode = "summer";
            var simulations = 0;
            var seed = Environment.TickCount;
            var enemyId = "en_yankee";
            var trainActions = 0;
            var playerHp = 0;
            var playstyle = "all";
            var summers = 20;

            for (var i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--battle":
                        mode = "battle";
                        break;
                    case "--sim":
                        mode = "sim";
                        simulations = i + 1 < args.Length ? int.Parse(args[++i]) : 1000;
                        break;
                    case "--seed":
                        seed = i + 1 < args.Length ? int.Parse(args[++i]) : seed;
                        break;
                    case "--enemy":
                        enemyId = i + 1 < args.Length ? args[++i] : enemyId;
                        break;
                    case "--train":
                        trainActions = i + 1 < args.Length ? int.Parse(args[++i]) : 0;
                        break;
                    case "--playstyle":
                        mode = "playstyle";
                        playstyle = i + 1 < args.Length ? args[++i] : "all";
                        break;
                    case "--summers":
                        summers = i + 1 < args.Length ? int.Parse(args[++i]) : summers;
                        break;
                    case "--hp":
                        playerHp = i + 1 < args.Length ? int.Parse(args[++i]) : 0;
                        break;
                    case "--help":
                    case "-h":
                    case "help":
                        PrintUsage();
                        return 0;
                    default:
                        Console.Error.WriteLine("知らない引数です: " + args[i]);
                        PrintUsage();
                        return 1;
                }
            }

            GameDatabase database;
            try
            {
                database = GameDatabaseLoader.Load(new FileDataSource(Ui.FindDataDirectory()));
            }
            catch (DataLoadException e)
            {
                Console.Error.WriteLine("データを読めませんでした: " + e.Message);
                return 1;
            }

            try
            {
                switch (mode)
                {
                    case "sim":
                        return BattleRunner.Simulate(database, enemyId, simulations, seed, trainActions, playerHp);
                    case "playstyle":
                        return PlaystyleRunner.Run(database, playstyle, summers, seed);
                    case "battle":
                        var player = BattleRunner.CreatePlayer(database, trainActions, playerHp);
                        Console.WriteLine(BattleRunner.DescribeStats(player));
                        BattleRunner.Play(database, player, enemyId, new XorShiftRandom(seed));
                        return 0;
                    default:
                        return SummerRunner.Run(database, seed);
                }
            }
            catch (Ui.QuitException)
            {
                Console.WriteLine("中断しました。");
                return 0;
            }
        }

        private static void PrintUsage()
        {
            Console.WriteLine("使い方: dotnet run --project DevTools/Prototype [-- 引数]");
            Console.WriteLine();
            Console.WriteLine("  引数なし        夏休みを頭から遊ぶ（ぶらつき・会話・バトル）");
            Console.WriteLine("  --battle       バトルだけ遊ぶ");
            Console.WriteLine("  --sim <回数>    自動対戦して勝率を出す（バランス調整用）");
            Console.WriteLine("  --train <回数>  先に鍛えた状態にする（--battle / --sim 用。1＝1行動）");
            Console.WriteLine("  --enemy <ID>   相手を変える（既定: en_yankee）");
            Console.WriteLine("  --hp <数>      主人公の最大HPを変えて試す（バランス検証用）");
            Console.WriteLine("  --seed <数>    乱数の種を固定する");
            Console.WriteLine("  --playstyle <all|janken|event|training|hybrid>  遊び方ごとに夏休みを自動で回して比べる");
            Console.WriteLine("  --summers <回数>  --playstyle で回す夏休みの数（既定20）");
        }
    }
}

using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Prototype
{
    /// <summary>バトルをターミナルで進める。遊ぶ用と、自動対戦（バランス確認）用。</summary>
    public static class BattleRunner
    {
        /// <summary>1戦を遊ぶ。決着したときの状態を返す。</summary>
        public static BattleStatus Play(
            GameDatabase database, Fighter player, string enemyId, IRandomSource random, BattleRecord record = null)
        {
            var engine = new BattleEngine(random);
            var enemy = database.BuildEnemyFighter(enemyId);
            var enemyStrategy = new SimpleStrategy(random);
            var state = engine.Start(player, enemy);

            Ui.Rule(enemy.Name + "戦");
            Console.WriteLine("（勝った側だけが攻撃できる。あいこは何も起きない）");

            while (!state.IsFinished)
            {
                Console.WriteLine();
                Console.WriteLine("--- " + (state.TurnNumber + 1) + "ターン目 ---");
                Console.WriteLine(Status(player) + "   " + Status(enemy));

                var choices = AvailableActions(engine, player);
                if (choices.Count == 0)
                {
                    Console.WriteLine("出せる手が無い！");
                    return state.Status;
                }

                for (var i = 0; i < choices.Count; i++)
                {
                    Console.WriteLine("  " + (i + 1) + ") " + Describe(player, choices[i]));
                }

                var action = choices[Ui.ReadChoice(choices.Count) - 1];
                var result = engine.ResolveTurn(state, action, enemyStrategy.Choose(engine, state, enemy, player));
                record?.Add(result);
                Console.WriteLine();
                foreach (var line in result.Log)
                {
                    Console.WriteLine("  " + line);
                }
            }

            Console.WriteLine();
            Console.WriteLine(state.Status == BattleStatus.PlayerWin
                ? "*** 勝利！（" + state.TurnNumber + "ターン） ***"
                : "*** 敗北……（" + state.TurnNumber + "ターン） ***");
            return state.Status;
        }

        /// <summary>自動対戦して勝率を出す。</summary>
        public static int Simulate(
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

        /// <summary>
        /// 主人公を作る。<paramref name="trainActions"/> 回ぶん鍛えてから戦う（0なら初期状態）。
        /// 鍛え方は「グー・チョキ・パー・コストを順番に」という単純なもの。
        /// </summary>
        public static Fighter CreatePlayer(GameDatabase database, int trainActions, int playerHp)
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

            return FromProgress(database, progress, "主人公");
        }

        /// <summary>進行状況から、今のステータスとデッキで戦う主人公を作る。</summary>
        public static Fighter FromProgress(GameDatabase database, GameProgress progress, string name, bool quiet = false)
        {
            var owned = new List<WeaponDef>();
            foreach (var id in progress.OwnedWeaponIds)
            {
                owned.Add(database.Weapon(id));
            }

            var abilities = new List<AbilityDef>();
            foreach (var id in progress.OwnedAbilityIds)
            {
                abilities.Add(database.Ability(id));
            }

            // 装備を選んでいればそれを、選んでいなければいちばん強い（コストの高い）ものを自動で付ける
            var deck = progress.EquippedAbilityId != null
                ? DeckBuilder.BuildWithinCost(owned, progress.Stats.CostCapacity - database.Ability(progress.EquippedAbilityId).Cost)
                : DeckBuilder.BuildWithinCost(owned, progress.Stats.CostCapacity, abilities);
            if (progress.EquippedAbilityId != null)
            {
                deck.Ability = database.Ability(progress.EquippedAbilityId);
            }

            var validation = deck.Validate(progress.Stats.CostCapacity);
            if (!validation.IsValid && !quiet)
            {
                Console.WriteLine("（デッキに不備: " + string.Join(" / ", validation.Errors) + "）");
            }

            return new Fighter(name, progress.Stats, deck);
        }

        public static string Status(Fighter fighter)
        {
            return fighter.Name + " HP " + fighter.Hp + "/" + fighter.MaxHp + " ゲージ " + fighter.Gauge;
        }

        public static string DescribeStats(Fighter fighter)
        {
            var parts = new List<string>();
            foreach (var hand in JankenRule.AllHands())
            {
                var stats = fighter.Stats[hand];
                parts.Add(Ui.HandLabel(hand) + " Lv" + stats.Level + "/攻" + stats.Attack + "/会" + stats.Critical +
                          "/速" + stats.Haste);
            }

            parts.Add("コスト " + fighter.Deck.TotalCost + "/" + fighter.Stats.CostCapacity);
            return string.Join("  ", parts);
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
            return Ui.HandLabel(action.Hand) + " / " + Ui.SlotLabel(action.Slot) + "「" + weapon.Name + "」 攻撃 " + damage;
        }
    }
}

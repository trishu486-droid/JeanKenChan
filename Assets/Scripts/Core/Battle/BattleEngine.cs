using System;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// ジャンブレ（じゃんけんバトル）の進行。Unity に依存しないので EditMode テストでそのまま検証できる。
    ///
    /// 1ターンの流れ:
    ///   1. 双方が「手 × ウェポン種類」を選ぶ
    ///   2. じゃんけんの勝敗を決める
    ///   3. スペシャルを使った側はゲージを消費する（あいこのときは消費しない）
    ///   4. 勝った側だけがダメージとウェポン効果を与える（スペシャルで負けると不発）
    ///   5. ゲージを増やし、クールダウン・封じ・バフを1ターン進める
    /// </summary>
    public sealed class BattleEngine
    {
        private readonly IRandomSource _random;
        private readonly BattleRules _rules;

        public BattleEngine(IRandomSource random, BattleRules rules = null)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _rules = rules ?? BattleRules.Default;
        }

        public BattleRules Rules => _rules;

        public BattleState Start(Fighter player, Fighter enemy)
        {
            return new BattleState(player, enemy);
        }

        /// <summary>その選択が今使えるか。UI のボタン活性やAIの候補絞り込みに使う。</summary>
        public ActionAvailability CanAct(Fighter fighter, BattleAction action)
        {
            if (fighter == null)
            {
                throw new ArgumentNullException(nameof(fighter));
            }

            var weapon = fighter.Deck.Get(action.Hand, action.Slot);
            if (weapon == null)
            {
                return ActionAvailability.Unavailable("ウェポンが設定されていません。");
            }

            if (fighter.IsHandSealed(action.Hand))
            {
                return ActionAvailability.Unavailable("その手は封じられています。");
            }

            var cooldown = fighter.CooldownOf(weapon.Id);
            if (cooldown > 0)
            {
                return ActionAvailability.Unavailable("あと " + cooldown + " ターン使えません。");
            }

            if (action.Slot == WeaponSlot.Special && fighter.Gauge < GaugeCostOf(weapon))
            {
                return ActionAvailability.Unavailable("スペシャルゲージが足りません。");
            }

            return ActionAvailability.Available();
        }

        /// <summary>1ターンを解決する。使えない選択を渡した場合は例外を投げる。</summary>
        public TurnResult ResolveTurn(BattleState state, BattleAction playerAction, BattleAction enemyAction)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (state.IsFinished)
            {
                throw new InvalidOperationException("すでに決着したバトルです。");
            }

            RequireAvailable(state.Player, playerAction);
            RequireAvailable(state.Enemy, enemyAction);

            var player = state.Player;
            var enemy = state.Enemy;
            var playerWeapon = player.Deck.Get(playerAction.Hand, playerAction.Slot);
            var enemyWeapon = enemy.Deck.Get(enemyAction.Hand, enemyAction.Slot);
            var outcome = JankenRule.Resolve(playerAction.Hand, enemyAction.Hand);

            var result = new TurnResult
            {
                TurnNumber = state.TurnNumber + 1,
                PlayerHand = playerAction.Hand,
                EnemyHand = enemyAction.Hand,
                Outcome = outcome,
            };

            result.LogLines.Add(
                player.Name + "「" + HandLabel(playerAction.Hand) + "」/ " +
                enemy.Name + "「" + HandLabel(enemyAction.Hand) + "」");

            // あいこではスペシャルゲージを消費しない（仕様書）。
            if (outcome != JankenOutcome.Draw)
            {
                ConsumeSpecialGauge(player, playerAction, playerWeapon, result);
                ConsumeSpecialGauge(enemy, enemyAction, enemyWeapon, result);
            }

            switch (outcome)
            {
                case JankenOutcome.Draw:
                    result.LogLines.Add("あいこ。");
                    break;
                case JankenOutcome.Win:
                    Attack(player, enemy, playerAction, enemyAction, playerWeapon, result);
                    break;
                case JankenOutcome.Lose:
                    Attack(enemy, player, enemyAction, playerAction, enemyWeapon, result);
                    break;
            }

            result.PlayerSpecialFizzled = playerAction.Slot == WeaponSlot.Special && outcome == JankenOutcome.Lose;
            result.EnemySpecialFizzled = enemyAction.Slot == WeaponSlot.Special && outcome == JankenOutcome.Win;
            if (result.PlayerSpecialFizzled)
            {
                result.LogLines.Add(player.Name + "のスペシャルは不発に終わった。");
            }

            if (result.EnemySpecialFizzled)
            {
                result.LogLines.Add(enemy.Name + "のスペシャルは不発に終わった。");
            }

            // サブウェポンのクールダウンは、勝敗にかかわらず使った時点で始まる。
            StartCooldownIfNeeded(player, playerAction, playerWeapon);
            StartCooldownIfNeeded(enemy, enemyAction, enemyWeapon);

            GainGauge(player, playerAction.Hand, outcome);
            GainGauge(enemy, enemyAction.Hand, Invert(outcome));

            player.TickTurnEnd();
            enemy.TickTurnEnd();

            state.TurnNumber = result.TurnNumber;
            state.Status = Judge(player, enemy);

            result.PlayerHp = player.Hp;
            result.EnemyHp = enemy.Hp;
            result.PlayerGauge = player.Gauge;
            result.EnemyGauge = enemy.Gauge;
            result.Status = state.Status;

            if (state.Status == BattleStatus.PlayerWin)
            {
                result.LogLines.Add(enemy.Name + "は倒れた！");
            }
            else if (state.Status == BattleStatus.EnemyWin)
            {
                result.LogLines.Add(player.Name + "は倒れた……");
            }
            else if (state.Status == BattleStatus.DoubleKnockOut)
            {
                result.LogLines.Add("両者ダウン。");
            }

            return result;
        }

        private void RequireAvailable(Fighter fighter, BattleAction action)
        {
            var availability = CanAct(fighter, action);
            if (!availability.IsAvailable)
            {
                throw new InvalidOperationException(
                    fighter.Name + " の選択 " + action + " は使えません: " + availability.Reason);
            }
        }

        private void ConsumeSpecialGauge(Fighter fighter, BattleAction action, WeaponDef weapon, TurnResult result)
        {
            if (action.Slot != WeaponSlot.Special)
            {
                return;
            }

            fighter.ConsumeGauge(GaugeCostOf(weapon));
            result.LogLines.Add(fighter.Name + "はスペシャル「" + weapon.Name + "」を発動した！");
        }

        private void Attack(
            Fighter attacker,
            Fighter defender,
            BattleAction attackerAction,
            BattleAction defenderAction,
            WeaponDef weapon,
            TurnResult result)
        {
            var stats = attacker.Stats[attackerAction.Hand];
            var isCritical = _random.NextInt(100) < DamageCalculator.CriticalRate(stats, _rules);
            var damage = DamageCalculator.Damage(weapon, stats, attacker.AttackBuff, isCritical, _rules);

            defender.TakeDamage(damage);

            result.AttackWeapon = weapon;
            result.Damage = damage;
            result.IsCritical = isCritical;
            result.LogLines.Add(
                attacker.Name + "の「" + weapon.Name + "」" + (isCritical ? "クリティカル！ " : "") +
                damage + " ダメージ。");

            ApplyEffects(attacker, defender, weapon, defenderAction.Hand, result);
        }

        private void ApplyEffects(
            Fighter attacker,
            Fighter defender,
            WeaponDef weapon,
            Hand defenderHand,
            TurnResult result)
        {
            if (weapon.Effects == null)
            {
                return;
            }

            foreach (var effect in weapon.Effects)
            {
                if (effect == null)
                {
                    continue;
                }

                switch (effect.Type)
                {
                    case WeaponEffectType.AttackBuff:
                        attacker.ApplyAttackBuff(effect.Amount, effect.Duration);
                        result.LogLines.Add(attacker.Name + "の攻撃力が上がった。");
                        break;
                    case WeaponEffectType.SealHand:
                        var target = effect.TargetHand ?? defenderHand;
                        defender.ApplySeal(target, effect.Duration);
                        result.LogLines.Add(defender.Name + "の「" + HandLabel(target) + "」を封じた。");
                        break;
                    case WeaponEffectType.GaugeGain:
                        attacker.AddGauge(effect.Amount, _rules.GaugeMax);
                        break;
                    case WeaponEffectType.Heal:
                        attacker.Heal(effect.Amount);
                        result.LogLines.Add(attacker.Name + "は " + effect.Amount + " 回復した。");
                        break;
                }
            }
        }

        private static void StartCooldownIfNeeded(Fighter fighter, BattleAction action, WeaponDef weapon)
        {
            if (action.Slot == WeaponSlot.Sub && weapon.Cooldown > 0)
            {
                fighter.StartCooldown(weapon.Id, weapon.Cooldown);
            }
        }

        private void GainGauge(Fighter fighter, Hand hand, JankenOutcome outcome)
        {
            switch (outcome)
            {
                case JankenOutcome.Win:
                    fighter.AddGauge(DamageCalculator.GaugeGainOnWin(fighter.Stats[hand], _rules), _rules.GaugeMax);
                    break;
                case JankenOutcome.Draw:
                    fighter.AddGauge(_rules.GaugeGainOnDraw, _rules.GaugeMax);
                    break;
                case JankenOutcome.Lose:
                    fighter.AddGauge(_rules.GaugeGainOnLose, _rules.GaugeMax);
                    break;
            }
        }

        private int GaugeCostOf(WeaponDef weapon)
        {
            return weapon.GaugeCost > 0 ? weapon.GaugeCost : _rules.GaugeMax;
        }

        private static JankenOutcome Invert(JankenOutcome outcome)
        {
            switch (outcome)
            {
                case JankenOutcome.Win:
                    return JankenOutcome.Lose;
                case JankenOutcome.Lose:
                    return JankenOutcome.Win;
                default:
                    return JankenOutcome.Draw;
            }
        }

        private static BattleStatus Judge(Fighter player, Fighter enemy)
        {
            if (player.IsDefeated && enemy.IsDefeated)
            {
                return BattleStatus.DoubleKnockOut;
            }

            if (enemy.IsDefeated)
            {
                return BattleStatus.PlayerWin;
            }

            if (player.IsDefeated)
            {
                return BattleStatus.EnemyWin;
            }

            return BattleStatus.InProgress;
        }

        private static string HandLabel(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "グー";
                case Hand.Choki:
                    return "チョキ";
                case Hand.Pa:
                    return "パー";
                default:
                    return hand.ToString();
            }
        }
    }
}

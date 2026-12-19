using System;
using System.Collections.Generic;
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
    ///      あいこは、両者のアーツのダメージを足して半分を両者に与える（会心・ウェポン効果なし。2026-12-06）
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
            foreach (var fighter in new[] { player, enemy })
            {
                var startGauge = fighter?.AbilityOf(AbilityTrigger.StartGauge);
                if (startGauge != null)
                {
                    fighter.AddGauge(startGauge.Amount, _rules.GaugeMax);
                }
            }

            return new BattleState(player, enemy);
        }

        /// <summary>その選択が今使えるか。UI のボタン活性やAIの候補絞り込みに使う。</summary>
        public ActionAvailability CanAct(Fighter fighter, BattleAction action)
        {
            if (fighter == null)
            {
                throw new ArgumentNullException(nameof(fighter));
            }

            var weapon = fighter.WeaponFor(action.Hand, action.Slot);
            if (weapon == null)
            {
                return ActionAvailability.Unavailable("アーツがセットされていません。");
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
            var playerWeapon = player.WeaponFor(playerAction.Hand, playerAction.Slot);
            var enemyWeapon = enemy.WeaponFor(enemyAction.Hand, enemyAction.Slot);
            var outcome = JankenRule.Resolve(playerAction.Hand, enemyAction.Hand);

            var result = new TurnResult
            {
                TurnNumber = state.TurnNumber + 1,
                PlayerHand = playerAction.Hand,
                EnemyHand = enemyAction.Hand,
                Outcome = outcome,
                Player = player,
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
                    DrawDamage(player, enemy, playerAction, enemyAction, playerWeapon, enemyWeapon, result);
                    ApplyDrawAbility(player, result);
                    ApplyDrawAbility(enemy, result);
                    break;
                case JankenOutcome.Win:
                    Attack(player, enemy, playerAction, enemyAction, playerWeapon, result, state.TurnNumber == 0);
                    break;
                case JankenOutcome.Lose:
                    Attack(enemy, player, enemyAction, playerAction, enemyWeapon, result, state.TurnNumber == 0);
                    break;
            }

            RecordOutcome(player, outcome);
            RecordOutcome(enemy, Invert(outcome));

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
            state.RecordHands(playerAction.Hand, enemyAction.Hand);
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
            AbilityDef refillCharm = null;
            foreach (var ability in fighter.Abilities)
            {
                if (ability.RefillAfterSpecial > 0)
                {
                    refillCharm = ability;
                    break;
                }
            }

            if (refillCharm != null && !fighter.RefillUsed)
            {
                fighter.RefillUsed = true;
                fighter.AddGauge(Math.Max(0, refillCharm.RefillAfterSpecial - fighter.Gauge), _rules.GaugeMax);
                result.LogLines.Add(fighter.Name + "の「" + refillCharm.Name + "」でゲージが戻った！");
            }
            if (fighter == result.Player)
            {
                result.PlayerUsedSpecial = true;
            }
            else
            {
                result.EnemyUsedSpecial = true;
            }
        }

        private void Attack(
            Fighter attacker,
            Fighter defender,
            BattleAction attackerAction,
            BattleAction defenderAction,
            WeaponDef weapon,
            TurnResult result,
            bool isFirstTurn)
        {
            var stats = attacker.Stats[attackerAction.Hand];
            var critRate = DamageCalculator.CriticalRateOf(attacker, _rules);

            var afterDraw = attacker.AbilityOf(AbilityTrigger.AfterDraw);
            var forcedCritical = afterDraw != null && afterDraw.Amount > 0 &&
                                 attacker.LastOutcome == JankenOutcome.Draw;
            var isCritical = forcedCritical || _random.NextInt(100) < critRate;
            var damage = DamageCalculator.Damage(weapon, stats, attacker.AttackBuff, isCritical, _rules);

            var bonus = 0;
            foreach (var ability in attacker.Abilities)
            {
                var add = AttackBonusPercent(attacker, ability, isFirstTurn);
                if (add > 0)
                {
                    bonus += add;
                    result.LogLines.Add(attacker.Name + "のチャーム「" + ability.Name + "」！ 威力 +" + add + "%");
                    MarkAbility(result, attacker, ability);
                }
            }

            if (bonus > 0)
            {
                damage = damage * (100 + bonus) / 100;
            }

            var loseGuard = defender.AbilityOf(AbilityTrigger.LoseGuard);
            if (loseGuard != null)
            {
                damage = Math.Max(_rules.MinimumDamage, damage * (100 - loseGuard.Percent) / 100);
                result.LogLines.Add(defender.Name + "のチャーム「" + loseGuard.Name + "」で、ダメージを減らした。");
                MarkAbility(result, defender, loseGuard);
            }

            damage = TakeDamage(defender, damage, result);

            result.AttackWeapon = weapon;
            result.Damage = damage;
            result.IsCritical = isCritical;
            result.LogLines.Add(
                attacker.Name + "の「" + weapon.Name + "」" + (isCritical ? "クリティカル！ " : "") +
                damage + " ダメージ。");

            ApplyEffects(attacker, defender, weapon, defenderAction.Hand, result);

            var winHeal = attacker.AbilityOf(AbilityTrigger.WinHeal);
            if (winHeal != null)
            {
                var heal = winHeal.Amount + damage * winHeal.Percent / 100;
                if (heal > 0)
                {
                    attacker.Heal(heal);
                    result.LogLines.Add(attacker.Name + "のチャーム「" + winHeal.Name + "」で " + heal + " 回復した。");
                    MarkAbility(result, attacker, winHeal);
                }
            }
        }

        /// <summary>
        /// ダメージを受ける。倒れるはずのダメージを踏みとどまるチャームがあれば、HP 1 で耐えて回復する。
        /// 実際に減った HP を返す。
        /// </summary>
        private static int TakeDamage(Fighter defender, int damage, TurnResult result)
        {
            var lastStand = defender.AbilityOf(AbilityTrigger.LastStand);
            if (lastStand != null && !defender.LastStandUsed && damage >= defender.Hp)
            {
                damage = Math.Max(0, defender.Hp - 1);
                defender.TakeDamage(damage);
                defender.LastStandUsed = true;
                var target = defender.MaxHp * lastStand.Percent / 100;
                if (target > defender.Hp)
                {
                    defender.Heal(target - defender.Hp);
                }

                result.LogLines.Add(defender.Name + "のチャーム「" + lastStand.Name + "」！ 倒れずに踏みとどまった。");
                MarkAbility(result, defender, lastStand);
                return damage;
            }

            defender.TakeDamage(damage);
            return damage;
        }

        /// <summary>
        /// あいこのダメージ。両者が選んだアーツの素のダメージ（攻撃力とバフ込み、会心なし）を足して
        /// <see cref="BattleRules.DrawDamagePercent"/>% を、両者が同じだけ受ける。チャームの威力の上乗せ・ウェポン効果は無し。
        /// </summary>
        private void DrawDamage(
            Fighter player,
            Fighter enemy,
            BattleAction playerAction,
            BattleAction enemyAction,
            WeaponDef playerWeapon,
            WeaponDef enemyWeapon,
            TurnResult result)
        {
            if (_rules.DrawDamagePercent <= 0)
            {
                return;
            }

            var sum = DrawPower(player, playerAction, playerWeapon) + DrawPower(enemy, enemyAction, enemyWeapon);
            var damage = Math.Max(_rules.MinimumDamage, sum * _rules.DrawDamagePercent / 100);
            result.DrawDamage = damage;
            result.LogLines.Add("ぶつかり合って、おたがいに " + damage + " ダメージ。");
            result.PlayerDrawDamage = TakeDamage(player, damage, result);
            result.EnemyDrawDamage = TakeDamage(enemy, damage, result);
        }

        /// <summary>
        /// あいこのダメージに足す、その人の分。スペシャルはあいこでは発動しないので、同じ手のメインのアーツで数える
        /// （ゲージを使わずにスペシャルの威力が出ないように）。メインが無ければ選んだアーツのまま。
        /// </summary>
        private static int DrawPower(Fighter fighter, BattleAction action, WeaponDef weapon)
        {
            if (action.Slot == WeaponSlot.Special)
            {
                weapon = fighter.WeaponFor(action.Hand, WeaponSlot.Main) ?? weapon;
            }

            return DamageCalculator.BaseDamage(weapon, fighter.Stats[action.Hand], fighter.AttackBuff);
        }

        /// <summary>勝って攻撃するときの、特殊能力による威力の上乗せ（%）。</summary>
        private static int AttackBonusPercent(Fighter attacker, AbilityDef ability, bool isFirstTurn)
        {
            if (ability == null)
            {
                return 0;
            }

            switch (ability.Trigger)
            {
                case AbilityTrigger.Comeback:
                    return attacker.LastOutcome == JankenOutcome.Lose ? ability.Percent : 0;
                case AbilityTrigger.AfterDraw:
                    return attacker.LastOutcome == JankenOutcome.Draw ? ability.Percent : 0;
                case AbilityTrigger.FirstStrike:
                    return isFirstTurn ? ability.Percent : 0;
                case AbilityTrigger.LowHpPower:
                    return attacker.Hp * 100 <= attacker.MaxHp * ability.Amount ? ability.Percent : 0;
                case AbilityTrigger.Streak:
                    var streakBonus = attacker.WinStreak * ability.Percent;
                    return ability.Max > 0 ? Math.Min(ability.Max, streakBonus) : streakBonus;
                default:
                    return 0;
            }
        }

        private void ApplyDrawAbility(Fighter fighter, TurnResult result)
        {
            var drawHeal = fighter.AbilityOf(AbilityTrigger.DrawHeal);
            if (drawHeal != null && fighter.Hp < fighter.MaxHp)
            {
                fighter.Heal(drawHeal.Amount);
                result.LogLines.Add(fighter.Name + "のチャーム「" + drawHeal.Name + "」で " + drawHeal.Amount + " 回復した。");
                MarkAbility(result, fighter, drawHeal);
            }

            var drawGauge = fighter.AbilityOf(AbilityTrigger.DrawGauge);
            if (drawGauge != null)
            {
                fighter.AddGauge(drawGauge.Amount, _rules.GaugeMax);
                MarkAbility(result, fighter, drawGauge);
            }
        }

        /// <summary>このターンに特殊能力が発動したことを、演出のために覚えておく。</summary>
        private static void MarkAbility(TurnResult result, Fighter fighter, AbilityDef ability)
        {
            if (fighter == result.Player)
            {
                result.PlayerAbilityActivated = true;
                AddOnce(result.PlayerActivatedCharmList, ability);
            }
            else
            {
                result.EnemyAbilityActivated = true;
                AddOnce(result.EnemyActivatedCharmList, ability);
            }
        }

        private static void AddOnce(List<AbilityDef> list, AbilityDef ability)
        {
            if (ability != null && !list.Contains(ability))
            {
                list.Add(ability);
            }
        }

        private static void RecordOutcome(Fighter fighter, JankenOutcome outcome)
        {
            fighter.LastOutcome = outcome;
            fighter.WinStreak = outcome == JankenOutcome.Win ? fighter.WinStreak + 1 : 0;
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
                    fighter.AddGauge(DamageCalculator.GaugeGainOnWin(_rules), _rules.GaugeMax);
                    break;
                case JankenOutcome.Draw:
                    fighter.AddGauge(_rules.GaugeGainOnDraw, _rules.GaugeMax);
                    break;
                case JankenOutcome.Lose:
                    fighter.AddGauge(_rules.GaugeGainOnLose, _rules.GaugeMax);
                    break;
            }
        }

        /// <summary>そのスペシャルに要るゲージ（指定が無ければ満タン分）。</summary>
        public int GaugeCostOf(WeaponDef weapon)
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

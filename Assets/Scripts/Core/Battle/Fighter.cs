using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core.Battle
{
    /// <summary>バトルに参加する1人分の状態。主人公も対戦相手も同じ型で扱う。</summary>
    public sealed class Fighter
    {
        private readonly Dictionary<string, int> _cooldowns = new Dictionary<string, int>();
        private readonly Dictionary<Hand, int> _seals = new Dictionary<Hand, int>();
        private readonly List<AbilityDef> _bonusCharms = new List<AbilityDef>();

        public Fighter(string name, FighterStats stats, Deck deck)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Stats = stats ?? throw new ArgumentNullException(nameof(stats));
            Deck = deck ?? throw new ArgumentNullException(nameof(deck));
            MaxHp = stats.MaxHp;
            Hp = stats.MaxHp;
        }

        public string Name { get; }

        public FighterStats Stats { get; }

        public Deck Deck { get; }

        public int MaxHp { get; }

        public int Hp { get; private set; }

        /// <summary>スペシャルゲージ。仕様書の「アルティメットゲージ」と同一のものとして扱う。</summary>
        public int Gauge { get; private set; }

        /// <summary>攻撃力バフの残り効果量。</summary>
        public int AttackBuff { get; private set; }

        /// <summary>攻撃力バフの残りターン数。</summary>
        public int AttackBuffTurns { get; private set; }

        public bool IsDefeated => Hp <= 0;

        /// <summary>装備している特殊能力（デッキのもの）。無ければ null。</summary>
        public AbilityDef Ability => Deck.Ability;

        /// <summary>
        /// バトルの最初に、ほかのチャームから選ばれて上乗せで発動しているチャーム（<see cref="AbilityTrigger.RandomCharms"/>。決勝の井上）。
        /// ふつうは空。
        /// </summary>
        public IReadOnlyList<AbilityDef> BonusCharms => _bonusCharms;

        /// <summary>効いているチャーム全部（装備しているもの → 上乗せのものの順）。</summary>
        public IEnumerable<AbilityDef> Abilities
        {
            get
            {
                if (Ability != null)
                {
                    yield return Ability;
                }

                foreach (var charm in _bonusCharms)
                {
                    yield return charm;
                }
            }
        }

        /// <summary>前のターンの結果（この Fighter から見て）。1ターン目は null。</summary>
        public Janken.JankenOutcome? LastOutcome { get; internal set; }

        /// <summary>今の連勝数。</summary>
        public int WinStreak { get; internal set; }

        /// <summary>「倒れるはずのダメージを耐える」特殊能力を、このバトルでもう使ったか。</summary>
        public bool LastStandUsed { get; internal set; }

        /// <summary>スペシャルのあとのゲージの戻り（<see cref="AbilityDef.RefillAfterSpecial"/>）を使ったか。</summary>
        public bool RefillUsed { get; internal set; }

        /// <summary>
        /// その手・その枠で使うアーツ。メインアーツの枠が空なら素手（<see cref="WeaponDef.BareHand"/>）で戦う。
        /// サブとスペシャルは、セットしていなければ null（使えない）。
        /// </summary>
        public WeaponDef WeaponFor(Hand hand, WeaponSlot slot)
        {
            var weapon = Deck.Get(hand, slot);
            if (weapon == null && slot == WeaponSlot.Main)
            {
                return WeaponDef.BareHand(hand);
            }

            return weapon;
        }

        /// <summary>その種類の特殊能力が効いているか（上乗せのチャームも見る）。</summary>
        public bool Has(AbilityTrigger trigger)
        {
            return AbilityOf(trigger) != null;
        }

        /// <summary>その種類の特殊能力のうち、最初に見つかったもの。無ければ null。</summary>
        public AbilityDef AbilityOf(AbilityTrigger trigger)
        {
            foreach (var ability in Abilities)
            {
                if (ability.Trigger == trigger)
                {
                    return ability;
                }
            }

            return null;
        }

        /// <summary>上乗せのチャームを付ける（前のものは外す）。</summary>
        public void EquipBonusCharms(IEnumerable<AbilityDef> charms)
        {
            _bonusCharms.Clear();
            if (charms == null)
            {
                return;
            }

            foreach (var charm in charms)
            {
                if (charm != null)
                {
                    _bonusCharms.Add(charm);
                }
            }
        }

        /// <summary>そのウェポンが使えるようになるまでの残りターン数。</summary>
        public int CooldownOf(string weaponId)
        {
            return weaponId != null && _cooldowns.TryGetValue(weaponId, out var turns) ? turns : 0;
        }

        /// <summary>その手が封じられている残りターン数。</summary>
        public int SealTurnsOf(Hand hand)
        {
            return _seals.TryGetValue(hand, out var turns) ? turns : 0;
        }

        public bool IsHandSealed(Hand hand)
        {
            return SealTurnsOf(hand) > 0;
        }

        /// <summary>封じられていない手が1つも無い状態（＝全封じ）かどうか。</summary>
        public bool IsFullySealed
        {
            get
            {
                foreach (var hand in JankenRule.AllHands())
                {
                    if (!IsHandSealed(hand))
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        internal void TakeDamage(int damage)
        {
            if (damage <= 0)
            {
                return;
            }

            Hp = Math.Max(0, Hp - damage);
        }

        internal void Heal(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Hp = Math.Min(MaxHp, Hp + amount);
        }

        internal void AddGauge(int amount, int gaugeMax)
        {
            Gauge = Math.Max(0, Math.Min(gaugeMax, Gauge + amount));
        }

        internal void ConsumeGauge(int amount)
        {
            Gauge = Math.Max(0, Gauge - amount);
        }

        internal void StartCooldown(string weaponId, int turns)
        {
            if (weaponId == null || turns <= 0)
            {
                return;
            }

            // 使ったターンの終わりに 1 減るので、1ターン分を足して保持する。
            _cooldowns[weaponId] = turns + 1;
        }

        internal void ApplySeal(Hand hand, int turns)
        {
            if (turns <= 0)
            {
                return;
            }

            var current = SealTurnsOf(hand);
            _seals[hand] = Math.Max(current, turns + 1);
        }

        internal void ApplyAttackBuff(int amount, int turns)
        {
            if (amount == 0 || turns <= 0)
            {
                return;
            }

            AttackBuff += amount;
            AttackBuffTurns = Math.Max(AttackBuffTurns, turns + 1);
        }

        /// <summary>ターン終わりの経過処理。クールダウン・封じ・バフを1ターン分進める。</summary>
        internal void TickTurnEnd()
        {
            if (_cooldowns.Count > 0)
            {
                var ids = new List<string>(_cooldowns.Keys);
                foreach (var id in ids)
                {
                    var turns = _cooldowns[id] - 1;
                    if (turns <= 0)
                    {
                        _cooldowns.Remove(id);
                    }
                    else
                    {
                        _cooldowns[id] = turns;
                    }
                }
            }

            if (_seals.Count > 0)
            {
                var hands = new List<Hand>(_seals.Keys);
                foreach (var hand in hands)
                {
                    var turns = _seals[hand] - 1;
                    if (turns <= 0)
                    {
                        _seals.Remove(hand);
                    }
                    else
                    {
                        _seals[hand] = turns;
                    }
                }
            }

            if (AttackBuffTurns > 0)
            {
                AttackBuffTurns--;
                if (AttackBuffTurns == 0)
                {
                    AttackBuff = 0;
                }
            }
        }
    }
}

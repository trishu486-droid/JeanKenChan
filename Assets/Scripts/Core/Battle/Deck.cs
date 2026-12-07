using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>デッキ検証の結果。</summary>
    public sealed class DeckValidation
    {
        private readonly List<string> _errors = new List<string>();

        public bool IsValid => _errors.Count == 0;

        public IReadOnlyList<string> Errors => _errors;

        internal void Add(string message)
        {
            _errors.Add(message);
        }
    }

    /// <summary>
    /// 3つの手 × 3種類のスロットにウェポンを割り当てたデッキ。
    /// メインウェポンは各手に必須、サブ・スペシャルは任意。
    /// ほかに特殊能力を1つだけ装備できる（コストはウェポンと同じ上限から払う）。
    ///
    /// スペシャルアーツは、ふつうは**どれか1つの手にだけ**セットできる（2026-12-07。読み合いのため）。
    /// チャームによっては <see cref="AbilityDef.ExtraSpecialSlots"/> だけ多くセットできる（<see cref="SpecialLimit"/>）。
    /// </summary>
    public sealed class Deck
    {
        /// <summary>チャームが無いときにセットできるスペシャルアーツの数。</summary>
        public const int DefaultSpecialLimit = 1;

        private readonly Dictionary<Hand, Dictionary<WeaponSlot, WeaponDef>> _slots =
            new Dictionary<Hand, Dictionary<WeaponSlot, WeaponDef>>();

        public Deck()
        {
            foreach (var hand in JankenRule.AllHands())
            {
                _slots[hand] = new Dictionary<WeaponSlot, WeaponDef>();
            }
        }

        /// <summary>ウェポン一覧からデッキを組む。手とスロットは各ウェポンの定義に従う。</summary>
        public static Deck Build(IEnumerable<WeaponDef> weapons)
        {
            if (weapons == null)
            {
                throw new ArgumentNullException(nameof(weapons));
            }

            var deck = new Deck();
            foreach (var weapon in weapons)
            {
                deck.Set(weapon);
            }

            return deck;
        }

        /// <summary>ウェポンを定義どおりの位置に割り当てる。同じ位置の既存ウェポンは置き換わる。</summary>
        public void Set(WeaponDef weapon)
        {
            if (weapon == null)
            {
                throw new ArgumentNullException(nameof(weapon));
            }

            _slots[weapon.Hand][weapon.Slot] = weapon;
        }

        /// <summary>
        /// アーツをセットする。スペシャルアーツで、セットすると <see cref="SpecialLimit"/> を超えるときは、
        /// ほかの手のスペシャルアーツを外して入れ替える（威力の低いものから）。外したものを返す（無ければ空）。
        /// ジャケッチの画面で付け替えるときはこちらを使う。
        /// </summary>
        public List<WeaponDef> SetKeepingSpecialLimit(WeaponDef weapon)
        {
            Set(weapon);
            return weapon.Slot == WeaponSlot.Special ? TrimSpecials(weapon) : new List<WeaponDef>();
        }

        /// <summary>
        /// スペシャルアーツが <see cref="SpecialLimit"/> を超えていたら、威力の低いものから外す
        /// （チャームを外したとき、古いセーブを読んだときなど）。keep は外さない。外したものを返す。
        /// </summary>
        public List<WeaponDef> TrimSpecials(WeaponDef keep = null)
        {
            var removed = new List<WeaponDef>();
            var specials = Specials();
            specials.Remove(keep);
            specials.Sort((a, b) =>
            {
                var byPower = a.Power.CompareTo(b.Power);
                return byPower != 0 ? byPower : string.CompareOrdinal(b.Id, a.Id);
            });
            foreach (var weapon in specials)
            {
                if (SpecialCount <= SpecialLimit)
                {
                    break;
                }

                Clear(weapon.Hand, WeaponSlot.Special);
                removed.Add(weapon);
            }

            return removed;
        }

        /// <summary>セットしているスペシャルアーツ（グー・チョキ・パーの順）。</summary>
        public List<WeaponDef> Specials()
        {
            var list = new List<WeaponDef>();
            foreach (var hand in JankenRule.AllHands())
            {
                var weapon = Get(hand, WeaponSlot.Special);
                if (weapon != null)
                {
                    list.Add(weapon);
                }
            }

            return list;
        }

        /// <summary>セットしているスペシャルアーツの数。</summary>
        public int SpecialCount => Specials().Count;

        /// <summary>セットできるスペシャルアーツの数。ふつうは1つ。チャームで増える（3つまで）。</summary>
        public int SpecialLimit
        {
            get
            {
                var limit = DefaultSpecialLimit + (Ability != null ? Ability.ExtraSpecialSlots : 0);
                return Math.Min(limit, 3);
            }
        }

        public void Clear(Hand hand, WeaponSlot slot)
        {
            _slots[hand].Remove(slot);
        }

        /// <summary>割り当てられたウェポン。未設定なら null。</summary>
        public WeaponDef Get(Hand hand, WeaponSlot slot)
        {
            return _slots[hand].TryGetValue(slot, out var weapon) ? weapon : null;
        }

        public IEnumerable<WeaponDef> All()
        {
            foreach (var hand in JankenRule.AllHands())
            {
                foreach (var slot in new[] { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special })
                {
                    var weapon = Get(hand, slot);
                    if (weapon != null)
                    {
                        yield return weapon;
                    }
                }
            }
        }

        /// <summary>装備している特殊能力。無ければ null。1つだけ装備できる。</summary>
        public AbilityDef Ability { get; set; }

        /// <summary>デッキ全体のコスト（特殊能力を含む）。</summary>
        public int TotalCost
        {
            get
            {
                var total = Ability != null ? Ability.Cost : 0;
                foreach (var weapon in All())
                {
                    total += weapon.Cost;
                }

                return total;
            }
        }

        /// <summary>コスト上限と必須スロットを満たしているか検証する。</summary>
        public DeckValidation Validate(int costCapacity)
        {
            var result = new DeckValidation();
            foreach (var hand in JankenRule.AllHands())
            {
                if (Get(hand, WeaponSlot.Main) == null)
                {
                    result.Add(HandId.ToId(hand) + " のメインアーツがセットされていません。");
                }
            }

            if (SpecialCount > SpecialLimit)
            {
                result.Add("スペシャルアーツは " + SpecialLimit + " つまでです（今は " + SpecialCount + " つ）。");
            }

            var total = TotalCost;
            if (total > costCapacity)
            {
                result.Add("メモリが上限を超えています（" + total + " / " + costCapacity + "）。");
            }

            return result;
        }
    }
}

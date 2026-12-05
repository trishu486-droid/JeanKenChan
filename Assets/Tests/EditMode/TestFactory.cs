using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Tests
{
    /// <summary>テスト用のデータ生成。</summary>
    public static class TestFactory
    {
        public static WeaponDef Weapon(
            string id,
            Hand hand,
            WeaponSlot slot = WeaponSlot.Main,
            int power = 10,
            int cost = 2,
            int cooldown = 0,
            int gaugeCost = 0,
            IReadOnlyList<WeaponEffect> effects = null)
        {
            return new WeaponDef
            {
                Id = id,
                Hand = hand,
                Slot = slot,
                Name = id,
                Power = power,
                Cost = cost,
                Cooldown = cooldown,
                GaugeCost = gaugeCost,
                Effects = effects ?? new List<WeaponEffect>(),
            };
        }

        /// <summary>3つの手にメインウェポンだけを持つデッキ。</summary>
        public static Deck MainOnlyDeck(string prefix, int power = 10)
        {
            var deck = new Deck();
            foreach (var hand in JankenRule.AllHands())
            {
                deck.Set(Weapon(prefix + "_" + HandId.ToId(hand), hand, WeaponSlot.Main, power));
            }

            return deck;
        }

        /// <summary>3つの手を同じレベルにしたステータス。攻撃力はレベル × 3。会心は全体で1つ。</summary>
        public static FighterStats Stats(int maxHp = 100, int level = 1, int critical = 0)
        {
            var stats = new FighterStats { MaxHp = maxHp, Critical = critical };
            foreach (var hand in JankenRule.AllHands())
            {
                stats[hand].Level = level;
            }

            return stats;
        }

        public static Fighter Fighter(
            string name,
            Deck deck = null,
            int maxHp = 100,
            int level = 1,
            int critical = 0)
        {
            return new Fighter(name, Stats(maxHp, level, critical), deck ?? MainOnlyDeck(name));
        }

        /// <summary>クリティカルが出ない乱数（NextInt は常に 99 相当）。</summary>
        public static IRandomSource NoCritical()
        {
            return new QueuedRandom { Fallback = 99 };
        }

        /// <summary>必ずクリティカルになる乱数（NextInt は常に 0）。</summary>
        public static IRandomSource AlwaysCritical()
        {
            return new QueuedRandom { Fallback = 0 };
        }
    }
}

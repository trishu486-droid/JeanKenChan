using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Training
{
    /// <summary>
    /// 戦う側のステータス一式。主人公（セーブデータで育つ）と対戦相手（固定データ）の両方で使う。
    /// </summary>
    public sealed class FighterStats
    {
        private readonly Dictionary<Hand, HandStats> _hands = new Dictionary<Hand, HandStats>
        {
            { Hand.Gu, new HandStats() },
            { Hand.Choki, new HandStats() },
            { Hand.Pa, new HandStats() },
        };

        /// <summary>メインステータス「コスト」。デッキに積めるコストの上限。</summary>
        public int CostCapacity { get; set; } = 10;

        public int MaxHp { get; set; } = 100;

        /// <summary>会心率（%）。手ごとではなく、どの手で勝っても同じ。</summary>
        public int Critical { get; set; }

        public HandStats this[Hand hand]
        {
            get
            {
                if (!_hands.TryGetValue(hand, out var stats))
                {
                    throw new ArgumentOutOfRangeException(nameof(hand), hand, "未知の手です。");
                }

                return stats;
            }
        }

        public FighterStats Clone()
        {
            var clone = new FighterStats { CostCapacity = CostCapacity, MaxHp = MaxHp, Critical = Critical };
            foreach (var hand in JankenRule.AllHands())
            {
                clone._hands[hand] = this[hand].Clone();
            }

            return clone;
        }
    }
}

using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// 準決勝の数見の AI。相手の手を「読む」のではなく「数える」。
    ///
    /// このバトルで相手が出した手を数え、いちばん多い手に勝つ手を、だいたい 7 割の確率で出す。
    /// 残りと、まだ数が足りない最初のうちは <see cref="SimpleStrategy"/> と同じくランダム。
    /// 偏りなく出していれば、数えても当たらない（「クセのないお前でいけ」）。
    /// 逆に、わざと同じ手を続けて数見に「勝つ手」を出させ、その裏をかくこともできる。
    /// 手を必ず当てるのは宇宙人だけ、の決まりはこれで守れる。
    /// </summary>
    public sealed class CountingStrategy : IBattleStrategy
    {
        /// <summary>これより少ないうちは数えない（サンプルが足りない）。</summary>
        public const int MinSamples = 3;

        /// <summary>数えた結果に従う確率（%）。</summary>
        public const int FollowPercent = 70;

        private readonly IRandomSource _random;
        private readonly SimpleStrategy _fallback;

        public CountingStrategy(IRandomSource random)
        {
            _random = random;
            _fallback = new SimpleStrategy(random);
        }

        public BattleAction Choose(BattleEngine engine, BattleState state, Fighter self, Fighter opponent)
        {
            var history = state.HandsOf(opponent);
            if (history.Count >= MinSamples && _random.NextInt(100) < FollowPercent)
            {
                var predicted = MostUsed(history);
                if (predicted.HasValue)
                {
                    var action = SimpleStrategy.BestActionWith(engine, self, JankenRule.WinnerAgainst(predicted.Value));
                    if (action.HasValue)
                    {
                        return action.Value;
                    }
                }
            }

            return _fallback.Choose(engine, state, self, opponent);
        }

        /// <summary>いちばん多く出された手。同数で並んだら null（決めつけない）。</summary>
        public static Hand? MostUsed(IReadOnlyList<Hand> history)
        {
            var counts = new Dictionary<Hand, int> { { Hand.Gu, 0 }, { Hand.Choki, 0 }, { Hand.Pa, 0 } };
            foreach (var hand in history)
            {
                counts[hand]++;
            }

            Hand? best = null;
            var bestCount = -1;
            var tied = false;
            foreach (var hand in JankenRule.AllHands())
            {
                if (counts[hand] > bestCount)
                {
                    best = hand;
                    bestCount = counts[hand];
                    tied = false;
                }
                else if (counts[hand] == bestCount)
                {
                    tied = true;
                }
            }

            return tied ? null : best;
        }
    }

    /// <summary>enemies.json の "strategy" から AI を作る。</summary>
    public static class BattleStrategies
    {
        public const string Simple = "simple";
        public const string Counting = "counting";

        public static IBattleStrategy Create(string name, IRandomSource random)
        {
            switch (name)
            {
                case Counting:
                    return new CountingStrategy(random);
                default:
                    return new SimpleStrategy(random);
            }
        }
    }
}

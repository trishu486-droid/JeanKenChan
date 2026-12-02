using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// バトル（連戦ならその全試合）の記録。主人公がどの手で何回勝ったかを数える。
    /// 野良試合の「いちばん勝った手が伸びる」や、反省会の分析に使う。
    /// </summary>
    public sealed class BattleRecord
    {
        private readonly Dictionary<Hand, int> _wins = new Dictionary<Hand, int>
        {
            { Hand.Gu, 0 }, { Hand.Choki, 0 }, { Hand.Pa, 0 },
        };

        private readonly Dictionary<Hand, int> _used = new Dictionary<Hand, int>
        {
            { Hand.Gu, 0 }, { Hand.Choki, 0 }, { Hand.Pa, 0 },
        };

        public int Turns { get; private set; }

        public void Add(TurnResult turn)
        {
            if (turn == null)
            {
                throw new ArgumentNullException(nameof(turn));
            }

            Turns++;
            _used[turn.PlayerHand]++;
            if (turn.Outcome == JankenOutcome.Win)
            {
                _wins[turn.PlayerHand]++;
            }
        }

        /// <summary>その手で勝った回数。</summary>
        public int WinsWith(Hand hand)
        {
            return _wins[hand];
        }

        /// <summary>その手を出した回数。</summary>
        public int TimesUsed(Hand hand)
        {
            return _used[hand];
        }

        /// <summary>いちばん多く勝った手。1回も勝っていなければ null。同数ならグー・チョキ・パーの順。</summary>
        public Hand? TopHand
        {
            get
            {
                Hand? best = null;
                var bestWins = 0;
                foreach (var hand in JankenRule.AllHands())
                {
                    if (_wins[hand] > bestWins)
                    {
                        best = hand;
                        bestWins = _wins[hand];
                    }
                }

                return best;
            }
        }
    }
}

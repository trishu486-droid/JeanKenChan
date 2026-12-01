using System;

namespace JeanKenChan.Core.Janken
{
    /// <summary>じゃんけんの勝敗判定。副作用を持たない純粋な処理。</summary>
    public static class JankenRule
    {
        /// <summary><paramref name="self"/> 視点の勝敗を返す。</summary>
        public static JankenOutcome Resolve(Hand self, Hand opponent)
        {
            if (self == opponent)
            {
                return JankenOutcome.Draw;
            }

            return Beats(self, opponent) ? JankenOutcome.Win : JankenOutcome.Lose;
        }

        /// <summary><paramref name="self"/> が <paramref name="opponent"/> に勝つ手かどうか。</summary>
        public static bool Beats(Hand self, Hand opponent)
        {
            switch (self)
            {
                case Hand.Gu:
                    return opponent == Hand.Choki;
                case Hand.Choki:
                    return opponent == Hand.Pa;
                case Hand.Pa:
                    return opponent == Hand.Gu;
                default:
                    throw new ArgumentOutOfRangeException(nameof(self), self, "未知の手です。");
            }
        }

        /// <summary><paramref name="hand"/> に勝てる手（＝ hand を負かす手）を返す。</summary>
        public static Hand WinnerAgainst(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return Hand.Pa;
                case Hand.Choki:
                    return Hand.Gu;
                case Hand.Pa:
                    return Hand.Choki;
                default:
                    throw new ArgumentOutOfRangeException(nameof(hand), hand, "未知の手です。");
            }
        }

        /// <summary>全ての手。アロケーションを避けたいので配列を使い回さず都度コピーを返す。</summary>
        public static Hand[] AllHands()
        {
            return new[] { Hand.Gu, Hand.Choki, Hand.Pa };
        }
    }
}

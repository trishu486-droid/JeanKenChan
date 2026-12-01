using System;

namespace JeanKenChan.Core.Janken
{
    /// <summary>JSON などの文字列表現（gu / choki / pa）と <see cref="Hand"/> の相互変換。</summary>
    public static class HandId
    {
        public const string Gu = "gu";
        public const string Choki = "choki";
        public const string Pa = "pa";

        public static string ToId(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return Gu;
                case Hand.Choki:
                    return Choki;
                case Hand.Pa:
                    return Pa;
                default:
                    throw new ArgumentOutOfRangeException(nameof(hand), hand, "未知の手です。");
            }
        }

        public static bool TryParse(string id, out Hand hand)
        {
            switch (id)
            {
                case Gu:
                    hand = Hand.Gu;
                    return true;
                case Choki:
                    hand = Hand.Choki;
                    return true;
                case Pa:
                    hand = Hand.Pa;
                    return true;
                default:
                    hand = Hand.Gu;
                    return false;
            }
        }
    }
}

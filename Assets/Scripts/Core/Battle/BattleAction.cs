using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>1ターンの選択。「どの手で、どの種類のウェポンを使うか」。</summary>
    public readonly struct BattleAction
    {
        public BattleAction(Hand hand, WeaponSlot slot)
        {
            Hand = hand;
            Slot = slot;
        }

        public Hand Hand { get; }

        public WeaponSlot Slot { get; }

        public override string ToString()
        {
            return HandId.ToId(Hand) + "/" + WeaponSlotId.ToId(Slot);
        }
    }

    /// <summary>選択が使えるかどうかの判定結果。</summary>
    public readonly struct ActionAvailability
    {
        private ActionAvailability(bool isAvailable, string reason)
        {
            IsAvailable = isAvailable;
            Reason = reason;
        }

        public bool IsAvailable { get; }

        /// <summary>使えない理由。使える場合は null。</summary>
        public string Reason { get; }

        public static ActionAvailability Available()
        {
            return new ActionAvailability(true, null);
        }

        public static ActionAvailability Unavailable(string reason)
        {
            return new ActionAvailability(false, reason);
        }
    }
}

using JeanKenChan.Core.Events;

namespace JeanKenChan.Core.Minigame
{
    /// <summary>ミニゲームの結果。画面で点数・ランク・ご褒美を出すのに使う。</summary>
    public sealed class MinigameResult
    {
        public MinigameResult(int reachedPiece, MinigameRank rank, EventOutcome outcome)
        {
            ReachedPiece = reachedPiece;
            Rank = rank;
            Outcome = outcome;
        }

        /// <summary>いちばん大きく作れたちびの番号（0 から）。</summary>
        public int ReachedPiece { get; }

        /// <summary>取れたランク。どのランクにも届かなければ null。</summary>
        public MinigameRank Rank { get; }

        /// <summary>入ったご褒美（経験値・好感度など）。</summary>
        public EventOutcome Outcome { get; }
    }
}

using System;

namespace JeanKenChan.Core.Battle
{
    /// <summary>進行中のバトルの状態。</summary>
    public sealed class BattleState
    {
        public BattleState(Fighter player, Fighter enemy)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
            Enemy = enemy ?? throw new ArgumentNullException(nameof(enemy));
        }

        public Fighter Player { get; }

        public Fighter Enemy { get; }

        /// <summary>解決済みのターン数。</summary>
        public int TurnNumber { get; internal set; }

        public BattleStatus Status { get; internal set; } = BattleStatus.InProgress;

        public bool IsFinished => Status != BattleStatus.InProgress;
    }
}

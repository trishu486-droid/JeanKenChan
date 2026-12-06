using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;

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

        private readonly List<Hand> _playerHands = new List<Hand>();
        private readonly List<Hand> _enemyHands = new List<Hand>();

        /// <summary>主人公がこれまでに出した手（古い順）。</summary>
        public IReadOnlyList<Hand> PlayerHands => _playerHands;

        /// <summary>相手がこれまでに出した手（古い順）。</summary>
        public IReadOnlyList<Hand> EnemyHands => _enemyHands;

        /// <summary>その人の相手（読む側から見た対戦相手）が出してきた手。</summary>
        public IReadOnlyList<Hand> HandsOf(Fighter fighter)
        {
            return ReferenceEquals(fighter, Player) ? _playerHands : _enemyHands;
        }

        internal void RecordHands(Hand playerHand, Hand enemyHand)
        {
            _playerHands.Add(playerHand);
            _enemyHands.Add(enemyHand);
        }
    }
}

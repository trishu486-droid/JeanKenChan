using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>バトル全体の決着状況。</summary>
    public enum BattleStatus
    {
        InProgress = 0,
        PlayerWin = 1,
        EnemyWin = 2,

        /// <summary>同時に倒れた場合。</summary>
        DoubleKnockOut = 3,
    }

    /// <summary>1ターンの結果。UI の演出とログはこの内容から組み立てる。</summary>
    public sealed class TurnResult
    {
        public int TurnNumber { get; internal set; }

        public Hand PlayerHand { get; internal set; }

        public Hand EnemyHand { get; internal set; }

        /// <summary>主人公視点のじゃんけん結果。</summary>
        public JankenOutcome Outcome { get; internal set; }

        /// <summary>攻撃したウェポン。あいこなら null。</summary>
        public WeaponDef AttackWeapon { get; internal set; }

        /// <summary>与えたダメージ。</summary>
        public int Damage { get; internal set; }

        public bool IsCritical { get; internal set; }

        /// <summary>スペシャルウェポンが不発（負け）になったか。</summary>
        public bool PlayerSpecialFizzled { get; internal set; }

        public bool EnemySpecialFizzled { get; internal set; }

        public int PlayerHp { get; internal set; }

        public int EnemyHp { get; internal set; }

        public int PlayerGauge { get; internal set; }

        public int EnemyGauge { get; internal set; }

        public BattleStatus Status { get; internal set; }

        internal readonly List<string> LogLines = new List<string>();

        /// <summary>演出・デバッグ用の日本語ログ。</summary>
        public IReadOnlyList<string> Log => LogLines;
    }
}

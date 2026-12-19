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

        /// <summary>
        /// あいこで両者が受けたダメージ（同じ値）。あいこでなければ 0。
        /// 踏みとどまるチャームで減ったときは、そちらの受けた分は <see cref="PlayerDrawDamage"/> / <see cref="EnemyDrawDamage"/> を見る。
        /// </summary>
        public int DrawDamage { get; internal set; }

        /// <summary>あいこで主人公が実際に受けたダメージ。</summary>
        public int PlayerDrawDamage { get; internal set; }

        /// <summary>あいこで相手が実際に受けたダメージ。</summary>
        public int EnemyDrawDamage { get; internal set; }

        /// <summary>スペシャルウェポンが不発（負け）になったか。</summary>
        public bool PlayerSpecialFizzled { get; internal set; }

        public bool EnemySpecialFizzled { get; internal set; }

        public int PlayerHp { get; internal set; }

        public int EnemyHp { get; internal set; }

        public int PlayerGauge { get; internal set; }

        public int EnemyGauge { get; internal set; }

        public BattleStatus Status { get; internal set; }

        /// <summary>
        /// このターンに主人公の特殊能力が発動したか（演出のカットインの目印）。
        /// いつも効いている能力（会心率アップ）と、バトルの最初に効く能力（ゲージが溜まった状態で始まる）は含まない。
        /// </summary>
        public bool PlayerAbilityActivated { get; internal set; }

        /// <summary>このターンに相手の特殊能力が発動したか。</summary>
        public bool EnemyAbilityActivated { get; internal set; }

        /// <summary>このターンに発動した主人公のチャーム（決勝の井上のように、いくつも効いているときに、どれが光ったかを出すため）。</summary>
        public IReadOnlyList<AbilityDef> PlayerActivatedCharms => PlayerActivatedCharmList;

        /// <summary>このターンに発動した相手のチャーム。</summary>
        public IReadOnlyList<AbilityDef> EnemyActivatedCharms => EnemyActivatedCharmList;

        internal readonly List<AbilityDef> PlayerActivatedCharmList = new List<AbilityDef>();

        internal readonly List<AbilityDef> EnemyActivatedCharmList = new List<AbilityDef>();

        /// <summary>主人公がスペシャルウェポンを発動したか（あいこでは発動しない）。</summary>
        public bool PlayerUsedSpecial { get; internal set; }

        /// <summary>相手がスペシャルウェポンを発動したか。</summary>
        public bool EnemyUsedSpecial { get; internal set; }

        /// <summary>どちらが主人公かを見分けるため（エンジンの中だけで使う）。</summary>
        internal Fighter Player;

        internal readonly List<string> LogLines = new List<string>();

        /// <summary>演出・デバッグ用の日本語ログ。</summary>
        public IReadOnlyList<string> Log => LogLines;
    }
}

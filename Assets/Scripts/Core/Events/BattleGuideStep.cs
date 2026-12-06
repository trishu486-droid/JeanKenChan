using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Events
{
    /// <summary>
    /// バトルの案内の1ターン分（events.json の "battleGuide" の1つ。2026-12-07）。
    /// チュートリアルのバトルで、最初の何ターンかは画面を少し暗くして、だれか（ふつうはあき）が「これを出してみろ」と手を勧める。
    /// そのターンの相手の手は <see cref="EnemyHand"/> に決まっていて、勧める手（<see cref="PlayerHand"/>）を出せば必ず勝つ。
    /// 案内のあいだは、勧めた手のメインアーツしか選べない。案内が尽きたら、ふつうに戦う。
    /// </summary>
    public sealed class BattleGuideStep
    {
        /// <summary>そのターンに相手が出す手（"enemyHand"）。</summary>
        public Hand EnemyHand { get; set; }

        /// <summary>勧める手（相手の手に勝つ手）。</summary>
        public Hand PlayerHand => JankenRule.WinnerAgainst(EnemyHand);

        /// <summary>案内する人（"speaker"。キャラクターの id）。省くと "aki"。</summary>
        public string Speaker { get; set; } = "aki";

        /// <summary>案内の一言（"text"）。省くと「〇〇を出してみろ！」。</summary>
        public string Text { get; set; }
    }
}

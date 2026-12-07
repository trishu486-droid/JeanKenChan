using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Dialogue
{
    /// <summary>ジャケッチの案内で、プレイヤーにやってもらうこと。</summary>
    public enum JakecchiGuideTask
    {
        /// <summary>チャームを付ける（"charm"）。</summary>
        Charm = 0,

        /// <summary>手と枠を決めて、アーツをセットする（"art"）。</summary>
        Art = 1,

        /// <summary>ジャケッチをとじる（"close"）。</summary>
        Close = 2,
    }

    /// <summary>
    /// ジャケッチの案内の1歩（会話のノードの "jakecchiGuide"。2026-12-07）。
    /// 2026-12-08（本人「ここをクリック、ここで選択してくれ、これでOKだ！までやっちゃっていい」）から、1歩を細かく分けて、
    /// 次にやることだけを受けつける：手のタブを選ぶ（ちがう手のとき）→ 枠を選ぶ → 一覧で選んで決定 → 「これでOKだ！」。
    /// 全部済むまでジャケッチはとじられない（"close" の歩は、とじたら済む）。
    /// </summary>
    public sealed class JakecchiGuideStep
    {
        /// <summary>やってもらうこと（"task"）。</summary>
        public JakecchiGuideTask Task { get; set; }

        /// <summary>
        /// 選んでほしいもの（"id"）。チャームならチャームの id、アーツならアーツの id。省くと、その枠に入るものなら何でもよい。
        /// アーツの id を書いて "hand" / "slot" を省くと、そのアーツの手と枠になる。
        /// </summary>
        public string Id { get; set; }

        /// <summary>アーツをセットする手（"hand"。"art" だけ。省くと "id" のアーツの手か "gu"）。</summary>
        public Hand Hand { get; set; } = Hand.Gu;

        /// <summary>アーツをセットする枠（"slot"。"art" だけ。省くと "id" のアーツの枠か "main"）。</summary>
        public WeaponSlot Slot { get; set; } = WeaponSlot.Main;

        /// <summary>"hand" を書いたか（書いていなければ "id" のアーツに合わせる）。</summary>
        public bool HandGiven { get; set; }

        /// <summary>"slot" を書いたか。</summary>
        public bool SlotGiven { get; set; }

        /// <summary>案内する人（"speaker"。キャラクターの id）。省くと "aki"。</summary>
        public string Speaker { get; set; } = "aki";

        /// <summary>最初に出す一言（"text"。タブや枠を選んでもらうところ）。省くと決まった言い方（「左の『チャーム』の枠を選んでくれ。」など）。</summary>
        public string Text { get; set; }

        /// <summary>一覧で選んでもらうところの一言（"selectText"）。省くと「一覧から『おかわり』を選んで、決定だ。」など。</summary>
        public string SelectText { get; set; }

        /// <summary>できたときの一言（"doneText"）。省くと「これでOKだ！」。決定キーかクリックで次へ。</summary>
        public string DoneText { get; set; }
    }
}

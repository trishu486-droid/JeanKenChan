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
    /// 吹き出しで一言出して、プレイヤーがそのとおりに操作したら次の歩へ進む。
    /// 全部済むまでジャケッチはとじられない（"close" の歩は、とじたら済む）。
    /// </summary>
    public sealed class JakecchiGuideStep
    {
        /// <summary>やってもらうこと（"task"）。</summary>
        public JakecchiGuideTask Task { get; set; }

        /// <summary>アーツをセットする手（"hand"。"art" だけ。省くと "gu"）。</summary>
        public Hand Hand { get; set; } = Hand.Gu;

        /// <summary>アーツをセットする枠（"slot"。"art" だけ。省くと "main"）。</summary>
        public WeaponSlot Slot { get; set; } = WeaponSlot.Main;

        /// <summary>案内する人（"speaker"。キャラクターの id）。省くと "aki"。</summary>
        public string Speaker { get; set; } = "aki";

        /// <summary>吹き出しの一言（"text"）。省くと決まった言い方（「チャームを付けてみろ！」など）。</summary>
        public string Text { get; set; }
    }
}

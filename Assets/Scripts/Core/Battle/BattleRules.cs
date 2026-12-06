namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// バトルの数値ルール。バランス調整で触る値をここに集める。
    /// </summary>
    public sealed class BattleRules
    {
        public static readonly BattleRules Default = new BattleRules();

        /// <summary>スペシャルゲージの上限。</summary>
        public int GaugeMax { get; set; } = 100;

        /// <summary>じゃんけんに勝ったときの素のゲージ上昇量。</summary>
        public int GaugeGainOnWin { get; set; } = 20;

        /// <summary>あいこのときのゲージ上昇量。</summary>
        public int GaugeGainOnDraw { get; set; } = 0;

        /// <summary>負けたときのゲージ上昇量。</summary>
        public int GaugeGainOnLose { get; set; } = 0;

        /// <summary>クリティカル時のダメージ倍率（百分率）。150 なら 1.5 倍。</summary>
        public int CriticalPercent { get; set; } = 150;

        /// <summary>クリティカル率の上限（%）。</summary>
        public int CriticalRateCap { get; set; } = 80;

        /// <summary>
        /// あいこのダメージ（2026-12-06）。両者が選んだアーツのダメージ（会心なし）を足して、この割合（%）を
        /// 両者に与える。50 なら「足して2で分け合う」。0 にすると、あいこではダメージが無い（前のルール）。
        /// </summary>
        public int DrawDamagePercent { get; set; } = 50;

        /// <summary>最低ダメージ。計算結果がこれを下回っても必ずこの分は入る。</summary>
        public int MinimumDamage { get; set; } = 1;
    }
}

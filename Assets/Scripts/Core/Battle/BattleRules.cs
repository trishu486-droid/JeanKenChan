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

        /// <summary>最低ダメージ。計算結果がこれを下回っても必ずこの分は入る。</summary>
        public int MinimumDamage { get; set; } = 1;

        /// <summary>
        /// ヘイスト 100 でゲージ上昇量が何倍になるか（百分率）。
        /// 上昇量 = GaugeGainOnWin × (100 + Haste × HasteGaugePercentPerPoint / 100) / 100。
        /// </summary>
        public int HasteGaugePercentPerPoint { get; set; } = 100;
    }
}

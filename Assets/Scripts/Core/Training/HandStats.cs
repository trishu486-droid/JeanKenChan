namespace JeanKenChan.Core.Training
{
    /// <summary>
    /// 手ごとのステータス。持つのはレベルと経験値だけ（2026-12-06 にステータスを減らした）。
    /// 攻撃力はレベルで決まる（<see cref="LevelCurve.AttackPerLevel"/>）。会心は手ごとではなく <see cref="FighterStats.Critical"/>。
    /// </summary>
    public sealed class HandStats
    {
        public int Level { get; set; } = 1;

        /// <summary>次のレベルまでに溜めた経験値。</summary>
        public int Exp { get; set; }

        /// <summary>この手で勝ったときのダメージに乗る値（レベル × <see cref="LevelCurve.AttackPerLevel"/>）。</summary>
        public int Attack => Level * LevelCurve.AttackPerLevel;

        public HandStats Clone()
        {
            return new HandStats
            {
                Level = Level,
                Exp = Exp,
            };
        }
    }
}

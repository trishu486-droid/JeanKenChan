namespace JeanKenChan.Core.Training
{
    /// <summary>
    /// 手ごとのステータス。レベルはメインステータス（グー・チョキ・パー）、
    /// 攻撃力・クリティカル・ヘイストはトレーニングで伸びるサブステータス。
    /// </summary>
    public sealed class HandStats
    {
        public int Level { get; set; } = 1;

        /// <summary>次のレベルまでに溜めた経験値。</summary>
        public int Exp { get; set; }

        /// <summary>この手で勝ったときのダメージに乗る値。</summary>
        public int Attack { get; set; }

        /// <summary>この手で勝ったときのクリティカル率（%相当の素の値）。</summary>
        public int Critical { get; set; }

        /// <summary>この手で勝ったときのスペシャルゲージ上昇量に乗る値。</summary>
        public int Haste { get; set; }

        public HandStats Clone()
        {
            return new HandStats
            {
                Level = Level,
                Exp = Exp,
                Attack = Attack,
                Critical = Critical,
                Haste = Haste,
            };
        }
    }
}

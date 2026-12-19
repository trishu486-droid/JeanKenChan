namespace JeanKenChan.Core.Battle
{
    /// <summary>特殊能力がいつ・何をするか。</summary>
    public enum AbilityTrigger
    {
        /// <summary>あいこのとき、HP を <see cref="AbilityDef.Amount"/> 回復する。</summary>
        DrawHeal,

        /// <summary>あいこのとき、スペシャルゲージが <see cref="AbilityDef.Amount"/> 増える。</summary>
        DrawGauge,

        /// <summary>負けた次のターンに勝つと、ダメージ +<see cref="AbilityDef.Percent"/>%。</summary>
        Comeback,

        /// <summary>あいこの次のターンに勝つと、ダメージ +<see cref="AbilityDef.Percent"/>%（Amount が 1 ならクリティカル確定）。</summary>
        AfterDraw,

        /// <summary>1ターン目に勝つと、ダメージ +<see cref="AbilityDef.Percent"/>%。</summary>
        FirstStrike,

        /// <summary>HP が <see cref="AbilityDef.Amount"/>% 以下のとき、ダメージ +<see cref="AbilityDef.Percent"/>%。</summary>
        LowHpPower,

        /// <summary>連勝するたびにダメージ +<see cref="AbilityDef.Percent"/>%（最大 +<see cref="AbilityDef.Max"/>%）。</summary>
        Streak,

        /// <summary>クリティカル率 +<see cref="AbilityDef.Amount"/>。</summary>
        CriticalUp,

        /// <summary>勝つと HP を <see cref="AbilityDef.Amount"/> 回復し、さらに与えたダメージの <see cref="AbilityDef.Percent"/>% を回復する。</summary>
        WinHeal,

        /// <summary>負けたときに受けるダメージ −<see cref="AbilityDef.Percent"/>%。</summary>
        LoseGuard,

        /// <summary>バトル開始時、スペシャルゲージが <see cref="AbilityDef.Amount"/> 溜まった状態で始まる。</summary>
        StartGauge,

        /// <summary>1バトルに1回、倒れるはずのダメージを HP 1 で耐え、最大 HP の <see cref="AbilityDef.Percent"/>% まで回復する。</summary>
        LastStand,

        /// <summary>
        /// バトルの最初に、ほかのチャームの中からランダムに <see cref="AbilityDef.Amount"/> 個（効果の種類はかぶらない）が上乗せで発動する。
        /// 2026-12-19 本人決定：決勝の井上のチャーム。選ぶのは <see cref="RandomCharms"/>。
        /// </summary>
        RandomCharms,
    }

    /// <summary>
    /// 特殊能力1件の固定データ。abilities.json の1要素に対応する。
    /// コストを払って、デッキに1つだけ装備できる。
    /// </summary>
    public sealed class AbilityDef
    {
        public string Id { get; set; }

        public string Name { get; set; }

        /// <summary>画面に出す説明文。</summary>
        public string Description { get; set; }

        /// <summary>装備に使うコスト（ウェポンと同じコスト上限から払う）。</summary>
        public int Cost { get; set; }

        public AbilityTrigger Trigger { get; set; }

        public int Amount { get; set; }

        public int Percent { get; set; }

        public int Max { get; set; }

        /// <summary>
        /// 付けていると、スペシャルアーツをこの数だけ多くセットできる（2026-12-07。ふつうは1つだけ）。
        /// どの効果（<see cref="Trigger"/>）のチャームにも付けられる。abilities.json の "extraSpecialSlots"。
        /// </summary>
        public int ExtraSpecialSlots { get; set; }

        /// <summary>
        /// スペシャルを使ったあと1バトルに1回だけ、スペシャルゲージがこの量までたまる（"refillAfterSpecial"。2026-12-11、るいのチャーム「アンコール」）。
        /// 0 なら何もしない。どの効果（<see cref="Trigger"/>）のチャームにも付けられる。
        /// </summary>
        public int RefillAfterSpecial { get; set; }

        /// <summary>入手条件。ウェポンと同じ形（initial / levelUp / event / none）。</summary>
        public WeaponObtain Obtain { get; set; } = new WeaponObtain();

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}

namespace JeanKenChan.Core.Events
{
    /// <summary>
    /// イベントが起きるタイミング。1日の流れは「行動の前 → 行動 → 行動の後」。
    /// </summary>
    public enum EventTiming
    {
        /// <summary>行動の中（エリア・行き先を選んだとき）。標準。</summary>
        Visit = 0,

        /// <summary>その日の行動の前（朝）。行き先を選ぶ前に起きる。</summary>
        BeforeAction = 1,

        /// <summary>その日の行動の後（夜）。行動を終えたあとに起きる。</summary>
        AfterAction = 2,

        /// <summary>
        /// デートの中（2026-12-06）。<see cref="EventDef.Heroine"/> の子とのデートで起きる。
        /// <see cref="EventDef.Place"/> が無ければ誘ったとき（電話）、あればその行き先で。
        /// </summary>
        Date = 3,
    }
}

using System.Collections.Generic;

namespace JeanKenChan.Core.Dialogue
{
    /// <summary>
    /// 時間の経過の枠（"timePass"）で、ちびすずがロゴにからむ動きの名前（2026-12-11）。
    /// 絵は Art/Characters/suzu/suzu_〇〇1.png・2.png。ロゴは Art/UI/logo_janbre.png（二段）。
    /// </summary>
    public static class TimePassMotions
    {
        /// <summary>ロゴの左にすわって、あくび（suzu_yawn）。</summary>
        public const string Yawn = "yawn";

        /// <summary>走ってきてロゴにぶつかり、あお向けに転ぶ（suzu_run → suzu_crash。目が×）。</summary>
        public const string Crash = "crash";

        /// <summary>縄をくわえてロゴを引っぱる（suzu_pull。絵の縄の先をロゴの「！」のうしろに差しこむ）。</summary>
        public const string Pull = "pull";

        /// <summary>ロゴの横にすわって、ふり返りながらしっぽをふる（suzu_tail）。</summary>
        public const string Tail = "tail";

        /// <summary>ロゴの端の字をかじる（suzu_bite。ロゴの左はしの「ジ」に前足をかけて、ロゴより奥から）。</summary>
        public const string Bite = "bite";

        public static readonly IReadOnlyList<string> All = new[] { Yawn, Crash, Pull, Tail, Bite };
    }
}

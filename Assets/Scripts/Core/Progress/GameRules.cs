using System;
using System.Collections.Generic;
using System.Linq;

namespace JeanKenChan.Core.Progress
{
    /// <summary>
    /// 日程など、ゲーム全体の固定ルール。数値は仕様書の想定値。
    /// バランス調整で動かすことを前提に、コード内に定数を散らさずここに集める。
    /// </summary>
    public sealed class GameRules
    {
        public static readonly GameRules Default = new GameRules();

        /// <summary>夏休みの日数。</summary>
        public int TotalDays { get; set; } = 60;

        /// <summary>RSPトーナメント決勝の日。</summary>
        public int FinalsDay { get; set; } = 60;

        /// <summary>裏ボス（宇宙人襲来）の発生日。</summary>
        public int AlienDay { get; set; } = 59;

        /// <summary>本戦（RSP トーナメント）の1回戦の日。この日から、日常の曲が勢いのある曲になる（events.json の ev_tournament_round1 と同じ日）。</summary>
        public int TournamentStartDay { get; set; } = 46;

        /// <summary>決勝前の「夏の終わり」の日数。この日数ぶん前から、日常の曲が夏の終わりの曲になる。</summary>
        public int SummerEndDays { get; set; } = 3;

        /// <summary>1日あたりの行動回数。標準は1回。2にすると昼・夜の2行動になる（それ以外の値は1として扱う）。</summary>
        public int SlotsPerDay { get; set; } = 1;

        /// <summary>1日目の月。夏休みは 8/1 から始まる。</summary>
        public int StartMonth { get; set; } = 8;

        /// <summary>
        /// 1日目の曜日（0=月 … 6=日）。木曜（3）。
        /// 2026-12-05 に決めた：宇宙人の日の59日目が土曜、決勝の60日目が日曜になる
        /// （峠が光るのは土曜の夜で、駅前ジャンブレカップは毎週日曜の 4・11・…・53日目、最後の日曜が決勝）。
        /// </summary>
        public int StartWeekday { get; set; } = 3;

        /// <summary>1日目の日にち。</summary>
        public int StartDayOfMonth { get; set; } = 1;

        /// <summary>
        /// 体力の上限（2026-12-08）。HP とは別。はじめは満タン。ジムで過ごすのに体力を払う（行き先の staminaCost）。
        /// 0 より下には減らない。0 でも何も起きない（ジムで過ごせないだけ）。
        /// </summary>
        public int StaminaMax { get; set; } = 100;

        /// <summary>「休む」で戻る体力（1日の行動を使う）。夜に寝るだけでは戻らない。</summary>
        public int RestStamina { get; set; } = 50;

        /// <summary>
        /// デートの小さいイベント（"type": "dateSub"）が1週間に出る数（2026-12-13・本人）。
        /// 出せなかった週の分は次の週へくりこす。その子とのデートで出せる話が1つも無かった週は数えない。
        /// </summary>
        public int DateSubPerWeek { get; set; } = 4;

        /// <summary>好感度の上限。メーターの満タン。</summary>
        public int AffectionMax { get; set; } = 100;

        /// <summary>
        /// 攻略対象（彼女になれる子）。好感度のメーターが開くのは、この子たちだけ（2026-12-07・本人。しゃるなどは出さない）。
        /// 並びは好感度画面の並び（characters.json の順）とは関係ない。
        /// </summary>
        public IReadOnlyList<string> HeroineIds { get; set; } = new[] { "mea", "run", "ribbon", "inoue", "nana" };

        /// <summary>攻略対象か。</summary>
        public bool IsHeroine(string id)
        {
            return id != null && HeroineIds.Contains(id, StringComparer.Ordinal);
        }

        /// <summary>総行動回数。</summary>
        public int TotalActions => TotalDays * SlotsPerDay;
    }
}

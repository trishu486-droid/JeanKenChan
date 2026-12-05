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

        /// <summary>決勝前の「夏の終わり」の日数。この日数ぶん前から、日常の曲が夏の終わりの曲になる。</summary>
        public int SummerEndDays { get; set; } = 3;

        /// <summary>1日あたりの行動回数。標準は1回。2にすると昼・夜の2行動になる（それ以外の値は1として扱う）。</summary>
        public int SlotsPerDay { get; set; } = 1;

        /// <summary>1日目の月。夏休みは 8/1 から始まる。</summary>
        public int StartMonth { get; set; } = 8;

        /// <summary>
        /// 1日目の曜日（0=月 … 6=日）。今は月曜。
        /// 2026-12-05 に「1日目を木曜（3）にする」と決めた（宇宙人の日の59日目が土曜、決勝の60日目が日曜になる。
        /// 峠が光るのは土曜の夜で、駅前ジャンブレカップは毎週日曜、最後の日曜が決勝）。
        /// events.json の大会の日付（ev_street_cup_* の dayMin / dayMax）をスマホ側で直すのと同時に、ここを 3 にする。
        /// </summary>
        public int StartWeekday { get; set; } = 0;

        /// <summary>1日目の日にち。</summary>
        public int StartDayOfMonth { get; set; } = 1;

        /// <summary>好感度の上限。メーターの満タン。</summary>
        public int AffectionMax { get; set; } = 100;

        /// <summary>総行動回数。</summary>
        public int TotalActions => TotalDays * SlotsPerDay;
    }
}

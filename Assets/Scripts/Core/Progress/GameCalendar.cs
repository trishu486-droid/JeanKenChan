using System;

namespace JeanKenChan.Core.Progress
{
    /// <summary>
    /// 日付の進行を管理する。1日目から始まり、最終日の行動を終えると終わる。
    /// 1日の行動回数は <see cref="GameRules.SlotsPerDay"/>（標準は1回。2にすると昼・夜の2行動になる）。
    /// </summary>
    public sealed class GameCalendar
    {
        private readonly GameRules _rules;

        public GameCalendar(GameRules rules = null, int day = 1, TimeSlot slot = TimeSlot.Day)
        {
            _rules = rules ?? GameRules.Default;
            if (day < 1 || day > _rules.TotalDays)
            {
                throw new ArgumentOutOfRangeException(nameof(day), day, "日付が期間外です。");
            }

            Day = day;
            Slot = SlotsPerDay == 1 ? TimeSlot.Day : slot;
        }

        /// <summary>1 始まりの日付。</summary>
        public int Day { get; private set; }

        public TimeSlot Slot { get; private set; }

        public GameRules Rules => _rules;

        /// <summary>残り行動回数（今いる枠を含む）。終了後は 0。</summary>
        public int RemainingActions => IsFinished
            ? 0
            : (_rules.TotalDays - Day) * SlotsPerDay + (SlotsPerDay - (int)Slot);

        /// <summary>最終日の最後の行動まで終わっていて、これ以上進めないか。</summary>
        public bool IsFinished => _finished;

        /// <summary>最終日か。</summary>
        public bool IsLastDay => Day >= _rules.TotalDays;

        private bool _finished;

        private int SlotsPerDay => _rules.SlotsPerDay >= 2 ? 2 : 1;

        /// <summary>曜日。0=月 … 6=日。1日目の曜日は <see cref="GameRules.StartWeekday"/>。</summary>
        public int Weekday => (Day - 1 + _rules.StartWeekday % 7 + 7) % 7;

        /// <summary>何週目か。0 から（1〜7日目が 0）。デートの小さいイベントの数え方に使う。</summary>
        public int Week => (Day - 1) / 7;

        /// <summary>曜日の1文字（月〜日）。</summary>
        public string WeekdayLabel => "月火水木金土日".Substring(Weekday, 1);

        /// <summary>カレンダー上の月（1日目＝<see cref="GameRules.StartMonth"/> 月）。</summary>
        public int Month => Date.Month;

        /// <summary>カレンダー上の日にち。</summary>
        public int DayOfMonth => Date.Day;

        /// <summary>画面に出す日付。「8/14（日）」の形。</summary>
        public string DateLabel => Month + "/" + DayOfMonth + "（" + WeekdayLabel + "）";

        /// <summary>今日のあとに残っている日数（最終日は 0）。</summary>
        public int DaysLeft => _rules.TotalDays - Day;

        // 閏年の無い年で数える（2月をまたぐ夏休みは無いので、年は表示にも曜日にも使わない）
        private DateTime Date => new DateTime(2001, _rules.StartMonth, _rules.StartDayOfMonth).AddDays(Day - 1);

        /// <summary>日曜か（駅前ジャンブレカップの日）。</summary>
        public bool IsSunday => Weekday == 6;

        /// <summary>RSPトーナメント決勝の日か。</summary>
        public bool IsFinalsDay => Day == _rules.FinalsDay;

        /// <summary>裏ボス（宇宙人）が発生しうる日か。</summary>
        public bool IsAlienDay => Day == _rules.AlienDay;

        /// <summary>
        /// 1行動分進める。1日1行動なら翌日へ。昼夜の2行動なら昼→夜、夜→翌日の昼。
        /// 最終日の最後の行動を消費すると <see cref="IsFinished"/> が立つ。
        /// </summary>
        /// <returns>まだ行動できる枠が残っていれば true。</returns>
        public bool Advance()
        {
            if (IsFinished)
            {
                return false;
            }

            if (SlotsPerDay == 2 && Slot == TimeSlot.Day)
            {
                Slot = TimeSlot.Night;
                return true;
            }

            if (Day >= _rules.TotalDays)
            {
                _finished = true;
                return false;
            }

            Day++;
            Slot = TimeSlot.Day;
            return true;
        }

        public override string ToString()
        {
            var date = Day + "日目（" + WeekdayLabel + "）";
            return SlotsPerDay == 1 ? date : date + " " + (Slot == TimeSlot.Day ? "昼" : "夜");
        }
    }
}

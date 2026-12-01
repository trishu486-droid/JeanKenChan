using System;

namespace JeanKenChan.Core.Progress
{
    /// <summary>
    /// 日付と昼夜の進行を管理する。1日目の昼から始まり、最終日の夜で終わる。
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
            Slot = slot;
        }

        /// <summary>1 始まりの日付。</summary>
        public int Day { get; private set; }

        public TimeSlot Slot { get; private set; }

        public GameRules Rules => _rules;

        /// <summary>残り行動回数（今いる枠を含む）。終了後は 0。</summary>
        public int RemainingActions => IsFinished
            ? 0
            : (_rules.TotalDays - Day) * _rules.SlotsPerDay + (Slot == TimeSlot.Day ? 2 : 1);

        /// <summary>最終日の夜まで来ていて、これ以上進めないか。</summary>
        public bool IsFinished => Day >= _rules.TotalDays && Slot == TimeSlot.Night && _finishedNightConsumed;

        private bool _finishedNightConsumed;

        /// <summary>じゃけチャン決勝の日か。</summary>
        public bool IsFinalsDay => Day == _rules.FinalsDay;

        /// <summary>裏ボス（宇宙人）が発生しうる日か。</summary>
        public bool IsAlienDay => Day == _rules.AlienDay;

        /// <summary>
        /// 1行動分進める。昼→夜、夜→翌日の昼。最終日の夜を消費すると <see cref="IsFinished"/> が立つ。
        /// </summary>
        /// <returns>まだ行動できる枠が残っていれば true。</returns>
        public bool Advance()
        {
            if (IsFinished)
            {
                return false;
            }

            if (Slot == TimeSlot.Day)
            {
                Slot = TimeSlot.Night;
                return true;
            }

            if (Day >= _rules.TotalDays)
            {
                _finishedNightConsumed = true;
                return false;
            }

            Day++;
            Slot = TimeSlot.Day;
            return true;
        }

        public override string ToString()
        {
            return Day + "日目 " + (Slot == TimeSlot.Day ? "昼" : "夜");
        }
    }
}

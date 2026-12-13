using System;
using System.Collections.Generic;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Events
{
    /// <summary>
    /// ぶらつき先と進行状況から、発生するイベントを選ぶ。
    /// 同じ条件が重なったときは優先度の高い順、同値ならID順で決まる（＝結果が再現できる）。
    /// 優先度が同じで、どちらも byAffection なら、その子の好感度が高いほうが先。
    /// </summary>
    public sealed class EventSelector
    {
        private readonly IReadOnlyList<EventDef> _events;

        public EventSelector(IReadOnlyList<EventDef> events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        /// <summary>行動の中（その場所で）条件を満たすイベントを優先度順に返す。</summary>
        public List<EventDef> Candidates(string place, GameProgress progress)
        {
            return Candidates(EventTiming.Visit, place, progress);
        }

        /// <summary>行動の前・後に起きるイベント1件。該当なしなら null。</summary>
        public EventDef Select(EventTiming timing, GameProgress progress)
        {
            var candidates = Candidates(timing, null, progress);
            return candidates.Count > 0 ? candidates[0] : null;
        }

        private List<EventDef> Candidates(EventTiming timing, string place, GameProgress progress)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var matched = new List<EventDef>();
            foreach (var def in _events)
            {
                if (def != null && def.Timing == timing && Matches(def, place, progress))
                {
                    matched.Add(def);
                }
            }

            matched.Sort((a, b) => Compare(a, b, progress));
            return matched;
        }

        /// <summary>最優先のイベント1件。該当なしなら null。</summary>
        public EventDef Select(string place, GameProgress progress)
        {
            var candidates = Candidates(place, progress);
            return candidates.Count > 0 ? candidates[0] : null;
        }

        /// <summary>
        /// デートで起きるイベント1件（<see cref="EventTiming.Date"/>）。該当なしなら null。
        /// place が null なら誘ったとき（電話）のイベント、あればその行き先のイベントだけを見る。
        /// </summary>
        public EventDef SelectDate(string heroine, string place, GameProgress progress)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var matched = new List<EventDef>();
            foreach (var def in _events)
            {
                if (def != null && def.Timing == EventTiming.Date && !def.IsDateSub && def.Heroine == heroine && def.Place == place &&
                    Matches(def, place, progress))
                {
                    matched.Add(def);
                }
            }

            matched.Sort((a, b) => Compare(a, b, progress));
            return matched.Count > 0 ? matched[0] : null;
        }

        /// <summary>
        /// その子とその行き先で、今出せるデートの小さいイベント（<see cref="EventDef.IsDateSub"/>）。
        /// 場所の決まっていないもの（place なし）は、どの行き先でも出せる。並びは events.json の順。
        /// </summary>
        public List<EventDef> DateSubCandidates(string heroine, string place, GameProgress progress)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var matched = new List<EventDef>();
            foreach (var def in _events)
            {
                if (def != null && def.IsDateSub && def.Timing == EventTiming.Date && def.Heroine == heroine &&
                    Matches(def, place, progress))
                {
                    matched.Add(def);
                }
            }

            return matched;
        }

        public bool Matches(EventDef def, string place, GameProgress progress)
        {
            if (def == null)
            {
                return false;
            }

            if (!def.Repeatable && progress.FiredEventIds.Contains(def.Id))
            {
                return false;
            }

            if (def.Place != null && def.Place != place)
            {
                return false;
            }

            var calendar = progress.Calendar;
            if (def.TimeSlot.HasValue && def.TimeSlot.Value != calendar.Slot)
            {
                return false;
            }

            if (calendar.Day < def.DayMin || calendar.Day > def.DayMax)
            {
                return false;
            }

            if (def.EveryDays > 1 && (calendar.Day - def.DayMin) % def.EveryDays != 0)
            {
                return false;
            }

            if (def.Weekdays != null && def.Weekdays.Count > 0)
            {
                var matchesWeekday = false;
                foreach (var weekday in def.Weekdays)
                {
                    matchesWeekday |= weekday == calendar.Weekday;
                }

                if (!matchesWeekday)
                {
                    return false;
                }
            }

            var conditions = def.Conditions;
            if (conditions != null)
            {
                if (conditions.FlagsRequired != null)
                {
                    foreach (var flag in conditions.FlagsRequired)
                    {
                        if (!progress.Flags.Contains(flag))
                        {
                            return false;
                        }
                    }
                }

                if (conditions.FlagsForbidden != null)
                {
                    foreach (var flag in conditions.FlagsForbidden)
                    {
                        if (progress.Flags.Contains(flag))
                        {
                            return false;
                        }
                    }
                }

                if (conditions.AffectionMin.HasValue)
                {
                    if (string.IsNullOrEmpty(def.Heroine))
                    {
                        // 対象ヒロインが無いのに好感度条件が付いているのはデータ不備。発生させない。
                        return false;
                    }

                    if (progress.AffectionOf(def.Heroine) < conditions.AffectionMin.Value)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static int Compare(EventDef a, EventDef b, GameProgress progress)
        {
            var byPriority = b.Priority.CompareTo(a.Priority);
            if (byPriority != 0)
            {
                return byPriority;
            }

            if (a.ByAffection && b.ByAffection)
            {
                var byAffection = progress.AffectionOf(b.Heroine).CompareTo(progress.AffectionOf(a.Heroine));
                if (byAffection != 0)
                {
                    return byAffection;
                }
            }

            return string.CompareOrdinal(a.Id, b.Id);
        }
    }
}

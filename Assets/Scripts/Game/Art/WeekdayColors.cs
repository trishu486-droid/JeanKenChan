using JeanKenChan.Core.Progress;
using UnityEngine;

namespace JeanKenChan.Game.Art
{
    /// <summary>
    /// 曜日の色（2026-12-07・本人）。平日は墨色、土曜は青、日曜は赤（カレンダーと同じ色分け）。
    /// 日常画面の曜日の札、会話画面の左上の日付の曜日の字、タイトルのめくりカレンダーの日付と曜日の字に使う。
    /// </summary>
    public static class WeekdayColors
    {
        private const string Labels = "月火水木金土日";

        /// <summary>平日の札の色（墨）。</summary>
        public static readonly Color Weekday = new Color32(21, 20, 27, 255);

        /// <summary>土曜の色（パーの青と同じ）。</summary>
        public static readonly Color Saturday = new Color32(47, 155, 255, 255);

        /// <summary>日曜の色（画面の赤と同じ）。</summary>
        public static readonly Color Sunday = new Color32(255, 77, 94, 255);

        /// <summary>曜日の字（"月" など）から、札の色を返す。</summary>
        public static Color Badge(string weekdayLabel)
        {
            switch (Labels.IndexOf(weekdayLabel ?? string.Empty, System.StringComparison.Ordinal))
            {
                case 5:
                    return Saturday;
                case 6:
                    return Sunday;
                default:
                    return Weekday;
            }
        }

        /// <summary>
        /// 会話画面の左上の日付（「8/3（土）」）。土日は曜日の字だけ色を付ける（リッチテキスト）。
        /// 平日は字の色を変えない（暗い地の上なので、墨色にすると読めなくなる）。
        /// </summary>
        public static string HudLabel(GameCalendar calendar)
        {
            var weekday = calendar.WeekdayLabel;
            var date = calendar.Month + "/" + calendar.DayOfMonth;
            var index = Labels.IndexOf(weekday, System.StringComparison.Ordinal);
            if (index < 5)
            {
                return calendar.DateLabel;
            }

            var hex = ColorUtility.ToHtmlStringRGB(index == 5 ? Saturday : Sunday);
            return date + "（<color=#" + hex + ">" + weekday + "</color>）";
        }
    }
}

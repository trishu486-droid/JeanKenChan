namespace JeanKenChan.Core.Progress
{
    /// <summary>
    /// 曲（BGM）の id と、どの場面でどの曲を流すかの決まり。
    /// id は Assets/Audio/Music/&lt;id&gt;.mp3 のファイル名（プロンプト集の曲の id）。
    /// 曲がまだ無い id を流そうとしたときは、今の曲がそのまま流れ続ける（Unity 側の MusicPlayer）。
    /// </summary>
    public static class MusicIds
    {
        public const string Title = "title";
        public const string Menu = "menu";
        public const string NameEntry = "name_entry";
        public const string DailyMorning = "daily_morning";
        public const string DailyNight = "daily_night";
        public const string SummerEnd = "summer_end";

        /// <summary>バトルの曲（2026-12-06）。イベントの "battleMusic" で選ぶ。省くと野良試合の曲。</summary>
        public const string BattleNormal = "battle_normal";
        public const string BattleCup = "battle_cup";
        public const string BattleFinals = "battle_finals";
        public const string BattleInoue = "battle_inoue";
        public const string BattleAlien = "battle_alien";

        /// <summary>
        /// 1日の始まり（部屋で行き先を選ぶ）の曲。
        /// 決勝の <see cref="GameRules.SummerEndDays"/> 日前からは夏の終わりの曲にする。
        /// 決勝の日も日常の曲は夏の終わりのまま（決勝の日の曲はバトルの曲が受け持つ）。
        /// </summary>
        public static string Morning(GameCalendar calendar)
        {
            var rules = calendar.Rules;
            return calendar.Day >= rules.FinalsDay - rules.SummerEndDays ? SummerEnd : DailyMorning;
        }

        /// <summary>
        /// バトルの曲。イベントに "battleMusic" があればそれ、無ければ野良試合の曲。
        /// 曲のファイルがまだ無いあいだは、Unity の MusicPlayer が今の曲を流し続ける。
        /// </summary>
        public static string Battle(Events.EventDef battleEvent)
        {
            return battleEvent?.BattleMusic ?? BattleNormal;
        }

        /// <summary>1日の終わり（夜のふりかえり）の曲。</summary>
        public static string Night(GameCalendar calendar) => DailyNight;
    }
}

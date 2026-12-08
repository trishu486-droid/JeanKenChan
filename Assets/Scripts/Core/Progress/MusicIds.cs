using System;
using System.Collections.Generic;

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

        /// <summary>本戦（RSP トーナメント）が始まってからの、勢いのある日常の曲（2026-12-08）。</summary>
        public const string DailyTournament = "daily_tournament";

        /// <summary>
        /// 会話の途中で流す曲（2026-12-08）。会話のノードの "music" に書く。会話が終わったら、その日の曲に戻る。
        /// <see cref="Date"/> はふつうのデートの汎用の曲（話の転換点のデートには使わない）。河原など落ち着いた場所。
        /// <see cref="DateLively"/> はにぎやかな場所（デンキ街・ゲーセン・駅前など）のデートの曲。
        /// </summary>
        public const string Date = "date";
        public const string DateLively = "date_lively";
        public const string TalkSad = "talk_sad";
        public const string TalkComedy = "talk_comedy";
        public const string Mystery = "mystery";
        public const string Romance = "romance";
        public const string GameOver = "game_over";
        public const string Ending = "ending";

        /// <summary>会話のノードの "music" に書くと、会話の途中でその日の曲（朝・夜）に戻す。</summary>
        public const string DayMusic = "day";

        /// <summary>会話のノードの "music" に書ける曲の id（<see cref="DayMusic"/> は含まない）。</summary>
        public static readonly IReadOnlyList<string> Dialogue = new[] { Date, DateLively, TalkSad, TalkComedy, Mystery, Romance, GameOver, Ending };

        /// <summary>曲の id すべて。どれも Assets/Audio/Music/&lt;id&gt;.mp3 がある（テストで確かめる）。</summary>
        public static readonly IReadOnlyList<string> All = new[]
        {
            Title, Menu, NameEntry, DailyMorning, DailyTournament, DailyNight, SummerEnd,
            Date, DateLively, TalkSad, TalkComedy, Mystery, Romance, GameOver, Ending,
            BattleNormal, BattleCup, BattleFinals, BattleInoue, BattleAlien,
        };

        /// <summary>会話の "music" に書ける値か（<see cref="Dialogue"/> の id か <see cref="DayMusic"/>）。</summary>
        public static bool IsDialogueMusic(string id) =>
            id == DayMusic || (id != null && Array.IndexOf((string[])Dialogue, id) >= 0);

        /// <summary>バトルの曲（2026-12-06）。イベントの "battleMusic" で選ぶ。省くと野良試合の曲。</summary>
        public const string BattleNormal = "battle_normal";
        public const string BattleCup = "battle_cup";
        public const string BattleFinals = "battle_finals";
        public const string BattleInoue = "battle_inoue";
        public const string BattleAlien = "battle_alien";

        /// <summary>
        /// 1日の始まり（部屋で行き先を選ぶ）の曲。
        /// 本戦の1回戦の日（<see cref="GameRules.TournamentStartDay"/>）からは勢いのある曲、
        /// 決勝の <see cref="GameRules.SummerEndDays"/> 日前からは夏の終わりの曲にする。
        /// 決勝の日も日常の曲は夏の終わりのまま（決勝の日の曲はバトルの曲が受け持つ）。
        /// </summary>
        public static string Morning(GameCalendar calendar)
        {
            var rules = calendar.Rules;
            if (calendar.Day >= rules.FinalsDay - rules.SummerEndDays)
            {
                return SummerEnd;
            }

            return calendar.Day >= rules.TournamentStartDay ? DailyTournament : DailyMorning;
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

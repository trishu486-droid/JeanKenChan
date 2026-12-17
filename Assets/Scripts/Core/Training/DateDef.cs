using System;
using System.Collections.Generic;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Training
{
    /// <summary>
    /// デートの行き先1つ。dates.json の "spots" の1要素。
    /// 普段のお出かけで行けない場所（<see cref="PlaceDef.DateOnly"/> や、まだ解放されていない場所）も書ける。
    /// 行き先の解放条件は見ず、ここに書いた条件だけで選べるかが決まる。
    /// </summary>
    public sealed class DateSpot
    {
        public string Place { get; set; }

        /// <summary>
        /// イベントが起きなかったとき（汎用のデート）に流す会話。null なら会話は無く、
        /// 画面は「〇〇と△△で楽しくデートした」のような決まった一言で済ませる。
        /// </summary>
        public string DialogueId { get; set; }

        /// <summary>汎用のデートで上がる好感度。</summary>
        public int Affection { get; set; }

        /// <summary>汎用のデートでもらう経験値の合計。グー・チョキ・パーへの分け方は毎回ランダム。</summary>
        public int Exp { get; set; }

        /// <summary>汎用のデートで戻る体力（2026-12-08。既定 10）。</summary>
        public int Stamina { get; set; }

        /// <summary>この行き先を選ぶのに必要なフラグ（すべて）。</summary>
        public IReadOnlyList<string> RequiredFlags { get; set; } = Array.Empty<string>();

        /// <summary>1つでも立っていたら選べない（2026-12-17。海のように1回だけ行ける行き先は、行ったら立つフラグを書く）。</summary>
        public IReadOnlyList<string> ForbiddenFlags { get; set; } = Array.Empty<string>();

        /// <summary>この行き先を選ぶのに要る、相手の子の好感度（2026-12-17。海は60）。0 なら見ない。</summary>
        public int AffectionMin { get; set; }

        public int DayMin { get; set; } = 1;

        public int DayMax { get; set; } = int.MaxValue;

        /// <summary>今この行き先を選べるか。<paramref name="heroineId"/> は好感度を見る相手の子。</summary>
        public bool IsAvailable(GameProgress progress, string heroineId = null)
        {
            var day = progress.Calendar.Day;
            if (day < DayMin || day > DayMax || !DateFlags.HasAll(progress, RequiredFlags) || DateFlags.HasAny(progress, ForbiddenFlags))
            {
                return false;
            }

            return AffectionMin <= 0 || progress.AffectionOf(heroineId) >= AffectionMin;
        }
    }

    /// <summary>
    /// 1人の子とのデート。dates.json の1要素（2026-12-06）。
    ///
    /// 流れはお出かけと同じ（1日の行動を使う）:
    ///   1. 日常画面の「LIME」で子を選んで、電話をかける（<see cref="CallDialogueId"/>）
    ///      その子の「誘ったとき」のイベント（events.json の timing "date"、place なし）があれば、ここで起きて行動が終わる
    ///      （断られる・忙しいと言われる、など）
    ///   2. 電話のまま、行き先を選ぶ（<see cref="Spots"/>。選択肢）。選んだら <see cref="CallEndDialogueId"/> を流して電話を切る
    ///   3. 行き先で、その子とその場所のイベント（timing "date"、place あり）があれば起きる。
    ///      無ければ汎用のデート（好感度と経験値）
    /// </summary>
    public sealed class DateDef
    {
        /// <summary>相手の子のキャラID。1人に1つ。</summary>
        public string Heroine { get; set; }

        /// <summary>誘えるのに必要なフラグ（LIME を交換した、など）。</summary>
        public IReadOnlyList<string> RequiredFlags { get; set; } = Array.Empty<string>();

        /// <summary>1つでも立っていたら誘えない（BAD のあと、など）。</summary>
        public IReadOnlyList<string> ForbiddenFlags { get; set; } = Array.Empty<string>();

        /// <summary>
        /// 誘う電話の会話（イベントが起きなかったとき）。最初のノードに "call": "その子" を書く。
        /// ゲームは、かける電話として流す。null なら電話の会話は無しで行き先選びへ。
        /// </summary>
        public string CallDialogueId { get; set; }

        /// <summary>
        /// 行き先を選んだあと、電話を切る前に流す会話（2026-12-15。本人「電話しながら行き先を決めて、決まったら切る」）。
        /// 相手のひと言（「わかった。あとで。」など）。電話はこの会話が終わってから切る。null なら行き先を選んだらすぐ切る。
        /// </summary>
        public string CallEndDialogueId { get; set; }

        public IReadOnlyList<DateSpot> Spots { get; set; } = Array.Empty<DateSpot>();

        public bool IsAvailable(GameProgress progress)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            if (!DateFlags.HasAll(progress, RequiredFlags))
            {
                return false;
            }

            return !DateFlags.HasAny(progress, ForbiddenFlags);
        }

        public DateSpot Spot(string placeId)
        {
            foreach (var spot in Spots)
            {
                if (spot.Place == placeId)
                {
                    return spot;
                }
            }

            return null;
        }
    }

    internal static class DateFlags
    {
        public static bool HasAll(GameProgress progress, IReadOnlyList<string> flags)
        {
            if (flags == null)
            {
                return true;
            }

            foreach (var flag in flags)
            {
                if (!progress.Flags.Contains(flag))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool HasAny(GameProgress progress, IReadOnlyList<string> flags)
        {
            if (flags == null)
            {
                return false;
            }

            foreach (var flag in flags)
            {
                if (progress.Flags.Contains(flag))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

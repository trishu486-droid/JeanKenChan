using System;
using System.Collections.Generic;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// バトル中に相手が言うひとことの場面（enemies.json の "barks" のキー）。
    /// 勝ち負けは相手から見たものではなく、そのターンに何が起きたか。
    /// </summary>
    public enum BarkSituation
    {
        /// <summary>はじめ（名乗り）。"start"</summary>
        Start = 0,

        /// <summary>相手がじゃんけんに勝って、主人公に当てた。"hit"</summary>
        Hit = 1,

        /// <summary>主人公がじゃんけんに勝って、相手が当てられた。"hurt"</summary>
        Hurt = 2,

        /// <summary>あいこ。"draw"</summary>
        Draw = 3,

        /// <summary>相手がスペシャル（必殺）で当てた。"special"</summary>
        Special = 4,

        /// <summary>相手の HP が3分の1以下になった（1回だけ）。"pinch"</summary>
        Pinch = 5,

        /// <summary>決着で相手が勝った（主人公の負け）。"win"</summary>
        Win = 6,

        /// <summary>決着で相手が負けた（両者ダウンも）。"lose"</summary>
        Lose = 7,
    }

    /// <summary>ひとことを、どのくらい出すか。本人決定（2026-12-17）：Sometimes。</summary>
    public enum BarkFrequency
    {
        /// <summary>毎ターン出す。はじめ・必殺・ピンチ・決着は大事な場面として出す。</summary>
        EveryTurn = 0,

        /// <summary>大事な場面（はじめ・必殺・ピンチ・決着）だけ。</summary>
        KeyMoments = 1,

        /// <summary>勝ち・負け・あいこは2回に1回くらい。大事な場面は必ず。</summary>
        Sometimes = 2,
    }

    /// <summary>ひとこと1つ。</summary>
    public sealed class BarkLine
    {
        public string Text { get; set; }

        /// <summary>この行だけの表情。無ければ null（相手の決まりか、場面の決まりの表情）。</summary>
        public string Face { get; set; }
    }

    /// <summary>相手1人ぶんのひとこと（enemies.json の "barks" と "barkFaces"）。</summary>
    public sealed class EnemyBarks
    {
        public static readonly EnemyBarks Empty = new EnemyBarks();

        /// <summary>場面ごとのひとこと。書いていない場面は入っていない。</summary>
        public IReadOnlyDictionary<BarkSituation, IReadOnlyList<BarkLine>> Lines { get; set; } =
            new Dictionary<BarkSituation, IReadOnlyList<BarkLine>>();

        /// <summary>この相手の場面ごとの表情（"barkFaces"）。"all" はどの場面にも効く。</summary>
        public IReadOnlyDictionary<string, string> Faces { get; set; } = new Dictionary<string, string>();

        public bool IsEmpty => Lines.Count == 0;

        public IReadOnlyList<BarkLine> For(BarkSituation situation)
        {
            return Lines.TryGetValue(situation, out var lines) ? lines : Array.Empty<BarkLine>();
        }
    }

    /// <summary>画面に出すひとこと1つ。</summary>
    public sealed class BarkShow
    {
        public BarkSituation Situation { get; set; }

        public string Text { get; set; }

        /// <summary>顔の絵のキャラID（立ち絵の名前。例：yankee、street_kid）。</summary>
        public string CharacterId { get; set; }

        /// <summary>
        /// 使う表情の候補。前から順に、絵があるものを使う（最後は "normal"）。
        /// 画面は、立ち絵が1枚も無ければちびの絵で出す。
        /// </summary>
        public IReadOnlyList<string> FaceCandidates { get; set; }

        /// <summary>大事な場面（はじめ・必殺・ピンチ・決着）。画面は少し大きく、長めに出す。</summary>
        public bool IsKeyMoment => BattleBarks.IsKeyMoment(Situation);
    }

    /// <summary>ひとことの場面の名前と、場面ごとの決まりの表情。</summary>
    public static class BattleBarks
    {
        /// <summary>"barkFaces" で、どの場面にも効くキー。</summary>
        public const string AllFaces = "all";

        private static readonly Dictionary<string, BarkSituation> Names = new Dictionary<string, BarkSituation>
        {
            { "start", BarkSituation.Start },
            { "hit", BarkSituation.Hit },
            { "hurt", BarkSituation.Hurt },
            { "draw", BarkSituation.Draw },
            { "special", BarkSituation.Special },
            { "pinch", BarkSituation.Pinch },
            { "win", BarkSituation.Win },
            { "lose", BarkSituation.Lose },
        };

        // 場面の決まりの表情。前から順に、そのキャラに絵があるものを使う。
        // 立ち絵の作り直し（characters_v2）で表情をまとめて作るときは、この表情をそろえる
        private static readonly Dictionary<BarkSituation, string[]> DefaultFaces = new Dictionary<BarkSituation, string[]>
        {
            { BarkSituation.Start, new[] { "normal" } },
            { BarkSituation.Hit, new[] { "grin", "smirk", "smile", "normal" } },
            { BarkSituation.Hurt, new[] { "angry", "surprised", "sweat", "troubled", "normal" } },
            { BarkSituation.Draw, new[] { "serious", "normal" } },
            { BarkSituation.Special, new[] { "serious", "grin", "cold", "normal" } },
            { BarkSituation.Pinch, new[] { "sweat", "troubled", "angry", "sad", "normal" } },
            { BarkSituation.Win, new[] { "smile", "grin", "normal" } },
            { BarkSituation.Lose, new[] { "sad", "troubled", "surprised", "normal" } },
        };

        public static IEnumerable<string> SituationNames => Names.Keys;

        public static bool TryParse(string name, out BarkSituation situation)
        {
            return Names.TryGetValue(name ?? string.Empty, out situation);
        }

        public static string NameOf(BarkSituation situation)
        {
            foreach (var pair in Names)
            {
                if (pair.Value == situation)
                {
                    return pair.Key;
                }
            }

            return null;
        }

        public static bool IsKeyMoment(BarkSituation situation)
        {
            return situation != BarkSituation.Hit && situation != BarkSituation.Hurt && situation != BarkSituation.Draw;
        }

        /// <summary>表情の候補（行の表情 → 相手の場面の表情 → 相手の "all" → 場面の決まり → normal）。</summary>
        public static IReadOnlyList<string> FaceCandidates(BarkSituation situation, BarkLine line, EnemyBarks barks)
        {
            var list = new List<string>();
            void Add(string face)
            {
                if (!string.IsNullOrEmpty(face) && !list.Contains(face))
                {
                    list.Add(face);
                }
            }

            Add(line?.Face);
            if (barks != null)
            {
                if (barks.Faces.TryGetValue(NameOf(situation), out var face))
                {
                    Add(face);
                }

                if (barks.Faces.TryGetValue(AllFaces, out var all))
                {
                    Add(all);
                }
            }

            foreach (var face in DefaultFaces[situation])
            {
                Add(face);
            }

            Add("normal");
            return list;
        }

        /// <summary>顔の絵のキャラID。"barkCharacter" が無ければ相手のIDから「en_」を取ったもの。</summary>
        public static string CharacterIdOf(EnemyDef enemy)
        {
            if (enemy == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(enemy.BarkCharacterId))
            {
                return enemy.BarkCharacterId;
            }

            return enemy.Id != null && enemy.Id.StartsWith("en_", StringComparison.Ordinal) ? enemy.Id.Substring(3) : enemy.Id;
        }
    }
}

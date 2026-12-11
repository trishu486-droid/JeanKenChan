using System;
using System.Collections.Generic;
using JeanKenChan.Core.Events;

namespace JeanKenChan.Core.Minigame
{
    /// <summary>
    /// 落としてくっつけるミニゲーム（minigames.json。2026-12-11）。
    /// 同じちびが2つふれると、1つ大きいちびになる。いちばん大きいちびどうしは、くっつくと消えて点が入る。
    /// 落ちたり転がったりは画面（Unity の物理）で動かす。ここは決まりごとと点数とご褒美だけ。
    /// </summary>
    public sealed class MinigameDef
    {
        /// <summary>いちばん大きいちびを「一緒に来た子」にする印。</summary>
        public const string PartnerCharacter = "partner";

        /// <summary>ご褒美の好感度を「一緒に来た子」に入れる印。</summary>
        public const string PartnerHeroine = "partner";

        public string Id { get; set; }

        public string Name { get; set; }

        /// <summary>小さい順のちび。</summary>
        public IReadOnlyList<MinigamePiece> Pieces { get; set; } = Array.Empty<MinigamePiece>();

        /// <summary>落とせるのは、小さいほうからこの数まで。</summary>
        public int DropCount { get; set; }

        /// <summary>この線より上に、ちびが止まったら終わり（箱の高さに対する割合 0〜100）。</summary>
        public int LimitLine { get; set; }

        /// <summary>いちばん大きいちびが「一緒に来た子」でないとき（あきと来たときなど）の代わり。</summary>
        public string PartnerFallback { get; set; }

        /// <summary>点の低い順の、ランク。</summary>
        public IReadOnlyList<MinigameRank> Ranks { get; set; } = Array.Empty<MinigameRank>();

        /// <summary>そのちびを2つくっつけたら、何番のちびになるか。いちばん大きいちびなら -1（消える）。</summary>
        public int MergeOf(int index)
        {
            Check(index);
            return index + 1 < Pieces.Count ? index + 1 : -1;
        }

        /// <summary>そのちびを2つくっつけたときに入る点。</summary>
        public int ScoreOf(int index)
        {
            Check(index);
            return Pieces[index].Score;
        }

        /// <summary>そのちびの絵のキャラ。いちばん大きいちびは、一緒に来た子（ヒロインでなければ代わりのキャラ）。</summary>
        public string CharacterOf(int index, string partnerHeroine)
        {
            Check(index);
            var character = Pieces[index].Character;
            if (character != PartnerCharacter)
            {
                return character;
            }

            return string.IsNullOrEmpty(partnerHeroine) ? PartnerFallback : partnerHeroine;
        }

        /// <summary>その点で取れるランク。どのランクにも届かなければ null。</summary>
        public MinigameRank RankFor(int score)
        {
            MinigameRank best = null;
            foreach (var rank in Ranks)
            {
                if (score >= rank.MinScore && (best == null || rank.MinScore >= best.MinScore))
                {
                    best = rank;
                }
            }

            return best;
        }

        private void Check(int index)
        {
            if (index < 0 || index >= Pieces.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "ミニゲーム " + Id + " に、その番号のちびはありません。");
            }
        }
    }

    /// <summary>ちび1つ。</summary>
    public sealed class MinigamePiece
    {
        /// <summary>絵のキャラ（Art/Characters/〈id〉/〈id〉_chibi.png）。"partner" は一緒に来た子。</summary>
        public string Character { get; set; }

        /// <summary>大きさ（いちばん小さいちびを 100 とした直径）。</summary>
        public int Size { get; set; }

        /// <summary>このちびを2つくっつけたときに入る点。</summary>
        public int Score { get; set; }
    }

    /// <summary>点数のランク。ランクのフラグが立ち、ご褒美が入る。</summary>
    public sealed class MinigameRank
    {
        public string Id { get; set; }

        public int MinScore { get; set; }

        /// <summary>このランクを取ると立つフラグ（会話の分かれに使う）。ほかのランクのフラグは消える。</summary>
        public string Flag { get; set; }

        /// <summary>ご褒美。好感度の "partner" は一緒に来た子に入る。</summary>
        public EventEffects Effects { get; set; }
    }
}

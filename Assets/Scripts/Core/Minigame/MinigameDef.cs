using System;
using System.Collections.Generic;
using JeanKenChan.Core.Events;

namespace JeanKenChan.Core.Minigame
{
    /// <summary>
    /// 落としてくっつける、小さなミニゲーム（minigames.json。2026-12-11）。
    /// 同じちびが2つふれると、1つ大きいちびになる。どこまで大きいちびを作れたかで景品が決まる。
    /// 落ちたり転がったりは画面（Unity の物理）で動かす。ここは決まりごとと景品だけ。
    /// </summary>
    public sealed class MinigameDef
    {
        /// <summary>景品の好感度を「一緒に来た子」に入れる印。</summary>
        public const string PartnerHeroine = "partner";

        public string Id { get; set; }

        public string Name { get; set; }

        /// <summary>一度でも遊ぶと立つフラグ。立っていれば、メニューからいつでも遊べる（景品は無し）。</summary>
        public string PlayedFlag => "played_" + Id;

        /// <summary>小さい順のちび。</summary>
        public IReadOnlyList<MinigamePiece> Pieces { get; set; } = Array.Empty<MinigamePiece>();

        /// <summary>落とせるのは、小さいほうからこの数まで。</summary>
        public int DropCount { get; set; }

        /// <summary>この線より上に、ちびが止まったら終わり（箱の高さに対する割合 0〜100）。</summary>
        public int LimitLine { get; set; }

        /// <summary>作れたちびの低い順の、景品のランク。</summary>
        public IReadOnlyList<MinigameRank> Ranks { get; set; } = Array.Empty<MinigameRank>();

        /// <summary>そのちびを2つくっつけたら、何番のちびになるか。いちばん大きいちびなら -1（それ以上くっつかない）。</summary>
        public int MergeOf(int index)
        {
            Check(index);
            return index + 1 < Pieces.Count ? index + 1 : -1;
        }

        /// <summary>いちばん大きく作れたちびの番号（0 から）で取れるランク。どのランクにも届かなければ null。</summary>
        public MinigameRank RankFor(int reachedPiece)
        {
            MinigameRank best = null;
            foreach (var rank in Ranks)
            {
                if (reachedPiece >= rank.MinPiece && (best == null || rank.MinPiece >= best.MinPiece))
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
        /// <summary>絵のキャラ（Art/Characters/〈id〉/〈id〉_chibi.png）。</summary>
        public string Character { get; set; }

        /// <summary>大きさ（いちばん小さいちびを 100 とした直径）。</summary>
        public int Size { get; set; }
    }

    /// <summary>景品のランク。ランクのフラグが立ち、景品が入る。</summary>
    public sealed class MinigameRank
    {
        public string Id { get; set; }

        /// <summary>このランクに必要な、いちばん大きく作れたちびの番号（0 から）。</summary>
        public int MinPiece { get; set; }

        /// <summary>このランクを取ると立つフラグ（会話の分かれに使う）。ほかのランクのフラグは消える。</summary>
        public string Flag { get; set; }

        /// <summary>景品。好感度の "partner" は一緒に来た子に入る。</summary>
        public EventEffects Effects { get; set; }
    }
}

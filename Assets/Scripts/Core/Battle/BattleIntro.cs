using System;
using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// バトル前の紹介の札1枚（ひとりぶん）。2026-12-17 本人決定：いつも「ひとりずつ紹介」、エンターで飛ばせる。2026-12-19：実況の文はやめて、名前の上に短い二つ名。
    /// 画面は、操作する側 → 相手の順に1枚ずつ大きく出し、最後に2人並べて「VS」。
    /// </summary>
    public sealed class IntroCard
    {
        /// <summary>画面に出す名前（主人公は、決めた名前）。</summary>
        public string Name { get; set; }

        /// <summary>操作する側か（左に出す）。</summary>
        public bool IsOwnSide { get; set; }

        /// <summary>グー・チョキ・パーのレベル（ジャケッチの赤・黄・青の玉の横に出す）。</summary>
        public IReadOnlyDictionary<Hand, int> Levels { get; set; }

        /// <summary>得意な手（レベルがいちばん高い手）。いちばんが2つ以上なら null（「どの手も同じくらい」）。</summary>
        public Hand? BestHand { get; set; }

        /// <summary>スペシャルをセットした手。操作する側だけ。相手は空（画面は「？？？」）。</summary>
        public IReadOnlyList<Hand> SpecialHands { get; set; } = Array.Empty<Hand>();

        /// <summary>相手のスペシャルを伏せるか（画面は「？？？」）。</summary>
        public bool HidesSpecials { get; set; }

        /// <summary>セットしたチャームの名前。無ければ null。相手のチャームも出す（2026-12-19。今は決勝の井上だけが持つ）。</summary>
        public string CharmName { get; set; }

        /// <summary>
        /// チャームを読み込んだあと、続けて発動する上乗せのチャームの名前（決勝の井上。ふつうは空）。
        /// 2026-12-19 本人決定：ひとつずつ「きゅいん」と発動させて、圧倒的なチート感を出す。
        /// </summary>
        public IReadOnlyList<string> BonusCharmNames { get; set; } = Array.Empty<string>();

        /// <summary>名前の上に小さく出す二つ名（例：駅前の暴れん坊）。無ければ null（出さない）。</summary>
        public string Title { get; set; }
    }

    /// <summary>バトル前の紹介の札を作る。</summary>
    public static class BattleIntro
    {
        /// <summary>主人公の二つ名のキー（characters.json の player の "battleTitle"）。得意な手が無いときは "even"。</summary>
        public const string EvenKey = "even";

        /// <summary>主人公の札。</summary>
        public static IntroCard ForPlayer(Fighter fighter, string name, CharacterDef player, bool ownSide = true)
        {
            var card = Base(fighter, name, ownSide);
            var key = card.BestHand.HasValue ? HandId.ToId(card.BestHand.Value) : EvenKey;
            string title = null;
            player?.BattleTitles?.TryGetValue(key, out title);
            card.Title = title;
            return card;
        }

        /// <summary>相手（enemies.json の1人）の札。<paramref name="ownSide"/> は、そのキャラを操作するとき（playAs）。</summary>
        public static IntroCard ForEnemy(Fighter fighter, EnemyDef enemy, bool ownSide = false)
        {
            var card = Base(fighter, enemy?.Name ?? fighter?.Name, ownSide);
            card.Title = enemy?.Title;
            return card;
        }

        /// <summary>得意な手（いちばん高いレベルの手が1つだけのとき）。</summary>
        public static Hand? BestHand(IReadOnlyDictionary<Hand, int> levels)
        {
            if (levels == null || levels.Count == 0)
            {
                return null;
            }

            var top = levels.Values.Max();
            var best = levels.Where(pair => pair.Value == top).Select(pair => pair.Key).ToList();
            return best.Count == 1 ? best[0] : (Hand?)null;
        }

        private static IntroCard Base(Fighter fighter, string name, bool ownSide)
        {
            var levels = new Dictionary<Hand, int>();
            foreach (var hand in new[] { Hand.Gu, Hand.Choki, Hand.Pa })
            {
                levels[hand] = fighter?.Stats != null ? fighter.Stats[hand].Level : 0;
            }

            var card = new IntroCard
            {
                Name = name,
                IsOwnSide = ownSide,
                Levels = levels,
                BestHand = BestHand(levels),
                HidesSpecials = !ownSide,
            };

            if (fighter?.Deck != null)
            {
                card.CharmName = fighter.Deck.Ability?.Name;
                card.BonusCharmNames = fighter.BonusCharms.Select(charm => charm.Name).ToList();
                if (ownSide)
                {
                    card.SpecialHands = fighter.Deck.Specials().Select(weapon => weapon.Hand).Distinct().ToList();
                }
            }

            return card;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// バトル前の紹介の札1枚（ひとりぶん）。2026-12-17 本人決定：いつも「ひとりずつ紹介」、エンターで飛ばせる。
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

        /// <summary>セットしたチャームの名前。操作する側だけ。無ければ null。</summary>
        public string CharmName { get; set; }

        /// <summary>紹介のひとこと（主人公の名前は {player} のまま。会話と同じく画面で置きかえる）。無ければ null。</summary>
        public string Line { get; set; }

        /// <summary>紹介のひとことを言う人（characters.json の id。ふつうは実況 commentator）。</summary>
        public string Speaker { get; set; }
    }

    /// <summary>バトル前の紹介の札を作る。</summary>
    public static class BattleIntro
    {
        /// <summary>紹介のひとことを言う人の決まり。</summary>
        public const string DefaultSpeaker = "commentator";

        /// <summary>主人公の紹介のひとことのキー（characters.json の player の "battleIntro"）。得意な手が無いときは "even"。</summary>
        public const string EvenKey = "even";

        /// <summary>主人公の札。</summary>
        public static IntroCard ForPlayer(Fighter fighter, string name, CharacterDef player, IRandomSource random, bool ownSide = true)
        {
            var card = Base(fighter, name, ownSide);
            var key = card.BestHand.HasValue ? HandId.ToId(card.BestHand.Value) : EvenKey;
            IReadOnlyList<string> lines = null;
            player?.BattleIntro?.TryGetValue(key, out lines);
            card.Line = Pick(lines, random);
            card.Speaker = DefaultSpeaker;
            return card;
        }

        /// <summary>相手（enemies.json の1人）の札。<paramref name="ownSide"/> は、そのキャラを操作するとき（playAs）。</summary>
        public static IntroCard ForEnemy(Fighter fighter, EnemyDef enemy, IRandomSource random, bool ownSide = false)
        {
            var card = Base(fighter, enemy?.Name ?? fighter?.Name, ownSide);
            card.Line = Pick(enemy?.IntroLines, random);
            card.Speaker = enemy?.IntroSpeaker ?? DefaultSpeaker;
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

            if (ownSide && fighter?.Deck != null)
            {
                card.SpecialHands = fighter.Deck.Specials().Select(weapon => weapon.Hand).Distinct().ToList();
                card.CharmName = fighter.Deck.Ability?.Name;
            }

            return card;
        }

        private static string Pick(IReadOnlyList<string> lines, IRandomSource random)
        {
            if (lines == null || lines.Count == 0)
            {
                return null;
            }

            return lines[random != null ? random.NextInt(lines.Count) : 0];
        }
    }
}

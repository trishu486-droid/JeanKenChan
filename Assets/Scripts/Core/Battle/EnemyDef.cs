using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core.Battle
{
    /// <summary>対戦相手1人の固定データ。enemies.json の1要素に対応する。</summary>
    public sealed class EnemyDef
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public int MaxHp { get; set; } = 100;

        /// <summary>手ごとの攻撃力・クリティカル・ヘイスト。</summary>
        public IReadOnlyDictionary<Hand, HandStats> Hands { get; set; } = new Dictionary<Hand, HandStats>();

        /// <summary>デッキに入れるウェポンID。</summary>
        public IReadOnlyList<string> DeckWeaponIds { get; set; } = Array.Empty<string>();

        /// <summary>行動選択の種類。今は "simple" のみ。</summary>
        public string Strategy { get; set; } = "simple";

        /// <summary>装備している特殊能力のID。無ければ null。</summary>
        public string AbilityId { get; set; }

        public FighterStats ToStats()
        {
            var stats = new FighterStats { MaxHp = MaxHp };
            if (Hands == null)
            {
                return stats;
            }

            foreach (var pair in Hands)
            {
                var target = stats[pair.Key];
                target.Level = pair.Value.Level;
                target.Attack = pair.Value.Attack;
                target.Critical = pair.Value.Critical;
                target.Haste = pair.Value.Haste;
            }

            return stats;
        }

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}

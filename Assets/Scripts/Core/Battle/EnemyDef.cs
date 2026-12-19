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

        /// <summary>手ごとのレベル（攻撃力はレベルで決まる）。</summary>
        public IReadOnlyDictionary<Hand, HandStats> Hands { get; set; } = new Dictionary<Hand, HandStats>();

        /// <summary>会心率（%）。手ごとではなく全体で1つ。</summary>
        public int Critical { get; set; }

        /// <summary>デッキに入れるウェポンID。</summary>
        public IReadOnlyList<string> DeckWeaponIds { get; set; } = Array.Empty<string>();

        /// <summary>行動選択の種類。今は "simple" のみ。</summary>
        public string Strategy { get; set; } = "simple";

        /// <summary>装備している特殊能力のID。無ければ null。</summary>
        public string AbilityId { get; set; }

        /// <summary>バトル中のひとこと（"barks"・"barkFaces"）。無ければ空。</summary>
        public EnemyBarks Barks { get; set; } = EnemyBarks.Empty;

        /// <summary>ひとことの顔の絵のキャラID（"barkCharacter"）。無ければ null（IDから「en_」を取ったもの）。</summary>
        public string BarkCharacterId { get; set; }

        /// <summary>バトル前の紹介のひとこと（"intro"）。どれか1つを出す。無ければ空。</summary>
        public IReadOnlyList<string> IntroLines { get; set; } = Array.Empty<string>();

        /// <summary>紹介のひとことを言う人（"introSpeaker"）。無ければ null（実況）。</summary>
        public string IntroSpeaker { get; set; }

        public FighterStats ToStats()
        {
            var stats = new FighterStats { MaxHp = MaxHp, Critical = Critical };
            if (Hands == null)
            {
                return stats;
            }

            foreach (var pair in Hands)
            {
                var target = stats[pair.Key];
                target.Level = pair.Value.Level;
            }

            return stats;
        }

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}

using System;
using System.Collections.Generic;

namespace JeanKenChan.Core.Events
{
    /// <summary>イベントの効果を進行状況に反映した結果。UI の通知に使う。</summary>
    public sealed class EventOutcome
    {
        public string EventId { get; internal set; }

        public string DialogueId { get; internal set; }

        internal readonly List<string> GrantedWeaponIdsList = new List<string>();

        /// <summary>このイベントで新しく手に入れたウェポン。</summary>
        public IReadOnlyList<string> GrantedWeaponIds => GrantedWeaponIdsList;

        internal readonly List<string> GrantedAbilityIdsList = new List<string>();

        /// <summary>このイベントで新しく手に入れた特殊能力。</summary>
        public IReadOnlyList<string> GrantedAbilityIds => GrantedAbilityIdsList;

        internal readonly List<KeyValuePair<string, string>> EvolvedAbilitiesList = new List<KeyValuePair<string, string>>();

        /// <summary>このイベントで進化したチャーム（もと → 進化）。もとを持っていなかったときは Key が null。</summary>
        public IReadOnlyList<KeyValuePair<string, string>> EvolvedAbilities => EvolvedAbilitiesList;

        /// <summary>好感度メーターが解放されたヒロイン。解放が無ければ null。</summary>
        public string UnlockedAffectionHeroine { get; internal set; }

        internal readonly Dictionary<string, int> AffectionChangesMap = new Dictionary<string, int>(StringComparer.Ordinal);

        public IReadOnlyDictionary<string, int> AffectionChanges => AffectionChangesMap;

        /// <summary>
        /// この効果で実際に変わった体力（2026-12-08）。減ったらステータスが下がる音（<see cref="Progress.SeIds.StaminaDown"/>）、
        /// 増えたら上がる音（<see cref="Progress.SeIds.StaminaUp"/>）。0 なら鳴らさない。
        /// </summary>
        public int StaminaChange { get; internal set; }

        internal readonly List<Training.TrainingResult> TrainingResultsList = new List<Training.TrainingResult>();

        /// <summary>ごほうびで伸びたステータス（手ごと）。</summary>
        public IReadOnlyList<Training.TrainingResult> TrainingResults => TrainingResultsList;

        /// <summary>このごほうびで上がった手（同じ手は1つにまとめる。グー・チョキ・パーの順）。演出の札に使う。</summary>
        public List<Training.HandLevelUp> LevelUps()
        {
            return Training.LevelUpSummary.Collect(TrainingResultsList);
        }
    }
}

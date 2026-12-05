using System;
using System.Collections.Generic;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core.Progress
{
    /// <summary>
    /// プレイヤーの進行状況。セーブデータに保存される可変の状態はすべてここに集める。
    /// 固定データ（イベント定義・ウェポン定義）は含めない。
    /// </summary>
    public sealed class GameProgress
    {
        public GameProgress(GameRules rules = null)
        {
            Calendar = new GameCalendar(rules);
        }

        public GameCalendar Calendar { get; private set; }

        public FighterStats Stats { get; set; } = new FighterStats();

        /// <summary>立っているイベントフラグ。</summary>
        public HashSet<string> Flags { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>発生済みのイベントID。1回限りのイベントの再発生を防ぐ。</summary>
        public HashSet<string> FiredEventIds { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>ヒロインごとの好感度。</summary>
        public Dictionary<string, int> Affection { get; } = new Dictionary<string, int>(StringComparer.Ordinal);

        /// <summary>好感度メーターが解放されたヒロイン。</summary>
        public HashSet<string> AffectionUnlocked { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>所持しているウェポンID。</summary>
        public HashSet<string> OwnedWeaponIds { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>デッキに入れているウェポンID。</summary>
        public List<string> DeckWeaponIds { get; } = new List<string>();

        /// <summary>
        /// ジャケッチを「おまかせ」にしているか（持っているアーツから自動で組む）。
        /// はじめから始めたときは false で、何もセットしていない（アーツなしで始める。2026-12-06）。
        /// </summary>
        public bool AutoDeck { get; set; }

        /// <summary>持っている特殊能力のID。</summary>
        public HashSet<string> OwnedAbilityIds { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>装備している特殊能力のID（1つだけ）。無ければ null。</summary>
        public string EquippedAbilityId { get; set; }

        /// <summary>図鑑に登録済みのウェポンID。</summary>
        public HashSet<string> ZukanWeaponIds { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>主人公の名前（名前入力で決めたもの。決めていなければ null）。画面に出すときは <see cref="PlayerDisplayName"/>。</summary>
        public string PlayerName { get; set; }

        /// <summary>画面に出す主人公の名前。決めていなければ「主人公」。</summary>
        public string PlayerDisplayName => PlayerNames.Display(PlayerName);

        public int AffectionOf(string heroineId)
        {
            return heroineId != null && Affection.TryGetValue(heroineId, out var value) ? value : 0;
        }

        /// <summary>好感度を増減する。0 〜 <see cref="GameRules.AffectionMax"/> の範囲に収める。</summary>
        public void AddAffection(string heroineId, int delta)
        {
            if (string.IsNullOrEmpty(heroineId) || delta == 0)
            {
                return;
            }

            var max = Calendar.Rules.AffectionMax;
            Affection[heroineId] = Math.Max(0, Math.Min(max, AffectionOf(heroineId) + delta));
        }

        internal void SetCalendar(GameCalendar calendar)
        {
            Calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
        }
    }
}

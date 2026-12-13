using System;
using System.Collections.Generic;
using System.Linq;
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
            Stamina = Calendar.Rules.StaminaMax;
        }

        /// <summary>体力（2026-12-08）。0 〜 <see cref="GameRules.StaminaMax"/>。変えるときは <see cref="AddStamina"/> を使う。</summary>
        public int Stamina { get; private set; }

        /// <summary>体力の上限。</summary>
        public int StaminaMax => Calendar.Rules.StaminaMax;

        /// <summary>
        /// 体力を増減する。0 〜 上限に収める。実際に変わった量を返す（0 のときに減らしても 0）。
        /// </summary>
        public int AddStamina(int delta)
        {
            var before = Stamina;
            Stamina = Math.Max(0, Math.Min(StaminaMax, Stamina + delta));
            return Stamina - before;
        }

        /// <summary>セーブから読むとき・テスト用に、体力をそのまま決める（範囲には収める）。</summary>
        public void SetStamina(int value)
        {
            Stamina = Math.Max(0, Math.Min(StaminaMax, value));
        }

        public GameCalendar Calendar { get; private set; }

        public FighterStats Stats { get; set; } = new FighterStats();

        /// <summary>立っているイベントフラグ。</summary>
        public HashSet<string> Flags { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>発生済みのイベントID。1回限りのイベントの再発生を防ぐ。</summary>
        public HashSet<string> FiredEventIds { get; } = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>
        /// デートの小さいイベントを出せた週（"ヒロインID:週"。週は <see cref="GameCalendar.Week"/>）。
        /// その子とデートでき、出せる話が1つでもあった週が入る。週の数 × 週の回数 − 見た数が、今出せる回数。
        /// </summary>
        public HashSet<string> DateSubWeeks { get; } = new HashSet<string>(StringComparer.Ordinal);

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

        /// <summary>カレンダーのメモ1日分の、いちばん長い字数。</summary>
        public const int MemoMaxLength = 120;

        /// <summary>
        /// カレンダーのメモ（日 → 文。2026-12-07）。日常の画面の日付を押すと出るカレンダーで、日ごとに書ける。
        /// 何も書いていない日は持たない。変えるときは <see cref="SetMemo"/> を使う。
        /// </summary>
        public SortedDictionary<int, string> Memos { get; } = new SortedDictionary<int, string>();

        /// <summary>その日のメモ。無ければ空の文字。</summary>
        public string MemoOf(int day)
        {
            return Memos.TryGetValue(day, out var text) ? text : string.Empty;
        }

        /// <summary>
        /// その日のメモを書く。前後の空白は落とし、改行は LF にそろえ、<see cref="MemoMaxLength"/> 字で切る。
        /// 空にすると消える。期間（1 〜 最終日）の外の日は何もしない。
        /// </summary>
        public void SetMemo(int day, string text)
        {
            if (day < 1 || day > Calendar.Rules.TotalDays)
            {
                return;
            }

            var clean = (text ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Trim();
            if (clean.Length > MemoMaxLength)
            {
                clean = clean.Substring(0, MemoMaxLength).TrimEnd();
            }

            if (clean.Length == 0)
            {
                Memos.Remove(day);
            }
            else
            {
                Memos[day] = clean;
            }
        }

        /// <summary>好感度画面に出す子：メーターが開いている攻略対象（並びは決めない）。</summary>
        public IEnumerable<string> KnownHeroines()
        {
            var rules = Calendar.Rules;
            return AffectionUnlocked.Where(rules.IsHeroine);
        }

        public int AffectionOf(string heroineId)
        {
            return heroineId != null && Affection.TryGetValue(heroineId, out var value) ? value : 0;
        }

        /// <summary>
        /// 好感度を増減する。0 〜 <see cref="GameRules.AffectionMax"/> の範囲に収める。
        /// 上がったときは、攻略対象（<see cref="GameRules.HeroineIds"/>）ならメーターも開く
        /// （2026-12-07。出会いのイベントに unlockAffectionMeter が無い子も、好感度画面に出る）。
        /// </summary>
        public void AddAffection(string heroineId, int delta)
        {
            if (string.IsNullOrEmpty(heroineId) || delta == 0)
            {
                return;
            }

            var max = Calendar.Rules.AffectionMax;
            Affection[heroineId] = Math.Max(0, Math.Min(max, AffectionOf(heroineId) + delta));
            if (delta > 0 && Calendar.Rules.IsHeroine(heroineId))
            {
                AffectionUnlocked.Add(heroineId);
            }
        }

        internal void SetCalendar(GameCalendar calendar)
        {
            Calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
        }
    }
}

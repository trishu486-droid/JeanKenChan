using System;
using System.Collections.Generic;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Events
{
    /// <summary>イベントの発生条件。</summary>
    public sealed class EventConditions
    {
        /// <summary>すべて立っている必要があるフラグ。</summary>
        public IReadOnlyList<string> FlagsRequired { get; set; } = Array.Empty<string>();

        /// <summary>1つでも立っていたら発生しないフラグ。</summary>
        public IReadOnlyList<string> FlagsForbidden { get; set; } = Array.Empty<string>();

        /// <summary>対象ヒロインの好感度の下限。null なら条件なし。</summary>
        public int? AffectionMin { get; set; }
    }

    /// <summary>イベントの結果として進行状況に加える変化。</summary>
    public sealed class EventEffects
    {
        public IReadOnlyList<string> SetFlags { get; set; } = Array.Empty<string>();

        public IReadOnlyList<string> ClearFlags { get; set; } = Array.Empty<string>();

        /// <summary>好感度メーターを解放するヒロインID。</summary>
        public string UnlockAffectionMeter { get; set; }

        /// <summary>ヒロインIDごとの好感度の増減。</summary>
        public IReadOnlyDictionary<string, int> Affection { get; set; } = new Dictionary<string, int>();

        /// <summary>入手するウェポンID。</summary>
        public IReadOnlyList<string> GrantWeaponIds { get; set; } = Array.Empty<string>();

        /// <summary>入手する特殊能力ID。</summary>
        public IReadOnlyList<string> GrantAbilityIds { get; set; } = Array.Empty<string>();

        /// <summary>
        /// 特殊能力（チャーム）の進化（"evolveAbilities"。2026-12-11）。「もと → 進化」の組。
        /// もとを持っていれば外して進化を入れ、付けていれば付けかえる。もとを持っていなくても進化は手に入る。
        /// </summary>
        public IReadOnlyDictionary<string, string> EvolveAbilityIds { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// true なら、もとのチャームを付けているときだけ進化する（"evolveOnlyIfEquipped"。2026-12-12）。
        /// 決勝の井上：チャームを付けていなければ、覚醒の流れは無しでそのまま戦う。
        /// </summary>
        public bool EvolveOnlyIfEquipped { get; set; }

        /// <summary>
        /// 経験値・ステータスのごほうび（野良試合・大会・ヒロインとの時間など）。経験値が溜まればレベルも上がる。
        /// </summary>
        public IReadOnlyList<TrainEffect> Trains { get; set; } = Array.Empty<TrainEffect>();

        /// <summary>
        /// 体力の増減（2026-12-08）。バトル・走る・気持ちが沈むなどで減り、休まる・元気が出るなどで増える。
        /// 0 〜 上限に収まる（0 より下にはならない）。
        /// </summary>
        public int Stamina { get; set; }
    }

    /// <summary>ごほうびを、どの手に入れるか。</summary>
    public sealed class TrainEffect
    {
        /// <summary>3つの手すべて。</summary>
        public const string AllHands = null;

        /// <summary>そのバトルでいちばん多く勝った手（バトルの結果にだけ使える）。</summary>
        public const string TopHand = "top";

        /// <summary>null なら3つの手すべて、"gu"/"choki"/"pa" ならその手、"top" ならいちばん勝った手。</summary>
        public string Hand { get; set; }

        public Training.TrainingGain Gain { get; set; } = new Training.TrainingGain();
    }

    /// <summary>イベント1件の固定データ。events.json の1要素に対応する。</summary>
    public sealed class EventDef
    {
        public string Id { get; set; }

        /// <summary>
        /// デートの小さいイベントの種類（2026-12-13）。ルートの話とは別に、デートのたびに1つずつランダムに出る。
        /// 1週間に <see cref="Progress.GameRules.DateSubPerWeek"/> 回まで（くりこしあり）。くわしくは docs/data-format.md。
        /// </summary>
        public const string DateSubType = "dateSub";

        /// <summary>"romance" / "training" / "story" / "weapon" / "dateSub" など。</summary>
        public string Type { get; set; }

        /// <summary>デートの小さいイベントか（<see cref="DateSubType"/>）。</summary>
        public bool IsDateSub => Type == DateSubType;

        /// <summary>恋愛イベントの対象ヒロインID。</summary>
        public string Heroine { get; set; }

        /// <summary>
        /// 発生するぶらつき先。null なら場所を問わない。行動の前後に起きるイベントは常に null。
        /// デートのイベントでは、null なら誘ったとき（電話）、あればその行き先で起きる。
        /// </summary>
        public string Place { get; set; }

        /// <summary>起きるタイミング（行動の前・行動の中・行動の後）。</summary>
        public EventTiming Timing { get; set; } = EventTiming.Visit;

        /// <summary>
        /// 行動の前に起きるイベントで、その日の行動を使い切るか（決勝など）。
        /// true なら行き先は選ばず、そのまま行動の後へ進む。
        /// </summary>
        public bool EndsDay { get; set; }

        /// <summary>会話の選択後、条件が合えばその場で続けて起こす対戦イベント。</summary>
        public string FollowUpBattleId { get; set; }

        /// <summary>
        /// このイベントのバトルに勝ったら、勝ったあとの会話に続けて起こす対戦イベント（"winFollowUpBattle"。2026-12-18）。
        /// 59日目の夜の峠で、小山に勝ったあとそのまま宇宙人と戦う、のように使う。
        /// 続きのイベントは日付・時間帯・場所を見ず、フラグの条件だけで起こす。
        /// </summary>
        public string WinFollowUpBattleId { get; set; }

        /// <summary>発生する行動枠。null なら昼夜どちらでも。1日1行動では使わない（昼夜の2行動制の名残）。</summary>
        public TimeSlot? TimeSlot { get; set; }

        /// <summary>起きる曜日（0=月 … 6=日）。空ならどの曜日でも。</summary>
        public IReadOnlyList<int> Weekdays { get; set; } = Array.Empty<int>();

        public int DayMin { get; set; } = 1;

        /// <summary>
        /// 何日おきに起きるか（"everyDays"。2026-12-07）。1（既定）なら毎日。
        /// 3なら dayMin の日から数えて3日に1回（dayMin、dayMin+3、…の日）だけ起き、ほかの日は起きない。
        /// 同じ場所のくり返しイベント（野良試合）の合間に、ときどき別の会話をはさむのに使う。
        /// </summary>
        public int EveryDays { get; set; } = 1;

        public int DayMax { get; set; } = int.MaxValue;

        public EventConditions Conditions { get; set; } = new EventConditions();

        /// <summary>同じ条件で複数該当したときの優先度。大きいほど先に選ばれる。</summary>
        public int Priority { get; set; }

        /// <summary>
        /// 優先度が同じ候補どうしを、その子（<see cref="Heroine"/>）の好感度が高い順に並べる（"byAffection"。2026-12-11）。
        /// 夏祭りのように「好感度がいちばん高い子と行く」場面に使う。好感度も同じなら ID 順。
        /// </summary>
        public bool ByAffection { get; set; }

        public string DialogueId { get; set; }

        /// <summary>
        /// この中から1つがランダムに流れる会話（"dialoguePool"。2026-12-10）。毎回ちがう話にしたい、くり返すイベント用。
        /// <see cref="DialogueId"/> とは併用しない。
        /// </summary>
        public IReadOnlyList<string> DialoguePool { get; set; } = Array.Empty<string>();

        /// <summary>バトルに勝ったあとに再生する会話。無ければ null。</summary>
        public string WinDialogueId { get; set; }

        /// <summary>バトルに負けたあとに再生する会話。無ければ null。</summary>
        public string LoseDialogueId { get; set; }

        /// <summary>
        /// このイベントで戦う相手のID。並んでいる順に戦い、負けたらそこで終わる（大会の連戦）。
        /// </summary>
        public IReadOnlyList<string> BattleEnemyIds { get; set; } = Array.Empty<string>();

        /// <summary>この中から1人がランダムに相手になる（野良試合）。<see cref="BattleEnemyIds"/> とは併用しない。</summary>
        public IReadOnlyList<string> BattlePool { get; set; } = Array.Empty<string>();

        /// <summary>最初に戦う相手。バトルが無ければ null。ランダムな相手のときも null。</summary>
        public string BattleEnemyId => BattleEnemyIds != null && BattleEnemyIds.Count > 0 ? BattleEnemyIds[0] : null;

        /// <summary>
        /// バトルの曲の id（"battleMusic"）。省くと野良試合の曲（<see cref="Progress.MusicIds.BattleNormal"/>）。
        /// 曲の決まりは <see cref="Progress.MusicIds.Battle"/>。
        /// </summary>
        public string BattleMusic { get; set; }

        /// <summary>
        /// バトルの案内（"battleGuide"。2026-12-07）。最初の戦いの1ターン目から順に使い、尽きたらふつうに戦う。
        /// 書かなければ空（案内なし）。くわしくは <see cref="BattleGuideStep"/>。
        /// </summary>
        public IReadOnlyList<BattleGuideStep> BattleGuide { get; set; } = System.Array.Empty<BattleGuideStep>();

        /// <summary>
        /// プレイヤーが主人公ではなく、この対戦相手（enemies.json の id）を操作して戦う（"playAs"。2026-12-07・なーちゃんの駅前カップ）。
        /// 書かなければ null（ふつうに主人公で戦う）。相手に <see cref="Data.GameDatabase.PlayerAsEnemyId"/>（"player"）を書くと、主人公が相手になる。
        /// </summary>
        public string PlayAs { get; set; }

        public bool HasBattle =>
            (BattleEnemyIds != null && BattleEnemyIds.Count > 0) || (BattlePool != null && BattlePool.Count > 0);

        /// <summary>バトルに勝ったとき（連戦なら全勝したとき）の効果。</summary>
        public EventEffects WinEffects { get; set; } = new EventEffects();

        /// <summary>バトルに負けたときの効果。</summary>
        public EventEffects LoseEffects { get; set; } = new EventEffects();

        public EventEffects Effects { get; set; } = new EventEffects();

        /// <summary>
        /// このイベントのバトルに負けたらゲームオーバーになるか（RSPトーナメントの予選〜決勝）。
        /// events.json の "gameOverOnLose"。
        /// </summary>
        public bool GameOverOnLose { get; set; }

        /// <summary>何度でも発生するか。false なら1回限り。</summary>
        public bool Repeatable { get; set; }

        public override string ToString()
        {
            return Id;
        }
    }
}

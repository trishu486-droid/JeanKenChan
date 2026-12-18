using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Minigame;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core
{
    /// <summary>
    /// ぶらつき1回、または行動の前後に起きたイベント1件の結果。
    /// 行動の前後のイベントでは <see cref="Place"/> は null。
    /// </summary>
    public sealed class VisitResult
    {
        public PlaceDef Place { get; internal set; }

        /// <summary>発生したイベント。何も起きなければ null。</summary>
        public EventDef Event { get; internal set; }

        /// <summary>ルートの話のイベント（デートの小さいイベントは数えない）。何も起きないか、小さいイベントなら null。</summary>
        public EventDef RouteEvent => Event != null && !Event.IsDateSub ? Event : null;

        public EventOutcome EventOutcome { get; internal set; }

        /// <summary>再生する会話。イベントに会話が無ければ null。</summary>
        public DialogueDef Dialogue { get; internal set; }

        internal readonly List<string> BattleEnemyIdList = new List<string>();

        /// <summary>このあと戦う相手のID。並んでいる順に戦い、負けたらそこで終わる。</summary>
        public IReadOnlyList<string> BattleEnemyIds => BattleEnemyIdList;

        /// <summary>最初に戦う相手のID。バトルが無ければ null。</summary>
        public string BattleEnemyId => BattleEnemyIdList.Count > 0 ? BattleEnemyIdList[0] : null;

        /// <summary>
        /// プレイヤーが操作するキャラ（enemies.json の id）。ふつうは null（主人公で戦う）。
        /// なーちゃんの駅前カップなど（<see cref="EventDef.PlayAs"/>）。相手が <see cref="GameDatabase.PlayerAsEnemyId"/> なら主人公と戦う。
        /// </summary>
        public string PlayAsEnemyId => Event?.PlayAs;

        /// <summary>会話がある。</summary>
        public bool HasDialogue => Dialogue != null;

        /// <summary>バトルがある。</summary>
        public bool HasBattle => BattleEnemyIdList.Count > 0;

        /// <summary>バトルの結果をもう反映したか。</summary>
        public bool BattleFinished { get; internal set; }

        /// <summary>トレーニングの結果。イベントが起きた場合は null。</summary>
        public TrainingResult Training { get; internal set; }

        /// <summary>「休む」を選んだ（2026-12-08）。</summary>
        public bool Rested { get; internal set; }

        internal int OwnStaminaChange;

        /// <summary>
        /// この行動で実際に変わった体力（ジムで払った分・休んで戻った分・イベントやデートの分の合計。2026-12-08）。
        /// 減ったら <see cref="SeIds.StaminaDown"/>、増えたら <see cref="SeIds.StaminaUp"/> を鳴らす。
        /// バトルの勝ち負けの分は <see cref="BattleFinish.Outcome"/> の <see cref="EventOutcome.StaminaChange"/>。
        /// </summary>
        public int StaminaChange => OwnStaminaChange + (EventOutcome?.StaminaChange ?? 0);

        /// <summary>
        /// この行動で上がった手（トレーニング・イベントやデートのごほうびの両方。グー・チョキ・パーの順）。
        /// バトルの勝ち負けの分は <see cref="BattleFinish.LevelUps"/>。まとめて1回の演出にするときは
        /// <see cref="LevelUpSummary.Merge"/> で合わせる。
        /// </summary>
        public List<HandLevelUp> LevelUps()
        {
            return LevelUpSummary.Merge(
                Training?.LevelUps(),
                EventOutcome?.LevelUps());
        }

        internal readonly List<WeaponDef> UnlockedWeaponList = new List<WeaponDef>();

        /// <summary>この行動で新しく手に入れたウェポン（レベルアップ・イベントの両方）。</summary>
        public IReadOnlyList<WeaponDef> UnlockedWeapons => UnlockedWeaponList;

        internal readonly List<AbilityDef> UnlockedAbilityList = new List<AbilityDef>();

        /// <summary>この行動で新しく手に入れた特殊能力（レベルアップ・イベントの両方）。</summary>
        public IReadOnlyList<AbilityDef> UnlockedAbilities => UnlockedAbilityList;

        /// <summary>デートだったときの相手の子のキャラID。デートでなければ null。</summary>
        public string DateHeroine { get; internal set; }

        /// <summary>汎用のデート（イベントが起きなかった）なら、その行き先。それ以外は null。</summary>
        public DateSpot DateSpot { get; internal set; }

        /// <summary>今日のあとに、まだ日が残っているか。</summary>
        [Obsolete("1日1行動になった。行動のあとは GameSession.EndDay を呼び、DayEnd.HasNextDay を使う。")]
        public bool HasNextAction { get; internal set; }
    }

    /// <summary>
    /// デートに誘った結果（<see cref="GameSession.InviteDate"/>）。
    /// 誘ったときのイベントが起きたなら <see cref="Result"/> に1行動の結果が入る（断られた、など）。
    /// そうでなければ <see cref="CallDialogue"/> を流してから、<see cref="Spots"/> から行き先を選んで
    /// <see cref="GameSession.GoOnDate"/> を呼ぶ。
    /// </summary>
    public sealed class DateInvite
    {
        public DateDef Date { get; internal set; }

        /// <summary>誘ったときのイベントで行動が済んだときの結果。行き先を選ぶ必要があるなら null。</summary>
        public VisitResult Result { get; internal set; }

        /// <summary>誘う電話の会話（かける電話として流す）。無ければ null。</summary>
        public DialogueDef CallDialogue { get; internal set; }

        /// <summary>行き先を選んだあと、電話を切る前に流す会話（相手のひと言）。無ければ null。</summary>
        public DialogueDef CallEndDialogue { get; internal set; }

        /// <summary>選べる行き先（選択肢）。</summary>
        public IReadOnlyList<DateSpot> Spots { get; internal set; } = Array.Empty<DateSpot>();

        /// <summary>このあと行き先を選ぶ必要がある。</summary>
        public bool NeedsSpotChoice => Result == null;
    }

    /// <summary>1日の始まり（行動の前）の結果。</summary>
    public sealed class DayStart
    {
        /// <summary>何日目か。</summary>
        public int Day { get; internal set; }

        /// <summary>行動の前に起きたイベント。無ければ null。</summary>
        public VisitResult Event { get; internal set; }

        /// <summary>イベントでその日の行動を使い切った（決勝など）。このあとは行き先を選ばず <see cref="GameSession.EndDay"/> へ。</summary>
        public bool SkipsAction { get; internal set; }
    }

    /// <summary>1日の終わり（行動の後）の結果。</summary>
    public sealed class DayEnd
    {
        /// <summary>終わった日。<see cref="GameSession.Calendar"/> はもう翌日になっている。</summary>
        public int Day { get; internal set; }

        /// <summary>行動の後に起きたイベント。無ければ null。</summary>
        public VisitResult Event { get; internal set; }

        /// <summary>まだ次の日がある。false なら夏休みはここで終わり。</summary>
        public bool HasNextDay { get; internal set; }
    }

    /// <summary>1日のどの段階にいるか。</summary>
    public enum DayPhase
    {
        /// <summary>朝。<see cref="GameSession.BeginDay"/> を待っている。</summary>
        BeforeAction = 0,

        /// <summary>行き先を選ぶところ。<see cref="GameSession.ChooseArea"/> / <see cref="GameSession.Visit"/>。</summary>
        Action = 1,

        /// <summary>行動を終えた。<see cref="GameSession.EndDay"/> を待っている。</summary>
        AfterAction = 2,

        /// <summary>夏休みが終わった。</summary>
        Finished = 3,
    }

    /// <summary>バトルの勝ち負けを反映した結果。</summary>
    public sealed class BattleFinish
    {
        public bool Won { get; internal set; }

        /// <summary>勝敗に応じた効果（経験値・フラグなど）。</summary>
        public EventOutcome Outcome { get; internal set; }

        internal readonly List<WeaponDef> UnlockedWeaponList = new List<WeaponDef>();

        /// <summary>この結果で新しく手に入れたウェポン（レベルアップ・賞品の両方）。</summary>
        public IReadOnlyList<WeaponDef> UnlockedWeapons => UnlockedWeaponList;

        internal readonly List<AbilityDef> UnlockedAbilityList = new List<AbilityDef>();

        /// <summary>この結果で新しく手に入れた特殊能力（レベルアップ・賞品・彼女の特典など）。</summary>
        public IReadOnlyList<AbilityDef> UnlockedAbilities => UnlockedAbilityList;

        /// <summary>バトルのあとに再生する会話（勝ち・負けで別）。無ければ null。</summary>
        public DialogueDef Dialogue { get; internal set; }

        /// <summary>
        /// 勝ったあとの会話に続けて起こす対戦（イベントの "winFollowUpBattle"。2026-12-18）。無ければ null。
        /// 画面は <see cref="Dialogue"/> を見せたあと、これをふつうのイベントと同じように見せる（会話 → バトル → 勝ち負けの会話）。
        /// </summary>
        public VisitResult FollowUp { get; internal set; }

        /// <summary>勝ち負けのごほうびで上がった手（グー・チョキ・パーの順）。演出の札に使う。</summary>
        public List<HandLevelUp> LevelUps()
        {
            return Outcome?.LevelUps() ?? new List<HandLevelUp>();
        }
    }

    /// <summary>
    /// エリアを選んだ結果。
    /// イベントが起きた（または行き先が無かった）なら <see cref="Result"/> に1行動の結果が入る。
    /// そうでなければ <see cref="Spots"/> から行き先を選んで <see cref="GameSession.Visit"/> を呼ぶ。
    /// </summary>
    public sealed class AreaChoice
    {
        public PlaceDef Area { get; internal set; }

        /// <summary>この時点で行動が済んだときの結果。行き先を選ぶ必要があるなら null。</summary>
        public VisitResult Result { get; internal set; }

        /// <summary>選べる行き先。</summary>
        public IReadOnlyList<PlaceDef> Spots { get; internal set; } = Array.Empty<PlaceDef>();

        /// <summary>このあと行き先を選ぶ必要がある。</summary>
        public bool NeedsSpotChoice => Result == null;
    }

    /// <summary>
    /// 固定データと進行状況をつないで、1行動（ぶらつき）を進める。
    /// Unity に依存しないので、ここまでをテストで通しで確認できる。
    ///
    /// 1日の流れ（1日1行動）:
    ///   1. <see cref="BeginDay"/>：行動の前のイベント（朝のあきのアドバイス、決勝など）が起きる
    ///   2. エリア（デンキ街・郊外など）を選ぶ（<see cref="ChooseArea"/>）
    ///      出会いのような優先度の高いイベントは、ここで起きる
    ///   3. 行き先（ゲーセン・メイドカフェなど）を選ぶ（<see cref="Visit"/>）
    ///      条件を満たすイベントがあればそれが起きる。無ければその場所のトレーニングをする
    ///   4. <see cref="EndDay"/>：行動の後のイベント（夏祭り、宇宙人など）が起きて、翌日へ進む
    ///   2〜3 の代わりに、LIME で子を誘ってデートもできる（<see cref="InviteDate"/> → <see cref="GoOnDate"/>。1日の行動を使う）
    ///   2〜3 の代わりに、休むこともできる（<see cref="Rest"/>。体力が戻る。1日の行動を使う）
    /// </summary>
    public sealed class GameSession
    {
        private readonly EventSelector _selector;
        private VisitResult _pendingFollowUp;
        private readonly IRandomSource _random;

        /// <param name="random">野良試合の相手選びに使う乱数。省くと毎回ちがう相手になる。</param>
        public GameSession(GameDatabase database, GameProgress progress = null, IRandomSource random = null)
        {
            Database = database ?? throw new ArgumentNullException(nameof(database));
            Progress = progress ?? new GameProgress();
            _random = random ?? new XorShiftRandom(unchecked((int)DateTime.Now.Ticks));
            _selector = new EventSelector(Database.EventList);
            ForgetRemovedData(Database, Progress);
            WeaponUnlockService.GrantInitial(Database.WeaponList, Progress);
            AbilityUnlockService.GrantInitial(Database.AbilityList, Progress);
        }

        /// <summary>
        /// 前のセーブにあって、今のデータから消えたアーツ・チャームを持っていないことにする（2026-12-08）。
        /// 例：チャーム「倍返し」（ab_baigaeshi）を「おかわり」に替えたとき。残っているとデッキを組むところで止まる。
        /// </summary>
        public static void ForgetRemovedData(GameDatabase database, GameProgress progress)
        {
            if (database == null || progress == null)
            {
                return;
            }

            progress.OwnedWeaponIds.RemoveWhere(id => !database.Weapons.ContainsKey(id));
            progress.DeckWeaponIds.RemoveAll(id => !database.Weapons.ContainsKey(id));
            progress.OwnedAbilityIds.RemoveWhere(id => !database.Abilities.ContainsKey(id));
            if (progress.EquippedAbilityId != null && !database.Abilities.ContainsKey(progress.EquippedAbilityId))
            {
                progress.EquippedAbilityId = null;
            }
        }

        public GameDatabase Database { get; }

        public GameProgress Progress { get; }

        public GameCalendar Calendar => Progress.Calendar;

        /// <summary>1日のどの段階にいるか。</summary>
        public DayPhase Phase { get; private set; } = DayPhase.BeforeAction;

        /// <summary>
        /// 1日を始める。行動の前に起きるイベントがあれば起こす。
        /// 結果に会話やバトルがあれば、それを見せてから行き先を選ばせる。
        /// </summary>
        public DayStart BeginDay()
        {
            RequirePhase(DayPhase.BeforeAction, "BeginDay");
            var start = new DayStart { Day = Calendar.Day };
            var def = _selector.Select(EventTiming.BeforeAction, Progress);
            if (def != null)
            {
                start.Event = RunEvent(def, null);
                start.SkipsAction = def.EndsDay;
            }

            Phase = start.SkipsAction ? DayPhase.AfterAction : DayPhase.Action;
            NoteDateSubWeeks();
            return start;
        }

        /// <summary>
        /// セーブデータから再開するときに使う。朝のイベントはセーブする前に済んでいるので、
        /// <see cref="BeginDay"/> を呼ばずに、その日の行き先選びから始める。
        /// </summary>
        public void ResumeAtAction()
        {
            RequirePhase(DayPhase.BeforeAction, "ResumeAtAction");
            Phase = DayPhase.Action;
            NoteDateSubWeeks();
        }

        /// <summary>
        /// 1日を終える。行動の後に起きるイベントがあれば起こし、翌日へ進む。
        /// </summary>
        public DayEnd EndDay()
        {
            RequirePhase(DayPhase.AfterAction, "EndDay");
            _pendingFollowUp = null;
            var end = new DayEnd { Day = Calendar.Day };
            var def = _selector.Select(EventTiming.AfterAction, Progress);
            if (def != null)
            {
                end.Event = RunEvent(def, null);
            }

            end.HasNextDay = Calendar.Advance();
            Phase = end.HasNextDay ? DayPhase.BeforeAction : DayPhase.Finished;
            return end;
        }

        private void RequirePhase(DayPhase expected, string method)
        {
            if (Calendar.IsFinished || Phase == DayPhase.Finished)
            {
                throw new InvalidOperationException("夏休みはもう終わっています。");
            }

            if (Phase != expected)
            {
                throw new InvalidOperationException(
                    method + " は今は呼べません（今の段階: " + Phase + "）。1日は BeginDay → ChooseArea/Visit → EndDay の順に進めます。");
            }
        }

        /// <summary>今行けるエリア。体力が足りない場所（ジム）は入らない（<see cref="TooTiredPlaces"/>）。</summary>
        public List<PlaceDef> AvailablePlaces()
        {
            var places = new List<PlaceDef>();
            foreach (var place in Database.PlaceList)
            {
                if (place.IsArea && !place.DateOnly && place.IsAvailable(Progress) && place.HasStaminaFor(Progress))
                {
                    places.Add(place);
                }
            }

            return places;
        }

        /// <summary>エリアの中で今行ける行き先。体力が足りない行き先は入らない。</summary>
        public List<PlaceDef> AvailableSpots(string areaId)
        {
            var spots = new List<PlaceDef>();
            foreach (var place in Database.PlaceList)
            {
                if (place.Parent == areaId && !place.DateOnly && place.IsAvailable(Progress) && place.HasStaminaFor(Progress))
                {
                    spots.Add(place);
                }
            }

            return spots;
        }

        /// <summary>
        /// 行けるはずだが、体力が足りなくて行けない場所（2026-12-08）。画面で暗くして「体力が足りない」と出すのに使う。
        /// <paramref name="areaId"/> が null ならエリア、指定すればそのエリアの行き先。
        /// </summary>
        public List<PlaceDef> TooTiredPlaces(string areaId = null)
        {
            var places = new List<PlaceDef>();
            foreach (var place in Database.PlaceList)
            {
                var inScope = areaId == null ? place.IsArea : place.Parent == areaId;
                if (inScope && !place.DateOnly && place.IsAvailable(Progress) && !place.HasStaminaFor(Progress))
                {
                    places.Add(place);
                }
            }

            return places;
        }

        /// <summary>
        /// 休む（2026-12-08）。体力が <see cref="GameRules.RestStamina"/> 戻る。1日の行動を使うので、あとは <see cref="EndDay"/> を呼ぶ。
        /// </summary>
        public VisitResult Rest()
        {
            RequirePhase(DayPhase.Action, "Rest");
            var result = new VisitResult { Rested = true };
            result.OwnStaminaChange = Progress.AddStamina(Calendar.Rules.RestStamina);
            FinishAction(result);
            return result;
        }

        /// <summary>
        /// エリアを選ぶ。
        /// エリアで起きるイベント（出会いなど）があれば、その場で起きて1行動が終わる。
        /// 無ければ行き先の一覧を返すので、そこから選んで <see cref="Visit"/> を呼ぶ。
        /// 行き先が1つも無ければ、エリアをぶらついて1行動が終わる。
        /// </summary>
        public AreaChoice ChooseArea(string areaId)
        {
            RequirePhase(DayPhase.Action, "ChooseArea");
            var area = Database.Place(areaId);
            if (!area.IsArea)
            {
                throw new InvalidOperationException(area.Name + " はエリアではありません。");
            }

            var choice = new AreaChoice { Area = area };
            if (_selector.Select(area.Id, Progress) != null)
            {
                choice.Result = Visit(area.Id);
                return choice;
            }

            var spots = AvailableSpots(area.Id);
            if (spots.Count == 0)
            {
                choice.Result = Visit(area.Id);
                return choice;
            }

            choice.Spots = spots;
            return choice;
        }

        /// <summary>その場所で今起きるイベント。無ければ null。実際には発生させない（下見用）。</summary>
        public EventDef PeekEvent(string placeId)
        {
            return _selector.Select(placeId, Progress);
        }

        /// <summary>
        /// バトルの勝ち負けを反映する。<see cref="VisitResult.HasBattle"/> のある結果に対して1回だけ呼ぶ。
        /// 連戦（大会）は、全員に勝ったときだけ勝ちとして渡す。
        /// </summary>
        /// <param name="topHand">そのバトル（連戦なら全試合）でいちばん多く勝った手。1回も勝っていなければ null。</param>
        public BattleFinish FinishBattle(VisitResult visit, bool playerWon, Hand? topHand = null)
        {
            if (visit == null)
            {
                throw new ArgumentNullException(nameof(visit));
            }

            if (visit.Event == null || !visit.HasBattle)
            {
                throw new InvalidOperationException("バトルの無い行動です。");
            }

            if (visit.BattleFinished)
            {
                throw new InvalidOperationException("このバトルの結果はもう反映しています。");
            }

            visit.BattleFinished = true;
            var finish = new BattleFinish
            {
                Won = playerWon,
                Outcome = new EventOutcome { EventId = visit.Event.Id },
            };
            EffectsApplier.Apply(
                playerWon ? visit.Event.WinEffects : visit.Event.LoseEffects, Progress, finish.Outcome, topHand);

            foreach (var weaponId in finish.Outcome.GrantedWeaponIds)
            {
                finish.UnlockedWeaponList.Add(Database.Weapon(weaponId));
            }

            finish.UnlockedWeaponList.AddRange(WeaponUnlockService.GrantByLevel(Database.WeaponList, Progress));
            foreach (var abilityId in finish.Outcome.GrantedAbilityIds)
            {
                finish.UnlockedAbilityList.Add(Database.Ability(abilityId));
            }

            var afterId = playerWon ? visit.Event.WinDialogueId : visit.Event.LoseDialogueId;
            if (afterId != null)
            {
                finish.Dialogue = Database.Dialogue(afterId);
            }

            if (playerWon && visit.Event.WinFollowUpBattleId != null &&
                Database.Events.TryGetValue(visit.Event.WinFollowUpBattleId, out var next) &&
                FlagsMatch(next.Conditions))
            {
                finish.FollowUp = RunEvent(next, visit.Place);
            }

            return finish;
        }

        private bool FlagsMatch(EventConditions conditions)
        {
            if (conditions == null)
            {
                return true;
            }

            foreach (var flag in conditions.FlagsRequired ?? Array.Empty<string>())
            {
                if (!Progress.Flags.Contains(flag))
                {
                    return false;
                }
            }

            foreach (var flag in conditions.FlagsForbidden ?? Array.Empty<string>())
            {
                if (Progress.Flags.Contains(flag))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>会話を再生する入れ物を作る。選択肢の効果は進行状況にそのまま反映される。</summary>
        public DialoguePlayer CreateDialoguePlayer(DialogueDef dialogue)
        {
            if (dialogue == null)
            {
                throw new ArgumentNullException(nameof(dialogue));
            }

            return new DialoguePlayer(dialogue, Progress);
        }

        /// <summary>ぶらつき1回を実行する。これでその日の行動は終わり、あとは <see cref="EndDay"/> を呼ぶ。</summary>
        public VisitResult Visit(string placeId)
        {
            RequirePhase(DayPhase.Action, "Visit");
            var place = Database.Place(placeId);
            if (place.DateOnly)
            {
                throw new InvalidOperationException(place.Name + " にはデートでしか行けません。");
            }

            if (!place.IsAvailable(Progress))
            {
                throw new InvalidOperationException(place.Name + " には今は行けません。");
            }

            if (!place.HasStaminaFor(Progress))
            {
                throw new InvalidOperationException(place.Name + " に行くには体力が足りません（" + Progress.Stamina + " / " + place.StaminaCost + "）。");
            }

            var def = _selector.Select(place.Id, Progress);
            VisitResult result;
            if (def != null)
            {
                result = RunEvent(def, place);
            }
            else
            {
                result = new VisitResult { Place = place };
                result.OwnStaminaChange = Progress.AddStamina(-place.StaminaCost);
                result.Training = TrainingService.Train(Progress, place);
                result.UnlockedWeaponList.AddRange(
                    WeaponUnlockService.GrantByLevel(Database.WeaponList, Progress));
            }

            Phase = DayPhase.AfterAction;
#pragma warning disable 618
            result.HasNextAction = !Calendar.IsLastDay;
#pragma warning restore 618
            return result;
        }

        /// <summary>
        /// メニューから遊べるミニゲーム（一度でも遊んだもの）。周回しても残す記録 <paramref name="record"/> があれば、それも見る。
        /// メニューで遊ぶときは景品は無いので、<see cref="DialoguePlayer.FinishMinigame"/> は呼ばない（2026-12-11）。
        /// </summary>
        public List<MinigameDef> PlayableMinigames(Save.LastingRecord record = null)
        {
            return (record ?? new Save.LastingRecord()).PlayableMinigames(Database, Progress);
        }

        /// <summary>今誘える子のデート（LIME を交換した子など）。</summary>
        public List<DateDef> AvailableDates()
        {
            var dates = new List<DateDef>();
            foreach (var date in Database.DateList)
            {
                if (date.IsAvailable(Progress))
                {
                    dates.Add(date);
                }
            }

            return dates;
        }

        /// <summary>
        /// LIME で子をデートに誘う（1日の行動を使う）。
        /// 誘ったときのイベント（断られる、など）があれば、その場で起きて行動が終わる。
        /// 無ければ電話の会話と行き先の一覧を返すので、行き先を選んで <see cref="GoOnDate"/> を呼ぶ。
        /// </summary>
        public DateInvite InviteDate(string heroineId)
        {
            RequirePhase(DayPhase.Action, "InviteDate");
            var date = RequireDate(heroineId);
            var invite = new DateInvite { Date = date };
            var def = _selector.SelectDate(heroineId, null, Progress);
            if (def != null)
            {
                invite.Result = RunEvent(def, null);
                invite.Result.DateHeroine = heroineId;
                FinishAction(invite.Result);
                return invite;
            }

            if (date.CallDialogueId != null)
            {
                invite.CallDialogue = Database.Dialogue(date.CallDialogueId);
            }

            if (date.CallEndDialogueId != null)
            {
                invite.CallEndDialogue = Database.Dialogue(date.CallEndDialogueId);
            }

            invite.Spots = AvailableDateSpots(date);
            return invite;
        }

        /// <summary>
        /// デートの行き先を選ぶ。その子とその場所のイベントがあれば起き、無ければ汎用のデート
        /// （好感度と、経験値の合計をグー・チョキ・パーにランダムに分けたもの）。これでその日の行動は終わり。
        /// </summary>
        public VisitResult GoOnDate(string heroineId, string placeId)
        {
            RequirePhase(DayPhase.Action, "GoOnDate");
            var date = RequireDate(heroineId);
            if (_selector.SelectDate(heroineId, null, Progress) != null)
            {
                throw new InvalidOperationException(heroineId + " との電話イベントがあるため、行き先は選べません。");
            }

            var spot = date.Spot(placeId);
            if (spot == null || !spot.IsAvailable(Progress, heroineId))
            {
                throw new InvalidOperationException(placeId + " は " + heroineId + " とのデートで今は選べません。");
            }

            var place = Database.Place(placeId);
            NoteDateSubWeeks();
            var def = _selector.SelectDate(heroineId, placeId, Progress);
            VisitResult result;
            if (def != null)
            {
                result = RunEvent(def, place);
            }
            else if ((def = PickDateSub(heroineId, placeId)) != null)
            {
                // 小さいイベント：会話のほかに、ふつうのデートと同じ好感度・経験値・体力も入る
                result = RunEvent(def, place);
                result.DateSpot = spot;
                EffectsApplier.Apply(DateEffects(heroineId, spot), Progress, result.EventOutcome);
                result.UnlockedWeaponList.AddRange(WeaponUnlockService.GrantByLevel(Database.WeaponList, Progress));
            }
            else
            {
                result = new VisitResult { Place = place, DateSpot = spot };
                result.EventOutcome = new EventOutcome();
                EffectsApplier.Apply(DateEffects(heroineId, spot), Progress, result.EventOutcome);
                if (spot.DialogueId != null)
                {
                    result.Dialogue = Database.Dialogue(spot.DialogueId);
                }

                result.UnlockedWeaponList.AddRange(WeaponUnlockService.GrantByLevel(Database.WeaponList, Progress));
            }

            result.DateHeroine = heroineId;
            FinishAction(result);
            return result;
        }

        /// <summary>
        /// その子とのデートで、今出せる小さいイベントの残りの回数（2026-12-13）。
        /// 出せる話のあった週の数 × <see cref="GameRules.DateSubPerWeek"/> − もう見た数。
        /// </summary>
        public int DateSubCredit(string heroineId)
        {
            NoteDateSubWeeks();
            var weeks = 0;
            var prefix = heroineId + ":";
            foreach (var key in Progress.DateSubWeeks)
            {
                if (key.StartsWith(prefix, StringComparison.Ordinal))
                {
                    weeks++;
                }
            }

            var seen = 0;
            foreach (var def in Database.EventList)
            {
                if (def.IsDateSub && def.Heroine == heroineId && Progress.FiredEventIds.Contains(def.Id))
                {
                    seen++;
                }
            }

            return Math.Max(0, weeks * Calendar.Rules.DateSubPerWeek - seen);
        }

        /// <summary>
        /// 今日、デートに誘える子のうち、小さいイベントを出せる子の今週を「出せた週」に入れる。
        /// 電話に出ない・会えないなどのイベントが起きる日や、出せる話が1つも無い日は入れない
        /// （話の時期が合わない週は、くりこさない）。
        /// </summary>
        private void NoteDateSubWeeks()
        {
            if (Phase != DayPhase.Action && Phase != DayPhase.AfterAction)
            {
                return;
            }

            foreach (var date in AvailableDates())
            {
                var key = date.Heroine + ":" + Calendar.Week;
                if (Progress.DateSubWeeks.Contains(key) || _selector.SelectDate(date.Heroine, null, Progress) != null)
                {
                    continue;
                }

                foreach (var spot in AvailableDateSpots(date))
                {
                    if (_selector.DateSubCandidates(date.Heroine, spot.Place, Progress).Count > 0)
                    {
                        Progress.DateSubWeeks.Add(key);
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 小さいイベントを1つ選ぶ。残りの回数が無ければ null（汎用のデート）。
        /// 優先度の高いもの → その行き先だけの話 → 残りからランダム、の順。
        /// </summary>
        private EventDef PickDateSub(string heroineId, string placeId)
        {
            var candidates = _selector.DateSubCandidates(heroineId, placeId, Progress);
            if (candidates.Count == 0 || DateSubCredit(heroineId) <= 0)
            {
                return null;
            }

            var best = new List<EventDef>();
            foreach (var def in candidates)
            {
                if (best.Count == 0 || Rank(def) > Rank(best[0]))
                {
                    best.Clear();
                    best.Add(def);
                }
                else if (Rank(def) == Rank(best[0]))
                {
                    best.Add(def);
                }
            }

            return best[_random.NextInt(best.Count)];

            long Rank(EventDef def) => (long)def.Priority * 2 + (def.Place != null ? 1 : 0);
        }

        private DateDef RequireDate(string heroineId)
        {
            if (heroineId == null || !Database.Dates.TryGetValue(heroineId, out var date))
            {
                throw new InvalidOperationException(heroineId + " とのデートはありません。");
            }

            if (!date.IsAvailable(Progress))
            {
                throw new InvalidOperationException(heroineId + " は今はデートに誘えません。");
            }

            return date;
        }

        private List<DateSpot> AvailableDateSpots(DateDef date)
        {
            var spots = new List<DateSpot>();
            foreach (var spot in date.Spots)
            {
                if (spot.IsAvailable(Progress, date.Heroine))
                {
                    spots.Add(spot);
                }
            }

            return spots;
        }

        /// <summary>汎用のデートの効果。経験値は1ずつ、グー・チョキ・パーのどれかにランダムに入れる。体力も少し戻る。</summary>
        private EventEffects DateEffects(string heroineId, DateSpot spot)
        {
            var perHand = new int[3];
            for (var i = 0; i < spot.Exp; i++)
            {
                perHand[_random.NextInt(3)]++;
            }

            var trains = new List<TrainEffect>();
            var handIds = new[] { "gu", "choki", "pa" };
            for (var hand = 0; hand < 3; hand++)
            {
                if (perHand[hand] > 0)
                {
                    trains.Add(new TrainEffect { Hand = handIds[hand], Gain = new TrainingGain { Exp = perHand[hand] } });
                }
            }

            return new EventEffects
            {
                Affection = new Dictionary<string, int> { { heroineId, spot.Affection } },
                Trains = trains,
                Stamina = spot.Stamina,
            };
        }

        private void FinishAction(VisitResult result)
        {
            Phase = DayPhase.AfterAction;
#pragma warning disable 618
            result.HasNextAction = !Calendar.IsLastDay;
#pragma warning restore 618
        }

        /// <summary>会話を最後まで見た直後に呼ぶ。選択結果を反映し、夜の予定を使わずに対戦する。</summary>
        public VisitResult StartFollowUpBattle(VisitResult visit)
        {
            if (visit == null || visit != _pendingFollowUp)
            {
                return null;
            }

            _pendingFollowUp = null;
            var battle = Database.Events[visit.Event.FollowUpBattleId];
            if (!_selector.Matches(battle, null, Progress))
            {
                return null;
            }

            return RunEvent(battle, null);
        }

        /// <summary>イベントを1件起こして、結果をまとめる。</summary>
        private VisitResult RunEvent(EventDef def, PlaceDef place)
        {
            var result = new VisitResult { Place = place };
            _pendingFollowUp = def.FollowUpBattleId == null ? null : result;
            {
                result.Event = def;
                result.EventOutcome = EventRunner.Apply(def, Progress);
                if (def.BattlePool != null && def.BattlePool.Count > 0)
                {
                    result.BattleEnemyIdList.Add(def.BattlePool[_random.NextInt(def.BattlePool.Count)]);
                }
                else if (def.BattleEnemyIds != null)
                {
                    result.BattleEnemyIdList.AddRange(def.BattleEnemyIds);
                }

                if (def.DialoguePool != null && def.DialoguePool.Count > 0)
                {
                    result.Dialogue = Database.Dialogue(def.DialoguePool[_random.NextInt(def.DialoguePool.Count)]);
                }
                else if (def.DialogueId != null)
                {
                    result.Dialogue = Database.Dialogue(def.DialogueId);
                }

                // イベントのごほうびでレベルが上がった場合も、新しいウェポンを配る
                result.UnlockedWeaponList.AddRange(WeaponUnlockService.GrantByLevel(Database.WeaponList, Progress));
            }

            foreach (var weaponId in result.EventOutcome.GrantedWeaponIds)
            {
                result.UnlockedWeaponList.Add(Database.Weapon(weaponId));
            }

            foreach (var abilityId in result.EventOutcome.GrantedAbilityIds)
            {
                result.UnlockedAbilityList.Add(Database.Ability(abilityId));
            }

            return result;
        }
    }
}

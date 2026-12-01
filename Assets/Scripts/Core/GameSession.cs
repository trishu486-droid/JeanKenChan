using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;

namespace JeanKenChan.Core
{
    /// <summary>ぶらつき1回の結果。</summary>
    public sealed class VisitResult
    {
        public PlaceDef Place { get; internal set; }

        /// <summary>発生したイベント。何も起きなければ null。</summary>
        public EventDef Event { get; internal set; }

        public EventOutcome EventOutcome { get; internal set; }

        /// <summary>再生する会話。イベントに会話が無ければ null。</summary>
        public DialogueDef Dialogue { get; internal set; }

        /// <summary>このあと戦う相手のID。バトルが無ければ null。</summary>
        public string BattleEnemyId { get; internal set; }

        /// <summary>会話がある。</summary>
        public bool HasDialogue => Dialogue != null;

        /// <summary>バトルがある。</summary>
        public bool HasBattle => BattleEnemyId != null;

        /// <summary>トレーニングの結果。イベントが起きた場合は null。</summary>
        public TrainingResult Training { get; internal set; }

        internal readonly List<WeaponDef> UnlockedWeaponList = new List<WeaponDef>();

        /// <summary>この行動で新しく手に入れたウェポン（レベルアップ・イベントの両方）。</summary>
        public IReadOnlyList<WeaponDef> UnlockedWeapons => UnlockedWeaponList;

        /// <summary>この行動のあと、まだ行動枠が残っているか。</summary>
        public bool HasNextAction { get; internal set; }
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
    /// 1行動の流れ:
    ///   0. エリア（商店街・繁華街など）を選ぶ（<see cref="ChooseArea"/>）
    ///      出会いのような優先度の高いイベントは、ここで起きる
    ///   1. 行き先（ゲーセン・コンカフェなど）を選ぶ
    ///   2. 条件を満たすイベントがあれば、それが起きる（トレーニングはしない）
    ///   3. イベントが無ければ、その場所のトレーニングをする
    ///   4. 昼→夜→翌日の昼へ進む
    /// </summary>
    public sealed class GameSession
    {
        private readonly EventSelector _selector;

        public GameSession(GameDatabase database, GameProgress progress = null)
        {
            Database = database ?? throw new ArgumentNullException(nameof(database));
            Progress = progress ?? new GameProgress();
            _selector = new EventSelector(Database.EventList);
            WeaponUnlockService.GrantInitial(Database.WeaponList, Progress);
        }

        public GameDatabase Database { get; }

        public GameProgress Progress { get; }

        public GameCalendar Calendar => Progress.Calendar;

        /// <summary>今行けるエリア。</summary>
        public List<PlaceDef> AvailablePlaces()
        {
            var places = new List<PlaceDef>();
            foreach (var place in Database.PlaceList)
            {
                if (place.IsArea && place.IsAvailable(Progress))
                {
                    places.Add(place);
                }
            }

            return places;
        }

        /// <summary>エリアの中で今行ける行き先。</summary>
        public List<PlaceDef> AvailableSpots(string areaId)
        {
            var spots = new List<PlaceDef>();
            foreach (var place in Database.PlaceList)
            {
                if (place.Parent == areaId && place.IsAvailable(Progress))
                {
                    spots.Add(place);
                }
            }

            return spots;
        }

        /// <summary>
        /// エリアを選ぶ。
        /// エリアで起きるイベント（出会いなど）があれば、その場で起きて1行動が終わる。
        /// 無ければ行き先の一覧を返すので、そこから選んで <see cref="Visit"/> を呼ぶ。
        /// 行き先が1つも無ければ、エリアをぶらついて1行動が終わる。
        /// </summary>
        public AreaChoice ChooseArea(string areaId)
        {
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

        /// <summary>会話を再生する入れ物を作る。選択肢の効果は進行状況にそのまま反映される。</summary>
        public DialoguePlayer CreateDialoguePlayer(DialogueDef dialogue)
        {
            if (dialogue == null)
            {
                throw new ArgumentNullException(nameof(dialogue));
            }

            return new DialoguePlayer(dialogue, Progress);
        }

        /// <summary>ぶらつき1回を実行する。</summary>
        public VisitResult Visit(string placeId)
        {
            if (Calendar.IsFinished)
            {
                throw new InvalidOperationException("夏休みはもう終わっています。");
            }

            var place = Database.Place(placeId);
            if (!place.IsAvailable(Progress))
            {
                throw new InvalidOperationException(place.Name + " には今は行けません。");
            }

            var result = new VisitResult { Place = place };
            var def = _selector.Select(place.Id, Progress);
            if (def != null)
            {
                result.Event = def;
                result.EventOutcome = EventRunner.Apply(def, Progress);
                result.BattleEnemyId = def.BattleEnemyId;
                if (def.DialogueId != null)
                {
                    result.Dialogue = Database.Dialogue(def.DialogueId);
                }
            }
            else
            {
                result.Training = TrainingService.Train(Progress, place);
                result.UnlockedWeaponList.AddRange(
                    WeaponUnlockService.GrantByLevel(Database.WeaponList, Progress));
            }

            if (result.EventOutcome != null)
            {
                foreach (var weaponId in result.EventOutcome.GrantedWeaponIds)
                {
                    result.UnlockedWeaponList.Add(Database.Weapon(weaponId));
                }
            }

            result.HasNextAction = Calendar.Advance();
            return result;
        }
    }
}

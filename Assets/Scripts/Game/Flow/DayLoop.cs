using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Battle;
using JeanKenChan.Game.Data;
using JeanKenChan.Game.Dialogue;
using UnityEngine;

namespace JeanKenChan.Game.Flow
{
    /// <summary>
    /// 仮の1日の進行。夏休みを最初から最後まで通して遊べるようにする。
    ///
    /// 1日の流れ（<see cref="GameSession"/> の順番どおり）:
    ///   朝: BeginDay → 行動の前のイベント（あれば会話・バトル）
    ///   行動: エリア → 行き先を選ぶ（会話画面のメニュー） → イベントかトレーニング
    ///   夜: EndDay → 行動の後のイベント → 今日のふりかえり → 翌日
    /// 曲は朝に daily_morning（決勝の3日前からは summer_end）、夜に daily_night（<see cref="MusicIds"/>）。
    ///
    /// 画面は会話画面（<see cref="DialogueScreen"/>）とバトル画面（<see cref="BattleScreen"/>）を使う。
    /// 本番のぶらつき画面（主人公の部屋・案内標識・日めくり）ができたら、ここの流れをそちらに移す。
    /// </summary>
    public sealed class DayLoop : MonoBehaviour
    {
        private const int LinesPerPage = 3;

        [SerializeField]
        private DialogueScreen _screen;

        [SerializeField]
        private BattleScreen _battle;

        [Tooltip("未設定なら曲を流さない")]
        [SerializeField]
        private MusicPlayer _music;

        [Tooltip("0 なら毎回ちがう。同じ数にすると野良試合の相手やバトルの乱数が毎回同じになる")]
        [SerializeField]
        private int _seed = 0;

        [Tooltip("朝・夜（行動の前後）の背景。主人公の部屋")]
        [SerializeField]
        private string _roomBackgroundId = "room";

        private GameDatabase _database;
        private GameSession _session;
        private IRandomSource _random;
        private readonly List<string> _todayNotes = new List<string>();
        private int _lastChoice;

        public DialogueScreen Screen => _screen;

        public BattleScreen Battle => _battle;

        public MusicPlayer Music => _music;

        public GameSession Session => _session;

        private void Start()
        {
            if (!TryLoadDatabase())
            {
                return;
            }

            StartCoroutine(Run());
        }

        private void PlayMusic(string id)
        {
            if (_music != null)
            {
                _music.Play(id);
            }
        }

        private bool TryLoadDatabase()
        {
            try
            {
                _database = StreamingAssetsDataSource.LoadDatabase();
                return true;
            }
            catch (DataLoadException exception)
            {
                Debug.LogError("データを読めませんでした: " + exception.Message);
                _screen.ShowSystemMessage("データを読めませんでした:\n" + exception.Message);
                return false;
            }
        }

        private IEnumerator Run()
        {
            while (true)
            {
                _random = new XorShiftRandom(_seed == 0 ? Random.Range(1, int.MaxValue) : _seed);
                _session = new GameSession(_database, null, _random);
                yield return Summer();

                _screen.SetHud(null);
                _screen.SetBackground(_roomBackgroundId);
                yield return Message("夏休みが終わった。\n" + StatusSummary() + "\n（クリックで最初から）");
            }
        }

        // ---- 1日 ----

        private IEnumerator Summer()
        {
            while (true)
            {
                _todayNotes.Clear();
                var calendar = _session.Calendar;
                var dateLabel = calendar.DateLabel;
                _screen.SetHud(dateLabel + "　あと" + calendar.DaysLeft + "日");
                PlayMusic(MusicIds.Morning(calendar));

                var start = _session.BeginDay();
                if (start.Event != null)
                {
                    yield return PlayEvent(start.Event, _roomBackgroundId);
                }

                if (!start.SkipsAction)
                {
                    yield return TakeAction(dateLabel);
                }

                PlayMusic(MusicIds.Night(calendar));
                var end = _session.EndDay();
                if (end.Event != null)
                {
                    yield return PlayEvent(end.Event, _roomBackgroundId);
                }

                _screen.SetBackground(_roomBackgroundId);
                var review = new List<string> { dateLabel + "　今日のふりかえり" };
                review.AddRange(_todayNotes.Count > 0 ? _todayNotes : new List<string> { "特に何もなかった。" });
                yield return Pages(review);

                if (!end.HasNextDay)
                {
                    yield break;
                }
            }
        }

        private IEnumerator TakeAction(string dateLabel)
        {
            while (true)
            {
                _screen.SetBackground(_roomBackgroundId);
                var areas = _session.AvailablePlaces();
                var options = areas.Select(a => a.Name).ToList();
                options.Add("（ステータスを見る）");
                options.Add("（特殊能力を選ぶ）");
                yield return Menu(dateLabel + "。今日はどこへ行こう？", options);

                if (_lastChoice == areas.Count)
                {
                    yield return Message(StatusSummary());
                    continue;
                }

                if (_lastChoice == areas.Count + 1)
                {
                    yield return ChooseAbility();
                    continue;
                }

                var area = areas[_lastChoice];
                var choice = _session.ChooseArea(area.Id);
                if (!choice.NeedsSpotChoice)
                {
                    yield return PlayVisit(choice.Result, area);
                    yield break;
                }

                _screen.SetBackground(BackgroundOf(area));
                var spots = choice.Spots;
                var spotOptions = spots.Select(s => s.Name + TrainsLabel(s)).ToList();
                spotOptions.Add("（もどる）");
                yield return Menu(area.Name + "。どこに行く？", spotOptions);
                if (_lastChoice == spots.Count)
                {
                    continue;
                }

                var spot = spots[_lastChoice];
                yield return PlayVisit(_session.Visit(spot.Id), spot);
                yield break;
            }
        }

        private IEnumerator PlayVisit(VisitResult result, PlaceDef place)
        {
            var background = BackgroundOf(place);
            if (result.Event != null)
            {
                _todayNotes.Add(place.Name);
                yield return PlayEvent(result, background);
                yield break;
            }

            _screen.SetBackground(background);
            var lines = new List<string> { place.Name + "で過ごした。" };
            if (result.Training != null)
            {
                lines.AddRange(TrainingLines(new[] { result.Training }));
            }

            lines.AddRange(UnlockLines(result.UnlockedWeapons, result.UnlockedAbilities));
            _todayNotes.AddRange(lines);
            yield return Pages(lines);
        }

        // ---- イベント・バトル ----

        private IEnumerator PlayEvent(VisitResult result, string background)
        {
            if (result.HasDialogue)
            {
                yield return PlayDialogue(result.Dialogue, background);
            }

            var lines = OutcomeLines(result.EventOutcome);
            lines.AddRange(UnlockLines(result.UnlockedWeapons, result.UnlockedAbilities));
            if (lines.Count > 0)
            {
                _screen.SetBackground(background);
                _todayNotes.AddRange(lines);
                yield return Pages(lines);
            }

            if (result.HasBattle)
            {
                yield return PlayBattles(result, background);
            }
        }

        private IEnumerator PlayBattles(VisitResult result, string background)
        {
            var enemies = result.BattleEnemyIds;
            var record = new BattleRecord();
            var won = true;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = _database.Enemy(enemies[i]);
                _screen.SetBackground(background);
                var round = enemies.Count > 1
                    ? (i == enemies.Count - 1 ? "―― 決勝 ――\n" : "―― " + (i + 1) + "回戦 ――\n")
                    : string.Empty;
                yield return Message(round + enemy.Name + "とジャンブレ！");

                var finished = false;
                var roundWon = false;
                _screen.SetScreenVisible(false);
                _battle.Begin(
                    _database,
                    _database.BuildPlayerFighter(_session.Progress),
                    enemy.Id,
                    _random,
                    background,
                    (w, _) =>
                    {
                        roundWon = w;
                        finished = true;
                    },
                    record,
                    canFlee: enemies.Count == 1); // 大会（連戦）の試合では逃げられない
                while (!finished)
                {
                    yield return null;
                }

                _screen.SetScreenVisible(true);
                if (!roundWon)
                {
                    won = false;
                    break;
                }
            }

            var finish = _session.FinishBattle(result, won, record.TopHand);
            var lines = new List<string> { won ? "勝った！" : "負けた……" };
            lines.AddRange(OutcomeLines(finish.Outcome));
            lines.AddRange(UnlockLines(finish.UnlockedWeapons, finish.UnlockedAbilities));
            _todayNotes.AddRange(lines);
            _screen.SetBackground(background);
            yield return Pages(lines);

            if (finish.Dialogue != null)
            {
                yield return PlayDialogue(finish.Dialogue, background);
            }
        }

        // ---- 特殊能力 ----

        private IEnumerator ChooseAbility()
        {
            var progress = _session.Progress;
            var owned = progress.OwnedAbilityIds
                .Select(_database.Ability)
                .OrderByDescending(a => a.Cost)
                .ThenBy(a => a.Id, System.StringComparer.Ordinal)
                .ToList();
            var current = _database.BuildPlayerDeck(progress).Ability;
            var prompt = "デッキに付ける特殊能力（1つだけ。コストはウェポンと同じ上限から払う）\n今：" +
                         (current != null ? current.Name : "なし") +
                         (progress.EquippedAbilityId == null ? "（おまかせ）" : string.Empty);

            var options = new List<string> { "おまかせ（入る中でいちばん強いもの）" };
            options.AddRange(owned.Select(a => a.Name + "（コスト" + a.Cost + "）"));
            options.Add("（やめる）");
            yield return Menu(prompt, options);

            if (_lastChoice == options.Count - 1)
            {
                yield break;
            }

            progress.EquippedAbilityId = _lastChoice == 0 ? null : owned[_lastChoice - 1].Id;
            var deck = _database.BuildPlayerDeck(progress);
            var ability = deck.Ability;
            var text = ability != null
                ? "特殊能力「" + ability.Name + "」を付けた。\n" + ability.Description
                : "特殊能力は付いていない。";
            var validation = deck.Validate(progress.Stats.CostCapacity);
            if (!validation.IsValid)
            {
                text += "\n（デッキに不備：" + string.Join(" / ", validation.Errors) + "）";
            }

            yield return Message(text);
        }

        // ---- 表示する文 ----

        private string StatusSummary()
        {
            var progress = _session.Progress;
            var stats = progress.Stats;
            var lines = new List<string>();
            var hands = JankenRule.AllHands()
                .Select(h => HandLabel(h) + " Lv" + stats[h].Level + "（攻" + stats[h].Attack + " 会" + stats[h].Critical + " 速" + stats[h].Haste + "）");
            lines.Add(string.Join("　", hands));

            var deck = _database.BuildPlayerDeck(progress);
            lines.Add("最大HP " + stats.MaxHp + "　コスト " + deck.TotalCost + "/" + stats.CostCapacity +
                      "　特殊能力 " + (deck.Ability != null ? deck.Ability.Name : "なし"));

            var hearts = progress.AffectionUnlocked
                .OrderBy(id => id, System.StringComparer.Ordinal)
                .Select(id => (_database.SpeakerName(id) ?? id) + " " + progress.AffectionOf(id))
                .ToList();
            if (hearts.Count > 0)
            {
                lines.Add("好感度　" + string.Join("　", hearts));
            }

            return string.Join("\n", lines);
        }

        private List<string> OutcomeLines(EventOutcome outcome)
        {
            var lines = new List<string>();
            if (outcome == null)
            {
                return lines;
            }

            lines.AddRange(TrainingLines(outcome.TrainingResults));
            foreach (var pair in outcome.AffectionChanges)
            {
                if (pair.Value != 0)
                {
                    lines.Add((_database.SpeakerName(pair.Key) ?? pair.Key) + "の好感度 " +
                              (pair.Value > 0 ? "+" : string.Empty) + pair.Value);
                }
            }

            return lines;
        }

        private static List<string> TrainingLines(IEnumerable<TrainingResult> results)
        {
            var lines = new List<string>();
            foreach (var t in results)
            {
                var parts = new List<string>();
                if (t.ExpGained != 0) parts.Add("経験値+" + t.ExpGained);
                if (t.AttackGained != 0) parts.Add("攻撃+" + t.AttackGained);
                if (t.CriticalGained != 0) parts.Add("会心+" + t.CriticalGained);
                if (t.HasteGained != 0) parts.Add("速さ+" + t.HasteGained);
                if (t.CostGained != 0) parts.Add("コスト上限+" + t.CostGained);
                if (parts.Count > 0)
                {
                    lines.Add((t.Hand.HasValue ? HandLabel(t.Hand.Value) + " " : string.Empty) + string.Join(" ", parts));
                }

                if (t.LeveledUp && t.Hand.HasValue)
                {
                    lines.Add(HandLabel(t.Hand.Value) + "がレベル" + t.NewLevel + "になった！（最大HP +" + t.MaxHpGained + "）");
                }
            }

            return lines;
        }

        private static List<string> UnlockLines(IEnumerable<WeaponDef> weapons, IEnumerable<AbilityDef> abilities)
        {
            var lines = new List<string>();
            foreach (var weapon in weapons)
            {
                lines.Add("ウェポン「" + weapon.Name + "」を手に入れた！");
            }

            foreach (var ability in abilities)
            {
                lines.Add("特殊能力「" + ability.Name + "」を覚えた！　" + ability.Description);
            }

            return lines;
        }

        private static string TrainsLabel(PlaceDef place)
        {
            return place.TrainsHand.HasValue ? "（" + HandLabel(place.TrainsHand.Value) + "）" : string.Empty;
        }

        private string BackgroundOf(PlaceDef place)
        {
            if (place == null)
            {
                return _roomBackgroundId;
            }

            // 行き先の絵が無ければ、そのエリアの絵で代用する
            if (_screen.Art == null || _screen.Art.Background(place.Id) != null || place.IsArea)
            {
                return place.Id;
            }

            return place.Parent;
        }

        private static string HandLabel(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "グー";
                case Hand.Choki:
                    return "チョキ";
                default:
                    return "パー";
            }
        }

        // ---- 画面の待ち合わせ ----

        private IEnumerator PlayDialogue(DialogueDef dialogue, string background)
        {
            var finished = false;
            _screen.Play(_database, _session.CreateDialoguePlayer(dialogue), background, () => finished = true);
            while (!finished)
            {
                yield return null;
            }
        }

        private IEnumerator Message(string text)
        {
            var clicked = false;
            _screen.ShowSystemMessage(text, () => clicked = true);
            while (!clicked)
            {
                yield return null;
            }
        }

        /// <summary>行が多いときは、何ページかに分けて出す。</summary>
        private IEnumerator Pages(IReadOnlyList<string> lines)
        {
            for (var i = 0; i < lines.Count; i += LinesPerPage)
            {
                yield return Message(string.Join("\n", lines.Skip(i).Take(LinesPerPage)));
            }
        }

        private IEnumerator Menu(string prompt, IReadOnlyList<string> options)
        {
            var chosen = -1;
            _screen.ShowMenu(prompt, options, index => chosen = index);
            while (chosen < 0)
            {
                yield return null;
            }

            _lastChoice = chosen;
        }
    }
}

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
using JeanKenChan.Game.Jakecchi;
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

        [Tooltip("アーツとチャームの付け替え（ジャケッチ）の画面")]
        [SerializeField]
        private JakecchiScreen _jakecchi;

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

        public JakecchiScreen Jakecchi => _jakecchi;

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
                options.Add("（ジャケッチ）");
                yield return Menu(dateLabel + "。今日はどこへ行こう？", options);

                if (_lastChoice == areas.Count)
                {
                    yield return Message(StatusSummary());
                    continue;
                }

                if (_lastChoice == areas.Count + 1)
                {
                    yield return OpenJakecchi();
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

            lines.AddRange(UnlockLines(result.UnlockedWeapons, result.UnlockedAbilities, result.EventOutcome));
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
            lines.AddRange(UnlockLines(result.UnlockedWeapons, result.UnlockedAbilities, result.EventOutcome));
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
                    PlayerLoadout.BuildFighter(_database, _session.Progress),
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
            lines.AddRange(UnlockLines(finish.UnlockedWeapons, finish.UnlockedAbilities, finish.Outcome));
            _todayNotes.AddRange(lines);
            _screen.SetBackground(background);
            yield return Pages(lines);

            if (finish.Dialogue != null)
            {
                yield return PlayDialogue(finish.Dialogue, background);
            }
        }

        // ---- ジャケッチ ----

        /// <summary>ジャケッチ（アーツとチャームの付け替え）を開いて、とじるまで待つ。</summary>
        private IEnumerator OpenJakecchi()
        {
            if (_jakecchi == null)
            {
                yield return Message("ジャケッチの画面がありません（Main シーンを作り直してください）。");
                yield break;
            }

            var closed = false;
            _screen.SetScreenVisible(false);
            _jakecchi.Open(_database, _session.Progress, () => closed = true);
            while (!closed)
            {
                yield return null;
            }

            _screen.SetScreenVisible(true);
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

            var deck = PlayerLoadout.Build(_database, progress);
            lines.Add("最大HP " + stats.MaxHp + "　メモリ " + deck.TotalCost + " / " + stats.CostCapacity +
                      "　チャーム " + (deck.Ability != null ? deck.Ability.Name : "なし"));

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
                if (t.CostGained != 0) parts.Add("メモリ上限+" + t.CostGained);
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

        /// <summary>
        /// 手に入れたアーツ・チャームのお知らせ。イベントでもらったアーツ（outcome の GrantedWeaponIds）は、
        /// アーツチップをもらってその場でジャケッチにかざした、という形で出す（チップは持ち物に残らない）。
        /// </summary>
        private static List<string> UnlockLines(IEnumerable<WeaponDef> weapons, IEnumerable<AbilityDef> abilities, EventOutcome outcome)
        {
            var lines = new List<string>();
            foreach (var weapon in weapons)
            {
                if (outcome != null && outcome.GrantedWeaponIds.Contains(weapon.Id))
                {
                    lines.Add("アーツチップをもらった！　ジャケッチにかざした……");
                }

                lines.Add(weapon.Name + " を覚えた！");
            }

            foreach (var ability in abilities)
            {
                lines.Add("チャーム『" + ability.Name + "』を手に入れた！　" + ability.Description);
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

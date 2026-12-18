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
using JeanKenChan.Core.Text;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Battle;
using JeanKenChan.Game.Daily;
using JeanKenChan.Game.Data;
using JeanKenChan.Game.Dialogue;
using JeanKenChan.Game.Jakecchi;
using JeanKenChan.Game.Minigame;
using JeanKenChan.Game.Save;
using JeanKenChan.Game.Title;
using UnityEngine;

namespace JeanKenChan.Game.Flow
{
    /// <summary>
    /// 仮の1日の進行。夏休みを最初から最後まで通して遊べるようにする。
    ///
    /// 1日の流れ（<see cref="GameSession"/> の順番どおり）:
    ///   朝: BeginDay → 朝の強制イベント（あれば会話・バトル）
    ///   行動: 日常の画面（<see cref="DailyScreen"/>）でエリア → 行き先を選ぶ → イベントかトレーニング。
    ///         ジャケッチ・ステータス・好感度・LIME（あきのヒント）・セーブは行動を使わない
    ///         LIME で子を誘うとデート（電話 → 行き先を選ぶ → イベントか汎用のデート。行動を使う。handoff.md の 18）
    ///   夜: EndDay → 夜の強制イベント → 翌日（今日のふりかえりは出さない）
    ///
    /// 始めるときはタイトル（<see cref="TitleScreen"/>）：メニュー → ストーリー → つづきから／はじめから（名前を決める）。
    /// 夏休みが終わったら、タイトルにもどる。
    /// セーブは1つだけ（日常の画面の「セーブ」）。つづきからは、セーブした日の行き先選びから始める（朝のイベントはもう済んでいる）。
    /// RSPトーナメントで負けたらゲームオーバー → 反省会 → 最後のセーブから。2回目からデスペナ（<see cref="DeathPenalty"/>）。
    /// セーブせずに終わらせたら（ブチ切り）、次に始めたときにあきに煽られる（<see cref="PlayRecord"/>）。
    /// 曲は朝に daily_morning（決勝の3日前からは summer_end）、夜に daily_night（<see cref="MusicIds"/>）。
    ///
    /// 画面は会話画面（<see cref="DialogueScreen"/>）、日常の画面（<see cref="DailyScreen"/>）、バトル画面（<see cref="BattleScreen"/>）を使う。
    /// 日常の画面が無いとき（古い Main シーン）は、前のように会話画面のメニューで選ぶ。
    /// </summary>
    public sealed class DayLoop : MonoBehaviour
    {
        private const int LinesPerPage = 3;

        [SerializeField]
        private DialogueScreen _screen;

        [SerializeField]
        private BattleScreen _battle;

        [Tooltip("朝に今日は何をするか決める画面。未設定なら会話画面のメニューで選ぶ")]
        [SerializeField]
        private DailyScreen _daily;

        [Tooltip("アーツとチャームの付け替え（ジャケッチ）の画面")]
        [SerializeField]
        private JakecchiScreen _jakecchi;

        [Tooltip("タイトル・メニュー・名前入力の画面。未設定ならタイトルを出さずに始める（セーブがあればつづきから）")]
        [SerializeField]
        private TitleScreen _title;

        [Tooltip("未設定なら曲を流さない")]
        [SerializeField]
        private MusicPlayer _music;

        [Tooltip("場面転換（ちび主人公ダッシュ・ジャケッチのノイズ）。未設定なら転換なしでパッと切り替える")]
        [SerializeField]
        private SceneTransition _transition;

        [Tooltip("0 なら毎回ちがう。同じ数にすると野良試合の相手やバトルの乱数が毎回同じになる")]
        [SerializeField]
        private int _seed = 0;

        [Tooltip("朝・夜（行動の前後）の背景。主人公の部屋")]
        [SerializeField]
        private string _roomBackgroundId = "room";

        /// <summary>「休む」で昼寝しに行く河原（2026-12-08）。</summary>
        private const string RestBackgroundId = "riverbank";

        /// <summary>夜の主人公の部屋（行動のあとのイベントと、日付が変わる演出）。</summary>
        private string NightRoomBackgroundId => _roomBackgroundId + "_night";

        private GameDatabase _database;
        private GameSession _session;
        private IRandomSource _random;
        private int _lastChoice;

        private int _saveSlot = 1;
        private bool _returnToTitle;

        private SaveFileRepository _saves;
        private PlayRecord _record;

        /// <summary>セーブから始めた日。朝のイベントを飛ばして行き先選びから。</summary>
        private bool _resumeAtAction;

        /// <summary>ゲームオーバーになった。<see cref="Summer"/> を抜けて反省会へ。</summary>
        private bool _gameOver;

        /// <summary>この行動で上がって、まだレベルアップの演出に出していない手（FlushLevelUps でまとめて出す）。</summary>
        private readonly List<HandLevelUp> _pendingLevelUps = new List<HandLevelUp>();

        private string _gameOverEnemyName;

        /// <summary>周回しても消えない記録（一度遊んだミニゲーム。セーブと同じフォルダの lasting.json。2026-12-13）。</summary>
        private Core.Save.LastingRecord _lasting = new Core.Save.LastingRecord();

        private string _lastingPath;

        /// <summary>今流しているイベントの相手の子（ミニゲームの景品の好感度が入る。あきの夏祭りなどは null）。</summary>
        private string _eventHeroine;

        /// <summary>会話の途中のミニゲームで入った景品（会話が終わったら、イベントの結果と一緒に出す）。</summary>
        private readonly List<EventOutcome> _minigameOutcomes = new List<EventOutcome>();

        /// <summary>タイトルのミニゲームの背景（夏祭り）。</summary>
        private const string MinigameBackgroundId = "festival";

        /// <summary>
        /// デバッグ用（2026-12-13。handoff 67）：true なら、一度も遊んでいなくても、タイトルのメニューにミニゲームを全部出す。
        /// 製品にするときは false にする（ここ1か所だけで切りかわる）。
        /// </summary>
        private const bool DebugShowAllMinigames = true;

        public DialogueScreen Screen => _screen;

        public BattleScreen Battle => _battle;

        public JakecchiScreen Jakecchi => _jakecchi;

        public DailyScreen Daily => _daily;

        public TitleScreen Title => _title;

        public MusicPlayer Music => _music;

        public GameSession Session => _session;

        /// <summary>開発用：どのバトルで負けてもゲームオーバーにする（自動撮影でゲームオーバーを確かめる）。</summary>
        public bool DevAnyLossIsGameOver { get; set; }

        private void Start()
        {
            if (!TryLoadDatabase())
            {
                return;
            }

            // 会話の途中でジャケッチの案内を開く（会話のノードの "jakecchiGuide"）
            if (_screen != null)
            {
                _screen.JakecchiGuideRunner = (database, progress, guide) => OpenJakecchi(database, progress, guide);
                _screen.MusicRunner = PlayDialogueMusic;
                _screen.MinigameRunner = RunMinigame;
                _screen.Transition = _transition;
                if (_jakecchi != null)
                {
                    _jakecchi.SetArt(_screen.Art);
                }
            }

            StartCoroutine(Run());
        }

        /// <summary>その日の曲（朝・夜）。バトルが終わったら、この曲に戻す。</summary>
        private string _dayMusicId;

        /// <summary>その日の曲を流す（バトルのあとに戻す曲として覚えておく）。</summary>
        private void PlayMusic(string id)
        {
            _dayMusicId = id;
            if (_music != null)
            {
                _music.Play(id);
            }
        }

        /// <summary>
        /// ゲームオーバー・エンディングの曲（ループしない）。その日の曲としては覚えない
        /// （このあとの反省会の会話などで、その日の曲に戻さないように）。
        /// </summary>
        private void PlayMusicOnce(string id)
        {
            _dialogueChangedMusic = false;
            if (_music != null)
            {
                _music.Play(id);
            }
        }

        /// <summary>会話の途中で曲を変えた（会話が終わったら、その日の曲に戻す）。</summary>
        private bool _dialogueChangedMusic;

        /// <summary>
        /// 会話のノードの "music"（2026-12-08）：曲の id ならその曲に、"day" ならその日の曲（朝・夜）に戻す。
        /// </summary>
        private void PlayDialogueMusic(string id)
        {
            if (_music == null)
            {
                return;
            }

            if (id == MusicIds.DayMusic)
            {
                if (_dayMusicId != null)
                {
                    _music.Play(_dayMusicId);
                }

                return;
            }

            if (_music.Play(id))
            {
                _dialogueChangedMusic = true;
            }
        }

        /// <summary>会話で曲が変わっていたら、その日の曲に戻す。</summary>
        private void RestoreDayMusicAfterDialogue()
        {
            if (!_dialogueChangedMusic)
            {
                return;
            }

            _dialogueChangedMusic = false;
            if (_dayMusicId != null)
            {
                PlayMusic(_dayMusicId);
            }
        }

        /// <summary>バトルの曲を流す（MusicIds.Battle）。曲のファイルが無いあいだは、今の曲のまま。</summary>
        private void PlayBattleMusic(EventDef battleEvent)
        {
            if (_music != null)
            {
                _music.Play(MusicIds.Battle(battleEvent));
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
            var directory = SaveDirectory();
            _saves = new SaveFileRepository(directory);
            LoadLasting(directory);
            _random = new XorShiftRandom(_seed == 0 ? Random.Range(1, int.MaxValue) : _seed);

            while (true)
            {
                _returnToTitle = false;
                TitleChoice choice = null;
                yield return ShowTitle(c => choice = c);
                _saveSlot = choice.Slot;
                _record = new PlayRecord(directory, _saveSlot);
                var quitWithoutSaving = _record.HasUnsavedProgress;
                var continued = choice.Kind == TitleChoiceKind.Continue;
                if (continued && !TryLoad())
                {
                    yield return Message("セーブを読み込めませんでした。タイトルに戻ります。");
                    continue;
                }

                if (!continued)
                {
                    NewGame(choice.PlayerName);
                }

                // ブチ切りのあきの一言は、つづきからのときだけ（はじめからなら言わない。2026-12-07・本人）
                if (quitWithoutSaving && continued)
                {
                    _screen.SetHud(null);
                    yield return PlayDialogue(Talks.QuitTaunt(_random), _roomBackgroundId);
                }

                while (true)
                {
                    yield return Summer();
                    if (!_gameOver)
                    {
                        break;
                    }

                    yield return GameOver();
                    if (_returnToTitle) break;
                }

                _screen.SetHud(null);
                _screen.SetBackground(_roomBackgroundId);
                if (_returnToTitle)
                {
                    _screen.ClearStage();
                    continue;
                }
                PlayMusicOnce(MusicIds.Ending);
                yield return Message("夏休みが終わった。\n" + StatusSummary() + "\n（クリックでタイトルへ）");
                _record.FinishRun();
            }
        }

        /// <summary>タイトルを出して、つづきから／はじめからが決まるまで待つ。</summary>
        private IEnumerator ShowTitle(System.Action<TitleChoice> chosen)
        {
            var save = ReadSaveInfo(1);
            if (_title == null || SkipTitleForCapture())
            {
                chosen(new TitleChoice { Kind = save != null ? TitleChoiceKind.Continue : TitleChoiceKind.NewGame });
                yield break;
            }

            var fromMinigame = false;
            while (true)
            {
                TitleChoice choice = null;
                _screen.SetHud(null);
                _screen.SetScreenVisible(false);
                var minigames = (DebugShowAllMinigames ? _database.MinigameList : _lasting.PlayableMinigames(_database))
                    .Select(m => new KeyValuePair<string, string>(m.Id, m.Name)).ToList();
                _title.Open(save, _music, c => choice = c, minigames, fromMinigame, ReadSaveInfo(2));
                while (choice == null)
                {
                    yield return null;
                }

                _title.Hide();
                _screen.SetScreenVisible(true);
                if (choice.Kind != TitleChoiceKind.Minigame)
                {
                    chosen(choice);
                    yield break;
                }

                // タイトルから遊ぶミニゲーム（景品なし・日にちも進まない。handoff 52）
                _screen.ClearStage();
                _screen.SetBackground(MinigameBackgroundId);
                var game = new TanukiGame(_database.Minigame(choice.MinigameId), _screen.Art, _screen.OverlayRoot);
                yield return game.Run();
                fromMinigame = true;
            }
        }

        // ---- 周回しても消えない記録 ----

        private void LoadLasting(string directory)
        {
            _lastingPath = System.IO.Path.Combine(directory, "lasting.json");
            try
            {
                _lasting = Core.Save.LastingRecord.FromJson(System.IO.File.Exists(_lastingPath) ? System.IO.File.ReadAllText(_lastingPath) : null);
            }
            catch (System.Exception exception)
            {
                Debug.LogError("lasting.json を読めませんでした: " + exception.Message);
                _lasting = new Core.Save.LastingRecord();
            }
        }

        /// <summary>今の進み具合から、周回しても残すもの（遊んだミニゲーム）を取りこんで、増えていたら書く。</summary>
        private void AbsorbLasting()
        {
            if (_session == null || _lastingPath == null || !_lasting.Absorb(_session.Progress, _database))
            {
                return;
            }

            try
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(_lastingPath));
                System.IO.File.WriteAllText(_lastingPath, _lasting.ToJson());
            }
            catch (System.Exception exception)
            {
                Debug.LogError("lasting.json を書けませんでした: " + exception.Message);
            }
        }

        /// <summary>
        /// 会話の途中のミニゲーム（夏祭りのたぬきゲーム。handoff 49）：遊んで、作れたいちばん大きいちびで景品を入れる。
        /// 景品の経験値・好感度は、会話が終わってからイベントの結果と一緒に出す。
        /// </summary>
        private IEnumerator RunMinigame(DialogueNode node, DialoguePlayer player)
        {
            var def = _database.Minigame(node.Minigame);
            var game = new TanukiGame(def, _screen.Art, _screen.OverlayRoot);
            yield return game.Run();
            var result = player.FinishMinigame(def, game.Reached, _eventHeroine);
            if (result.Outcome != null)
            {
                _minigameOutcomes.Add(result.Outcome);
            }

            AbsorbLasting();
        }

        /// <summary>「つづきから」に出すセーブのあらまし。セーブが無い・読めないなら null。</summary>
        private TitleSaveInfo ReadSaveInfo(int slot)
        {
            if (!_saves.Exists(slot))
            {
                return null;
            }

            try
            {
                var progress = _saves.Load(slot);
                var levels = JankenRule.AllHands().Select(h => HandLabel(h) + progress.Stats[h].Level);
                return new TitleSaveInfo
                {
                    DateLabel = progress.Calendar.DateLabel,
                    PlayerName = progress.PlayerDisplayName,
                    Summary = "Lv " + string.Join("　", levels), // 例: Lv グー3　チョキ2　パー1（タイルの幅に1行で入るように短く）
                };
            }
            catch (System.Exception exception)
            {
                Debug.LogError("セーブデータを読めませんでした: " + exception.Message);
                return new TitleSaveInfo { Unreadable = true };
            }
        }

        /// <summary>
        /// 開発ビルドの自動撮影では、-jkc-title を付けないかぎりタイトルを飛ばす（前からの撮影の手順をそのまま使えるように）。
        /// 飛ばしたときは、セーブがあればつづきから、無ければ名前なしではじめから。
        /// </summary>
        private static bool SkipTitleForCapture()
        {
            if (!Debug.isDebugBuild)
            {
                return false;
            }

            var args = System.Environment.GetCommandLineArgs();
            return System.Array.IndexOf(args, "-jkc-capture") >= 0 && System.Array.IndexOf(args, "-jkc-title") < 0;
        }

        /// <summary>
        /// セーブと record.json の置き場所。開発ビルドの自動撮影（-jkc-capture）のときは、撮影のフォルダの中に分ける
        /// （ふだんのセーブを使わない・壊さない。-jkc-saves で場所を指定すれば、撮影どうしでセーブを引き継げる）。
        /// </summary>
        private static string SaveDirectory()
        {
            var args = System.Environment.GetCommandLineArgs();
            string capture = null;
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-jkc-saves")
                {
                    return args[i + 1];
                }

                if (args[i] == "-jkc-capture")
                {
                    capture = args[i + 1];
                }
            }

            return capture != null
                ? System.IO.Path.Combine(capture, "saves")
                : System.IO.Path.Combine(Application.persistentDataPath, "Saves");
        }

        /// <param name="playerName">名前入力で決めた名前（null なら「主人公」）。</param>
        private void NewGame(string playerName)
        {
            _session = new GameSession(_database, null, _random);
            _session.Progress.PlayerName = playerName;
            _screen.PlayerName = playerName;
            _resumeAtAction = false;
            _record.StartNewGame();
        }

        /// <summary>セーブから始める。読めなければ false（タイトルに戻る）。</summary>
        private bool TryLoad()
        {
            try
            {
                var progress = _saves.Load(_saveSlot);
                _session = new GameSession(_database, progress, _random);
                _session.ResumeAtAction();
                _screen.PlayerName = progress.PlayerName;
                _resumeAtAction = true;
                _record.MarkSaved();
                return true;
            }
            catch (System.Exception exception)
            {
                Debug.LogError("セーブデータを読めませんでした: " + exception.Message);
                return false;
            }
        }

        private bool TrySaveGame()
        {
            try
            {
                _saves.Save(_saveSlot, _session.Progress);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("セーブ失敗 " + _saveSlot + " " + exception.Message);
                return false;
            }
            _record.MarkSaved();
            AbsorbLasting();
            return true;
        }

        private IEnumerator ManualSave(string dateLabel)
        {
            _screen.ClearStage();
            _screen.SetBackground(_roomBackgroundId);
            var label = "セーブ " + _saveSlot;
            var previous = ReadSaveInfo(_saveSlot);
            if (previous?.Unreadable == true || (_record.HasRunSave && previous == null))
            {
                yield return Message("前の記録を確認できないため、保存を中止しました。");
                yield break;
            }
            if (!_record.HasRunSave && previous != null)
            {
                yield return Menu(Kinsoku.Apply(label + "（" + previous.PlayerName + "・" + previous.DateLabel +
                    "）を上書きする？"), new[] { "やめる", "上書きする" });
                if (_lastChoice != 1) yield break;
            }
            if (!TrySaveGame())
            {
                yield return Message("セーブできませんでした。空き容量や保存先を確認して、もう一度お試しください。");
                yield break;
            }
            yield return Menu(Kinsoku.Apply(label + " に保存しました。（" + dateLabel + "）"),
                new[] { "続ける", "タイトルに戻る", "ゲームを終了する" });
            if (_lastChoice == 2) TitleScreen.Quit();
            _returnToTitle = _lastChoice != 0;
        }

        // ---- ゲームオーバー ----

        /// <summary>ゲームオーバー → 最後のセーブを読む（無ければはじめから） → 反省会 → デスペナ。</summary>
        private IEnumerator GameOver()
        {
            _gameOver = false;
            _record.AddGameOver();
            var count = _record.GameOverCount;
            var lostProgress = _session.Progress;

            _screen.SetHud(null);
            _screen.SetBackground(_roomBackgroundId);
            var shown = false;
            PlayMusicOnce(MusicIds.GameOver);
            _screen.ShowGameOver("RSPトーナメント敗退", () => shown = true);
            while (!shown)
            {
                yield return null;
            }

            // 「はじめから」にしても前の周回のセーブは残っているので、この周回のセーブがあるときだけ戻る
            var hasSave = _record.HasRunSave;
            yield return PlayDialogue(Talks.Review(_database, lostProgress, _gameOverEnemyName, count, hasSave), _roomBackgroundId);

            if (hasSave && !TryLoad())
            {
                yield return Message("セーブを読み込めませんでした。タイトルに戻ります。");
                _returnToTitle = true;
                yield break;
            }
            if (hasSave)
            {
                var lines = DeathPenalty.Apply(_database, _session.Progress, count);
                if (lines.Count > 0)
                {
                    // ペナルティはセーブにも書いておく（やめて読み直せば元どおり、にならないように）
                    if (!TrySaveGame())
                    {
                        _record.MarkUnsaved();
                        lines.Add("ペナルティを保存できませんでした。日常画面でもう一度セーブしてください。");
                    }
                    lines.Insert(0, "ペナルティ：");
                    yield return Pages(new MessageLines(lines, SeIds.ExpDown));
                }
            }
            else
            {
                var gameOvers = count;
                NewGame(lostProgress.PlayerName);

                // はじめからでも、この周回のゲームオーバーの回数は引き継ぐ
                for (var i = 0; i < gameOvers; i++)
                {
                    _record.AddGameOver();
                }
            }
        }

        // ---- 1日 ----

        private IEnumerator Summer()
        {
            while (true)
            {
                var calendar = _session.Calendar;
                var dateLabel = calendar.DateLabel;
                _screen.SetHud(WeekdayColors.HudLabel(calendar)); // 土日は曜日の字に色
                // 日付の下の体力のゲージ（2026-12-09）。朝に今の値にそろえて、あとは「体力 -30」などの行を出すときに動かす
                StopPageSes();
                _screen.SyncStamina(_session.Progress.Stamina); // 開発ビルドでは、ずれていたらログに出す
                _screen.SetStamina(_session.Progress.Stamina, _session.Progress.StaminaMax);
                PlayMusic(MusicIds.Morning(calendar));

                // 出かける先が増えていたら知らせる（セーブを読んだ・やり直した最初は、今の状態を覚えるだけ）
                yield return AnnounceNewPlaces();

                if (_resumeAtAction)
                {
                    // セーブから始めた日：朝のイベントはもう済んでいる
                    _resumeAtAction = false;
                    yield return TakeAction(dateLabel);
                }
                else
                {
                    var start = _session.BeginDay();
                    _record.MarkUnsaved();
                    if (start.Event != null)
                    {
                        HideDailyAfterDateChange();
                        yield return PlayEvent(start.Event, _roomBackgroundId);
                    }

                    if (_gameOver)
                    {
                        yield break;
                    }

                    if (!start.SkipsAction)
                    {
                        yield return TakeAction(dateLabel);
                    }
                }

                if (_gameOver || _returnToTitle)
                {
                    yield break;
                }

                // 行動の終わりに、ゲージを本当の体力にそろえる（行に出なかった分で、ずれたままにしない）
                _screen.SyncStamina(_session.Progress.Stamina);
                PlayMusic(MusicIds.Night(calendar));
                var fromDate = calendar.Month + "/" + calendar.DayOfMonth;
                var fromWeekday = calendar.WeekdayLabel;
                var end = _session.EndDay();
                _record.MarkUnsaved();
                if (end.Event != null)
                {
                    // 行動のあとのイベントは夜（decisions.md「行動のあとのイベントは夜」）
                    HideDailyAfterDateChange();
                    yield return PlayEvent(end.Event, NightRoomBackgroundId);
                }

                if (_gameOver)
                {
                    yield break;
                }

                if (!end.HasNextDay)
                {
                    yield break;
                }

                // 日付が変わる（夜の部屋で寝る → 朝になって日付がめくれる）
                if (_daily != null)
                {
                    yield return _daily.PlayDateChange(fromDate, fromWeekday, _session.Calendar, _roomBackgroundId, NightRoomBackgroundId);
                    _dailyLeftShown = true;
                }
            }
        }

        private IEnumerator TakeAction(string dateLabel)
        {
            if (_daily == null)
            {
                yield return TakeActionWithMenu(dateLabel);
                yield break;
            }

            var first = true;
            while (true)
            {
                DailyChoice chosen = null;
                _screen.SetScreenVisible(false);
                _dailyLeftShown = false;
                _daily.Open(_session, _roomBackgroundId, first, c => chosen = c);
                first = false;
                while (chosen == null)
                {
                    yield return null;
                }

                // 出かける・ジャケッチは場面転換するので、日常の画面を出したまま写し取っておく
                if (_transition != null && !IsGym(chosen.Area) && (chosen.Kind == DailyChoiceKind.Jakecchi || chosen.Kind == DailyChoiceKind.Area ||
                                            chosen.Kind == DailyChoiceKind.Spot || chosen.Kind == DailyChoiceKind.Rest))
                {
                    yield return _transition.Capture();
                }

                _daily.Hide();
                _screen.SetScreenVisible(true);
                switch (chosen.Kind)
                {
                    case DailyChoiceKind.Status:
                        _screen.SetBackground(_roomBackgroundId);
                        yield return Message(StatusSummary());
                        continue;
                    case DailyChoiceKind.Jakecchi:
                        yield return OpenJakecchi();
                        continue;
                    case DailyChoiceKind.Affection:
                        _screen.SetBackground(_roomBackgroundId);
                        yield return Message(AffectionSummary());
                        continue;
                    case DailyChoiceKind.Lime:
                        yield return LimeCall(Talks.LimeHint(_session, _random));
                        continue;
                    case DailyChoiceKind.Date:
                    {
                        var heroine = chosen.Date.Heroine;
                        var invite = _session.InviteDate(heroine);
                        _screen.SetBackground(_roomBackgroundId);
                        if (!invite.NeedsSpotChoice)
                        {
                            // 誘ったときのイベント（断られた、など）。これで行動は終わり
                            _record.MarkUnsaved();
                            yield return PlayEvent(invite.Result, _roomBackgroundId, outgoingCall: true);
                            yield break;
                        }

                        // 電話はつないだまま、相手の「どこ行く？」のあとで行き先を選ぶ。
                        // 選んだら相手のひと言（CallEndDialogue）を聞いて、それから切る（2026-12-16・本人「電話しながら決めて、決まったら切る」。handoff 69）
                        if (invite.CallDialogue != null)
                        {
                            yield return LimeCall(invite.CallDialogue, keepCallOpen: true);
                        }

                        if (invite.Spots.Count == 0)
                        {
                            // 選べる行き先が無い（データの書きまちがい）。行動は使わずに戻る
                            yield return HangUpLimeCall();
                            continue;
                        }

                        var spots = invite.Spots;
                        var spotNames = spots.Select(s => PlainName(_database.Place(s.Place).Name)).ToList();
                        if (_screen.InCall)
                        {
                            yield return Menu(null, spotNames);
                            if (invite.CallEndDialogue != null)
                            {
                                yield return ContinueLimeCall(invite.CallEndDialogue);
                            }
                            else
                            {
                                yield return HangUpLimeCall();
                            }
                        }
                        else
                        {
                            _screen.SetBackground(_roomBackgroundId);
                            yield return Menu(SpeakerName(heroine) + "と、どこに行こう？", spotNames);
                        }

                        var place = _database.Place(spots[_lastChoice].Place);
                        _record.MarkUnsaved();
                        yield return PlayVisit(_session.GoOnDate(heroine, place.Id), place);
                        yield break;
                    }
                    case DailyChoiceKind.Rest:
                    {
                        // 休む（2026-12-08）：1日の行動を使って体力が戻る。河原へ行って、白い縁の枠の中で昼寝
                        _record.MarkUnsaved();
                        var rest = _session.Rest();
                        SePlayer.Play(SeIds.Scene);
                        _screen.ClearStage();
                        _screen.SetBackground(RestBackgroundId);
                        if (_transition != null)
                        {
                            yield return _transition.Dash();
                        }

                        var nap = GymTrainingLook.Nap();
                        yield return _screen.PlayTraining(nap);
                        var restLines = new MessageLines();
                        restLines.Add(nap.Message);
                        restLines.AddRange(StaminaLines(rest.StaminaChange));
                        yield return Pages(restLines);
                        yield break;
                    }
                    case DailyChoiceKind.Save:
                        _screen.SetBackground(_roomBackgroundId);
                        yield return ManualSave(dateLabel);
                        if (_returnToTitle) yield break;
                        continue;
                }

                // エリアでイベントが起きるときや、行き先が無いときは、エリアを選んだところで1行動が終わる
                var area = chosen.Area;
                _record.MarkUnsaved();
                var choice = _session.ChooseArea(area.Id);
                if (!choice.NeedsSpotChoice)
                {
                    yield return PlayVisit(choice.Result, area);
                    yield break;
                }

                if (chosen.Kind != DailyChoiceKind.Spot)
                {
                    _transition?.Release();
                    continue;
                }

                yield return PlayVisit(_session.Visit(chosen.Spot.Id), chosen.Spot);
                yield break;
            }
        }

        /// <summary>日常の画面が無いときの選び方（会話画面のメニュー）。</summary>
        private IEnumerator TakeActionWithMenu(string dateLabel)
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
            if (IsGym(place))
            {
                _transition?.Release();
                _screen.SetScreenVisible(true);
                _screen.ClearStage();
                _screen.SetBackground(background);
            }
            else
            {
                if (_transition != null && !_transition.IsHolding)
                {
                    yield return _transition.Capture();
                }
                SePlayer.Play(SeIds.Scene);
                _screen.SetScreenVisible(true);
                _screen.ClearStage();
                _screen.SetBackground(background);
                if (_transition != null)
                {
                    yield return _transition.Dash();
                }
            }

            // デートの小さいイベント（ルートの話ではないイベント。handoff 65）は、汎用のデートと同じ流れ（会話 → 好感度・経験値）
            if (result.Event != null && !(result.DateHeroine != null && result.RouteEvent == null && !result.HasBattle))
            {
                yield return PlayEvent(result, background);
                yield break;
            }

            _screen.SetBackground(background);

            // 汎用のデート（その子とその場所のイベントが無かった）・デートの小さいイベント
            if (result.DateHeroine != null)
            {
                yield return PlayDateOutcome(result, place, background);
                yield break;
            }

            // ジムのメニュー：白い縁の枠の中でちびが特訓 → 会話の欄に一言と、経験値・体力を1行ずつ
            // （decisions.md「ジムの特訓の演出」。2026-12-08・本人：真ん中の札はやめて、全部チャットに出す）
            var gym = GymTrainingLook.For(place.Id, place.Parent, place.Name);
            if (result.Training != null && gym != null)
            {
                yield return _screen.PlayTraining(gym);
                // 体力を払って経験値を得るので、体力の行が先（2026-12-09・本人）
                var gymLines = new MessageLines();
                gymLines.Add(gym.Message);
                gymLines.AddRange(StaminaLines(OwnStamina(result)));
                gymLines.AddRange(TrainingLines(new[] { result.Training }));
                yield return ShowResults(gymLines, result.LevelUps(),
                    UnlockLines(result.UnlockedWeapons, result.UnlockedAbilities, result.EventOutcome));
                yield break;
            }

            var lines = new MessageLines();
            lines.Add(place.Name + "で過ごした。");
            lines.AddRange(StaminaLines(OwnStamina(result)));
            if (result.Training != null)
            {
                lines.AddRange(TrainingLines(new[] { result.Training }));
            }

            yield return ShowResults(lines, result.LevelUps(),
                UnlockLines(result.UnlockedWeapons, result.UnlockedAbilities, result.EventOutcome));
        }

        /// <summary>
        /// 汎用のデート：会話（無ければ「〇〇と△△で楽しくすごした。」）→ 好感度と経験値（ジム・イベントと同じ書き方）。
        /// </summary>
        private IEnumerator PlayDateOutcome(VisitResult result, PlaceDef place, string background)
        {
            if (result.Dialogue != null)
            {
                yield return PlayDialogue(result.Dialogue, background);
                _screen.SetBackground(background);
            }
            else
            {
                // 会話の無いデート：短いお知らせの一言（2026-12-13。handoff 65「〈子〉と〈行き先〉で過ごした。」）
                yield return Message(SpeakerName(result.DateHeroine) + "と" + PlainName(place.Name) + "で過ごした。");
            }

            yield return ShowResults(OutcomeLines(result.EventOutcome), result.LevelUps(),
                UnlockLines(result.UnlockedWeapons, result.UnlockedAbilities, result.EventOutcome));
        }

        // ---- イベント・バトル ----

        /// <param name="outgoingCall">会話の電話を、主人公からかける電話として流す（デートに誘ったときのイベント）。</param>
        private IEnumerator PlayEvent(VisitResult result, string background, bool outgoingCall = false)
        {
            _eventHeroine = result.Event?.Heroine;
            _minigameOutcomes.Clear();
            if (result.HasDialogue)
            {
                yield return PlayDialogue(result.Dialogue, background, outgoingCall, keepMusic: result.HasBattle);
            }

            // 会話の途中で背景が変わったら（プロローグの雨 → 夜のデンキ街など）、そのあとのお知らせとバトルもその背景で
            background = _screen.CurrentBackgroundId ?? background;

            // 選んだ答えで、その場で対戦が続くとき（るいをかばう・めあを返さない）は、会話がそのまま対戦の会話につながるので、
            // この会話で上がった分は対戦のあと、対戦のごほうびと一緒に出す（2026-12-16。handoff 69 の確認で、会話の途中に割りこんでいた）
            var followUp = result.HasBattle ? null : _session.StartFollowUpBattle(result);

            // バトルが続くときは、イベントの体力の分はバトルのあと、経験値と一緒に出す（2026-12-09・本人）
            // 出かけた先の体力の分（行き先でイベントが起きたとき。これを出さないとゲージだけずれて、次の朝に急に戻っていた）
            var ownStamina = OwnStamina(result);
            var staminaNow = !result.HasBattle && followUp == null;
            var expLines = OutcomeLines(result.EventOutcome, includeStamina: staminaNow, extraStamina: staminaNow ? ownStamina : 0);
            var unlockLines = UnlockLines(result.UnlockedWeapons, result.UnlockedAbilities, result.EventOutcome);

            // 会話の途中のミニゲームの景品（2026-12-11）
            var levelUps = result.LevelUps();
            foreach (var prize in _minigameOutcomes)
            {
                expLines.AddRange(OutcomeLines(prize, includeStamina: false));
                levelUps = LevelUpSummary.Merge(levelUps, prize.LevelUps());
            }

            _minigameOutcomes.Clear();
            if (followUp != null)
            {
                // 選択結果を見て、日常画面や夜の予定に戻る前にその場で対戦する。この会話の分は対戦のあとに出す
                _carriedStamina = (result.EventOutcome?.StaminaChange ?? 0) + ownStamina;
                _carriedLines = expLines;
                _carriedUnlocks = unlockLines;
                _pendingLevelUps.AddRange(levelUps);
                yield return PlayEvent(followUp, background);

                // 対戦が無かったとき（データの書きまちがい）は、ここで出す
                yield return ShowCarriedResults(background);
                yield break;
            }

            if (expLines.Count + unlockLines.Count > 0)
            {
                _screen.SetBackground(background);
            }

            // バトルが続くときは、レベルアップはバトルのごほうびのあとにまとめて出す
            yield return ShowResults(expLines, levelUps, unlockLines, deferLevelUps: result.HasBattle);

            if (result.HasBattle)
            {
                yield return PlayBattles(result, background);
            }

            // バトルのあとの会話の選択肢などで上がった分
            yield return FlushLevelUps();

            // イベントで出かける先が増えたら、その場で知らせる
            yield return AnnounceNewPlaces();
        }

        private IEnumerator PlayBattles(VisitResult result, string background)
        {
            var enemies = result.BattleEnemyIds;
            var record = new BattleRecord();
            var won = true;
            // ほかのキャラを操作するバトル（なーちゃんの駅前カップ。イベントの "playAs"）：
            // プレイヤーはそのキャラで戦い、相手の "player" は今の主人公（ジャケッチの編成）
            var playAs = result.PlayAsEnemyId;
            if (playAs != null)
            {
                yield return Pages(Announcement("ここからは、" + _database.Enemy(playAs).Name + "を操作します"));
            }

            for (var i = 0; i < enemies.Count; i++)
            {
                var opponentIsPlayer = enemies[i] == GameDatabase.PlayerAsEnemyId;
                var enemyName = BattleEnemyName(enemies[i]);
                _screen.SetBackground(background);
                var round = enemies.Count > 1
                    ? (i == enemies.Count - 1 ? "―― 決勝 ――\n" : "―― " + (i + 1) + "回戦 ――\n")
                    : string.Empty;
                yield return Message(round + enemyName + "とジャンブレ！");

                var finished = false;
                var roundWon = false;
                _screen.SetScreenVisible(false);
                PlayBattleMusic(result.Event); // 大会の連戦では同じ曲が続く（同じ曲なら流し直さない）
                _battle.Begin(
                    _database,
                    playAs != null ? _database.BuildEnemyFighter(playAs) : PlayerLoadout.BuildFighter(_database, _session.Progress),
                    enemies[i],
                    _random,
                    background,
                    (w, _) =>
                    {
                        roundWon = w;
                        finished = true;
                    },
                    record,
                    canFlee: enemies.Count == 1, // 大会（連戦）の試合では逃げられない
                    flags: _session.Progress.Flags,
                    guide: i == 0 ? result.Event?.BattleGuide : null, // チュートリアルの案内は最初の試合だけ
                    playAsEnemyId: playAs,
                    opponent: opponentIsPlayer ? PlayerLoadout.BuildFighter(_database, _session.Progress) : null);
                while (!finished)
                {
                    yield return null;
                }

                _screen.SetScreenVisible(true);
                if (!roundWon)
                {
                    _gameOverEnemyName = enemyName;
                    won = false;
                    break;
                }
            }

            // バトルが終わったら、その日の曲に戻す
            _dialogueChangedMusic = false;
            if (_dayMusicId != null)
            {
                PlayMusic(_dayMusicId);
            }

            var finish = _session.FinishBattle(result, won, record.TopHand);
            if (!won && result.Event != null && (result.Event.GameOverOnLose || DevAnyLossIsGameOver))
            {
                _gameOver = true;
            }
            var lines = new MessageLines();
            lines.Add(won ? "勝った！" : "負けた……");
            lines.AddRange(OutcomeLines(finish.Outcome, extraStamina: (result.EventOutcome?.StaminaChange ?? 0) + OwnStamina(result) + _carriedStamina));

            // その場の対戦の前の会話で上がった分も、ここで一緒に出す
            var unlocks = UnlockLines(finish.UnlockedWeapons, finish.UnlockedAbilities, finish.Outcome);
            if (_carriedLines != null)
            {
                lines.AddRange(_carriedLines);
                unlocks.AddRange(_carriedUnlocks);
                _carriedLines = null;
                _carriedUnlocks = null;
            }

            _carriedStamina = 0;
            _screen.SetBackground(background);
            yield return ShowResults(lines, finish.LevelUps(), unlocks);

            if (finish.Dialogue != null)
            {
                yield return PlayDialogue(finish.Dialogue, background);
            }

            // 勝ったら続けて別の対戦が起きる（イベントの winFollowUpBattle。峠で小山に勝ったら宇宙人戦。handoff 77）
            if (finish.FollowUp != null)
            {
                yield return PlayEvent(finish.FollowUp, background);
            }
        }

        /// <summary>その場の対戦の前の会話で上がった分（対戦のごほうびと一緒に出すまで持っておく）。</summary>
        private MessageLines _carriedLines;
        private MessageLines _carriedUnlocks;
        private int _carriedStamina;

        /// <summary>持っておいた分がまだ出ていなければ出す（その場の対戦が無かったとき）。</summary>
        private IEnumerator ShowCarriedResults(string background)
        {
            if (_carriedLines == null)
            {
                yield break;
            }

            var lines = _carriedLines;
            var unlocks = _carriedUnlocks;
            lines.AddRange(StaminaLines(_carriedStamina));
            _carriedLines = null;
            _carriedUnlocks = null;
            _carriedStamina = 0;
            _screen.SetBackground(background);
            yield return ShowResults(lines, null, unlocks);
        }

        /// <summary>バトルの相手の名前。"player"（主人公が相手）なら主人公の名前。</summary>
        private string BattleEnemyName(string enemyId)
        {
            return enemyId == GameDatabase.PlayerAsEnemyId
                ? _session.Progress.PlayerDisplayName
                : _database.Enemy(enemyId).Name;
        }

        // ---- ジャケッチ ----

        /// <summary>
        /// ジャケッチを開く・閉じる音（開く se_jakecchi_open、閉じる se_jakecchi_close）。
        /// 無いあいだは se_jakecchi、それも無ければ場面転換の音で代わりにする。
        /// </summary>
        private static void PlayJakecchiSe(bool open)
        {
            var id = open ? SeIds.JakecchiOpen : SeIds.JakecchiClose;
            SePlayer.Play(SePlayer.Has(id) ? id : SePlayer.Has(SeIds.Jakecchi) ? SeIds.Jakecchi : SeIds.Scene);
        }

        /// <summary>ジャケッチ（アーツとチャームの付け替え）を開いて、とじるまで待つ。</summary>
        private IEnumerator OpenJakecchi()
        {
            return OpenJakecchi(_database, _session.Progress, null);
        }

        /// <summary>ジャケッチを開いて、とじるまで待つ。guide があれば案内つき（全部済むまでとじられない）。</summary>
        private IEnumerator OpenJakecchi(GameDatabase database, GameProgress progress, IReadOnlyList<JakecchiGuideStep> guide)
        {
            if (_jakecchi == null)
            {
                yield return Message("ジャケッチの画面がありません（Main シーンを作り直してください）。");
                yield break;
            }

            // ジャケッチを開く・閉じる：ジャケッチのノイズ。今の画面を写し取り、その下で切り替えてから乱して消す
            if (_transition != null && !_transition.IsHolding)
            {
                yield return _transition.Capture();
            }

            var closed = false;
            PlayJakecchiSe(true);
            _screen.SetScreenVisible(false);
            _jakecchi.StaysVisibleOnClose = _transition != null;
            if (guide != null && guide.Count > 0)
            {
                _jakecchi.OpenGuided(database, progress, guide, _screen.Art, () => closed = true);
            }
            else
            {
                _jakecchi.Open(database, progress, () => closed = true);
            }
            if (_transition != null)
            {
                yield return _transition.Noise();
            }

            while (!closed)
            {
                yield return null;
            }

            // 閉じるとき：ジャケッチを写し取ってから隠す。ノイズは、戻った先（日常の画面）が出たあとも続ける
            if (_transition != null)
            {
                yield return _transition.Capture();
            }

            _jakecchi.HideScreen();
            PlayJakecchiSe(false);
            _screen.SetScreenVisible(true);
            if (_transition != null)
            {
                _transition.Noise();
            }
        }

        // ---- 表示する文 ----

        private string StatusSummary()
        {
            var progress = _session.Progress;
            var stats = progress.Stats;
            var lines = new List<string>();
            var hands = JankenRule.AllHands()
                .Select(h => HandLabel(h) + " Lv" + stats[h].Level + " 攻撃力 " + stats[h].Attack);
            lines.Add(string.Join("　", hands));

            var deck = PlayerLoadout.Build(_database, progress);
            lines.Add("最大HP " + stats.MaxHp + "　メモリ " + deck.TotalCost + " / " + stats.CostCapacity + "　会心 " + stats.Critical + "%" +
                      "　チャーム " + (deck.Ability != null ? deck.Ability.Name : "なし"));

            var hearts = progress.KnownHeroines()
                .OrderBy(id => id, System.StringComparer.Ordinal)
                .Select(id => (_database.SpeakerName(id) ?? id) + " " + progress.AffectionOf(id))
                .ToList();
            if (hearts.Count > 0)
            {
                lines.Add("好感度　" + string.Join("　", hearts));
            }

            return string.Join("\n", lines);
        }

        /// <summary>知り合った子の好感度（仮。画面ができるまでは文で出す）。</summary>
        private string AffectionSummary()
        {
            var progress = _session.Progress;
            var max = progress.Calendar.Rules.AffectionMax;
            var lines = progress.KnownHeroines()
                .OrderBy(id => id, System.StringComparer.Ordinal)
                .Select(id =>
                {
                    var value = progress.AffectionOf(id);
                    var filled = Mathf.Clamp(Mathf.RoundToInt(value * 10f / max), 0, 10);
                    return (_database.SpeakerName(id) ?? id) + "　" + new string('♥', filled) + new string('♡', 10 - filled) + "　" + value;
                })
                .ToList();
            return lines.Count > 0 ? "好感度\n" + string.Join("\n", lines) : "まだ、好感度が分かる相手はいない。";
        }

        /// <param name="includeStamina">false なら体力の行を出さない（バトルの前。バトルのあとにまとめて出す）。</param>
        /// <param name="extraStamina">体力の行に足す分（バトルの前のイベントで変わった分を、バトルのあとに出すとき）。</param>
        private MessageLines OutcomeLines(EventOutcome outcome, bool includeStamina = true, int extraStamina = 0)
        {
            var lines = new MessageLines();
            if (outcome == null)
            {
                lines.AddRange(StaminaLines(extraStamina));
                return lines;
            }

            // 体力（2026-12-08）。イベント・バトルの勝ち負け・会話の選択肢の分。
            // 体力を使って経験値を得るので、経験値より先に出す（2026-12-09・本人）
            if (includeStamina)
            {
                lines.AddRange(StaminaLines(outcome.StaminaChange + extraStamina));
            }

            lines.AddRange(TrainingLines(outcome.TrainingResults));
            foreach (var pair in outcome.AffectionChanges)
            {
                if (pair.Value != 0)
                {
                    // 手に入れる・上がるものの音は、経験値・アーツ・チャーム・好感度でみんな同じ（2026-12-07・本人）
                    lines.Add((_database.SpeakerName(pair.Key) ?? pair.Key) + "の好感度 " +
                              (pair.Value > 0 ? "+" : string.Empty) + pair.Value, pair.Value > 0 ? SeIds.ExpUp : SeIds.ExpDown);
                }
            }

            // 「好感度に〇〇が追加されました」のお知らせは出さない（2026-12-13・本人。handoff 67）

            return lines;
        }

        /// <summary>
        /// 特訓・イベントで上がった分を、1つずつ1行にする（2026-12-08・本人「改行して見やすく」）：
        /// 「グー 経験値 +9」「会心 +1」「メモリ上限 +1」、ほかの手に入った経験値は同じ量の手をまとめて「チョキ・パー 経験値 +2」。
        /// </summary>
        private static MessageLines TrainingLines(IEnumerable<TrainingResult> results)
        {
            var lines = new MessageLines();
            foreach (var t in results)
            {
                var hand = t.Hand.HasValue ? HandLabel(t.Hand.Value) + " " : string.Empty;
                AddGain(lines, hand + "経験値", t.ExpGained);
                // 会心・メモリはレベルが上がったときだけ入る（handoff 35）。ほかの手のレベルが上がった分も足して1行にする
                AddGain(lines, "会心", t.CriticalGained + t.SideResults.Sum(r => r.CriticalGained));
                AddGain(lines, "メモリ上限", t.CostGained + t.SideResults.Sum(r => r.CostGained));
                foreach (var group in t.SideResults
                             .Where(r => r.Hand.HasValue && r.ExpGained != 0)
                             .GroupBy(r => r.ExpGained))
                {
                    AddGain(lines, string.Join("・", group.Select(r => HandLabel(r.Hand.Value))) + " 経験値", group.Key);
                }

                // レベルが上がったことは文にせず、行動の終わりのレベルアップの演出で出す（2026-12-07）
            }

            return lines;
        }

        /// <summary>「〇〇 +N」の行（増えたら青と se_exp_up、減ったら赤と se_exp_down。0 なら何も出さない）。</summary>
        private static void AddGain(MessageLines lines, string label, int value)
        {
            if (value != 0)
            {
                lines.Add(label + " " + Signed(value), value > 0 ? SeIds.ExpUp : SeIds.ExpDown);
            }
        }

        /// <summary>
        /// 行動の結果を出す：経験値の文 → レベルアップの演出 → 覚えたアーツ・手に入れたチャームの文（decisions.md「レベルアップの演出」）。
        /// deferLevelUps なら、上がった手は覚えておくだけで、あとの <see cref="FlushLevelUps"/>（バトルのごほうびのあとなど）でまとめて出す。
        /// </summary>
        private IEnumerator ShowResults(MessageLines expLines, IEnumerable<HandLevelUp> levelUps, MessageLines unlockLines, bool deferLevelUps = false)
        {
            if (levelUps != null)
            {
                _pendingLevelUps.AddRange(levelUps);
            }

            if (deferLevelUps)
            {
                expLines.AddRange(unlockLines);
                if (expLines.Count > 0)
                {
                    yield return Pages(expLines);
                }

                yield break;
            }

            if (expLines.Count > 0)
            {
                yield return Pages(expLines);
            }

            yield return FlushLevelUps();
            if (unlockLines.Count > 0)
            {
                yield return Pages(unlockLines);
            }
        }

        /// <summary>この行動でまだ出していないレベルアップ（会話の選択肢の分も）を、手ごとにまとめて1回だけ出す。</summary>
        private IEnumerator FlushLevelUps()
        {
            _pendingLevelUps.AddRange(_screen.TakeChoiceLevelUps());
            var ups = LevelUpSummary.Merge(_pendingLevelUps);
            _pendingLevelUps.Clear();
            if (ups.Count > 0)
            {
                yield return _screen.PlayLevelUp(ups);
            }
        }

        private static string Signed(int value) => (value > 0 ? "+" : string.Empty) + value;

        /// <summary>「体力 -10」の行（増えたら青と se_exp_up、減ったら赤と se_exp_down。0 なら何も出さない）。</summary>
        private static MessageLines StaminaLines(int change)
        {
            var lines = new MessageLines();
            if (change != 0)
            {
                lines.Add("体力 " + Signed(change), change > 0 ? SeIds.StaminaUp : SeIds.StaminaDown, change);
            }

            return lines;
        }

        /// <summary>行動そのもので変わった体力（ジムで払った・休んだ分）。イベントの分は OutcomeLines で出す。</summary>
        private static int OwnStamina(VisitResult result)
        {
            return result.StaminaChange - (result.EventOutcome?.StaminaChange ?? 0);
        }

        /// <summary>
        /// 手に入れたアーツ・チャームのお知らせ。イベントでもらったアーツ（outcome の GrantedWeaponIds）は、
        /// アーツチップをもらってその場でジャケッチにかざした、という形で出す（チップは持ち物に残らない）。
        /// </summary>
        private MessageLines UnlockLines(IEnumerable<WeaponDef> weapons, IEnumerable<AbilityDef> abilities, EventOutcome outcome)
        {
            var lines = new MessageLines();
            foreach (var weapon in weapons)
            {
                if (outcome != null && outcome.GrantedWeaponIds.Contains(weapon.Id))
                {
                    lines.Add("アーツチップをもらった！　ジャケッチにかざした……", SeIds.ExpUp);
                }

                lines.Add(weapon.Name + " を覚えた！", SeIds.ExpUp);
            }

            foreach (var ability in abilities)
            {
                // 会話の中（ジャケッチの案内の前）でもう出したものは出さない（2026-12-09）
                if (_screen.TakeAnnouncedAbility(ability.Id))
                {
                    continue;
                }

                // 何をもらったかは名前だけ。効き目はジャケッチの一覧で見る楽しみに取っておく（2026-12-08・本人）
                lines.Add("チャーム『" + ability.Name + "』を手に入れた！", SeIds.ExpUp, charm: ability.Id);
            }

            // 好感度70でチャームが進化した（2026-12-11。handoff 48）：もとの絵が光って、進化したほうに変わる
            if (outcome != null)
            {
                foreach (var pair in outcome.EvolvedAbilities)
                {
                    var evolved = _database.Ability(pair.Value);
                    if (pair.Key == null)
                    {
                        lines.Add("チャーム『" + evolved.Name + "』を手に入れた！", SeIds.ExpUp, charm: evolved.Id);
                        continue;
                    }

                    lines.Add("チャーム『" + _database.Ability(pair.Key).Name + "』が『" + evolved.Name + "』に進化した！",
                        SeIds.ExpUp, charm: evolved.Id, evolvedFrom: pair.Key);
                }
            }

            return lines;
        }

        private string SpeakerName(string characterId)
        {
            return _database.SpeakerName(characterId) ?? characterId;
        }

        /// <summary>「駅前広場（野良試合）」→「駅前広場」。</summary>
        private static string PlainName(string name)
        {
            var index = name.IndexOf('（');
            return index > 0 ? name.Substring(0, index) : name;
        }

        private static string TrainsLabel(PlaceDef place)
        {
            return place.TrainsHand.HasValue ? "（" + HandLabel(place.TrainsHand.Value) + "）" : string.Empty;
        }

        private static bool IsGym(PlaceDef place) => place?.Id == "training" || place?.Parent == "training";

        private string BackgroundOf(PlaceDef place)
        {
            if (place == null || IsGym(place))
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

        /// <summary>
        /// LIME であきに電話する（かける電話）。会話画面がスマホの枠を出して「発信中…」で呼び出し、少しで相手が出る。
        /// 会話が終わったら電話が切れて、「通話終了」の枠がしまわれるまで待つ。
        /// </summary>
        /// <param name="keepCallOpen">
        /// 会話が終わっても電話を切らない（デートの行き先を電話のまま選ぶ。handoff 69）。
        /// そのあと <see cref="ContinueLimeCall"/> か <see cref="HangUpLimeCall"/> で切る。
        /// </param>
        private IEnumerator LimeCall(DialogueDef dialogue, bool keepCallOpen = false)
        {
            var finished = false;
            _screen.Play(_database, _session.CreateDialoguePlayer(dialogue), _roomBackgroundId, () => finished = true, outgoingCall: true,
                keepCallOpen: keepCallOpen);
            while (!finished || (_screen.IsPhoneShowing && !_screen.InCall))
            {
                yield return null;
            }

            if (!_screen.InCall)
            {
                RestoreDayMusicAfterDialogue();
            }
        }

        /// <summary>つないだままの電話で続きの会話を流して、電話を切る（「通話終了」の枠がしまわれるまで待つ）。</summary>
        private IEnumerator ContinueLimeCall(DialogueDef dialogue)
        {
            var finished = false;
            _screen.ContinueCall(_session.CreateDialoguePlayer(dialogue), () => finished = true);
            while (!finished || _screen.IsPhoneShowing)
            {
                yield return null;
            }

            RestoreDayMusicAfterDialogue();
        }

        /// <summary>つないだままの電話を切る（「通話終了」の枠がしまわれるまで待つ）。</summary>
        private IEnumerator HangUpLimeCall()
        {
            _screen.HangUpCall();
            while (_screen.IsPhoneShowing)
            {
                yield return null;
            }

            RestoreDayMusicAfterDialogue();
        }

        /// <param name="keepMusic">会話で変わった曲をそのままにする（会話のあとにバトルが続くとき。バトルの曲が受け持つ）。</param>
        private IEnumerator PlayDialogue(DialogueDef dialogue, string background, bool outgoingCall = false, bool keepMusic = false)
        {
            var finished = false;
            _screen.Play(_database, _session.CreateDialoguePlayer(dialogue), background, () => finished = true, outgoingCall);

            // 通話中のまま終わったら、「通話終了」の枠がしまわれるまで待つ
            while (!finished || _screen.IsPhoneShowing)
            {
                yield return null;
            }

            // 会話が終わったら、その日の曲に戻す（会話の途中で曲が変わったときだけ）
            if (!keepMusic)
            {
                RestoreDayMusicAfterDialogue();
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

        /// <summary>
        /// 行が多いときは、何ページかに分けて出す。ページを出すときに、そのページの行に付いた効果音を、
        /// 行の順に <see cref="PageSeInterval"/> 秒ずつずらして全部鳴らす（同じ音が続くときは1回。2026-12-13・本人「ピロン → ブブー」。handoff 67）。
        /// </summary>
        private IEnumerator Pages(MessageLines lines)
        {
            for (var i = 0; i < lines.Count; i += LinesPerPage)
            {
                var count = Mathf.Min(LinesPerPage, lines.Count - i);
                StopPageSes();

                // 行の音を順に鳴らし、「体力 -30」の行の音（ブブー）と同時に左上のゲージを動かす（handoff 69）
                _pageSeRoutine = StartCoroutine(PlayInTurn(lines.PageSteps(i, count)));
                var clicked = false;
                _screen.ShowSystemMessage(string.Join("\n", Enumerable.Range(i, count).Select(lines.Colored)), () => clicked = true);

                // チャームを手に入れた・進化した行があるページは、白い縁の枠にチャームの絵を出す（handoff 48・62）
                var charm = lines.PageCharm(i, count, out var evolvedFrom);
                if (charm != null)
                {
                    _screen.ShowCharmPicture(charm, evolvedFrom);
                }

                while (!clicked)
                {
                    yield return null;
                }

                _screen.HideCharmPicture();
            }
        }

        private const float PageSeInterval = 0.3f;

        /// <summary>
        /// 減ったときの音（ブブー。0.5 秒）の前後は、間を長くあける。上がったときの音（1.5 秒）と重なると
        /// ブブーが聞こえなかった（2026-12-16・本人「ブブーがまだ聞こえないかも」。handoff 69）。
        /// </summary>
        private const float PageSeDownInterval = 0.6f;

        private Coroutine _pageSeRoutine;

        /// <summary>まだ動かしていない体力の分（次のページへ早く進んだら、すぐ動かす）。</summary>
        private int _pageStaminaLeft;

        private IEnumerator PlayInTurn(List<(string Se, int Stamina)> steps)
        {
            _pageStaminaLeft = steps.Sum(s => s.Stamina);
            for (var i = 0; i < steps.Count; i++)
            {
                if (i > 0)
                {
                    var down = steps[i - 1].Se == SeIds.ExpDown || steps[i].Se == SeIds.ExpDown;
                    yield return new WaitForSecondsRealtime(down ? PageSeDownInterval : PageSeInterval);
                }

                if (steps[i].Se != null)
                {
                    SePlayer.Play(steps[i].Se);
                }

                if (steps[i].Stamina != 0)
                {
                    _pageStaminaLeft -= steps[i].Stamina;
                    _screen.ChangeStamina(steps[i].Stamina);
                }
            }

            _pageSeRoutine = null;
        }

        /// <summary>前のページの音を止める。まだ動かしていない体力の分は、ここでゲージに入れる。</summary>
        private void StopPageSes()
        {
            if (_pageSeRoutine != null)
            {
                StopCoroutine(_pageSeRoutine);
                _pageSeRoutine = null;
            }

            if (_pageStaminaLeft != 0)
            {
                _screen.ChangeStamina(_pageStaminaLeft);
                _pageStaminaLeft = 0;
            }
        }

        /// <summary>お知らせの文の行と、その行を出すときの効果音（無ければ null）。</summary>
        private sealed class MessageLines
        {
            private const string GainColor = "#7CC8FF";
            private const string LossColor = "#FF7A7A";
            private const string AnnounceColor = "#4CD66A";

            public readonly List<string> Texts = new List<string>();
            private readonly List<string> _ses = new List<string>();
            private readonly List<int> _stamina = new List<int>();
            private readonly List<string> _charms = new List<string>();
            private readonly List<string> _evolvedFrom = new List<string>();

            public MessageLines()
            {
            }

            public MessageLines(IEnumerable<string> texts, string se)
            {
                foreach (var text in texts)
                {
                    Add(text, se);
                }
            }

            public int Count => Texts.Count;

            /// <summary>
            /// その行を、効果音の種類で色を付けて返す（2026-12-08・本人）：手に入れた・上がった（se_exp_up）は青、
            /// 失った・下がった（se_exp_down）は赤、アナウンス（se_notice）は緑。禁則はここで先に通す（色のタグを入れると画面では通さないため）。
            /// </summary>
            public string Colored(int index)
            {
                var text = Kinsoku.Apply(Texts[index]);
                var color = _ses[index] == SeIds.ExpUp ? GainColor
                    : _ses[index] == SeIds.ExpDown ? LossColor
                    : _ses[index] == SeIds.Notice ? AnnounceColor
                    : null;
                return color == null ? text : "<color=" + color + ">" + text + "</color>";
            }

            /// <param name="stamina">その行で変わった体力（行を出すときに、左上のゲージをその分動かす）。</param>
            /// <param name="charm">その行で手に入れたチャームの id（白い縁の枠に絵を出す）。</param>
            /// <param name="evolvedFrom">進化したときの、もとのチャームの id。</param>
            public void Add(string text, string se = null, int stamina = 0, string charm = null, string evolvedFrom = null)
            {
                Texts.Add(text);
                _ses.Add(se);
                _stamina.Add(stamina);
                _charms.Add(charm);
                _evolvedFrom.Add(evolvedFrom);
            }

            public void AddRange(MessageLines other)
            {
                Texts.AddRange(other.Texts);
                _ses.AddRange(other._ses);
                _stamina.AddRange(other._stamina);
                _charms.AddRange(other._charms);
                _evolvedFrom.AddRange(other._evolvedFrom);
            }

            /// <summary>そのページで最初に手に入れたチャーム（無ければ null）。</summary>
            public string PageCharm(int start, int count, out string evolvedFrom)
            {
                for (var i = start; i < start + count; i++)
                {
                    if (_charms[i] != null)
                    {
                        evolvedFrom = _evolvedFrom[i];
                        return _charms[i];
                    }
                }

                evolvedFrom = null;
                return null;
            }

            /// <summary>
            /// そのページの行の効果音と体力の変わり目を、行の順に（同じ音が続くときは1回にまとめ、体力は足す）。
            /// 体力の行は、その行の音と同時にゲージを動かす。
            /// </summary>
            public List<(string Se, int Stamina)> PageSteps(int start, int count)
            {
                var list = new List<(string Se, int Stamina)>();
                for (var i = start; i < start + count; i++)
                {
                    var se = _ses[i];
                    var stamina = _stamina[i];
                    if (se == null && stamina == 0)
                    {
                        continue;
                    }

                    if (list.Count > 0 && list[list.Count - 1].Se == se)
                    {
                        list[list.Count - 1] = (se, list[list.Count - 1].Stamina + stamina);
                    }
                    else
                    {
                        list.Add((se, stamina));
                    }
                }

                return list;
            }
        }

        /// <summary>
        /// アナウンス（2026-12-08・本人）：ゲームからのお知らせは、かっこ書きで、ピンポーン（se_notice）を鳴らして緑の字で出す。
        /// </summary>
        private static MessageLines Announcement(params string[] texts)
        {
            return new MessageLines(texts.Select(t => "（" + t + "）"), SeIds.Notice);
        }

        private GameSession _placesSession;
        private HashSet<string> _openPlaces;

        /// <summary>
        /// フラグで行けるようになった出かける先（places.json の requiredFlags を満たし、forbiddenFlags に当たらない）が増えていたら、
        /// 「（出かける先に『峠』が追加されました）」と知らせる。日や時間帯で閉まっているかは見ない。
        /// セーブを読んだ・やり直したあとの最初は、今の状態を覚えるだけ。
        /// </summary>
        private IEnumerator AnnounceNewPlaces()
        {
            if (_session == null)
            {
                yield break;
            }

            var open = new HashSet<string>(_database.PlaceList
                .Where(p => !p.DateOnly && p.RequiredFlags != null && p.RequiredFlags.Count > 0 && FlagsOpen(p))
                .Select(p => p.Id));
            if (_placesSession != _session || _openPlaces == null)
            {
                _placesSession = _session;
                _openPlaces = open;
                yield break;
            }

            var added = _database.PlaceList.Where(p => open.Contains(p.Id) && !_openPlaces.Contains(p.Id)).ToList();
            _openPlaces = open;
            if (added.Count == 0)
            {
                yield break;
            }

            // 同じところに増えた分は1行にまとめる（2026-12-09・本人「どことどこが追加されました、でいいよ」）
            var texts = added
                .GroupBy(p => p.IsArea ? null : _database.PlaceList.FirstOrDefault(a => a.Id == p.Parent))
                .Select(group =>
                {
                    var names = JoinNames(group.Select(p => "『" + PlainName(p.Name) + "』").ToList());
                    return group.Key != null
                        ? "出かける先の" + PlainName(group.Key.Name) + "に" + names + "が追加されました"
                        : "出かける先に" + names + "が追加されました";
                }).ToArray();
            HideDailyAfterDateChange();
            yield return Pages(Announcement(texts));
        }

        /// <summary>日付が変わる演出のあと、朝の部屋を出したままにしているか（<see cref="DailyScreen.PlayDateChange"/>）。</summary>
        private bool _dailyLeftShown;

        /// <summary>
        /// 日付が変わる演出のあとに出したままの朝の部屋を、会話を出す前に隠す。
        /// 下の会話の画面は前の日のイベントの場面のままなので、朝の部屋にして、立ち絵と文の欄をしまっておく（2026-12-13。handoff 67）。
        /// </summary>
        private void HideDailyAfterDateChange()
        {
            if (!_dailyLeftShown)
            {
                return;
            }

            _dailyLeftShown = false;
            _screen.ClearStage();
            _screen.SetBackground(_roomBackgroundId);
            _daily?.Hide();
            _screen.SetScreenVisible(true);
        }

        /// <summary>「A」「AとB」「A、BとC」。</summary>
        private static string JoinNames(IReadOnlyList<string> names)
        {
            if (names.Count <= 1)
            {
                return names.Count == 1 ? names[0] : string.Empty;
            }

            return string.Join("、", names.Take(names.Count - 1)) + "と" + names[names.Count - 1];
        }

        private bool FlagsOpen(PlaceDef place)
        {
            var flags = _session.Progress.Flags;
            return place.RequiredFlags.All(flags.Contains) &&
                   (place.ForbiddenFlags == null || !place.ForbiddenFlags.Any(flags.Contains));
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

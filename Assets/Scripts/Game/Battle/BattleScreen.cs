using System;
using System.Collections;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Text;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Battle
{
    /// <summary>
    /// バトル画面（UI Toolkit）。構造は BattleScreen.uxml、見た目は BattleScreen.uss。
    ///
    /// 下のメニューは左から「コマンド → 手 → 技 → 技の詳細」。左で選ぶと、その右の列が出てくる
    /// （まだ選んでいない先の列は出さない）。ターンが終わると、またコマンドから選ぶ。
    ///   段階 0: コマンド（戦う・ステータス・バトルログ・逃げる）
    ///   段階 1: 「戦う」を選んだ → 手の列が出る
    ///   段階 2: 手を選んだ → その手の技の列と、カーソルのある技の詳細が出る。Enter か、技のダブルクリックで勝負
    /// 操作: ↑↓で選ぶ、→ / Enter / Space で決める（段階 2 の Enter で勝負）、← / Esc / 右クリックで1つ戻る。
    /// マウスを乗せると、いま選んでいる列のカーソルがそこへ動く（技なら詳細も変わる）。
    ///
    /// 上のバーの効果（特殊能力・強化・状態異常）にカーソルを合わせると、説明が出る。
    /// ステータス・バトルログ・逃げるの確認は、画面の上に重ねて出す。
    /// 逃げると負け扱い（仮のルール）。大会の試合では逃げられない。
    ///
    /// 勝負を決めると、そのターンの演出（<see cref="PlayTurn"/>。部品は <see cref="BattleEffects"/>）が流れる。
    /// 演出のあいだは操作を受けず、Enter・Space・マウスのボタンを押しているあいだは早送りになる。
    ///
    /// 1日の進行（<see cref="Flow.DayLoop"/>）から <see cref="Begin"/> で呼ばれ、決着したら勝ち負けを返す。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class BattleScreen : MonoBehaviour
    {
        private const string HiddenClass = "is-hidden";
        private const string SelectedClass = "is-selected";
        private const string CursorClass = "is-cursor";
        private const string UnavailableClass = "is-unavailable";
        private const string LastClass = "is-last";
        private const string EnterClass = "bt-enter";
        private const string ControlsAwayClass = "bt-controls--away";
        private const string GuideOffClass = "bt-guide-off";
        private const string GuidePickClass = "bt-guide-pick";
        private const string GuidePulseClass = "bt-guide-pulse";

        // 演出の早送り（Enter・Space・マウスのボタンを押しているあいだ）
        private const float FastForwardSpeed = 3f;
        private const int MaxLogLines = 300;

        // バトルの絵は「<キャラID>_chibi.png」。無ければ ArtLibrary が通常の立ち絵で代わりに出す
        private const string ChibiExpression = "chibi";

        // メニューの段階
        private const int StepCommand = 0;
        private const int StepHand = 1;
        private const int StepSlot = 2;

        // 下のメニューの列の並び（技の詳細は、技の列と一緒に出る）
        private const int DetailColumn = 3;

        // 同じ技をこの秒数のうちに2回押したら、ダブルクリック
        private const float DoubleClickSeconds = 0.4f;

        // コマンドの並び
        private const int CommandFight = 0;
        private const int CommandStatus = 1;
        private const int CommandLog = 2;
        private const int CommandFlee = 3;

        private static readonly Hand[] Hands = { Hand.Gu, Hand.Choki, Hand.Pa };
        private static readonly WeaponSlot[] Slots = { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special };
        private static readonly string[] HandKeys = { "gu", "choki", "pa" };

        [SerializeField]
        private ArtLibrary _art;

        private VisualElement _root;
        private VisualElement _background;
        private VisualElement _playerPortrait;
        private VisualElement _enemyPortrait;
        private VisualElement _controls;
        private BattleEffects _effects;
        private BattleSkin _skin;
        private Texture2D _playerFace;
        private Texture2D _enemyFace;
        private Label _turnNumber;
        private FighterView _playerView;
        private FighterView _enemyView;
        private VisualElement _playerChips;
        private VisualElement _enemyChips;

        private VisualElement[] _columns;
        private readonly bool[] _columnShown = new bool[4];
        private readonly Button[] _commandButtons = new Button[4];
        private readonly VisualElement[] _commandMarks = new VisualElement[4];
        private readonly Button[] _handButtons = new Button[3];
        private readonly Button[] _slotButtons = new Button[3];
        private VisualElement _slotsDot;
        private Label _slotsTitle;
        private Label _detailTitle;
        private Label _detailSub;
        private Label _detailDamage;
        private Label _detailDamageNote;
        private Label _detailBody;
        private Label _detailStatus;
        private Label _detailHint;
        private int _lastSlotClick = -1;
        private float _lastSlotClickTime;

        private VisualElement _tip;
        private Label _tipTitle;
        private Label _tipBody;

        private VisualElement _statusModal;
        private VisualElement _logModal;
        private VisualElement _fleeModal;
        private Button _tabPlayer;
        private Button _tabEnemy;
        private Label _statusHp;
        private Label _statusAbility;
        private Label _statusCost;
        private Label _statusCritical;
        private Label _statusEffects;
        private VisualElement _statusCards;
        private ScrollView _logList;
        private Button _fleeCancel;
        private Button _fleeYes;

        private VisualElement _result;
        private Label _resultText;
        private Label _resultSub;

        private BattleEngine _engine;
        private BattleState _state;
        private IBattleStrategy _enemyStrategy;
        private BattleRecord _record;
        private Action<bool, BattleRecord> _onFinished;
        private readonly List<string> _logLines = new List<string>();
        private bool _canFlee;
        private bool _fled;

        // 勝負の演出を流している最中（そのあいだは操作を受けない）
        private bool _busy;
        private float _effectSpeed = 1f;

        private int _step;
        private int _commandIndex;
        private int _handIndex;
        private int _slotIndex;
        private VisualElement _openModal;
        private bool _statusShowsEnemy;
        private string _playAsEnemyId;
        private bool _heroIsEnemy;
        private int _fleeChoice;

        // バトルの案内（チュートリアル。events.json の "battleGuide"）
        private GameDatabase _database;
        private IReadOnlyList<BattleGuideStep> _guide;
        private VisualElement _guideDim;
        private JkShape _guideBubble;
        private Label _guideName;
        private Label _guideText;
        private string _guideFaceId;

        // 相手のひとこと（handoff 72）。案内の吹き出しと同じ場所・形で、暗くせず、すっと出て消える
        private const float BarkSeconds = 1.1f;
        private const float BarkKeySeconds = 2f;
        private BarkPlanner _barkPlanner;
        private JkShape _barkBubble;
        private Label _barkName;
        private Label _barkText;
        private int _barkSerial;

        // バトル前の紹介（handoff 78）
        private BattleIntroView _intro;
        private bool _bonusShown;

        /// <summary>戦っている最中か（決着後、「つづける」を押すまでを含む）。</summary>
        public bool IsActive => _state != null;

        /// <summary>
        /// 1戦を始める。決着して「つづける」が押されたら、onFinished に勝ったかどうかと戦いの記録を渡す。
        /// 連戦（大会）のときは、同じ record を渡すと全試合の記録がまとまる。
        /// </summary>
        /// <param name="backgroundId">背景（Art/Backgrounds のファイル名）。null なら背景なし。</param>
        /// <param name="canFlee">「逃げる」を使えるか。大会の試合では false。逃げると負け扱い。</param>
        /// <param name="guide">バトルの案内（1ターン目から順に。null か空なら案内なし）。</param>
        /// <param name="playAsEnemyId">
        /// プレイヤーが主人公ではなくこの敵（enemies.json の id）を操作するとき、その id（ちびキャラの絵に使う。player もその敵で組んで渡す）。
        /// そのときは enemyId に <see cref="GameDatabase.PlayerAsEnemyId"/>（"player"）を書くと、主人公が相手になる（opponent に主人公を組んで渡す）。
        /// </param>
        /// <param name="opponent">相手を組み立て済みで渡すとき（主人公が相手のとき）。null なら enemyId から組む。</param>
        public void Begin(
            GameDatabase database,
            Fighter player,
            string enemyId,
            IRandomSource random,
            string backgroundId,
            Action<bool, BattleRecord> onFinished,
            BattleRecord record = null,
            bool canFlee = true,
            IReadOnlyCollection<string> flags = null,
            IReadOnlyList<BattleGuideStep> guide = null,
            string playAsEnemyId = null,
            Fighter opponent = null)
        {
            if (database == null)
            {
                throw new ArgumentNullException(nameof(database));
            }

            Bind();
            _database = database;
            _guide = guide;
            _onFinished = onFinished;
            _record = record ?? new BattleRecord();
            _engine = new BattleEngine(random);
            // 宇宙人は、ジャケッチにカバーが無いと手を全部読む（flags に jakecchi_cover が無いとき）。
            // 主人公が相手のとき（なーちゃんの駅前カップ）は、ふつうの AI が主人公を動かす
            var opponentIsPlayer = enemyId == GameDatabase.PlayerAsEnemyId;
            _playAsEnemyId = playAsEnemyId;
            _heroIsEnemy = opponentIsPlayer;
            _enemyStrategy = opponentIsPlayer
                ? BattleStrategies.Create(null, random)
                : AlienRules.CreateStrategy(database.Enemy(enemyId), flags, random);
            var enemy = opponent ?? (opponentIsPlayer
                ? throw new ArgumentException("主人公が相手のときは opponent を渡してください。", nameof(opponent))
                : database.BuildEnemyFighter(enemyId));
            _state = _engine.Start(player, enemy);
            _canFlee = canFlee;
            _fled = false;

            var playerChibi = _art != null ? _art.Character("player", ChibiExpression) : null;
            _playerFace = playAsEnemyId != null ? EnemyPortrait(playAsEnemyId) : playerChibi;
            _enemyFace = opponentIsPlayer ? playerChibi : EnemyPortrait(enemyId);
            SetImage(_background, _art != null ? _art.Background(backgroundId) : null);
            SetImage(_playerPortrait, _playerFace);
            SetImage(_enemyPortrait, _enemyFace);
            SetVisible(_playerPortrait, true);

            _intro?.Abort();

            // 前の試合の演出が残っていれば片付ける
            StopAllCoroutines();
            _busy = false;
            _effects.Clear();
            _controls.RemoveFromClassList(ControlsAwayClass);

            _logLines.Clear();
            AddLog(enemy.Name + "が勝負を仕掛けてきた！");
            AddAbilityLog(player);
            AddAbilityLog(enemy);
            _step = StepCommand;
            _commandIndex = CommandFight;
            _handIndex = 0;
            _slotIndex = 0;
            for (var i = 0; i < _columnShown.Length; i++)
            {
                _columnShown[i] = false;
            }

            HideModals();
            HideTip();
            SetVisible(_result, false);
            SetVisible(_root, true);
            Refresh();

            // 相手のひとこと。主人公が相手のとき（なーちゃんのカップ）は出さない。大会は試合ごとに作り直す
            HideBark();
            _bonusShown = false;
            _barkPlanner = opponentIsPlayer ? null : new BarkPlanner(database.Enemy(enemyId), new XorShiftRandom(Environment.TickCount));

            // バトル前の紹介（handoff 78）→ チャンピオンの上乗せ（決勝の井上）→ はじめのひとこと
            var playerCard = playAsEnemyId != null
                ? BattleIntro.ForEnemy(player, database.Enemy(playAsEnemyId), true)
                : BattleIntro.ForPlayer(player, player.Name, PlayerCharacter(database));
            var enemyCard = opponentIsPlayer
                ? BattleIntro.ForPlayer(enemy, enemy.Name, PlayerCharacter(database), false)
                : BattleIntro.ForEnemy(enemy, database.Enemy(enemyId));
            StartCoroutine(Opening(
                new BattleIntroView.Side { Card = playerCard, Fighter = player, Chibi = _playerFace },
                new BattleIntroView.Side { Card = enemyCard, Fighter = enemy, Chibi = _enemyFace },
                _art != null ? _art.Background(backgroundId) : null));
        }

        private static CharacterDef PlayerCharacter(GameDatabase database)
        {
            return database.Characters.TryGetValue("player", out var character) ? character : null;
        }

        /// <summary>バトルの始め：紹介（飛ばせる）→ 上乗せのチャーム（あれば）→ 操作できるようにして、はじめのひとこと。</summary>
        private IEnumerator Opening(BattleIntroView.Side own, BattleIntroView.Side rival, Texture background)
        {
            _busy = true;
            _controls.AddToClassList(ControlsAwayClass);
            if (!SkipIntro)
            {
                yield return _intro.Play(own, rival, background);
            }

            // 決勝の井上の「チャンピオン」：いつものチャームのカットイン → 上乗せの3つ（handoff 78）
            foreach (var bonusSide in new[] { false, true })
            {
                var fighter = bonusSide ? _state.Player : _state.Enemy;
                if (fighter.BonusCharms == null || fighter.BonusCharms.Count == 0)
                {
                    continue;
                }

                yield return Wait(0.3f);
                yield return AbilityCutIn(bonusSide);
                yield return _intro.PlayOverload(fighter.BonusCharms);
                AddBonusChips(bonusSide, fighter);
            }

            _busy = false;
            _controls.RemoveFromClassList(ControlsAwayClass);
            Refresh();
            if (_barkPlanner != null && CurrentGuide == null)
            {
                StartCoroutine(BarkAfter(0.3f, _barkPlanner.Begin()));
            }
        }

        private void AddBonusChips(bool player, Fighter fighter)
        {
            _bonusShown = true;
            Refresh();
        }

        /// <summary>開発用：紹介を出さない（自動撮影で、ほかの場面をすぐ見るため）。</summary>
        public static bool SkipIntro { get; set; }

        /// <summary>手と技を選んで、技の詳細まで進める（0 始まり。開発用の自動撮影でも使う）。</summary>
        public void Select(int handIndex, int slotIndex)
        {
            if (_state == null)
            {
                return;
            }

            _handIndex = Mathf.Clamp(handIndex, 0, 2);
            _slotIndex = Mathf.Clamp(slotIndex, 0, 2);
            _step = StepSlot;
            Refresh();
        }

        /// <summary>選んでいる技で勝負する。使えないときは何もしない。</summary>
        public void Confirm()
        {
            if (_state == null || _state.IsFinished || _fled || _busy)
            {
                return;
            }

            var action = SelectedAction;
            if (!_engine.CanAct(_state.Player, action).IsAvailable)
            {
                return;
            }

            // 案内のターンは、勧めた手のメインアーツしか出せない。相手の手は案内で決まっている
            var guided = CurrentGuide;
            if (guided != null && (action.Hand != guided.PlayerHand || action.Slot != WeaponSlot.Main))
            {
                return;
            }

            var playerHpBefore = _state.Player.Hp;
            var enemyHpBefore = _state.Enemy.Hp;
            if (guided == null && _enemyStrategy is IReadsOpponent reader)
            {
                reader.SeeOpponentAction(action);
            }

            var enemyAction = GuidedEnemyAction(guided) ?? _enemyStrategy.Choose(_engine, _state, _state.Enemy, _state.Player);
            var result = _engine.ResolveTurn(_state, action, enemyAction);
            _record.Add(result);

            // 案内のターンは、案内とぶつかるので出さない
            var bark = guided == null && _barkPlanner != null ? _barkPlanner.AfterTurn(result) : null;

            AddLog("―― " + result.TurnNumber + "ターン目 ――");
            foreach (var line in result.Log)
            {
                AddLog(line);
            }

            // 次のターンは、コマンドを選ぶところから（演出が終わったら出す）
            _step = StepCommand;
            _commandIndex = CommandFight;
            StartCoroutine(PlayTurn(new TurnShow
            {
                PlayerHand = result.PlayerHand,
                EnemyHand = result.EnemyHand,
                PlayerSlot = action.Slot,
                Outcome = result.Outcome,
                Damage = result.Damage,
                Critical = result.IsCritical,
                DrawDamage = result.DrawDamage,
                PlayerDrawDamage = result.PlayerDrawDamage,
                EnemyDrawDamage = result.EnemyDrawDamage,
                PlayerSpecial = result.PlayerUsedSpecial,
                EnemySpecial = result.EnemyUsedSpecial,
                AttackWeapon = result.AttackWeapon,
                PlayerAbility = result.PlayerAbilityActivated,
                EnemyAbility = result.EnemyAbilityActivated,
                PlayerHpBefore = playerHpBefore,
                EnemyHpBefore = enemyHpBefore,
                PlayerHpAfter = result.PlayerHp,
                EnemyHpAfter = result.EnemyHp,
                Status = result.Status,
                Bark = bark,
                PlayerCharms = result.PlayerActivatedCharms,
                EnemyCharms = result.EnemyActivatedCharms,
            }));
        }

        /// <summary>
        /// 開発用：勝負の演出だけを流す（バトルの中身は変えない。自動撮影で使う）。
        /// win（グー）/ slash（チョキ）/ crit / lose / tie（あいこ＋特殊能力）/ draw（あいこで両者にダメージ）/ special（パーのスペシャル）/
        /// enemy-ability / ko / defeat / double-ko（あいこで両者ダウン）。
        /// </summary>
        public void DevEffect(string name)
        {
            if (_state == null || _busy || ResultShown)
            {
                return;
            }

            var player = _state.Player;
            var enemy = _state.Enemy;
            var show = new TurnShow
            {
                IsDev = true,
                PlayerHand = Hand.Gu,
                EnemyHand = Hand.Choki,
                Outcome = JankenOutcome.Win,
                Damage = 12,
                PlayerHpBefore = player.Hp,
                EnemyHpBefore = enemy.Hp,
                Status = BattleStatus.InProgress,
            };

            switch (name)
            {
                case "slash":
                    show.PlayerHand = Hand.Choki;
                    show.EnemyHand = Hand.Pa;
                    break;
                case "crit":
                    show.Damage = 24;
                    show.Critical = true;
                    break;
                case "lose":
                    show.PlayerHand = Hand.Choki;
                    show.EnemyHand = Hand.Gu;
                    show.Outcome = JankenOutcome.Lose;
                    show.Damage = 10;
                    break;
                case "tie":
                    show.EnemyHand = Hand.Gu;
                    show.Outcome = JankenOutcome.Draw;
                    show.Damage = 0;
                    show.PlayerAbility = true;
                    show.PlayerHpBefore = Mathf.Min(player.Hp, player.MaxHp - 6);
                    show.PlayerHpAfter = show.PlayerHpBefore + 6;
                    break;
                case "draw":
                case "double-ko":
                    show.EnemyHand = Hand.Gu;
                    show.Outcome = JankenOutcome.Draw;
                    show.Damage = 0;
                    show.DrawDamage = name == "draw" ? 15 : Mathf.Max(player.Hp, enemy.Hp);
                    show.PlayerDrawDamage = Mathf.Min(player.Hp, show.DrawDamage);
                    show.EnemyDrawDamage = Mathf.Min(enemy.Hp, show.DrawDamage);
                    show.Status = name == "draw" ? BattleStatus.InProgress : BattleStatus.DoubleKnockOut;
                    break;
                case "special":
                    show.PlayerHand = Hand.Pa;
                    show.EnemyHand = Hand.Gu;
                    show.Damage = 30;
                    show.PlayerSpecial = true;
                    show.AttackWeapon = player.Deck.Get(Hand.Pa, WeaponSlot.Special) ?? player.Deck.Get(Hand.Pa, WeaponSlot.Main);
                    break;
                case "enemy-special":
                    show.PlayerHand = Hand.Pa;
                    show.EnemyHand = Hand.Choki;
                    show.Outcome = JankenOutcome.Lose;
                    show.Damage = 26;
                    show.EnemySpecial = true;
                    show.AttackWeapon = enemy.Deck.Get(Hand.Choki, WeaponSlot.Special) ?? enemy.Deck.Get(Hand.Choki, WeaponSlot.Main);
                    break;
                case "enemy-ability":
                    show.PlayerHand = Hand.Choki;
                    show.EnemyHand = Hand.Gu;
                    show.Outcome = JankenOutcome.Lose;
                    show.Damage = 14;
                    show.EnemyAbility = true;
                    break;
                case "ko":
                    show.Damage = enemy.Hp;
                    show.Critical = true;
                    show.Status = BattleStatus.PlayerWin;
                    break;
                case "defeat":
                    show.PlayerHand = Hand.Choki;
                    show.EnemyHand = Hand.Gu;
                    show.Outcome = JankenOutcome.Lose;
                    show.Damage = player.Hp;
                    show.Status = BattleStatus.EnemyWin;
                    break;
            }

            if (name != "tie")
            {
                show.PlayerHpAfter = show.Outcome == JankenOutcome.Lose ? Mathf.Max(0, player.Hp - show.Damage) : player.Hp - show.PlayerDrawDamage;
                show.EnemyHpAfter = show.Outcome == JankenOutcome.Win ? Mathf.Max(0, enemy.Hp - show.Damage) : enemy.Hp - show.EnemyDrawDamage;
            }
            else
            {
                show.EnemyHpAfter = enemy.Hp;
                _playerView.SetHp(show.PlayerHpBefore, player.MaxHp);
            }

            StartCoroutine(PlayTurn(show));
        }

        /// <summary>開発用：その場で決着したことにする（自動撮影で使う）。</summary>
        public void DevFinish(bool won)
        {
            if (_state != null)
            {
                Close(won);
            }
        }

        /// <summary>開発用：メニューの段階を変える（0 = コマンド、1 = 手、2 = 技と詳細）。</summary>
        public void DevStep(int step)
        {
            if (_state == null)
            {
                return;
            }

            _step = Mathf.Clamp(step, StepCommand, StepSlot);
            Refresh();
        }

        /// <summary>
        /// 開発用：重ねて出す画面などを開く。
        /// status / status-enemy / log / flee / tip（自分の上のバーの、最初の効果の説明）/ result（決着の画面の見た目だけ）。
        /// </summary>
        public void DevOpen(string what)
        {
            if (_state == null)
            {
                return;
            }

            switch (what)
            {
                case "status":
                    RunCommand(CommandStatus);
                    break;
                case "status-enemy":
                    RunCommand(CommandStatus);
                    ShowStatusTab(true);
                    break;
                case "log":
                    RunCommand(CommandLog);
                    break;
                case "flee":
                    RunCommand(CommandFlee);
                    break;
                case "result":
                    // 決着の画面の見た目だけを見る（勝ち負けは変えない）
                    _resultText.text = "勝利！";
                    _resultSub.text = _state.Enemy.Name + "に勝った！";
                    SetVisible(_resultSub, true);
                    SetVisible(_result, true);
                    _effects.Confetti();
                    break;
                case "tip":
                    if (_playerChips.childCount > 0 && _playerChips[0].userData is ChipInfo info)
                    {
                        ShowTip(_playerChips[0], info, false);
                    }

                    break;
            }
        }

        private BattleAction SelectedAction => new BattleAction(Hands[_handIndex], Slots[_slotIndex]);

        private bool ResultShown => _fled || (_state != null && _state.IsFinished);

        // 演出中と決着後は、メニューの操作を受けない
        private bool Locked => _busy || ResultShown;

        private void OnEnable()
        {
            Bind();
            if (_state == null)
            {
                SetVisible(_root, false);
            }
        }

        // ---- キーボード ----

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (_busy)
            {
                // 演出中は、決定キーかマウスのボタンを押しているあいだ早送り
                var mouse = Mouse.current;
                var held = (keyboard != null && (keyboard.enterKey.isPressed || keyboard.spaceKey.isPressed)) ||
                           (mouse != null && mouse.leftButton.isPressed);
                _effectSpeed = held ? FastForwardSpeed : 1f;
            }
            else
            {
                _effectSpeed = 1f;
            }

            _effects?.Tick(Time.unscaledDeltaTime * _effectSpeed);

            // バトル前の紹介は、決定キー・クリックで飛ばす（handoff 78）
            if (_intro != null && _intro.IsPlaying)
            {
                _intro.Tick(_effects.Clock);
                var pointer = Mouse.current;
                if ((keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                                          keyboard.spaceKey.wasPressedThisFrame)) ||
                    (pointer != null && pointer.leftButton.wasPressedThisFrame))
                {
                    _intro.Skip();
                }

                _effectSpeed = 1f;
            }

            if (keyboard == null || _state == null || _busy)
            {
                return;
            }

            var confirm = keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                          keyboard.spaceKey.wasPressedThisFrame;
            var cancel = keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame;
            var up = keyboard.upArrowKey.wasPressedThisFrame;
            var down = keyboard.downArrowKey.wasPressedThisFrame;
            var left = keyboard.leftArrowKey.wasPressedThisFrame;
            var right = keyboard.rightArrowKey.wasPressedThisFrame;

            if (ResultShown)
            {
                if (confirm)
                {
                    Close(!_fled && _state.Status == BattleStatus.PlayerWin);
                }

                return;
            }

            if (_openModal == _statusModal)
            {
                if (confirm || cancel)
                {
                    CloseModal();
                }
                else if (left || right)
                {
                    ShowStatusTab(!_statusShowsEnemy);
                }

                return;
            }

            if (_openModal == _logModal)
            {
                if (confirm || cancel)
                {
                    CloseModal();
                }
                else if (up || down)
                {
                    _logList.scrollOffset += new Vector2(0, up ? -90 : 90);
                }

                return;
            }

            if (_openModal == _fleeModal)
            {
                if (cancel)
                {
                    CloseModal();
                }
                else if (left || right)
                {
                    _fleeChoice = 1 - _fleeChoice;
                    SePlayer.Play(SeIds.Cursor);
                    RefreshFleeChoice();
                }
                else if (confirm)
                {
                    if (_fleeChoice == 1)
                    {
                        Flee();
                    }
                    else
                    {
                        CloseModal();
                    }
                }

                return;
            }

            if (up || down)
            {
                Move(up ? -1 : 1);
            }
            else if (right)
            {
                if (_step < StepSlot)
                {
                    Advance();
                }
            }
            else if (confirm)
            {
                if (_step == StepSlot)
                {
                    Confirm();
                }
                else
                {
                    Advance();
                }
            }
            else if (left || cancel)
            {
                Back();
            }
        }

        private void Move(int delta)
        {
            // 案内のあいだは、勧めたものから動かせない
            if (CurrentGuide != null)
            {
                return;
            }

            switch (_step)
            {
                case StepCommand:
                    _commandIndex = (_commandIndex + delta + 4) % 4;
                    break;
                case StepHand:
                    _handIndex = (_handIndex + delta + 3) % 3;
                    break;
                default:
                    _slotIndex = (_slotIndex + delta + 3) % 3;
                    break;
            }

            SePlayer.Play(SeIds.Cursor);
            Refresh();
        }

        /// <summary>今いる列で、カーソルのものを決める。</summary>
        private void Advance()
        {
            switch (_step)
            {
                case StepCommand:
                    RunCommand(_commandIndex);
                    break;
                case StepHand:
                    ChooseHand(_handIndex);
                    break;
                case StepSlot:
                    ChooseSlot(_slotIndex);
                    break;
            }
        }

        /// <summary>1つ前の列に戻る。</summary>
        private void Back()
        {
            if (_step > StepCommand)
            {
                _step--;
                SePlayer.Play(SeIds.Cursor);
                Refresh();
            }
        }

        // ---- 選ぶ ----

        private void RunCommand(int command)
        {
            if (!GuideAllows(StepCommand, command))
            {
                return;
            }

            _commandIndex = command;
            switch (command)
            {
                case CommandFight:
                    if (_step < StepHand)
                    {
                        SePlayer.Play(SeIds.Cursor);
                    }

                    _step = Math.Max(_step, StepHand);
                    Refresh();
                    break;
                case CommandStatus:
                    OpenModal(_statusModal);
                    ShowStatusTab(false);
                    break;
                case CommandLog:
                    OpenModal(_logModal);
                    RenderLog();
                    break;
                case CommandFlee:
                    if (_canFlee)
                    {
                        _fleeChoice = 0;
                        OpenModal(_fleeModal);
                        RefreshFleeChoice();
                    }
                    else
                    {
                        Refresh();
                    }

                    break;
            }
        }

        private void ChooseHand(int index)
        {
            if (!GuideAllows(StepHand, index))
            {
                return;
            }

            // 違う手を選び直したら、技は選び直し（詳細は技を選ぶまで引っ込める）
            var changed = index != _handIndex || _step < StepSlot;
            if (changed)
            {
                SePlayer.Play(SeIds.Cursor);
            }

            _handIndex = index;
            if (changed)
            {
                _slotIndex = 0;
                _step = StepSlot;
            }
            else
            {
                _step = Math.Max(_step, StepSlot);
            }

            Refresh();
        }

        private void ChooseSlot(int index)
        {
            if (!GuideAllows(StepSlot, index))
            {
                return;
            }

            _slotIndex = index;
            _step = StepSlot;
            Refresh();
        }

        private void Flee()
        {
            CloseModal();
            _fled = true;
            AddLog(_state.Player.Name + "は逃げ出した！");
            SetVisible(_playerPortrait, false);
            _resultText.text = "逃げた……";
            _resultSub.text = "この勝負は負けになった";
            SetVisible(_resultSub, true);
            SetVisible(_result, true);
        }

        private void Close(bool won)
        {
            var callback = _onFinished;
            var record = _record;
            _onFinished = null;
            _state = null;
            _fled = false;
            StopAllCoroutines();
            _busy = false;
            _effects.Clear();
            HideModals();
            HideTip();
            SetVisible(_root, false);
            callback?.Invoke(won, record);
        }

        // ---- 勝負の演出 ----

        /// <summary>
        /// 1ターンの演出。じゃん・けん・ぽん → 手の札がぶつかる → あいこ（両者に当たる）／当たり（カットイン・ダメージ）→ 回復 → K.O.。
        /// バトルの中身はもう決まっていて、ここでは見せるだけ。最後に表示を今の状態にそろえる。
        /// </summary>
        private IEnumerator PlayTurn(TurnShow show)
        {
            _busy = true;
            HideTip();
            UpdateGuide();
            _controls.AddToClassList(ControlsAwayClass);
            yield return Wait(0.25f);

            foreach (var word in new[] { "じゃん", "けん" })
            {
                var callout = _effects.Callout(word, "small");
                yield return Wait(0.26f);
                callout.RemoveFromHierarchy();
            }

            var pon = _effects.Callout("ぽん！");
            SePlayer.Play(SeIds.JankenPon);
            yield return Wait(0.24f);
            pon.RemoveFromHierarchy();

            yield return Clash(show);

            var player = _state.Player;
            var enemy = _state.Enemy;
            if (show.Outcome == JankenOutcome.Draw)
            {
                var tie = _effects.Callout("あいこ", "tie");
                yield return Wait(0.6f);
                _effects.RemoveLater(tie, 0f);
                yield return Wait(0.25f);

                // あいこでも、両者が同じだけダメージを受ける（両者のアーツのダメージを足して半分）
                if (show.DrawDamage > 0)
                {
                    yield return DrawHit(show);
                }

                ShowBark(show.Bark, BarkSituation.Draw);

                if (show.PlayerAbility)
                {
                    yield return AbilityCutIn(true, show.PlayerCharms);
                }

                if (show.EnemyAbility)
                {
                    yield return AbilityCutIn(false, show.EnemyCharms);
                }
            }
            else
            {
                var playerAttacks = show.Outcome == JankenOutcome.Win;
                var attacker = playerAttacks ? player : enemy;
                var defender = playerAttacks ? enemy : player;

                // 勝った側のスペシャルはカットイン、負けた側のスペシャルは不発
                if (playerAttacks ? show.PlayerSpecial : show.EnemySpecial)
                {
                    var weapon = show.AttackWeapon;
                    _effects.SpecialCutIn(
                        playerAttacks,
                        playerAttacks ? _playerFace : _enemyFace,
                        HandKeys[HandIndex(playerAttacks ? show.PlayerHand : show.EnemyHand)],
                        attacker.Name + "のスペシャル",
                        weapon != null ? weapon.Name : "スペシャル",
                        weapon != null ? "威力 " + weapon.Power : null);
                    yield return Wait(BattleEffects.SpecialCutInSeconds);
                    if (!playerAttacks)
                    {
                        ShowBark(show.Bark, BarkSituation.Special);
                    }
                }

                if (playerAttacks ? show.EnemySpecial : show.PlayerSpecial)
                {
                    var fizzle = _effects.Callout(defender.Name + "のスペシャルは不発……", "note");
                    yield return Wait(0.8f);
                    _effects.RemoveLater(fizzle, 0f);
                }

                if (playerAttacks ? show.PlayerAbility : show.EnemyAbility)
                {
                    yield return AbilityCutIn(playerAttacks, playerAttacks ? show.PlayerCharms : show.EnemyCharms);
                }

                if (playerAttacks ? show.EnemyAbility : show.PlayerAbility)
                {
                    yield return AbilityCutIn(!playerAttacks, playerAttacks ? show.EnemyCharms : show.PlayerCharms);
                }

                yield return Hit(show, playerAttacks);
                ShowBark(show.Bark, BarkSituation.Hit, BarkSituation.Hurt, BarkSituation.Pinch);
            }

            yield return Heals(show);

            if (show.Status != BattleStatus.InProgress)
            {
                yield return KnockOut(show);
                yield break;
            }

            _busy = false;
            _controls.RemoveFromClassList(ControlsAwayClass);
            Refresh();
        }

        /// <summary>出した手の札が両側から飛んできてぶつかる。勝った札は大きく、負けた札は飛ばされる。</summary>
        private IEnumerator Clash(TurnShow show)
        {
            var cx = _effects.CenterX;
            var left = _effects.HandCard(HandKeys[HandIndex(show.PlayerHand)], false, _state.Player.Name + "・" + HandLabel(show.PlayerHand));
            var right = _effects.HandCard(HandKeys[HandIndex(show.EnemyHand)], true, _state.Enemy.Name + "・" + HandLabel(show.EnemyHand));
            _effects.MoveCard(left, cx - 150f, 0.22f);
            _effects.MoveCard(right, cx + 150f, 0.22f);
            yield return Wait(0.23f);

            // 手がぶつかった音。技の音は、勝ち負けが分かって相手に当たったときに鳴らす（Hit・DrawHit。2026-12-07・本人）
            SePlayer.Play(SeIds.Clash);
            _effects.Burst(cx, 505f, Color.white, 30, 22f);
            _effects.Shake(false);
            yield return Wait(0.16f);

            if (show.Outcome == JankenOutcome.Draw)
            {
                _effects.MoveCard(left, cx - 260f, 0.22f);
                _effects.MoveCard(right, cx + 260f, 0.22f);
                _effects.Burst(cx, 505f, new Color(0.62f, 0.85f, 1f), 50, 16f);
            }
            else
            {
                var playerWins = show.Outcome == JankenOutcome.Win;
                var winner = playerWins ? left : right;
                var loser = playerWins ? right : left;
                _effects.MoveCard(winner, cx, 0.22f, 1.3f);
                _effects.MoveCard(loser, playerWins ? cx + 700f : cx - 600f, 0.3f, 0.6f, playerWins ? 140f : -140f, 0f);
                _effects.Burst(cx, 505f, new Color(1f, 0.9f, 0.5f), 60, 26f);
            }

            yield return Wait(0.52f);
            _effects.RemoveLater(left, 0f, 0.3f);
            _effects.RemoveLater(right, 0f, 0.3f);
        }

        /// <summary>技の音。勝った側の技（手とメイン・サブ・スペシャル）で決まる。あいこなら自分が選んだ技。</summary>
        private static string AttackSe(TurnShow show)
        {
            if (show.Outcome != JankenOutcome.Draw && show.AttackWeapon != null)
            {
                return SeIds.Attack(show.AttackWeapon.Hand, show.AttackWeapon.Slot);
            }

            switch (show.Outcome)
            {
                case JankenOutcome.Win:
                    return SeIds.Attack(show.PlayerHand, show.PlayerSpecial ? WeaponSlot.Special : show.PlayerSlot);
                case JankenOutcome.Lose:
                    return SeIds.Attack(show.EnemyHand, show.EnemySpecial ? WeaponSlot.Special : WeaponSlot.Main);
                default:
                    return SeIds.Attack(show.PlayerHand, show.PlayerSlot);
            }
        }

        /// <summary>勝った側が踏み込んで当てる。手ごとのエフェクト、ダメージの数字、HP が減る。</summary>
        private IEnumerator Hit(TurnShow show, bool playerAttacks)
        {
            _effects.Lunge(playerAttacks, show.Critical);
            yield return Wait(0.14f);

            var x = playerAttacks ? _effects.EnemyX : _effects.PlayerX;
            var hand = playerAttacks ? show.PlayerHand : show.EnemyHand;

            // 当たった瞬間に、勝った側の技の音
            SePlayer.Play(AttackSe(show));
            _effects.HandHit(HandKeys[HandIndex(hand)], x, playerAttacks ? 1 : -1);
            _effects.Burst(x, 520f, show.Critical ? new Color(1f, 0.82f, 0.25f) : Color.white, show.Critical ? 90 : 30, show.Critical ? 30f : 20f);
            _effects.Shake(show.Critical);
            Label critical = null;
            if (show.Critical)
            {
                _effects.Zoom(true);
                critical = _effects.Callout("会心！", "crit");
            }

            _effects.Number(show.Damage.ToString(), x, 330f, show.Critical ? "crit" : null);
            if (playerAttacks)
            {
                _enemyView.SetHp(Mathf.Max(0, show.EnemyHpBefore - show.Damage), _state.Enemy.MaxHp);
            }
            else
            {
                _playerView.SetHp(Mathf.Max(0, show.PlayerHpBefore - show.Damage), _state.Player.MaxHp);
            }

            yield return Wait(0.27f + (show.Critical ? 0.7f : 0.45f));
            if (critical != null)
            {
                _effects.Zoom(false);
                _effects.RemoveLater(critical, 0f);
            }
        }

        /// <summary>
        /// あいこで両者に当たる：2人が同時にぶつかり合い、両側に出した手のエフェクト・ダメージの数字、HP が両方減る。
        /// 数字は実際に受けた分（倒れずに耐えるチャームで減ることがある）。
        /// </summary>
        private IEnumerator DrawHit(TurnShow show)
        {
            _effects.Exchange();
            yield return Wait(0.14f);

            // 両方に当たった瞬間に、技の音（あいこは自分の技の音）
            SePlayer.Play(AttackSe(show));

            _effects.HandHit(HandKeys[HandIndex(show.PlayerHand)], _effects.EnemyX, 1);
            _effects.HandHit(HandKeys[HandIndex(show.EnemyHand)], _effects.PlayerX, -1);
            _effects.Burst(_effects.EnemyX, 520f, Color.white, 30, 20f);
            _effects.Burst(_effects.PlayerX, 520f, Color.white, 30, 20f);
            _effects.Shake(false);
            _effects.Number(show.PlayerDrawDamage.ToString(), _effects.PlayerX, 330f, null);
            _effects.Number(show.EnemyDrawDamage.ToString(), _effects.EnemyX, 330f, null);
            _playerView.SetHp(Mathf.Max(0, show.PlayerHpBefore - show.PlayerDrawDamage), _state.Player.MaxHp);
            _enemyView.SetHp(Mathf.Max(0, show.EnemyHpBefore - show.EnemyDrawDamage), _state.Enemy.MaxHp);
            yield return Wait(0.72f);
        }

        /// <summary>回復した分を緑の数字で出す（特殊能力・技の効果）。</summary>
        private IEnumerator Heals(TurnShow show)
        {
            var playerTook = show.Outcome == JankenOutcome.Lose ? show.Damage : show.PlayerDrawDamage;
            var enemyTook = show.Outcome == JankenOutcome.Win ? show.Damage : show.EnemyDrawDamage;
            var healed = false;
            foreach (var isPlayer in new[] { true, false })
            {
                var before = (isPlayer ? show.PlayerHpBefore : show.EnemyHpBefore) - (isPlayer ? playerTook : enemyTook);
                var after = isPlayer ? show.PlayerHpAfter : show.EnemyHpAfter;
                var amount = after - Mathf.Max(0, before);
                if (amount <= 0)
                {
                    continue;
                }

                var x = isPlayer ? _effects.PlayerX : _effects.EnemyX;
                _effects.Number("+" + amount, x, 360f, "heal");
                _effects.Burst(x, 560f, new Color(0.29f, 0.88f, 0.54f), 40, 10f);
                var fighter = isPlayer ? _state.Player : _state.Enemy;
                (isPlayer ? _playerView : _enemyView).SetHp(after, fighter.MaxHp);
                healed = true;
            }

            if (healed)
            {
                yield return Wait(0.8f);
            }
        }

        /// <summary>
        /// チャームのカットイン。charms があれば、そのターンに光ったチャームを1つずつ（決勝の井上は、上乗せのチャームの名前が出る）。
        /// 無ければ、セットしたチャーム。
        /// </summary>
        private IEnumerator AbilityCutIn(bool player, IReadOnlyList<AbilityDef> charms = null)
        {
            var fighter = player ? _state.Player : _state.Enemy;
            var list = charms != null && charms.Count > 0 ? charms : new[] { fighter.Deck.Ability };
            foreach (var ability in list)
            {
                _effects.CutIn(
                    player,
                    player ? _playerFace : _enemyFace,
                    fighter.Name + "のチャーム",
                    ability != null ? ability.Name : "チャーム",
                    ability != null ? Kinsoku.Apply(ability.Description) : null);
                yield return Wait(BattleEffects.CutInSeconds);
            }
        }

        /// <summary>K.O. → 倒れる → 勝ち負けの表示（勝ったら紙吹雪、負けたら暗くする）。</summary>
        private IEnumerator KnockOut(TurnShow show)
        {
            yield return Wait(0.25f);
            var ko = _effects.KnockOut();
            yield return Wait(1.1f);

            var won = show.Status == BattleStatus.PlayerWin;
            var both = show.Status == BattleStatus.DoubleKnockOut;
            if (won || both)
            {
                _effects.Fall(false);
            }

            if (!won)
            {
                _effects.Fall(true);
            }

            _effects.RemoveLater(ko, 0f, 0.3f);
            yield return Wait(0.3f);

            // 倒れたところに、相手のひとこと（決着の字の前）
            if (ShowBark(show.Bark, BarkSituation.Win, BarkSituation.Lose))
            {
                yield return Wait(BarkKeySeconds);
                HideBark();
            }

            var enemyName = _state.Enemy.Name;
            _resultText.text = won ? "勝利！" : both ? "両者ダウン" : "敗北……";
            _resultSub.text = won ? enemyName + "に勝った！" : both ? "相打ちで、勝負は負けになった" : enemyName + "に負けた……";
            SetVisible(_resultSub, true);
            SetVisible(_result, true);
            if (won)
            {
                _effects.Confetti();
            }
            else
            {
                _effects.SetDark(true);
            }

            if (!show.IsDev)
            {
                Refresh();
            }

            _busy = false;
        }

        /// <summary>演出の時計で待つ（早送り中は早く終わる）。</summary>
        private IEnumerator Wait(float seconds)
        {
            var end = _effects.Clock + seconds;
            while (_effects.Clock < end)
            {
                yield return null;
            }
        }

        private static int HandIndex(Hand hand) => Array.IndexOf(Hands, hand);

        /// <summary>1ターンの演出に要るもの（バトルの結果から作る。開発用の演出確認では作り物）。</summary>
        private sealed class TurnShow
        {
            public bool IsDev;
            public Hand PlayerHand;
            public Hand EnemyHand;

            /// <summary>自分が選んだ技の枠（あいこのときの技の音に使う）。</summary>
            public WeaponSlot PlayerSlot;
            public JankenOutcome Outcome;
            public int Damage;
            public bool Critical;

            /// <summary>あいこで両者が受けたダメージ（0 なら、あいこで当たる演出は出さない）。</summary>
            public int DrawDamage;

            /// <summary>あいこで実際に受けた分（倒れずに耐えるチャームで減ることがある）。</summary>
            public int PlayerDrawDamage;
            public int EnemyDrawDamage;
            public bool PlayerSpecial;
            public bool EnemySpecial;
            public WeaponDef AttackWeapon;
            public bool PlayerAbility;
            public bool EnemyAbility;
            public int PlayerHpBefore;
            public int EnemyHpBefore;
            public int PlayerHpAfter;
            public int EnemyHpAfter;
            public BattleStatus Status;

            /// <summary>このターンの相手のひとこと（無ければ null）。</summary>
            public BarkShow Bark;

            /// <summary>このターンに光ったチャーム（カットインに名前を出す）。</summary>
            public IReadOnlyList<AbilityDef> PlayerCharms;
            public IReadOnlyList<AbilityDef> EnemyCharms;
        }

        // ---- 重ねて出す画面 ----

        private void OpenModal(VisualElement modal)
        {
            HideModals();
            HideTip();
            _openModal = modal;
            SetVisible(modal, true);
            Refresh();
        }

        private void CloseModal()
        {
            HideModals();
            _commandIndex = CommandFight;
            Refresh();
        }

        private void HideModals()
        {
            _openModal = null;
            SetVisible(_statusModal, false);
            SetVisible(_logModal, false);
            SetVisible(_fleeModal, false);
        }

        private void RefreshFleeChoice()
        {
            _fleeCancel.EnableInClassList(CursorClass, _fleeChoice == 0);
            _fleeYes.EnableInClassList(CursorClass, _fleeChoice == 1);
        }

        // ---- 画面の部品をつなぐ ----

        private void Bind()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null || (_root != null && _root.panel == root.panel && _root.parent != null))
            {
                return;
            }

            _root = root.Q("battle");
            _background = root.Q("background");
            _playerPortrait = root.Q("player-portrait");
            _enemyPortrait = root.Q("enemy-portrait");
            _controls = root.Q("controls");
            _effects = new BattleEffects(
                root.Q("world"),
                root.Q("shade"),
                root.Q("fx"),
                root.Q("fx-top"),
                root.Q("fx-confetti"),
                _playerPortrait,
                _enemyPortrait);
            _skin = new BattleSkin(root);
            _turnNumber = root.Q<Label>("turn-number");
            _playerView = new FighterView(root, "player");
            _enemyView = new FighterView(root, "enemy");
            _playerChips = root.Q("player-chips");
            _enemyChips = root.Q("enemy-chips");

            _columns = new[] { root.Q("commands"), root.Q("hands"), root.Q("slots"), root.Q("detail") };
            _slotsDot = root.Q("slots-dot");
            _slotsTitle = root.Q<Label>("slots-title");
            _detailTitle = root.Q<Label>("detail-title");
            _detailSub = root.Q<Label>("detail-sub");
            _detailDamage = root.Q<Label>("detail-damage");
            _detailDamageNote = root.Q<Label>("detail-damage-note");
            _detailBody = root.Q<Label>("detail-body");
            _detailStatus = root.Q<Label>("detail-status");
            _detailHint = root.Q<Label>("detail-hint");

            _tip = root.Q("tip");
            _tipTitle = root.Q<Label>("tip-title");
            _tipBody = root.Q<Label>("tip-body");

            _statusModal = root.Q("status-modal");
            _logModal = root.Q("log-modal");
            _fleeModal = root.Q("flee-modal");
            _tabPlayer = root.Q<Button>("tab-player");
            _tabEnemy = root.Q<Button>("tab-enemy");
            _statusHp = root.Q<Label>("status-hp");
            _statusAbility = root.Q<Label>("status-ability");
            _statusCost = root.Q<Label>("status-cost");
            _statusCritical = root.Q<Label>("status-critical");
            _statusEffects = root.Q<Label>("status-effects");
            _statusCards = root.Q("status-cards");
            _logList = root.Q<ScrollView>("log-list");
            _fleeCancel = root.Q<Button>("flee-cancel");
            _fleeYes = root.Q<Button>("flee-yes");

            BuildGuide();
            BuildBark();
            _intro = new BattleIntroView(_root, _effects, _art, Wait);

            _result = root.Q("result");
            _resultText = root.Q<Label>("result-text");
            _resultSub = root.Q<Label>("result-sub");

            string[] commandNames = { "cmd-fight", "cmd-status", "cmd-log", "cmd-flee" };
            for (var i = 0; i < commandNames.Length; i++)
            {
                var index = i;
                _commandButtons[i] = root.Q<Button>(commandNames[i]);
                _commandButtons[i].clicked += () => OnCommandClicked(index);
                _commandButtons[i].RegisterCallback<PointerEnterEvent>(_ => OnHover(StepCommand, index));

                // 選んでいるコマンドの頭に付ける ▶（Dela Gothic One には無い字なので、M PLUS で出す）
                var mark = new Label("▶") { pickingMode = PickingMode.Ignore };
                mark.AddToClassList("bt-cmd-mark");
                mark.AddToClassList("f-bold");
                _commandButtons[i].Add(mark);
                _commandMarks[i] = mark;
            }

            string[] handNames = { "hand-gu", "hand-choki", "hand-pa" };
            string[] slotNames = { "slot-main", "slot-sub", "slot-special" };
            for (var i = 0; i < 3; i++)
            {
                var index = i;
                _handButtons[i] = root.Q<Button>(handNames[i]);
                _handButtons[i].clicked += () => OnHandClicked(index);
                _handButtons[i].RegisterCallback<PointerEnterEvent>(_ => OnHover(StepHand, index));
                _slotButtons[i] = root.Q<Button>(slotNames[i]);
                _slotButtons[i].clicked += () => OnSlotClicked(index);
                _slotButtons[i].RegisterCallback<PointerEnterEvent>(_ => OnHover(StepSlot, index));
            }

            _tabPlayer.clicked += () => ShowStatusTab(false);
            _tabEnemy.clicked += () => ShowStatusTab(true);
            root.Q<Button>("status-close").clicked += CloseModal;
            root.Q<Button>("log-close").clicked += CloseModal;
            _fleeCancel.clicked += CloseModal;
            _fleeYes.clicked += Flee;

            // 右クリックで1つ前の列に戻る
            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 1 && _state != null && _openModal == null && !Locked)
                {
                    Back();
                }
            });

            // キーボードはこのスクリプトで受ける。ボタンにフォーカスが残ると Enter で二重に勝負してしまうので、フォーカスさせない
            root.Query<Button>().ForEach(b => b.focusable = false);

            root.Q<Button>("result-continue").clicked += () =>
            {
                if (_state != null && ResultShown && !_busy)
                {
                    Close(!_fled && _state.Status == BattleStatus.PlayerWin);
                }
            };
        }

        /// <summary>
        /// マウスを乗せたら、いま選んでいる列のカーソルをそこへ動かす（キーボードのカーソルとマウスで、
        /// 2つが同時に光らないように）。前の列（もう決めた列）は、乗せても変えない。
        /// </summary>
        private void OnHover(int column, int index)
        {
            if (_state == null || Locked || _openModal != null || _step != column || !GuideAllows(column, index))
            {
                return;
            }

            switch (column)
            {
                case StepCommand:
                    if (_commandIndex == index)
                    {
                        return;
                    }

                    _commandIndex = index;
                    break;
                case StepHand:
                    if (_handIndex == index)
                    {
                        return;
                    }

                    _handIndex = index;
                    break;
                default:
                    if (_slotIndex == index)
                    {
                        return;
                    }

                    _slotIndex = index;
                    break;
            }

            SePlayer.Play(SeIds.Cursor);
            Refresh();
        }

        private void OnCommandClicked(int index)
        {
            if (_state != null && !Locked)
            {
                RunCommand(index);
            }
        }

        private void OnHandClicked(int index)
        {
            if (_state != null && !Locked)
            {
                ChooseHand(index);
            }
        }

        private void OnSlotClicked(int index)
        {
            if (_state == null || Locked)
            {
                return;
            }

            // 同じ技をすばやく2回押したら（ダブルクリック）勝負
            var now = Time.unscaledTime;
            var isDouble = index == _lastSlotClick && now - _lastSlotClickTime <= DoubleClickSeconds;
            _lastSlotClick = isDouble ? -1 : index;
            _lastSlotClickTime = now;
            ChooseSlot(index);
            if (isDouble)
            {
                Confirm();
            }
        }

        // ---- 表示 ----

        private void Refresh()
        {
            if (CurrentGuide != null && !_busy)
            {
                SnapToGuide();
            }

            var player = _state.Player;
            var enemy = _state.Enemy;
            // 戦っている間は「今のターン」、決着したら「かかったターン数」
            _turnNumber.text = (_state.IsFinished ? _state.TurnNumber : _state.TurnNumber + 1).ToString("00");
            _playerView.Show(player, _engine.Rules.GaugeMax, DamageCalculator.CriticalRateOf(player, _engine.Rules));
            _enemyView.Show(enemy, _engine.Rules.GaugeMax, DamageCalculator.CriticalRateOf(enemy, _engine.Rules));
            ShowChips(_playerChips, player, false);
            ShowChips(_enemyChips, enemy, true);

            // 列を出す・引っ込める。新しく出てきた列は左からすべり込ませる
            for (var i = 0; i < _columns.Length; i++)
            {
                var visible = (i == DetailColumn ? StepSlot : i) <= _step;
                SetVisible(_columns[i], visible);
                if (visible && !_columnShown[i])
                {
                    SlideIn(_columns[i]);
                }

                _columnShown[i] = visible;
            }

            for (var i = 0; i < _commandButtons.Length; i++)
            {
                var selected = i == CommandFight && _step > StepCommand;
                var cursor = _step == StepCommand && i == _commandIndex && _openModal == null;
                _commandButtons[i].EnableInClassList(SelectedClass, selected);
                _commandButtons[i].EnableInClassList(CursorClass, cursor);
                SetVisible(_commandMarks[i], selected || cursor);
            }

            _commandButtons[CommandFlee].EnableInClassList(UnavailableClass, !_canFlee);

            for (var i = 0; i < 3; i++)
            {
                var hand = Hands[i];
                var button = _handButtons[i];
                button.Q<Label>("name").text = HandLabel(hand);
                button.Q<Label>("level").text = "Lv " + player.Stats[hand].Level + (player.IsHandSealed(hand) ? " 封" : string.Empty);
                button.EnableInClassList(SelectedClass, _step >= StepSlot && i == _handIndex);
                button.EnableInClassList(CursorClass, _step == StepHand && i == _handIndex);
                button.EnableInClassList(UnavailableClass, !HasAvailableAction(player, Hands[i]));
            }

            _slotsTitle.text = HandLabel(Hands[_handIndex]) + "のアーツ";
            _slotsDot.EnableInClassList("bt-dot--choki", _handIndex == 1);
            _slotsDot.EnableInClassList("bt-dot--pa", _handIndex == 2);
            for (var i = 0; i < 3; i++)
            {
                var action = new BattleAction(Hands[_handIndex], Slots[i]);
                var weapon = player.WeaponFor(action.Hand, action.Slot);
                var availability = _engine.CanAct(player, action);
                var button = _slotButtons[i];
                button.Q<Label>("weapon").text = weapon != null ? weapon.Name : string.Empty;
                button.Q<Label>("power").text = weapon != null
                    ? "ダメージ " + DamageCalculator.BaseDamage(weapon, player.Stats[action.Hand], player.AttackBuff)
                    : string.Empty;
                var badge = weapon != null ? Badge(player, action, weapon) : string.Empty;
                button.Q<Label>("badge").text = badge;
                SetVisible(button.Q<Label>("badge"), badge.Length > 0);
                button.EnableInClassList(SelectedClass, _step == StepSlot && i == _slotIndex);
                button.EnableInClassList(UnavailableClass, !availability.IsAvailable);
            }

            ShowDetail(player);
            _skin.Paint(_step, _handIndex, _slotIndex);
            UpdateGuide();
        }

        // ---- バトルの案内 ----

        /// <summary>今のターンの案内（案内が無い・尽きた・決着したら null）。</summary>
        private BattleGuideStep CurrentGuide =>
            _guide != null && _state != null && !_state.IsFinished && !_fled && _state.TurnNumber < _guide.Count
                ? _guide[_state.TurnNumber]
                : null;

        /// <summary>案内のあいだに選べるものか（コマンドは「戦う」、手は勧めた手、アーツはメインだけ）。</summary>
        private bool GuideAllows(int column, int index)
        {
            var guided = CurrentGuide;
            if (guided == null)
            {
                return true;
            }

            switch (column)
            {
                case StepCommand:
                    return index == CommandFight;
                case StepHand:
                    return Hands[index] == guided.PlayerHand;
                default:
                    return index == 0;
            }
        }

        /// <summary>カーソルを、勧めたものに合わせる。</summary>
        private void SnapToGuide()
        {
            _commandIndex = CommandFight;
            _handIndex = HandIndex(CurrentGuide.PlayerHand);
            _slotIndex = 0;
        }

        /// <summary>案内のターンの相手の手（メインアーツ）。出せなければ null（ふつうに選ばせる）。</summary>
        private BattleAction? GuidedEnemyAction(BattleGuideStep guided)
        {
            if (guided == null)
            {
                return null;
            }

            var action = new BattleAction(guided.EnemyHand, WeaponSlot.Main);
            return _engine.CanAct(_state.Enemy, action).IsAvailable ? action : (BattleAction?)null;
        }

        /// <summary>
        /// 案内の見た目：画面を少し暗くし（下のメニューは明るいまま）、勧めるもの以外のボタンを暗く、勧めるものを脈打たせる。
        /// まん中に案内する人の顔と一言。演出中・決着後・重ねた画面を開いているあいだは出さない。
        /// </summary>
        private void UpdateGuide()
        {
            if (_guideDim == null)
            {
                return;
            }

            var guided = CurrentGuide;
            var on = guided != null && !_busy && _openModal == null;
            SetVisible(_guideDim, on);
            SetVisible(_guideBubble, on);
            for (var i = 0; i < _commandButtons.Length; i++)
            {
                _commandButtons[i].EnableInClassList(GuideOffClass, on && i != CommandFight);
                _commandButtons[i].EnableInClassList(GuidePickClass, on && _step == StepCommand && i == CommandFight);
            }

            for (var i = 0; i < 3; i++)
            {
                var pickHand = on && Hands[i] == guided.PlayerHand;
                _handButtons[i].EnableInClassList(GuideOffClass, on && !pickHand);
                _handButtons[i].EnableInClassList(GuidePickClass, pickHand && _step == StepHand);
                _slotButtons[i].EnableInClassList(GuideOffClass, on && i != 0);
                _slotButtons[i].EnableInClassList(GuidePickClass, on && i == 0 && _step == StepSlot);
            }

            if (!on)
            {
                return;
            }

            _guideName.text = _database != null ? _database.SpeakerName(guided.Speaker) : guided.Speaker;
            _guideText.text = Kinsoku.Apply(string.IsNullOrEmpty(guided.Text) ? HandLabel(guided.PlayerHand) + "を出してみろ！" : guided.Text);
            if (_guideFaceId != guided.Speaker)
            {
                _guideFaceId = guided.Speaker;
                _guideBubble.BlockImage = CharacterFaces.Get(_art, guided.Speaker, "smile");
                _guideBubble.Redraw();
            }
        }

        /// <summary>相手のひとことの吹き出しを作る（Bind から1回）。案内の吹き出しと同じ形・同じ場所。</summary>
        private void BuildBark()
        {
            _barkBubble = new JkShape
            {
                FillA = new Color32(21, 20, 27, 255),
                FillB = new Color32(21, 20, 27, 255),
                Border = new Color32(255, 244, 220, 255),
                BorderWidth = 4,
                BlockWidth = 200,
                BlockA = new Color32(232, 72, 84, 255), // 相手の色（案内のあきの緑と分ける）
                BlockB = new Color32(232, 72, 84, 255),
                DividerWidth = 4,
                Divider = new Color32(255, 244, 220, 255),
                ShadowOffset = new Vector2(10, 10),
                ShadowColor = new Color32(0, 0, 0, 160),
                pickingMode = PickingMode.Ignore,
            };
            _barkBubble.AddToClassList("bt-guide-bubble");
            _barkBubble.AddToClassList("bt-bark");
            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("bt-guide-texts");
            _barkName = new Label { pickingMode = PickingMode.Ignore };
            _barkName.AddToClassList("bt-guide-name");
            _barkName.AddToClassList("bt-bark-name");
            _barkName.AddToClassList("f-head");
            _barkText = new Label { pickingMode = PickingMode.Ignore };
            _barkText.AddToClassList("bt-guide-text");
            _barkText.AddToClassList("f-bold");
            texts.Add(_barkName);
            texts.Add(_barkText);
            _barkBubble.Add(texts);
            _root.Insert(_root.IndexOf(_controls) + 1, _barkBubble);
            SetVisible(_barkBubble, false);
        }

        private IEnumerator BarkAfter(float seconds, BarkShow bark)
        {
            yield return Wait(seconds);
            ShowBark(bark, bark != null ? bark.Situation : BarkSituation.Start);
        }

        /// <summary>
        /// 相手のひとことを出す（バトルは止めない。しばらくしたら消える）。bark の場面が situations のどれかのときだけ出す。
        /// 出したら true。
        /// </summary>
        private bool ShowBark(BarkShow bark, params BarkSituation[] situations)
        {
            if (bark == null || _barkBubble == null || _state == null || Array.IndexOf(situations, bark.Situation) < 0)
            {
                return false;
            }

            _barkName.text = _state.Enemy.Name;
            _barkText.text = Kinsoku.Apply(bark.Text);
            _barkBubble.BlockImage = BarkFace(bark);
            _barkBubble.Redraw();
            _barkBubble.EnableInClassList("bt-bark--key", bark.IsKeyMoment);
            _barkBubble.RemoveFromClassList("bt-bark--in");
            SetVisible(_barkBubble, true);
            var serial = ++_barkSerial;
            _barkBubble.schedule.Execute(() =>
            {
                if (serial == _barkSerial)
                {
                    _barkBubble.AddToClassList("bt-bark--in");
                }
            });
            StartCoroutine(HideBarkLater(serial, bark.IsKeyMoment ? BarkKeySeconds : BarkSeconds));
            return true;
        }

        private IEnumerator HideBarkLater(int serial, float seconds)
        {
            yield return Wait(seconds);
            if (serial == _barkSerial)
            {
                HideBark();
            }
        }

        private void HideBark()
        {
            _barkSerial++;
            if (_barkBubble != null)
            {
                _barkBubble.RemoveFromClassList("bt-bark--in");
                SetVisible(_barkBubble, false);
            }
        }

        /// <summary>ひとことの顔。表情の候補を前から見て、立ち絵があるものの顔を切り抜く。立ち絵が無ければちび。</summary>
        private Texture BarkFace(BarkShow bark)
        {
            if (_art == null || string.IsNullOrEmpty(bark.CharacterId))
            {
                return _enemyFace;
            }

            if (bark.FaceCandidates != null)
            {
                foreach (var face in bark.FaceCandidates)
                {
                    if (_art.CharacterExact(bark.CharacterId, face) != null)
                    {
                        return CharacterFaces.Get(_art, bark.CharacterId, face);
                    }
                }
            }

            if (_art.CharacterExact(bark.CharacterId, ArtLibrary.DefaultExpression) != null)
            {
                return CharacterFaces.Get(_art, bark.CharacterId);
            }

            return _art.Character(bark.CharacterId, ChibiExpression) ?? (Texture)_enemyFace;
        }

        /// <summary>案内の幕と吹き出しを作る（Bind から1回）。幕は下のメニューの下、吹き出しはメニューの上に重ねる。</summary>
        private void BuildGuide()
        {
            _guideDim = new VisualElement { pickingMode = PickingMode.Ignore };
            _guideDim.AddToClassList("bt-guide-dim");
            _root.Insert(_root.IndexOf(_controls), _guideDim);

            _guideBubble = new JkShape
            {
                FillA = new Color32(21, 20, 27, 255), // 透かすと下のふちの色が混ざって灰色になる
                FillB = new Color32(21, 20, 27, 255),
                Border = new Color32(255, 244, 220, 255),
                BorderWidth = 4,
                BlockWidth = 200,
                BlockA = new Color32(76, 214, 106, 255),
                BlockB = new Color32(76, 214, 106, 255),
                DividerWidth = 4,
                Divider = new Color32(255, 244, 220, 255),
                ShadowOffset = new Vector2(10, 10),
                ShadowColor = new Color32(0, 0, 0, 160),
                pickingMode = PickingMode.Ignore,
            };
            _guideBubble.AddToClassList("bt-guide-bubble");
            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("bt-guide-texts");
            _guideName = new Label { pickingMode = PickingMode.Ignore };
            _guideName.AddToClassList("bt-guide-name");
            _guideName.AddToClassList("f-head");
            _guideText = new Label { pickingMode = PickingMode.Ignore };
            _guideText.AddToClassList("bt-guide-text");
            _guideText.AddToClassList("f-bold");
            texts.Add(_guideName);
            texts.Add(_guideText);
            _guideBubble.Add(texts);
            _root.Insert(_root.IndexOf(_controls) + 1, _guideBubble);
            SetVisible(_guideDim, false);
            SetVisible(_guideBubble, false);

            // 勧めるものを脈打たせる（クラスを0.45秒ごとに付けはずしして、USS の transition で大きさを変える）
            _root.schedule.Execute(() =>
            {
                foreach (var button in _root.Query(className: GuidePickClass).ToList())
                {
                    button.ToggleInClassList(GuidePulseClass);
                }
            }).Every(450);
        }

        private void SlideIn(VisualElement element)
        {
            element.AddToClassList(EnterClass);
            element.schedule.Execute(() => element.RemoveFromClassList(EnterClass)).StartingIn(30);
        }

        private void ShowDetail(Fighter player)
        {
            var action = SelectedAction;
            var weapon = player.WeaponFor(action.Hand, action.Slot);
            var availability = _engine.CanAct(player, action);
            SetVisible(_detailHint, availability.IsAvailable && !_state.IsFinished);
            _detailSub.text = HandLabel(action.Hand) + "・" + SlotLabel(action.Slot) + "アーツ";

            if (weapon == null)
            {
                _detailTitle.text = string.Empty;
                _detailDamage.text = "-";
                _detailDamageNote.text = string.Empty;
                _detailBody.text = "この枠にはアーツが入っていない。";
                _detailStatus.text = string.Empty;
                return;
            }

            var stats = player.Stats[action.Hand];
            var buff = player.AttackBuff;
            _detailTitle.text = weapon.Name;
            _detailDamage.text = DamageCalculator.BaseDamage(weapon, stats, buff).ToString();
            _detailDamageNote.text = buff != 0 ? "攻撃↑ +" + buff : string.Empty;
            _detailBody.text = string.Join("\n", WeaponLines(weapon, action.Slot).ConvertAll(t => Kinsoku.Apply(t)));
            _detailStatus.text = availability.IsAvailable ? string.Empty : availability.Reason;
        }

        /// <summary>技の使い方（休み・ゲージ）と、勝ったときの効果。</summary>
        private List<string> WeaponLines(WeaponDef weapon, WeaponSlot slot)
        {
            var lines = new List<string>();
            var usage = new List<string>();
            if (weapon.Cooldown > 0)
            {
                usage.Add("使ったあと " + weapon.Cooldown + " ターン休み");
            }

            if (slot == WeaponSlot.Special)
            {
                usage.Add("ゲージ " + _engine.GaugeCostOf(weapon) + " を使う（あいこなら使わない）");
            }

            if (usage.Count > 0)
            {
                lines.Add(string.Join("　", usage));
            }

            foreach (var effect in weapon.Effects)
            {
                lines.Add(ArtsText.EffectLabel(effect));
            }

            return lines;
        }

        private string Badge(Fighter fighter, BattleAction action, WeaponDef weapon)
        {
            if (fighter.IsHandSealed(action.Hand))
            {
                return "封じ あと" + fighter.SealTurnsOf(action.Hand) + "ターン";
            }

            var cooldown = fighter.CooldownOf(weapon.Id);
            if (cooldown > 0)
            {
                return "あと" + cooldown + "ターン";
            }

            if (action.Slot == WeaponSlot.Special)
            {
                var cost = _engine.GaugeCostOf(weapon);
                return fighter.Gauge < cost ? "ゲージ " + cost + "（不足）" : "ゲージ " + cost;
            }

            return string.Empty;
        }

        private bool HasAvailableAction(Fighter fighter, Hand hand)
        {
            foreach (var slot in Slots)
            {
                if (_engine.CanAct(fighter, new BattleAction(hand, slot)).IsAvailable)
                {
                    return true;
                }
            }

            return false;
        }

        // ---- 上のバーの効果（特殊能力・強化・状態異常）と、その説明 ----

        private sealed class ChipInfo
        {
            public string Kind;
            public string Icon;
            public string Text;
            public int Turns;
            public string Title;
            public string Body;
        }

        /// <summary>かかっている効果（特殊能力は含めない）。上のバーとステータスで使う。</summary>
        private static List<ChipInfo> EffectsOf(Fighter fighter)
        {
            var effects = new List<ChipInfo>();
            if (fighter.AttackBuff != 0)
            {
                var text = "攻撃アップ +" + fighter.AttackBuff;
                effects.Add(new ChipInfo
                {
                    Kind = "buff",
                    Icon = "↑",
                    Text = text,
                    Turns = fighter.AttackBuffTurns,
                    Title = "強化「" + text + "」",
                    Body = "勝ったときのダメージが +" + fighter.AttackBuff + "。（あと " + fighter.AttackBuffTurns + " ターン）",
                });
            }

            foreach (var hand in Hands)
            {
                if (!fighter.IsHandSealed(hand))
                {
                    continue;
                }

                var text = HandLabel(hand) + "封じ";
                var turns = fighter.SealTurnsOf(hand);
                effects.Add(new ChipInfo
                {
                    Kind = "seal",
                    Icon = "封",
                    Text = text,
                    Turns = turns,
                    Title = "状態異常「" + text + "」",
                    Body = HandLabel(hand) + "を出せない。（あと " + turns + " ターン）",
                });
            }

            return effects;
        }

        private void ShowChips(VisualElement container, Fighter fighter, bool enemySide)
        {
            HideTip();
            container.Clear();
            var chips = new List<ChipInfo>();
            if (fighter.Ability != null)
            {
                chips.Add(new ChipInfo
                {
                    Kind = "ability",
                    Icon = "★",
                    Text = fighter.Ability.Name,
                    Title = "チャーム「" + fighter.Ability.Name + "」",
                    Body = fighter.Ability.Description,
                });
            }

            // チャンピオンの上乗せの3つ（見せたあとから出す。handoff 78）
            if (_bonusShown && fighter.BonusCharms != null)
            {
                foreach (var bonus in fighter.BonusCharms)
                {
                    chips.Add(new ChipInfo
                    {
                        Kind = "ability",
                        Icon = "＋",
                        Text = bonus.Name,
                        Title = "上乗せのチャーム「" + bonus.Name + "」",
                        Body = bonus.Description,
                    });
                }
            }

            chips.AddRange(EffectsOf(fighter));
            foreach (var info in chips)
            {
                var chip = new VisualElement { userData = info };
                chip.AddToClassList("bt-chip");
                chip.AddToClassList("bt-chip--" + info.Kind);
                chip.Add(MakeLabel(info.Icon, "bt-chip-icon", "f-bold"));
                chip.Add(MakeLabel(info.Text, "bt-chip-text", "f-bold"));
                if (info.Turns > 0)
                {
                    chip.Add(MakeLabel(info.Turns.ToString(), "bt-chip-turns", "f-bold"));
                }

                chip.RegisterCallback<PointerEnterEvent>(_ => ShowTip(chip, info, enemySide));
                chip.RegisterCallback<PointerLeaveEvent>(_ => HideTip());
                container.Add(chip);
            }
        }

        private void ShowTip(VisualElement chip, ChipInfo info, bool alignRight)
        {
            _tipTitle.text = info.Title;
            _tipBody.text = info.Body;
            var chipBox = chip.worldBound;
            var rootBox = _root.worldBound;
            const float tipWidth = 480f;
            var left = alignRight ? chipBox.xMax - rootBox.xMin - tipWidth : chipBox.xMin - rootBox.xMin;
            _tip.style.left = Mathf.Max(10f, left);
            _tip.style.top = chipBox.yMax - rootBox.yMin + 8f;
            SetVisible(_tip, true);
        }

        private void HideTip()
        {
            if (_tip != null)
            {
                SetVisible(_tip, false);
            }
        }

        // ---- ステータス ----

        private void ShowStatusTab(bool enemy)
        {
            _statusShowsEnemy = enemy;
            var fighter = enemy ? _state.Enemy : _state.Player;
            _tabPlayer.text = _state.Player.Name;
            _tabEnemy.text = _state.Enemy.Name;
            _tabPlayer.EnableInClassList(SelectedClass, !enemy);
            _tabEnemy.EnableInClassList(SelectedClass, enemy);

            _statusHp.text = Mathf.Max(0, fighter.Hp) + " / " + fighter.MaxHp;
            _statusAbility.text = fighter.Ability != null ? fighter.Ability.Name + " — " + fighter.Ability.Description : "なし";
            // メモリの上限があるのは主人公だけ（敵のデッキは上限なしで組んである）。敵は使っている量だけ出す
            var hero = enemy ? _heroIsEnemy : !_heroIsEnemy && _playAsEnemyId == null;
            _statusCost.text = hero ? fighter.Deck.TotalCost + " / " + fighter.Stats.CostCapacity : fighter.Deck.TotalCost.ToString();
            _statusCritical.text = DamageCalculator.CriticalRateOf(fighter, _engine.Rules) + "%";
            var effects = EffectsOf(fighter);
            var effectLines = new List<string>();
            foreach (var effect in effects)
            {
                effectLines.Add(effect.Text + "：" + effect.Body);
            }

            _statusEffects.text = effectLines.Count > 0 ? string.Join("\n", effectLines) : "なし";

            _statusCards.Clear();
            for (var i = 0; i < 3; i++)
            {
                _statusCards.Add(HandCard(fighter, i));
            }

            _skin?.PaintTabs();
            _skin?.SkinStatusCards(_statusCards);
        }

        private VisualElement HandCard(Fighter fighter, int handIndex)
        {
            var hand = Hands[handIndex];
            var stats = fighter.Stats[hand];
            var card = new VisualElement();
            card.AddToClassList("bt-card");
            if (handIndex == 2)
            {
                card.AddToClassList(LastClass);
            }

            var head = new VisualElement();
            head.AddToClassList("bt-card-head");
            head.AddToClassList("bt-card-head--" + HandKeys[handIndex]);
            var icon = new VisualElement();
            icon.AddToClassList("bt-card-icon");
            icon.AddToClassList("bt-menu-icon--" + HandKeys[handIndex]);
            head.Add(icon);
            head.Add(MakeLabel(HandLabel(hand) + (fighter.IsHandSealed(hand) ? "（封）" : string.Empty), "bt-card-name", "f-head"));
            head.Add(MakeLabel("Lv " + stats.Level, "bt-card-level", "f-head"));
            card.Add(head);

            var nums = new VisualElement();
            nums.AddToClassList("bt-card-nums");
            nums.Add(CardNumber("攻撃力", stats.Attack.ToString(), true));
            card.Add(nums);

            for (var j = 0; j < Slots.Length; j++)
            {
                var weapon = fighter.WeaponFor(hand, Slots[j]);
                var row = new VisualElement();
                row.AddToClassList("bt-weapon");
                if (j == 0)
                {
                    row.AddToClassList("bt-weapon--first");
                }

                row.Add(MakeLabel(SlotLabel(Slots[j]), "bt-weapon-slot"));
                var main = new VisualElement();
                main.AddToClassList("bt-weapon-main");
                if (weapon == null)
                {
                    main.Add(MakeLabel(string.Empty, "bt-weapon-name", "bt-weapon-name--none", "f-bold"));
                }
                else
                {
                    main.Add(MakeLabel(weapon.Name, "bt-weapon-name", "f-bold"));
                    var meta = "威力 " + weapon.Power + "　ダメージ " + DamageCalculator.BaseDamage(weapon, stats, 0) + "　メモリ " + weapon.Cost;
                    if (weapon.Cooldown > 0)
                    {
                        meta += "　休み " + weapon.Cooldown;
                    }

                    if (Slots[j] == WeaponSlot.Special)
                    {
                        meta += "　ゲージ " + _engine.GaugeCostOf(weapon);
                    }

                    main.Add(MakeLabel(meta, "bt-weapon-meta"));
                    foreach (var effect in weapon.Effects)
                    {
                        main.Add(MakeLabel(ArtsText.EffectLabel(effect), "bt-weapon-effect"));
                    }
                }

                row.Add(main);
                card.Add(row);
            }

            return card;
        }

        private static VisualElement CardNumber(string caption, string value, bool last)
        {
            var box = new VisualElement();
            box.AddToClassList("bt-card-num");
            if (last)
            {
                box.AddToClassList(LastClass);
            }

            box.Add(MakeLabel(caption, "bt-card-num-caption"));
            box.Add(MakeLabel(value, "bt-card-num-value", "f-head"));
            return box;
        }

        // ---- バトルログ ----

        private void RenderLog()
        {
            _logList.Clear();
            foreach (var line in _logLines)
            {
                var isTurn = line.StartsWith("――", StringComparison.Ordinal);
                _logList.Add(isTurn ? MakeLabel(line, "bt-log-line", "bt-log-line--turn") : MakeLabel(line, "bt-log-line"));
            }

            // いちばん下（最新）まで送る。並べ終わってからでないと高さが決まらないので、少し待つ
            _logList.schedule.Execute(() => _logList.scrollOffset = new Vector2(0, float.MaxValue)).StartingIn(20);
        }

        private void AddAbilityLog(Fighter fighter)
        {
            var ability = fighter.Deck.Ability;
            if (ability != null)
            {
                AddLog(fighter.Name + "のチャーム「" + ability.Name + "」：" + ability.Description);
            }
        }

        private void AddLog(string line)
        {
            _logLines.Add(line);
            if (_logLines.Count > MaxLogLines)
            {
                _logLines.RemoveRange(0, _logLines.Count - MaxLogLines);
            }
        }

        // ---- 小物 ----

        private Texture2D EnemyPortrait(string enemyId)
        {
            // 相手のIDは「en_ + キャラID」の約束（en_yankee → yankee）。
            // ちびキャラが無ければ通常の立ち絵、それも無ければ出さない
            if (_art == null || enemyId == null)
            {
                return null;
            }

            var characterId = enemyId.StartsWith("en_", StringComparison.Ordinal) ? enemyId.Substring(3) : enemyId;
            var texture = _art.Character(characterId, ChibiExpression);

            // 同じキャラの別の敵（en_yankee_rival など）は、最初の「_」までのキャラID（yankee）の絵を出す
            var underscore = characterId.IndexOf('_');
            if (texture == null && underscore > 0)
            {
                texture = _art.Character(characterId.Substring(0, underscore), ChibiExpression);
            }

            return texture;
        }

        private static Label MakeLabel(string text, params string[] classes)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            foreach (var name in classes)
            {
                label.AddToClassList(name);
            }

            return label;
        }

        private static string SlotLabel(WeaponSlot slot)
        {
            switch (slot)
            {
                case WeaponSlot.Main:
                    return "メイン";
                case WeaponSlot.Sub:
                    return "サブ";
                default:
                    return "スペシャル";
            }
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

        private static void SetImage(VisualElement element, Texture2D texture)
        {
            element.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        private static void SetVisible(VisualElement element, bool visible)
        {
            element.EnableInClassList(HiddenClass, !visible);
        }

        /// <summary>上の名前・レベル・HP・ゲージの表示（自分と相手で同じ形）。</summary>
        private sealed class FighterView
        {
            private readonly Label _name;
            private readonly Label _level;
            private readonly VisualElement _hpFill;
            private readonly VisualElement _hpLag;
            private readonly Label _hpText;
            private readonly VisualElement _gaugeFill;
            private readonly Label _gaugeText;

            /// <summary>
            /// スペシャルアーツをセットしている手（ゲージの「スペシャル」の字の横に手の絵。2026-12-07）。
            /// スペシャルはふつう1つの手にだけなので、ゲージが溜まったら「次はこの手が来るかも」と読める。
            /// </summary>
            private readonly VisualElement _specialHands;
            private string _specialKey;

            public FighterView(VisualElement root, string prefix)
            {
                _name = root.Q<Label>(prefix + "-name");
                _level = root.Q<Label>(prefix + "-level");
                _hpFill = root.Q(prefix + "-hp-fill");
                _hpLag = root.Q(prefix + "-hp-lag");
                _hpText = root.Q<Label>(prefix + "-hp-text");
                _gaugeFill = root.Q(prefix + "-gauge-fill");
                _gaugeText = root.Q<Label>(prefix + "-gauge-text");

                _specialHands = new VisualElement { pickingMode = PickingMode.Ignore };
                _specialHands.AddToClassList("bt-gauge-hands");
                var row = _gaugeFill.parent.parent;
                row.Insert(1, _specialHands);
            }

            private void ShowSpecialHands(Fighter fighter)
            {
                var specials = fighter.Deck != null ? fighter.Deck.Specials() : new List<WeaponDef>();
                var key = string.Join(",", specials.ConvertAll(w => w.Hand.ToString()));
                if (key == _specialKey)
                {
                    return;
                }

                _specialKey = key;
                _specialHands.Clear();
                foreach (var weapon in specials)
                {
                    var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                    icon.AddToClassList("bt-gauge-hand");
                    icon.AddToClassList("bt-gauge-hand--" + HandId.ToId(weapon.Hand));
                    _specialHands.Add(icon);
                }

                _specialHands.style.display = specials.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            }

            public void Show(Fighter fighter, int gaugeMax, int criticalRate)
            {
                _name.text = fighter.Name;
                var level = 0;
                foreach (var hand in Hands)
                {
                    level += fighter.Stats[hand].Level;
                }

                _level.text = "Lv 合計 " + level + "　会心 " + criticalRate + "%";
                SetHp(fighter.Hp, fighter.MaxHp);
                _gaugeFill.style.width = Length.Percent(gaugeMax > 0 ? Mathf.Min(100f, 100f * fighter.Gauge / gaugeMax) : 0f);
                _gaugeText.text = fighter.Gauge + " / " + gaugeMax;
                ShowSpecialHands(fighter);
            }

            /// <summary>HP だけを出す（演出の途中で、当たった瞬間に減らすときにも使う）。減った分は黄色い帯が少し遅れて追いかける。</summary>
            public void SetHp(int hp, int maxHp)
            {
                hp = Mathf.Max(0, hp);
                var width = Length.Percent(maxHp > 0 ? Mathf.Min(100f, 100f * hp / maxHp) : 0f);
                _hpFill.style.width = width;
                _hpLag.style.width = width;
                _hpText.text = "HP " + hp + " / " + maxHp;
            }
        }
    }
}

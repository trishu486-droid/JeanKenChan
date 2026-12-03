using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Battle
{
    /// <summary>
    /// バトル画面（UI Toolkit）。構造は BattleScreen.uxml、見た目は BattleScreen.uss。
    ///
    /// 操作:
    ///   左下で手（グー・チョキ・パー）を選ぶと、その右に技（メイン・サブ・スペシャル）が出る。
    ///   技を選ぶと右下に詳細が出て、「これで勝負！」（または選んでいる技をもう一度クリック）で出す。
    ///   キーボード: ↑↓で選ぶ、←→で手と技の列を行き来、Enter / Space で勝負。
    ///
    /// 1日の進行（<see cref="Flow.DayLoop"/>）から <see cref="Begin"/> で呼ばれ、決着したら勝ち負けを返す。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class BattleScreen : MonoBehaviour
    {
        private const string HiddenClass = "is-hidden";
        private const string SelectedClass = "is-selected";
        private const string UnavailableClass = "is-unavailable";
        private const string FocusedClass = "is-focused";
        private const int LogLines = 9;

        // バトルの絵は「<キャラID>_chibi.png」。無ければ ArtLibrary が通常の立ち絵で代わりに出す
        private const string ChibiExpression = "chibi";

        private static readonly Hand[] Hands = { Hand.Gu, Hand.Choki, Hand.Pa };
        private static readonly WeaponSlot[] Slots = { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special };

        [SerializeField]
        private ArtLibrary _art;

        private VisualElement _root;
        private VisualElement _background;
        private VisualElement _playerPortrait;
        private VisualElement _enemyPortrait;
        private Label _clash;
        private Label _turnNumber;
        private FighterView _playerView;
        private FighterView _enemyView;
        private VisualElement _handsColumn;
        private VisualElement _slotsColumn;
        private readonly Button[] _handButtons = new Button[3];
        private readonly Button[] _slotButtons = new Button[3];
        private Label _log;
        private Label _detailTitle;
        private Label _detailBody;
        private Label _detailStatus;
        private Button _go;
        private VisualElement _result;
        private Label _resultText;

        private BattleEngine _engine;
        private BattleState _state;
        private IBattleStrategy _enemyStrategy;
        private BattleRecord _record;
        private Action<bool, BattleRecord> _onFinished;
        private readonly List<string> _logLines = new List<string>();
        private int _handIndex;
        private int _slotIndex;
        private bool _slotsFocused;

        /// <summary>戦っている最中か（決着後、「つづける」を押すまでを含む）。</summary>
        public bool IsActive => _state != null;

        /// <summary>
        /// 1戦を始める。決着して「つづける」が押されたら、onFinished に勝ったかどうかと戦いの記録を渡す。
        /// 連戦（大会）のときは、同じ record を渡すと全試合の記録がまとまる。
        /// </summary>
        /// <param name="backgroundId">背景（Art/Backgrounds のファイル名）。null なら背景なし。</param>
        public void Begin(
            GameDatabase database,
            Fighter player,
            string enemyId,
            IRandomSource random,
            string backgroundId,
            Action<bool, BattleRecord> onFinished,
            BattleRecord record = null)
        {
            if (database == null)
            {
                throw new ArgumentNullException(nameof(database));
            }

            Bind();
            _onFinished = onFinished;
            _record = record ?? new BattleRecord();
            _engine = new BattleEngine(random);
            _enemyStrategy = new SimpleStrategy(random);
            var enemy = database.BuildEnemyFighter(enemyId);
            _state = _engine.Start(player, enemy);

            SetImage(_background, _art != null ? _art.Background(backgroundId) : null);
            SetImage(_playerPortrait, _art != null ? _art.Character("player", ChibiExpression) : null);
            SetImage(_enemyPortrait, EnemyPortrait(enemyId));

            _logLines.Clear();
            AddLog(enemy.Name + "が勝負を仕掛けてきた！");
            AddAbilityLog(player);
            AddAbilityLog(enemy);
            _clash.text = string.Empty;
            _handIndex = 0;
            _slotIndex = 0;
            _slotsFocused = false;
            SetVisible(_result, false);
            SetVisible(_root, true);
            Refresh();
        }

        /// <summary>手と技を選ぶ（0 始まり。開発用の自動撮影でも使う）。</summary>
        public void Select(int handIndex, int slotIndex)
        {
            if (_state == null)
            {
                return;
            }

            _handIndex = Mathf.Clamp(handIndex, 0, 2);
            _slotIndex = Mathf.Clamp(slotIndex, 0, 2);
            _slotsFocused = true;
            Refresh();
        }

        /// <summary>選んでいる技で勝負する。使えないときは何もしない。</summary>
        public void Confirm()
        {
            if (_state == null || _state.IsFinished)
            {
                return;
            }

            var action = SelectedAction;
            if (!_engine.CanAct(_state.Player, action).IsAvailable)
            {
                return;
            }

            var enemyAction = _enemyStrategy.Choose(_engine, _state, _state.Enemy, _state.Player);
            var result = _engine.ResolveTurn(_state, action, enemyAction);
            _record.Add(result);

            _clash.text = HandLabel(result.PlayerHand) + "　vs　" + HandLabel(result.EnemyHand) + "\n" + OutcomeLabel(result.Outcome);
            AddLog("―― " + result.TurnNumber + "ターン目 ――");
            foreach (var line in result.Log)
            {
                AddLog(line);
            }

            Refresh();
            if (_state.IsFinished)
            {
                _resultText.text = _state.Status == BattleStatus.PlayerWin ? "勝利！" : "敗北……";
                _clash.text = string.Empty;
                SetVisible(_result, true);
            }
        }

        /// <summary>開発用：その場で決着したことにする（自動撮影で使う）。</summary>
        public void DevFinish(bool won)
        {
            if (_state != null)
            {
                Close(won);
            }
        }

        private BattleAction SelectedAction => new BattleAction(Hands[_handIndex], Slots[_slotIndex]);

        private void OnEnable()
        {
            Bind();
            if (_state == null)
            {
                SetVisible(_root, false);
            }
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || _state == null)
            {
                return;
            }

            var confirm = keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                          keyboard.spaceKey.wasPressedThisFrame;
            if (_state.IsFinished)
            {
                if (confirm)
                {
                    Close(_state.Status == BattleStatus.PlayerWin);
                }

                return;
            }

            if (keyboard.upArrowKey.wasPressedThisFrame)
            {
                Move(-1);
            }
            else if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                Move(1);
            }
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
            {
                _slotsFocused = true;
                Refresh();
            }
            else if (keyboard.leftArrowKey.wasPressedThisFrame)
            {
                _slotsFocused = false;
                Refresh();
            }
            else if (confirm)
            {
                if (_slotsFocused)
                {
                    Confirm();
                }
                else
                {
                    _slotsFocused = true;
                    Refresh();
                }
            }
        }

        private void Move(int delta)
        {
            if (_slotsFocused)
            {
                _slotIndex = (_slotIndex + delta + 3) % 3;
            }
            else
            {
                _handIndex = (_handIndex + delta + 3) % 3;
            }

            Refresh();
        }

        private void Bind()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null || (_root != null && _root.panel == root.panel && _root.parent != null))
            {
                return;
            }

            JapaneseFont.Apply(root);
            _root = root.Q("battle");
            _background = root.Q("background");
            _playerPortrait = root.Q("player-portrait");
            _enemyPortrait = root.Q("enemy-portrait");
            _clash = root.Q<Label>("clash");
            _turnNumber = root.Q<Label>("turn-number");
            _playerView = new FighterView(root, "player");
            _enemyView = new FighterView(root, "enemy");
            _handsColumn = root.Q("hands");
            _slotsColumn = root.Q("slots");
            _log = root.Q<Label>("log");
            _detailTitle = root.Q<Label>("detail-title");
            _detailBody = root.Q<Label>("detail-body");
            _detailStatus = root.Q<Label>("detail-status");
            _go = root.Q<Button>("go");
            _result = root.Q("result");
            _resultText = root.Q<Label>("result-text");

            string[] handNames = { "hand-gu", "hand-choki", "hand-pa" };
            string[] slotNames = { "slot-main", "slot-sub", "slot-special" };
            for (var i = 0; i < 3; i++)
            {
                var index = i;
                _handButtons[i] = root.Q<Button>(handNames[i]);
                _handButtons[i].clicked += () => OnHandClicked(index);
                _slotButtons[i] = root.Q<Button>(slotNames[i]);
                _slotButtons[i].clicked += () => OnSlotClicked(index);
            }

            _go.clicked += Confirm;

            // キーボードはこのスクリプトで受ける。ボタンにフォーカスが残ると Enter で二重に勝負してしまうので、フォーカスさせない
            root.Query<Button>().ForEach(b => b.focusable = false);

            root.Q<Button>("result-continue").clicked += () =>
            {
                if (_state != null && _state.IsFinished)
                {
                    Close(_state.Status == BattleStatus.PlayerWin);
                }
            };
        }

        private void OnHandClicked(int index)
        {
            _handIndex = index;
            _slotsFocused = false;
            Refresh();
        }

        private void OnSlotClicked(int index)
        {
            // 選んでいる技をもう一度押したら勝負
            if (_slotIndex == index && _slotsFocused)
            {
                Confirm();
                return;
            }

            _slotIndex = index;
            _slotsFocused = true;
            Refresh();
        }

        private void Close(bool won)
        {
            var callback = _onFinished;
            var record = _record;
            _onFinished = null;
            _state = null;
            SetVisible(_root, false);
            callback?.Invoke(won, record);
        }

        // ---- 表示 ----

        private void Refresh()
        {
            var player = _state.Player;
            var enemy = _state.Enemy;
            // 戦っている間は「今のターン」、決着したら「かかったターン数」
            _turnNumber.text = (_state.IsFinished ? _state.TurnNumber : _state.TurnNumber + 1).ToString();
            _playerView.Show(player, _engine.Rules.GaugeMax);
            _enemyView.Show(enemy, _engine.Rules.GaugeMax);

            for (var i = 0; i < 3; i++)
            {
                var hand = Hands[i];
                var button = _handButtons[i];
                button.text = HandLabel(hand) + (player.IsHandSealed(hand) ? "（封）" : string.Empty);
                button.EnableInClassList(SelectedClass, i == _handIndex);
                button.EnableInClassList(UnavailableClass, !HasAvailableAction(player, hand));
            }

            for (var i = 0; i < 3; i++)
            {
                var action = new BattleAction(Hands[_handIndex], Slots[i]);
                var weapon = player.Deck.Get(action.Hand, action.Slot);
                var availability = _engine.CanAct(player, action);
                var button = _slotButtons[i];
                button.Q<Label>("weapon").text = weapon != null ? weapon.Name : "（なし）";
                button.Q<Label>("badge").text = weapon != null ? Badge(player, action, weapon) : string.Empty;
                button.EnableInClassList(SelectedClass, i == _slotIndex);
                button.EnableInClassList(UnavailableClass, !availability.IsAvailable);
            }

            _handsColumn.EnableInClassList(FocusedClass, !_slotsFocused);
            _slotsColumn.EnableInClassList(FocusedClass, _slotsFocused);
            ShowDetail(player);
            _log.text = string.Join("\n", _logLines);
        }

        private void ShowDetail(Fighter player)
        {
            var action = SelectedAction;
            var weapon = player.Deck.Get(action.Hand, action.Slot);
            var availability = _engine.CanAct(player, action);
            _go.SetEnabled(availability.IsAvailable && !_state.IsFinished);

            if (weapon == null)
            {
                _detailTitle.text = HandLabel(action.Hand) + " / " + SlotLabel(action.Slot);
                _detailBody.text = "この枠にはウェポンが入っていない。";
                _detailStatus.text = string.Empty;
                return;
            }

            var stats = player.Stats[action.Hand];
            var lines = new List<string>
            {
                "威力 " + weapon.Power + "　ダメージの目安 " +
                DamageCalculator.BaseDamage(weapon, stats, player.AttackBuff) +
                "　会心率 " + DamageCalculator.CriticalRate(stats, _engine.Rules) + "%",
            };

            var usage = new List<string>();
            if (weapon.Cooldown > 0)
            {
                usage.Add("使ったあと " + weapon.Cooldown + " ターン休み");
            }

            if (action.Slot == WeaponSlot.Special)
            {
                usage.Add("ゲージ " + _engine.GaugeCostOf(weapon) + " を使う（あいこなら使わない）");
            }

            if (usage.Count > 0)
            {
                lines.Add(string.Join("　", usage));
            }

            foreach (var effect in weapon.Effects)
            {
                lines.Add(EffectLabel(effect));
            }

            _detailTitle.text = weapon.Name + "（" + HandLabel(action.Hand) + " / " + SlotLabel(action.Slot) + "）";
            _detailBody.text = string.Join("\n", lines);
            _detailStatus.text = availability.IsAvailable ? string.Empty : availability.Reason;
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

            if (action.Slot == WeaponSlot.Special && fighter.Gauge < _engine.GaugeCostOf(weapon))
            {
                return "ゲージ不足";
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

        private void AddAbilityLog(Fighter fighter)
        {
            var ability = fighter.Deck.Ability;
            if (ability != null)
            {
                AddLog(fighter.Name + "の特殊能力「" + ability.Name + "」：" + ability.Description);
            }
        }

        private void AddLog(string line)
        {
            _logLines.Add(line);
            if (_logLines.Count > LogLines)
            {
                _logLines.RemoveRange(0, _logLines.Count - LogLines);
            }
        }

        private Texture2D EnemyPortrait(string enemyId)
        {
            // 相手のIDは「en_ + キャラID」の約束（en_yankee → yankee）。
            // ちびキャラが無ければ通常の立ち絵、それも無ければ出さない
            if (_art == null || enemyId == null)
            {
                return null;
            }

            var characterId = enemyId.StartsWith("en_", StringComparison.Ordinal) ? enemyId.Substring(3) : enemyId;
            return _art.Character(characterId, ChibiExpression);
        }

        private static string EffectLabel(WeaponEffect effect)
        {
            switch (effect.Type)
            {
                case WeaponEffectType.AttackBuff:
                    return "勝つと攻撃力 +" + effect.Amount + "（" + effect.Duration + "ターン）";
                case WeaponEffectType.SealHand:
                    var target = effect.TargetHand.HasValue ? "「" + HandLabel(effect.TargetHand.Value) + "」" : "出した手";
                    return "勝つと相手の" + target + "を " + effect.Duration + " ターン封じる";
                case WeaponEffectType.GaugeGain:
                    return "勝つとゲージ +" + effect.Amount;
                case WeaponEffectType.Heal:
                    return "勝つと HP を " + effect.Amount + " 回復";
                default:
                    return effect.Type.ToString();
            }
        }

        private static string OutcomeLabel(JankenOutcome outcome)
        {
            switch (outcome)
            {
                case JankenOutcome.Win:
                    return "勝ち！";
                case JankenOutcome.Lose:
                    return "負け……";
                default:
                    return "あいこ";
            }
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

        /// <summary>上の HP・ゲージ・状態の表示（自分と相手で同じ形）。</summary>
        private sealed class FighterView
        {
            private readonly Label _name;
            private readonly VisualElement _hpFill;
            private readonly Label _hpText;
            private readonly VisualElement _gaugeFill;
            private readonly Label _info;

            public FighterView(VisualElement root, string prefix)
            {
                _name = root.Q<Label>(prefix + "-name");
                _hpFill = root.Q(prefix + "-hp-fill");
                _hpText = root.Q<Label>(prefix + "-hp-text");
                _gaugeFill = root.Q(prefix + "-gauge-fill");
                _info = root.Q<Label>(prefix + "-info");
            }

            public void Show(Fighter fighter, int gaugeMax)
            {
                _name.text = fighter.Name;
                var hp = Mathf.Max(0, fighter.Hp);
                _hpFill.style.width = Length.Percent(fighter.MaxHp > 0 ? 100f * hp / fighter.MaxHp : 0f);
                _hpText.text = "HP " + hp + " / " + fighter.MaxHp;
                _gaugeFill.style.width = Length.Percent(gaugeMax > 0 ? Mathf.Min(100f, 100f * fighter.Gauge / gaugeMax) : 0f);

                var parts = new List<string> { "ゲージ " + fighter.Gauge + "/" + gaugeMax };
                if (fighter.Ability != null)
                {
                    parts.Add("特殊能力「" + fighter.Ability.Name + "」");
                }

                if (fighter.AttackBuff != 0)
                {
                    parts.Add("攻撃+" + fighter.AttackBuff + "（あと" + fighter.AttackBuffTurns + "）");
                }

                foreach (var hand in Hands)
                {
                    if (fighter.IsHandSealed(hand))
                    {
                        parts.Add(HandLabel(hand) + "封じ（あと" + fighter.SealTurnsOf(hand) + "）");
                    }
                }

                _info.text = string.Join("　", parts);
            }
        }
    }
}

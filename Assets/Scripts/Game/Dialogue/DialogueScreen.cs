using System;
using System.Collections.Generic;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 会話画面。背景・立ち絵・名前・セリフ・選択肢・日付を出す。
    /// 画面の構造は DialogueScreen.uxml、見た目は DialogueScreen.uss にあり、ここは動きだけを持つ。
    ///
    /// 出せるもの:
    ///   - 会話（<see cref="Play"/>）
    ///   - お知らせの文（<see cref="ShowSystemMessage"/>）
    ///   - 会話の選択肢と同じ見た目のメニュー（<see cref="ShowMenu"/>。行き先選びなどに使う）
    ///
    /// 操作: クリック / Space / Enter で次へ。選択肢はクリックか数字キー（1〜9）。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class DialogueScreen : MonoBehaviour
    {
        private const string HiddenClass = "is-hidden";
        private const string NarrationClass = "is-narration";

        [SerializeField]
        private ArtLibrary _art;

        private VisualElement _screen;
        private VisualElement _background;
        private VisualElement _portrait;
        private VisualElement _window;
        private VisualElement _face;
        private VisualElement _namePlate;
        private Label _speakerName;
        private Label _message;
        private VisualElement _nextIndicator;
        private VisualElement _choices;
        private VisualElement _hud;
        private Label _hudText;

        private GameDatabase _database;
        private DialoguePlayer _player;
        private DialogueStage _stage;
        private Action _onDialogueFinished;
        private Action _onSystemMessageClicked;
        private Action<int> _onMenuChosen;
        private int _menuCount;

        /// <summary>絵の一覧（背景や立ち絵があるかを調べるのに使う）。</summary>
        public ArtLibrary Art => _art;

        public bool IsPlaying => _player != null && !_player.IsFinished;

        /// <summary>会話の選択肢かメニューで、選ばれるのを待っている。</summary>
        public bool IsWaitingForChoice => _onMenuChosen != null || (_player != null && _player.IsWaitingForChoice);

        /// <summary>
        /// 会話を最初から再生する。最後まで進んだら onFinished を呼ぶ。
        /// </summary>
        /// <param name="player">再生する会話（GameSession.CreateDialoguePlayer で作る。選択肢の効果は進行状況に反映される）。</param>
        /// <param name="backgroundId">背景（Art/Backgrounds のファイル名）。null なら背景なし。</param>
        public void Play(GameDatabase database, DialoguePlayer player, string backgroundId, Action onFinished = null)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
            ResetState();
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _stage = new DialogueStage();
            _onDialogueFinished = onFinished;
            SetBackground(backgroundId);
            Render();
        }

        /// <summary>背景を変える。null なら背景なし（単色）。</summary>
        public void SetBackground(string backgroundId)
        {
            Bind();
            var texture = _art != null ? _art.Background(backgroundId) : null;
            _background.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        /// <summary>左上の日付などを出す。null なら隠す。</summary>
        public void SetHud(string text)
        {
            Bind();
            _hudText.text = text ?? string.Empty;
            SetVisible(_hud, !string.IsNullOrEmpty(text));
        }

        /// <summary>画面全体を出す・隠す（バトルなど別の画面を出している間は隠す）。</summary>
        public void SetScreenVisible(bool visible)
        {
            Bind();
            SetVisible(_screen, visible);
        }

        /// <summary>会話とは別の、お知らせの文を出す。クリックされたら onClick を呼ぶ。</summary>
        public void ShowSystemMessage(string text, Action onClick = null)
        {
            Bind();
            ResetState();
            _onSystemMessageClicked = onClick;
            ShowPlainWindow(text);
            SetVisible(_nextIndicator, onClick != null);
        }

        /// <summary>
        /// 文と選択肢を出して、選ばれたら onChosen に番号（0 始まり）を渡す。
        /// 会話の選択肢と同じ見た目。行き先選びなどに使う。
        /// </summary>
        public void ShowMenu(string prompt, IReadOnlyList<string> options, Action<int> onChosen)
        {
            if (options == null || options.Count == 0)
            {
                throw new ArgumentException("選択肢がありません。", nameof(options));
            }

            Bind();
            ResetState();
            _onMenuChosen = onChosen ?? throw new ArgumentNullException(nameof(onChosen));
            _menuCount = options.Count;
            ShowPlainWindow(prompt);
            SetVisible(_nextIndicator, false);
            FillChoices(options);
        }

        /// <summary>次のセリフへ。選択肢を待っているときは何もしない。</summary>
        public void Advance()
        {
            if (_onMenuChosen != null)
            {
                return;
            }

            if (_player == null)
            {
                if (_onSystemMessageClicked != null)
                {
                    var callback = _onSystemMessageClicked;
                    _onSystemMessageClicked = null;
                    callback();
                }

                return;
            }

            if (_player.IsFinished || _player.IsWaitingForChoice)
            {
                return;
            }

            _player.Advance();
            Render();
        }

        /// <summary>選択肢を選ぶ（0 始まり）。会話の選択肢にもメニューにも使える。</summary>
        public void Choose(int index)
        {
            if (_onMenuChosen != null)
            {
                if (index < 0 || index >= _menuCount)
                {
                    return;
                }

                var callback = _onMenuChosen;
                _onMenuChosen = null;
                SetVisible(_choices, false);
                callback(index);
                return;
            }

            if (_player == null || !_player.IsWaitingForChoice)
            {
                return;
            }

            if (index < 0 || index >= _player.Current.Choices.Count)
            {
                return;
            }

            _player.Choose(index);
            Render();
        }

        private void OnEnable()
        {
            Bind();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (IsWaitingForChoice)
            {
                for (var i = 0; i < 9; i++)
                {
                    if (keyboard[Key.Digit1 + i].wasPressedThisFrame || keyboard[Key.Numpad1 + i].wasPressedThisFrame)
                    {
                        Choose(i);
                        return;
                    }
                }

                return;
            }

            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame ||
                keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                Advance();
            }
        }

        private void Bind()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null || (_screen != null && _screen.panel == root.panel && _screen.parent != null))
            {
                return;
            }

            JapaneseFont.Apply(root);
            _screen = root.Q("screen");
            _background = root.Q("background");
            _portrait = root.Q("portrait");
            _window = root.Q("message-window");
            _face = root.Q("face");
            _namePlate = root.Q("name-plate");
            _speakerName = root.Q<Label>("speaker-name");
            _message = root.Q<Label>("message");
            _nextIndicator = root.Q("next-indicator");
            _choices = root.Q("choices");
            _hud = root.Q("hud");
            _hudText = root.Q<Label>("hud-text");

            _screen.RegisterCallback<PointerDownEvent>(OnPointerDown);
            SetVisible(_portrait, false);
            SetVisible(_face, false);
            SetVisible(_choices, false);
            SetVisible(_window, false);
            SetVisible(_hud, false);
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            // 選択肢を待っているときはボタンに任せる
            if (evt.button != 0 || IsWaitingForChoice)
            {
                return;
            }

            Advance();
        }

        /// <summary>前に出していた会話・お知らせ・メニューの続きを捨てる。</summary>
        private void ResetState()
        {
            _player = null;
            _onDialogueFinished = null;
            _onSystemMessageClicked = null;
            _onMenuChosen = null;
            _menuCount = 0;
        }

        /// <summary>名前も顔も立ち絵も無い、地の文だけのウィンドウ。</summary>
        private void ShowPlainWindow(string text)
        {
            SetVisible(_window, true);
            SetVisible(_face, false);
            SetVisible(_namePlate, false);
            SetVisible(_choices, false);
            SetVisible(_portrait, false);
            _window.AddToClassList(NarrationClass);
            _speakerName.text = string.Empty;
            _message.text = text ?? string.Empty;
        }

        private void Render()
        {
            if (_player.IsFinished)
            {
                SetVisible(_window, false);
                SetVisible(_choices, false);
                var finished = _player;
                var callback = _onDialogueFinished;
                _onDialogueFinished = null;
                callback?.Invoke();

                // 終わったときの処理で次の会話やお知らせが始まっていなければ、再生を終える
                if (_player == finished)
                {
                    _player = null;
                }

                return;
            }

            var node = _player.Current;
            _stage.Show(node);

            ShowPortrait();
            ShowWindow(node);
            ShowChoices(node);
        }

        private void ShowPortrait()
        {
            var texture = _art != null ? _art.Character(_stage.PortraitCharacterId, _stage.PortraitExpression) : null;
            SetVisible(_portrait, texture != null);
            _portrait.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        private void ShowWindow(DialogueNode node)
        {
            SetVisible(_window, true);

            var name = _database.SpeakerName(_stage.SpeakerId);
            _speakerName.text = name ?? string.Empty;
            SetVisible(_namePlate, !string.IsNullOrEmpty(name));
            _window.EnableInClassList(NarrationClass, _stage.IsNarration);

            var face = _stage.PlayerFaceExpression != null && _art != null
                ? _art.Character(DialogueStage.PlayerId, _stage.PlayerFaceExpression)
                : null;
            SetVisible(_face, face != null);
            _face.style.backgroundImage = face != null ? new StyleBackground(face) : StyleKeyword.None;

            _message.text = node.Text ?? string.Empty;
            SetVisible(_nextIndicator, !node.HasChoices);
        }

        private void ShowChoices(DialogueNode node)
        {
            if (!node.HasChoices)
            {
                _choices.Clear();
                SetVisible(_choices, false);
                return;
            }

            var texts = new List<string>();
            foreach (var choice in node.Choices)
            {
                texts.Add(choice.Text);
            }

            FillChoices(texts);
        }

        private void FillChoices(IReadOnlyList<string> texts)
        {
            _choices.Clear();
            SetVisible(_choices, true);
            for (var i = 0; i < texts.Count; i++)
            {
                var index = i;
                var button = new Button(() => Choose(index))
                {
                    text = (i + 1) + ". " + texts[i],
                };
                button.AddToClassList("dlg-choice");
                _choices.Add(button);
            }
        }

        private static void SetVisible(VisualElement element, bool visible)
        {
            element.EnableInClassList(HiddenClass, !visible);
        }
    }
}

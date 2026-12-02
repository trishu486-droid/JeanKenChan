using System;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 会話画面。背景・立ち絵・名前・セリフ・選択肢を出す。
    /// 画面の構造は DialogueScreen.uxml、見た目は DialogueScreen.uss にあり、ここは動きだけを持つ。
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

        private GameDatabase _database;
        private DialoguePlayer _player;
        private DialogueStage _stage;
        private Action _onSystemMessageClicked;

        /// <summary>会話が最後まで進んだ。</summary>
        public event Action Finished;

        public bool IsPlaying => _player != null && !_player.IsFinished;

        public bool IsWaitingForChoice => _player != null && _player.IsWaitingForChoice;

        /// <summary>
        /// 会話を最初から再生する。
        /// </summary>
        /// <param name="backgroundId">背景（行き先ID）。null なら背景なし。</param>
        public void Play(GameDatabase database, DialogueDef dialogue, GameProgress progress, string backgroundId)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));
            _player = new DialoguePlayer(dialogue, progress);
            _stage = new DialogueStage();
            _onSystemMessageClicked = null;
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

        /// <summary>会話とは別の、お知らせの文を出す。クリックされたら onClick を呼ぶ。</summary>
        public void ShowSystemMessage(string text, Action onClick = null)
        {
            Bind();
            _player = null;
            _onSystemMessageClicked = onClick;
            SetVisible(_window, true);
            SetVisible(_face, false);
            SetVisible(_namePlate, false);
            SetVisible(_choices, false);
            _window.AddToClassList(NarrationClass);
            _speakerName.text = string.Empty;
            _message.text = text;
            SetVisible(_nextIndicator, onClick != null);
        }

        /// <summary>次のセリフへ。選択肢を待っているときは何もしない。</summary>
        public void Advance()
        {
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

        /// <summary>選択肢を選ぶ（0 始まり）。</summary>
        public void Choose(int index)
        {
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

            _screen.RegisterCallback<PointerDownEvent>(OnPointerDown);
            SetVisible(_portrait, false);
            SetVisible(_face, false);
            SetVisible(_choices, false);
            SetVisible(_window, false);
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

        private void Render()
        {
            if (_player.IsFinished)
            {
                SetVisible(_window, false);
                SetVisible(_choices, false);
                var finished = _player;
                Finished?.Invoke();

                // Finished の中で次の会話やお知らせが始まっていなければ、再生を終える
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
            _choices.Clear();
            SetVisible(_choices, node.HasChoices);
            if (!node.HasChoices)
            {
                return;
            }

            for (var i = 0; i < node.Choices.Count; i++)
            {
                var index = i;
                var button = new Button(() => Choose(index))
                {
                    text = (i + 1) + ". " + node.Choices[i].Text,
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

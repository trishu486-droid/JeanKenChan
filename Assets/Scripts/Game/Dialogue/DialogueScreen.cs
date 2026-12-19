using System;
using System.Collections;
using System.Collections.Generic;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Text;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Daily;
using JeanKenChan.Game.Flow;
using JeanKenChan.Game.Jakecchi;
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
    ///   - ゲームオーバーの表示（<see cref="ShowGameOver"/>）
    ///
    /// 操作: クリック / Space / Enter で次へ。選択肢はクリックか数字キー（1〜9）。
    ///
    /// 見た目は町の中の画面（日常・バトル）と同じマンガのインク：墨色のななめの板に太い黒のふちと右下の影、文字はクリーム色。
    /// ななめの形は USS では出せないので、<see cref="JkShape"/> を部品の下に敷く（<see cref="Skin"/>）。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class DialogueScreen : MonoBehaviour
    {
        private const string HiddenClass = "is-hidden";
        private const string NarrationClass = "is-narration";
        private const string BackClass = "dlg-back";
        private const string HoverClass = "is-hover";

        /// <summary>場面転換（背景が変わるノード）で暗くなるまでの秒数。</summary>
        private const float FadeOutSeconds = 0.35f;

        /// <summary>真っ暗のまま待つ秒数。</summary>
        private const float FadeHoldSeconds = 0.2f;

        /// <summary>新しい背景が明るくなるまでの秒数。</summary>
        private const float FadeInSeconds = 0.5f;
        private const float Slant = 0.2126f; // tan(12°)。日常・バトルのカードと同じ
        private const float Gentle = 0.06f; // 大きな板はゆるく

        private static readonly Color Ink = Rgba(21, 20, 27);
        private static readonly Color CardFill = Rgba(26, 24, 34, 0.94f);
        private static readonly Color Cream = Rgba(255, 244, 220);
        private static readonly Color Yellow = Rgba(255, 210, 63);
        private static readonly Color Red = Rgba(255, 77, 94);
        private static readonly Color Shadow = Rgba(0, 0, 0, 0.55f);

        [SerializeField]
        private ArtLibrary _art;

        private VisualElement _screen;
        private VisualElement _fade;
        private string _backgroundId;
        private bool _switching;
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

        /// <summary>日付の下の体力のゲージ（2026-12-09・本人「常に出して」）。日付の札と一緒に出る。</summary>
        private StaminaGauge _stamina;

        /// <summary>会話の途中のお知らせを待っているときの、クリックされたときの処理。</summary>
        private Action _onNoticeClicked;

        /// <summary>会話の途中で「手に入れた！」と出したチャーム（<see cref="TakeAnnouncedAbility"/>）。</summary>
        private readonly HashSet<string> _announcedAbilityIds = new HashSet<string>();
        private VisualElement _gameOver;
        private Label _gameOverSub;

        private GameDatabase _database;
        private DialoguePlayer _player;
        private DialogueStage _stage;
        private Action _onDialogueFinished;
        private Action _onSystemMessageClicked;
        private Action<int> _onMenuChosen;
        private int _menuCount;

        /// <summary>
        /// 選択肢の付いたノードの文を出して、クリックを待っている（2026-12-16・本人「相手の返答が来てクリックしてから、選択肢を出して欲しい」。
        /// handoff 69）。クリックされたら選択肢を出す。
        /// </summary>
        private bool _choicesPending;

        /// <summary>電話のまま会話が終わっても切らない（デートの行き先を電話のまま選ぶ。handoff 69）。</summary>
        private bool _keepCallOpen;

        /// <summary>絵の一覧（背景や立ち絵があるかを調べるのに使う）。</summary>
        public ArtLibrary Art => _art;

        public bool IsPlaying => _player != null && !_player.IsFinished;

        /// <summary>今出している背景の id。会話のノードで切り替わったら、その id になる。</summary>
        public string CurrentBackgroundId => _backgroundId;

        /// <summary>会話の選択肢かメニューで、選ばれるのを待っている。</summary>
        public bool IsWaitingForChoice => _onMenuChosen != null || (_player != null && _player.IsWaitingForChoice && !_choicesPending);

        /// <summary>電話がつながったまま（<see cref="Play"/> の keepCallOpen で、会話が終わっても切っていない）。</summary>
        public bool InCall => _stage != null && _stage.InCall && IsPhoneShowing && _hangUpRoutine == null;

        /// <summary>
        /// ジャケッチの案内（ノードの "jakecchiGuide"）を開いて、とじるまで待つ処理。1日の進行（DayLoop）が入れる。
        /// 案内のあるノードから進めると、これを流し終えてから次のノードへ進む。null なら案内は飛ばす。
        /// </summary>
        public Func<GameDatabase, GameProgress, IReadOnlyList<JakecchiGuideStep>, IEnumerator> JakecchiGuideRunner { get; set; }

        /// <summary>
        /// 会話のノードの "music"（曲の id か "day"）を流す処理。1日の進行（DayLoop）が入れる。null なら曲は変えない。
        /// </summary>
        public Action<string> MusicRunner { get; set; }

        /// <summary>
        /// 会話のノードの "minigame" を遊ぶ処理（2026-12-11。たぬきゲーム）。1日の進行（DayLoop）が入れる。
        /// ミニゲームを出して、終わったら <see cref="DialoguePlayer.FinishMinigame"/> まで呼ぶ（会話は次のノードへ進む）。
        /// null なら、遊ばずにいちばん小さいちびで終えたことにする。
        /// </summary>
        public Func<DialogueNode, DialoguePlayer, IEnumerator> MinigameRunner { get; set; }

        /// <summary>
        /// 場面転換（ちび主人公ダッシュ）。会話の途中の "transition": "dash" に使う（handoff 38）。null ならいつものフェード。
        /// </summary>
        public SceneTransition Transition { get; set; }

        /// <summary>お知らせのノード（"notice"）の字の色（アナウンスと同じ緑）。</summary>
        private const string NoticeColor = "#4CD66A";

        /// <summary>
        /// 会話を最初から再生する。最後まで進んだら onFinished を呼ぶ。
        /// </summary>
        /// <param name="player">再生する会話（GameSession.CreateDialoguePlayer で作る。選択肢の効果は進行状況に反映される）。</param>
        /// <param name="backgroundId">背景（Art/Backgrounds のファイル名）。null なら背景なし。</param>
        /// <param name="outgoingCall">
        /// 主人公からかける電話（日常画面の「LIME」）。最初の "call" のノードを「発信中…」にして、少しで相手が出る。
        /// </param>
        /// <param name="keepCallOpen">
        /// 通話中のまま会話が終わっても電話を切らず、最後の文も出したままにする（デートの行き先を電話のまま選ぶ。handoff 69）。
        /// そのあと <see cref="ShowMenu"/>（prompt は null）・<see cref="ContinueCall"/>・<see cref="HangUpCall"/> で続ける。
        /// </param>
        public void Play(GameDatabase database, DialoguePlayer player, string backgroundId, Action onFinished = null, bool outgoingCall = false,
            bool keepCallOpen = false)
        {
            _database = database ?? throw new ArgumentNullException(nameof(database));

            // 前の会話が途中だったら、その背景の音は止める
            if (_player != null)
            {
                SePlayer.StopAmbience();
            }

            ResetState();
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _stage = new DialogueStage();
            _nextCallOutgoing = outgoingCall;
            _keepCallOpen = keepCallOpen;
            HidePhone();
            _onDialogueFinished = onFinished;
            SetBackground(backgroundId);
            Render();
        }

        /// <summary>
        /// つながったままの電話で、続きの会話を流す（デートの行き先を選んだあとの、相手のひと言。handoff 69）。
        /// 会話が終わったら電話を切る。電話がつながっていなければ、ふつうの会話として流す。
        /// </summary>
        public void ContinueCall(DialoguePlayer player, Action onFinished = null)
        {
            if (!InCall)
            {
                Play(_database, player, _backgroundId, onFinished);
                return;
            }

            var stage = _stage;
            ResetState();
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _stage = stage;
            _keepCallOpen = false;
            _onDialogueFinished = onFinished;
            Render();
        }

        /// <summary>つながったままの電話を切る（切れた音と「通話終了」→ 枠をしまう。しまい終わるのは <see cref="IsPhoneShowing"/> で待つ）。</summary>
        public void HangUpCall()
        {
            Bind();
            ResetState();
            SetVisible(_window, false);
            SetVisible(_choices, false);
            SetVisible(_nextIndicator, false);
            if (_stage != null && _stage.InCall)
            {
                _stage.HangUp();
                EndCall();
            }
        }

        /// <summary>背景を変える。null なら背景なし（単色）。</summary>
        public void SetBackground(string backgroundId)
        {
            Bind();
            _backgroundId = backgroundId;
            var texture = _art != null ? _art.Background(backgroundId) : null;
            _background.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        /// <summary>左上の日付などを出す。null なら隠す。</summary>
        /// <summary>主人公の名前（名前入力で決めたもの。null なら「主人公」）。名前の札と、文の中の {player} に使う。</summary>
        public string PlayerName { get; set; }

        public void SetHud(string text)
        {
            Bind();
            _hudText.text = text ?? string.Empty;
            SetHudVisible(!string.IsNullOrEmpty(text));
        }

        /// <summary>体力のゲージを、すぐにその値にする（朝・セーブを読んだときなど）。</summary>
        public void SetStamina(int value, int max)
        {
            Bind();
            _stamina.Set(value, max);
            SetHudVisible(IsShown(_hud));
        }

        /// <summary>体力のゲージを、今の値から delta だけぎゅいーんと動かす（「体力 -30」の行を出すときなど）。</summary>
        public void ChangeStamina(int delta)
        {
            Bind();
            if (delta != 0 && _stamina.HasValue)
            {
                _stamina.AnimateTo(_stamina.Value + delta);
            }
        }

        /// <summary>
        /// 体力のゲージを、本当の値に合わせる（行動の終わりなど）。行に出なかった分があっても、
        /// 次の朝に急に増えたり減ったりしないように、ここでそろえておく。
        /// </summary>
        public void SyncStamina(int value)
        {
            Bind();
            if (_stamina.HasValue && _stamina.Value != value)
            {
#if DEVELOPMENT_BUILD
                Debug.Log("[体力ゲージ] ずれていた：ゲージ " + _stamina.Value + " / 本当 " + value);
#endif
                _stamina.AnimateTo(value);
            }
        }

        private void SetHudVisible(bool visible)
        {
            SetVisible(_hud, visible);
            SetVisible(_stamina, visible && _stamina.HasValue);
        }

        private static bool IsShown(VisualElement element)
        {
            return element != null && !element.ClassListContains(HiddenClass);
        }

        /// <summary>画面全体を出す・隠す（バトルなど別の画面を出している間は隠す）。</summary>
        public void SetScreenVisible(bool visible)
        {
            Bind();
            SetVisible(_screen, visible);
        }

        /// <summary>文のウィンドウ・選択肢・立ち絵をしまって、背景だけにする（場所を移動する転換のあいだ）。</summary>
        public void ClearStage()
        {
            Bind();
            ResetState();
            SetVisible(_window, false);
            SetVisible(_choices, false);
            SetVisible(_portrait, false);
            SetVisible(_nextIndicator, false);
            HidePhone();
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
        /// 画面いっぱいに「GAME OVER」を出す。クリック（Space / Enter）されたら消して onClick を呼ぶ。
        /// </summary>
        public void ShowGameOver(string sub, Action onClick)
        {
            Bind();
            ResetState();
            SetVisible(_window, false);
            SetVisible(_choices, false);
            SetVisible(_portrait, false);
            SetHudVisible(false);
            _gameOverSub.text = sub ?? string.Empty;
            SetVisible(_gameOver, true);
            _onSystemMessageClicked = () =>
            {
                SetVisible(_gameOver, false);
                onClick?.Invoke();
            };
        }

        /// <summary>
        /// 文と選択肢を出して、選ばれたら onChosen に番号（0 始まり）を渡す。
        /// 会話の選択肢と同じ見た目。行き先選びなどに使う。
        /// prompt が null なら、文のウィンドウは今のまま（電話の最後のセリフ「どこ行く？」を出したまま選ぶ。handoff 69）。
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
            if (prompt != null)
            {
                ShowPlainWindow(prompt);
            }

            SetVisible(_nextIndicator, false);
            FillChoices(options);
        }

        /// <summary>次のセリフへ。選択肢を待っているときは何もしない。</summary>
        public void Advance()
        {
            if (IsLogOpen)
            {
                return;
            }

            // 会話の途中のお知らせ（チャームを手に入れた、など）
            if (_onNoticeClicked != null)
            {
                var noticeClicked = _onNoticeClicked;
                _onNoticeClicked = null;
                noticeClicked();
                return;
            }

            if (_onMenuChosen != null || _switching)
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

            if (_player.IsFinished)
            {
                return;
            }

            // LIME の呼び出し中：かかってきた電話は出てから次へ、かけた電話は相手が出るだけ
            if (HandleCallInput())
            {
                return;
            }

            // 選択肢の付いた文を読んでクリックされたら、選択肢を出す（handoff 69）
            if (_choicesPending)
            {
                RevealChoices();
                return;
            }

            if (_player.IsWaitingForChoice)
            {
                return;
            }

            // ジャケッチの案内のあるノード：ジャケッチを開いて、とじてから次へ
            if (_player.Current.HasJakecchiGuide && JakecchiGuideRunner != null)
            {
                StartCoroutine(RunJakecchiGuide(_player.Current));
                return;
            }

            // ミニゲームのあるノード：セリフのあとにミニゲームを遊んで、終わったら次へ
            if (_player.IsWaitingForMinigame)
            {
                if (MinigameRunner != null)
                {
                    StartCoroutine(RunMinigame(_player.Current));
                    return;
                }

                _player.FinishMinigame(_database.Minigame(_player.Current.Minigame), 0, null);
                Render();
                return;
            }

            _player.Advance();
            Render();
        }

        private IEnumerator RunMinigame(DialogueNode node)
        {
            _switching = true;
            SetVisible(_nextIndicator, false);
            var player = _player;
            yield return MinigameRunner(node, player);
            _switching = false;
            if (_player == player && player.Current != node)
            {
                Render();
            }
        }

        private IEnumerator RunJakecchiGuide(DialogueNode node)
        {
            _switching = true;
            SetVisible(_nextIndicator, false);
            var player = _player;

            // 案内で付けるチャームは、ジャケッチを開く前に「チャーム『おかわり』を手に入れた！」と音つきで出す
            // （2026-12-09・本人。会話の中で受け取るときは音を鳴らさず、ここで出す）
            foreach (var step in node.JakecchiGuide)
            {
                if (step.Task == JakecchiGuideTask.Charm && step.Id != null && _database != null &&
                    _announcedAbilityIds.Add(step.Id))
                {
                    yield return Notice("チャーム『" + _database.Ability(step.Id).Name + "』を手に入れた！", step.Id);
                }
            }

            yield return JakecchiGuideRunner(_database, player.Progress, node.JakecchiGuide);
            _switching = false;
            if (_player == player && player.Current == node)
            {
                player.Advance();
                Render();
            }
        }

        /// <summary>会話の途中のお知らせ（手に入れた・上がった色の青、se_exp_up）。クリックされるまで待つ。会話の続きは捨てない。</summary>
        private IEnumerator Notice(string text, string charmId = null)
        {
            ShowPlainWindow(string.Empty);
            if (charmId != null)
            {
                ShowCharmPicture(charmId);
            }

            SetMessage("<color=#7CC8FF>" + text + "</color>");
            AddLog(null, "<color=#7CC8FF>" + text + "</color>");
            SetVisible(_nextIndicator, true);
            SePlayer.Play(SeIds.ExpUp);
            var clicked = false;
            _onNoticeClicked = () => clicked = true;
            while (!clicked)
            {
                yield return null;
            }

            SetVisible(_nextIndicator, false);
            HideCharmPicture();
        }

        /// <summary>
        /// 会話の中で（ジャケッチの案内の前に）もう「手に入れた！」と出したチャームなら true（1回だけ）。
        /// 1日の進行が、会話のあとのお知らせで同じことを2回出さないように見る。
        /// </summary>
        public bool TakeAnnouncedAbility(string abilityId)
        {
            return abilityId != null && _announcedAbilityIds.Remove(abilityId);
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

            if (_player == null || !_player.IsWaitingForChoice || _switching)
            {
                return;
            }

            // 選択肢を出す前でも、数字（開発用の撮影の "c0" など）で選べる
            _choicesPending = false;

            if (index < 0 || index >= _player.Current.Choices.Count)
            {
                return;
            }

            // 選択肢でもらった経験値でレベルが上がったら、行動の終わりの演出にまとめる（DayLoop が取り出す）
            AddLog(null, PlayerNames.Fill(_player.Current.Choices[index].Text, PlayerName), isChoice: true);
            var outcome = _player.Choose(index);
            if (outcome != null)
            {
                _choiceLevelUps.AddRange(outcome.LevelUps());

                // 選択肢で体力が変わったら、音を鳴らして左上のゲージを動かす（2026-12-08。今のデータでは使っていない）
                if (outcome.StaminaChange != 0)
                {
                    SePlayer.Play(outcome.StaminaChange > 0 ? SeIds.StaminaUp : SeIds.StaminaDown);
                    ChangeStamina(outcome.StaminaChange);
                }
            }
            Render();
        }

        private void OnEnable()
        {
            Bind();
        }

        private void Update()
        {
            AnimatePhone();
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            // ログを開いているあいだは、ログの操作だけ
            if (HandleLogKeys(keyboard))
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

            Skin();
            _screen.RegisterCallback<PointerDownEvent>(OnPointerDown);
            SetVisible(_portrait, false);
            SetVisible(_face, false);
            SetVisible(_choices, false);
            SetVisible(_window, false);
            SetHudVisible(false);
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
            // 場面転換の途中なら、やめて明るく戻す
            if (_switching)
            {
                StopAllCoroutines();
                _switching = false;
            }

            if (_fade != null)
            {
                _fade.style.opacity = 0f;
            }

            ClearFigures();
            _player = null;
            _onDialogueFinished = null;
            _onSystemMessageClicked = null;
            _onNoticeClicked = null;
            _onMenuChosen = null;
            _menuCount = 0;
            _choicesPending = false;
            HideGymParts();
            HideTimePassParts();
            HideCharmPicture();
            if (_movieBack != null)
            {
                _video.Stop();
                SetVisible(_movieBack, false);
            }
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
            SetMessage(text);
            AddLog(null, text);
        }

        private void Render()
        {
            if (_player.IsFinished)
            {
                // 会話の最後の文の効果音（立ち去る足音など）は、会話が終わっても最後まで鳴らす（handoff 43）

                // 会話が終わったら背景の音は止める（曲は止めない）
                SePlayer.StopAmbience();

                // 通話中のまま終わったら、そこで電話を切る。
                // 切らずにおくときは、最後のセリフも出したままにする（そのまま行き先を選ぶ。handoff 69）
                if (_stage != null && _stage.InCall && _keepCallOpen)
                {
                    SetVisible(_nextIndicator, false);
                }
                else
                {
                    if (_stage != null && _stage.InCall)
                    {
                        _stage.HangUp();
                        EndCall();
                    }

                    SetVisible(_window, false);
                }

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

            // 長い効果音（走って逃げる足音など）は、次のセリフに進んだら止める
            SePlayer.FadeOutCue();

            var node = _player.Current;
            if (!string.IsNullOrEmpty(node.Background) && node.Background != _backgroundId && _fade != null)
            {
                // 電話が切れてから場面が変わる（"call": "end" のノードは、そのノードを出す前に切れる）
                if (node.Call == DialogueNode.CallEnd && _stage.InCall)
                {
                    _stage.HangUp();
                    EndCall();
                }

                // 会話の途中で別の場所へ移るところは、ちび主人公ダッシュ（handoff 38）
                StartCoroutine(node.Transition == DialogueNode.TransitionDash && Transition != null
                    ? DashScene(node)
                    : SwitchScene(node));
                return;
            }

            ShowNode(node);
        }

        private void ShowNode(DialogueNode node)
        {
            // その場で時間がたつだけのノード：白い縁の枠の中で、ちびすずがロゴにからむ（handoff 44・45）
            if (node.IsTimePass)
            {
                StartCoroutine(RunTimePass(node));
                return;
            }

            // 映像を流すノード（handoff 81）
            if (node.HasMovie)
            {
                StartCoroutine(RunMovie(node));
                return;
            }

            // 文のある選択肢は、文を読んでクリックしてから出す（handoff 69）。文が無ければすぐ出す
            _choicesPending = node.HasChoices && !string.IsNullOrEmpty(node.Text);
            _stage.Show(node);
            PlaySounds(node);
            if (!string.IsNullOrEmpty(node.Music))
            {
                MusicRunner?.Invoke(node.Music);
            }
            ShowCall();

            ShowPortrait();
            ShowWindow(node);
            ShowChoices(node);
        }

        /// <summary>
        /// 背景が変わるノード：文と立ち絵を消して暗転 → 背景を変える → 明るくしてから文を出す。
        /// 背景の音は、新しい場面が明るくなるのと同時に変わる。
        /// </summary>
        private IEnumerator SwitchScene(DialogueNode node)
        {
            _switching = true;
            SetVisible(_window, false);
            SetVisible(_choices, false);
            SetVisible(_portrait, false);

            // 電話を切ったところなら、枠がしまわれてから暗くする
            while (_hangUpRoutine != null)
            {
                yield return null;
            }

            yield return FadeTo(1f, FadeOutSeconds);
            SetBackground(node.Background);
            yield return WaitSeconds(FadeHoldSeconds);

            if (!string.IsNullOrEmpty(node.Ambience))
            {
                SePlayer.PlayAmbience(node.Ambience);
            }

            yield return FadeTo(0f, FadeInSeconds);
            _switching = false;
            ShowNode(node);
        }

        /// <summary>
        /// 背景が変わるノード（"transition": "dash"）：今の画面を写し取って、その下を次の背景だけにし、
        /// 行き先へ移動するときと同じちび主人公ダッシュで切り替えてから文を出す（se_scene も鳴らす）。
        /// </summary>
        private IEnumerator DashScene(DialogueNode node)
        {
            _switching = true;
            SetVisible(_nextIndicator, false);

            // 電話を切ったところなら、枠がしまわれてから
            while (_hangUpRoutine != null)
            {
                yield return null;
            }

            if (!Transition.IsHolding)
            {
                yield return Transition.Capture();
            }

            SetVisible(_window, false);
            SetVisible(_choices, false);
            SetVisible(_portrait, false);
            SetBackground(node.Background);
            SePlayer.Play(SeIds.Scene);
            if (!string.IsNullOrEmpty(node.Ambience))
            {
                SePlayer.PlayAmbience(node.Ambience);
            }

            yield return Transition.Dash();
            _switching = false;
            ShowNode(node);
        }

        private IEnumerator FadeTo(float target, float seconds)
        {
            var from = _fade.resolvedStyle.opacity;
            for (var t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                _fade.style.opacity = Mathf.Lerp(from, target, t / seconds);
                yield return null;
            }

            _fade.style.opacity = target;
        }

        private static IEnumerator WaitSeconds(float seconds)
        {
            for (var t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                yield return null;
            }
        }

        /// <summary>ノードの効果音を1回鳴らし、背景の音を切り替える（"none" なら止める。書いていなければそのまま）。</summary>
        private static void PlaySounds(DialogueNode node)
        {
            if (!string.IsNullOrEmpty(node.Ambience))
            {
                SePlayer.PlayAmbience(node.Ambience);
            }

            if (!string.IsNullOrEmpty(node.Se))
            {
                SePlayer.PlayCue(node.Se);
            }
        }

        private void ShowWindow(DialogueNode node)
        {
            SetVisible(_window, true);

            // ゲームからのお知らせ（"notice"。LIME を交換した、など）：名前も顔も出さず、かっこ書き・緑の字・ピンポーン（handoff 37）
            if (node.IsNotice)
            {
                SetVisible(_namePlate, false);
                SetVisible(_face, false);
                _speakerName.text = string.Empty;
                _window.AddToClassList(NarrationClass);
                var notice = "<color=" + NoticeColor + ">（" + PlayerNames.Fill(node.Text, PlayerName) + "）</color>";
                SetMessage(notice);
                AddLog(null, notice);
                SePlayer.Play(SeIds.Notice);
                SetVisible(_nextIndicator, !node.HasChoices || _choicesPending);
                return;
            }

            // 主人公のセリフは、名前入力で決めた名前で出す
            var name = _stage.SpeakerId == DialogueStage.PlayerId ? PlayerNames.Display(PlayerName) : _database.SpeakerName(_stage.SpeakerId);
            _speakerName.text = name ?? string.Empty;
            SetVisible(_namePlate, !string.IsNullOrEmpty(name));
            _window.EnableInClassList(NarrationClass, _stage.IsNarration);

            // 主人公の小さい顔アイコンは出さない（2026-12-13・本人「なくてもいいんじゃない？」。handoff 67）。名前の札で分かる
            SetVisible(_face, false);

            var text = PlayerNames.Fill(node.Text, PlayerName);
            SetMessage(text);
            AddLog(name, text);
            SetVisible(_nextIndicator, !node.HasChoices || _choicesPending);
        }

        private void ShowChoices(DialogueNode node)
        {
            if (!node.HasChoices || _choicesPending)
            {
                _choices.Clear();
                SetVisible(_choices, false);
                return;
            }

            var texts = new List<string>();
            foreach (var choice in node.Choices)
            {
                texts.Add(PlayerNames.Fill(choice.Text, PlayerName));
            }

            FillChoices(texts);
        }

        /// <summary>選択肢の付いた文を読み終えたところ（クリックされた）で、選択肢を出す。</summary>
        private void RevealChoices()
        {
            _choicesPending = false;
            SetVisible(_nextIndicator, false);
            ShowChoices(_player.Current);
        }

        private void FillChoices(IReadOnlyList<string> texts)
        {
            _choices.Clear();
            _choices.EnableInClassList("dlg-choices--call", IsPhoneShowing); // 電話のあいだはスマホの右に出す
            SetVisible(_choices, true);
            for (var i = 0; i < texts.Count; i++)
            {
                var index = i;
                var button = new Button(() => Choose(index));
                button.AddToClassList("dlg-choice");
                var back = Back(button, CardFill, 4, new Vector2(7, 7), Shadow, Slant);
                back.BlockWidth = 76;
                back.BlockA = back.BlockB = Red;
                back.DividerWidth = 4;
                back.Divider = Ink;

                var number = new Label((i + 1).ToString()) { pickingMode = PickingMode.Ignore };
                number.AddToClassList("dlg-choice-number");
                button.Add(number);
                var label = new Label(texts[i]) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("dlg-choice-text");
                button.Add(label);

                // マウスを乗せたものを黄色にする（選ぶのはクリックか数字キー）
                button.RegisterCallback<PointerEnterEvent>(_ =>
                {
                    PaintChoice(button, back, true);
                    SePlayer.Play(SeIds.Cursor);
                });
                button.RegisterCallback<PointerLeaveEvent>(_ => PaintChoice(button, back, false));
                _choices.Add(button);
            }
        }

        private static void PaintChoice(VisualElement button, JkShape back, bool hover)
        {
            back.FillA = back.FillB = hover ? Yellow : CardFill;
            back.ShadowColor = hover ? Ink : Shadow;
            back.Redraw();
            button.EnableInClassList(HoverClass, hover);
        }

        /// <summary>メッセージウィンドウ・名前の札・日付の札の下に、ななめの地を敷く。</summary>
        private void Skin()
        {
            if (_window.Q(className: BackClass) != null)
            {
                return;
            }

            Back(_window, CardFill, 5, new Vector2(10, 10), Shadow, Gentle);

            var plate = Back(_namePlate, Cream, 4, new Vector2(6, 6), Ink, Slant);
            plate.BlockWidth = 16;
            plate.BlockA = plate.BlockB = Red;

            var hud = Back(_hud, CardFill, 4, new Vector2(6, 6), Shadow, Slant);
            hud.BlockWidth = 16;
            hud.BlockA = hud.BlockB = Red;

            // 日付の下の体力のゲージ（2026-12-09）
            _stamina = new StaminaGauge("dlg-stamina", new JkShape
            {
                Slant = Slant,
                FillA = CardFill,
                FillB = CardFill,
                Border = Ink,
                BorderWidth = 4,
                ShadowOffset = new Vector2(6, 6),
                ShadowColor = Shadow,
                pickingMode = PickingMode.Ignore,
            });
            _stamina.AddToClassList("dlg-stamina");
            _screen.Insert(_screen.IndexOf(_hud) + 1, _stamina);
            SetVisible(_stamina, false);

            // ゲームオーバー：画面を暗くして、横いっぱいの墨色の帯に赤い大きな文字
            _gameOver = new VisualElement { name = "game-over", pickingMode = PickingMode.Ignore };
            _gameOver.AddToClassList("dlg-gameover");
            var band = new JkShape
            {
                Slant = Gentle,
                FillA = Rgba(21, 20, 27, 0.94f),
                FillB = Rgba(21, 20, 27, 0.94f),
                pickingMode = PickingMode.Ignore,
            };
            band.AddToClassList("dlg-gameover-band");
            _gameOver.Add(band);
            var title = new Label("GAME OVER") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("dlg-gameover-title");
            _gameOver.Add(title);
            _gameOverSub = new Label { pickingMode = PickingMode.Ignore };
            _gameOverSub.AddToClassList("dlg-gameover-sub");
            _gameOver.Add(_gameOverSub);
            _screen.Add(_gameOver);
            SetVisible(_gameOver, false);

            // 場面転換の暗転（いちばん手前に重ねる。ふだんは透明）
            _fade = new VisualElement { name = "scene-fade", pickingMode = PickingMode.Ignore };
            _fade.style.position = Position.Absolute;
            _fade.style.left = 0;
            _fade.style.top = 0;
            _fade.style.right = 0;
            _fade.style.bottom = 0;
            _fade.style.backgroundColor = Color.black;
            _fade.style.opacity = 0f;
            _screen.Add(_fade);

            // 会話のログ（2026-12-09。いちばん手前）
            BuildLog();
        }

        /// <summary>部品の中のいちばん下に、ぴったりの大きさのななめの地を敷く。</summary>
        private static JkShape Back(VisualElement host, Color fill, float border, Vector2 shadowOffset, Color shadow, float slant)
        {
            var shape = new JkShape
            {
                Slant = slant,
                FillA = fill,
                FillB = fill,
                Border = border > 0 ? Ink : Color.clear,
                BorderWidth = border,
                ShadowOffset = shadowOffset,
                ShadowColor = shadow,
                pickingMode = PickingMode.Ignore,
            };
            shape.AddToClassList(BackClass);
            host.style.overflow = Overflow.Visible;
            host.Insert(0, shape);
            return shape;
        }

        private static Color Rgba(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);

        private static void SetVisible(VisualElement element, bool visible)
        {
            element.EnableInClassList(HiddenClass, !visible);
        }
    }
}

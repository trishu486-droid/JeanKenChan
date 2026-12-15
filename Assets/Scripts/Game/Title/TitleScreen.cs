using System;
using System.Collections.Generic;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Title
{
    public enum TitleChoiceKind
    {
        /// <summary>セーブから続ける。</summary>
        Continue,

        /// <summary>はじめから（名前を決めた）。</summary>
        NewGame,

        /// <summary>ミニゲーム（一度遊んだもの。2026-12-13。<see cref="TitleChoice.MinigameId"/>）。遊んだらタイトルに戻る。</summary>
        Minigame,
    }

    /// <summary>タイトルで選んだこと。</summary>
    public sealed class TitleChoice
    {
        public TitleChoiceKind Kind;
        public int Slot = 1;

        /// <summary>はじめからのとき、名前入力で決めた名前（何も入れなければ null ＝「主人公」）。</summary>
        public string PlayerName;

        /// <summary>ミニゲームのとき、遊ぶミニゲームの id。</summary>
        public string MinigameId;
    }

    /// <summary>「つづきから」に出す、セーブの中身のあらまし。</summary>
    public sealed class TitleSaveInfo
    {
        /// <summary>セーブした日（例：8/3（土））。</summary>
        public string DateLabel;
        public bool Unreadable;

        public string PlayerName;

        /// <summary>手のレベルなど（例：グー Lv3　チョキ Lv2　パー Lv1）。</summary>
        public string Summary;
    }

    /// <summary>
    /// タイトル → メニュー → ストーリー（つづきから／はじめから）→ 名前入力 → スタート、の画面。
    /// 決めごとは decisions.md の「タイトル・メニュー・名前入力」。
    ///
    /// 見た目は日常の画面と同じ決まり（町の背景、マンガのインクのななめカード、黄色＝いま選んでいるもの、クリーム色＝前の列で選んだもの）。
    /// タイトルの絵とロゴは仮（町の背景に、文字で組んだロゴ）。本物のロゴや一枚絵ができたら差し替える。
    ///   タイトル   … ロゴ、「ボタンを押してね」（めくりカレンダーは 2026-12-07 にやめた）
    ///   メニュー   … 大きなタイルを横3つ×縦2段：ストーリー／図鑑／ネット対戦、設定／（空き）／ゲームを終わる。
    ///                図鑑とネット対戦は「じゅんび中」で、選べない
    ///   ストーリー … メニューの上に重ねて、つづきから（セーブが無ければ選べない）／はじめから
    ///                セーブがあるのに「はじめから」を選んだら、上書きの確認をはさむ
    ///   名前入力   … 画面が切りかわって、ひらがな・カタカナ・英数の表から1文字ずつ選ぶ（゛゜で最後の字をにごらせる）。
    ///                6文字まで。何も入れなければ「主人公」。Esc（右クリック）で1字けす、何も無ければもどる
    ///   設定       … メニューの上に重ねて、曲の音量、効果音の音量、画面（ウィンドウ／フルスクリーン）
    /// 曲は、タイトルで title、メニューと設定で menu、名前入力で name_entry。
    /// 操作: ↑↓←→ で選ぶ、Enter で決める、Esc（Backspace / 右クリック）でもどる。設定では ←→ で値を変える。マウスはクリック（乗せると選ぶ）。
    /// キーの案内は出さない（2026-12-07。日常・バトル・ジャケッチと同じ決まり）。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class TitleScreen : MonoBehaviour
    {
        private enum Page
        {
            Title,
            Menu,
            Story,
            Confirm,
            Name,
            Settings,
        }

        private const float Slant = 0.2126f; // tan(12°)
        private const float Gentle = 0.06f;
        private const float TileSlant = 0.12f;

        private static readonly Color Ink = Rgba(21, 20, 27);
        private static readonly Color Card = Rgba(26, 24, 34, 0.92f);
        private static readonly Color CardDim = Rgba(22, 21, 28, 0.8f);
        private static readonly Color SheetFill = Rgba(26, 24, 34, 0.97f);
        private static readonly Color Cream = Rgba(255, 244, 220);
        private static readonly Color Yellow = Rgba(255, 210, 63);
        private static readonly Color Red = Rgba(255, 77, 94);
        private static readonly Color Grey = Rgba(92, 86, 104);
        private static readonly Color Shadow = Rgba(0, 0, 0, 0.55f);

        /// <summary>メニューのタイル（横3つ×縦2段。上の段から左→右）。null のマスは空けておく。</summary>
        private static readonly string[] MenuItems = { "ストーリー", "図鑑", "ネット対戦", "設定", null, "ゲームを終わる" };
        private static readonly string[] MenuSubs = { "ひとりで遊ぶ", "アーツとキャラクター", "だれかとジャンブレ", "音量・画面", null, "またね" };
        private static readonly bool[] MenuReady = { true, false, false, true, false, true };

        /// <summary>メニューのタイルの絵（ButtonIcons）。</summary>
        private static readonly string[] MenuIcons = { "story", "zukan", "netbattle", "settings", null, "quit" };

        private static readonly string[] MenuDescs =
        {
            "つづきからか、\nはじめからかを選ぶ。",
            "覚えたアーツや、\n出会ったキャラクターを見る。",
            "ネットにつないで、\nだれかとジャンブレする。",
            "曲や効果音の音量、\n画面の大きさを変える。",
            null,
            "ゲームを終わる。",
        };

        private const int MenuColumns = 3;
        private const int MenuRows = 2;
        private const int MenuStory = 0;
        private const int MenuSettings = 3;
        private const int MenuQuit = 5;

        /// <summary>空いているマス（下の段のまんなか）。一度遊んだミニゲームがあれば「ミニゲーム」を出す（2026-12-13・本人「タイトルだけ」）。</summary>
        private const int MenuMinigame = 4;

        // 今出しているメニュー（ミニゲームのマスは、遊んだことがあるときだけ埋まる）
        private string[] _menuItems = MenuItems;
        private string[] _menuSubs = MenuSubs;
        private bool[] _menuReady = MenuReady;
        private string[] _menuIcons = MenuIcons;
        private string[] _menuDescs = MenuDescs;
        private string _minigameId;

        private const int SettingsVolume = 0;
        private const int SettingsSeVolume = 1;
        private const int SettingsScreen = 2;
        private const int SettingsBack = 3;
        private const int SettingsCount = 4;
        private const int VolumeSteps = 10;

        [SerializeField]
        private ArtLibrary _art;

        [Tooltip("タイトルの背景（背景の id）。無ければ部屋")]
        [SerializeField]
        private string _backgroundId = "title";

        private VisualElement _root;
        private VisualElement _background;
        private VisualElement _dim;
        private VisualElement _logo;
        private VisualElement _press;
        private Label _pressText;
        private VisualElement _grid;
        private VisualElement _modal;

        private Page _page;
        private int _menuCursor;
        private int _storyCursor;
        private int _confirmCursor;
        private int _settingsCursor;

        private readonly TitleSaveInfo[] _slots = new TitleSaveInfo[2];
        private int _slot;
        private TitleSaveInfo _save => _slot == 0 ? null : _slots[_slot - 1];
        private MusicPlayer _music;
        private Action<TitleChoice> _onDone;

        private VisualElement _nameScreen;
        private VisualElement _nameCells;
        private readonly List<(JkShape shape, int row, int column, bool command)> _nameCellViews = new List<(JkShape, int, int, bool)>();
        private readonly List<(JkShape box, Label letter)> _nameSlots = new List<(JkShape, Label)>();
        private NameMode _nameMode;
        private int _nameRow;
        private int _nameColumn;
        private string _nameText = string.Empty;

        private IVisualElementScheduledItem _blink;
        private Vector2? _lastPointer;
        private bool _pointerMoved;

        public bool IsOpen => _onDone != null;

        private void OnEnable()
        {
            Bind();
            if (!IsOpen)
            {
                SetVisible(false);
            }
        }

        /// <summary>
        /// タイトルを開く。つづきから／はじめから（名前を決めた）を選んだら onDone を呼ぶ（画面は開いたまま。とじるのは <see cref="Hide"/>）。
        /// </summary>
        /// <param name="save">セーブのあらまし。セーブが無ければ null（つづきからは選べない）。</param>
        /// <param name="music">曲と音量の設定に使う。null なら曲を流さない（音量の設定も出さない）。</param>
        /// <param name="minigames">メニューから遊べるミニゲーム（id と名前）。空なら「ミニゲーム」のマスは出さない。</param>
        public void Open(TitleSaveInfo save, MusicPlayer music, Action<TitleChoice> onDone,
            IReadOnlyList<KeyValuePair<string, string>> minigames = null, bool atMinigame = false, TitleSaveInfo secondSave = null)
        {
            Bind();
            SetMinigames(minigames);
            _slots[0] = save;
            _slots[1] = secondSave;
            _slot = 0;
            _music = music;
            _onDone = onDone ?? throw new ArgumentNullException(nameof(onDone));
            _menuCursor = 0;
            _settingsCursor = 0;
            _lastPointer = null;

            var texture = _art != null ? (_art.Background(_backgroundId) ?? _art.Background("room")) : null;
            _background.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
            SetVisible(true);
            SetPage(Page.Title);

            // ミニゲームから戻ってきたら、メニューのミニゲームのマスのところから
            if (atMinigame && _minigameId != null)
            {
                SetPage(Page.Menu);
                _menuCursor = MenuMinigame;
                Refresh();
            }
        }

        private void SetMinigames(IReadOnlyList<KeyValuePair<string, string>> minigames)
        {
            _menuItems = (string[])MenuItems.Clone();
            _menuSubs = (string[])MenuSubs.Clone();
            _menuReady = (bool[])MenuReady.Clone();
            _menuIcons = (string[])MenuIcons.Clone();
            _menuDescs = (string[])MenuDescs.Clone();
            _minigameId = null;
            if (minigames == null || minigames.Count == 0)
            {
                return;
            }

            // 今はたぬきゲームだけなので、選んだらすぐそれを遊ぶ（ミニゲームが増えたら、選ぶ画面を足す）
            _minigameId = minigames[0].Key;
            _menuItems[MenuMinigame] = "ミニゲーム";
            _menuSubs[MenuMinigame] = minigames[0].Value;
            _menuReady[MenuMinigame] = true;
            _menuIcons[MenuMinigame] = "minigame";
            _menuDescs[MenuMinigame] = "一度遊んだミニゲームで、\nいつでも遊べる。";
        }

        public void Hide()
        {
            _onDone = null;
            _blink?.Pause();
            SetVisible(false);
        }

        /// <summary>開発ビルドの自動撮影用：キーを押したことにする（up / down / left / right / enter / esc）。</summary>
        public void DevKey(string key)
        {
            if (!IsOpen)
            {
                return;
            }

            switch (key)
            {
                case "up":
                    Move(-1);
                    break;
                case "down":
                    Move(1);
                    break;
                case "left":
                    Side(-1);
                    break;
                case "right":
                    Side(1);
                    break;
                case "enter":
                    Confirm();
                    break;
                case "esc":
                    Back();
                    break;
            }
        }

        /// <summary>開発ビルドの自動撮影用：名前の欄に文字を入れたことにする。</summary>
        public void DevName(string text)
        {
            if (IsOpen && _page == Page.Name)
            {
                _nameText = PlayerNames.Cut(text ?? string.Empty, PlayerNames.MaxLength);
                UpdateNameView();
            }
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (!IsOpen || keyboard == null)
            {
                return;
            }

            var enter = keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame;
            var escape = keyboard.escapeKey.wasPressedThisFrame;
            switch (_page)
            {
                case Page.Title:
                    if (keyboard.anyKey.wasPressedThisFrame)
                    {
                        Confirm();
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
            else if (keyboard.leftArrowKey.wasPressedThisFrame)
            {
                Side(-1);
            }
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
            {
                Side(1);
            }
            else if (enter || keyboard.spaceKey.wasPressedThisFrame)
            {
                Confirm();
            }
            else if (escape || keyboard.backspaceKey.wasPressedThisFrame)
            {
                Back();
            }
        }

        // ---- 操作 ----

        private void SetPage(Page page)
        {
            var from = _page;
            _page = page;
            switch (page)
            {
                case Page.Title:
                    PlayMusic(MusicIds.Title);
                    break;
                case Page.Name:
                    PlayMusic(MusicIds.NameEntry);
                    break;
                default:
                    PlayMusic(MusicIds.Menu);
                    break;
            }

            if (page == Page.Menu && from == Page.Title)
            {
                _menuCursor = MenuStory;
            }

            if (page == Page.Story && from != Page.Confirm && from != Page.Name)
            {
                _slot = 0;
                _storyCursor = _slots[0]?.Unreadable == true ? 1 : 0;
            }

            if (page == Page.Confirm)
            {
                _confirmCursor = 1; // うっかり上書きしないよう、「やめる」から
            }

            if (page == Page.Name && from != Page.Name)
            {
                // 前のセーブに名前があれば、はじめに入れておく
                _nameText = _save != null && _save.PlayerName != PlayerNames.Default ? PlayerNames.Cut(_save.PlayerName, PlayerNames.MaxLength) : string.Empty;
                _nameMode = NameMode.Hiragana;
                _nameRow = 0;
                _nameColumn = 0;
                BuildNameScreen();
            }

            Refresh();
        }

        /// <summary>↑↓。</summary>
        private void Move(int delta)
        {
            switch (_page)
            {
                case Page.Menu:
                    MoveGrid(0, delta);
                    return;
                case Page.Name:
                    MoveName(0, delta);
                    return;
                case Page.Story:
                    _storyCursor = Wrap(_storyCursor + delta, 2);
                    break;
                case Page.Confirm:
                    _confirmCursor = Wrap(_confirmCursor + delta, 2);
                    break;
                case Page.Settings:
                    _settingsCursor = Wrap(_settingsCursor + delta, SettingsCount);
                    break;
                default:
                    return;
            }

            SePlayer.Play(SeIds.Cursor);
            Refresh();
        }

        /// <summary>←→。メニューでは横に動く。ストーリーと確認では2つのどちらかを選ぶ。設定では値を変える。</summary>
        private void Side(int delta)
        {
            switch (_page)
            {
                case Page.Menu:
                    MoveGrid(delta, 0);
                    return;
                case Page.Name:
                    MoveName(delta, 0);
                    return;
                case Page.Story:
                case Page.Confirm:
                    Move(delta);
                    return;
                case Page.Settings:
                    break;
                default:
                    return;
            }

            switch (_settingsCursor)
            {
                case SettingsVolume:
                    if (_music != null)
                    {
                        _music.Volume = Mathf.Clamp(VolumeStep() + delta, 0, VolumeSteps) / (float)VolumeSteps;
                    }

                    break;
                case SettingsSeVolume:
                    if (SePlayer.Instance != null)
                    {
                        SePlayer.Instance.Volume = Mathf.Clamp(SeVolumeStep() + delta, 0, VolumeSteps) / (float)VolumeSteps;

                        // 変えた大きさで鳴らして、聞いて確かめられるようにする
                        SePlayer.Play(SeIds.Cursor);
                    }

                    break;
                case SettingsScreen:
                    ToggleFullScreen();
                    break;
                default:
                    return;
            }

            Refresh();
        }

        /// <summary>メニューのタイルの上を動く。空いているマスは飛ばす（縦に動いて空きに当たったら、となりのタイルへ）。</summary>
        private void MoveGrid(int dx, int dy)
        {
            var row = _menuCursor / MenuColumns;
            var column = _menuCursor % MenuColumns;
            int index;
            if (dx != 0)
            {
                do
                {
                    column = Wrap(column + dx, MenuColumns);
                    index = row * MenuColumns + column;
                }
                while (_menuItems[index] == null);
            }
            else
            {
                row = Wrap(row + dy, MenuRows);
                index = row * MenuColumns + column;
                if (_menuItems[index] == null)
                {
                    index = column + 1 < MenuColumns && _menuItems[index + 1] != null ? index + 1 : index - 1;
                }
            }

            if (_menuCursor != index)
            {
                SePlayer.Play(SeIds.Cursor);
            }

            _menuCursor = index;
            Refresh();
        }

        private void Confirm()
        {
            switch (_page)
            {
                case Page.Title:
                    SetPage(Page.Menu);
                    break;
                case Page.Menu:
                    if (!_menuReady[_menuCursor])
                    {
                        break;
                    }

                    if (_menuCursor == MenuStory)
                    {
                        SetPage(Page.Story);
                    }
                    else if (_menuCursor == MenuSettings)
                    {
                        SetPage(Page.Settings);
                    }
                    else if (_menuCursor == MenuQuit)
                    {
                        Quit();
                    }
                    else if (_menuCursor == MenuMinigame && _minigameId != null)
                    {
                        Finish(new TitleChoice { Kind = TitleChoiceKind.Minigame, MinigameId = _minigameId });
                    }

                    break;
                case Page.Story:
                    if (_slot == 0)
                    {
                        if (_slots[_storyCursor]?.Unreadable == true) break;
                        _slot = _storyCursor + 1;
                        _storyCursor = _save == null ? 1 : 0;
                        Refresh();
                    }
                    else if (_storyCursor == 0)
                    {
                        if (_save != null)
                        {
                            Finish(new TitleChoice { Kind = TitleChoiceKind.Continue });
                        }
                    }
                    else
                    {
                        SetPage(_save != null ? Page.Confirm : Page.Name);
                    }

                    break;
                case Page.Confirm:
                    SetPage(_confirmCursor == 0 ? Page.Name : Page.Story);
                    break;
                case Page.Name:
                    PressName();
                    break;
                case Page.Settings:
                    if (_settingsCursor == SettingsScreen)
                    {
                        Side(1);
                    }
                    else if (_settingsCursor == SettingsBack)
                    {
                        Back();
                    }

                    break;
            }
        }

        private void Back()
        {
            switch (_page)
            {
                case Page.Menu:
                    SetPage(Page.Title);
                    break;
                case Page.Story:
                    if (_slot == 0)
                    {
                        SetPage(Page.Menu);
                    }
                    else
                    {
                        _storyCursor = _slot - 1;
                        _slot = 0;
                        Refresh();
                    }
                    break;
                case Page.Settings:
                    SetPage(Page.Menu);
                    break;
                case Page.Confirm:
                    SetPage(Page.Story);
                    break;
                case Page.Name:
                    // 名前入力では、まず1文字けす。何も無ければストーリーにもどる
                    if (_nameText.Length > 0)
                    {
                        DeleteNameChar();
                    }
                    else
                    {
                        SetPage(Page.Story);
                    }

                    break;
            }
        }

        private void Finish(TitleChoice choice)
        {
            if (_slot != 0) choice.Slot = _slot;
            var onDone = _onDone;
            _onDone = null;
            onDone?.Invoke(choice);
        }

        internal static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void PlayMusic(string id)
        {
            if (_music != null)
            {
                _music.Play(id);
            }
        }

        private int VolumeStep()
        {
            return _music != null ? Mathf.RoundToInt(_music.Volume * VolumeSteps) : 0;
        }

        private static int SeVolumeStep()
        {
            return SePlayer.Instance != null ? Mathf.RoundToInt(SePlayer.Instance.Volume * VolumeSteps) : 0;
        }

        private static bool IsFullScreen => Screen.fullScreenMode != FullScreenMode.Windowed;

        private static void ToggleFullScreen()
        {
            if (IsFullScreen)
            {
                Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
            }
            else
            {
                var display = Screen.currentResolution;
                Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
            }
        }

        private static int Wrap(int value, int count) => (value % count + count) % count;

        /// <summary>マウスが前の位置から動いたか。はじめての位置は覚えるだけ（画面を作り直したとき、止まっているマウスの下のカードを選ばないため）。</summary>
        private bool PointerMoved(Vector2 position)
        {
            var last = _lastPointer;
            _lastPointer = position;
            return last.HasValue && (position - last.Value).sqrMagnitude > 1f;
        }

        /// <summary>マウス：タイルやカードに乗せたら選ぶ（いま操作しているところのものだけ）。</summary>
        private void Point(Page page, int index)
        {
            if (page != _page)
            {
                return;
            }

            switch (page)
            {
                case Page.Menu:
                    if (_menuCursor == index) return;
                    _menuCursor = index;
                    break;
                case Page.Story:
                    if (_storyCursor == index) return;
                    _storyCursor = index;
                    break;
                case Page.Confirm:
                    if (_confirmCursor == index) return;
                    _confirmCursor = index;
                    break;
                case Page.Settings:
                    if (_settingsCursor == index) return;
                    _settingsCursor = index;
                    break;
                default:
                    return;
            }

            SePlayer.Play(SeIds.Cursor);
            Refresh();
        }

        // ---- 画面を組む ----

        private void Refresh()
        {
            var onTitle = _page == Page.Title;
            var onName = _page == Page.Name;
            _logo.EnableInClassList("is-small", !onTitle);
            _logo.style.display = onName ? DisplayStyle.None : DisplayStyle.Flex;
            _nameScreen.style.display = onName ? DisplayStyle.Flex : DisplayStyle.None;
            _dim.EnableInClassList("is-on", !onTitle);
            _dim.EnableInClassList("is-deep", onName);
            _press.style.display = onTitle ? DisplayStyle.Flex : DisplayStyle.None;
            if (onTitle)
            {
                _blink.Resume();
            }
            else
            {
                _blink.Pause();
            }

            _grid.Clear();
            _modal.Clear();
            _modal.style.display = DisplayStyle.None;

            if (!onTitle && !onName)
            {
                BuildMenuGrid();
                switch (_page)
                {
                    case Page.Story:
                        BuildStorySheet();
                        break;
                    case Page.Settings:
                        BuildSettingsSheet();
                        break;
                    case Page.Confirm:
                        BuildConfirmSheet();
                        break;
                }
            }
        }

        /// <summary>メニューの大きなタイル（横3つ×縦2段）。ストーリーなどを開いているあいだは、選んだタイルをクリーム色にしておく。</summary>
        private void BuildMenuGrid()
        {
            for (var i = 0; i < _menuItems.Length; i++)
            {
                var slot = new VisualElement { pickingMode = PickingMode.Ignore };
                slot.AddToClassList("tt-slot");
                _grid.Add(slot);
                if (_menuItems[i] == null)
                {
                    continue;
                }

                var cursor = _page == Page.Menu && _menuCursor == i;
                var path = _page != Page.Menu && _menuCursor == i;
                var tile = MakeTile(Page.Menu, i, _menuItems[i], _menuSubs[i], _menuDescs[i], cursor, path, !_menuReady[i], "tt-tile--menu", _menuIcons[i]);
                slot.Add(tile);
            }
        }

        /// <summary>
        /// 大きなタイル1枚。左に種類の色のブロックと絵（ButtonIcons）、大きな名前、小さな添え書き、説明。
        /// disabled なら暗くして「じゅんび中」の札を付ける（メニューのとき）。
        /// </summary>
        private JkShape MakeTile(Page page, int index, string name, string sub, string desc, bool cursor, bool path, bool disabled, string sizeClass, string icon)
        {
            var tile = new JkShape { Slant = TileSlant, Border = Ink, BorderWidth = 5 };
            tile.AddToClassList("tt-tile");
            tile.AddToClassList(sizeClass);
            tile.EnableInClassList("is-cursor", cursor);
            tile.EnableInClassList("is-path", path);
            tile.EnableInClassList("is-disabled", disabled);
            tile.FillA = tile.FillB = cursor ? Yellow : path ? Cream : disabled ? CardDim : Card;
            tile.ShadowColor = cursor ? Ink : Shadow;
            tile.ShadowOffset = cursor ? new Vector2(12, 12) : new Vector2(8, 8);
            var story = sizeClass == "tt-tile--story";
            var block = ButtonIcons.Attach(tile, icon, story ? 104 : 116, story ? 92 : 104, disabled);
            if (cursor)
            {
                tile.style.translate = new Translate(-4, -8);
            }

            var body = new VisualElement { pickingMode = PickingMode.Ignore };
            body.AddToClassList("tt-tile-body");
            body.Add(MakeLabel(name, "tt-tile-name", "f-head"));
            if (!string.IsNullOrEmpty(sub))
            {
                body.Add(MakeLabel(sub, "tt-tile-sub", "f-bold"));
            }

            if (!string.IsNullOrEmpty(desc))
            {
                body.Add(MakeLabel(desc, "tt-tile-desc", "f-bold"));
            }

            tile.Add(body);

            // 文字はななめの形からはみ出さないよう、左の辺（まんなかの高さ）とブロックのぶん右から始める
            tile.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                body.style.left = 5 + tile.resolvedStyle.height / 2f * TileSlant + block + 26;
            });

            if (disabled && page == Page.Menu)
            {
                var badge = InkShape(Grey, 3, Vector2.zero, Color.clear);
                badge.AddToClassList("tt-badge");
                badge.Add(MakeLabel("じゅんび中", "f-bold"));
                tile.Add(badge);
            }

            HookCard(tile, page, index);
            return tile;
        }

        /// <summary>ストーリー：つづきから／はじめから を、メニューの上に重ねて出す。</summary>
        private void BuildStorySheet()
        {
            _modal.style.display = DisplayStyle.Flex;
            var sheet = MakeSheet("tt-story", _slot == 0 ? "セーブ先を選ぶ" : "セーブ " + _slot);
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("tt-story-row");

            if (_slot == 0)
            {
                for (var i = 0; i < _slots.Length; i++)
                {
                    var info = _slots[i];
                    var blocked = info?.Unreadable == true;
                    var sub = blocked ? "読み込み失敗" : info == null ? "空き" : info.PlayerName;
                    var desc = blocked ? "記録を保護しています。" : info == null ? "ここから始める。" : info.DateLabel + "　" + info.Summary;
                    row.Add(MakeTile(Page.Story, i, "セーブ " + (i + 1), sub, desc, _storyCursor == i,
                        false, blocked, "tt-tile--story", info == null ? "newgame" : "continue"));
                }
                sheet.Add(row);
                _modal.Add(sheet);
                return;
            }

            string continueSub;
            string continueDesc;
            if (_save != null)
            {
                continueSub = _save.DateLabel + "・" + _save.PlayerName;
                continueDesc = _save.Summary + "\nセーブした日から続ける。";
            }
            else
            {
                continueSub = "セーブがありません";
                continueDesc = "日常の画面の「セーブ」でセーブできます。";
            }

            row.Add(MakeTile(Page.Story, 0, "つづきから", continueSub, continueDesc, _storyCursor == 0, false, _save == null, "tt-tile--story", "continue"));
            row.Add(MakeTile(Page.Story, 1, "はじめから", "8/1 から", "名前を決めて、1日目から遊ぶ。", _storyCursor == 1, false, false, "tt-tile--story", "newgame"));
            sheet.Add(row);
            _modal.Add(sheet);
        }

        /// <summary>設定：曲と効果音の音量と画面を、メニューの上に重ねて出す。</summary>
        private void BuildSettingsSheet()
        {
            _modal.style.display = DisplayStyle.Flex;
            var sheet = MakeSheet("tt-settings", "設定");
            var list = new VisualElement();
            list.AddToClassList("tt-settings-list");
            list.Add(MakeSettingCard(SettingsVolume, "曲の音量", VolumeText(), "volume"));
            list.Add(MakeSettingCard(SettingsSeVolume, "効果音の音量", SeVolumeText(), "volume"));
            list.Add(MakeSettingCard(SettingsScreen, "画面", IsFullScreen ? "フルスクリーン" : "ウィンドウ", "display"));
            list.Add(MakeCard(Page.Settings, SettingsBack, "もどる", null, _settingsCursor == SettingsBack, false, false, "back"));
            sheet.Add(list);

            var desc = _settingsCursor == SettingsVolume
                ? "←→ で、曲の大きさを変える（" + VolumeStep() + " / " + VolumeSteps + "）。"
                : _settingsCursor == SettingsSeVolume
                ? "←→ で、効果音の大きさを変える（" + SeVolumeStep() + " / " + VolumeSteps + "）。"
                : _settingsCursor == SettingsScreen
                    ? "←→ か ENTER で、ウィンドウとフルスクリーンを切りかえる。"
                    : "メニューにもどる。";
            sheet.Add(MakeLabel(desc, "tt-sheet-text", "f-bold"));
            _modal.Add(sheet);
        }

        private static string SeVolumeText()
        {
            if (SePlayer.Instance == null)
            {
                return "―";
            }

            var step = SeVolumeStep();
            return new string('■', step) + new string('□', VolumeSteps - step);
        }

        private string VolumeText()
        {
            if (_music == null)
            {
                return "―";
            }

            var step = VolumeStep();
            return new string('■', step) + new string('□', VolumeSteps - step);
        }

        /// <summary>細長いカード1枚（設定の行）。左に種類の色のブロックと絵（ButtonIcons）。</summary>
        private JkShape MakeCard(Page page, int index, string name, string sub, bool cursor, bool path, bool disabled, string icon)
        {
            const float Height = 74f;
            var card = new JkShape { Slant = Slant, Border = Ink, BorderWidth = 4 };
            card.AddToClassList("tt-card");
            card.EnableInClassList("is-cursor", cursor);
            card.EnableInClassList("is-path", path);
            card.EnableInClassList("is-disabled", disabled);
            card.FillA = card.FillB = cursor ? Yellow : path ? Cream : disabled ? CardDim : Card;
            card.ShadowColor = cursor ? Ink : Shadow;
            card.ShadowOffset = cursor ? new Vector2(8, 8) : new Vector2(6, 6);
            var block = ButtonIcons.Attach(card, icon, 78, 60, disabled);
            if (cursor)
            {
                card.style.translate = new Translate(14, 0);
            }

            var shiftAtMiddle = (Height - 8) / 2f * Slant;
            var body = new VisualElement { pickingMode = PickingMode.Ignore };
            body.AddToClassList("tt-card-body");
            body.style.left = 4 + shiftAtMiddle + block + 18;
            body.style.right = 24;
            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("tt-card-texts");
            texts.Add(MakeLabel(name, "tt-card-name", "f-head"));
            if (!string.IsNullOrEmpty(sub))
            {
                texts.Add(MakeLabel(sub, "tt-card-sub", "f-bold"));
            }

            body.Add(texts);
            card.Add(body);
            if (cursor)
            {
                var arrow = new InkArrow();
                arrow.AddToClassList("tt-arrow");
                card.Add(arrow);
            }

            HookCard(card, page, index);
            return card;
        }

        /// <summary>設定の1行。右に今の値と ◀ ▶（クリックで変える）。</summary>
        private JkShape MakeSettingCard(int index, string name, string value, string icon)
        {
            var cursor = _settingsCursor == index;
            var card = MakeCard(Page.Settings, index, name, null, cursor, false, false, icon);
            var body = card.Q<VisualElement>(className: "tt-card-body");
            var row = new VisualElement();
            row.AddToClassList("tt-value");
            row.Add(MakeStepButton("◀", -1, index));
            row.Add(MakeLabel(value, "tt-value-text", "f-bold"));
            row.Add(MakeStepButton("▶", 1, index));
            body.Add(row);
            return card;
        }

        private Label MakeStepButton(string text, int delta, int index)
        {
            var label = new Label(Core.Text.Kinsoku.Apply(text)) { pickingMode = PickingMode.Position };
            label.AddToClassList("tt-step");
            label.AddToClassList("f-head");
            label.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0 && IsOpen && _page == Page.Settings)
                {
                    evt.StopPropagation();
                    _settingsCursor = index;
                    Side(delta);
                }
            });
            return label;
        }

        private void HookCard(VisualElement card, Page page, int index)
        {
            card.RegisterCallback<PointerMoveEvent>(_ =>
            {
                if (IsOpen && _pointerMoved)
                {
                    Point(page, index);
                }
            });
            card.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button != 0 || !IsOpen || page != _page)
                {
                    return;
                }

                evt.StopPropagation();
                Point(page, index);
                Confirm();
            });
        }

        /// <summary>セーブがあるのに「はじめから」を選んだときの確認。</summary>
        private void BuildConfirmSheet()
        {
            _modal.style.display = DisplayStyle.Flex;
            var sheet = MakeSheet("tt-confirm", "セーブ " + _slot + " に記録があります");
            sheet.Add(MakeLabel(
                "はじめからにすると、この周回で最初にセーブしたときに、今のセーブデータ（" +
                (_save != null ? _save.DateLabel + "・" + _save.PlayerName : "前の周回") + "）は上書きされます。\nはじめから遊びますか？",
                "tt-sheet-text", "f-bold"));
            var buttons = new VisualElement();
            buttons.AddToClassList("tt-sheet-buttons");
            buttons.Add(MakeSheetButton("はじめから", Page.Confirm, 0, _confirmCursor == 0, true, "newgame"));
            buttons.Add(MakeSheetButton("やめる", Page.Confirm, 1, _confirmCursor == 1, false, "cancel"));
            sheet.Add(buttons);
            _modal.Add(sheet);
        }

        // ---- 名前入力（文字の表から選ぶ） ----

        private enum NameMode
        {
            Hiragana,
            Katakana,
            Alphabet,
        }

        /// <summary>文字の表（1行10文字。左の5つと右の5つのあいだを少しあける）。半角の空白は空きのマス。</summary>
        private static readonly string[][] NameTables =
        {
            new[] { "あいうえおはひふへほ", "かきくけこまみむめも", "さしすせそやゆよわを", "たちつてとらりるれろ", "なにぬねのんゃゅょっ", "ぁぃぅぇぉ゛゜ー！？" },
            new[] { "アイウエオハヒフヘホ", "カキクケコマミムメモ", "サシスセソヤユヨワヲ", "タチツテトラリルレロ", "ナニヌネノンャュョッ", "ァィゥェォ゛゜ー！？" },
            new[] { "ABCDEFGHIJ", "KLMNOPQRST", "UVWXYZ.-!?", "abcdefghij", "klmnopqrst", "uvwxyz&'  ", "0123456789" },
        };

        private const int NameColumns = 10;

        /// <summary>表のいちばん下の行。1つが2マスぶんの幅。</summary>
        private static readonly string[] NameCommands = { "ひらがな", "カタカナ", "英数", "1字けす", "けってい" };

        private const int CommandDelete = 3;
        private const int CommandDone = 4;
        private const char Dakuten = '゛';
        private const char Handakuten = '゜';
        private const string DakuFrom = "かきくけこさしすせそたちつてとはひふへほカキクケコサシスセソタチツテトハヒフヘホウ";
        private const string DakuTo = "がぎぐげござじずぜぞだぢづでどばびぶべぼガギグゲゴザジズゼゾダヂヅデドバビブベボヴ";
        private const string HandakuFrom = "はひふへほハヒフヘホ";
        private const string HandakuTo = "ぱぴぷぺぽパピプペポ";

        private string[] NameTable => NameTables[(int)_nameMode];

        /// <summary>行の数（いちばん下のコマンドの行も入れる）。</summary>
        private int NameRows => NameTable.Length + 1;

        private bool OnCommandRow => _nameRow == NameTable.Length;

        /// <summary>マスの文字。空きのマスは ""。</summary>
        private string NameCell(int row, int column)
        {
            return row < NameTable.Length ? NameTable[row][column].ToString().Trim() : NameCommands[column / 2];
        }

        /// <summary>名前入力の画面（タイトルのメニューから切りかわる）。上に名前のマス6つ、下に文字の表。</summary>
        private void BuildNameScreen()
        {
            _nameScreen.Clear();
            var head = new VisualElement { pickingMode = PickingMode.Ignore };
            head.AddToClassList("tt-name-head");
            var mark = new JkShape { Slant = Slant, FillA = Red, FillB = Red, pickingMode = PickingMode.Ignore };
            mark.AddToClassList("tt-name-head-mark");
            head.Add(mark);
            head.Add(MakeLabel("名前を決めてね", "f-head"));
            _nameScreen.Add(head);

            var slots = new VisualElement { pickingMode = PickingMode.Ignore };
            slots.AddToClassList("tt-name-slots");
            _nameSlots.Clear();
            for (var i = 0; i < PlayerNames.MaxLength; i++)
            {
                var box = InkShape(Cream, 5, new Vector2(8, 8), Ink);
                box.Slant = TileSlant;
                box.AddToClassList("tt-name-slot");
                var letter = MakeLabel(string.Empty, "tt-name-letter", "f-head");
                box.Add(letter);
                slots.Add(box);
                _nameSlots.Add((box, letter));
            }

            _nameScreen.Add(slots);
            _nameScreen.Add(MakeLabel(
                PlayerNames.MaxLength + "文字まで。何も入れずに「けってい」を押すと「" + PlayerNames.Default + "」になります。",
                "tt-name-hint", "f-bold"));

            var panel = InkShape(SheetFill, 5, new Vector2(14, 14), Shadow);
            panel.Slant = 0.02f;
            panel.AddToClassList("tt-name-panel");
            _nameCells = new VisualElement { pickingMode = PickingMode.Ignore };
            _nameCells.AddToClassList("tt-name-cells");
            panel.Add(_nameCells);
            _nameScreen.Add(panel);

            BuildNameCells();
            UpdateNameView();
        }

        /// <summary>文字の表を作る（ひらがな・カタカナ・英数を切りかえたときも）。</summary>
        private void BuildNameCells()
        {
            _nameCells.Clear();
            _nameCellViews.Clear();
            for (var row = 0; row < NameRows; row++)
            {
                var line = new VisualElement { pickingMode = PickingMode.Ignore };
                line.AddToClassList("tt-name-row");
                var command = row == NameTable.Length;
                line.EnableInClassList("tt-name-row--command", command);
                var step = command ? 2 : 1;
                for (var column = 0; column < NameColumns; column += step)
                {
                    if (!command && column == NameColumns / 2)
                    {
                        var gap = new VisualElement { pickingMode = PickingMode.Ignore };
                        gap.AddToClassList("tt-name-gap");
                        line.Add(gap);
                    }

                    var text = NameCell(row, column);
                    if (text.Length == 0)
                    {
                        var empty = new VisualElement { pickingMode = PickingMode.Ignore };
                        empty.AddToClassList("tt-name-cell");
                        line.Add(empty);
                        continue;
                    }

                    var cell = new JkShape { Slant = TileSlant, Border = Ink, BorderWidth = 3, pickingMode = PickingMode.Position };
                    cell.AddToClassList(command ? "tt-name-command" : "tt-name-cell");
                    var label = MakeLabel(text, "f-head", command ? "tt-name-command-text" : "tt-name-cell-text");
                    label.EnableInClassList("tt-name-cell-text--daku", text == "゛");
                    label.EnableInClassList("tt-name-cell-text--handaku", text == "゜");
                    var commandIcon = !command ? null : column / 2 == CommandDelete ? "erase" : column / 2 == CommandDelete + 1 ? "ok" : null;
                    if (commandIcon != null)
                    {
                        var block = ButtonIcons.Attach(cell, commandIcon, 50, 44);
                        label.style.paddingLeft = block + 4;
                    }

                    cell.Add(label);
                    var r = row;
                    var c = column;
                    cell.RegisterCallback<PointerMoveEvent>(_ =>
                    {
                        if (IsOpen && _page == Page.Name && _pointerMoved && (_nameRow != r || _nameColumn != c))
                        {
                            _nameRow = r;
                            _nameColumn = c;
                            SePlayer.Play(SeIds.Cursor);
                            UpdateNameView();
                        }
                    });
                    cell.RegisterCallback<ClickEvent>(evt =>
                    {
                        if (evt.button == 0 && IsOpen && _page == Page.Name)
                        {
                            evt.StopPropagation();
                            _nameRow = r;
                            _nameColumn = c;
                            PressName();
                        }
                    });
                    line.Add(cell);
                    _nameCellViews.Add((cell, row, column, command));
                }

                _nameCells.Add(line);
            }
        }

        /// <summary>カーソル・今の文字の種類・名前のマスの見た目を合わせる。</summary>
        private void UpdateNameView()
        {
            foreach (var (shape, row, column, command) in _nameCellViews)
            {
                var cursor = row == _nameRow && (command ? column / 2 == _nameColumn / 2 : column == _nameColumn);
                var mode = command && column / 2 == (int)_nameMode;
                var done = command && column / 2 == CommandDone;
                shape.EnableInClassList("is-cursor", cursor);
                shape.EnableInClassList("is-path", mode && !cursor);
                shape.EnableInClassList("is-primary", done && !cursor);
                shape.FillA = shape.FillB = cursor ? Yellow : mode ? Cream : done ? Red : Card;
                shape.ShadowColor = cursor ? Ink : Shadow;
                shape.ShadowOffset = cursor ? new Vector2(6, 6) : new Vector2(4, 4);
                shape.style.translate = cursor ? new Translate(0, -4) : new Translate(0, 0);
                shape.Redraw();
            }

            var info = new System.Globalization.StringInfo(_nameText);
            var count = info.LengthInTextElements;
            for (var i = 0; i < _nameSlots.Count; i++)
            {
                var (box, letter) = _nameSlots[i];
                letter.text = i < count ? info.SubstringByTextElements(i, 1) : string.Empty;
                var next = i == count;
                box.FillA = box.FillB = next ? Yellow : Cream;
                box.EnableInClassList("is-next", next);
                box.Redraw();
            }
        }

        /// <summary>名前入力のカーソルを動かす。空きのマスは飛ばす。いちばん下のコマンドの行は2マスずつ動く。</summary>
        private void MoveName(int dx, int dy)
        {
            SePlayer.Play(SeIds.Cursor);
            if (dy != 0)
            {
                for (var i = 0; i < NameRows; i++)
                {
                    _nameRow = Wrap(_nameRow + dy, NameRows);
                    if (OnCommandRow || NameCell(_nameRow, _nameColumn).Length > 0)
                    {
                        break;
                    }
                }
            }
            else if (OnCommandRow)
            {
                _nameColumn = Wrap(_nameColumn / 2 + dx, NameCommands.Length) * 2;
            }
            else
            {
                for (var i = 0; i < NameColumns; i++)
                {
                    _nameColumn = Wrap(_nameColumn + dx, NameColumns);
                    if (NameCell(_nameRow, _nameColumn).Length > 0)
                    {
                        break;
                    }
                }
            }

            UpdateNameView();
        }

        /// <summary>カーソルのマスを押す：文字なら足す、゛゜なら最後の文字を変える、下の行ならそのコマンド。</summary>
        private void PressName()
        {
            if (OnCommandRow)
            {
                var command = _nameColumn / 2;
                if (command == CommandDone)
                {
                    Finish(new TitleChoice { Kind = TitleChoiceKind.NewGame, PlayerName = PlayerNames.Clean(_nameText) });
                }
                else if (command == CommandDelete)
                {
                    DeleteNameChar();
                }
                else
                {
                    _nameMode = (NameMode)command;
                    BuildNameCells();
                    UpdateNameView();
                }

                return;
            }

            var text = NameCell(_nameRow, _nameColumn);
            if (text.Length == 0)
            {
                return;
            }

            if (text[0] == Dakuten || text[0] == Handakuten)
            {
                AddMark(text[0]);
            }
            else if (PlayerNames.Count(_nameText) < PlayerNames.MaxLength)
            {
                _nameText += text;
                if (PlayerNames.Count(_nameText) >= PlayerNames.MaxLength)
                {
                    // 6文字そろったら「けってい」へ
                    _nameRow = NameTable.Length;
                    _nameColumn = CommandDone * 2;
                }
            }

            UpdateNameView();
        }

        /// <summary>゛゜：最後の文字を、にごった字・半にごりの字にする（もう一度押すと元にもどる）。</summary>
        private void AddMark(char mark)
        {
            if (_nameText.Length == 0)
            {
                return;
            }

            var last = _nameText[_nameText.Length - 1];
            char? next = null;
            int index;
            if (mark == Dakuten)
            {
                if ((index = DakuFrom.IndexOf(last)) >= 0)
                {
                    next = DakuTo[index];
                }
                else if ((index = DakuTo.IndexOf(last)) >= 0)
                {
                    next = DakuFrom[index];
                }
                else if ((index = HandakuTo.IndexOf(last)) >= 0)
                {
                    next = DakuTo[DakuFrom.IndexOf(HandakuFrom[index])];
                }
            }
            else
            {
                if ((index = HandakuFrom.IndexOf(last)) >= 0)
                {
                    next = HandakuTo[index];
                }
                else if ((index = HandakuTo.IndexOf(last)) >= 0)
                {
                    next = HandakuFrom[index];
                }
                else if ((index = DakuTo.IndexOf(last)) >= 0 && HandakuFrom.IndexOf(DakuFrom[index]) >= 0)
                {
                    next = HandakuTo[HandakuFrom.IndexOf(DakuFrom[index])];
                }
            }

            if (next.HasValue)
            {
                _nameText = _nameText.Substring(0, _nameText.Length - 1) + next.Value;
            }
        }

        private void DeleteNameChar()
        {
            var count = PlayerNames.Count(_nameText);
            if (count > 0)
            {
                _nameText = PlayerNames.Cut(_nameText, count - 1);
                UpdateNameView();
            }
        }

        private JkShape MakeSheet(string className, string title)
        {
            var sheet = InkShape(SheetFill, 5, new Vector2(14, 14), Shadow);
            sheet.Slant = Gentle;
            sheet.pickingMode = PickingMode.Position;
            sheet.AddToClassList("tt-sheet");
            sheet.AddToClassList(className);
            var head = new VisualElement { pickingMode = PickingMode.Ignore };
            head.AddToClassList("tt-sheet-head");
            var mark = new JkShape { Slant = Slant, FillA = Red, FillB = Red, pickingMode = PickingMode.Ignore };
            mark.AddToClassList("tt-colhead-mark");
            head.Add(mark);
            head.Add(MakeLabel(title, "f-head"));
            sheet.Add(head);
            return sheet;
        }

        /// <summary>確認・名前入力の下のボタン。primary は赤。</summary>
        private JkShape MakeSheetButton(string text, Page page, int index, bool cursor, bool primary, string icon)
        {
            var button = InkShape(cursor ? Yellow : primary ? Red : Card, 5, cursor ? new Vector2(8, 8) : new Vector2(6, 6), cursor ? Ink : Shadow);
            button.pickingMode = PickingMode.Position;
            button.AddToClassList("tt-sheet-button");
            button.EnableInClassList("is-cursor", cursor);
            button.EnableInClassList("is-primary", primary);
            var block = ButtonIcons.Attach(button, icon, 74, 62);
            var label = MakeLabel(text, "f-head");
            label.style.paddingLeft = block + (84 - 10) / 2f * Slant;
            button.Add(label);
            button.RegisterCallback<PointerMoveEvent>(_ =>
            {
                if (IsOpen && _pointerMoved && page == Page.Confirm)
                {
                    Point(page, index);
                }
            });
            button.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button != 0 || !IsOpen || _page != page)
                {
                    return;
                }

                evt.StopPropagation();
                _confirmCursor = index;
                Confirm();
            });
            return button;
        }

        // ---- 部品 ----

        private void Bind()
        {
            if (_root != null)
            {
                return;
            }

            var root = GetComponent<UIDocument>().rootVisualElement;
            _root = root.Q<VisualElement>("title");
            _background = root.Q<VisualElement>("background");
            _grid = root.Q<VisualElement>("grid");
            _modal = root.Q<VisualElement>("modal");
            _nameScreen = root.Q<VisualElement>("name-screen");

            var shade = new VisualElement { pickingMode = PickingMode.Ignore };
            shade.AddToClassList("tt-fill");
            shade.style.backgroundImage = new StyleBackground(MakeShadeTexture());
            _root.Insert(_root.IndexOf(_background) + 1, shade);

            _dim = root.Q<VisualElement>("dim");
            BuildLogo(root.Q<VisualElement>("logo"));
            BuildPress(root.Q<VisualElement>("press"));
            _blink = _press.schedule.Execute(() =>
            {
                _pressText.style.opacity = _pressText.resolvedStyle.opacity > 0.5f ? 0.15f : 1f;
            }).Every(600);

            _root.RegisterCallback<PointerMoveEvent>(evt => _pointerMoved = PointerMoved(evt.position), TrickleDown.TrickleDown);
            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 1 && IsOpen)
                {
                    Back();
                }
            });
            _root.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0 && IsOpen && _page == Page.Title)
                {
                    Confirm();
                }
            });
        }

        /// <summary>仮のロゴ：赤いななめの帯に「ジャンブレ！」、上にグー・チョキ・パーの札。</summary>
        private void BuildLogo(VisualElement logo)
        {
            _logo = logo;
            var band = InkShape(Red, 7, new Vector2(16, 16), Ink);
            band.AddToClassList("tt-logo-band");
            logo.Add(band);
            logo.Add(MakeLabel("ジャンブレ！", "tt-logo-text", "f-head"));

            string[] hands = { "gu", "choki", "pa" };
            Color[] colors = { Rgba(255, 77, 94), Rgba(255, 196, 40), Rgba(47, 155, 255) };
            for (var i = 0; i < hands.Length; i++)
            {
                var chip = InkShape(colors[i], 6, new Vector2(8, 8), Ink);
                chip.Slant = 0.12f;
                chip.AddToClassList("tt-logo-hand");
                chip.AddToClassList("tt-logo-hand--" + hands[i]);
                var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                icon.AddToClassList("tt-logo-hand-icon");
                icon.AddToClassList("tt-hand-" + hands[i]);
                chip.Add(icon);
                logo.Add(chip);
            }
        }

        private void BuildPress(VisualElement holder)
        {
            _press = holder;
            var band = InkShape(Ink, 0, new Vector2(10, 10), Rgba(0, 0, 0, 0.5f));
            band.AddToClassList("tt-press-band");
            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("tt-press-texts");
            _pressText = MakeLabel("ボタンを押してね", "tt-press-text", "f-head");
            texts.Add(_pressText);
            texts.Add(MakeLabel("PRESS ANY KEY", "tt-press-sub", "f-bold"));
            band.Add(texts);
            holder.Add(band);
        }

        private static JkShape InkShape(Color fill, float border, Vector2 shadowOffset, Color shadow)
        {
            return new JkShape
            {
                Slant = Slant,
                FillA = fill,
                FillB = fill,
                Border = border > 0 ? Ink : Color.clear,
                BorderWidth = border,
                ShadowOffset = shadowOffset,
                ShadowColor = shadow,
                pickingMode = PickingMode.Ignore,
            };
        }

        private void SetVisible(bool visible)
        {
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static Color Rgba(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);

        private static Label MakeLabel(string text, params string[] classes)
        {
            var label = new Label(Core.Text.Kinsoku.Apply(text)) { pickingMode = PickingMode.Ignore };
            foreach (var name in classes)
            {
                label.AddToClassList(name);
            }

            return label;
        }

        /// <summary>背景の上にかける影（縦1列。下を暗く）。</summary>
        private static Texture2D MakeShadeTexture()
        {
            (float at, float alpha)[] stops = { (0f, 0.3f), (0.3f, 0.05f), (0.6f, 0.2f), (1f, 0.85f) };
            const int Size = 256;
            var texture = new Texture2D(1, Size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
            for (var y = 0; y < Size; y++)
            {
                var t = 1f - (float)y / (Size - 1);
                var alpha = stops[stops.Length - 1].alpha;
                for (var i = 0; i < stops.Length - 1; i++)
                {
                    if (t <= stops[i + 1].at)
                    {
                        alpha = Mathf.Lerp(stops[i].alpha, stops[i + 1].alpha, Mathf.InverseLerp(stops[i].at, stops[i + 1].at, t));
                        break;
                    }
                }

                texture.SetPixel(0, y, new Color(10 / 255f, 10 / 255f, 16 / 255f, alpha));
            }

            texture.Apply();
            return texture;
        }

        /// <summary>選んでいるカードの左の「▶」（黄色に墨のふちと影）。</summary>
        private sealed class InkArrow : JkShape
        {
            public InkArrow()
            {
                pickingMode = PickingMode.Ignore;
            }

            protected override void Draw(float width, float height)
            {
                Triangle(new Vector2(3, 3), width, height, Ink, 0);
                Triangle(Vector2.zero, width, height, Ink, 0);
                Triangle(Vector2.zero, width, height, Yellow, 4);
            }

            protected override void DrawOverlay(float width, float height)
            {
            }

            private void Triangle(Vector2 offset, float width, float height, Color color, float inset)
            {
                var top = new Vector2(inset * 0.8f, inset * 1.4f) + offset;
                var tip = new Vector2(width - inset * 1.6f, height / 2f) + offset;
                var bottom = new Vector2(inset * 0.8f, height - inset * 1.4f) + offset;
                Quad(top, tip, bottom, bottom, color, color, color, color);
            }
        }
    }
}

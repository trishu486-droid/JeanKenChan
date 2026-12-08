using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Text;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Dialogue;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Daily
{
    /// <summary>日常の画面で選んだもの。</summary>
    public enum DailyChoiceKind
    {
        Status,
        Jakecchi,

        /// <summary>LIME であきに電話する（アドバイス。行動は使わない）。</summary>
        Lime,

        /// <summary>LIME で子をデートに誘う（<see cref="DailyChoice.Date"/>。1日の行動を使う）。</summary>
        Date,

        /// <summary>知り合った子の好感度を見る。</summary>
        Affection,

        /// <summary>セーブする。</summary>
        Save,

        /// <summary>休む（1日の行動を使って、体力が戻る。2026-12-08）。</summary>
        Rest,

        /// <summary>エリアそのもの（中の行き先を選ばずに行く。行き先が無いエリアや、エリアでイベントが起きるとき）。</summary>
        Area,

        /// <summary>エリアの中の行き先。</summary>
        Spot,
    }

    public sealed class DailyChoice
    {
        public DailyChoiceKind Kind;
        public PlaceDef Area;
        public PlaceDef Spot;

        /// <summary>デートに誘う子（<see cref="DailyChoiceKind.Date"/> のとき）。</summary>
        public DateDef Date;
    }

    /// <summary>
    /// 日常の画面（朝に、今日は何をするか決める）。見本: docs/mockups/world_daily.png（元は DevTools/Mockups/world_ui/daily.html）。
    ///
    /// 形はジャケッチの画面と同じ決まり（ななめのカード、左に色のブロック、大きな見出し、主役の絵）で、色は町の中用（マンガのインク）。
    ///   左上 … 大きな日付と曜日、決勝まであと何日
    ///   下   … 列が3つ（列の見出しもキーの案内も出さない。札だけ並べる）。今日は？（出かける・ジャケッチ・ステータス・好感度・LIME・セーブ）→ どこへ？（エリア）→ エリアの中の行き先
    ///           LIME は2列目が「だれに？」（あきに電話する・誘える子。顔の絵のカード）。子を選ぶとデート（handoff.md の 18）
    ///           出かける以外は行動を使わない（選ぶと DayLoop がその画面や会話を出して、またここに戻る）
    ///           いま選んでいるものは黄色、前の列で選んだもの（道すじ）はクリーム色
    ///   右下 … 選んでいる行き先の詳細（場所の絵が主役。鍛えられる手や上がるもの）と、決めるボタン
    /// 操作: ↑↓ で選ぶ、Enter（→）で次の列へ／決める、Esc（← / 右クリック）で前の列へ。マウスはクリック（乗せると選ぶ）
    /// エリアでイベントが起きるとき（<see cref="GameSession.PeekEvent"/>）は、中の行き先は出さずにエリアごと選ぶ（前と同じ流れ）。
    /// 選んだものは <see cref="DailyChoice"/> で返す。実際に行くのは呼んだ側（DayLoop）。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class DailyScreen : MonoBehaviour
    {
        private const float Slant = 0.2126f; // tan(12°)
        private const string HiddenClass = "is-hidden";

        private static readonly Color Ink = Rgba(21, 20, 27);
        private static readonly Color Card = Rgba(26, 24, 34, 0.92f);
        private static readonly Color Cream = Rgba(255, 244, 220);
        private static readonly Color Yellow = Rgba(255, 210, 63);
        private static readonly Color Red = Rgba(255, 77, 94);
        private static readonly Color LetterBlock = Rgba(52, 48, 63);
        private static readonly Color LetterBlockLit = Rgba(60, 54, 73);
        private static readonly Color Shadow = Rgba(0, 0, 0, 0.55f);

        private static readonly string[] TopItems = { "出かける", "休む", "ジャケッチ", "ステータス", "好感度", "LIME", "セーブ" };

        /// <summary>「出かける」以外の項目で選ぶもの（TopItems と同じ並び。0 番の出かけるは使わない）。</summary>
        private static readonly DailyChoiceKind[] TopKinds =
        {
            DailyChoiceKind.Area, DailyChoiceKind.Rest, DailyChoiceKind.Jakecchi, DailyChoiceKind.Status, DailyChoiceKind.Affection, DailyChoiceKind.Lime, DailyChoiceKind.Save,
        };

        private static readonly string[] TopDescs =
        {
            null,
            "1日ゆっくり休んで、体力を取り戻す。",
            "ジャケッチを開いて、アーツとチャームをセットする。",
            "手のレベル・メモリ・チャームを見る。",
            "知り合った子の好感度を見る。",
            "LIME で電話する。あきにはアドバイスを聞ける。仲よくなった子は、デートに誘える。",
            "ここまでをセーブする。ゲームオーバーになったら、最後にセーブしたところからやり直し。",
        };

        /// <summary>1列目の絵（ButtonIcons）。</summary>
        private static readonly string[] TopIcons = { "goout", "rest", "jakecchi", "status", "affection", "lime", "save" };

        /// <summary>アイコンを付ける行き先（ジムのメニュー）。色の面は種類の色ではなく、上がるものの色（<see cref="SpotIconColor"/>）。</summary>
        private static readonly Dictionary<string, string> SpotIcons = new Dictionary<string, string>
        {
            { "gym_bench", "bench" }, { "gym_sandbag", "sandbag" }, { "gym_sparring", "sparring" }, { "gym_running", "running" },
        };

        /// <summary>選んでいるカードのまわりの白い光（チョキの黄の面と、選んでいる黄色を見分けるため）。</summary>
        private static readonly Color CursorGlow = Rgba(255, 255, 255, 0.9f);

        private static readonly string[] TopButtons = { null, "休む", "開く", "見る", "見る", "相手を選ぶ", "セーブする" };

        /// <summary>TopItems の中の LIME の位置。</summary>
        private const int LimeIndex = 5;

        /// <summary>LIME の「だれに？」の先頭（アドバイスをくれるあき）。</summary>
        private const string AdviserId = "aki";

        [SerializeField]
        private ArtLibrary _art;

        private VisualElement _root;
        private VisualElement _background;
        private Label _date;
        private JkShape _dow;
        private Label _dowLabel;
        private VisualElement _leftHolder;
        private VisualElement _columns;
        private VisualElement _detail;
        private VisualElement _dayLayer;
        private FramedPanel _sleepPanel;
        private CalendarPanel _calendar;
        private StatusPanel _status;
        private AffectionPanel _affection;
        private VisualElement _sleepMessage;
        private VisualElement _sleepWindowDay;
        private VisualElement _sleeper;

        private GameSession _session;
        private Action<DailyChoice> _onChosen;
        private readonly List<PlaceDef> _areas = new List<PlaceDef>();
        private readonly List<List<PlaceDef>> _spots = new List<List<PlaceDef>>();

        /// <summary>行けるはずだが、体力が足りなくて行けないエリア（ジム。暗くして「体力が足りない」と出す。2026-12-08）。</summary>
        private readonly HashSet<PlaceDef> _tired = new HashSet<PlaceDef>();

        private VisualElement _stamina;

        /// <summary>今誘える子（LIME の「だれに？」で、あきの下に並べる）。</summary>
        private readonly List<DateDef> _dates = new List<DateDef>();

        /// <summary>操作している列（0 今日は？、1 どこへ？、2 行き先）。</summary>
        private int _focus;

        private readonly int[] _cursor = new int[3];

        /// <summary>
        /// 最後にマウスがあった位置。画面を作り直すと、止まっているマウスの下に新しいカードが来て「乗せた」ことになるので、
        /// マウスが実際に動いたときだけ、乗せたカードを選ぶ。
        /// </summary>
        private Vector2? _lastPointer;

        /// <summary>いま届いているマウスの動きが、本当に動いたものか（画面全体で先に決める）。</summary>
        private bool _pointerMoved;

        public bool IsOpen => _session != null;

        private void OnEnable()
        {
            Bind();
            if (!IsOpen)
            {
                SetVisible(false);
            }
        }

        /// <summary>
        /// 画面を開く。選んだら onChosen を呼ぶ（画面は開いたまま。とじるのは <see cref="Hide"/>）。
        /// resetCursor が false なら、前に開いたときのカーソルの位置から始める（ステータスやジャケッチから戻ったとき）。
        /// </summary>
        public void Open(GameSession session, string backgroundId, bool resetCursor, Action<DailyChoice> onChosen)
        {
            Bind();
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _onChosen = onChosen;

            _areas.Clear();
            _spots.Clear();
            _tired.Clear();
            var available = session.AvailablePlaces();
            var tired = session.TooTiredPlaces();
            foreach (var area in session.Database.PlaceList.Where(p => available.Contains(p) || tired.Contains(p)))
            {
                _areas.Add(area);
                if (tired.Contains(area))
                {
                    _tired.Add(area);
                    _spots.Add(new List<PlaceDef>());
                    continue;
                }

                // エリアでイベントが起きるときは、選んだらすぐ起きるので、中の行き先は出さない
                _spots.Add(session.PeekEvent(area.Id) == null ? session.AvailableSpots(area.Id) : new List<PlaceDef>());
            }

            _dates.Clear();
            _dates.AddRange(session.AvailableDates());

            if (resetCursor)
            {
                _focus = 0;
                Array.Clear(_cursor, 0, _cursor.Length);
            }
            else
            {
                _focus = 0;
            }

            _lastPointer = null;
            var texture = _art != null ? _art.Background(backgroundId) : null;
            _background.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
            BuildHeader();
            SetVisible(true);
            Refresh();
        }

        public void Hide()
        {
            if (_calendar != null && _calendar.IsShown)
            {
                _calendar.Close();
            }

            if (_status != null && _status.IsShown)
            {
                _status.Close();
            }

            if (_affection != null && _affection.IsShown)
            {
                _affection.Close();
            }

            _session = null;
            _onChosen = null;
            SetVisible(false);
        }

        // ---- 日付が変わる（decisions.md の「日付が変わるときの演出」） ----

        /// <summary>寝ている場面の長さ（秒）。</summary>
        private const float SleepSeconds = 1.8f;

        /// <summary>寝ているちびの2枚を入れ替える間隔（秒）。</summary>
        private const float SleepFrameSeconds = 0.75f;

        /// <summary>
        /// 日付が変わる演出。夜の部屋にパッと切り替わり、まん中の枠の中でちびが寝て、窓が夜から朝になる。
        /// 外の部屋も朝になったら、左上の日付がめくれて次の日になり、枠が消える。決定キー・クリック・タップで飛ばせる。
        /// 終わったら画面は隠す（そのあと <see cref="Open"/> すれば、同じ部屋と日付のままメニューが出る）。
        /// </summary>
        /// <param name="fromDate">前の日の日付（"8/1" の形）。</param>
        /// <param name="fromWeekday">前の日の曜日（"月" など）。</param>
        /// <param name="calendar">次の日になったカレンダー。</param>
        public IEnumerator PlayDateChange(string fromDate, string fromWeekday, GameCalendar calendar, string roomId, string nightRoomId)
        {
            Bind();
            var toDate = calendar.Month + "/" + calendar.DayOfMonth;
            var toWeekday = calendar.WeekdayLabel;

            _date.text = fromDate;
            SetWeekday(fromWeekday);
            _leftHolder.Clear();
            _columns.Clear();
            _detail.Clear();
            SetBackgroundImage(_background, nightRoomId);
            SetBackgroundImage(_dayLayer, roomId);
            _dayLayer.style.opacity = 0f;
            SetBackgroundImage(_sleepWindowDay, "sleep_panel");
            _sleepWindowDay.style.opacity = 0f;
            _sleepPanel.Show();
            _sleepMessage.style.display = DisplayStyle.Flex;
            _sleepMessage.style.opacity = 0f;
            _date.style.scale = Scale.None();
            _dow.style.scale = Scale.None();
            SetVisible(true);

            // 時間割（秒）：枠が出る → 寝る → 窓が朝になる → 部屋も朝 → 日付がめくれる → 枠が消える
            const float PanelIn = 0.2f;
            const float WindowFrom = 0.75f;
            const float WindowTo = 1.25f;
            const float RoomTo = 1.45f;
            const float FlipAt = 1.45f;
            const float FlipHalf = 0.12f;
            const float PanelOut = 0.2f;
            var total = SleepSeconds + PanelOut;

            var elapsed = 0f;
            var flipped = false;
            while (elapsed < total)
            {
                yield return null;
                elapsed += Time.unscaledDeltaTime;
                if (elapsed > 0.15f && SkipPressed())
                {
                    break;
                }

                // 枠と会話の欄はいっしょに出て、いっしょに消える
                var panelIn = Mathf.Clamp01(elapsed / PanelIn);
                var panelOut = Mathf.Clamp01((elapsed - SleepSeconds) / PanelOut);
                if (panelOut > 0f)
                {
                    _sleepPanel.SetPopOut(panelOut);
                }
                else
                {
                    _sleepPanel.SetPopIn(panelIn);
                }

                _sleepMessage.style.opacity = panelIn * (1f - panelOut);

                var frame = Mathf.FloorToInt(elapsed / SleepFrameSeconds) % 2;
                SetCharacterImage(_sleeper, frame == 0 ? "sleep1" : "sleep2");

                _sleepWindowDay.style.opacity = Mathf.InverseLerp(WindowFrom, WindowTo, elapsed);
                _dayLayer.style.opacity = Mathf.InverseLerp(WindowTo, RoomTo, elapsed);

                // 日付は縦につぶして、次の日にして、また広げる（めくれる）
                var flip = elapsed - FlipAt;
                if (flip >= 0f && flip < FlipHalf * 2f)
                {
                    if (flip >= FlipHalf && !flipped)
                    {
                        flipped = true;
                        _date.text = toDate;
                        SetWeekday(toWeekday);
                    }

                    var squash = flip < FlipHalf ? 1f - flip / FlipHalf : (flip - FlipHalf) / FlipHalf;
                    var scale = new Scale(new Vector3(1f, Mathf.Max(0.02f, squash), 1f));
                    _date.style.scale = scale;
                    _dow.style.scale = scale;
                }
                else if (flip >= FlipHalf * 2f)
                {
                    _date.style.scale = Scale.None();
                    _dow.style.scale = Scale.None();
                }
            }

            // 飛ばしたときも、最後の形にそろえる
            _date.text = toDate;
            SetWeekday(toWeekday);
            _date.style.scale = Scale.None();
            _dow.style.scale = Scale.None();
            SetBackgroundImage(_background, roomId);
            _dayLayer.style.opacity = 0f;
            _sleepPanel.Hide();
            _sleepMessage.style.display = DisplayStyle.None;
            SetVisible(false);
        }

        /// <summary>決定キー・クリック・タップが押されたか（演出を飛ばす）。</summary>
        private static bool SkipPressed()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                                     keyboard.spaceKey.wasPressedThisFrame))
            {
                return true;
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                return true;
            }

            var touch = Touchscreen.current;
            return touch != null && touch.primaryTouch.press.wasPressedThisFrame;
        }

        private void SetBackgroundImage(VisualElement element, string backgroundId)
        {
            var texture = _art != null ? _art.Background(backgroundId) : null;
            element.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        private void SetCharacterImage(VisualElement element, string expression)
        {
            var texture = _art != null ? _art.Character("player", expression) : null;
            element.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        /// <summary>
        /// 寝ている場面の部品：朝の部屋（夜の部屋の上に重ねて、だんだん出す）と、まん中より少し上の白い縁の枠
        /// （窓の夜と朝の絵を重ね、手前に寝ているちび。枠は 4:3、ちびは幅72%・下から2.5%）、下の会話の欄。
        /// </summary>
        private void BuildSleepParts()
        {
            _dayLayer = new VisualElement { pickingMode = PickingMode.Ignore };
            _dayLayer.AddToClassList("dl-bg");
            _dayLayer.style.opacity = 0f;
            _root.Insert(_root.IndexOf(_background) + 1, _dayLayer);

            // 白い縁の 4:3 の枠。画面の高さの 40% を中心に、幅は画面の 44%（下の会話の欄と重ならない。ジムの枠と同じ）
            _sleepPanel = FramedPanel.Landscape();
            var night = SleepLayer();
            SetBackgroundImage(night, "sleep_panel_night");
            _sleepPanel.Content.Add(night);
            _sleepWindowDay = SleepLayer();
            _sleepPanel.Content.Add(_sleepWindowDay);

            _sleeper = new VisualElement { pickingMode = PickingMode.Ignore };
            _sleeper.style.position = Position.Absolute;
            _sleeper.style.left = new Length(14, LengthUnit.Percent);
            _sleeper.style.width = new Length(72, LengthUnit.Percent);
            _sleeper.style.bottom = new Length(2.5f, LengthUnit.Percent);
            _sleeper.style.height = new Length(95, LengthUnit.Percent);
            _sleeper.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            _sleeper.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Bottom);
            _sleepPanel.Content.Add(_sleeper);

            // 部屋の影より手前・日付より奥
            _root.Insert(_root.IndexOf(_date.parent), _sleepPanel.Root);

            // 下の会話の欄（会話画面と同じ見た目・位置）
            _sleepMessage = InkWindow.Create("今日はもう寝よう。", "dl-sleep-window", "dl-sleep-text", out _);
            _sleepMessage.style.display = DisplayStyle.None;
            _root.Insert(_root.IndexOf(_date.parent), _sleepMessage);
        }

        private static VisualElement SleepLayer()
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.style.position = Position.Absolute;
            layer.style.left = 0;
            layer.style.top = 0;
            layer.style.right = 0;
            layer.style.bottom = 0;
            layer.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            return layer;
        }

        /// <summary>開発ビルドの自動撮影用：キーを押したことにする（up / down / enter / right / left / esc）。</summary>
        public void DevKey(string key)
        {
            if (!IsOpen)
            {
                return;
            }

            if (_calendar.IsShown)
            {
                _calendar.DevKey(key);
                return;
            }

            if (_status.IsShown)
            {
                _status.DevKey(key);
                return;
            }

            if (_affection.IsShown)
            {
                _affection.DevKey(key);
                return;
            }

            if (key == "cal")
            {
                OpenCalendar();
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
                case "enter":
                case "right":
                    Confirm();
                    break;
                case "left":
                case "esc":
                    Back();
                    break;
            }
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (!IsOpen || keyboard == null)
            {
                return;
            }

            // カレンダーを開いているあいだは、キーはカレンダーだけが使う
            if (_calendar.IsShown)
            {
                _calendar.HandleKeys(keyboard);
                return;
            }

            // ステータスも同じ（とじるだけ）
            if (_status.IsShown)
            {
                _status.HandleKeys(keyboard);
                return;
            }

            if (_affection.IsShown)
            {
                _affection.HandleKeys(keyboard);
                return;
            }

            if (keyboard.cKey.wasPressedThisFrame)
            {
                OpenCalendar();
            }
            else if (keyboard.upArrowKey.wasPressedThisFrame)
            {
                Move(-1);
            }
            else if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                Move(1);
            }
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                     keyboard.spaceKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
            {
                Confirm();
            }
            else if (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame ||
                     keyboard.leftArrowKey.wasPressedThisFrame)
            {
                Back();
            }
        }

        // ---- 操作 ----

        private bool GoingOut => _cursor[0] == 0;

        /// <summary>1列目で LIME を選んでいる（2列目は「だれに？」）。</summary>
        private bool Calling => _cursor[0] == LimeIndex;

        /// <summary>「だれに？」の数（あき＋誘える子）。</summary>
        private int ContactCount => 1 + _dates.Count;

        private PlaceDef CurrentArea => _areas.Count > 0 ? _areas[Mathf.Clamp(_cursor[1], 0, _areas.Count - 1)] : null;

        private List<PlaceDef> CurrentSpots => _areas.Count > 0 ? _spots[Mathf.Clamp(_cursor[1], 0, _areas.Count - 1)] : new List<PlaceDef>();

        private int CountOf(int column)
        {
            switch (column)
            {
                case 0:
                    return TopItems.Length;
                case 1:
                    return GoingOut ? _areas.Count : Calling ? ContactCount : 0;
                default:
                    return GoingOut ? CurrentSpots.Count : 0;
            }
        }

        private void Move(int delta)
        {
            var count = CountOf(_focus);
            if (count == 0)
            {
                return;
            }

            var before = _cursor[_focus];
            _cursor[_focus] = (_cursor[_focus] + delta + count) % count;
            if (_cursor[_focus] != before)
            {
                SePlayer.Play(SeIds.Cursor);
            }

            if (_focus < 2)
            {
                // 前の列を動かしたら、次の列は上から
                for (var i = _focus + 1; i < _cursor.Length; i++)
                {
                    _cursor[i] = 0;
                }
            }

            Refresh();
        }

        private void Confirm()
        {
            switch (_focus)
            {
                case 0:
                    if (Calling)
                    {
                        _focus = 1;
                        _cursor[1] = Mathf.Clamp(_cursor[1], 0, ContactCount - 1);
                        SePlayer.Play(SeIds.Cursor);
                        Refresh();
                    }
                    else if (TopKinds[_cursor[0]] == DailyChoiceKind.Status)
                    {
                        // ステータスは見るだけなので、日常の画面に重ねて出す（行動は使わない）
                        _status.Show(_session.Database, _session.Progress, null);
                    }
                    else if (TopKinds[_cursor[0]] == DailyChoiceKind.Affection)
                    {
                        // 好感度も見るだけなので、日常の画面に重ねて出す
                        _affection.Show(_session, _art, null);
                    }
                    else if (!GoingOut)
                    {
                        Choose(new DailyChoice { Kind = TopKinds[_cursor[0]] });
                    }
                    else if (_areas.Count > 0)
                    {
                        _focus = 1;
                        SePlayer.Play(SeIds.Cursor);
                        Refresh();
                    }

                    break;
                case 1:
                    if (Calling)
                    {
                        var contact = _cursor[1];
                        Choose(contact == 0
                            ? new DailyChoice { Kind = DailyChoiceKind.Lime }
                            : new DailyChoice { Kind = DailyChoiceKind.Date, Date = _dates[contact - 1] });
                    }
                    else if (CurrentSpots.Count > 0)
                    {
                        _focus = 2;
                        _cursor[2] = Mathf.Clamp(_cursor[2], 0, CurrentSpots.Count - 1);
                        SePlayer.Play(SeIds.Cursor);
                        Refresh();
                    }
                    else if (CurrentArea != null && _tired.Contains(CurrentArea))
                    {
                        // 体力が足りないので行けない
                        SePlayer.Play(SeIds.Cursor);
                    }
                    else if (CurrentArea != null)
                    {
                        Choose(new DailyChoice { Kind = DailyChoiceKind.Area, Area = CurrentArea });
                    }

                    break;
                default:
                    if (CurrentSpots.Count > 0)
                    {
                        Choose(new DailyChoice { Kind = DailyChoiceKind.Spot, Area = CurrentArea, Spot = CurrentSpots[_cursor[2]] });
                    }

                    break;
            }
        }

        private void Back()
        {
            if (_focus > 0)
            {
                _focus--;
                SePlayer.Play(SeIds.Cursor);
                Refresh();
            }
        }

        /// <summary>マウスが前の位置から動いたか。はじめての位置は覚えるだけ。</summary>
        private bool PointerMoved(Vector2 position)
        {
            var last = _lastPointer;
            _lastPointer = position;
            return last.HasValue && (position - last.Value).sqrMagnitude > 1f;
        }

        private void Choose(DailyChoice choice)
        {
            var onChosen = _onChosen;
            _onChosen = null;
            onChosen?.Invoke(choice);
        }

        /// <summary>マウス：カードに乗せたら、その列のそのカードを選ぶ。</summary>
        private void Point(int column, int index)
        {
            if (_focus == column && _cursor[column] == index)
            {
                return;
            }

            if (column < 2 && _cursor[column] != index)
            {
                for (var i = column + 1; i < _cursor.Length; i++)
                {
                    _cursor[i] = 0;
                }
            }

            _focus = column;
            _cursor[column] = index;
            SePlayer.Play(SeIds.Cursor);
            Refresh();
        }

        // ---- 画面を組む ----

        private void BuildHeader()
        {
            var calendar = _session.Calendar;
            _date.text = calendar.Month + "/" + calendar.DayOfMonth;
            SetWeekday(calendar.WeekdayLabel);

            BuildStamina();

            // 「決勝まであと何日」は出さない（2026-12-05。決勝の日は最初に伝えて、あとはカレンダーで見る）。決勝の当日だけ札を出す
            _leftHolder.Clear();
            if (calendar.Day != calendar.Rules.FinalsDay)
            {
                return;
            }

            var box = InkShape(Yellow, 4, new Vector2(6, 6), Ink);
            var text = new VisualElement { pickingMode = PickingMode.Ignore };
            text.AddToClassList("dl-left-text");
            text.Add(MakeLabel("今日は 決勝", "f-head"));
            box.Add(text);
            _leftHolder.Add(box);
        }

        /// <summary>日付の下の体力のゲージ（2026-12-08）。「体力」・バー・「70 / 100」。</summary>
        private void BuildStamina()
        {
            if (_stamina == null)
            {
                _stamina = new VisualElement { pickingMode = PickingMode.Ignore };
                _stamina.AddToClassList("dl-stamina");
                // 日付と同じ層に置く（あとから開くステータスなどの板の下になるように）
                _leftHolder.parent.Insert(_leftHolder.parent.IndexOf(_leftHolder), _stamina);
            }

            _stamina.Clear();
            var progress = _session.Progress;
            var box = InkShape(Ink, 4, new Vector2(6, 6), Shadow);
            box.AddToClassList("dl-stamina-box");
            box.Add(MakeLabel("体力", "dl-stamina-label", "f-head"));
            var bar = new VisualElement { pickingMode = PickingMode.Ignore };
            bar.AddToClassList("dl-stamina-bar");
            var fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.AddToClassList("dl-stamina-fill");
            fill.style.width = Length.Percent(100f * progress.Stamina / Mathf.Max(1, progress.StaminaMax));
            bar.Add(fill);
            box.Add(bar);
            box.Add(MakeLabel(progress.Stamina + " / " + progress.StaminaMax, "dl-stamina-num", "f-head"));
            _stamina.Add(box);
        }

        private void Refresh()
        {
            _columns.Clear();

            // 今日は？
            var column1 = MakeColumn("dl-col1");
            for (var i = 0; i < TopItems.Length; i++)
            {
                column1.Add(MakeCard(0, i, TopItems[i], null, null, null, true, TopIcons[i]));
            }

            // どこへ？
            if (GoingOut && _areas.Count > 0)
            {
                var column2 = MakeColumn("dl-col2");
                for (var i = 0; i < _areas.Count; i++)
                {
                    var area = _areas[i];
                    var tiredArea = _tired.Contains(area);
                    var card = MakeCard(1, i, ShortName(area.Name), tiredArea ? "体力が足りない" : SubName(area.Name),
                        _art != null ? _art.Background(area.Id) : null, area.Name, false);
                    if (tiredArea)
                    {
                        card.style.opacity = 0.5f;
                    }

                    column2.Add(card);
                }

                // エリアの中の行き先。「どこへ？」の列を選んでいるときだけ出す（1列目で「出かける」にカーソルを当てただけでは開かない。2026-12-07・本人）
                var spots = CurrentSpots;
                if (spots.Count > 0 && _focus >= 1)
                {
                    var column3 = MakeColumn("dl-col3");
                    for (var i = 0; i < spots.Count; i++)
                    {
                        var spot = spots[i];
                        var sub = SubName(spot.Name) ?? TrainsText(spot);
                        if (SpotIcons.TryGetValue(spot.Id, out var spotIcon))
                        {
                            column3.Add(MakeCard(2, i, ShortName(spot.Name), sub, null, spot.Name, true, spotIcon, SpotIconColor(spot)));
                        }
                        else
                        {
                            column3.Add(MakeCard(2, i, ShortName(spot.Name), sub, _art != null ? _art.Background(spot.Id) : null, spot.Name, false));
                        }
                    }
                }
            }
            else if (Calling)
            {
                // だれに？（あきに電話する・誘える子）
                var column2 = MakeColumn("dl-col2");
                for (var i = 0; i < ContactCount; i++)
                {
                    var id = ContactId(i);
                    var name = ContactName(i);
                    column2.Add(MakeCard(1, i, name, i == 0 ? "アドバイス" : "デートに誘う", CharacterFaces.Get(_art, id), name, false,
                        blockColor: ContactColor(i)));
                }
            }

            BuildDetail();
        }

        /// <summary>列（見出しは出さない。札だけ並べる）。</summary>
        private VisualElement MakeColumn(string className)
        {
            var column = new VisualElement();
            column.AddToClassList("dl-col");
            column.AddToClassList(className);
            _columns.Add(column);
            return column;
        }

        /// <summary>
        /// カード1枚。plain なら左に種類の色のブロックと絵（ButtonIcons。iconColor があればその色。icon が無ければ細い赤のブロック）、
        /// そうでなければ場所の絵（無ければ頭の1文字）。選んでいるカードは黄色に塗り、右にずらし、まわりを白く光らせる。
        /// </summary>
        private JkShape MakeCard(int column, int index, string name, string sub, Texture image, string letterSource, bool plain, string icon = null,
            Color? iconColor = null, Color? blockColor = null)
        {
            var cursor = _focus == column && _cursor[column] == index;
            var path = _focus > column && _cursor[column] == index;
            var card = new JkShape { Slant = Slant, Border = Ink, BorderWidth = 4 };
            card.AddToClassList("dl-card");
            card.EnableInClassList("dl-card--small", column == 0);
            card.EnableInClassList("is-cursor", cursor);
            card.EnableInClassList("is-path", path);
            card.FillA = card.FillB = cursor ? Yellow : path ? Cream : Card;
            card.ShadowColor = cursor ? Ink : Shadow;
            card.ShadowOffset = cursor ? new Vector2(8, 8) : new Vector2(6, 6);
            if (cursor)
            {
                card.Glow = CursorGlow;
                card.GlowSize = 10;
                card.style.translate = new Translate(14, 0);
            }

            // 1列目は項目が多いので低いカード（USS の .dl-card--small と合わせる）
            var Height = column == 0 ? 62f : 74f;
            var shiftAtMiddle = (Height - 8) / 2f * Slant;
            float block;
            if (plain && icon != null)
            {
                block = iconColor.HasValue
                    ? ButtonIcons.Attach(card, icon, iconColor.Value, 62, 48)
                    : ButtonIcons.Attach(card, icon, 62, 48);
            }
            else if (plain)
            {
                block = 16;
                card.BlockWidth = block;
                card.BlockA = card.BlockB = Red;
            }
            else
            {
                block = 104;
                card.BlockWidth = block;
                card.DividerWidth = 4;
                card.Divider = Ink;
                if (image != null)
                {
                    card.BlockImage = image;
                    if (blockColor.HasValue)
                    {
                        // 透けているところ（顔の絵のまわり）の色
                        card.BlockA = card.BlockB = blockColor.Value;
                    }
                }
                else
                {
                    card.BlockA = card.BlockB = cursor || path ? LetterBlockLit : LetterBlock;
                    var letter = MakeLabel(string.IsNullOrEmpty(letterSource) ? "?" : letterSource.Substring(0, 1), "dl-card-letter", "f-head");
                    letter.style.left = 4 + shiftAtMiddle;
                    letter.style.width = block;
                    card.Add(letter);
                }

                block += 4;
            }

            var body = new VisualElement { pickingMode = PickingMode.Ignore };
            body.AddToClassList("dl-card-body");
            body.style.left = 4 + shiftAtMiddle + block + 20;
            body.style.right = 24;
            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("dl-card-texts");
            texts.Add(MakeLabel(name, "dl-card-name", "f-head"));
            if (!string.IsNullOrEmpty(sub))
            {
                texts.Add(MakeLabel(sub, "dl-card-sub", "f-bold"));
            }

            body.Add(texts);
            card.Add(body);

            if (cursor)
            {
                var arrow = new InkArrow();
                arrow.AddToClassList("dl-arrow");
                card.Add(arrow);
            }

            card.RegisterCallback<PointerMoveEvent>(_ =>
            {
                if (IsOpen && _pointerMoved)
                {
                    Point(column, index);
                }
            });
            card.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0 && IsOpen)
                {
                    Point(column, index);
                    Confirm();
                }
            });
            return card;
        }

        /// <summary>右下の詳細。いちばん奥の列で選んでいるもの。</summary>
        private void BuildDetail()
        {
            _detail.Clear();
            string name;
            string area = null;
            Texture photo = null;
            Color? photoColor = null;
            string letter;
            string button;
            var chips = new List<(string text, Color color, bool light)>();
            string desc = null;
            string icon = null;
            var disabled = false;

            if (Calling && _focus >= 1)
            {
                var contact = _cursor[1];
                name = ContactName(contact);
                letter = name.Substring(0, 1);
                photo = CharacterFaces.Get(_art, ContactId(contact), "smile");
                photoColor = ContactColor(contact);
                if (contact == 0)
                {
                    chips.Add(("アドバイス", Cream, true));
                    chips.Add(("行動は使わない", Ink, false));
                    desc = "どこかで何かあれば、うわさ程度に教えてくれる。";
                    button = "電話する";
                }
                else
                {
                    chips.Add(("デート", ButtonIcons.Heart, false));
                    chips.Add(("好感度 " + _session.Progress.AffectionOf(ContactId(contact)), Ink, false));
                    desc = "電話でデートに誘う。行き先は、電話のあとで決める。1日の行動を使う。";
                    button = "誘う";
                }
            }
            else if (!GoingOut)
            {
                name = TopItems[_cursor[0]];
                letter = name.Substring(0, 1);
                if (TopKinds[_cursor[0]] == DailyChoiceKind.Rest)
                {
                    var progress = _session.Progress;
                    var after = Mathf.Min(progress.StaminaMax, progress.Stamina + progress.Calendar.Rules.RestStamina);
                    chips.Add(("体力 " + progress.Stamina + " → " + after, Ink, false));
                }

                desc = TopDescs[_cursor[0]];
                button = TopButtons[_cursor[0]];
                icon = TopIcons[_cursor[0]];
            }
            else
            {
                var place = _focus >= 2 && CurrentSpots.Count > 0 ? CurrentSpots[_cursor[2]] : CurrentArea;
                if (place == null)
                {
                    return;
                }

                name = ShortName(place.Name);
                letter = name.Substring(0, 1);
                photo = _art != null ? (_art.Background(place.Id) ?? _art.Background(place.Parent)) : null;
                if (!place.IsArea && CurrentArea != null)
                {
                    area = ShortName(CurrentArea.Name);
                }

                var subName = SubName(place.Name);
                if (subName != null)
                {
                    chips.Add((subName, Cream, true));
                }

                if (place.TrainsHand.HasValue)
                {
                    chips.Add((HandLabel(place.TrainsHand.Value) + "を鍛える", HandColor(place.TrainsHand.Value), false));
                }

                foreach (var gain in GainTexts(place.Gain))
                {
                    chips.Add((gain, Ink, false));
                }

                var spotCount = place.IsArea ? _spots[_areas.IndexOf(place)].Count : 0;
                if (_tired.Contains(place))
                {
                    chips.Add(("体力 " + _session.Progress.Stamina + " / " + place.StaminaCost + " いる", Ink, false));
                    desc = "体力が足りない。休むと、体力が戻る。";
                    button = "体力が足りない";
                    disabled = true;
                }
                else if (place.IsArea && spotCount > 0)
                {
                    chips.Add(("行き先 " + spotCount + "か所", Ink, false));
                    button = "行き先を選ぶ";
                }
                else
                {
                    button = "ここに行く";
                }
            }

            // 場所の絵（ななめ、太いふち、ずらした影）
            var frame = new JkShape
            {
                Slant = Slant,
                Border = Ink,
                BorderWidth = 5,
                FillA = Rgba(34, 32, 42),
                FillB = Rgba(34, 32, 42),
                ShadowColor = Rgba(0, 0, 0, 0.6f),
                ShadowOffset = new Vector2(8, 8),
                pickingMode = PickingMode.Ignore,
            };
            frame.AddToClassList("dl-photo");
            if (photoColor.HasValue)
            {
                frame.FillA = frame.FillB = photoColor.Value;
            }

            if (photo != null)
            {
                frame.BlockImage = photo;
                frame.BlockWidth = 600 - 10 - (300 - 10) * Slant;
            }
            else if (icon != null)
            {
                // 1列目の項目は、種類の色に大きな絵
                frame.FillA = frame.FillB = ButtonIcons.ColorOf(icon);
                var big = ButtonIcons.MakeIcon(icon);
                big.AddToClassList("dl-photo-icon");
                frame.Add(big);
            }
            else
            {
                frame.Add(MakeLabel(letter, "dl-photo-letter", "f-head"));
            }

            _detail.Add(frame);

            if (area != null)
            {
                var chip = InkShape(Ink, 0, Vector2.zero, Color.clear);
                chip.AddToClassList("dl-area-chip");
                chip.Add(MakeLabel(area, "f-bold"));
                _detail.Add(chip);
            }

            _detail.Add(MakeLabel(name, "dl-dname", "f-head"));

            var descRow = new VisualElement { pickingMode = PickingMode.Ignore };
            descRow.AddToClassList("dl-desc");
            foreach (var (text, color, light) in chips)
            {
                var chip = InkShape(color, 3, Vector2.zero, Color.clear);
                chip.AddToClassList("dl-chip");
                chip.EnableInClassList("is-light", light);
                chip.Add(MakeLabel(text, "f-bold"));
                descRow.Add(chip);
            }

            if (desc != null)
            {
                descRow.Add(MakeLabel(Kinsoku.Apply(desc), "dl-desc-text", "f-bold"));
            }

            _detail.Add(descRow);

            var go = InkShape(disabled ? ButtonIcons.Back : Red, 5, new Vector2(7, 7), Ink);
            go.pickingMode = PickingMode.Position;
            go.AddToClassList("dl-go");
            go.Add(MakeLabel(button, "f-head"));
            go.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0 && IsOpen)
                {
                    Confirm();
                }
            });
            _detail.Add(go);
        }

        // ---- 文 ----

        /// <summary>「駅前広場（野良試合）」→「駅前広場」。</summary>
        private static string ShortName(string name)
        {
            var index = name.IndexOf('（');
            return index > 0 ? name.Substring(0, index) : name;
        }

        /// <summary>「駅前広場（野良試合）」→「野良試合」。かっこが無ければ null。</summary>
        private static string SubName(string name)
        {
            var open = name.IndexOf('（');
            var close = name.LastIndexOf('）');
            return open > 0 && close > open ? name.Substring(open + 1, close - open - 1) : null;
        }

        /// <summary>「だれに？」の i 番目のキャラID（0 はあき）。</summary>
        private string ContactId(int index)
        {
            return index == 0 ? AdviserId : _dates[index - 1].Heroine;
        }

        private string ContactName(int index)
        {
            var id = ContactId(index);
            return _session.Database.SpeakerName(id) ?? id;
        }

        /// <summary>顔の絵の透けているところの色：あきは LIME の緑、デートの子は好感度のピンク。</summary>
        private static Color ContactColor(int index)
        {
            return index == 0 ? ButtonIcons.People : ButtonIcons.Heart;
        }

        private static string TrainsText(PlaceDef place)
        {
            return place.TrainsHand.HasValue ? HandLabel(place.TrainsHand.Value) + "を鍛える" : null;
        }

        private static IEnumerable<string> GainTexts(TrainingGain gain)
        {
            if (gain == null)
            {
                yield break;
            }

            if (gain.Exp != 0) yield return "経験値 +" + gain.Exp;
            if (gain.Critical != 0) yield return "会心 +" + gain.Critical;
            if (gain.Cost != 0) yield return "メモリ上限 +" + gain.Cost;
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

        /// <summary>ジムのメニューのアイコンの面の色：鍛える手の色、手でなければ（ランニング＝メモリ）紫。</summary>
        private static Color SpotIconColor(PlaceDef place)
        {
            return place.TrainsHand.HasValue ? HandColor(place.TrainsHand.Value) : ButtonIcons.Gear;
        }

        private static Color HandColor(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return Rgba(255, 77, 94);
                case Hand.Choki:
                    return Rgba(230, 160, 0);
                default:
                    return Rgba(47, 155, 255);
            }
        }

        // ---- 部品 ----

        private void Bind()
        {
            if (_root != null)
            {
                return;
            }

            var root = GetComponent<UIDocument>().rootVisualElement;
            _root = root.Q<VisualElement>("daily");
            _background = root.Q<VisualElement>("background");
            _date = root.Q<Label>("date");
            _leftHolder = root.Q<VisualElement>("left-holder");
            _columns = root.Q<VisualElement>("columns");
            _detail = root.Q<VisualElement>("detail");

            var shade = new VisualElement { pickingMode = PickingMode.Ignore };
            shade.AddToClassList("dl-fill");
            shade.style.backgroundImage = new StyleBackground(MakeShadeTexture());
            _root.Insert(_root.IndexOf(_background) + 1, shade);
            BuildSleepParts();

            _dow = InkShape(Red, 4, new Vector2(5, 5), Ink);
            _dow.style.position = Position.Absolute;
            _dow.style.left = 0;
            _dow.style.top = 0;
            _dow.style.right = 0;
            _dow.style.bottom = 0;
            _dow.style.justifyContent = Justify.Center;
            _dowLabel = MakeLabel(string.Empty, "f-head");
            _dowLabel.style.fontSize = 34;
            _dowLabel.style.color = Color.white;
            _dowLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            _dow.Add(_dowLabel);
            root.Q<VisualElement>("dow-holder").Add(_dow);

            // 左上の日付を押すと、2か月分のカレンダーとメモが出る（キーは C）
            var dateRow = _date.parent;
            dateRow.pickingMode = PickingMode.Position;
            dateRow.AddToClassList("dl-date-button");
            dateRow.RegisterCallback<ClickEvent>(_ => OpenCalendar());
            _calendar = new CalendarPanel();
            _root.Add(_calendar.Root);
            _status = new StatusPanel();
            _root.Add(_status.Root);
            _affection = new AffectionPanel();
            _root.Add(_affection.Root);

            _root.RegisterCallback<PointerMoveEvent>(evt => _pointerMoved = PointerMoved(evt.position), TrickleDown.TrickleDown);
            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 1 && IsOpen)
                {
                    Back();
                }
            });
        }

        /// <summary>2か月分のカレンダーとメモを開く（日付を押す・C キー）。</summary>
        private void OpenCalendar()
        {
            if (!IsOpen || _calendar.IsShown)
            {
                return;
            }

            _calendar.Show(_session.Progress, null);
        }

        /// <summary>曜日の札の字と色（平日は墨・土は青・日は赤。WeekdayColors）。</summary>
        private void SetWeekday(string weekday)
        {
            _dowLabel.text = weekday;
            var color = WeekdayColors.Badge(weekday);
            _dow.FillA = color;
            _dow.FillB = color;
            _dow.Redraw();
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
            _root.EnableInClassList(HiddenClass, !visible);
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static Color Rgba(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);

        private static Label MakeLabel(string text, params string[] classes)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            foreach (var name in classes)
            {
                label.AddToClassList(name);
            }

            return label;
        }

        /// <summary>背景の上にかける影の絵（縦1列。上を少し暗く、下の列のあたりをしっかり暗く）。画面いっぱいに伸ばして使う。</summary>
        private static Texture2D MakeShadeTexture()
        {
            (float at, float alpha)[] stops = { (0f, 0.35f), (0.22f, 0f), (0.38f, 0f), (0.70f, 0.78f), (1f, 0.9f) };
            const int Size = 256;
            var texture = new Texture2D(1, Size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
            for (var y = 0; y < Size; y++)
            {
                // テクスチャの y は下から。上からの位置に直す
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

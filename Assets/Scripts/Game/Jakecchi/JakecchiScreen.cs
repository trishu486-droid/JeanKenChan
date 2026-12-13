using System;
using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Text;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Jakecchi
{
    /// <summary>
    /// ジャケッチ（アーツとチャームの付け替え）の画面。案B「横長の設定画面」を、ななめに切ったカードの見た目で描く。
    ///
    /// 1画面に3つの列を並べる（見本: docs/mockups/jakecchi_pc.png、元は DevTools/Mockups/jakecchi_big/style6_slots.html）:
    ///   左   … 手のタブ（グー・チョキ・パー）と、その手のメインアーツ・サブアーツ・スペシャルアーツの枠、チャーム
    ///           枠の種類で見た目を変える：メイン＝青緑（線1本）、サブ＝青（線2本）、スペシャル＝紫〜ピンク（線3本・しま模様・光るふち）
    ///   真ん中 … 左で選んだ枠に入る、覚えたアーツの一覧（チャームなら持っているチャーム）。縦スクロール
    ///           メモリの上限を超えるものは暗くして「メモリ不足」。まだ覚えていないものは出さない
    ///   右   … 選んでいるものの詳細（手の大きな絵が主役。威力・メモリ・効果・覚え方、セットしたらメモリがいくつになるか）
    /// 操作:
    ///   左の列で ↑↓ で枠を選び、← → で手を切りかえ（Q / E でも）、Enter か Space で一覧へ。一覧で ↑↓ で選び、Enter でセット（左の列にもどる）
    ///   一覧の中では ← で左の列へ。Esc（Backspace / 右クリック）でもどる。左の列でもどると、画面をとじる
    ///   R でおまかせに戻す。マウスならクリックとホイール。左下に「もどる」「おまかせで組む」のボタン（キーの案内は出さない）
    /// ななめの形は <see cref="JkShape"/> が描く。組み合わせの扱いは <see cref="PlayerLoadout"/>。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class JakecchiScreen : MonoBehaviour
    {
        private const string HiddenClass = "is-hidden";
        private const string CursorClass = "is-cursor";
        private const string DisabledClass = "is-disabled";
        private const string SelectedClass = "is-selected";
        private const int CharmIndex = 3;

        private static readonly Hand[] Hands = { Hand.Gu, Hand.Choki, Hand.Pa };
        private static readonly string[] HandKeys = { "gu", "choki", "pa" };
        private static readonly string[] SlotIcons = { "arts_main", "arts_sub", "arts_special" };
        private static readonly WeaponSlot[] Slots = { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special };

        // ---- 色（枠の種類ごと：0 メイン、1 サブ、2 スペシャル、3 チャーム） ----
        private static readonly Color Navy = Rgba(8, 30, 36, 0.88f);
        private static readonly Color Navy2 = Rgba(12, 40, 47, 0.82f);
        private static readonly Color Cyan = Rgba(143, 245, 228);
        private static readonly Color Amber = Rgba(255, 191, 77);
        private static readonly Color Up = Rgba(255, 162, 58);
        private static readonly Color Down = Rgba(90, 169, 255);
        private static readonly Color[] BlockA = { Rgba(18, 120, 107), Rgba(31, 111, 196), Rgba(176, 75, 255), Rgba(215, 154, 44) };
        private static readonly Color[] BlockB = { Rgba(11, 82, 73), Rgba(20, 74, 138), Rgba(255, 79, 184), Rgba(154, 101, 18) };
        private static readonly Color[] CursorA = { Rgba(15, 111, 99), Rgba(22, 80, 140, 0.95f), Rgba(106, 31, 138), Rgba(122, 82, 18) };
        private static readonly Color[] CursorB = { Rgba(31, 174, 154), Rgba(28, 110, 190, 0.85f), Rgba(179, 51, 143), Rgba(184, 128, 31) };
        private static readonly Color[] PillA = { Rgba(18, 120, 107), Rgba(31, 111, 196), Rgba(176, 75, 255), Rgba(215, 154, 44) };
        private static readonly Color[] PillB = { Rgba(34, 194, 173), Rgba(58, 155, 255), Rgba(255, 79, 184), Rgba(255, 191, 77) };
        private static readonly Color[] SlotText = { Rgba(127, 216, 200), Rgba(140, 198, 255), Rgba(255, 155, 224), Rgba(255, 217, 138) };

        /// <summary>一覧の行1つ。Weapon と Charm がどちらも null なら「はずす」。</summary>
        private sealed class Row
        {
            public WeaponDef Weapon;
            public AbilityDef Charm;
            public bool IsCurrent;
            public bool Fits;

            /// <summary>セットすると入れ替わって外れる、ほかの手のスペシャルアーツ（スペシャルの一覧だけ）。</summary>
            public List<WeaponDef> Replaces;
            public JkShape Element;

            public bool IsRemove => Weapon == null && Charm == null;
        }

        private VisualElement _root;
        private Label _mode;
        private Label _message;
        private Label _memory;
        private Label _capacity;
        private Label _critical;
        private JkCells _cells;
        private VisualElement _slots;
        private VisualElement _listHeadText;
        private JkShape _listHead;
        private ScrollView _list;
        private JkScrollBar _scrollBar;
        private VisualElement _detail;
        private JkShape _autoButton;
        private readonly JkShape[] _tabs = new JkShape[3];
        private readonly Label[] _levels = new Label[3];
        private readonly VisualElement[] _tabArts = new VisualElement[3];

        /// <summary>手のタブの、スペシャルアーツが入っている印（流れ星）。</summary>
        private readonly VisualElement[] _tabSpecials = new VisualElement[3];
        private readonly JkShape[] _slotCards = new JkShape[4];

        private GameDatabase _database;
        private GameProgress _progress;
        private Action _onClosed;

        private Hand _hand;
        private int _leftCursor;
        private bool _listFocused;
        private readonly List<Row> _rows = new List<Row>();
        private int _listCursor;

        public bool IsOpen => _database != null;

        private void OnEnable()
        {
            Bind();
            if (!IsOpen)
            {
                SetVisible(_root, false);
            }
        }

        /// <summary>画面を開く。とじたら onClosed を呼ぶ。</summary>
        public void Open(GameDatabase database, GameProgress progress, Action onClosed)
        {
            Bind();
            _database = database ?? throw new ArgumentNullException(nameof(database));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _onClosed = onClosed;
            _message.text = string.Empty;
            _hand = Hand.Gu;
            _leftCursor = 0;
            _listFocused = false;
            SetVisible(_root, true);
            StartStep();
            RefreshAll(-1);
        }

        /// <summary>
        /// true なら、とじても画面を出したままにする（場面転換で今の画面を写し取るため）。
        /// そのときは写し取ったあとで <see cref="HideScreen"/> を呼ぶ。
        /// </summary>
        public bool StaysVisibleOnClose { get; set; }

        /// <summary>とじたあとも出したままの画面を隠す。</summary>
        public void HideScreen()
        {
            Bind();
            if (!IsOpen)
            {
                SetVisible(_root, false);
            }
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            GuideClosed();
            _database = null;
            _progress = null;
            if (!StaysVisibleOnClose)
            {
                SetVisible(_root, false);
            }

            var onClosed = _onClosed;
            _onClosed = null;
            onClosed?.Invoke();
        }

        /// <summary>開発ビルドの自動撮影用：キーを押したことにする（up / down / enter / right / left / esc / q / e / r / back / auto）。back と auto は左下のボタンを押したことにする。</summary>
        public void DevKey(string key)
        {
            if (!IsOpen)
            {
                return;
            }

            switch (key)
            {
                case "up":
                    MoveCursor(-1);
                    break;
                case "down":
                    MoveCursor(1);
                    break;
                case "enter":
                    Confirm();
                    break;
                case "right":
                    Right();
                    break;
                case "left":
                    Left();
                    break;
                case "esc":
                case "back":
                    Back();
                    break;
                case "q":
                    SwitchHand(-1);
                    break;
                case "e":
                    SwitchHand(1);
                    break;
                case "r":
                case "auto":
                    ResetToAuto();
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

            if (keyboard.upArrowKey.wasPressedThisFrame)
            {
                MoveCursor(-1);
            }
            else if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                MoveCursor(1);
            }
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                     keyboard.spaceKey.wasPressedThisFrame)
            {
                Confirm();
            }
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
            {
                Right();
            }
            else if (keyboard.leftArrowKey.wasPressedThisFrame)
            {
                Left();
            }
            else if (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame)
            {
                Back();
            }
            else if (keyboard.qKey.wasPressedThisFrame)
            {
                SwitchHand(-1);
            }
            else if (keyboard.eKey.wasPressedThisFrame)
            {
                SwitchHand(1);
            }
            else if (keyboard.rKey.wasPressedThisFrame)
            {
                ResetToAuto();
            }
        }

        // ---- 操作 ----

        private bool CharmSelected => _leftCursor == CharmIndex;

        private WeaponSlot Slot => Slots[Math.Min(_leftCursor, Slots.Length - 1)];

        private void MoveCursor(int delta)
        {
            if (!GuideAllowsMove)
            {
                return;
            }

            if (_listFocused)
            {
                if (_rows.Count > 0)
                {
                    SetListCursor((_listCursor + delta + _rows.Count) % _rows.Count);
                }

                return;
            }

            SelectLeft((_leftCursor + delta + _slotCards.Length) % _slotCards.Length);
        }

        private void Confirm()
        {
            if (GuideTakeDone())
            {
                return;
            }

            if (!_listFocused)
            {
                FocusList();
                return;
            }

            if (_listCursor >= 0 && _listCursor < _rows.Count)
            {
                Apply(_rows[_listCursor]);
            }
        }

        /// <summary>→：左の列なら次の手へ（グー → チョキ → パー → グー）。一覧の中では何もしない。</summary>
        private void Right()
        {
            if (!_listFocused)
            {
                SwitchHand(1);
            }
        }

        /// <summary>←：左の列なら前の手へ。一覧の中なら左の列へもどる（案内の途中はもどらない）。</summary>
        private void Left()
        {
            if (!_listFocused)
            {
                SwitchHand(-1);
            }
            else if (GuideAllowsLeaveList)
            {
                _listFocused = false;
                SePlayer.Play(SeIds.Cursor);
                RefreshAll(-1);
            }
        }

        /// <summary>
        /// もどる（「もどる」ボタン・Esc・Backspace・右クリック）：どこにカーソルがあっても、ジャケッチをとじて前の画面へ
        /// （2026-12-08・本人「元の画面固定でいい」。前は一覧の中だと左の列へもどるだけだった）。案内の途中はとじない。
        /// </summary>
        private void Back()
        {
            if (!GuideAllowsClose)
            {
                // 案内の途中はとじられない
                SePlayer.Play(SeIds.Cursor);
            }
            else
            {
                Close();
            }
        }

        private void SelectLeft(int index)
        {
            if (index != _leftCursor || _listFocused)
            {
                SePlayer.Play(SeIds.Cursor);
            }

            _leftCursor = index;
            _listFocused = false;
            RefreshAll(-1);
        }

        private void SelectHand(Hand hand)
        {
            if (!GuideAllowsHand(hand))
            {
                return;
            }

            if (hand != _hand)
            {
                SePlayer.Play(SeIds.Cursor);
            }

            _hand = hand;
            if (CharmSelected)
            {
                // チャームは手に関係ないので、手を切りかえたらメインアーツの枠にする
                _leftCursor = 0;
            }

            _listFocused = false;
            RefreshAll(-1);
        }

        private void SwitchHand(int delta)
        {
            if (Guiding)
            {
                // 案内の途中は、選んでほしい手へまっすぐ切りかえる（それ以外のときは動かない）
                if (Phase == GuidePhase.Hand)
                {
                    SelectHand(CurrentStep.Hand);
                }

                return;
            }

            var index = (HandIndex(_hand) + delta + Hands.Length) % Hands.Length;
            SelectHand(Hands[index]);
        }

        private void FocusList()
        {
            if (!_listFocused && !GuideAllowsSlot(_leftCursor))
            {
                return;
            }

            if (_rows.Count == 0)
            {
                _message.text = CharmSelected ? "まだチャームを持っていない" : "まだ覚えた" + ArtsText.SlotLabel(Slot) + "がない";
                return;
            }

            if (!_listFocused)
            {
                SePlayer.Play(SeIds.Cursor);
            }

            _listFocused = true;
            RefreshAll(-1);
            GuideCursorToTarget();
        }

        private void Apply(Row row)
        {
            if (!GuideAllowsRow(row))
            {
                return;
            }

            if (row.IsCurrent)
            {
                // もうセットしているものを選んだら、何も変えずに左の列へもどる
                _listFocused = false;
                GuideAfterApply(row);
                RefreshAll(-1);
                return;
            }

            if (!row.Fits)
            {
                _message.text = "メモリ不足";
                return;
            }

            SePlayer.Play(SeIds.ArtSet);
            List<WeaponDef> removed;
            if (CharmSelected)
            {
                removed = PlayerLoadout.SetCharm(_database, _progress, row.Charm);
                _message.text = row.Charm != null ? "チャーム「" + row.Charm.Name + "」を装備した" : "チャームをはずした";
            }
            else
            {
                removed = PlayerLoadout.SetArt(_database, _progress, _hand, Slot, row.Weapon);
                _message.text = row.Weapon != null && !row.Weapon.IsBareHand
                    ? row.Weapon.Name + " をセットした"
                    : ArtsText.SlotLabel(Slot) + "をはずした";
            }

            // スペシャルアーツは1つだけなので、ほかの手のものが外れたら書き添える
            if (removed.Count > 0)
            {
                _message.text += "　" + PlayerLoadout.RemovedSpecialsText(removed);
            }

            _listFocused = false;
            GuideAfterApply(row);
            RefreshAll(-1);
        }

        private void ResetToAuto()
        {
            if (!PlayerLoadout.IsManual(_progress) || Guiding)
            {
                return;
            }

            PlayerLoadout.ResetToAuto(_progress);
            _message.text = "おまかせにした";
            _listFocused = false;
            RefreshAll(-1);
        }

        // ---- 画面を組む ----

        private Deck Deck() => PlayerLoadout.Build(_database, _progress);

        /// <summary>左の列で選んでいる枠の種類（0 メイン、1 サブ、2 スペシャル、3 チャーム）。</summary>
        private int Kind => _leftCursor;

        /// <summary>ぜんぶ作り直す。listCursor が負なら、一覧のカーソルはセットしているものに合わせる。</summary>
        private void RefreshAll(int listCursor)
        {
            var deck = Deck();
            var manual = PlayerLoadout.IsManual(_progress);
            _mode.text = "アーツとチャームをセットする" + (manual ? string.Empty : "　いまは おまかせ");

            for (var i = 0; i < Hands.Length; i++)
            {
                var selected = Hands[i] == _hand;
                _tabs[i].EnableInClassList(SelectedClass, selected);
                _tabs[i].FillA = selected ? Rgba(15, 133, 119) : Navy;
                _tabs[i].FillB = selected ? Rgba(34, 191, 169) : Navy;
                _tabs[i].Glow = selected ? WithAlpha(Cyan, 0.35f) : Color.clear;
                _tabs[i].GlowSize = selected ? 18 : 0;
                _tabs[i].Redraw();
                _tabArts[i].style.display = selected ? DisplayStyle.Flex : DisplayStyle.None;
                _tabSpecials[i].style.display = deck.Get(Hands[i], WeaponSlot.Special) != null ? DisplayStyle.Flex : DisplayStyle.None;
                var handStats = _progress.Stats[Hands[i]];
                _levels[i].text = "Lv" + handStats.Level + " 攻撃力" + handStats.Attack;
            }

            BuildSlots(deck);
            BuildList(deck, listCursor);
            RefreshDetail();
            RefreshFocus();
            RefreshGuide();
        }

        /// <summary>左と真ん中のどちらを操作しているかで変わるもの（左のカーソルの光り方、左下のボタン）。</summary>
        private void RefreshFocus()
        {
            for (var i = 0; i < _slotCards.Length; i++)
            {
                StyleCard(_slotCards[i], i, i == _leftCursor);
            }

            // おまかせで組むのは、自分でセットしているときだけ
            var manual = _progress != null && PlayerLoadout.IsManual(_progress);
            _autoButton.EnableInClassList(DisabledClass, !manual || Guiding);
            StyleFooterButton(_autoButton, false);
        }

        private void BuildSlots(Deck deck)
        {
            _slots.Clear();
            // 枠の絵は、どの手かではなく枠の格（流れ星。ButtonIcons.uss）。空の枠はうすく出す
            for (var i = 0; i < Slots.Length; i++)
            {
                var weapon = deck.Get(_hand, Slots[i]);
                var shown = weapon ?? (Slots[i] == WeaponSlot.Main ? WeaponDef.BareHand(_hand) : null);
                _slotCards[i] = MakeSlotCard(
                    i,
                    "jk-icon--" + SlotIcons[i],
                    ArtsText.SlotLabel(Slots[i]),
                    shown != null ? shown.Name : string.Empty,
                    shown != null ? "ダメージ " + DamageOf(shown) : null,
                    weapon == null);
            }

            var charm = deck.Ability;
            _slotCards[CharmIndex] = MakeSlotCard(
                CharmIndex,
                charm != null ? "jk-icon--charm" : "jk-icon--none",
                "チャーム",
                charm != null ? charm.Name : string.Empty,
                charm != null ? "メモリ " + charm.Cost : null,
                picture: CharmPicture(charm));
        }

        /// <summary>チャームの絵（Art/UI/Charms/〈id〉.png。handoff 62）。無ければ null（今までのアイコンのまま）。</summary>
        private Texture2D CharmPicture(AbilityDef charm)
        {
            return charm != null && _art != null ? _art.CharmPicture(charm.Id) : null;
        }

        /// <summary>アイコンを、チャームの絵だけにする（今までのアイコンの金色の丸は消す）。</summary>
        private static void UsePicture(VisualElement icon, Texture2D picture)
        {
            icon.style.backgroundImage = new StyleBackground(picture);
            icon.style.backgroundColor = Color.clear;
            icon.style.borderTopWidth = 0;
            icon.style.borderBottomWidth = 0;
            icon.style.borderLeftWidth = 0;
            icon.style.borderRightWidth = 0;
        }

        private JkShape MakeSlotCard(int index, string icon, string caption, string name, string memory, bool dimIcon = false, Texture2D picture = null)
        {
            const float Block = 118f;
            var card = new JkShape { BlockWidth = Block, BlockA = BlockA[index], BlockB = BlockB[index], BlockStripes = index == 2 };
            card.AddToClassList("jk-card");
            card.AddToClassList(index == 0 ? "jk-card--main" : index == 1 ? "jk-card--sub" : index == 2 ? "jk-card--special" : "jk-card--charm");

            var height = index == 2 ? 118f : 100f;
            var shiftAtMiddle = height / 2f * card.Slant;

            // 色のブロックの真ん中にアイコン
            var iconSize = index == CharmIndex ? (picture != null ? 84f : 52f) : 62f;
            var iconElement = MakeIcon("jk-card-icon", icon);
            if (picture != null)
            {
                UsePicture(iconElement, picture);
            }

            iconElement.style.width = iconSize;
            iconElement.style.height = iconSize;
            iconElement.style.left = shiftAtMiddle + Block / 2f - iconSize / 2f;
            if (dimIcon)
            {
                iconElement.style.opacity = 0.35f;
            }

            iconElement.style.top = (height - iconSize) / 2f;
            card.Add(iconElement);

            // ブロックの右上に、枠の種類の線（メイン1本・サブ2本・スペシャル3本）
            if (index < Slots.Length)
            {
                var marks = index + 1;
                var rank = new VisualElement { pickingMode = PickingMode.Ignore };
                rank.AddToClassList("jk-rank");
                var blockRightAtMarks = Block + (height - 18f) * card.Slant;
                rank.style.left = blockRightAtMarks - 12f - (14f + (marks - 1) * 12f);
                for (var m = 0; m < marks; m++)
                {
                    var mark = new JkShape { FillA = new Color(1, 1, 1, 0.9f), FillB = new Color(1, 1, 1, 0.9f), pickingMode = PickingMode.Ignore };
                    mark.AddToClassList("jk-rank-mark");
                    if (m == 0)
                    {
                        mark.style.marginLeft = 0;
                    }

                    rank.Add(mark);
                }

                card.Add(rank);
            }

            var body = new VisualElement { pickingMode = PickingMode.Ignore };
            body.AddToClassList("jk-card-body");
            body.style.left = shiftAtMiddle + Block + 26f;
            body.style.right = 30f;
            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("jk-card-texts");
            texts.Add(MakeLabel(name, "jk-card-name", "f-head"));
            texts.Add(MakeLabel(caption, "jk-card-caption", "f-bold"));
            body.Add(texts);
            if (memory != null)
            {
                body.Add(MakeLabel(memory, "jk-card-memory", "f-bold"));
            }

            card.Add(body);

            card.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }

                // クリックした枠の一覧へ（案内の途中は、選んでほしい枠だけ）
                if (!GuideAllowsSlot(index))
                {
                    return;
                }

                _leftCursor = index;
                _listFocused = false;
                RefreshAll(-1);
                FocusList();
            });
            _slots.Add(card);
            return card;
        }

        /// <summary>枠のカードの色。選んでいる枠は、枠の色の塗りに水色のふち。一覧を操作しているあいだは光を弱める。</summary>
        private void StyleCard(JkShape card, int index, bool cursor)
        {
            if (card == null)
            {
                return;
            }

            card.EnableInClassList(CursorClass, cursor);
            if (cursor)
            {
                card.FillA = CursorA[index];
                card.FillB = CursorB[index];
                card.Border = _listFocused ? WithAlpha(Cyan, 0.6f) : Cyan;
                card.BorderWidth = 3;
                card.Glow = _listFocused ? Color.clear : WithAlpha(Cyan, 0.45f);
                card.GlowSize = _listFocused ? 0 : 30;
            }
            else if (index == 2)
            {
                card.FillA = Rgba(60, 14, 70, 0.92f);
                card.FillB = Rgba(20, 16, 44, 0.92f);
                card.Border = Rgba(255, 79, 184, 0.55f);
                card.BorderWidth = 2;
                card.Glow = Rgba(176, 75, 255, 0.35f);
                card.GlowSize = 26;
            }
            else
            {
                card.FillA = Navy;
                card.FillB = Navy;
                card.Border = Color.clear;
                card.BorderWidth = 0;
                card.Glow = Color.clear;
                card.GlowSize = 0;
            }

            card.Redraw();
        }

        private void BuildList(Deck deck, int cursor)
        {
            _list.Clear();
            _rows.Clear();
            var currentIndex = 0;
            string iconClass;

            if (CharmSelected)
            {
                iconClass = "jk-icon--charm";
                var current = deck.Ability;
                _rows.Add(new Row { IsCurrent = current == null, Fits = true });
                foreach (var charm in PlayerLoadout.OwnedCharms(_database, _progress))
                {
                    var isCurrent = current != null && current.Id == charm.Id;
                    if (isCurrent)
                    {
                        currentIndex = _rows.Count;
                    }

                    _rows.Add(new Row
                    {
                        Charm = charm,
                        IsCurrent = isCurrent,
                        Fits = isCurrent || PlayerLoadout.FitsCharm(_database, _progress, charm),
                    });
                }
            }
            else
            {
                var slot = Slot;
                iconClass = "jk-icon--" + HandKeys[HandIndex(_hand)];
                var current = deck.Get(_hand, slot);
                if (slot != WeaponSlot.Main)
                {
                    _rows.Add(new Row { IsCurrent = current == null, Fits = true });
                }
                else
                {
                    // メインアーツを付けない＝素手
                    _rows.Add(new Row { Weapon = WeaponDef.BareHand(_hand), IsCurrent = current == null, Fits = true });
                }

                foreach (var weapon in PlayerLoadout.LearnedArts(_database, _progress, _hand, slot))
                {
                    var isCurrent = current != null && current.Id == weapon.Id;
                    if (isCurrent)
                    {
                        currentIndex = _rows.Count;
                    }

                    _rows.Add(new Row
                    {
                        Weapon = weapon,
                        IsCurrent = isCurrent,
                        Fits = isCurrent || PlayerLoadout.FitsArt(_database, _progress, _hand, slot, weapon),
                        Replaces = isCurrent ? null : PlayerLoadout.SpecialsReplacedBy(_database, _progress, weapon),
                    });
                }
            }

            for (var i = 0; i < _rows.Count; i++)
            {
                _rows[i].Element = BuildRow(_rows[i], i, iconClass);
                _list.Add(_rows[i].Element);
            }

            // 「はずす」しかないときは、覚えたものがないと書く
            var learned = _rows.Count(r => r.Charm != null || (r.Weapon != null && !r.Weapon.IsBareHand));
            if (learned == 0)
            {
                _list.Add(MakeLabel(
                    CharmSelected ? "まだチャームを持っていない" : "まだ覚えた" + ArtsText.SlotLabel(Slot) + "がない",
                    "jk-empty", "f-bold"));
            }

            BuildListHead(learned);
            _listCursor = Mathf.Clamp(cursor >= 0 ? cursor : currentIndex, 0, Math.Max(0, _rows.Count - 1));
            UpdateListCursor(true);
            _list.schedule.Execute(UpdateScrollBar);
        }

        /// <summary>一覧の見出し：「グー サブアーツ　覚えたもの 5」。左の細い線は枠の色。</summary>
        private void BuildListHead(int learned)
        {
            _listHeadText.Clear();
            _listHead.Accent = PillB[Kind];
            _listHead.Redraw();
            if (CharmSelected)
            {
                var slotName = MakeLabel("チャーム", "f-bold");
                slotName.style.color = SlotText[Kind];
                _listHeadText.Add(slotName);
                _listHeadText.Add(MakeLabel("　持っているもの " + learned, "f-bold"));
                return;
            }

            var hand = MakeLabel(ArtsText.HandLabel(_hand), "f-bold");
            hand.style.color = Cyan;
            _listHeadText.Add(hand);
            var slot = MakeLabel(ArtsText.SlotLabel(Slot), "f-bold");
            slot.style.color = SlotText[Kind];
            _listHeadText.Add(slot);
            _listHeadText.Add(MakeLabel("　覚えたもの " + learned, "f-bold"));
        }

        private JkShape BuildRow(Row row, int index, string iconClass)
        {
            var element = new JkShape();
            element.AddToClassList("jk-row");
            element.EnableInClassList(DisabledClass, !row.Fits);

            var body = new VisualElement { pickingMode = PickingMode.Ignore };
            body.AddToClassList("jk-row-body");
            var rowIcon = MakeIcon("jk-row-icon", row.IsRemove ? "jk-icon--none" : iconClass);
            var rowPicture = CharmPicture(row.Charm);
            if (rowPicture != null)
            {
                UsePicture(rowIcon, rowPicture);
            }

            body.Add(rowIcon);

            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("jk-row-texts");
            string title;
            string sub;
            if (row.Weapon != null)
            {
                title = row.Weapon.Name;
                sub = "メモリ " + row.Weapon.Cost + "　威力 " + row.Weapon.Power;
            }
            else if (row.Charm != null)
            {
                title = row.Charm.Name;
                sub = "メモリ " + row.Charm.Cost;
            }
            else
            {
                title = "はずす";
                sub = CharmSelected ? "チャームを装備しない" : "この枠を空ける";
            }

            if (!row.Fits)
            {
                sub += "　メモリ不足";
            }
            else if (row.Replaces != null && row.Replaces.Count > 0)
            {
                // スペシャルアーツは1つだけ。ほかの手のものと入れ替わる
                sub += "　" + string.Join("・", row.Replaces.Select(w => ArtsText.HandLabel(w.Hand))) + "と入れ替え";
            }

            texts.Add(MakeLabel(title, "jk-row-title", "f-head"));
            var subLabel = MakeLabel(sub, "jk-row-sub", "f-bold");
            subLabel.EnableInClassList("is-short", !row.Fits);
            texts.Add(subLabel);
            body.Add(texts);

            if (row.IsCurrent)
            {
                var badge = new JkShape { FillA = Amber, FillB = Amber, pickingMode = PickingMode.Ignore };
                badge.AddToClassList("jk-badge");
                badge.Add(MakeLabel(row.IsRemove ? "空き" : CharmSelected ? "装備中" : "セット中", "f-bold"));
                body.Add(badge);
            }

            if (row.Weapon != null)
            {
                // 右にダメージ。今セットしているものより上ならオレンジの ▲、下なら青の ▼
                var damage = DamageOf(row.Weapon);
                var right = new VisualElement { pickingMode = PickingMode.Ignore };
                right.AddToClassList("jk-row-damage");
                right.Add(MakeLabel(damage.ToString(), "jk-row-damage-value", "f-head"));
                var current = CurrentDamage();
                if (!row.IsCurrent && current.HasValue && damage != current.Value)
                {
                    var diff = MakeLabel((damage > current.Value ? "▲" : "▼") + Math.Abs(damage - current.Value), "jk-row-damage-diff", "f-head");
                    diff.style.color = damage > current.Value ? Up : Down;
                    right.Add(diff);
                }

                body.Add(right);
            }

            element.Add(body);
            StyleRow(element, false);

            element.RegisterCallback<PointerEnterEvent>(_ =>
            {
                // マウスを乗せた行の詳細を右に出す（案内の途中は、一覧で選ぶところでだけ）。
                // 画面を閉じたあと（セーブが無い）に残った行へマウスが乗っても何もしない
                if (_progress == null || (Guiding && !_listFocused))
                {
                    return;
                }

                if (!_listFocused)
                {
                    _listFocused = true;
                    RefreshFocus();
                }

                SetListCursor(index, false);
            });
            element.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button != 0 || (Guiding && !_listFocused))
                {
                    return;
                }

                _listFocused = true;
                SetListCursor(index, false);
                Apply(row);
            });
            return element;
        }

        /// <summary>一覧の行の色。カーソルの行は明るい水色の地に濃い字、左に琥珀色の線。</summary>
        private static void StyleRow(JkShape element, bool cursor)
        {
            element.EnableInClassList(CursorClass, cursor);
            element.FillA = cursor ? Rgba(214, 255, 247) : Navy2;
            element.FillB = element.FillA;
            element.Glow = cursor ? WithAlpha(Cyan, 0.45f) : Color.clear;
            element.GlowSize = cursor ? 22 : 0;
            element.Accent = cursor ? Amber : Color.clear;
            element.AccentWidth = cursor ? 8 : 0;
            element.Redraw();
        }

        private void SetListCursor(int index, bool scrollTo = true)
        {
            if (index != _listCursor)
            {
                SePlayer.Play(SeIds.Cursor);
            }

            _listCursor = index;
            UpdateListCursor(scrollTo);
            RefreshDetail();
        }

        private void UpdateListCursor(bool scrollTo)
        {
            for (var i = 0; i < _rows.Count; i++)
            {
                var cursor = _listFocused && i == _listCursor;
                if (_rows[i].Element.ClassListContains(CursorClass) != cursor || i == _listCursor)
                {
                    StyleRow(_rows[i].Element, cursor);
                }
            }

            if (scrollTo && _listCursor >= 0 && _listCursor < _rows.Count)
            {
                var target = _rows[_listCursor].Element;

                // 作ったばかりの行は大きさがまだ決まっていないので、並びが決まってから動かす
                _list.schedule.Execute(() =>
                {
                    // そのあいだに一覧を作り直していたら、古い行には動かさない
                    if (target.parent != _list.contentContainer)
                    {
                        return;
                    }

                    _list.ScrollTo(target);
                    UpdateScrollBar();
                });
            }
        }

        /// <summary>一覧のスクロールの印。ぜんぶ見えているときは出さない。</summary>
        private void UpdateScrollBar()
        {
            var viewport = _list.contentViewport.layout.height;
            var content = _list.contentContainer.layout.height;
            if (float.IsNaN(viewport) || float.IsNaN(content) || content <= viewport + 1f)
            {
                _scrollBar.style.display = DisplayStyle.None;
                return;
            }

            _scrollBar.style.display = DisplayStyle.Flex;
            _scrollBar.Size = viewport / content;
            _scrollBar.Start = _list.scrollOffset.y / content;
            _scrollBar.Redraw();
        }

        /// <summary>右の列。一覧を選んでいるあいだはカーソルの行、左の列ではいま入っているもの。</summary>
        /// <summary>
        /// アーツの絵の id。weapons.json の id がアーツの絵の英語の id（arts-plan.md）にそろうまでのあいだ、
        /// 今の id から引く表（2026-12-08。handoff の「Unity 側の対応状況」の 36）。表に無ければ id のまま。
        /// </summary>
        private static readonly Dictionary<string, string> ArtsPictureIds = new Dictionary<string, string>
        {
            { "wp_gu_jab", "rapid_blow" },
        };

        /// <summary>
        /// 右の詳細の大きな絵：アーツの絵（Art/UI/Arts/art_〈id〉.png。1024×1024、透明の背景）があればそれを切り詰めずに、
        /// 無ければ今までどおり手の絵。
        /// </summary>
        private VisualElement MakeArtsHero(WeaponDef weapon, string handKey)
        {
            var id = weapon.Id != null && ArtsPictureIds.TryGetValue(weapon.Id, out var mapped) ? mapped : weapon.Id;
            var picture = _art != null ? _art.ArtsPicture(id) : null;
            if (picture == null)
            {
                return MakeIcon("jk-hero", "jk-art--" + handKey);
            }

            var hero = MakeIcon("jk-hero", "jk-hero--art");
            hero.style.backgroundImage = new StyleBackground(picture);
            return hero;
        }

        /// <summary>絵の一覧（アーツの絵を引く）。1日の進行（DayLoop）が入れる。</summary>
        public void SetArt(ArtLibrary art)
        {
            _art = art;
        }

        private void RefreshDetail()
        {
            _detail.Clear();
            var deck = Deck();
            var capacity = _progress.Stats.CostCapacity;
            var total = deck.TotalCost;
            int? after = null;

            Row row = null;
            if (_listFocused && _listCursor >= 0 && _listCursor < _rows.Count)
            {
                row = _rows[_listCursor];
            }

            WeaponDef weapon;
            AbilityDef charm;
            if (row != null)
            {
                weapon = row.Weapon;
                charm = row.Charm;
                if (!row.IsCurrent)
                {
                    // スペシャルの入れ替えやチャームを外して外れる分も引く
                    after = CharmSelected
                        ? PlayerLoadout.CostAfterCharm(_database, _progress, charm)
                        : PlayerLoadout.CostAfterArt(_database, _progress, _hand, Slot, weapon);
                }
            }
            else
            {
                weapon = CharmSelected ? null : deck.Get(_hand, Slot);
                charm = CharmSelected ? deck.Ability : null;
            }

            var handKey = HandKeys[HandIndex(_hand)];
            var pillText = CharmSelected ? "チャーム" : ArtsText.HandLabel(_hand) + "・" + ArtsText.SlotLabel(Slot);
            if (weapon == null && row == null && !CharmSelected && Slot == WeaponSlot.Main)
            {
                weapon = WeaponDef.BareHand(_hand);
            }

            if (weapon != null)
            {
                _detail.Add(MakeArtsHero(weapon, handKey));
                var name = MakeLabel(weapon.Name, "jk-dname", "f-head");
                name.EnableInClassList("jk-dname--special", Slot == WeaponSlot.Special);
                _detail.Add(name);
                _detail.Add(MakePill(pillText));
                _detail.Add(MakeStats(("威力", weapon.Power.ToString()), ("メモリ", weapon.Cost.ToString())));
                var current = CurrentDamage();
                _detail.Add(MakeDamage(row != null && !row.IsCurrent ? current : null, DamageOf(weapon)));
                if (weapon.IsBareHand)
                {
                    _detail.Add(MakeLabel("メインアーツが空いた手は素手で戦う", "jk-effect", "f-bold"));
                }
                else
                {
                    _detail.Add(MakeLabel(Kinsoku.Apply(ArtsText.ArtEffects(weapon)), "jk-effect", "f-bold"));
                    _detail.Add(MakeLabel(Kinsoku.Apply("覚え方：" + ArtsText.ArtObtain(weapon)), "jk-obtain", "f-bold"));
                }
            }
            else if (charm != null)
            {
                // チャームの絵があれば、アーツの絵と同じ大きな枠に切り詰めずに出す（handoff 62）
                var charmPicture = CharmPicture(charm);
                if (charmPicture != null)
                {
                    var hero = MakeIcon("jk-hero", "jk-hero--art");
                    hero.style.backgroundImage = new StyleBackground(charmPicture);
                    _detail.Add(hero);
                }
                else
                {
                    _detail.Add(MakeIcon("jk-hero-charm"));
                }

                _detail.Add(MakeLabel(charm.Name, "jk-dname", "f-head"));
                _detail.Add(MakePill(pillText));
                _detail.Add(MakeStats(("メモリ", charm.Cost.ToString())));
                _detail.Add(MakeLabel(Kinsoku.Apply(charm.Description), "jk-effect", "f-bold"));
                _detail.Add(MakeLabel(Kinsoku.Apply("手に入れ方：" + ArtsText.CharmObtain(charm)), "jk-obtain", "f-bold"));
            }
            else
            {
                _detail.Add(MakeIcon("jk-hero-none"));
                _detail.Add(MakeLabel(row != null ? "はずす" : CharmSelected ? "チャーム" : ArtsText.SlotLabel(Slot), "jk-dname", "f-head"));
                _detail.Add(MakePill(pillText));
                _detail.Add(MakeLabel(
                    row != null ? (CharmSelected ? "チャームを装備しない" : "この枠を空けて、メモリを空ける") : "まだ何も入っていない",
                    "jk-effect", "f-bold"));
            }

            if (row != null && row.Replaces != null && row.Replaces.Count > 0)
            {
                var names = string.Join("・", row.Replaces.Select(w => ArtsText.HandLabel(w.Hand) + "の「" + w.Name + "」"));
                _detail.Add(MakeLabel("スペシャルアーツは1つだけ。セットすると、" + names + "と入れ替わる", "jk-swap", "f-bold"));
            }

            if (row != null && after.HasValue)
            {
                var afterLabel = MakeLabel(
                    (CharmSelected && row.Charm != null ? "装備すると" : row.IsRemove ? "はずすと" : "セットすると")
                    + " メモリ " + total + " → " + after.Value + " / " + capacity,
                    "jk-after", "f-bold");
                afterLabel.EnableInClassList("is-over", after.Value > capacity);
                if (row.Replaces != null && row.Replaces.Count > 0)
                {
                    afterLabel.style.marginTop = 0; // 入れ替えの一言のすぐ下に
                }

                _detail.Add(afterLabel);
            }
            else
            {
                _detail.Add(MakeSpacer());
            }

            if (row != null)
            {
                var text = row.IsCurrent ? (row.IsRemove ? "空いている" : CharmSelected ? "装備中" : "セット中")
                    : !row.Fits ? "メモリ不足"
                    : row.IsRemove ? "はずす"
                    : CharmSelected ? "装備する" : "セットする";
                var target = row;
                _detail.Add(MakeSetButton(text, !row.IsCurrent && row.Fits, () =>
                {
                    if (!target.IsCurrent)
                    {
                        Apply(target);
                    }
                }));
            }
            else
            {
                _detail.Add(MakeSetButton(CharmSelected ? "チャームを選ぶ" : "アーツを選ぶ", true, FocusList));
            }

            UpdateMemory(total, after, capacity);
            UpdateCritical(deck, row);
        }

        /// <summary>このアーツで勝ったときのダメージ（威力 ＋ 手の攻撃力）。</summary>
        private int DamageOf(WeaponDef weapon)
        {
            return DamageCalculator.BaseDamage(weapon, _progress.Stats[weapon.Hand], 0);
        }

        /// <summary>今この枠に入っているもののダメージ。メインが空なら素手。サブ・スペシャルが空なら null（比べない）。</summary>
        private int? CurrentDamage()
        {
            if (CharmSelected)
            {
                return null;
            }

            var current = Deck().Get(_hand, Slot) ?? (Slot == WeaponSlot.Main ? WeaponDef.BareHand(_hand) : null);
            return current != null ? DamageOf(current) : (int?)null;
        }

        /// <summary>詳細のダメージの欄。before があれば「25 → 31」と比べて、上がるならオレンジ、下がるなら青。</summary>
        private VisualElement MakeDamage(int? before, int damage)
        {
            var box = new JkShape { FillA = Rgba(6, 22, 26, 0.75f), FillB = Rgba(6, 22, 26, 0.75f), pickingMode = PickingMode.Ignore };
            box.AddToClassList("jk-damage");
            var inner = new VisualElement { pickingMode = PickingMode.Ignore };
            inner.AddToClassList("jk-damage-in");
            inner.Add(MakeLabel("ダメージ", "jk-stat-caption", "f-bold"));
            var values = new VisualElement { pickingMode = PickingMode.Ignore };
            values.AddToClassList("jk-damage-values");
            if (before.HasValue && before.Value != damage)
            {
                values.Add(MakeLabel(before.Value.ToString(), "jk-stat-value", "f-head"));
                values.Add(MakeLabel("→", "jk-damage-arrow", "f-head"));
                var after = MakeLabel(damage.ToString(), "jk-stat-value", "f-head");
                after.style.color = damage > before.Value ? Up : Down;
                values.Add(after);
            }
            else
            {
                values.Add(MakeLabel(damage.ToString(), "jk-stat-value", "f-head"));
            }

            inner.Add(values);
            box.Add(inner);
            return box;
        }

        /// <summary>メモリの横の会心率。会心が上がるチャームを選んでいるときは「20% → 30%」と比べる。</summary>
        private void UpdateCritical(Deck deck, Row row)
        {
            if (_critical == null)
            {
                return;
            }

            var now = CriticalWith(deck.Ability);
            var text = "会心 " + now + "%";
            _critical.style.color = StyleKeyword.Null;
            if (CharmSelected && row != null && !row.IsCurrent)
            {
                var next = CriticalWith(row.Charm);
                if (next != now)
                {
                    text += " → " + next + "%";
                    _critical.style.color = next > now ? Up : Down;
                }
            }

            _critical.text = text;
        }

        private int CriticalWith(AbilityDef charm)
        {
            var rate = DamageCalculator.CriticalRate(_progress.Stats);
            if (charm != null && charm.Trigger == AbilityTrigger.CriticalUp)
            {
                rate = Math.Min(100, rate + charm.Amount);
            }

            return rate;
        }

        private void UpdateMemory(int total, int? after, int capacity)
        {
            _memory.text = total.ToString();
            _memory.EnableInClassList("is-over", total > capacity);
            _capacity.text = " / " + capacity;

            // マス目：今のメモリ。セットしたら空く分は琥珀色、増える分は赤
            _cells.Count = Math.Max(1, capacity);
            _cells.Used = total;
            _cells.After = after ?? -1;
            _cells.style.width = Mathf.Min(520f, _cells.Count * 11f + 3f);
            _cells.Redraw();
        }

        private VisualElement MakePill(string text)
        {
            var pill = new JkShape { FillA = PillA[Kind], FillB = PillB[Kind], pickingMode = PickingMode.Ignore };
            pill.AddToClassList("jk-pill");
            pill.Add(MakeLabel(text, "f-bold"));
            return pill;
        }

        private VisualElement MakeSetButton(string text, bool enabled, Action onClick)
        {
            var button = new JkShape
            {
                VerticalFill = true,
                FillA = enabled ? Rgba(255, 215, 122) : Rgba(60, 80, 84, 0.85f),
                FillB = enabled ? Rgba(255, 174, 53) : Rgba(40, 58, 62, 0.85f),
                Glow = enabled ? WithAlpha(Amber, 0.5f) : Color.clear,
                GlowSize = enabled ? 30 : 0,
            };
            button.AddToClassList("jk-set");
            button.EnableInClassList(DisabledClass, !enabled);
            button.Add(MakeLabel(text, "f-head"));
            button.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    onClick();
                }
            });
            return button;
        }

        private VisualElement MakeStats(params (string caption, string value)[] stats)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("jk-stats");
            foreach (var (caption, value) in stats)
            {
                var box = new JkShape { FillA = Rgba(6, 22, 26, 0.75f), FillB = Rgba(6, 22, 26, 0.75f), pickingMode = PickingMode.Ignore };
                box.AddToClassList("jk-stat");
                var inner = new VisualElement { pickingMode = PickingMode.Ignore };
                inner.AddToClassList("jk-stat-in");
                inner.Add(MakeLabel(caption, "jk-stat-caption", "f-bold"));
                inner.Add(MakeLabel(value, "jk-stat-value", "f-head"));
                box.Add(inner);
                row.Add(box);
            }

            return row;
        }

        /// <summary>左下のボタン（もどる・おまかせで組む）。キーの案内ではなく、クリックで押すボタン。</summary>
        private JkShape MakeFooterButton(string text, string className, Action onClick)
        {
            var button = new JkShape { BorderWidth = 3 };
            button.AddToClassList("jk-footbtn");
            button.AddToClassList(className);
            button.Add(MakeLabel(text, "f-head"));
            button.RegisterCallback<PointerEnterEvent>(_ => StyleFooterButton(button, true));
            button.RegisterCallback<PointerLeaveEvent>(_ => StyleFooterButton(button, false));
            button.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button == 0 && IsOpen && !button.ClassListContains(DisabledClass))
                {
                    onClick();
                }
            });
            StyleFooterButton(button, false);
            return button;
        }

        /// <summary>左下のボタンの色。マウスを乗せると、選んでいる手のタブと同じ青緑になる。押せないときは暗く。</summary>
        private static void StyleFooterButton(JkShape button, bool hover)
        {
            var disabled = button.ClassListContains(DisabledClass);
            button.FillA = disabled ? Rgba(40, 58, 62, 0.7f) : hover ? Rgba(15, 133, 119) : Navy;
            button.FillB = disabled ? Rgba(40, 58, 62, 0.7f) : hover ? Rgba(34, 191, 169) : Navy2;
            button.Border = disabled ? Rgba(90, 110, 112, 0.5f) : WithAlpha(Cyan, hover ? 1f : 0.65f);
            button.Glow = !disabled && hover ? WithAlpha(Cyan, 0.35f) : Color.clear;
            button.GlowSize = !disabled && hover ? 18 : 0;
            button.Redraw();
        }

        private static VisualElement MakeSpacer()
        {
            var spacer = new VisualElement { pickingMode = PickingMode.Ignore };
            spacer.AddToClassList("jk-spacer");
            return spacer;
        }

        private static VisualElement MakeIcon(params string[] classes)
        {
            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            foreach (var name in classes)
            {
                icon.AddToClassList(name);
            }

            return icon;
        }

        private void Bind()
        {
            if (_root != null)
            {
                return;
            }

            var root = GetComponent<UIDocument>().rootVisualElement;
            _root = root.Q<VisualElement>("jakecchi");
            _mode = root.Q<Label>("mode");
            _message = root.Q<Label>("message");
            _memory = root.Q<Label>("memory");
            _capacity = root.Q<Label>("capacity");
            _critical = root.Q<Label>("critical");
            _slots = root.Q<VisualElement>("slots");
            _list = root.Q<ScrollView>("list");
            _detail = root.Q<VisualElement>("detail");

            // 左下のボタン
            var buttons = root.Q<VisualElement>("buttons");
            var backButton = MakeFooterButton("もどる", "jk-footbtn--back", Back);
            _autoButton = MakeFooterButton("おまかせで組む", "jk-footbtn--auto", ResetToAuto);
            _backButton = backButton;
            buttons.Add(backButton);
            buttons.Add(_autoButton);

            // 背景（いちばん下）
            var backdrop = new JkBackdrop();
            backdrop.style.position = Position.Absolute;
            backdrop.style.left = 0;
            backdrop.style.top = 0;
            backdrop.style.right = 0;
            backdrop.style.bottom = 0;
            _root.Insert(0, backdrop);

            // メモリのマス目
            _cells = new JkCells { pickingMode = PickingMode.Ignore };
            _cells.style.position = Position.Absolute;
            _cells.style.right = 0;
            _cells.style.top = 0;
            _cells.style.height = 22;
            root.Q<VisualElement>("cells-holder").Add(_cells);

            // 手のタブ
            var tabs = root.Q<VisualElement>("tabs");
            for (var i = 0; i < Hands.Length; i++)
            {
                var hand = Hands[i];
                var tab = new JkShape { FillA = Navy, FillB = Navy };
                tab.AddToClassList("jk-tab");
                _tabArts[i] = MakeIcon("jk-tab-art", "jk-art--" + HandKeys[i]);
                tab.Add(_tabArts[i]);
                tab.Add(MakeIcon("jk-tab-icon", "jk-icon--" + HandKeys[i]));
                var texts = new VisualElement { pickingMode = PickingMode.Ignore };
                // 名前のすぐ右に、スペシャルアーツが入っている印
                var nameRow = new VisualElement { pickingMode = PickingMode.Ignore };
                nameRow.AddToClassList("jk-tab-name-row");
                nameRow.Add(MakeLabel(ArtsText.HandLabel(hand), "jk-tab-name", "f-bold"));
                _tabSpecials[i] = MakeIcon("jk-tab-special", "jk-icon--" + SlotIcons[2]);
                nameRow.Add(_tabSpecials[i]);
                texts.Add(nameRow);
                _levels[i] = MakeLabel(string.Empty, "jk-tab-lv", "f-bold");
                texts.Add(_levels[i]);
                tab.Add(texts);
                tab.RegisterCallback<ClickEvent>(evt =>
                {
                    if (evt.button == 0 && IsOpen)
                    {
                        SelectHand(hand);
                    }
                });
                _tabs[i] = tab;
                tabs.Add(tab);
            }

            // 一覧の見出し
            _listHead = new JkShape { FillA = Rgba(6, 22, 26, 0.7f), FillB = Rgba(6, 22, 26, 0.7f), AccentWidth = 8, pickingMode = PickingMode.Ignore };
            _listHeadText = new VisualElement { pickingMode = PickingMode.Ignore };
            _listHeadText.AddToClassList("jk-listhead-text");
            _listHead.Add(_listHeadText);
            root.Q<VisualElement>("listhead-holder").Add(_listHead);

            // 一覧（光が切れないように、中に少しすき間をあける）
            _list.contentContainer.style.paddingLeft = 14;
            _list.contentContainer.style.paddingTop = 10;
            _list.contentContainer.style.paddingBottom = 24;
            _list.verticalScroller.valueChanged += _ => UpdateScrollBar();
            _list.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => UpdateScrollBar());

            _scrollBar = new JkScrollBar();
            _scrollBar.style.position = Position.Absolute;
            _scrollBar.style.left = 0;
            _scrollBar.style.top = 0;
            _scrollBar.style.right = 0;
            _scrollBar.style.bottom = 0;
            root.Q<VisualElement>("scroll-holder").Add(_scrollBar);

            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 1 && IsOpen)
                {
                    Back();
                }
            });
        }

        private static int HandIndex(Hand hand) => Array.IndexOf(Hands, hand);

        private static Color Rgba(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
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

        private static void SetVisible(VisualElement element, bool visible)
        {
            element.EnableInClassList(HiddenClass, !visible);
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}

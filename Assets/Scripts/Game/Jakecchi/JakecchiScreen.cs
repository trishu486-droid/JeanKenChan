using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Jakecchi
{
    /// <summary>
    /// ジャケッチ（アーツとチャームの付け替え）の画面。見た目は仮。
    ///
    /// 流れ（docs/decisions.md の「ジャケッチでアーツをセットする流れ」）:
    ///   1. 手を選ぶ（液晶の行か、下の赤・黄・青の玉）。チャームもここから
    ///   2. その手のメインアーツ・サブアーツ・スペシャルアーツが出る → 枠を選ぶ
    ///   3. 覚えたアーツの一覧（縦スクロール）。選ぶとセットされる。行の右に「詳細」
    ///      メモリの上限を超えるものは暗くして「メモリ不足」。まだ覚えていないものは出さない
    ///   4. 詳細：威力・メモリ・効果・覚え方。ここからも「セットする」
    /// 操作: クリック・ホイール。キーは ↑↓ で選ぶ、Enter でセット、→ で詳細、Esc（← / 右クリック）でもどる。
    /// 組み合わせの扱いは <see cref="PlayerLoadout"/>。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class JakecchiScreen : MonoBehaviour
    {
        private const string HiddenClass = "is-hidden";
        private const string CursorClass = "is-cursor";
        private const string DisabledClass = "is-disabled";
        private const string SelectedClass = "is-selected";

        private static readonly Hand[] Hands = { Hand.Gu, Hand.Choki, Hand.Pa };
        private static readonly string[] HandKeys = { "gu", "choki", "pa" };
        private static readonly WeaponSlot[] Slots = { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special };

        private enum Page
        {
            Home,
            Slots,
            Arts,
            Charms,
            Detail,
        }

        /// <summary>行1つ。選ぶ（クリック・Enter）と Activate、→ か「詳細」で Detail。</summary>
        private sealed class Row
        {
            public string Icon;
            public string Caption;
            public string Title;
            public string Note;
            public string Badge;
            public string Right;
            public bool Disabled;
            public Action Activate;
            public Action Detail;
            public VisualElement Element;
        }

        private VisualElement _root;
        private Label _back;
        private Label _title;
        private Label _pill;
        private VisualElement _body;
        private Label _message;
        private Label _memory;
        private readonly VisualElement[] _gems = new VisualElement[3];

        private GameDatabase _database;
        private GameProgress _progress;
        private Action _onClosed;

        private Page _page;
        private Hand _hand;
        private WeaponSlot _slot;
        private readonly List<Row> _rows = new List<Row>();
        private ScrollView _scroll;
        private int _cursor;

        // 詳細を開く前の一覧（もどる先）と、そこでのカーソル
        private Page _listPage;
        private int _listCursor;
        private Action _detailSet;
        private bool _detailCanSet;
        private VisualElement _setButton;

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
            SetVisible(_root, true);
            ShowHome(0);
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            _database = null;
            _progress = null;
            SetVisible(_root, false);
            var onClosed = _onClosed;
            _onClosed = null;
            onClosed?.Invoke();
        }

        /// <summary>開発ビルドの自動撮影用：キーを押したことにする（up / down / enter / right / esc）。</summary>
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
                    OpenDetailAtCursor();
                    break;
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
                OpenDetailAtCursor();
            }
            else if (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame ||
                     keyboard.leftArrowKey.wasPressedThisFrame)
            {
                Back();
            }
        }

        // ---- ページ ----

        private void ShowHome(int cursor)
        {
            _page = Page.Home;
            SetHeader(false, "ジャケッチ", null, null);
            var deck = Deck();
            var rows = new List<Row>();
            for (var i = 0; i < Hands.Length; i++)
            {
                var hand = Hands[i];
                var main = deck.Get(hand, WeaponSlot.Main);
                rows.Add(new Row
                {
                    Icon = "jk-icon--" + HandKeys[i],
                    Caption = "メイン " + (main != null ? main.Name : "（なし）"),
                    Title = ArtsText.HandLabel(hand),
                    Right = "Lv" + _progress.Stats[hand].Level,
                    Activate = () => ShowSlots(hand, 0),
                });
            }

            rows.Add(new Row
            {
                Icon = "jk-icon--charm",
                Caption = "チャーム",
                Title = deck.Ability != null ? deck.Ability.Name : "（なし）",
                Activate = () => ShowCharms(),
            });

            if (PlayerLoadout.IsManual(_progress))
            {
                rows.Add(new Row
                {
                    Icon = "jk-icon--none",
                    Caption = "選んだ組み合わせを消して、入る中でいちばん強いものにする",
                    Title = "おまかせに戻す",
                    Activate = () =>
                    {
                        PlayerLoadout.ResetToAuto(_progress);
                        _message.text = "おまかせに戻した";
                        ShowHome(_cursor);
                    },
                });
            }

            rows.Add(new Row { Icon = "jk-icon--none", Caption = PlayerLoadout.IsManual(_progress) ? string.Empty : "いまは おまかせ", Title = "とじる", Activate = Close });
            Fill(rows, true, cursor);
        }

        private void ShowSlots(Hand hand, int cursor)
        {
            _page = Page.Slots;
            _hand = hand;
            SetHeader(true, null, ArtsText.HandLabel(hand), "jk-pill--" + HandKeys[HandIndex(hand)]);
            var deck = Deck();
            var rows = new List<Row>();
            foreach (var slot in Slots)
            {
                var weapon = deck.Get(hand, slot);
                rows.Add(new Row
                {
                    Icon = weapon != null ? "jk-icon--" + HandKeys[HandIndex(hand)] : "jk-icon--none",
                    Caption = ArtsText.SlotLabel(slot),
                    Title = weapon != null ? weapon.Name : "（なし）",
                    Badge = null,
                    Right = (weapon != null ? "メモリ" + weapon.Cost + "　" : string.Empty) + "›",
                    Activate = () => ShowArts(slot, -1),
                });
            }

            Fill(rows, false, cursor);
        }

        private void ShowArts(WeaponSlot slot, int cursor)
        {
            _page = Page.Arts;
            _slot = slot;
            var handKey = HandKeys[HandIndex(_hand)];
            SetHeader(true, null, ArtsText.SlotLabel(slot), "jk-pill--" + handKey);
            _back.text = "◀ " + ArtsText.HandLabel(_hand);

            var current = Deck().Get(_hand, slot);
            var rows = new List<Row>();
            var currentIndex = 0;
            if (slot != WeaponSlot.Main)
            {
                rows.Add(new Row
                {
                    Icon = "jk-icon--none",
                    Title = "（はずす）",
                    Caption = "この枠を空ける",
                    Badge = current == null ? "空き" : null,
                    Activate = () => SetArt(null),
                });
            }

            var arts = PlayerLoadout.LearnedArts(_database, _progress, _hand, slot);
            foreach (var weapon in arts)
            {
                var isCurrent = current != null && current.Id == weapon.Id;
                if (isCurrent)
                {
                    currentIndex = rows.Count;
                }

                var fits = isCurrent || PlayerLoadout.FitsArt(_database, _progress, _hand, slot, weapon);
                rows.Add(new Row
                {
                    Icon = "jk-icon--" + handKey,
                    Title = weapon.Name,
                    Caption = "メモリ" + weapon.Cost + "　威力 " + weapon.Power,
                    Note = fits ? null : "メモリ不足",
                    Badge = isCurrent ? "セット中" : null,
                    Disabled = !fits,
                    Activate = () => SetArt(weapon),
                    Detail = () => ShowArtDetail(weapon),
                });
            }

            Fill(rows, true, cursor >= 0 ? cursor : currentIndex);
            if (arts.Count == 0)
            {
                _scroll.Add(MakeLabel("まだ覚えた" + ArtsText.SlotLabel(slot) + "がない", "jk-empty"));
            }
        }

        private void ShowCharms(int cursor = -1)
        {
            _page = Page.Charms;
            SetHeader(true, null, "チャーム", "jk-pill--charm");
            var current = Deck().Ability;
            var rows = new List<Row>
            {
                new Row
                {
                    Icon = "jk-icon--none",
                    Title = "（はずす）",
                    Caption = "チャームを付けない",
                    Badge = current == null ? "空き" : null,
                    Activate = () => SetCharm(null),
                },
            };
            var currentIndex = 0;
            var charms = PlayerLoadout.OwnedCharms(_database, _progress);
            foreach (var charm in charms)
            {
                var isCurrent = current != null && current.Id == charm.Id;
                if (isCurrent)
                {
                    currentIndex = rows.Count;
                }

                var fits = isCurrent || PlayerLoadout.FitsCharm(_database, _progress, charm);
                rows.Add(new Row
                {
                    Icon = "jk-icon--charm",
                    Title = charm.Name,
                    Caption = "メモリ" + charm.Cost,
                    Note = fits ? null : "メモリ不足",
                    Badge = isCurrent ? "付けている" : null,
                    Disabled = !fits,
                    Activate = () => SetCharm(charm),
                    Detail = () => ShowCharmDetail(charm),
                });
            }

            Fill(rows, true, cursor >= 0 ? cursor : currentIndex);
            if (charms.Count == 0)
            {
                _scroll.Add(MakeLabel("まだチャームを持っていない", "jk-empty"));
            }
        }

        private void ShowArtDetail(WeaponDef weapon)
        {
            var current = Deck().Get(_hand, _slot);
            var isCurrent = current != null && current.Id == weapon.Id;
            var fits = isCurrent || PlayerLoadout.FitsArt(_database, _progress, _hand, _slot, weapon);
            OpenDetail(
                "jk-icon--" + HandKeys[HandIndex(_hand)],
                weapon.Name,
                ArtsText.HandLabel(_hand) + "・" + ArtsText.SlotLabel(_slot),
                "jk-pill--" + HandKeys[HandIndex(_hand)],
                new[] { ("威力", weapon.Power.ToString()), ("メモリ", weapon.Cost.ToString()) },
                ArtsText.ArtEffects(weapon),
                "覚え方：" + ArtsText.ArtObtain(weapon),
                isCurrent ? "セット中" : fits ? "セットする" : "メモリ不足",
                !isCurrent && fits,
                () => SetArt(weapon));
        }

        private void ShowCharmDetail(AbilityDef charm)
        {
            var current = Deck().Ability;
            var isCurrent = current != null && current.Id == charm.Id;
            var fits = isCurrent || PlayerLoadout.FitsCharm(_database, _progress, charm);
            OpenDetail(
                "jk-icon--charm",
                charm.Name,
                "チャーム",
                "jk-pill--charm",
                new[] { ("メモリ", charm.Cost.ToString()) },
                charm.Description,
                "手に入れ方：" + ArtsText.CharmObtain(charm),
                isCurrent ? "付けている" : fits ? "付ける" : "メモリ不足",
                !isCurrent && fits,
                () => SetCharm(charm));
        }

        private void OpenDetail(
            string icon,
            string name,
            string pill,
            string pillClass,
            (string caption, string value)[] stats,
            string effect,
            string obtain,
            string buttonText,
            bool canSet,
            Action set)
        {
            _listPage = _page;
            _listCursor = _cursor;
            _page = Page.Detail;
            _detailSet = set;
            _detailCanSet = canSet;
            SetHeader(true, null, pill, pillClass);
            _back.text = "◀ 一覧";
            ClearBody();

            var detail = new VisualElement();
            detail.AddToClassList("jk-detail");
            var iconElement = new VisualElement { pickingMode = PickingMode.Ignore };
            iconElement.AddToClassList("jk-detail-icon");
            iconElement.AddToClassList(icon);
            detail.Add(iconElement);
            detail.Add(MakeLabel(name, "jk-detail-name", "f-head"));

            var statRow = new VisualElement();
            statRow.AddToClassList("jk-detail-stats");
            foreach (var (caption, value) in stats)
            {
                var box = new VisualElement();
                box.AddToClassList("jk-stat");
                box.Add(MakeLabel(caption, "jk-stat-caption", "f-bold"));
                box.Add(MakeLabel(value, "jk-stat-value", "f-head"));
                statRow.Add(box);
            }

            detail.Add(statRow);
            detail.Add(MakeLabel(effect, "jk-detail-effect", "f-bold"));
            detail.Add(MakeLabel(obtain, "jk-detail-obtain"));

            _setButton = MakeLabel(buttonText, "jk-set-button", "f-head");
            _setButton.pickingMode = PickingMode.Position;
            _setButton.AddToClassList(CursorClass);
            _setButton.EnableInClassList(DisabledClass, !canSet);
            _setButton.RegisterCallback<ClickEvent>(_ => Confirm());
            detail.Add(_setButton);
            _body.Add(detail);
        }

        // ---- 付け替え ----

        private void SetArt(WeaponDef weapon)
        {
            if (weapon != null && !PlayerLoadout.FitsArt(_database, _progress, _hand, _slot, weapon))
            {
                _message.text = "メモリ不足";
                return;
            }

            PlayerLoadout.SetArt(_database, _progress, _hand, _slot, weapon);
            _message.text = weapon != null ? weapon.Name + " をセットした" : ArtsText.SlotLabel(_slot) + "をはずした";
            ShowSlots(_hand, Array.IndexOf(Slots, _slot));
        }

        private void SetCharm(AbilityDef charm)
        {
            if (charm != null && !PlayerLoadout.FitsCharm(_database, _progress, charm))
            {
                _message.text = "メモリ不足";
                return;
            }

            PlayerLoadout.SetCharm(_database, _progress, charm);
            _message.text = charm != null ? "チャーム「" + charm.Name + "」を付けた" : "チャームをはずした";
            ShowHome(3);
        }

        // ---- 操作 ----

        private void MoveCursor(int delta)
        {
            if (_page == Page.Detail || _rows.Count == 0)
            {
                return;
            }

            SetCursor((_cursor + delta + _rows.Count) % _rows.Count);
        }

        private void Confirm()
        {
            if (_page == Page.Detail)
            {
                if (_detailCanSet)
                {
                    _detailSet?.Invoke();
                }

                return;
            }

            if (_cursor < 0 || _cursor >= _rows.Count)
            {
                return;
            }

            var row = _rows[_cursor];
            if (row.Disabled)
            {
                _message.text = "メモリ不足";
                return;
            }

            row.Activate?.Invoke();
        }

        private void OpenDetailAtCursor()
        {
            if (_page == Page.Detail || _cursor < 0 || _cursor >= _rows.Count)
            {
                return;
            }

            var row = _rows[_cursor];
            if (row.Detail != null)
            {
                row.Detail();
            }
            else if (_page == Page.Home || _page == Page.Slots)
            {
                // 手や枠の行では、→ は「次へ」と同じ
                row.Activate?.Invoke();
            }
        }

        private void Back()
        {
            switch (_page)
            {
                case Page.Home:
                    Close();
                    break;
                case Page.Slots:
                    ShowHome(HandIndex(_hand));
                    break;
                case Page.Arts:
                    ShowSlots(_hand, Array.IndexOf(Slots, _slot));
                    break;
                case Page.Charms:
                    ShowHome(3);
                    break;
                case Page.Detail:
                    if (_listPage == Page.Charms)
                    {
                        ShowCharms(_listCursor);
                    }
                    else
                    {
                        ShowArts(_slot, _listCursor);
                    }

                    break;
            }
        }

        // ---- 画面を組む ----

        private Deck Deck() => PlayerLoadout.Build(_database, _progress);

        private void SetHeader(bool showBack, string title, string pill, string pillClass)
        {
            SetVisible(_back, showBack);
            _back.text = "◀ もどる";
            _title.text = title ?? string.Empty;
            SetVisible(_pill, pill != null);
            _pill.text = pill ?? string.Empty;
            foreach (var name in new[] { "jk-pill--gu", "jk-pill--choki", "jk-pill--pa", "jk-pill--charm" })
            {
                _pill.EnableInClassList(name, name == pillClass);
            }

            for (var i = 0; i < _gems.Length; i++)
            {
                _gems[i].EnableInClassList(SelectedClass, _page != Page.Home && _page != Page.Charms &&
                                                          !(_page == Page.Detail && _listPage == Page.Charms) && Hands[i] == _hand);
            }

            UpdateMemory();
        }

        private void UpdateMemory()
        {
            var deck = Deck();
            var capacity = _progress.Stats.CostCapacity;
            _memory.text = "メモリ " + deck.TotalCost + " / " + capacity;
            _memory.EnableInClassList("is-over", deck.TotalCost > capacity);
        }

        private void ClearBody()
        {
            _body.Clear();
            _rows.Clear();
            _scroll = null;
            _setButton = null;
        }

        private void Fill(List<Row> rows, bool scroll, int cursor)
        {
            ClearBody();
            VisualElement container = _body;
            if (scroll)
            {
                _scroll = new ScrollView(ScrollViewMode.Vertical);
                _scroll.AddToClassList("jk-scroll");
                _scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
                _body.Add(_scroll);
                container = _scroll;
            }

            foreach (var row in rows)
            {
                var index = _rows.Count;
                _rows.Add(row);
                row.Element = BuildRow(row, index);
                container.Add(row.Element);
            }

            SetCursor(Mathf.Clamp(cursor, 0, Math.Max(0, rows.Count - 1)));
        }

        private VisualElement BuildRow(Row row, int index)
        {
            var element = new VisualElement();
            element.AddToClassList("jk-row");
            element.EnableInClassList(DisabledClass, row.Disabled);

            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("jk-row-icon");
            if (row.Icon != null)
            {
                icon.AddToClassList(row.Icon);
            }

            element.Add(icon);

            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("jk-row-texts");
            if (!string.IsNullOrEmpty(row.Caption))
            {
                texts.Add(MakeLabel(row.Caption, "jk-row-caption", "f-bold"));
            }

            texts.Add(MakeLabel(row.Title, "jk-row-title", "f-head"));
            element.Add(texts);

            if (!string.IsNullOrEmpty(row.Note))
            {
                element.Add(MakeLabel(row.Note, "jk-row-note", "f-bold"));
            }

            if (!string.IsNullOrEmpty(row.Badge))
            {
                element.Add(MakeLabel(row.Badge, "jk-badge", "f-bold"));
            }

            if (!string.IsNullOrEmpty(row.Right))
            {
                element.Add(MakeLabel(row.Right, "jk-row-right", "f-head"));
            }

            if (row.Detail != null)
            {
                var detail = MakeLabel("詳細", "jk-detail-button", "f-bold");
                detail.pickingMode = PickingMode.Position;
                detail.RegisterCallback<ClickEvent>(evt =>
                {
                    evt.StopPropagation();
                    SetCursor(index);
                    row.Detail();
                });
                element.Add(detail);
            }

            element.RegisterCallback<PointerEnterEvent>(_ => SetCursor(index, false));
            element.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.button != 0)
                {
                    return;
                }

                SetCursor(index, false);
                Confirm();
            });
            return element;
        }

        private void SetCursor(int index, bool scrollTo = true)
        {
            if (_rows.Count == 0)
            {
                _cursor = 0;
                return;
            }

            _cursor = index;
            for (var i = 0; i < _rows.Count; i++)
            {
                _rows[i].Element.EnableInClassList(CursorClass, i == _cursor);
            }

            if (scrollTo && _scroll != null)
            {
                var target = _rows[_cursor].Element;

                // 作ったばかりの行は大きさがまだ決まっていないので、並びが決まってから動かす
                _scroll.schedule.Execute(() => _scroll.ScrollTo(target));
            }
        }

        private void Bind()
        {
            if (_root != null)
            {
                return;
            }

            var document = GetComponent<UIDocument>();
            var root = document.rootVisualElement;
            _root = root.Q<VisualElement>("jakecchi");
            _back = root.Q<Label>("back");
            _title = root.Q<Label>("title");
            _pill = root.Q<Label>("pill");
            _body = root.Q<VisualElement>("body");
            _message = root.Q<Label>("message");
            _memory = root.Q<Label>("memory");
            _back.RegisterCallback<ClickEvent>(_ => Back());
            for (var i = 0; i < Hands.Length; i++)
            {
                var hand = Hands[i];
                _gems[i] = root.Q<VisualElement>("gem-" + HandKeys[i]);
                _gems[i].RegisterCallback<ClickEvent>(_ =>
                {
                    if (IsOpen)
                    {
                        ShowSlots(hand, 0);
                    }
                });
            }

            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 1 && IsOpen)
                {
                    Back();
                }
            });
        }

        private static int HandIndex(Hand hand) => Array.IndexOf(Hands, hand);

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

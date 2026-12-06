using System;
using System.Collections.Generic;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Daily
{
    /// <summary>
    /// 2か月分のカレンダーとメモ（日常の画面の左上の日付を押すと出る。2026-12-07）。
    ///   左 … 月ごとのカレンダー（月曜はじまり。土は青・日は赤）。今日は赤いふちと「今日」、決勝の日は「大会」の印。
    ///        過ぎた日は薄く、期間の外の日は数字だけ。メモのある日は右上に印。いま選んでいる日は黄色
    ///   右 … 選んでいる日のメモ。キーボードで書ける（日本語入力も使える）。書いたらすぐ <see cref="GameProgress.SetMemo"/> に入る
    ///        （ファイルに残るのは、ふだんどおりセーブしたとき）
    /// 操作: 矢印で日を選ぶ、Enter でメモを書く、Esc でメモから出る／とじる。マウスは日をクリック、外か「とじる」でとじる、右クリックでもとじる。
    /// 「決勝まであと何日」は出さない（decisions.md の「カレンダー」）。
    /// </summary>
    public sealed class CalendarPanel
    {
        private const float Slant = 0.2126f; // tan(12°)
        private const string SelectedClass = "is-selected";
        private const string TodayClass = "is-today";
        private const string PastClass = "is-past";
        private const string OutsideClass = "is-outside";
        private const string MemoClass = "has-memo";
        private const string WeekLabels = "月火水木金土日";

        private static readonly Color Ink = new Color32(21, 20, 27, 255);
        private static readonly Color Cream = new Color32(255, 244, 220, 255);
        private static readonly Color Red = new Color32(255, 77, 94, 255);
        private static readonly Color Shadow = new Color(0, 0, 0, 0.55f);

        private readonly VisualElement _root;
        private readonly VisualElement _months;
        private readonly Label _memoDate;
        private readonly Label _memoNote;
        private readonly TextField _field;
        private readonly Label _count;
        private readonly Dictionary<int, VisualElement> _cells = new Dictionary<int, VisualElement>();

        private GameProgress _progress;
        private int _selected = 1;
        private bool _typing;
        private Action _onClosed;

        public CalendarPanel()
        {
            _root = new VisualElement();
            _root.AddToClassList("dl-cal");
            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                // 外（暗いところ）を押すか、右クリックでとじる
                if (evt.button == 1 || evt.target == _root)
                {
                    Close();
                    evt.StopPropagation();
                }
            });

            var panel = new JkShape
            {
                Slant = 0.04f,
                FillA = new Color32(26, 24, 34, 255),
                FillB = new Color32(26, 24, 34, 255),
                Border = Ink,
                BorderWidth = 6,
                ShadowOffset = new Vector2(14, 14),
                ShadowColor = Shadow,
            };
            panel.AddToClassList("dl-cal-panel");
            _root.Add(panel);

            var title = new JkShape
            {
                Slant = Slant,
                FillA = Red,
                FillB = Red,
                Border = Ink,
                BorderWidth = 4,
                ShadowOffset = new Vector2(6, 6),
                ShadowColor = Ink,
                pickingMode = PickingMode.Ignore,
            };
            title.AddToClassList("dl-cal-title");
            title.Add(MakeLabel("カレンダー", "dl-cal-title-text", "f-head"));
            panel.Add(title);

            _months = new VisualElement();
            _months.AddToClassList("dl-cal-months");
            panel.Add(_months);

            var memo = new VisualElement();
            memo.AddToClassList("dl-cal-memo");
            _memoDate = MakeLabel(string.Empty, "dl-cal-memo-date", "f-head");
            _memoNote = MakeLabel(string.Empty, "dl-cal-memo-note", "f-bold");
            var memoHead = new VisualElement { pickingMode = PickingMode.Ignore };
            memoHead.AddToClassList("dl-cal-memo-head");
            memoHead.Add(_memoDate);
            memoHead.Add(_memoNote);
            memo.Add(memoHead);
            memo.Add(MakeLabel("メモ", "dl-cal-memo-label", "f-bold"));

            // 入ったときに全部を選ばない（そのまま打つと前のメモが消えてしまう）
            _field = new TextField { multiline = true, maxLength = GameProgress.MemoMaxLength, selectAllOnFocus = false, selectAllOnMouseUp = false };
            _field.AddToClassList("dl-cal-field");
            _field.RegisterValueChangedCallback(evt => OnMemoChanged(evt.newValue));
            _field.RegisterCallback<FocusInEvent>(_ => SetTyping(true));
            _field.RegisterCallback<FocusOutEvent>(_ => SetTyping(false));
            memo.Add(_field);

            _count = MakeLabel(string.Empty, "dl-cal-count", "f-bold");
            memo.Add(_count);

            var close = new Button(Close);
            close.AddToClassList("dl-cal-close");
            close.Add(MakeLabel("とじる", "dl-cal-close-text", "f-head"));
            memo.Add(close);
            panel.Add(memo);

            SetVisible(false);
        }

        /// <summary>日常の画面に重ねる要素。</summary>
        public VisualElement Root => _root;

        public bool IsShown { get; private set; }

        /// <summary>開く。選ぶ日は今日から。</summary>
        public void Show(GameProgress progress, Action onClosed)
        {
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _onClosed = onClosed;
            _selected = progress.Calendar.Day;
            BuildMonths();
            IsShown = true;
            SetVisible(true);
            SelectDay(_selected, false);
            SePlayer.Play(SeIds.Cursor);
        }

        public void Close()
        {
            if (!IsShown)
            {
                return;
            }

            _field.Blur();
            IsShown = false;
            SetVisible(false);
            var onClosed = _onClosed;
            _onClosed = null;
            SePlayer.Play(SeIds.Cursor);
            onClosed?.Invoke();
        }

        /// <summary>キー操作（日常の画面の Update から、開いているあいだだけ呼ぶ）。</summary>
        public void HandleKeys(Keyboard keyboard)
        {
            if (!IsShown || keyboard == null)
            {
                return;
            }

            if (_typing)
            {
                // 書いているあいだは、Esc でメモから出るだけ（矢印や Enter は文の中で使う）
                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    _field.Blur();
                }

                return;
            }

            if (keyboard.leftArrowKey.wasPressedThisFrame)
            {
                MoveBy(-1);
            }
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
            {
                MoveBy(1);
            }
            else if (keyboard.upArrowKey.wasPressedThisFrame)
            {
                MoveBy(-7);
            }
            else if (keyboard.downArrowKey.wasPressedThisFrame)
            {
                MoveBy(7);
            }
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                StartTyping();
            }
            else if (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame ||
                     keyboard.cKey.wasPressedThisFrame)
            {
                Close();
            }
        }

        /// <summary>開発ビルドの自動撮影用（left / right / up / down / enter / esc、memo:文）。</summary>
        public void DevKey(string key)
        {
            if (!IsShown)
            {
                return;
            }

            if (key.StartsWith("memo:", StringComparison.Ordinal))
            {
                _field.value = key.Substring(5).Replace("\\n", "\n");
                return;
            }

            switch (key)
            {
                case "left":
                    MoveBy(-1);
                    break;
                case "right":
                    MoveBy(1);
                    break;
                case "up":
                    MoveBy(-7);
                    break;
                case "down":
                    MoveBy(7);
                    break;
                case "enter":
                    StartTyping();
                    break;
                case "esc":
                    if (_typing)
                    {
                        _field.Blur();
                    }
                    else
                    {
                        Close();
                    }

                    break;
            }
        }

        // ---- 中身 ----

        private int TotalDays => _progress.Calendar.Rules.TotalDays;

        private void MoveBy(int delta)
        {
            var next = Mathf.Clamp(_selected + delta, 1, TotalDays);
            if (next != _selected)
            {
                SelectDay(next, true);
            }
        }

        private void SelectDay(int day, bool sound)
        {
            if (_cells.TryGetValue(_selected, out var old))
            {
                old.RemoveFromClassList(SelectedClass);
            }

            _selected = day;
            if (_cells.TryGetValue(day, out var cell))
            {
                cell.AddToClassList(SelectedClass);
            }

            var calendar = new GameCalendar(_progress.Calendar.Rules, day);
            _memoDate.text = WeekdayColors.HudLabel(calendar);
            _memoNote.text = Note(day);
            _field.SetValueWithoutNotify(_progress.MemoOf(day));
            UpdateCount();
            if (sound)
            {
                SePlayer.Play(SeIds.Cursor);
            }
        }

        /// <summary>選んでいる日の添え書き（今日・決勝・過ぎた日）。</summary>
        private string Note(int day)
        {
            var today = _progress.Calendar.Day;
            var finals = _progress.Calendar.Rules.FinalsDay;
            if (day == finals)
            {
                return day == today ? "今日は 大会の決勝" : "大会の決勝";
            }

            if (day == today)
            {
                return "今日";
            }

            return day < today ? "過ぎた日" : string.Empty;
        }

        private void StartTyping()
        {
            _field.Focus();

            // キーで入ったときは、書いてある文の後ろから続けて書く
            var end = (_field.value ?? string.Empty).Length;
            _field.schedule.Execute(() => _field.SelectRange(end, end));
        }

        private void SetTyping(bool typing)
        {
            _typing = typing;
            _field.EnableInClassList("is-typing", typing);
        }

        private void OnMemoChanged(string text)
        {
            _progress.SetMemo(_selected, text);
            if (_cells.TryGetValue(_selected, out var cell))
            {
                cell.EnableInClassList(MemoClass, _progress.Memos.ContainsKey(_selected));
            }

            UpdateCount();
        }

        private void UpdateCount()
        {
            _count.text = (_field.value ?? string.Empty).Length + " / " + GameProgress.MemoMaxLength;
        }

        /// <summary>期間に入っている月ごとに、月曜はじまりのカレンダーを作る。</summary>
        private void BuildMonths()
        {
            _months.Clear();
            _cells.Clear();
            var rules = _progress.Calendar.Rules;
            var today = _progress.Calendar.Day;
            var day = 1;
            while (day <= rules.TotalDays)
            {
                var first = new GameCalendar(rules, day);
                var month = first.Month;
                var daysInMonth = DateTime.DaysInMonth(2001, month);

                // その月の1日にあたるゲームの日（期間の前なら 1 より小さい）と、1日の曜日
                var dayOfFirst = day - (first.DayOfMonth - 1);
                var weekdayOfFirst = ((first.Weekday - (first.DayOfMonth - 1)) % 7 + 7) % 7;

                var block = new VisualElement { pickingMode = PickingMode.Ignore };
                block.AddToClassList("dl-cal-month");
                block.Add(MakeLabel(month + "月", "dl-cal-month-name", "f-head"));

                var head = new VisualElement { pickingMode = PickingMode.Ignore };
                head.AddToClassList("dl-cal-week");
                for (var w = 0; w < 7; w++)
                {
                    var label = MakeLabel(WeekLabels.Substring(w, 1), "dl-cal-weekday", "f-bold");
                    label.EnableInClassList("is-sat", w == 5);
                    label.EnableInClassList("is-sun", w == 6);
                    head.Add(label);
                }

                block.Add(head);

                var grid = new VisualElement { pickingMode = PickingMode.Ignore };
                grid.AddToClassList("dl-cal-grid");
                var slots = weekdayOfFirst + daysInMonth;
                var rows = (slots + 6) / 7;
                for (var i = 0; i < rows * 7; i++)
                {
                    var dateOfMonth = i - weekdayOfFirst + 1;
                    if (dateOfMonth < 1 || dateOfMonth > daysInMonth)
                    {
                        var blank = new VisualElement { pickingMode = PickingMode.Ignore };
                        blank.AddToClassList("dl-cal-blank");
                        grid.Add(blank);
                        continue;
                    }

                    var gameDay = dayOfFirst + dateOfMonth - 1;
                    grid.Add(MakeCell(dateOfMonth, i % 7, gameDay, today, rules));
                }

                block.Add(grid);
                _months.Add(block);
                day = dayOfFirst + daysInMonth;
            }
        }

        private VisualElement MakeCell(int dateOfMonth, int weekday, int gameDay, int today, GameRules rules)
        {
            var cell = new VisualElement();
            cell.AddToClassList("dl-cal-cell");
            cell.EnableInClassList("is-sat", weekday == 5);
            cell.EnableInClassList("is-sun", weekday == 6);
            cell.Add(MakeLabel(dateOfMonth.ToString(), "dl-cal-num", "f-head"));

            var inPeriod = gameDay >= 1 && gameDay <= rules.TotalDays;
            if (!inPeriod)
            {
                cell.pickingMode = PickingMode.Ignore;
                cell.AddToClassList(OutsideClass);
                return cell;
            }

            cell.EnableInClassList(PastClass, gameDay < today);
            cell.EnableInClassList(TodayClass, gameDay == today);
            cell.EnableInClassList(MemoClass, _progress.Memos.ContainsKey(gameDay));

            var dot = new VisualElement { pickingMode = PickingMode.Ignore };
            dot.AddToClassList("dl-cal-dot");
            cell.Add(dot);

            if (gameDay == rules.FinalsDay)
            {
                cell.Add(MakeLabel("大会", "dl-cal-mark", "f-head"));
            }
            else if (gameDay == today)
            {
                cell.Add(MakeLabel("今日", "dl-cal-today", "f-head"));
            }

            cell.RegisterCallback<ClickEvent>(_ =>
            {
                if (gameDay != _selected)
                {
                    SelectDay(gameDay, true);
                }
            });
            _cells[gameDay] = cell;
            return cell;
        }

        private void SetVisible(bool visible)
        {
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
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
    }
}

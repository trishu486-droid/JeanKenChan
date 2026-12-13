using System.Collections.Generic;
using System.Text.RegularExpressions;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Text;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 会話のログ（2026-12-09・本人「過去のチャットログが見えるようにして欲しい」）。
    /// これまでに会話の欄に出た文（セリフ・地の文・お知らせ・選んだ選択肢）を、古い順に並べて見せる。
    /// 開く：会話の欄の右上の「ログ」、マウスのホイールを上に回す、L キー。
    /// 閉じる：右クリック、Esc・L・Backspace、いちばん下でホイールを下に回す、「とじる」。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        /// <summary>覚えておく行の数（古いものから捨てる）。</summary>
        private const int LogLimit = 300;

        private static readonly Regex TagPattern = new Regex("<[^>]*>");

        private readonly List<LogEntry> _log = new List<LogEntry>();
        private VisualElement _logLayer;
        private ScrollView _logScroll;
        private VisualElement _logButton;

        /// <summary>ログを開いている（そのあいだは会話を進めない）。</summary>
        public bool IsLogOpen => _logLayer != null && !_logLayer.ClassListContains(HiddenClass);

        private sealed class LogEntry
        {
            public string Name;

            /// <summary>出す文（色のタグは残す）。</summary>
            public string Text;

            /// <summary>タグを抜いた文（同じ文か比べる用）。</summary>
            public string Plain;

            public bool IsChoice;
        }

        /// <summary>
        /// ログに1つ足す。直前と同じ文なら足さない（同じノードを描き直したとき）。
        /// 直前の文の続きを足した文なら（ジムの一言 → 一言と経験値の行）、直前のものと入れかえる。
        /// </summary>
        private void AddLog(string name, string text, bool isChoice = false)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            text = text.Replace("<nobr>", string.Empty).Replace("</nobr>", string.Empty);
            var plain = TagPattern.Replace(text, string.Empty);
            if (plain.Length == 0)
            {
                return;
            }

            var entry = new LogEntry { Name = name, Text = text, Plain = plain, IsChoice = isChoice };
            if (_log.Count > 0)
            {
                var last = _log[_log.Count - 1];
                if (last.Name == name && last.IsChoice == isChoice && plain.StartsWith(last.Plain, System.StringComparison.Ordinal))
                {
                    _log[_log.Count - 1] = entry;
                    return;
                }
            }

            _log.Add(entry);
            if (_log.Count > LogLimit)
            {
                _log.RemoveAt(0);
            }
        }

        /// <summary>ログの画面と「ログ」のボタンを作る（Skin から1回）。</summary>
        private void BuildLog()
        {
            // 会話の欄の右上の「ログ」
            _logButton = new VisualElement { name = "log-button" };
            _logButton.AddToClassList("dlg-log-button");
            var buttonBack = Back(_logButton, CardFill, 3, new Vector2(4, 4), Shadow, Slant);
            buttonBack.pickingMode = PickingMode.Ignore;
            var buttonLabel = new Label("ログ") { pickingMode = PickingMode.Ignore };
            buttonLabel.AddToClassList("dlg-log-button-text");
            _logButton.Add(buttonLabel);
            _logButton.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0)
                {
                    evt.StopPropagation();
                    OpenLog();
                }
            });
            _window.Add(_logButton);

            // ログの画面（画面いっぱいに暗くして、まん中に文の列）
            _logLayer = new VisualElement { name = "log" };
            _logLayer.AddToClassList("dlg-log");
            var title = new Label("ログ") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("dlg-log-title");
            _logLayer.Add(title);
            var hint = new Label("右クリックか Esc でもどる") { pickingMode = PickingMode.Ignore };
            hint.AddToClassList("dlg-log-hint");
            _logLayer.Add(hint);
            _logScroll = new ScrollView(ScrollViewMode.Vertical);
            _logScroll.AddToClassList("dlg-log-scroll");
            _logScroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            _logLayer.Add(_logScroll);

            // 下の会話に届かせない。右クリックで閉じる
            _logLayer.RegisterCallback<PointerDownEvent>(evt =>
            {
                evt.StopPropagation();
                if (evt.button == 1)
                {
                    CloseLog();
                }
            });

            // いちばん下でさらに下へ回したら閉じる
            _logLayer.RegisterCallback<WheelEvent>(evt =>
            {
                var max = _logScroll.verticalScroller.highValue;
                if (evt.delta.y > 0 && _logScroll.scrollOffset.y >= max - 1f)
                {
                    CloseLog();
                    evt.StopPropagation();
                }
            }, TrickleDown.TrickleDown);

            _screen.Add(_logLayer);
            SetVisible(_logLayer, false);

            // 会話の画面でホイールを上に回したら開く
            _screen.RegisterCallback<WheelEvent>(evt =>
            {
                if (!IsLogOpen && evt.delta.y < 0 && CanOpenLog)
                {
                    OpenLog();
                }
            });
        }

        /// <summary>会話の欄が出ているときだけ開ける。</summary>
        private bool CanOpenLog => _log.Count > 0 && !_window.ClassListContains(HiddenClass) && !_screen.ClassListContains(HiddenClass);

        private void OpenLog()
        {
            if (IsLogOpen || !CanOpenLog)
            {
                return;
            }

            _logScroll.Clear();
            foreach (var entry in _log)
            {
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.AddToClassList("dlg-log-row");
                if (entry.IsChoice)
                {
                    row.AddToClassList("dlg-log-row--choice");
                }

                var name = new Label(entry.IsChoice ? "▶" : entry.Name ?? string.Empty) { pickingMode = PickingMode.Ignore };
                name.AddToClassList("dlg-log-name");
                row.Add(name);
                var text = new Label(entry.Text.IndexOf('<') >= 0 ? entry.Text : Kinsoku.Apply(entry.Text)) { pickingMode = PickingMode.Ignore };
                text.AddToClassList("dlg-log-text");
                row.Add(text);
                _logScroll.Add(row);
            }

            SetVisible(_logLayer, true);
            SePlayer.Play(SeIds.Cursor);

            // 並べ終わってから、いちばん下（新しいほう）へ
            _logScroll.schedule.Execute(() => _logScroll.scrollOffset = new Vector2(0f, _logScroll.verticalScroller.highValue)).StartingIn(0);
            _logScroll.schedule.Execute(() => _logScroll.scrollOffset = new Vector2(0f, _logScroll.verticalScroller.highValue)).StartingIn(50);
        }

        /// <summary>開発用（自動撮影）：ログを開く・閉じる。</summary>
        public void DevOpenLog() => OpenLog();

        public void DevCloseLog() => CloseLog();

        private void CloseLog()
        {
            if (!IsLogOpen)
            {
                return;
            }

            SetVisible(_logLayer, false);
            SePlayer.Play(SeIds.Cursor);
        }

        /// <summary>ログのキー操作。ログを開いている（または今開いた）なら true（ほかのキー操作はしない）。</summary>
        private bool HandleLogKeys(Keyboard keyboard)
        {
            if (IsLogOpen)
            {
                if (keyboard.escapeKey.wasPressedThisFrame || keyboard.lKey.wasPressedThisFrame ||
                    keyboard.backspaceKey.wasPressedThisFrame)
                {
                    CloseLog();
                }

                return true;
            }

            if (keyboard.lKey.wasPressedThisFrame && CanOpenLog)
            {
                OpenLog();
                return true;
            }

            return false;
        }
    }
}

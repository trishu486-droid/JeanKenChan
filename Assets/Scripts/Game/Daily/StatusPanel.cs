using System;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Daily
{
    /// <summary>
    /// 主人公のステータス（日常の画面の「ステータス」。2026-12-07）。バトルのステータスの小窓と同じ形の板を、日常の画面に重ねる。
    ///   上 … 全体の数字（最大HP・メモリ・会心）と、セットしているチャーム
    ///   下 … 手ごとの札（グー・チョキ・パー）。レベル、次のレベルまでの経験値、セットしているアーツ（メイン・サブ・スペシャル）
    /// 見るだけの画面。操作は とじる だけ（Esc・Backspace・Enter・Space・←、右クリック、外を押す、「とじる」）。
    /// </summary>
    public sealed class StatusPanel
    {
        private const float Slant = 0.2126f; // tan(12°)

        private static readonly Hand[] Hands = { Hand.Gu, Hand.Choki, Hand.Pa };
        private static readonly string[] HandKeys = { "gu", "choki", "pa" };
        private static readonly WeaponSlot[] Slots = { WeaponSlot.Main, WeaponSlot.Sub, WeaponSlot.Special };

        /// <summary>枠の名前（札が狭いので「アーツ」を付けない。バトルのステータスと同じ）。</summary>
        private static readonly string[] SlotLabels = { "メイン", "サブ", "スペシャル" };

        private static readonly Color Ink = new Color32(21, 20, 27, 255);
        private static readonly Color Red = new Color32(255, 77, 94, 255);
        private static readonly Color PanelFill = new Color32(26, 24, 34, 255);
        private static readonly Color CardFill = new Color32(36, 33, 47, 250);
        private static readonly Color Shadow = new Color(0, 0, 0, 0.55f);
        private static readonly Color[] HandColors = { new Color32(255, 77, 94, 255), new Color32(255, 183, 3, 255), new Color32(47, 155, 255, 255) };

        private readonly VisualElement _root;
        private readonly VisualElement _summary;
        private readonly VisualElement _cards;

        private Action _onClosed;

        public StatusPanel()
        {
            _root = new VisualElement();
            _root.AddToClassList("dl-st");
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
                FillA = PanelFill,
                FillB = PanelFill,
                Border = Ink,
                BorderWidth = 6,
                ShadowOffset = new Vector2(14, 14),
                ShadowColor = Shadow,
            };
            panel.AddToClassList("dl-st-panel");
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
            title.AddToClassList("dl-st-title");
            title.Add(MakeLabel("ステータス", "dl-st-title-text", "f-head"));
            panel.Add(title);

            _summary = new VisualElement { pickingMode = PickingMode.Ignore };
            _summary.AddToClassList("dl-st-summary");
            panel.Add(_summary);

            _cards = new VisualElement { pickingMode = PickingMode.Ignore };
            _cards.AddToClassList("dl-st-cards");
            panel.Add(_cards);

            var close = new Button(Close);
            close.AddToClassList("dl-st-close");
            close.Add(MakeLabel("とじる", "dl-st-close-text", "f-head"));
            panel.Add(close);

            SetVisible(false);
        }

        /// <summary>日常の画面に重ねる要素。</summary>
        public VisualElement Root => _root;

        public bool IsShown { get; private set; }

        /// <summary>開く。開くたびに今の数字で作り直す。</summary>
        public void Show(GameDatabase database, GameProgress progress, Action onClosed)
        {
            if (database == null)
            {
                throw new ArgumentNullException(nameof(database));
            }

            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            _onClosed = onClosed;
            var fighter = PlayerLoadout.BuildFighter(database, progress);
            BuildSummary(fighter, progress);
            _cards.Clear();
            for (var i = 0; i < Hands.Length; i++)
            {
                _cards.Add(HandCard(fighter, i));
            }

            IsShown = true;
            SetVisible(true);
            SePlayer.Play(SeIds.Cursor);
        }

        public void Close()
        {
            if (!IsShown)
            {
                return;
            }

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

            if (keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame ||
                keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame ||
                keyboard.spaceKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
            {
                Close();
            }
        }

        /// <summary>開発ビルドの自動撮影用（esc / enter / left でとじる）。</summary>
        public void DevKey(string key)
        {
            if (IsShown && (key == "esc" || key == "enter" || key == "left"))
            {
                Close();
            }
        }

        // ---- 上：全体の数字 ----

        private void BuildSummary(Fighter fighter, GameProgress progress)
        {
            _summary.Clear();
            _summary.Add(SummaryBox("最大HP", fighter.MaxHp.ToString(), null, "dl-st-box--num"));
            _summary.Add(SummaryBox("体力", progress.Stamina + " / " + progress.StaminaMax, null, "dl-st-box--num"));
            _summary.Add(SummaryBox("メモリ", fighter.Deck.TotalCost + " / " + fighter.Stats.CostCapacity, null, "dl-st-box--num"));
            _summary.Add(SummaryBox("会心", DamageCalculator.CriticalRateOf(fighter) + "%", null, "dl-st-box--num"));

            var charm = fighter.Ability;
            _summary.Add(charm != null
                ? SummaryBox("チャーム", charm.Name, charm.Description, "dl-st-box--charm")
                : SummaryBox("チャーム", "なし", null, "dl-st-box--charm", true));
        }

        private static VisualElement SummaryBox(string caption, string value, string sub, string kind, bool none = false)
        {
            var box = new VisualElement { pickingMode = PickingMode.Ignore };
            box.AddToClassList("dl-st-box");
            box.AddToClassList(kind);
            box.Add(MakeLabel(caption, "dl-st-box-caption", "f-bold"));
            var valueLabel = MakeLabel(value, "dl-st-box-value", "f-head");
            if (none)
            {
                valueLabel.AddToClassList("dl-st-none");
            }

            box.Add(valueLabel);
            if (!string.IsNullOrEmpty(sub))
            {
                box.Add(MakeLabel(sub, "dl-st-box-sub", "f-bold"));
            }

            return box;
        }

        // ---- 下：手ごとの札 ----

        private static VisualElement HandCard(Fighter fighter, int handIndex)
        {
            var hand = Hands[handIndex];
            var stats = fighter.Stats[hand];
            var color = HandColors[handIndex];

            var card = new JkShape
            {
                Slant = 0.03f,
                FillA = CardFill,
                FillB = CardFill,
                Border = Ink,
                BorderWidth = 4,
                ShadowOffset = new Vector2(8, 8),
                ShadowColor = new Color(0, 0, 0, 0.5f),
                pickingMode = PickingMode.Ignore,
            };
            card.AddToClassList("dl-st-card");

            var head = new JkShape
            {
                Slant = 0.06f,
                FillA = color,
                FillB = color,
                Border = Ink,
                BorderWidth = 3,
                ShadowOffset = new Vector2(5, 5),
                ShadowColor = Ink,
                pickingMode = PickingMode.Ignore,
            };
            head.AddToClassList("dl-st-card-head");
            var icon = new VisualElement { pickingMode = PickingMode.Ignore };
            icon.AddToClassList("dl-st-card-icon");
            icon.AddToClassList("dl-st-card-icon--" + HandKeys[handIndex]);
            head.Add(icon);
            head.Add(MakeLabel(ArtsText.HandLabel(hand), "dl-st-card-name", "f-head"));
            head.Add(MakeLabel("Lv " + stats.Level, "dl-st-card-level", "f-head"));
            card.Add(head);

            card.Add(ExpBlock(stats, color));

            for (var i = 0; i < Slots.Length; i++)
            {
                card.Add(ArtRow(fighter, hand, Slots[i], i == 0));
            }

            return card;
        }

        /// <summary>次のレベルまでの経験値（数字とバー）。いちばん上のレベルなら、バーはいっぱいで「レベル最大」。</summary>
        private static VisualElement ExpBlock(HandStats stats, Color color)
        {
            var block = new VisualElement { pickingMode = PickingMode.Ignore };
            block.AddToClassList("dl-st-exp");

            var maxed = stats.Level >= LevelCurve.MaxLevel;
            var need = maxed ? 0 : LevelCurve.ExpToNext(stats.Level);
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("dl-st-exp-row");
            row.Add(MakeLabel(maxed ? "レベル最大" : "次のレベルまで", "dl-st-exp-caption", "f-bold"));
            if (!maxed)
            {
                row.Add(MakeLabel("経験値 " + stats.Exp + " / " + need, "dl-st-exp-value", "f-bold"));
            }

            block.Add(row);

            var track = new VisualElement { pickingMode = PickingMode.Ignore };
            track.AddToClassList("dl-st-exp-track");
            var fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.AddToClassList("dl-st-exp-fill");
            fill.style.backgroundColor = color;
            var ratio = maxed ? 1f : need > 0 ? Mathf.Clamp01((float)stats.Exp / need) : 0f;
            fill.style.width = Length.Percent(ratio * 100f);
            track.Add(fill);
            block.Add(track);
            return block;
        }

        /// <summary>セットしているアーツの1行。メインが空なら素手、サブ・スペシャルが空なら「なし」。</summary>
        private static VisualElement ArtRow(Fighter fighter, Hand hand, WeaponSlot slot, bool first)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("dl-st-art");
            if (first)
            {
                row.AddToClassList("dl-st-art--first");
            }

            row.Add(MakeLabel(SlotLabels[Array.IndexOf(Slots, slot)], "dl-st-art-slot", "f-bold"));

            var main = new VisualElement { pickingMode = PickingMode.Ignore };
            main.AddToClassList("dl-st-art-main");
            var weapon = fighter.Deck.Get(hand, slot) ?? (slot == WeaponSlot.Main ? WeaponDef.BareHand(hand) : null);
            if (weapon == null)
            {
                main.Add(MakeLabel("なし", "dl-st-art-name", "dl-st-none", "f-bold"));
            }
            else
            {
                main.Add(MakeLabel(weapon.Name, "dl-st-art-name", "f-bold"));
                var meta = "ダメージ " + DamageCalculator.BaseDamage(weapon, fighter.Stats[hand], 0);
                if (!weapon.IsBareHand)
                {
                    meta = "威力 " + weapon.Power + "　" + meta + "　メモリ " + weapon.Cost;
                }

                main.Add(MakeLabel(meta, "dl-st-art-meta", "f-bold"));
            }

            row.Add(main);
            return row;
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

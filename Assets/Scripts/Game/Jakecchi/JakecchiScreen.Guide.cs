using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Game.Art;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Jakecchi
{
    /// <summary>
    /// ジャケッチの案内（チュートリアル。会話のノードの "jakecchiGuide"。2026-12-07）。
    /// 上に吹き出し（案内する人の顔と一言）を出して、1歩ずつ操作してもらう。やってほしいところは脈打たせる。
    /// 歩が済む：チャーム … チャームを付けた（付けているものを選び直しても済む）
    ///           アーツ … 決めた手と枠にアーツをセットした（素手は数えない。セット中のものを選び直しても済む）
    ///           とじる … とじた
    /// 全部済むまでとじられない（「おまかせで組む」も押せない）。持っていなくてできない歩は飛ばす。
    /// </summary>
    public sealed partial class JakecchiScreen
    {
        private const string GuidePickClass = "jk-guide-pick";
        private const string GuidePulseClass = "jk-guide-pulse";

        private IReadOnlyList<JakecchiGuideStep> _guide;
        private int _guideIndex;
        private ArtLibrary _art;
        private JkShape _guideBubble;
        private Label _guideName;
        private Label _guideText;
        private string _guideFaceId;
        private JkShape _backButton;

        /// <summary>案内の途中（まだ済んでいない歩がある）。</summary>
        private bool Guiding => _guide != null && _guideIndex < _guide.Count;

        private JakecchiGuideStep CurrentStep => Guiding ? _guide[_guideIndex] : null;

        /// <summary>案内つきで開く。全部済んでとじたら onClosed を呼ぶ。</summary>
        public void OpenGuided(GameDatabase database, Core.Progress.GameProgress progress, IReadOnlyList<JakecchiGuideStep> guide,
            ArtLibrary art, System.Action onClosed)
        {
            _art = art;
            _guide = guide != null && guide.Count > 0 ? guide : null;
            _guideIndex = 0;
            Open(database, progress, onClosed);
        }

        /// <summary>とじてよいか。案内の途中なら「とじる」の歩のときだけ。</summary>
        private bool GuideAllowsClose => !Guiding || CurrentStep.Task == JakecchiGuideTask.Close;

        /// <summary>セットしたあと（付けているものを選び直したときも）に呼ぶ。歩が済んだら次へ。</summary>
        private void GuideAfterApply(Row row)
        {
            var step = CurrentStep;
            if (step == null)
            {
                return;
            }

            var done = step.Task == JakecchiGuideTask.Charm
                ? CharmSelected && row.Charm != null
                : step.Task == JakecchiGuideTask.Art && !CharmSelected && _hand == step.Hand && Slot == step.Slot &&
                  row.Weapon != null && !row.Weapon.IsBareHand;
            if (!done)
            {
                return;
            }

            _guideIndex++;
            SkipImpossibleSteps();
        }

        /// <summary>とじる歩が済んだ（とじる直前に呼ぶ）。</summary>
        private void GuideClosed()
        {
            _guide = null;
            _guideIndex = 0;
            SetGuideVisible(false);
        }

        /// <summary>持っていなくてできない歩を飛ばす（付けられるものが1つも無い）。</summary>
        private void SkipImpossibleSteps()
        {
            while (Guiding && !CanDo(CurrentStep))
            {
                _guideIndex++;
            }
        }

        private bool CanDo(JakecchiGuideStep step)
        {
            switch (step.Task)
            {
                case JakecchiGuideTask.Charm:
                    var current = Deck().Ability;
                    return PlayerLoadout.OwnedCharms(_database, _progress)
                        .Any(c => c == current || PlayerLoadout.FitsCharm(_database, _progress, c));
                case JakecchiGuideTask.Art:
                    var set = Deck().Get(step.Hand, step.Slot);
                    return PlayerLoadout.LearnedArts(_database, _progress, step.Hand, step.Slot)
                        .Any(w => !w.IsBareHand && (w == set || PlayerLoadout.FitsArt(_database, _progress, step.Hand, step.Slot, w)));
                default:
                    return true;
            }
        }

        private static string DefaultText(JakecchiGuideStep step)
        {
            switch (step.Task)
            {
                case JakecchiGuideTask.Charm:
                    return "チャームを付けてみろ！";
                case JakecchiGuideTask.Art:
                    return ArtsText.HandLabel(step.Hand) + "の" + ArtsText.SlotLabel(step.Slot) + "をセットしろ！";
                default:
                    return "よし、とじていいぞ。";
            }
        }

        /// <summary>吹き出しと、脈打たせるところを今の歩に合わせる（RefreshAll の最後に呼ぶ）。</summary>
        private void RefreshGuide()
        {
            BuildGuideBubble();
            foreach (var element in _root.Query(className: GuidePickClass).ToList())
            {
                element.RemoveFromClassList(GuidePickClass);
                element.RemoveFromClassList(GuidePulseClass);
            }

            var step = CurrentStep;
            SetGuideVisible(step != null);
            if (step == null)
            {
                return;
            }

            _guideName.text = _database != null ? _database.SpeakerName(step.Speaker) ?? step.Speaker : step.Speaker;
            _guideText.text = string.IsNullOrEmpty(step.Text) ? DefaultText(step) : step.Text;
            if (_guideFaceId != step.Speaker)
            {
                _guideFaceId = step.Speaker;
                _guideBubble.BlockImage = CharacterFaces.Get(_art, step.Speaker, "smile");
                _guideBubble.Redraw();
            }

            // やってほしいところ：手がちがえばその手のタブ、枠がちがえばその枠。一覧を選んでいるあいだは脈打たせない
            VisualElement pick = null;
            switch (step.Task)
            {
                case JakecchiGuideTask.Charm:
                    pick = _listFocused ? null : _slotCards[CharmIndex];
                    break;
                case JakecchiGuideTask.Art:
                    if (_hand != step.Hand)
                    {
                        pick = _tabs[HandIndex(step.Hand)];
                    }
                    else if (!_listFocused)
                    {
                        pick = _slotCards[System.Array.IndexOf(Slots, step.Slot)];
                    }

                    break;
                case JakecchiGuideTask.Close:
                    pick = _listFocused ? null : _backButton;
                    break;
            }

            pick?.AddToClassList(GuidePickClass);
        }

        private void SetGuideVisible(bool visible)
        {
            if (_guideBubble != null)
            {
                _guideBubble.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        /// <summary>吹き出しを作る（初めて要るときに1回）。バトルの案内と同じ形（左に顔、右に名前と一言）。</summary>
        private void BuildGuideBubble()
        {
            if (_guideBubble != null)
            {
                return;
            }

            _guideBubble = new JkShape
            {
                FillA = new Color32(21, 20, 27, 255),
                FillB = new Color32(21, 20, 27, 255),
                Border = new Color32(255, 244, 220, 255),
                BorderWidth = 4,
                BlockWidth = 170,
                BlockA = new Color32(76, 214, 106, 255),
                BlockB = new Color32(76, 214, 106, 255),
                DividerWidth = 4,
                Divider = new Color32(255, 244, 220, 255),
                ShadowOffset = new Vector2(10, 10),
                ShadowColor = new Color32(0, 0, 0, 160),
                pickingMode = PickingMode.Ignore,
            };
            _guideBubble.AddToClassList("jk-guide-bubble");
            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("jk-guide-texts");
            _guideName = MakeLabel(string.Empty, "jk-guide-name", "f-head");
            _guideText = MakeLabel(string.Empty, "jk-guide-text", "f-bold");
            texts.Add(_guideName);
            texts.Add(_guideText);
            _guideBubble.Add(texts);
            _root.Add(_guideBubble);
            _guideFaceId = null;

            // やってほしいところを脈打たせる（クラスを0.45秒ごとに付けはずしして、USS の transition で大きさを変える）
            _root.schedule.Execute(() =>
            {
                foreach (var element in _root.Query(className: GuidePickClass).ToList())
                {
                    element.ToggleInClassList(GuidePulseClass);
                }
            }).Every(450);
        }
    }
}

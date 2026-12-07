using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Text;
using JeanKenChan.Game.Art;
using JeanKenChan.Game.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Jakecchi
{
    /// <summary>
    /// ジャケッチの案内（チュートリアル。会話のノードの "jakecchiGuide"。2026-12-07）。
    /// 上に吹き出し（案内する人の顔と一言）を出して、1歩ずつ操作してもらう。やってほしいところは脈打たせる。
    /// 2026-12-08（本人「もっと制限していい。ここをクリック、ここで選択してくれ、これでOKだ！までやっちゃっていい」）から、
    /// 1歩を細かく分けて、次にやることしか受けつけない：
    ///   手のタブを選ぶ（ちがう手のときだけ）→ 枠を選ぶ → 一覧で選んで決定 → 「これでOKだ！」（決定キーかクリックで次へ）
    ///   とじる歩は「もどる」だけ。全部済むまでとじられない。「おまかせで組む」も押せない
    /// もう付けているものを選び直しても済む。持っていなくてできない歩は飛ばす。
    /// </summary>
    public sealed partial class JakecchiScreen
    {
        private const string GuidePickClass = "jk-guide-pick";
        private const string GuidePulseClass = "jk-guide-pulse";

        /// <summary>今の歩の、どこまで進んだか。</summary>
        private enum GuidePhase
        {
            None,
            Hand,
            Slot,
            Pick,
            Done,
            Close,
        }

        private IReadOnlyList<JakecchiGuideStep> _guide;
        private int _guideIndex;
        private bool _guideStepDone;
        private GuidePhase _guideFirstPhase;
        private bool _swallowClick;
        private ArtLibrary _art;
        private JkShape _guideBubble;
        private Label _guideName;
        private Label _guideText;
        private Label _guideNext;
        private string _guideFaceId;
        private JkShape _backButton;

        /// <summary>案内の途中（まだ済んでいない歩がある）。</summary>
        private bool Guiding => _guide != null && _guideIndex < _guide.Count;

        private JakecchiGuideStep CurrentStep => Guiding ? _guide[_guideIndex] : null;

        /// <summary>案内つきで開く。全部済んでとじたら onClosed を呼ぶ。</summary>
        public void OpenGuided(GameDatabase database, GameProgress progress, IReadOnlyList<JakecchiGuideStep> guide,
            ArtLibrary art, System.Action onClosed)
        {
            _art = art;
            _guide = guide != null && guide.Count > 0 ? guide : null;
            _guideIndex = 0;
            _guideStepDone = false;
            Open(database, progress, onClosed);
        }

        // ---- 今の歩のどこにいるか ----

        private GuidePhase Phase
        {
            get
            {
                var step = CurrentStep;
                if (step == null)
                {
                    return GuidePhase.None;
                }

                if (_guideStepDone)
                {
                    return GuidePhase.Done;
                }

                switch (step.Task)
                {
                    case JakecchiGuideTask.Close:
                        return GuidePhase.Close;
                    case JakecchiGuideTask.Art when _hand != step.Hand:
                        return GuidePhase.Hand;
                    default:
                        return _listFocused && _leftCursor == TargetSlotIndex(step) ? GuidePhase.Pick : GuidePhase.Slot;
                }
            }
        }

        private static int TargetSlotIndex(JakecchiGuideStep step)
        {
            return step.Task == JakecchiGuideTask.Charm ? CharmIndex : System.Array.IndexOf(Slots, step.Slot);
        }

        /// <summary>この一覧の行が、選んでほしいものか。</summary>
        private bool MatchesStep(JakecchiGuideStep step, Row row)
        {
            if (step.Task == JakecchiGuideTask.Charm)
            {
                return row.Charm != null && (step.Id == null || row.Charm.Id == step.Id);
            }

            return row.Weapon != null && !row.Weapon.IsBareHand && (step.Id == null || row.Weapon.Id == step.Id);
        }

        // ---- 操作を受けつけるか（案内の途中だけ制限する） ----

        /// <summary>↑↓ でカーソルを動かしてよいか。</summary>
        private bool GuideAllowsMove => !Guiding || (Phase != GuidePhase.Done && Phase != GuidePhase.Close);

        /// <summary>この手のタブに切りかえてよいか。</summary>
        private bool GuideAllowsHand(Hand hand) => !Guiding || (Phase == GuidePhase.Hand && hand == CurrentStep.Hand);

        /// <summary>この枠の一覧へ進んでよいか。</summary>
        private bool GuideAllowsSlot(int index)
        {
            return !Guiding || (Phase == GuidePhase.Slot && index == TargetSlotIndex(CurrentStep) &&
                                (CurrentStep.Task != JakecchiGuideTask.Art || _hand == CurrentStep.Hand));
        }

        /// <summary>一覧から左の列へもどってよいか。</summary>
        private bool GuideAllowsLeaveList => !Guiding;

        /// <summary>この行をセットしてよいか。</summary>
        private bool GuideAllowsRow(Row row) => !Guiding || (Phase == GuidePhase.Pick && MatchesStep(CurrentStep, row));

        /// <summary>とじてよいか。案内の途中なら「とじる」の歩のときだけ。</summary>
        private bool GuideAllowsClose => !Guiding || Phase == GuidePhase.Close;

        /// <summary>「これでOKだ！」のところなら、次の歩へ進めて true。</summary>
        private bool GuideTakeDone()
        {
            if (!Guiding || Phase != GuidePhase.Done)
            {
                return false;
            }

            SePlayer.Play(SeIds.Cursor);
            _guideStepDone = false;
            _guideIndex++;
            StartStep();
            RefreshAll(-1);
            return true;
        }

        /// <summary>セットしたあと（付けているものを選び直したときも）に呼ぶ。歩が済んだら「これでOKだ！」へ。</summary>
        private void GuideAfterApply(Row row)
        {
            var step = CurrentStep;
            if (step == null || step.Task == JakecchiGuideTask.Close || !MatchesStep(step, row))
            {
                return;
            }

            _guideStepDone = true;
        }

        /// <summary>一覧に入ったとき、選んでほしいものが決まっていれば、カーソルをそこへ合わせる。</summary>
        private void GuideCursorToTarget()
        {
            var step = CurrentStep;
            if (step == null || step.Id == null || Phase != GuidePhase.Pick)
            {
                return;
            }

            var index = _rows.FindIndex(r => MatchesStep(step, r));
            if (index >= 0)
            {
                SetListCursor(index);
            }
        }

        /// <summary>とじたら案内をやめる（とじる直前に呼ぶ）。</summary>
        private void GuideClosed()
        {
            _guide = null;
            _guideIndex = 0;
            _guideStepDone = false;
            SetGuideVisible(false);
        }

        /// <summary>開いたときと次の歩へ進んだとき：できない歩を飛ばし、最初に何を頼むかを覚える。</summary>
        private void StartStep()
        {
            while (Guiding && !CanDo(CurrentStep))
            {
                _guideIndex++;
            }

            var step = CurrentStep;
            _guideFirstPhase = step == null ? GuidePhase.None
                : step.Task == JakecchiGuideTask.Close ? GuidePhase.Close
                : step.Task == JakecchiGuideTask.Art && _hand != step.Hand ? GuidePhase.Hand
                : GuidePhase.Slot;
        }

        /// <summary>選べるものを持っているか（無ければその歩は飛ばす）。</summary>
        private bool CanDo(JakecchiGuideStep step)
        {
            switch (step.Task)
            {
                case JakecchiGuideTask.Charm:
                    var current = Deck().Ability;
                    return PlayerLoadout.OwnedCharms(_database, _progress)
                        .Any(c => (step.Id == null || c.Id == step.Id) &&
                                  (c == current || PlayerLoadout.FitsCharm(_database, _progress, c)));
                case JakecchiGuideTask.Art:
                    var set = Deck().Get(step.Hand, step.Slot);
                    return PlayerLoadout.LearnedArts(_database, _progress, step.Hand, step.Slot)
                        .Any(w => !w.IsBareHand && (step.Id == null || w.Id == step.Id) &&
                                  (w == set || PlayerLoadout.FitsArt(_database, _progress, step.Hand, step.Slot, w)));
                default:
                    return true;
            }
        }

        // ---- 吹き出し ----

        private string PhaseText(JakecchiGuideStep step, GuidePhase phase)
        {
            if (phase == _guideFirstPhase && !string.IsNullOrEmpty(step.Text))
            {
                return step.Text;
            }

            switch (phase)
            {
                case GuidePhase.Hand:
                    return "上の『" + ArtsText.HandLabel(step.Hand) + "』のタブを選んでくれ。";
                case GuidePhase.Slot:
                    return "左の『" + (step.Task == JakecchiGuideTask.Charm ? "チャーム" : ArtsText.SlotLabel(step.Slot)) + "』の枠を選んでくれ。";
                case GuidePhase.Pick:
                    if (!string.IsNullOrEmpty(step.SelectText))
                    {
                        return step.SelectText;
                    }

                    var name = TargetName(step);
                    return name != null ? "一覧から『" + name + "』を選んで、決定だ。"
                        : step.Task == JakecchiGuideTask.Charm ? "一覧からチャームを選んで、決定だ。" : "一覧からアーツを選んで、決定だ。";
                case GuidePhase.Done:
                    return string.IsNullOrEmpty(step.DoneText) ? "これでOKだ！" : step.DoneText;
                default:
                    return "左下の『もどる』で閉じてくれ。";
            }
        }

        private string TargetName(JakecchiGuideStep step)
        {
            if (step.Id == null || _database == null)
            {
                return null;
            }

            if (step.Task == JakecchiGuideTask.Charm)
            {
                return _database.Abilities.TryGetValue(step.Id, out var charm) ? charm.Name : null;
            }

            return _database.Weapons.TryGetValue(step.Id, out var weapon) ? weapon.Name : null;
        }

        /// <summary>吹き出しと、脈打たせるところを今の歩に合わせる（RefreshAll の最後と、一覧のカーソルを動かしたあとに呼ぶ）。</summary>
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

            var phase = Phase;
            _guideName.text = _database != null ? _database.SpeakerName(step.Speaker) ?? step.Speaker : step.Speaker;
            _guideText.text = Kinsoku.Apply(PhaseText(step, phase));
            _guideNext.style.display = phase == GuidePhase.Done ? DisplayStyle.Flex : DisplayStyle.None;
            if (_guideFaceId != step.Speaker)
            {
                _guideFaceId = step.Speaker;
                _guideBubble.BlockImage = CharacterFaces.Get(_art, step.Speaker, "smile");
                _guideBubble.Redraw();
            }

            // やってほしいところ：手のタブ・枠・一覧の行（決めたものがあるとき）・「もどる」
            var picks = new List<VisualElement>();
            switch (phase)
            {
                case GuidePhase.Hand:
                    picks.Add(_tabs[HandIndex(step.Hand)]);
                    break;
                case GuidePhase.Slot:
                    picks.Add(_slotCards[TargetSlotIndex(step)]);
                    break;
                case GuidePhase.Pick:
                    picks.AddRange(_rows.Where(r => step.Id != null && MatchesStep(step, r)).Select(r => (VisualElement)r.Element));
                    break;
                case GuidePhase.Close:
                    picks.Add(_backButton);
                    break;
            }

            foreach (var pick in picks.Where(p => p != null))
            {
                pick.AddToClassList(GuidePickClass);
            }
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
            _guideNext = MakeLabel("▼", "jk-guide-next", "f-bold");
            _guideBubble.Add(_guideNext);
            _root.Add(_guideBubble);
            _guideFaceId = null;

            // 「これでOKだ！」のところは、どこをクリックしても次へ（下の部品には届かせない）
            _root.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 0 && IsOpen && GuideTakeDone())
                {
                    _swallowClick = true;
                    evt.StopPropagation();
                }
            }, TrickleDown.TrickleDown);
            _root.RegisterCallback<ClickEvent>(evt =>
            {
                if (_swallowClick)
                {
                    _swallowClick = false;
                    evt.StopPropagation();
                }
            }, TrickleDown.TrickleDown);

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

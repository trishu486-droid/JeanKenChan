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
using JeanKenChan.Game.Dialogue;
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
    /// 2026-12-09（本人「その項目以外を暗くして、その項目の選択のみを許可する方式で」）から、
    /// 案内の途中は、やってほしいところと吹き出し以外の部品の色を暗くして（<see cref="ApplyGuideShade"/>）、暗いところはクリックも通さない（<see cref="UpdateGuideDim"/>）。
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

        /// <summary>吹き出しの文の幅（字の数。uss の .jk-guide-bubble の幅 860 − 文の左 232 − 右 30、字の大きさ 30）。句読点で折り返すのに使う。</summary>
        private const float GuideTextWidthEm = (860f - 232f - 30f) / 30f;
        private Label _guideName;
        private Label _guideText;
        private Label _guideNext;
        private string _guideFaceId;
        private JkShape _backButton;

        /// <summary>案内の途中に、やってほしいところ以外のクリックを止める透明な幕（穴のまわりの上・下・左・右の4枚）。</summary>
        private readonly List<VisualElement> _guideDimParts = new List<VisualElement>();

        /// <summary>幕を出しているか。</summary>
        private bool _guideDimShown;

        /// <summary>今の幕の穴（_root の中の位置）。幅 0 なら穴なし。</summary>
        private RectInt _guideDimRect;

        /// <summary>
        /// やってほしいところ以外の明るさにかける数。
        /// 半透明の黒を上に重ねる形は、この画面では暗く描かれなかった（2026-12-09 に何通りも確かめた。重ねた色が足されるだけになる）ので、
        /// 部品の色そのものを暗くする（<see cref="ApplyGuideShade"/>）。
        /// </summary>
        private const float GuideShade = 0.12f;

        /// <summary>暗くした部品と、暗くする前のスタイル（もどす用）。</summary>
        private readonly Dictionary<VisualElement, (StyleColor Color, StyleColor Tint, StyleColor Background)> _guideShaded =
            new Dictionary<VisualElement, (StyleColor, StyleColor, StyleColor)>();

        /// <summary>暗くした文字に付けた色（画面の側で付け直されたかを見る用）。</summary>
        private readonly Dictionary<VisualElement, StyleColor> _guideShadeApplied = new Dictionary<VisualElement, StyleColor>();

        /// <summary>次のフレームで暗くし直すのを待っているか。</summary>
        private bool _guideShadeWaiting;

        /// <summary>幕の穴（やってほしいところ）。null なら全部暗くする。</summary>
        private VisualElement _guideHole;

        /// <summary>穴を、やってほしいところより少し広げる（脈打って大きくなっても隠れないように）。</summary>
        private const float GuideHolePadding = 12f;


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
            _guideText.text = HardWrap.Apply(PhaseText(step, phase), GuideTextWidthEm);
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

            // 暗くしないところ：やってほしいところ。一覧で選ぶものが決まっていなければ一覧ぜんたい。
            // 「これでOKだ！」のところは、今付けた枠を見せる
            switch (phase)
            {
                case GuidePhase.Pick:
                    _guideHole = picks.FirstOrDefault(p => p != null) ?? _list;
                    break;
                case GuidePhase.Done:
                    _guideHole = step.Task == JakecchiGuideTask.Close ? null : _slotCards[TargetSlotIndex(step)];
                    break;
                default:
                    _guideHole = picks.FirstOrDefault(p => p != null);
                    break;
            }

            UpdateGuideDim();
            ApplyGuideShade();
        }

        /// <summary>
        /// やってほしいところ（穴）と吹き出し以外の部品を暗くし、穴になったものや案内が済んだものはもどす。
        /// 一覧や枠は作り直されるので、RefreshGuide のたびにかけ直す（もう暗くしたものはそのまま）。
        /// 作ったばかりの部品は USS の色がまだ決まっていないので、ななめの形（JkShape）だけ先に暗くして、文字や絵は次のフレームで暗くする。
        /// </summary>
        private void ApplyGuideShade()
        {
            var targets = new HashSet<VisualElement>();
            if (_guideDimShown && _root != null)
            {
                CollectShadeTargets(_root, targets);
            }

            foreach (var element in _guideShaded.Keys.Where(e => !targets.Contains(e)).ToList())
            {
                RestoreShade(element, _guideShaded[element]);
                _guideShaded.Remove(element);
                _guideShadeApplied.Remove(element);
            }

            var waiting = false;
            foreach (var element in targets)
            {
                if (_guideShaded.ContainsKey(element))
                {
                    // 文字の色を画面の側で付け直された（会心の数字など）ときは、色が決まる次のフレームで暗くし直す
                    if (element is TextElement && _guideShadeApplied.TryGetValue(element, out var applied) && element.style.color != applied)
                    {
                        _guideShaded.Remove(element);
                        _guideShadeApplied.Remove(element);
                        waiting = true;
                    }

                    continue;
                }

                if (!(element is JkShape) && float.IsNaN(element.layout.width))
                {
                    waiting = true;
                    continue;
                }

                ShadeOne(element);
            }

            if (waiting && !_guideShadeWaiting)
            {
                _guideShadeWaiting = true;
                _root.schedule.Execute(() =>
                {
                    _guideShadeWaiting = false;
                    ApplyGuideShade();
                });
            }
        }

        private void CollectShadeTargets(VisualElement element, HashSet<VisualElement> targets)
        {
            foreach (var child in element.hierarchy.Children())
            {
                if (child == _guideBubble || child == _guideHole || _guideDimParts.Contains(child))
                {
                    continue;
                }

                targets.Add(child);
                CollectShadeTargets(child, targets);
            }
        }

        private void ShadeOne(VisualElement element)
        {
            _guideShaded[element] = (element.style.color, element.style.unityBackgroundImageTintColor, element.style.backgroundColor);
            if (element is JkShape shape)
            {
                shape.Dim = GuideShade;
                shape.MarkDirtyRepaint();
            }

            if (float.IsNaN(element.layout.width))
            {
                return;
            }

            var resolved = element.resolvedStyle;
            if (element is TextElement)
            {
                element.style.color = Shade(resolved.color);
                _guideShadeApplied[element] = element.style.color;
            }

            var image = resolved.backgroundImage;
            if (image.texture != null || image.sprite != null || image.renderTexture != null || image.vectorImage != null)
            {
                element.style.unityBackgroundImageTintColor = Shade(resolved.unityBackgroundImageTintColor);
            }

            if (resolved.backgroundColor.a > 0f)
            {
                element.style.backgroundColor = Shade(resolved.backgroundColor);
            }
        }

        private static Color Shade(Color color)
        {
            return new Color(color.r * GuideShade, color.g * GuideShade, color.b * GuideShade, color.a);
        }

        private static void RestoreShade(VisualElement element, (StyleColor Color, StyleColor Tint, StyleColor Background) saved)
        {
            if (element is JkShape shape)
            {
                shape.Dim = 1f;
                shape.MarkDirtyRepaint();
            }

            element.style.color = saved.Color;
            element.style.unityBackgroundImageTintColor = saved.Tint;
            element.style.backgroundColor = saved.Background;
        }

        /// <summary>
        /// 幕の穴を、やってほしいところに合わせる。毎フレーム呼ぶ（一覧のスクロールに付いていく）が、穴が動いたときだけ作り直す。
        /// 脈打ち（大きさの変化）では動かさない：穴は、やってほしいところの真ん中と、拡大前の大きさで決める。
        /// 部品を足したすぐあとは、やってほしいところの位置が読めない（NaN）。そのときは今の幕のまま待つ（「穴なし」にすると毎フレーム作り直しになる）。
        /// </summary>
        private void UpdateGuideDim()
        {
            if (!_guideDimShown || _root == null || _guideBubble == null)
            {
                return;
            }

            RectInt rect;
            if (_guideHole == null || _guideHole.panel == null)
            {
                rect = new RectInt(0, 0, 0, 0); // 穴なし：全部暗くする
            }
            else
            {
                // 部品を足したすぐあとは、まだ位置が決まっていない。決まるまで今の幕のまま待つ
                var hole = _guideHole.worldBound;
                if (float.IsNaN(hole.x) || float.IsNaN(hole.width) || hole.width <= 0f || hole.height <= 0f)
                {
                    return;
                }

                var center = hole.center - _root.worldBound.position;
                var size = _guideHole.layout.size + new Vector2(GuideHolePadding * 2f, GuideHolePadding * 2f);
                rect = new RectInt(Mathf.RoundToInt(center.x - size.x / 2f), Mathf.RoundToInt(center.y - size.y / 2f),
                    Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.y));
            }

            if (_guideDimParts.Count > 0 && rect.Equals(_guideDimRect))
            {
                return;
            }

            ClearGuideDim();
            _guideDimRect = rect;
            var width = _root.layout.width;
            var height = _root.layout.height;
            if (float.IsNaN(width) || float.IsNaN(height) || width <= 0f || height <= 0f)
            {
                return;
            }

            if (rect.width <= 0 || rect.height <= 0)
            {
                AddGuideDimPart(0f, 0f, width, height);
                return;
            }

            var left = Mathf.Clamp(rect.xMin, 0f, width);
            var right = Mathf.Clamp(rect.xMax, left, width);
            var top = Mathf.Clamp(rect.yMin, 0f, height);
            var bottom = Mathf.Clamp(rect.yMax, top, height);
            AddGuideDimPart(0f, 0f, width, top);
            AddGuideDimPart(0f, bottom, width, height);
            AddGuideDimPart(0f, top, left, bottom);
            AddGuideDimPart(right, top, width, bottom);
        }

        /// <summary>幕の1枚（透明）を、吹き出しのすぐ下に足す。クリックとホイールを受けて、下の部品に届かせない。</summary>
        private void AddGuideDimPart(float x0, float y0, float x1, float y1)
        {
            if (x1 <= x0 || y1 <= y0)
            {
                return;
            }

            var part = new VisualElement { pickingMode = PickingMode.Position };
            part.style.position = Position.Absolute;
            part.style.left = x0;
            part.style.top = y0;
            part.style.width = x1 - x0;
            part.style.height = y1 - y0;
            part.RegisterCallback<WheelEvent>(evt => evt.StopPropagation());
            _root.Insert(_root.IndexOf(_guideBubble), part);
            _guideDimParts.Add(part);
        }

        private void ClearGuideDim()
        {
            foreach (var part in _guideDimParts)
            {
                part.RemoveFromHierarchy();
            }

            _guideDimParts.Clear();
        }

        private void SetGuideVisible(bool visible)
        {
            if (_guideBubble != null)
            {
                _guideBubble.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            }

            _guideDimShown = visible;
            if (visible)
            {
                UpdateGuideDim();
            }
            else
            {
                ClearGuideDim();
            }

            ApplyGuideShade();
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

            // 暗くする幕（UpdateGuideDim）は吹き出しのすぐ下に足す（吹き出しは明るいまま）
            _root.Add(_guideBubble);
            _guideFaceId = null;
            _root.schedule.Execute(UpdateGuideDim).Every(16);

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

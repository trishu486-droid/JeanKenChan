using System;
using System.Collections;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Progress;
using JeanKenChan.Game.Audio;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// ジムの特訓の演出（decisions.md「ジムの特訓の演出」）。
    /// ジムの背景のまま、白い縁の枠（4:3）がポンと出て、中でちび主人公が特訓する（汗のしずくと擬音つき）。下の会話の欄に一言。
    /// 特訓はいつも 0.9 秒。枠が消えたら経験値の札と se_exp_up。札はクリックか決定キーで閉じる。
    /// 特訓のあいだも、決定キー・クリックで飛ばせる。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        private const float CardSlant = 0.1405f; // tan(8°)

        private FramedPanel _gymPanel;
        private VisualElement _gymBackground;
        private VisualElement _gymChibi;
        private Label _gymShout;
        private VisualElement[] _gymSweat;
        private VisualElement _gymCard;
        private JkShape _gymCardBack;
        private Label _gymCardMain;
        private Label _gymCardSub;

        /// <summary>
        /// 特訓の演出を流して、経験値の札を出す。札が閉じられたら終わる（会話の欄はそのまま）。
        /// </summary>
        /// <param name="cardMain">札の大きい行（「グー　経験値 +9」など）。</param>
        /// <param name="cardSub">札の小さい行（「会心 +1」など。無ければ null）。</param>
        public IEnumerator PlayTraining(GymTrainingLook look, string cardMain, string cardSub)
        {
            if (look == null)
            {
                throw new ArgumentNullException(nameof(look));
            }

            Bind();
            BuildGymParts();
            ResetState();
            SetVisible(_portrait, false);
            ShowPlainWindow(look.Message);
            SetVisible(_nextIndicator, false);

            var skip = false;
            _onSystemMessageClicked = () => skip = true;

            SetGymBackground(look.PanelBackground);
            var bounce = _art == null || _art.CharacterExact(DialogueStage.PlayerId, look.FrameAt(0)) == null;
            _gymShout.text = look.Shout ?? string.Empty;
            _gymPanel.Show();

            var total = FramedPanel.PopInSeconds + GymTrainingLook.TrainSeconds;
            for (var elapsed = 0f; elapsed < total && !skip; elapsed += Time.unscaledDeltaTime)
            {
                _gymPanel.SetPopIn(elapsed / FramedPanel.PopInSeconds);
                var step = Mathf.FloorToInt(elapsed / look.FrameSeconds);
                ShowGymFrame(look, step, bounce, elapsed);
                yield return null;

                // 押したのが前の画面のクリックの続きでないように、出はじめは飛ばさない
                if (elapsed < 0.15f)
                {
                    skip = false;
                }
            }

            _onSystemMessageClicked = null;
            yield return _gymPanel.PopOut();

            // 経験値の札
            _gymCardMain.text = cardMain ?? string.Empty;
            _gymCardSub.text = cardSub ?? string.Empty;
            SetVisible(_gymCardSub, !string.IsNullOrEmpty(cardSub));
            SetVisible(_gymCard, true);
            _gymCardBack.Redraw();
            SePlayer.Play(SeIds.ExpUp);
            SetVisible(_nextIndicator, true);

            var closed = false;
            _onSystemMessageClicked = () => closed = true;
            for (var t = 0f; !closed; t += Time.unscaledDeltaTime)
            {
                // ポンと出る（大きさ 0.6 → 1.08 → 1）
                var pop = Mathf.Clamp01(t / 0.18f);
                var scale = pop < 0.7f ? Mathf.Lerp(0.6f, 1.08f, pop / 0.7f) : Mathf.Lerp(1.08f, 1f, (pop - 0.7f) / 0.3f);
                _gymCard.style.scale = new Scale(new Vector3(scale, scale, 1f));
                _gymCard.style.opacity = Mathf.Clamp01(pop / 0.5f);
                yield return null;
            }

            SetVisible(_gymCard, false);
            SetVisible(_nextIndicator, false);
        }

        private void ShowGymFrame(GymTrainingLook look, int step, bool bounce, float elapsed)
        {
            if (bounce)
            {
                SetGymChibi(GymTrainingLook.FallbackChibi);
                var hop = Mathf.Abs(Mathf.Sin(elapsed / look.FrameSeconds * Mathf.PI));
                _gymChibi.style.translate = new Translate(0, -hop * 28f);
            }
            else
            {
                SetGymChibi(look.FrameAt(step));
                _gymChibi.style.translate = new Translate(0, 0);
            }

            var effort = look.ShoutVisible(step);
            SetVisible(_gymShout, look.Shout != null && effort);

            // 汗のしずく：力を入れたコマで、頭のまわりから少し落ちながら消える
            var phase = Mathf.Repeat(elapsed, look.FrameSeconds) / look.FrameSeconds;
            foreach (var drop in _gymSweat)
            {
                SetVisible(drop, effort);
                drop.style.translate = new Translate(0, phase * 22f);
                drop.style.opacity = 1f - phase * 0.7f;
            }
        }

        private void SetGymChibi(string frame)
        {
            var texture = _art != null ? _art.CharacterExact(DialogueStage.PlayerId, frame) : null;
            _gymChibi.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        private void SetGymBackground(string backgroundId)
        {
            var texture = _art != null ? _art.Background(backgroundId) : null;
            if (texture == null && _art != null)
            {
                texture = _art.Background(GymTrainingLook.GymAreaId);
            }

            _gymBackground.style.backgroundImage = texture != null ? new StyleBackground(texture) : StyleKeyword.None;
        }

        /// <summary>特訓の枠と経験値の札を作る（はじめて使うときに1回）。会話の欄より奥、背景より手前。</summary>
        private void BuildGymParts()
        {
            if (_gymPanel != null)
            {
                return;
            }

            _gymPanel = FramedPanel.Landscape();
            _gymBackground = FramedPanel.FillLayer();
            _gymPanel.Content.Add(_gymBackground);

            // 床の影（ちびの足もと）
            var spot = new VisualElement { pickingMode = PickingMode.Ignore };
            spot.AddToClassList("dlg-gym-spot");
            _gymPanel.Content.Add(spot);

            _gymChibi = new VisualElement { pickingMode = PickingMode.Ignore };
            _gymChibi.AddToClassList("dlg-gym-chibi");
            _gymPanel.Content.Add(_gymChibi);

            _gymSweat = new VisualElement[2];
            for (var i = 0; i < _gymSweat.Length; i++)
            {
                _gymSweat[i] = new VisualElement { pickingMode = PickingMode.Ignore };
                _gymSweat[i].AddToClassList("dlg-gym-sweat");
                _gymSweat[i].AddToClassList(i == 0 ? "dlg-gym-sweat-left" : "dlg-gym-sweat-right");
                SetVisible(_gymSweat[i], false);
                _gymPanel.Content.Add(_gymSweat[i]);
            }

            _gymShout = new Label { pickingMode = PickingMode.Ignore };
            _gymShout.AddToClassList("dlg-gym-shout");
            _gymPanel.Content.Add(_gymShout);

            _screen.Insert(_screen.IndexOf(_portrait) + 1, _gymPanel.Root);

            _gymCard = new VisualElement { pickingMode = PickingMode.Ignore };
            _gymCard.AddToClassList("dlg-gym-card");
            _gymCardBack = new JkShape
            {
                Slant = CardSlant,
                FillA = Ink,
                FillB = Ink,
                Border = Color.white,
                BorderWidth = 5,
                ShadowOffset = new Vector2(12, 12),
                ShadowColor = Yellow,
                pickingMode = PickingMode.Ignore,
            };
            _gymCardBack.AddToClassList(BackClass);
            _gymCard.Add(_gymCardBack);
            _gymCardMain = new Label { pickingMode = PickingMode.Ignore };
            _gymCardMain.AddToClassList("dlg-gym-card-main");
            _gymCard.Add(_gymCardMain);
            _gymCardSub = new Label { pickingMode = PickingMode.Ignore };
            _gymCardSub.AddToClassList("dlg-gym-card-sub");
            _gymCard.Add(_gymCardSub);
            SetVisible(_gymCard, false);
            _screen.Insert(_screen.IndexOf(_window) + 1, _gymCard);
        }

        /// <summary>特訓の枠と札をすぐにしまう（別の会話やお知らせが始まったとき）。</summary>
        private void HideGymParts()
        {
            if (_gymPanel == null)
            {
                return;
            }

            _gymPanel.Hide();
            SetVisible(_gymCard, false);
        }
    }
}

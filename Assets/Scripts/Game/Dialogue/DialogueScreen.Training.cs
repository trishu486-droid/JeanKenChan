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
    /// 特訓はいつも 0.9 秒。枠が消えたら終わり。経験値・体力は、そのあと会話の欄に1行ずつ出す（2026-12-08・本人。真ん中の札はやめた）。
    /// 特訓のあいだも、決定キー・クリックで飛ばせる。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        private FramedPanel _gymPanel;
        private VisualElement _gymBackground;
        private VisualElement _gymChibi;
        private Label _gymShout;
        private VisualElement[] _gymSweat;

        /// <summary>
        /// 特訓の演出を流す。枠が消えたら終わる（会話の欄の一言はそのまま）。
        /// </summary>
        public IEnumerator PlayTraining(GymTrainingLook look)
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
            SetGymVariant(look.Variant);
            _gymPanel.Show();

            var total = FramedPanel.PopInSeconds + look.Seconds;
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

            // 汗のしずく：力を入れたコマで、頭のまわりから少し落ちながら消える（昼寝では出さない）
            var phase = Mathf.Repeat(elapsed, look.FrameSeconds) / look.FrameSeconds;
            foreach (var drop in _gymSweat)
            {
                SetVisible(drop, effort && look.Sweat);
                drop.style.translate = new Translate(0, phase * 22f);
                drop.style.opacity = 1f - phase * 0.7f;
            }
        }

        private string _gymVariant;

        /// <summary>ちびと擬音の置き方を切り替える（昼寝は「--nap」：ちびは横幅の半分で下の方、「Zz」は頭の上）。</summary>
        private void SetGymVariant(string variant)
        {
            if (_gymVariant == variant)
            {
                return;
            }

            if (_gymVariant != null)
            {
                _gymChibi.RemoveFromClassList("dlg-gym-chibi" + _gymVariant);
                _gymShout.RemoveFromClassList("dlg-gym-shout" + _gymVariant);
            }

            _gymVariant = variant;
            if (variant != null)
            {
                _gymChibi.AddToClassList("dlg-gym-chibi" + variant);
                _gymShout.AddToClassList("dlg-gym-shout" + variant);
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

        /// <summary>特訓の枠を作る（はじめて使うときに1回）。会話の欄より奥、背景より手前。</summary>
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
        }

        /// <summary>特訓の枠をすぐにしまう（別の会話やお知らせが始まったとき）。</summary>
        private void HideGymParts()
        {
            if (_gymPanel == null)
            {
                return;
            }

            _gymPanel.Hide();
        }
    }
}

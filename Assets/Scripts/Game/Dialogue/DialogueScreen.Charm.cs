using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// チャームを手に入れた・進化したときに、白い縁の枠（ジムと同じ作り）にチャームの絵を出す（handoff 48・62。2026-12-13）。
    /// 下の会話の欄には「チャーム『〇〇』を手に入れた！」などのお知らせ。絵の無いチャームは枠を出さない。
    /// 進化のときは、もとの絵 → 白く光る → 進化したほうの絵がポンと出る。
    /// 絵は横長・縦長がまざっているので、枠の中に切り詰めずに収める（上にキーホルダーの輪がある）。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        private const float CharmFlashSeconds = 0.25f;
        private const float CharmHoldBeforeEvolve = 0.6f;

        private FramedPanel _charmPanel;
        private VisualElement _charmPicture;
        private VisualElement _charmFlash;
        private Coroutine _charmRoutine;

        /// <summary>画面いちばん上の要素（ミニゲームなど、会話画面に重ねて出すもの用）。</summary>
        public VisualElement OverlayRoot
        {
            get
            {
                Bind();
                return _screen;
            }
        }

        /// <summary>白い縁の枠にチャームの絵を出す。evolvedFrom があれば、その絵から光って変わる。絵が無ければ何もしない。</summary>
        public void ShowCharmPicture(string abilityId, string evolvedFrom = null)
        {
            Bind();
            var texture = _art != null ? _art.CharmPicture(abilityId) : null;
            if (texture == null)
            {
                return;
            }

            BuildCharmParts();
            if (_charmRoutine != null)
            {
                StopCoroutine(_charmRoutine);
            }

            var from = evolvedFrom != null && _art != null ? _art.CharmPicture(evolvedFrom) : null;
            _charmRoutine = StartCoroutine(CharmRoutine(texture, from));
        }

        /// <summary>チャームの絵の枠をしまう。</summary>
        public void HideCharmPicture()
        {
            if (_charmRoutine != null)
            {
                StopCoroutine(_charmRoutine);
                _charmRoutine = null;
            }

            _charmPanel?.Hide();
        }

        private IEnumerator CharmRoutine(Texture2D texture, Texture2D from)
        {
            SetVisible(_portrait, false);
            _charmFlash.style.opacity = 0f;
            _charmPicture.style.scale = new Scale(Vector2.one);
            _charmPicture.style.backgroundImage = new StyleBackground(from ?? texture);
            yield return _charmPanel.PopIn();
            if (from == null)
            {
                _charmRoutine = null;
                yield break;
            }

            // 進化：少し見せてから、白く光って変わる
            yield return WaitSeconds(CharmHoldBeforeEvolve);
            for (var t = 0f; t < CharmFlashSeconds; t += Time.unscaledDeltaTime)
            {
                _charmFlash.style.opacity = t / CharmFlashSeconds;
                yield return null;
            }

            _charmFlash.style.opacity = 1f;
            _charmPicture.style.backgroundImage = new StyleBackground(texture);
            for (var t = 0f; t < CharmFlashSeconds * 2f; t += Time.unscaledDeltaTime)
            {
                var k = t / (CharmFlashSeconds * 2f);
                _charmFlash.style.opacity = 1f - k;
                var pop = 1f + Mathf.Sin(k * Mathf.PI) * 0.12f;
                _charmPicture.style.scale = new Scale(new Vector2(pop, pop));
                yield return null;
            }

            _charmFlash.style.opacity = 0f;
            _charmPicture.style.scale = new Scale(Vector2.one);
            _charmRoutine = null;
        }

        /// <summary>チャームの枠を作る（はじめて使うときに1回）。会話の欄より奥、背景より手前。</summary>
        private void BuildCharmParts()
        {
            if (_charmPanel != null)
            {
                return;
            }

            _charmPanel = FramedPanel.Landscape();
            var white = FramedPanel.FillLayer();
            white.style.backgroundColor = Color.white;
            _charmPanel.Content.Add(white);

            _charmPicture = new VisualElement { pickingMode = PickingMode.Ignore };
            _charmPicture.style.position = Position.Absolute;
            _charmPicture.style.left = Length.Percent(15);
            _charmPicture.style.right = Length.Percent(15);
            _charmPicture.style.top = Length.Percent(12);
            _charmPicture.style.bottom = Length.Percent(12);
            _charmPicture.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            _charmPanel.Content.Add(_charmPicture);

            _charmFlash = new VisualElement { pickingMode = PickingMode.Ignore };
            _charmFlash.style.position = Position.Absolute;
            _charmFlash.style.left = 0;
            _charmFlash.style.right = 0;
            _charmFlash.style.top = 0;
            _charmFlash.style.bottom = 0;
            _charmFlash.style.backgroundColor = Color.white;
            _charmFlash.style.opacity = 0f;
            _charmPanel.Content.Add(_charmFlash);

            _screen.Insert(_screen.IndexOf(_portrait) + 1, _charmPanel.Root);
            _charmPanel.Hide();
        }
    }
}

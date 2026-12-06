using System.Collections;
using System.Collections.Generic;
using JeanKenChan.Game.Art;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Flow
{
    /// <summary>
    /// 場面転換（decisions.md の「場面転換」）。いちばん手前に重ねる画面。
    /// 使い方：切り替える前に <see cref="Capture"/> で今の画面を写し取って重ねておき、
    /// その下で次の画面に切り替えてから、<see cref="Dash"/> か <see cref="Noise"/> で写しを消していく。
    /// - ちび主人公ダッシュ：場所を移動するとき。ちびが左から右へ駆け抜けて、通ったあとが次の場面になる
    /// - ジャケッチのノイズ：ジャケッチを開くときと閉じるとき。横じまに裂けて青くチカチカしながら切り替わる
    /// </summary>
    public sealed class SceneTransition : MonoBehaviour
    {
        private const float DashSeconds = 1f;
        private const float NoiseSeconds = 1f;

        /// <summary>走るちびを弾ませる間隔（秒）。2コマ目ができたら、この間隔で交互に出す。</summary>
        private const float RunFrameSeconds = 0.13f;

        /// <summary>走るちびの高さ（画面の高さに対して）。</summary>
        private const float RunnerHeight = 0.42f;

        /// <summary>走るちびの足もとの高さ（画面の下から）。</summary>
        private const float RunnerBottom = 0.07f;

        /// <summary>境目の白い光の線の太さ（画面の幅に対して）。</summary>
        private const float LineWidth = 0.02f;

        private const int NoiseBands = 18;

        private static readonly Color NoiseBlue = new Color(0.35f, 0.65f, 1f);
        private static readonly Color Dust = new Color(0.93f, 0.88f, 0.78f);

        [SerializeField]
        private ArtLibrary _art;

        private VisualElement _root;
        private VisualElement _still;
        private Texture2D _snapshot;
        private readonly List<VisualElement> _parts = new List<VisualElement>();
        private Coroutine _running;

        /// <summary>写し取った画面を重ねているか（転換の途中も含む）。</summary>
        public bool IsHolding => _snapshot != null;

        /// <summary>
        /// 今の画面（このフレームに描いたもの）を写し取って、いちばん手前に重ねる。もう重ねていれば何もしない。
        /// このあと下の画面を切り替えても、<see cref="Dash"/> などを呼ぶまでは写しが見えている。
        /// </summary>
        public IEnumerator Capture()
        {
            Bind();

            // 前の転換がまだ動いていたら、終わらせてから写し直す
            if (_running != null)
            {
                Release();
            }

            if (_snapshot != null)
            {
                yield break;
            }

            yield return new WaitForEndOfFrame();
            if (_snapshot != null)
            {
                yield break;
            }

            _snapshot = ScreenCapture.CaptureScreenshotAsTexture();
            _snapshot.wrapMode = TextureWrapMode.Clamp;
            ClearParts();
            _still.style.backgroundImage = new StyleBackground(_snapshot);
            _still.style.display = DisplayStyle.Flex;
            _root.style.display = DisplayStyle.Flex;
        }

        /// <summary>重ねている写しを、何もせずに外す（結局切り替えなかったとき）。</summary>
        public void Release()
        {
            if (_running != null)
            {
                StopCoroutine(_running);
                _running = null;
            }

            Bind();
            ClearParts();
            _still.style.display = DisplayStyle.None;
            _still.style.backgroundImage = StyleKeyword.None;
            _root.style.display = DisplayStyle.None;
            if (_snapshot != null)
            {
                Destroy(_snapshot);
                _snapshot = null;
            }
        }

        /// <summary>ちび主人公ダッシュ（約1秒）。終わるまで待つときは yield return する。写しが無ければすぐ終わる。</summary>
        public Coroutine Dash() => Run(DashRoutine());

        /// <summary>ジャケッチのノイズ（約1秒）。終わるまで待つときは yield return する。写しが無ければすぐ終わる。</summary>
        public Coroutine Noise() => Run(NoiseRoutine());

        private Coroutine Run(IEnumerator routine)
        {
            if (_running != null)
            {
                StopCoroutine(_running);
                _running = null;
            }

            _running = StartCoroutine(routine);
            return _running;
        }

        // ---- ちび主人公ダッシュ ----

        private IEnumerator DashRoutine()
        {
            if (_snapshot == null)
            {
                yield break;
            }

            var (width, height) = Size();

            // 写しを、ちびより右だけ見せる（左はもう次の場面）
            var mask = Absolute();
            mask.style.top = 0;
            mask.style.bottom = 0;
            mask.style.right = 0;
            mask.style.overflow = Overflow.Hidden;
            var image = Absolute();
            image.style.top = 0;
            image.style.width = width;
            image.style.height = height;
            image.style.backgroundImage = new StyleBackground(_snapshot);
            Stretch(image);
            mask.Add(image);
            Add(mask);
            _still.style.display = DisplayStyle.None;

            // 境目の白い光の線（ちびの後ろ）
            var lineWidth = width * LineWidth;
            var glow = Absolute();
            glow.style.top = 0;
            glow.style.bottom = 0;
            glow.style.width = lineWidth * 3f;
            glow.style.backgroundColor = new Color(1f, 1f, 1f, 0.25f);
            Add(glow);
            var line = Absolute();
            line.style.top = 0;
            line.style.bottom = 0;
            line.style.width = lineWidth;
            line.style.backgroundColor = new Color(1f, 1f, 1f, 0.95f);
            Add(line);

            // 土ぼこりは線の上・ちびの下
            var dustLayer = Absolute();
            dustLayer.style.left = 0;
            dustLayer.style.top = 0;
            dustLayer.style.right = 0;
            dustLayer.style.bottom = 0;
            Add(dustLayer);

            var runnerTexture = _art != null ? _art.Character("player", "run1") : null;
            var runnerHeight = height * RunnerHeight;
            var runnerWidth = runnerTexture != null ? runnerHeight * runnerTexture.width / runnerTexture.height : runnerHeight * 0.7f;
            var runner = Absolute();
            runner.style.width = runnerWidth;
            runner.style.height = runnerHeight;
            runner.style.bottom = height * RunnerBottom;
            if (runnerTexture != null)
            {
                runner.style.backgroundImage = new StyleBackground(runnerTexture);
                runner.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            }

            Add(runner);

            // ちびのまん中（＝境目）が、画面の外の左から画面の外の右まで動く
            var from = -runnerWidth * 0.6f;
            var to = width + runnerWidth * 0.6f;
            var puffs = new List<(VisualElement element, float born, float x, float size, float rise)>();
            var nextPuff = 0f;
            var elapsed = 0f;
            while (elapsed < DashSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / DashSeconds);
                var x = Mathf.Lerp(from, to, t);
                var edge = Mathf.Clamp(x, 0f, width);

                mask.style.left = edge;
                image.style.left = -edge;
                line.style.left = x - lineWidth;
                glow.style.left = x - lineWidth * 2f;

                // 1コマを弾ませて走っているように見せる
                var up = Mathf.FloorToInt(elapsed / RunFrameSeconds) % 2 == 1;
                runner.style.left = x - runnerWidth * 0.5f;
                runner.style.translate = new Translate(0, up ? -height * 0.018f : 0f);
                runner.style.rotate = new Rotate(up ? -2f : 2f);

                if (elapsed >= nextPuff && x > 0f && x < width)
                {
                    nextPuff = elapsed + Random.Range(0.03f, 0.07f);
                    var puff = new VisualElement { pickingMode = PickingMode.Ignore };
                    puff.style.position = Position.Absolute;
                    var radius = height * 0.02f;
                    SetRadius(puff, radius);
                    puff.style.backgroundColor = Dust;
                    dustLayer.Add(puff);
                    puffs.Add((puff, elapsed, x - runnerWidth * 0.3f + Random.Range(-0.08f, 0.08f) * runnerWidth, Random.Range(0.6f, 1.4f), Random.Range(0.005f, 0.04f)));
                }

                for (var i = puffs.Count - 1; i >= 0; i--)
                {
                    var (element, born, px, scale, rise) = puffs[i];
                    var age = (elapsed - born) / 0.45f;
                    if (age >= 1f)
                    {
                        element.RemoveFromHierarchy();
                        puffs.RemoveAt(i);
                        continue;
                    }

                    var size = height * Mathf.Lerp(0.03f, 0.08f, age) * scale;
                    element.style.width = size;
                    element.style.height = size;
                    SetRadius(element, size * 0.5f);
                    element.style.left = px - size * 0.5f - age * runnerWidth * 0.15f;
                    element.style.bottom = height * RunnerBottom - size * 0.25f + age * height * rise;
                    element.style.opacity = 0.75f * (1f - age);
                }

                yield return null;
            }

            _running = null;
            Release();
        }

        // ---- ジャケッチのノイズ ----

        private IEnumerator NoiseRoutine()
        {
            if (_snapshot == null)
            {
                yield break;
            }

            var (width, height) = Size();
            var bandHeight = height / NoiseBands;
            var bands = new List<(VisualElement band, VisualElement image, float vanish)>();
            for (var i = 0; i < NoiseBands; i++)
            {
                var band = Absolute();
                band.style.left = 0;
                band.style.top = i * bandHeight;
                band.style.width = width;
                band.style.height = bandHeight + 1f;
                band.style.overflow = Overflow.Hidden;
                var image = Absolute();
                image.style.left = 0;
                image.style.top = -i * bandHeight;
                image.style.width = width;
                image.style.height = height;
                image.style.backgroundImage = new StyleBackground(_snapshot);
                Stretch(image);
                band.Add(image);
                Add(band);
                bands.Add((band, image, Random.Range(0.35f, 0.9f) * NoiseSeconds));
            }

            _still.style.display = DisplayStyle.None;

            // 画面全体の青いチカチカと、走る細い線
            var flash = Absolute();
            flash.style.left = 0;
            flash.style.top = 0;
            flash.style.right = 0;
            flash.style.bottom = 0;
            flash.style.backgroundColor = NoiseBlue;
            Add(flash);
            var streaks = new List<VisualElement>();
            for (var i = 0; i < 5; i++)
            {
                var streak = Absolute();
                streak.style.left = 0;
                streak.style.right = 0;
                streak.style.backgroundColor = new Color(0.75f, 0.9f, 1f);
                Add(streak);
                streaks.Add(streak);
            }

            var elapsed = 0f;
            var nextJitter = 0f;
            while (elapsed < NoiseSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / NoiseSeconds);

                // 乱れはぱっと強くなって、最後に少し落ち着く
                var strength = t < 0.25f ? t / 0.25f : Mathf.Lerp(1f, 0.6f, (t - 0.25f) / 0.75f);
                if (elapsed >= nextJitter)
                {
                    nextJitter = elapsed + 0.045f;
                    foreach (var (band, image, vanish) in bands)
                    {
                        var left = elapsed >= vanish;
                        var blinking = !left && vanish - elapsed < 0.12f && Random.value < 0.5f;
                        band.style.display = left || blinking ? DisplayStyle.None : DisplayStyle.Flex;
                        var shift = Random.value < 0.6f ? Random.Range(-1f, 1f) * width * 0.08f * strength : 0f;
                        band.style.left = shift;
                        image.style.unityBackgroundImageTintColor = Random.value < 0.35f * strength
                            ? Color.Lerp(Color.white, NoiseBlue, 0.7f)
                            : Color.white;
                    }

                    flash.style.opacity = Random.value < 0.5f ? Random.Range(0.05f, 0.28f) * strength : 0f;
                    foreach (var streak in streaks)
                    {
                        var on = Random.value < 0.6f * strength;
                        streak.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
                        streak.style.top = Random.Range(0f, height);
                        streak.style.height = Random.Range(2f, 6f);
                        streak.style.opacity = Random.Range(0.4f, 0.9f);
                    }
                }

                yield return null;
            }

            _running = null;
            Release();
        }

        // ---- 部品 ----

        private void Awake()
        {
            Bind();
        }

        private void OnDestroy()
        {
            if (_snapshot != null)
            {
                Destroy(_snapshot);
                _snapshot = null;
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
            _root = new VisualElement { name = "scene-transition" };
            _root.style.position = Position.Absolute;
            _root.style.left = 0;
            _root.style.top = 0;
            _root.style.right = 0;
            _root.style.bottom = 0;
            _root.style.overflow = Overflow.Hidden;

            // 転換のあいだは、下の画面をクリックできないようにする
            _root.pickingMode = PickingMode.Position;
            _root.style.display = DisplayStyle.None;
            root.Add(_root);

            _still = new VisualElement { pickingMode = PickingMode.Ignore };
            _still.style.position = Position.Absolute;
            _still.style.left = 0;
            _still.style.top = 0;
            _still.style.right = 0;
            _still.style.bottom = 0;
            Stretch(_still);
            _still.style.display = DisplayStyle.None;
            _root.Add(_still);
        }

        private (float width, float height) Size()
        {
            var width = _root.resolvedStyle.width;
            var height = _root.resolvedStyle.height;
            if (float.IsNaN(width) || float.IsNaN(height) || width <= 0f || height <= 0f)
            {
                height = 1080f;
                width = Screen.height > 0 ? height * Screen.width / Screen.height : 1920f;
            }

            return (width, height);
        }

        private void Add(VisualElement element)
        {
            _root.Add(element);
            _parts.Add(element);
        }

        private void ClearParts()
        {
            foreach (var part in _parts)
            {
                part.RemoveFromHierarchy();
            }

            _parts.Clear();
        }

        private static VisualElement Absolute()
        {
            var element = new VisualElement { pickingMode = PickingMode.Ignore };
            element.style.position = Position.Absolute;
            return element;
        }

        private static void Stretch(VisualElement element)
        {
            element.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
            element.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Center);
            element.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
        }

        private static void SetRadius(VisualElement element, float radius)
        {
            element.style.borderTopLeftRadius = radius;
            element.style.borderTopRightRadius = radius;
            element.style.borderBottomLeftRadius = radius;
            element.style.borderBottomRightRadius = radius;
        }
    }
}

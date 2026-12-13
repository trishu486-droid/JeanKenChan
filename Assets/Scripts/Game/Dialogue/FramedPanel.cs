using System.Collections;
using JeanKenChan.Game.Jakecchi;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 白い縁の枠（寝る場面・ジムの特訓・LIME のスマホ）。墨の細いふち → 白い縁 → 中身、右下に墨の影。
    /// 中身は <see cref="Content"/> に足す（はみ出しは切る）。位置と大きさは 1920x1080 の画面で決める。
    ///   - <see cref="Landscape"/>：横 4:3。画面の高さの 35% を中心に、幅は画面の 44%（下の会話の欄と、影まで重ならない。2026-12-09 に 40% から上げた）
    ///   - <see cref="Portrait"/>：縦 3:4。上から 5%、高さは画面の 64%（LIME のスマホ）
    /// 出し入れは <see cref="PopIn"/>（ポンと出る）と <see cref="PopOut"/>（小さくなって消える）。
    /// </summary>
    public sealed class FramedPanel
    {
        private const float ScreenWidth = 1920f;
        private const float ScreenHeight = 1080f;

        /// <summary>白い縁の太さ（画面幅の 0.55%）。</summary>
        public const float WhiteBorder = ScreenWidth * 0.0055f;

        /// <summary>外側の墨のふちの太さ（画面幅の 0.3%）。</summary>
        public const float InkOutline = ScreenWidth * 0.003f;

        /// <summary>右下の影のずれ（画面幅の 1.1%）。</summary>
        public const float ShadowOffset = ScreenWidth * 0.011f;

        public const float PopInSeconds = 0.22f;
        public const float PopOutSeconds = 0.2f;

        private static readonly Color Ink = new Color(29 / 255f, 26 / 255f, 36 / 255f);

        private FramedPanel(float width, float height)
        {
            Width = width;
            Height = height;
            Root = new VisualElement { pickingMode = PickingMode.Ignore };
            Root.style.position = Position.Absolute;
            Root.style.width = width;
            Root.style.height = height;

            var shadow = new VisualElement { pickingMode = PickingMode.Ignore };
            shadow.style.position = Position.Absolute;
            shadow.style.left = ShadowOffset;
            shadow.style.top = ShadowOffset;
            shadow.style.width = width + InkOutline;
            shadow.style.height = height + InkOutline;
            shadow.style.backgroundColor = Ink;
            Root.Add(shadow);

            var outline = new VisualElement { pickingMode = PickingMode.Ignore };
            outline.style.position = Position.Absolute;
            outline.style.left = 0;
            outline.style.top = 0;
            outline.style.right = 0;
            outline.style.bottom = 0;
            SetBorder(outline, InkOutline, Ink);
            Root.Add(outline);

            Content = new VisualElement { pickingMode = PickingMode.Ignore };
            Content.style.flexGrow = 1;
            Content.style.overflow = Overflow.Hidden;
            Content.style.backgroundColor = Ink;
            SetBorder(Content, WhiteBorder, Color.white);
            outline.Add(Content);

            Root.style.display = DisplayStyle.None;
        }

        /// <summary>枠ぜんたい（画面に足すもの）。</summary>
        public VisualElement Root { get; }

        /// <summary>白い縁の内側。絵や中身はここに足す。</summary>
        public VisualElement Content { get; }

        /// <summary>白い縁の内側の大きさ（px）。</summary>
        public float InnerWidth => Width - 2f * (InkOutline + WhiteBorder);

        public float InnerHeight => Height - 2f * (InkOutline + WhiteBorder);

        public float Width { get; }

        public float Height { get; }

        public bool IsShowing => Root.resolvedStyle.display != DisplayStyle.None && Root.style.display != DisplayStyle.None;

        /// <summary>横 4:3。画面の高さの 35% を中心に、幅は画面の 44%（寝る場面・ジム・休む）。</summary>
        public static FramedPanel Landscape()
        {
            var width = Mathf.Round(ScreenWidth * 0.44f);
            var panel = new FramedPanel(width, Mathf.Round(width * 3f / 4f));
            panel.Root.style.left = new Length(50, LengthUnit.Percent);
            panel.Root.style.top = new Length(35, LengthUnit.Percent);
            panel.Root.style.marginLeft = -panel.Width / 2f;
            panel.Root.style.marginTop = -panel.Height / 2f;
            return panel;
        }

        /// <summary>縦 3:4。上から 5%、高さは画面の 64%（LIME のスマホ）。</summary>
        public static FramedPanel Portrait()
        {
            var height = Mathf.Round(ScreenHeight * 0.64f);
            var panel = new FramedPanel(Mathf.Round(height * 3f / 4f), height);
            panel.Root.style.left = new Length(50, LengthUnit.Percent);
            panel.Root.style.top = new Length(5, LengthUnit.Percent);
            panel.Root.style.marginLeft = -panel.Width / 2f;
            return panel;
        }

        /// <summary>すぐに隠す。</summary>
        public void Hide()
        {
            Root.style.display = DisplayStyle.None;
            Root.style.opacity = 1f;
            Root.style.scale = Scale.None();
        }

        /// <summary>出しはじめる（<see cref="SetPopIn"/> を 0 にした形で出す）。</summary>
        public void Show()
        {
            Root.style.display = DisplayStyle.Flex;
            SetPopIn(0f);
        }

        /// <summary>ポンと出る途中の形（0〜1）。不透明度 0→1、大きさ 0.85 → 1.03 → 1。</summary>
        public void SetPopIn(float t)
        {
            t = Mathf.Clamp01(t);
            var scale = t < 0.7f ? Mathf.Lerp(0.85f, 1.03f, t / 0.7f) : Mathf.Lerp(1.03f, 1f, (t - 0.7f) / 0.3f);
            Root.style.opacity = Mathf.Clamp01(t / 0.7f);
            Root.style.scale = new Scale(new Vector3(scale, scale, 1f));
        }

        /// <summary>消える途中の形（0〜1）。大きさ 1 → 0.9、不透明度 1 → 0。</summary>
        public void SetPopOut(float t)
        {
            t = Mathf.Clamp01(t);
            var scale = Mathf.Lerp(1f, 0.9f, t);
            Root.style.opacity = 1f - t;
            Root.style.scale = new Scale(new Vector3(scale, scale, 1f));
        }

        public IEnumerator PopIn()
        {
            Show();
            for (var t = 0f; t < PopInSeconds; t += Time.unscaledDeltaTime)
            {
                SetPopIn(t / PopInSeconds);
                yield return null;
            }

            SetPopIn(1f);
        }

        public IEnumerator PopOut()
        {
            for (var t = 0f; t < PopOutSeconds; t += Time.unscaledDeltaTime)
            {
                SetPopOut(t / PopOutSeconds);
                yield return null;
            }

            Hide();
        }

        /// <summary>中身いっぱいに広げる絵の層（背景など）。</summary>
        public static VisualElement FillLayer(BackgroundSizeType size = BackgroundSizeType.Cover)
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.style.position = Position.Absolute;
            layer.style.left = 0;
            layer.style.top = 0;
            layer.style.right = 0;
            layer.style.bottom = 0;
            layer.style.backgroundSize = new BackgroundSize(size);
            return layer;
        }

        private static void SetBorder(VisualElement element, float width, Color color)
        {
            element.style.borderTopWidth = width;
            element.style.borderBottomWidth = width;
            element.style.borderLeftWidth = width;
            element.style.borderRightWidth = width;
            element.style.borderTopColor = color;
            element.style.borderBottomColor = color;
            element.style.borderLeftColor = color;
            element.style.borderRightColor = color;
        }
    }

    /// <summary>
    /// 会話の欄と同じ見た目の文の欄（墨色のゆるいななめの板に黒のふちと右下の影、クリーム色の文字）。
    /// 会話画面の外（日付が変わる演出など）で、会話の欄と同じ位置に出すときに使う。文字の大きさとフォントは USS の class で決める。
    /// </summary>
    public static class InkWindow
    {
        public static VisualElement Create(string text, string windowClass, string textClass, out Label label)
        {
            var window = new VisualElement { pickingMode = PickingMode.Ignore };
            window.AddToClassList(windowClass);
            window.style.position = Position.Absolute;
            window.style.left = 140;
            window.style.right = 140;
            window.style.bottom = 40;
            window.style.height = 270;
            window.style.paddingTop = 48;
            window.style.paddingLeft = 76;
            window.style.paddingRight = 70;
            window.style.overflow = Overflow.Visible;

            var back = new JkShape
            {
                Slant = 0.06f,
                FillA = new Color(26 / 255f, 24 / 255f, 34 / 255f, 0.94f),
                FillB = new Color(26 / 255f, 24 / 255f, 34 / 255f, 0.94f),
                Border = new Color(21 / 255f, 20 / 255f, 27 / 255f),
                BorderWidth = 5,
                ShadowOffset = new Vector2(10, 10),
                ShadowColor = new Color(0, 0, 0, 0.55f),
                pickingMode = PickingMode.Ignore,
            };
            back.style.position = Position.Absolute;
            back.style.left = 0;
            back.style.top = 0;
            back.style.right = 0;
            back.style.bottom = 0;
            window.Add(back);

            label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(textClass);
            window.Add(label);
            return window;
        }
    }
}

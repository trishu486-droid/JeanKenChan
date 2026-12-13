using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Jakecchi
{
    /// <summary>
    /// ジャケッチの画面で使う、ななめに切った形（平行四辺形）。USS では要素をななめにできないので、絵は自分で描く。
    /// 中に入れた子（文字やアイコン）はななめにならない。
    ///
    /// 描くもの（下から順）: ずらした影（Shadow）→ 光（Glow）→ ふち（Border）→ 塗り（Fill）→ 左の色のブロック（Block、しま模様つきも）
    ///   → ブロックの絵（BlockImage）→ ブロックの右の区切り線（Divider）→ 左の細い線（Accent）
    /// 形は要素の四角にぴったり入る：左下 (0, 高さ)、左上 (ずれ, 0)、右上 (幅, 0)、右下 (幅 - ずれ, 高さ)。ずれ = 高さ × Slant。
    /// </summary>
    public class JkShape : VisualElement
    {
        /// <summary>ななめの度合い（高さ 1 あたり、上の辺が右へずれる量）。tan(14°) ぐらい。</summary>
        public const float DefaultSlant = 0.25f;

        public float Slant = DefaultSlant;
        public Color FillA = Color.clear;
        public Color FillB = Color.clear;

        /// <summary>true なら塗りの色を上（FillA）から下（FillB）へ変える。false なら左から右へ。</summary>
        public bool VerticalFill;

        public Color Border = Color.clear;
        public float BorderWidth;

        /// <summary>左の色のブロックの見える幅（0 なら描かない）。</summary>
        public float BlockWidth;

        public Color BlockA = Color.clear;
        public Color BlockB = Color.clear;
        public bool BlockStripes;

        /// <summary>左の細い線の幅（0 なら描かない）。</summary>
        public float AccentWidth;

        public Color Accent = Color.clear;
        public Color Glow = Color.clear;
        public float GlowSize;

        /// <summary>右下にずらした影（マンガ風）。ShadowColor が透明なら描かない。</summary>
        public Vector2 ShadowOffset;

        public Color ShadowColor = Color.clear;

        /// <summary>左のブロックに貼る絵（ブロックいっぱいに、はみ出す分は切る）。null なら貼らない。</summary>
        public Texture BlockImage;

        /// <summary>ブロックの右の区切り線の幅（0 なら描かない）。</summary>
        public float DividerWidth;

        public Color Divider = Color.clear;

        /// <summary>
        /// 描く色の明るさにかける数（1 ならそのまま）。ジャケッチの案内で、やってほしいところ以外を暗くするのに使う。
        /// 半透明の幕を上に重ねる形は、この画面では暗く描かれなかった（2026-12-09）ので、色そのものを暗くする。
        /// </summary>
        public float Dim = 1f;

        private readonly List<Vertex> _vertices = new List<Vertex>();
        private readonly List<ushort> _indices = new List<ushort>();

        public JkShape()
        {
            generateVisualContent += OnGenerate;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
        }

        /// <summary>色などを変えたあとに呼ぶ。</summary>
        public void Redraw()
        {
            MarkDirtyRepaint();
        }

        /// <summary>この形の、高さ y でのいちばん左の x。</summary>
        public float LeftEdgeAt(float y)
        {
            return (layout.height - y) * Slant;
        }

        private void OnGenerate(MeshGenerationContext context)
        {
            var width = layout.width;
            var height = layout.height;
            if (float.IsNaN(width) || float.IsNaN(height) || width <= 0 || height <= 0)
            {
                return;
            }

            _vertices.Clear();
            _indices.Clear();
            Draw(width, height);
            Flush(context, null);

            if (BlockImage != null && BlockWidth > 0)
            {
                DrawBlockImage(width, height);
                Flush(context, BlockImage);
            }

            DrawOverlay(width, height);
            Flush(context, null);
        }

        private void Flush(MeshGenerationContext context, Texture texture)
        {
            if (_vertices.Count > 0)
            {
                if (Dim < 1f)
                {
                    for (var i = 0; i < _vertices.Count; i++)
                    {
                        var vertex = _vertices[i];
                        var tint = vertex.tint;
                        vertex.tint = new Color32((byte)(tint.r * Dim), (byte)(tint.g * Dim), (byte)(tint.b * Dim), tint.a);
                        _vertices[i] = vertex;
                    }
                }

                var mesh = texture != null
                    ? context.Allocate(_vertices.Count, _indices.Count, texture)
                    : context.Allocate(_vertices.Count, _indices.Count);
                mesh.SetAllVertices(_vertices.ToArray());
                mesh.SetAllIndices(_indices.ToArray());
            }

            _vertices.Clear();
            _indices.Clear();
        }

        private float Inset => BorderWidth > 0 && Border.a > 0 ? BorderWidth : 0f;

        /// <summary>ブロックの絵。ブロックを囲む四角いっぱいに（縦横の比は変えずに）貼って、ななめの形で切る。</summary>
        private void DrawBlockImage(float width, float height)
        {
            var inset = Inset;
            var top = inset;
            var bottom = height - inset;
            var shift = (bottom - top) * Slant;
            var x0 = inset;
            var x1 = inset + BlockWidth + shift;
            var boxWidth = x1 - x0;
            var boxHeight = bottom - top;
            var imageAspect = BlockImage.height > 0 ? (float)BlockImage.width / BlockImage.height : 1f;
            var boxAspect = boxHeight > 0 ? boxWidth / boxHeight : 1f;
            float u0 = 0, u1 = 1, v0 = 0, v1 = 1;
            if (boxAspect > imageAspect)
            {
                var visible = imageAspect / boxAspect;
                v0 = 0.5f - visible / 2f;
                v1 = 0.5f + visible / 2f;
            }
            else
            {
                var visible = boxAspect / imageAspect;
                u0 = 0.5f - visible / 2f;
                u1 = 0.5f + visible / 2f;
            }

            Vector2 Uv(Vector2 p) => new Vector2(Mathf.Lerp(u0, u1, (p.x - x0) / boxWidth), Mathf.Lerp(v1, v0, (p.y - top) / boxHeight));
            var tl = new Vector2(x0 + shift, top);
            var tr = new Vector2(x1, top);
            var br = new Vector2(x1 - shift, bottom);
            var bl = new Vector2(x0, bottom);
            QuadUv(tl, tr, br, bl, Uv(tl), Uv(tr), Uv(br), Uv(bl));
        }

        /// <summary>絵より上に描くもの（区切り線と、左の細い線）。</summary>
        protected virtual void DrawOverlay(float width, float height)
        {
            var inset = Inset;
            var top = inset;
            var bottom = height - inset;
            var slant = (bottom - top) * Slant;
            if (BlockWidth > 0 && DividerWidth > 0 && Divider.a > 0)
            {
                var x = inset + BlockWidth;
                Para(x, top, x + DividerWidth + slant, bottom, Divider, Divider);
            }

            if (AccentWidth > 0 && Accent.a > 0)
            {
                Para(inset, top, inset + AccentWidth + slant, bottom, Accent, Accent);
            }
        }

        /// <summary>描く中身。派生した形はここを書きかえる。</summary>
        protected virtual void Draw(float width, float height)
        {
            if (ShadowColor.a > 0)
            {
                Para(ShadowOffset.x, ShadowOffset.y, width + ShadowOffset.x, height + ShadowOffset.y, ShadowColor, ShadowColor);
            }

            if (GlowSize > 0 && Glow.a > 0)
            {
                // 形のふちから外へ、だんだん透明になる帯を4辺に描いて、ぼんやり光らせる
                var g = GlowSize;
                var s = height * Slant;
                var clear = Glow;
                clear.a = 0;
                var inTL = new Vector2(s, 0);
                var inTR = new Vector2(width, 0);
                var inBR = new Vector2(width - s, height);
                var inBL = new Vector2(0, height);
                var outTL = new Vector2(s - g, -g);
                var outTR = new Vector2(width + g, -g);
                var outBR = new Vector2(width - s + g, height + g);
                var outBL = new Vector2(-g, height + g);
                Quad(outTL, outTR, inTR, inTL, clear, clear, Glow, Glow);
                Quad(inTR, outTR, outBR, inBR, Glow, clear, clear, Glow);
                Quad(inBL, inBR, outBR, outBL, Glow, Glow, clear, clear);
                Quad(outTL, inTL, inBL, outBL, clear, Glow, Glow, clear);
            }

            var inset = 0f;
            if (BorderWidth > 0 && Border.a > 0)
            {
                Para(0, 0, width, height, Border, Border);
                inset = BorderWidth;
            }

            var top = inset;
            var bottom = height - inset;
            var slant = (bottom - top) * Slant;
            if (FillA.a > 0 || FillB.a > 0)
            {
                Para(inset, top, width - inset, bottom, FillA, FillB, VerticalFill);
            }

            if (BlockWidth > 0)
            {
                var right = inset + BlockWidth + slant;
                Para(inset, top, right, bottom, BlockA, BlockB);
                if (BlockStripes)
                {
                    var stripe = new Color(1, 1, 1, 0.18f);
                    for (var x = inset + 10; x + 6 + slant <= right; x += 22)
                    {
                        Para(x, top, x + 6 + slant, bottom, stripe, stripe);
                    }
                }
            }

        }

        /// <summary>四角 (x0, y0)-(x1, y1) に入る平行四辺形を描く。見える幅は (x1 - x0) - ずれ。</summary>
        protected void Para(float x0, float y0, float x1, float y1, Color a, Color b, bool vertical = false)
        {
            var shift = (y1 - y0) * Slant;
            var topLeft = new Vector2(x0 + shift, y0);
            var topRight = new Vector2(x1, y0);
            var bottomRight = new Vector2(x1 - shift, y1);
            var bottomLeft = new Vector2(x0, y1);
            if (vertical)
            {
                Quad(topLeft, topRight, bottomRight, bottomLeft, a, a, b, b);
            }
            else
            {
                Quad(topLeft, topRight, bottomRight, bottomLeft, a, b, b, a);
            }
        }

        /// <summary>4つの点（時計回り：左上・右上・右下・左下）で四角形を描く。色は点ごと。</summary>
        protected void Quad(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Color c0, Color c1, Color c2, Color c3)
        {
            if (_vertices.Count + 4 > ushort.MaxValue)
            {
                return;
            }

            var start = (ushort)_vertices.Count;
            _vertices.Add(MakeVertex(p0, c0));
            _vertices.Add(MakeVertex(p1, c1));
            _vertices.Add(MakeVertex(p2, c2));
            _vertices.Add(MakeVertex(p3, c3));
            _indices.Add(start);
            _indices.Add((ushort)(start + 1));
            _indices.Add((ushort)(start + 2));
            _indices.Add(start);
            _indices.Add((ushort)(start + 2));
            _indices.Add((ushort)(start + 3));
        }

        /// <summary>絵を貼る四角形（時計回り：左上・右上・右下・左下）。uv は絵の中の位置（0〜1、左下が 0,0）。</summary>
        protected void QuadUv(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 uv0, Vector2 uv1, Vector2 uv2, Vector2 uv3)
        {
            if (_vertices.Count + 4 > ushort.MaxValue)
            {
                return;
            }

            var start = (ushort)_vertices.Count;
            _vertices.Add(new Vertex { position = new Vector3(p0.x, p0.y, Vertex.nearZ), tint = Color.white, uv = uv0 });
            _vertices.Add(new Vertex { position = new Vector3(p1.x, p1.y, Vertex.nearZ), tint = Color.white, uv = uv1 });
            _vertices.Add(new Vertex { position = new Vector3(p2.x, p2.y, Vertex.nearZ), tint = Color.white, uv = uv2 });
            _vertices.Add(new Vertex { position = new Vector3(p3.x, p3.y, Vertex.nearZ), tint = Color.white, uv = uv3 });
            _indices.Add(start);
            _indices.Add((ushort)(start + 1));
            _indices.Add((ushort)(start + 2));
            _indices.Add(start);
            _indices.Add((ushort)(start + 2));
            _indices.Add((ushort)(start + 3));
        }

        /// <summary>太さのある線。</summary>
        protected void Line(Vector2 from, Vector2 to, float thickness, Color color)
        {
            var direction = (to - from).normalized;
            var normal = new Vector2(-direction.y, direction.x) * (thickness / 2f);
            Quad(from + normal, to + normal, to - normal, from - normal, color, color, color, color);
        }

        /// <summary>中心から外へ色が変わる、つぶれた円（楕円）。</summary>
        protected void Ellipse(Vector2 center, Vector2 radius, Color inner, Color outer, int segments = 48)
        {
            if (_vertices.Count + segments + 1 > ushort.MaxValue)
            {
                return;
            }

            var start = (ushort)_vertices.Count;
            _vertices.Add(MakeVertex(center, inner));
            for (var i = 0; i < segments; i++)
            {
                var angle = i * Mathf.PI * 2f / segments;
                _vertices.Add(MakeVertex(center + new Vector2(Mathf.Cos(angle) * radius.x, Mathf.Sin(angle) * radius.y), outer));
            }

            for (var i = 0; i < segments; i++)
            {
                _indices.Add(start);
                _indices.Add((ushort)(start + 1 + i));
                _indices.Add((ushort)(start + 1 + (i + 1) % segments));
            }
        }

        private static Vertex MakeVertex(Vector2 position, Color color)
        {
            return new Vertex
            {
                position = new Vector3(position.x, position.y, Vertex.nearZ),
                tint = color,
            };
        }
    }

    /// <summary>メモリのマス目（ななめのマスを並べる）。使っている分＝水色、セットしたら空く分＝琥珀色、増えて上限を超える分＝赤。</summary>
    public sealed class JkCells : JkShape
    {
        public int Count = 1;
        public int Used;
        public int After = -1;

        public static readonly Color Lit = new Color32(143, 245, 228, 255);
        public static readonly Color Dark = new Color32(143, 245, 228, 26);
        public static readonly Color Amber = new Color32(255, 191, 77, 255);
        public static readonly Color Over = new Color32(255, 95, 109, 255);

        protected override void Draw(float width, float height)
        {
            var count = Mathf.Max(1, Count);
            const float Gap = 3f;
            var shift = height * Slant;
            var cell = Mathf.Max(1f, (width - shift - Gap * (count - 1)) / count);
            var after = After < 0 ? Used : After;
            for (var i = 0; i < count; i++)
            {
                Color color;
                if (i < Mathf.Min(Used, after))
                {
                    color = Lit;
                }
                else if (i < Used)
                {
                    color = Amber; // セットしたら空く
                }
                else if (i < after)
                {
                    color = Over; // セットしたら増える
                }
                else
                {
                    color = Dark;
                }

                var x = i * (cell + Gap);
                Para(x, 0, x + cell + shift, height, color, color);
            }
        }
    }

    /// <summary>一覧のスクロールの印（ななめの細い線）。Start と Size は 0〜1（見えている範囲の位置と長さ）。</summary>
    public sealed class JkScrollBar : JkShape
    {
        public float Start;
        public float Size = 1;
        public float LineWidth = 6;

        private static readonly Color Track = new Color32(143, 245, 228, 31);
        private static readonly Color Thumb = new Color32(143, 245, 228, 255);

        public JkScrollBar()
        {
            pickingMode = PickingMode.Ignore;
        }

        protected override void Draw(float width, float height)
        {
            Segment(0, height, height, Track);
            var y0 = Mathf.Clamp01(Start) * height;
            var y1 = Mathf.Clamp01(Start + Size) * height;
            if (y1 > y0)
            {
                Segment(y0, y1, height, Thumb);
            }
        }

        private void Segment(float y0, float y1, float height, Color color)
        {
            // 全体の左のふちは、下の端で 0、上へ行くほど右へずれる
            var left = (height - y1) * Slant;
            Para(left, y0, left + LineWidth + (y1 - y0) * Slant, y1, color, color);
        }
    }

    /// <summary>
    /// ジャケッチの画面の背景：濃い青緑のグラデーション、真ん中の光、液晶の点の網目、右の文字盤の目盛り、すみの回路の線。
    /// 座標は 1920x1080 の見本（DevTools/Mockups/jakecchi_big/style6_slots.html）に合わせて、大きさに合わせて伸ばす。
    /// </summary>
    public sealed class JkBackdrop : JkShape
    {
        private static readonly Color Cyan = new Color32(143, 245, 228, 255);

        public JkBackdrop()
        {
            pickingMode = PickingMode.Ignore;
        }

        protected override void Draw(float width, float height)
        {
            var sx = width / 1920f;
            var sy = height / 1080f;
            Vector2 P(float x, float y) => new Vector2(x * sx, y * sy);

            // 上から下へのグラデーション
            var top = new Color32(20, 53, 63, 255);
            var middle = new Color32(12, 36, 43, 255);
            var bottom = new Color32(6, 21, 26, 255);
            var mid = height * 0.45f;
            Quad(new Vector2(0, 0), new Vector2(width, 0), new Vector2(width, mid), new Vector2(0, mid), top, top, middle, middle);
            Quad(new Vector2(0, mid), new Vector2(width, mid), new Vector2(width, height), new Vector2(0, height), middle, middle, bottom, bottom);

            // 真ん中の光
            Ellipse(P(960, 497), new Vector2(650 * sx, 450 * sy), new Color(80 / 255f, 230 / 255f, 205 / 255f, 0.16f), new Color(80 / 255f, 230 / 255f, 205 / 255f, 0f));

            // 液晶の点の網目（真ん中ほど濃い）
            const float Step = 16f;
            var center = new Vector2(width * 0.5f, height * 0.45f);
            var reach = Mathf.Max(width, height) * 0.75f;
            for (var y = Step / 2; y < height; y += Step)
            {
                for (var x = Step / 2; x < width; x += Step)
                {
                    var fade = Mathf.Lerp(0.9f, 0.25f, Mathf.Clamp01(Vector2.Distance(new Vector2(x, y), center) / reach));
                    var dot = Cyan;
                    dot.a = 0.11f * fade;
                    Quad(new Vector2(x - 1.5f, y - 1.5f), new Vector2(x + 1.5f, y - 1.5f), new Vector2(x + 1.5f, y + 1.5f), new Vector2(x - 1.5f, y + 1.5f), dot, dot, dot, dot);
                }
            }

            // 文字盤（右の手の絵のうしろ）
            var dial = P(1600, 470);
            var tick = Cyan;
            tick.a = 0.16f;
            for (var i = 0; i < 60; i++)
            {
                var angle = i * Mathf.PI / 30f;
                var big = i % 5 == 0;
                var direction = new Vector2(Mathf.Sin(angle), -Mathf.Cos(angle));
                var r1 = (big ? 318f : 330f) * sy;
                var r2 = 345f * sy;
                Line(dial + direction * r1, dial + direction * r2, big ? 5f : 2f, tick);
            }

            DashedCircle(dial, 290 * sy, tick);
            var faint = Cyan;
            faint.a = 0.08f;
            Arc(dial, 370 * sy, 0, 360, 2f, faint);
            Arc(dial, 370 * sy, 180, 270, 6f, new Color(1f, 191 / 255f, 77 / 255f, 0.22f));

            // 回路の線（すみ）
            var wire = Cyan;
            wire.a = 0.13f;
            Path(wire, P(0, 930), P(180, 930), P(210, 905), P(400, 905));
            Dot(P(406, 905), 7, wire);
            Path(wire, P(0, 975), P(260, 975), P(290, 950), P(560, 950), P(600, 915), P(700, 915));
            Dot(P(706, 915), 7, wire);
            Path(wire, P(1240, 0), P(1240, 40), P(1280, 80), P(1500, 80));
            Dot(P(1506, 80), 7, wire);
            Path(wire, P(720, 0), P(720, 30), P(760, 70), P(980, 70));
            Dot(P(986, 70), 7, wire);
        }

        private void Path(Color color, params Vector2[] points)
        {
            for (var i = 0; i < points.Length - 1; i++)
            {
                Line(points[i], points[i + 1], 3f, color);
            }
        }

        private void Dot(Vector2 center, float radius, Color color)
        {
            Arc(center, radius, 0, 360, 3f, color, 16);
        }

        private void Arc(Vector2 center, float radius, float fromDegrees, float toDegrees, float thickness, Color color, int segments = 96)
        {
            var count = Mathf.Max(2, Mathf.CeilToInt(segments * (toDegrees - fromDegrees) / 360f));
            for (var i = 0; i < count; i++)
            {
                var a0 = Mathf.Deg2Rad * Mathf.Lerp(fromDegrees, toDegrees, (float)i / count);
                var a1 = Mathf.Deg2Rad * Mathf.Lerp(fromDegrees, toDegrees, (float)(i + 1) / count);
                Line(center + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * radius, center + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * radius, thickness, color);
            }
        }

        private void DashedCircle(Vector2 center, float radius, Color color)
        {
            const int Dashes = 72;
            for (var i = 0; i < Dashes; i++)
            {
                var a0 = i * Mathf.PI * 2f / Dashes;
                var a1 = a0 + Mathf.PI * 2f / Dashes * 0.3f;
                Line(center + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * radius, center + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * radius, 2f, color);
            }
        }
    }
}

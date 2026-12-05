# Gemini で描いてもらったアイコンの一覧（gemini_icons.jpg）から、色のカードを除いて、絵だけを1つずつ切り抜く。
# 使い方: powershell -NoProfile -File cut_icons.ps1 -In gemini_icons.jpg -OutDir <出力先>
# 並び順は make_icons.js の ICONS と同じ（上の段から 8・8・6）。
# アーツの枠の3つ（gemini_arts.jpg、左からメイン・サブ・スペシャル）は:
#   powershell -NoProfile -File cut_icons.ps1 -In gemini_arts.jpg -OutDir <出力先> -Names "arts_main,arts_sub,arts_special" -Span 0.94 -Shadow 20
param(
    [string]$In = "$PSScriptRoot\gemini_icons.jpg",
    [string]$OutDir = "$PSScriptRoot\cut",
    [int]$Size = 256,
    [double]$Span = 0.84,  # カード（影を除く）の幅に対する、切り抜く四角の大きさ
    [int]$Shadow = 14,     # カードの右下の影の幅（ピクセル）
    [string]$Names = ""    # 切り抜く絵の名前（カンマ区切り、上の段の左から）。空なら22個のボタンのアイコン
)

$ids = @('story','zukan','netbattle','settings','quit','continue','newgame','cancel',
         'volume','display','back','erase','ok','goout','jakecchi','status',
         'affection','lime','save','fight','log','flee')
if ($Names -ne "") { $ids = $Names.Split(',') }

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class IconCutter
{
    // 0 = 白い地・クリーム（絵の中身）, 1 = 黒い線, 2 = それ以外（カードの色）
    static int Kind(byte r, byte g, byte b)
    {
        int max = Math.Max(r, Math.Max(g, b));
        if (max < 62) return 1;
        if (r >= 180 && g >= 170 && b >= 130 && r - b <= 100 && r - g <= 45) return 0;
        return 2;
    }

    public static List<Rectangle> FindTiles(Bitmap bmp)
    {
        int w = bmp.Width, h = bmp.Height;
        var px = Read(bmp);
        var mark = new bool[w * h];
        var tiles = new List<Rectangle>();
        var stack = new Stack<int>();
        for (int i = 0; i < w * h; i++)
        {
            if (mark[i] || IsPaper(px, i)) continue;
            int minX = w, minY = h, maxX = 0, maxY = 0, count = 0;
            stack.Push(i); mark[i] = true;
            while (stack.Count > 0)
            {
                int p = stack.Pop(); int x = p % w, y = p / w; count++;
                if (x < minX) minX = x; if (x > maxX) maxX = x; if (y < minY) minY = y; if (y > maxY) maxY = y;
                foreach (int q in new[] { p - 1, p + 1, p - w, p + w })
                {
                    if (q < 0 || q >= w * h || mark[q]) continue;
                    if (Math.Abs(q % w - x) > 1) continue;
                    if (IsPaper(px, q)) continue;
                    mark[q] = true; stack.Push(q);
                }
            }
            if (maxX - minX > 150 && maxY - minY > 150) tiles.Add(new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1));
        }
        return tiles;
    }

    static bool IsPaper(byte[] px, int i)
    {
        byte b = px[i * 4], g = px[i * 4 + 1], r = px[i * 4 + 2];
        return Math.Min(r, Math.Min(g, b)) > 205 && Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b)) < 30;
    }

    static byte[] Read(Bitmap bmp)
    {
        var data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var px = new byte[bmp.Width * bmp.Height * 4];
        for (int y = 0; y < bmp.Height; y++) Marshal.Copy(data.Scan0 + y * data.Stride, px, y * bmp.Width * 4, bmp.Width * 4);
        bmp.UnlockBits(data);
        return px;
    }

    // カードの中の絵だけを残した、透明な背景の画像を返す
    public static Bitmap Cut(Bitmap src, Rectangle tile, double span, int size)
    {
        var sub = src.Clone(tile, PixelFormat.Format32bppArgb);
        int w = sub.Width, h = sub.Height, n = w * h;
        var px = Read(sub);
        var kind = new int[n];
        for (int i = 0; i < n; i++) kind[i] = Kind(px[i * 4 + 2], px[i * 4 + 1], px[i * 4]);

        // カードの色（いちばん多い色）
        var hist = new Dictionary<int, int>();
        for (int i = 0; i < n; i++) if (kind[i] == 2) { int k = (px[i * 4 + 2] >> 4) << 8 | (px[i * 4 + 1] >> 4) << 4 | (px[i * 4] >> 4); int c; hist.TryGetValue(k, out c); hist[k] = c + 1; }
        int best = 0, bestCount = -1;
        foreach (var kv in hist) if (kv.Value > bestCount) { best = kv.Key; bestCount = kv.Value; }
        int cr = ((best >> 8) & 15) * 16 + 8, cg = ((best >> 4) & 15) * 16 + 8, cb = (best & 15) * 16 + 8;

        // カードの色につながっている「それ以外」の色を、カードとして消す
        var gone = new bool[n];
        var stack = new Stack<int>();
        for (int i = 0; i < n; i++)
        {
            if (kind[i] != 2) continue;
            int dr = px[i * 4 + 2] - cr, dg = px[i * 4 + 1] - cg, db = px[i * 4] - cb;
            if (dr * dr + dg * dg + db * db < 60 * 60) { gone[i] = true; stack.Push(i); }
        }
        while (stack.Count > 0)
        {
            int p = stack.Pop(); int x = p % w;
            foreach (int q in new[] { p - 1, p + 1, p - w, p + w })
            {
                if (q < 0 || q >= n || gone[q] || kind[q] != 2) continue;
                if (Math.Abs(q % w - x) > 1) continue;
                gone[q] = true; stack.Push(q);
            }
        }

        // 残ったもののかたまり。はしに触れるもの（白い地・カードのふち・影）と、小さい点は消す
        var comp = new int[n];
        for (int i = 0; i < n; i++) comp[i] = -1;
        var keep = new bool[n];
        int id = 0;
        for (int i = 0; i < n; i++)
        {
            if (gone[i] || comp[i] >= 0) continue;
            var members = new List<int>();
            bool edge = false;
            stack.Push(i); comp[i] = id;
            while (stack.Count > 0)
            {
                int p = stack.Pop(); members.Add(p); int x = p % w, y = p / w;
                if (x == 0 || y == 0 || x == w - 1 || y == h - 1) edge = true;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int xx = x + dx, yy = y + dy; if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
                    int q = yy * w + xx; if (gone[q] || comp[q] >= 0) continue;
                    comp[q] = id; stack.Push(q);
                }
            }
            if (!edge && members.Count >= 80) foreach (int p in members) keep[p] = true;
            id++;
        }

        // 絵の真ん中を中心に、決まった大きさで切り出す（どのアイコンも同じ縮尺になる）
        int minX = w, minY = h, maxX = 0, maxY = 0;
        for (int i = 0; i < n; i++) if (keep[i]) { int x = i % w, y = i / w; if (x < minX) minX = x; if (x > maxX) maxX = x; if (y < minY) minY = y; if (y > maxY) maxY = y; }
        int side = (int)(Math.Min(w, h) * span);
        int ox = (minX + maxX) / 2 - side / 2, oy = (minY + maxY) / 2 - side / 2;

        var outPx = new byte[side * side * 4];
        for (int y = 0; y < side; y++) for (int x = 0; x < side; x++)
        {
            int sx = ox + x, sy = oy + y; if (sx < 0 || sy < 0 || sx >= w || sy >= h) continue;
            int s = sy * w + sx, d = (y * side + x) * 4;
            if (keep[s]) { outPx[d] = px[s * 4]; outPx[d + 1] = px[s * 4 + 1]; outPx[d + 2] = px[s * 4 + 2]; outPx[d + 3] = 255; }
            else
            {
                // ふちを1つ分だけ、半分すけた黒でなめらかにする
                bool near = false;
                for (int dy = -1; dy <= 1 && !near; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int xx = sx + dx, yy = sy + dy; if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
                    if (keep[yy * w + xx]) { near = true; break; }
                }
                if (near) { outPx[d] = 27; outPx[d + 1] = 20; outPx[d + 2] = 21; outPx[d + 3] = 130; }
            }
        }
        var big = new Bitmap(side, side, PixelFormat.Format32bppArgb);
        var data = big.LockBits(new Rectangle(0, 0, side, side), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        for (int y = 0; y < side; y++) Marshal.Copy(outPx, y * side * 4, data.Scan0 + y * data.Stride, side * 4);
        big.UnlockBits(data);

        var result = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(result))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.DrawImage(big, new Rectangle(0, 0, size, size));
        }
        big.Dispose(); sub.Dispose();
        return result;
    }
}
"@

New-Item -ItemType Directory -Force $OutDir | Out-Null
$src = [System.Drawing.Bitmap]::FromFile((Resolve-Path $In))
$tiles = [IconCutter]::FindTiles($src)
if ($tiles.Count -ne $ids.Count) { Write-Error ("カードが " + $tiles.Count + " 個見つかった（" + $ids.Count + " 個のはず）"); exit 1 }
# 上の段から、左から順に並べる
$rowH = $tiles[0].Height
$sorted = $tiles | Sort-Object @{ Expression = { [math]::Round($_.Y / $rowH) } }, @{ Expression = { $_.X } }
for ($i = 0; $i -lt $ids.Count; $i++) {
    $t = $sorted[$i]
    # 影（右下）を除いたカードの大きさで切る
    $card = New-Object System.Drawing.Rectangle($t.X, $t.Y, ($t.Width - $Shadow), ($t.Height - $Shadow))
    $img = [IconCutter]::Cut($src, $card, $Span, $Size)
    $img.Save((Join-Path $OutDir ("icon_" + $ids[$i] + ".png")), [System.Drawing.Imaging.ImageFormat]::Png)
    $img.Dispose()
}
$src.Dispose()
Write-Output ("切り抜いた: " + $ids.Count)

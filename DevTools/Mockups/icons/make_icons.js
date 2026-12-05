// 仮のボタン用アイコンを作る（文字を読まなくても、何のボタンか分かるようにするため）。
// 使い方: node make_icons.js  →  icons.html（一覧）と svg/*.svg（1つずつ）を書き出す。
// 絵はあくまで仮。本番は Gemini などで描いてもらい、差しかえる。
const fs = require('fs');
const path = require('path');

const INK = '#15141b';
const CREAM = '#fff4dc';

// 意味ごとの色。黄色は「いま選んでいるもの（カーソル）」なので、意味の色には使わない。
const KINDS = {
  go:      { name: '進む・決める・始める', color: '#ff4d5e' },
  look:    { name: '見る・調べる',         color: '#33b8c4' },
  people:  { name: '人・つながり',         color: '#4cc46a' },
  heart:   { name: '好感度',               color: '#ff7eb6' },
  gear:    { name: '育てる・付けかえる',   color: '#9b72ff' },
  keep:    { name: '残す・つづける',       color: '#4d86ff' },
  setting: { name: '設定',                 color: '#ff9a3c' },
  back:    { name: 'もどる・やめる・終わる', color: '#5c5668' },
};

const S = `stroke="${INK}" stroke-width="6" stroke-linejoin="round" stroke-linecap="round"`;
const F = `fill="${CREAM}" ${S}`;
const N = `fill="none" ${S}`;

function gear(cx, cy, r1, r2, teeth) {
  const pts = [];
  for (let i = 0; i < teeth * 4; i++) {
    const a = (i / (teeth * 4)) * Math.PI * 2;
    const r = (i % 4 < 2) ? r2 : r1;
    pts.push((cx + Math.cos(a) * r).toFixed(1) + ',' + (cy + Math.sin(a) * r).toFixed(1));
  }
  return pts.join(' ');
}

function burst(cx, cy, r1, r2, n, rot = 0) {
  const pts = [];
  for (let i = 0; i < n * 2; i++) {
    const a = rot + (i / (n * 2)) * Math.PI * 2;
    const r = i % 2 ? r1 : r2;
    pts.push((cx + Math.cos(a) * r).toFixed(1) + ',' + (cy + Math.sin(a) * r).toFixed(1));
  }
  return pts.join(' ');
}

// 絵は 100×100 の中に描く
const ICONS = [
  // ---- タイトルのメニュー ----
  { id: 'story', label: 'ストーリー', screen: 'メニュー', kind: 'go', svg: `
    <path d="M50 30 C40 21 22 21 11 26 L11 78 C22 73 40 73 50 81 Z" ${F}/>
    <path d="M50 30 C60 21 78 21 89 26 L89 78 C78 73 60 73 50 81 Z" ${F}/>
    <path d="M20 40 Q31 37 41 41 M20 52 Q31 49 41 53 M59 41 Q69 37 80 40 M59 53 Q69 49 80 52" ${N} stroke-width="4"/>` },
  { id: 'zukan', label: '図鑑', screen: 'メニュー', kind: 'look', svg: `
    <rect x="16" y="18" width="40" height="56" rx="4" ${F} transform="rotate(-10 36 46)"/>
    <rect x="30" y="22" width="40" height="56" rx="4" ${F}/>
    <circle cx="66" cy="64" r="15" ${F}/>
    <path d="M77 75 L89 87" ${N} stroke-width="9"/>
    <path d="M42 36 L58 36 M42 46 L54 46" ${N} stroke-width="4"/>` },
  { id: 'netbattle', label: 'ネット対戦', screen: 'メニュー', kind: 'people', svg: `
    <circle cx="50" cy="50" r="34" ${F}/>
    <ellipse cx="50" cy="50" rx="14" ry="34" ${N} stroke-width="4"/>
    <path d="M17 40 L83 40 M17 60 L83 60" ${N} stroke-width="4"/>
    <polygon points="${burst(80, 22, 7, 15, 6)}" fill="#ff4d5e" ${S} stroke-width="4"/>` },
  { id: 'settings', label: '設定', screen: 'メニュー', kind: 'setting', svg: `
    <polygon points="${gear(50, 50, 27, 37, 8)}" ${F}/>
    <circle cx="50" cy="50" r="11" fill="#ff9a3c" ${S}/>` },
  { id: 'quit', label: 'ゲームを終わる', screen: 'メニュー', kind: 'back', svg: `
    <rect x="16" y="14" width="40" height="72" rx="3" ${F}/>
    <circle cx="46" cy="52" r="3.5" fill="${INK}"/>
    <path d="M52 50 L86 50" ${N} stroke-width="9"/>
    <path d="M72 36 L88 50 L72 64" ${N} stroke-width="9"/>` },
  // ---- ストーリー ----
  { id: 'continue', label: 'つづきから', screen: 'ストーリー', kind: 'keep', svg: `
    <rect x="18" y="14" width="56" height="72" rx="4" ${F}/>
    <path d="M28 30 L62 30 M28 42 L62 42 M28 54 L50 54" ${N} stroke-width="4"/>
    <path d="M58 6 L80 6 L80 46 L69 37 L58 46 Z" fill="#4d86ff" ${S}/>` },
  { id: 'newgame', label: 'はじめから', screen: 'ストーリー', kind: 'go', svg: `
    <path d="M44 10 Q48 40 78 46 Q48 52 44 84 Q40 52 10 46 Q40 40 44 10 Z" ${F}/>
    <path d="M78 64 Q80 74 90 76 Q80 78 78 88 Q76 78 66 76 Q76 74 78 64 Z" ${F} stroke-width="4"/>
    <path d="M76 12 Q77 20 85 21 Q77 22 76 30 Q75 22 67 21 Q75 20 76 12 Z" ${F} stroke-width="4"/>` },
  { id: 'cancel', label: 'やめる', screen: 'たしかめ', kind: 'back', svg: `
    <path d="M24 24 L76 76 M76 24 L24 76" stroke="${INK}" stroke-width="22" stroke-linecap="round"/>
    <path d="M24 24 L76 76 M76 24 L24 76" stroke="${CREAM}" stroke-width="10" stroke-linecap="round"/>` },
  // ---- 設定 ----
  { id: 'volume', label: '曲の音量', screen: '設定', kind: 'setting', svg: `
    <path d="M12 38 L30 38 L52 18 L52 82 L30 62 L12 62 Z" ${F}/>
    <path d="M64 36 Q72 50 64 64 M74 26 Q88 50 74 74" ${N} stroke-width="7"/>` },
  { id: 'display', label: '画面', screen: '設定', kind: 'setting', svg: `
    <rect x="10" y="16" width="80" height="54" rx="5" ${F}/>
    <rect x="19" y="25" width="62" height="36" fill="#ff9a3c" ${S} stroke-width="4"/>
    <path d="M50 70 L50 82 M32 84 L68 84" ${N} stroke-width="7"/>` },
  { id: 'back', label: 'もどる', screen: 'どこでも', kind: 'back', svg: `
    <path d="M36 30 L66 30 Q86 30 86 52 Q86 74 66 74 L34 74" ${N} stroke-width="20"/>
    <path d="M36 30 L66 30 Q86 30 86 52 Q86 74 66 74 L34 74" fill="none" stroke="${CREAM}" stroke-width="8" stroke-linecap="round"/>
    <polygon points="12,30 40,10 40,50" ${F}/>` },
  // ---- 名前入力 ----
  { id: 'erase', label: '1字けす', screen: '名前入力', kind: 'back', svg: `
    <path d="M8 50 L30 24 L90 24 L90 76 L30 76 Z" ${F}/>
    <path d="M46 38 L70 62 M70 38 L46 62" ${N} stroke-width="8"/>` },
  { id: 'ok', label: 'けってい', screen: '名前入力ほか', kind: 'go', svg: `
    <path d="M16 52 L40 76 L86 24" stroke="${INK}" stroke-width="24" stroke-linecap="round" stroke-linejoin="round" fill="none"/>
    <path d="M16 52 L40 76 L86 24" stroke="${CREAM}" stroke-width="11" stroke-linecap="round" stroke-linejoin="round" fill="none"/>` },
  // ---- 日常 ----
  { id: 'goout', label: '出かける', screen: '日常', kind: 'go', svg: `
    <path d="M10 66 L12 36 Q13 30 20 31 L36 34 Q40 44 50 46 L76 56 Q90 60 90 70 L90 74 L10 74 Z" ${F}/>
    <path d="M10 74 L90 74 L90 84 L10 84 Z" fill="#ff4d5e" ${S}/>
    <path d="M40 46 L46 38 M50 50 L56 42 M60 54 L66 46" ${N} stroke-width="4"/>` },
  { id: 'jakecchi', label: 'ジャケッチ', screen: '日常', kind: 'gear', svg: `
    <path d="M50 8 C76 8 86 34 86 56 C86 80 70 92 50 92 C30 92 14 80 14 56 C14 34 24 8 50 8 Z" ${F}/>
    <rect x="30" y="28" width="40" height="30" rx="4" fill="#9b72ff" ${S} stroke-width="4"/>
    <circle cx="34" cy="74" r="5" fill="${INK}"/><circle cx="50" cy="78" r="5" fill="${INK}"/><circle cx="66" cy="74" r="5" fill="${INK}"/>` },
  { id: 'status', label: 'ステータス', screen: '日常・バトル', kind: 'look', svg: `
    <path d="M10 86 L90 86" ${N} stroke-width="7"/>
    <rect x="16" y="54" width="18" height="30" ${F}/>
    <rect x="41" y="38" width="18" height="46" ${F}/>
    <rect x="66" y="18" width="18" height="66" fill="#33b8c4" ${S}/>` },
  { id: 'affection', label: '好感度', screen: '日常', kind: 'heart', svg: `
    <path d="M50 86 C20 64 8 48 8 32 C8 18 19 10 30 10 C40 10 46 16 50 24 C54 16 60 10 70 10 C81 10 92 18 92 32 C92 48 80 64 50 86 Z" ${F}/>
    <path d="M24 28 Q26 20 34 20" ${N} stroke-width="5"/>` },
  { id: 'lime', label: 'LIME', screen: '日常', kind: 'people', svg: `
    <rect x="12" y="10" width="44" height="80" rx="8" ${F}/>
    <path d="M28 18 L40 18" ${N} stroke-width="4"/>
    <path d="M50 30 L88 30 Q92 30 92 34 L92 58 Q92 62 88 62 L66 62 L56 72 L58 62 L50 62 Q46 62 46 58 L46 34 Q46 30 50 30 Z" fill="#4cc46a" ${S}/>
    <circle cx="60" cy="46" r="3.5" fill="${INK}"/><circle cx="70" cy="46" r="3.5" fill="${INK}"/><circle cx="80" cy="46" r="3.5" fill="${INK}"/>` },
  { id: 'save', label: 'セーブ', screen: '日常', kind: 'keep', svg: `
    <rect x="20" y="10" width="56" height="80" rx="4" ${F}/>
    <path d="M20 22 L12 22 M20 38 L12 38 M20 54 L12 54 M20 70 L12 70" ${N} stroke-width="6"/>
    <path d="M32 30 L62 30 M32 42 L56 42" ${N} stroke-width="4"/>
    <path d="M86 40 L56 70 L50 80 L60 76 L90 46 Z" fill="#4d86ff" ${S}/>` },
  // ---- バトル ----
  { id: 'fight', label: '戦う', screen: 'バトル', kind: 'go', svg: `
    <polygon points="${burst(50, 50, 28, 46, 10, 0.2)}" ${F}/>
    <path d="M50 32 L50 56" ${N} stroke-width="9"/>
    <circle cx="50" cy="69" r="5" fill="${INK}"/>` },
  { id: 'log', label: 'バトルログ', screen: 'バトル', kind: 'look', svg: `
    <rect x="16" y="10" width="62" height="80" rx="4" ${F}/>
    <circle cx="30" cy="30" r="4" fill="${INK}"/><circle cx="30" cy="50" r="4" fill="${INK}"/><circle cx="30" cy="70" r="4" fill="${INK}"/>
    <path d="M42 30 L66 30 M42 50 L62 50 M42 70 L66 70" ${N} stroke-width="5"/>` },
  { id: 'flee', label: 'にげる', screen: 'バトル', kind: 'back', svg: `
    <path d="M8 34 L30 34 M14 50 L32 50 M8 66 L30 66" ${N} stroke-width="6"/>
    <path d="M40 40 L64 40 L64 22 L94 50 L64 78 L64 60 L40 60 Z" ${F}/>` },
];

function iconSvg(icon, size) {
  const color = KINDS[icon.kind].color;
  // ななめのカード（町の中の見た目）の上に、クリーム色の絵を描く
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="-16 -16 132 132" width="${size}" height="${size}">
  <polygon points="-2,-8 112,-8 102,108 -12,108" fill="#000" opacity="0.55" transform="translate(5 5)"/>
  <polygon points="-2,-8 112,-8 102,108 -12,108" fill="${color}" stroke="${INK}" stroke-width="5" stroke-linejoin="round"/>
  <g>${icon.svg}</g>
</svg>`;
}

module.exports = { ICONS, KINDS, INK, CREAM, iconSvg };
if (require.main === module) {
const outDir = __dirname;
fs.mkdirSync(path.join(outDir, 'svg'), { recursive: true });
for (const icon of ICONS) {
  fs.writeFileSync(path.join(outDir, 'svg', icon.id + '.svg'), iconSvg(icon, 256));
}

const legend = Object.values(KINDS).map(k =>
  `<div class="lg"><span style="background:${k.color}"></span>${k.name}</div>`).join('');
const cells = ICONS.map(icon => `
  <div class="cell">
    ${iconSvg(icon, 150)}
    <div class="name">${icon.label}</div>
    <div class="sub">${icon.screen}</div>
  </div>`).join('');

const fontDir = 'file:///C:/claude/JeanKenChan/Assets/Fonts/';
fs.writeFileSync(path.join(outDir, 'icons.html'), `<!DOCTYPE html>
<html lang="ja"><head><meta charset="utf-8"><title>ボタンのアイコン（仮）</title>
<style>
@font-face { font-family: Dela; src: url('${fontDir}DelaGothicOne-Regular.ttf'); }
@font-face { font-family: Rounded; src: url('${fontDir}MPLUSRounded1c-ExtraBold.ttf'); }
body { margin: 0; background: #1d1b25; color: ${CREAM}; font-family: Rounded, sans-serif; width: 1920px; }
h1 { font-family: Dela; font-weight: normal; font-size: 44px; margin: 36px 56px 8px; }
h1::before { content: ''; display: inline-block; width: 18px; height: 34px; background: #ff4d5e; transform: skewX(-12deg); margin-right: 16px; }
.note { margin: 0 56px 18px; font-size: 20px; color: #cfc6b4; }
.legend { display: flex; flex-wrap: wrap; gap: 10px 28px; margin: 0 56px 26px; font-size: 20px; }
.lg span { display: inline-block; width: 26px; height: 20px; border: 3px solid ${INK}; margin-right: 8px; vertical-align: -4px; transform: skewX(-12deg); }
.grid { display: grid; grid-template-columns: repeat(8, 1fr); gap: 18px 10px; margin: 0 40px 40px; }
.cell { text-align: center; }
.name { font-family: Dela; font-size: 24px; margin-top: 4px; }
.sub { font-size: 15px; color: #a89f8e; margin-top: 2px; }
</style></head><body>
<h1>ボタンのアイコン（仮）</h1>
<div class="note">絵で「何をするボタンか」、色で「どんな種類のボタンか」が分かるようにする。黄色は「いま選んでいるもの」なので、種類の色には使わない。</div>
<div class="legend">${legend}</div>
<div class="grid">${cells}</div>
</body></html>`);
console.log(ICONS.length + ' icons');
}

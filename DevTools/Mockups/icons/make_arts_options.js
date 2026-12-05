// アーツの枠（メイン・サブ・スペシャル）のアイコンの案を5つ作って、見くらべる1枚にする。
// どの案も「メイン＝1つ、サブ＝小さく2つ、スペシャル＝大きく＋光や炎の飾り」で、特別さが上がって見えるようにする。
// 使い方: node make_arts_options.js  →  arts_options.html
const fs = require('fs');
const path = require('path');
const { INK, CREAM } = require('./make_icons.js');

const S = `stroke="${INK}" stroke-width="6" stroke-linejoin="round" stroke-linecap="round"`;
const F = `fill="${CREAM}" ${S}`;
const N = `fill="none" ${S}`;
const ACCENT = '#ff9a3c';

function poly(cx, cy, r1, r2, n, rot = -Math.PI / 2) {
  const pts = [];
  for (let i = 0; i < n * 2; i++) {
    const a = rot + (i / (n * 2)) * Math.PI * 2;
    const r = i % 2 ? r2 : r1;
    pts.push((cx + Math.cos(a) * r).toFixed(1) + ',' + (cy + Math.sin(a) * r).toFixed(1));
  }
  return pts.join(' ');
}
const sparkle = (x, y, s) => `<path d="M${x} ${y - s} Q${x + s * 0.15} ${y - s * 0.15} ${x + s} ${y} Q${x + s * 0.15} ${y + s * 0.15} ${x} ${y + s} Q${x - s * 0.15} ${y + s * 0.15} ${x - s} ${y} Q${x - s * 0.15} ${y - s * 0.15} ${x} ${y - s} Z" ${F} stroke-width="4"/>`;
const halo = (fill = ACCENT) => `<polygon points="${poly(50, 50, 30, 47, 12, 0.1)}" fill="${fill}" ${S}/>`;
const sparkles = () => sparkle(86, 84, 9) + sparkle(13, 84, 7) + sparkle(88, 14, 7);

// 剣（上向きを基準に、中心・大きさ・向きを変える）
const sword = (x, y, k, deg) => `<g transform="translate(${x} ${y}) rotate(${deg}) scale(${k})">
  <polygon points="-7,8 -7,-32 0,-44 7,-32 7,8" ${F}/>
  <path d="M0 -30 L0 4" ${N} stroke-width="3"/>
  <rect x="-18" y="8" width="36" height="9" rx="3" ${F}/>
  <rect x="-5" y="17" width="10" height="17" rx="2" ${F}/>
  <circle cx="0" cy="39" r="6" ${F}/></g>`;

// チップ（アーツチップ）
const chip = (x, y, k, shine = false) => `<g transform="translate(${x} ${y}) scale(${k})">
  <path d="M-30 -18 L-38 -18 M-30 0 L-38 0 M-30 18 L-38 18 M30 -18 L38 -18 M30 0 L38 0 M30 18 L38 18 M-18 -30 L-18 -38 M0 -30 L0 -38 M18 -30 L18 -38 M-18 30 L-18 38 M0 30 L0 38 M18 30 L18 38" ${N} stroke-width="6"/>
  <rect x="-30" y="-30" width="60" height="60" rx="8" ${F}/>
  <rect x="-15" y="-15" width="30" height="30" rx="4" fill="${shine ? ACCENT : 'none'}" ${S} stroke-width="5"/></g>`;

// 稲妻
const bolt = (x, y, k) => `<g transform="translate(${x} ${y}) scale(${k})">
  <polygon points="8,-46 -26,6 -4,6 -12,46 26,-8 4,-8 16,-46" ${F}/></g>`;

// 炎
const flame = (x, y, k, inner = true) => `<g transform="translate(${x} ${y}) scale(${k})">
  <path d="M0 -44 C14 -22 34 -12 30 14 C28 34 14 44 0 44 C-16 44 -30 34 -30 14 C-30 -2 -16 -8 -12 -26 C-6 -14 2 -16 0 -44 Z" ${F}/>
  ${inner ? `<path d="M0 0 C8 10 14 16 12 28 C10 36 4 40 0 40 C-6 40 -12 36 -12 28 C-12 20 -4 16 0 0 Z" fill="${ACCENT}" ${S} stroke-width="4"/>` : ''}</g>`;

const OPTIONS = [
  {
    name: '案1　星',
    note: 'メイン＝大きな星／サブ＝小さな星2つ／スペシャル＝光の輪の中の星',
    icons: [
      `<polygon points="${poly(50, 53, 42, 18, 5)}" ${F}/>`,
      `<polygon points="${poly(34, 38, 27, 11.5, 5)}" ${F}/><polygon points="${poly(68, 66, 24, 10, 5)}" ${F}/>`,
      halo() + `<polygon points="${poly(50, 51, 27, 11.5, 5)}" ${F}/>` + sparkles(),
    ],
  },
  {
    name: '案2　剣',
    note: 'アーツ＝技の武器。メイン＝剣／サブ＝短い剣2本／スペシャル＝光をまとった剣',
    icons: [
      sword(50, 48, 1.05, 40),
      sword(33, 44, 0.66, 40) + sword(67, 60, 0.66, 40),
      halo() + sword(50, 48, 0.9, 40) + sparkles(),
    ],
  },
  {
    name: '案3　チップ',
    note: '技のチップをはめる感じ。メイン＝チップ1枚／サブ＝小さいチップ2枚／スペシャル＝光るチップ',
    icons: [
      chip(50, 50, 1),
      chip(33, 36, 0.62) + chip(67, 66, 0.62),
      halo() + chip(50, 50, 0.78, true) + sparkles(),
    ],
  },
  {
    name: '案4　稲妻',
    note: '技の勢い。メイン＝太い稲妻／サブ＝細い稲妻2本／スペシャル＝光の輪の中の稲妻',
    icons: [
      bolt(50, 50, 1),
      bolt(34, 46, 0.68) + bolt(66, 56, 0.68),
      halo() + bolt(50, 50, 0.78) + sparkles(),
    ],
  },
  {
    name: '案5　炎',
    note: '技の熱さ。メイン＝炎／サブ＝小さな炎2つ／スペシャル＝光の輪の中の大きな炎',
    icons: [
      flame(50, 50, 0.95),
      flame(34, 40, 0.6) + flame(66, 62, 0.6),
      halo('#ff4d5e') + flame(50, 51, 0.78) + sparkles(),
    ],
  },
];

// 枠の色は今のバトル画面のもの（BattleSkin.cs の SlotA / SlotB）
const SLOT = [
  { label: 'メイン', a: '#1fa58f', b: '#1fa58f', sub: 'メインアーツ', name: 'ジャブ', right: '威力 10', on: true },
  { label: 'サブ', a: '#2f7fe0', b: '#2f7fe0', sub: 'サブアーツ', name: '（なし）' },
  { label: 'スペシャル', a: '#a945f0', b: '#ff4fb8', sub: 'スペシャルアーツ', name: '（なし）' },
];

let gid = 0;
function tile(svg, slot, size) {
  const id = 'g' + gid++;
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="-16 -16 132 132" width="${size}" height="${size}">
  <defs><linearGradient id="${id}" x1="0" x2="1"><stop offset="0" stop-color="${slot.a}"/><stop offset="1" stop-color="${slot.b}"/></linearGradient></defs>
  <polygon points="-2,-8 112,-8 102,108 -12,108" fill="#000" opacity="0.55" transform="translate(5 5)"/>
  <polygon points="-2,-8 112,-8 102,108 -12,108" fill="url(#${id})" stroke="${INK}" stroke-width="5" stroke-linejoin="round"/>
  <g>${svg}</g></svg>`;
}
const glyph = (svg, size) => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="-6 -6 112 112" width="${size}" height="${size}">${svg}</svg>`;

const SL = 13;
function row(svg, slot) {
  return `<div class="btn${slot.on ? ' on' : ''}"><div class="body">
    <div class="block" style="background:linear-gradient(90deg, ${slot.a}, ${slot.b})">${glyph(svg, 50)}</div>
    <div class="text"><div class="name">${slot.name}</div><div class="sub">${slot.sub}</div></div>
    ${slot.right ? `<div class="right">${slot.right}</div>` : ''}</div></div>`;
}

// 案の一覧を、見くらべる1枚の HTML にする（make_star_options.js からも使う）
function build(options, title, lead, file) {
const rows = options.map(o => `
  <div class="opt">
    <div class="head"><div class="oname">${o.name}</div><div class="onote">${o.note}</div></div>
    <div class="tiles">${o.icons.map((svg, i) => `<div class="cell">${tile(svg, SLOT[i], 118)}<div class="lname">${SLOT[i].label}</div></div>`).join('')}</div>
    <div class="scene"><div class="col">${o.icons.map((svg, i) => row(svg, SLOT[i])).join('')}</div></div>
  </div>`).join('');

const fontDir = 'file:///C:/claude/JeanKenChan/Assets/Fonts/';
const bg = 'file:///C:/claude/JeanKenChan/Assets/Art/Backgrounds/room.png';
fs.writeFileSync(path.join(__dirname, file), `<!DOCTYPE html>
<html lang="ja"><head><meta charset="utf-8"><title>${title}</title>
<style>
@font-face { font-family: Dela; src: url('${fontDir}DelaGothicOne-Regular.ttf'); }
@font-face { font-family: Rounded; src: url('${fontDir}MPLUSRounded1c-ExtraBold.ttf'); }
body { margin: 0; background: #1d1b25; color: ${CREAM}; font-family: Rounded, sans-serif; width: 1920px; }
h1 { font-family: Dela; font-weight: normal; font-size: 38px; margin: 24px 48px 4px; }
h1::before { content: ''; display: inline-block; width: 16px; height: 28px; background: #ff4d5e; transform: skewX(-12deg); margin-right: 14px; }
.lead { font-size: 18px; color: #cfc6b4; margin: 0 48px 12px; }
.opt { display: flex; align-items: center; gap: 30px; margin: 0 48px 14px; padding-bottom: 14px; border-bottom: 2px solid #2c2936; }
.head { width: 330px; }
.oname { font-family: Dela; font-size: 30px; }
.onote { font-size: 16px; color: #cfc6b4; margin-top: 6px; line-height: 1.5; }
.tiles { display: flex; gap: 14px; }
.cell { text-align: center; }
.lname { font-family: Dela; font-size: 17px; }
.scene { flex: 1; height: 196px; background: linear-gradient(rgba(10,10,16,.3), rgba(10,10,16,.3)), url('${bg}') center 70%/cover; border: 3px solid ${INK}; display: flex; align-items: center; padding-left: 40px; }
.col { display: flex; flex-direction: column; gap: 8px; }
.btn { filter: drop-shadow(5px 5px 0 rgba(0,0,0,.55)); width: 400px; }
.body { display: flex; align-items: center; height: 54px; background: #1a1822; box-shadow: inset 0 0 0 3px ${INK};
  clip-path: polygon(${SL}px 0, 100% 0, calc(100% - ${SL}px) 100%, 0 100%); }
.on .body { background: #ffd23f; }
.block { align-self: stretch; width: 90px; flex: none; display: flex; align-items: center; justify-content: center;
  clip-path: polygon(${SL}px 0, 100% 0, calc(100% - ${SL}px) 100%, 0 100%); border-right: 4px solid ${INK}; }
.text { flex: 1; text-align: center; }
.name { font-family: Dela; font-size: 22px; line-height: 1.05; }
.sub { font-size: 12px; color: #a89f8e; }
.right { font-family: Dela; font-size: 16px; color: #a89f8e; margin-right: 22px; }
.on .name, .on .sub, .on .right { color: ${INK}; }
</style></head><body>
<h1>${title}</h1>
<div class="lead">${lead}</div>
${rows}
</body></html>`);
}

module.exports = { build, poly, sparkle, sparkles, halo, ACCENT };

if (require.main === module) {
  build(OPTIONS, 'アーツの枠のアイコン（5案）',
    'どの手のアーツかではなく、メイン・サブ・スペシャルの違いを見せる。どの案も「メイン＝1つ、サブ＝小さく2つ、スペシャル＝光や炎の飾りつき」で、特別さが上がって見えるようにした。右は、バトルのアーツの列に置いた見本。',
    'arts_options.html');
  console.log('ok');
}

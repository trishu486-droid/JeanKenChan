// 仮のアイコンを、ボタンにどう置くかの見本（3通り）を作る。
// 使い方: node make_samples.js  →  samples.html
const fs = require('fs');
const path = require('path');
const { ICONS, KINDS, INK, CREAM, iconSvg } = require('./make_icons.js');

const YELLOW = '#ffd23f';
const RED = '#ff4d5e';
const icon = id => ICONS.find(i => i.id === id);

// 絵だけ（カードなし）
function glyph(id, size) {
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="-6 -6 112 112" width="${size}" height="${size}">${icon(id).svg}</svg>`;
}

const DAILY = [
  { id: 'goout', name: '出かける', sub: '' },
  { id: 'jakecchi', name: 'ジャケッチ', sub: 'アーツとチャーム' },
  { id: 'status', name: 'ステータス', sub: '手のレベル・メモリ' },
  { id: 'affection', name: '好感度', sub: '知り合った子' },
  { id: 'lime', name: 'LIME', sub: 'あきに電話', on: true },
  { id: 'save', name: 'セーブ', sub: 'ここまでを記録' },
];
const MENU = [
  { id: 'story', name: 'ストーリー', sub: '夏休みを遊ぶ', on: true },
  { id: 'settings', name: '設定', sub: '音量・画面' },
];

// variant: a = 文字の左にカードごと / b = 絵だけ（帯の色で種類） / c = 左側の色の面に絵をのせる
function button(item, variant, big) {
  const kind = KINDS[icon(item.id).kind].color;
  const cls = 'btn' + (big ? ' big' : '') + (item.on ? ' on' : '');
  const text = `<div class="text"><div class="name">${item.name}</div>${item.sub ? `<div class="sub">${item.sub}</div>` : ''}</div>`;
  if (variant === 'a') {
    return `<div class="${cls}"><div class="body"><div class="stripe" style="background:${RED}"></div>
      <div class="ic">${iconSvg(icon(item.id), big ? 132 : 70)}</div>${text}</div></div>`;
  }
  if (variant === 'b') {
    return `<div class="${cls}"><div class="body"><div class="stripe" style="background:${kind}"></div>
      <div class="ic">${glyph(item.id, big ? 110 : 54)}</div>${text}</div></div>`;
  }
  return `<div class="${cls}"><div class="body"><div class="block" style="background:${kind}">${glyph(item.id, big ? 120 : 56)}</div>${text}</div></div>`;
}

const VARIANTS = [
  { v: 'a', title: 'A. 文字の左に、カードごと置く', note: '一覧のアイコンをそのまま置く。左の帯は今の赤のまま' },
  { v: 'b', title: 'B. 絵だけ置く', note: '絵はカードなし。左の帯の色で種類を分ける' },
  { v: 'c', title: 'C. 左側の色の面に絵をのせる', note: '左の帯を太くして種類の色にし、そこに絵をのせる' },
];

const columns = VARIANTS.map(({ v, title, note }) => `
  <div class="col">
    <div class="head">${title}</div>
    <div class="note">${note}</div>
    <div class="scene">
      <div class="label">日常の1列目</div>
      <div class="list">${DAILY.map(i => button(i, v, false)).join('')}</div>
      <div class="label">メニューのタイル</div>
      <div class="tiles">${MENU.map(i => button(i, v, true)).join('')}</div>
    </div>
  </div>`).join('');

const fontDir = 'file:///C:/claude/JeanKenChan/Assets/Fonts/';
const bg = 'file:///C:/claude/JeanKenChan/docs/mockups/title_menu_unity.png';
const SL = 16; // ななめのずれ

fs.writeFileSync(path.join(__dirname, 'samples.html'), `<!DOCTYPE html>
<html lang="ja"><head><meta charset="utf-8"><title>アイコンの置き方（見本）</title>
<style>
@font-face { font-family: Dela; src: url('${fontDir}DelaGothicOne-Regular.ttf'); }
@font-face { font-family: Rounded; src: url('${fontDir}MPLUSRounded1c-ExtraBold.ttf'); }
body { margin: 0; background: #1d1b25; color: ${CREAM}; font-family: Rounded, sans-serif; width: 1920px; }
h1 { font-family: Dela; font-weight: normal; font-size: 40px; margin: 28px 48px 18px; }
h1::before { content: ''; display: inline-block; width: 16px; height: 30px; background: ${RED}; transform: skewX(-12deg); margin-right: 14px; }
.cols { display: flex; gap: 24px; margin: 0 36px 36px; }
.col { flex: 1; }
.head { font-family: Dela; font-size: 30px; margin: 0 0 4px 8px; }
.note { font-size: 18px; color: #cfc6b4; margin: 0 0 12px 8px; }
.scene { background: linear-gradient(rgba(10,10,16,.45), rgba(10,10,16,.45)), url('${bg}') 62% 8%/260%; padding: 18px 24px 26px; border: 3px solid ${INK}; }
.label { font-family: Dela; font-size: 18px; margin: 4px 0 10px; }
.label::before { content: ''; display: inline-block; width: 10px; height: 14px; background: ${RED}; transform: skewX(-12deg); margin-right: 8px; }
.list { display: flex; flex-direction: column; gap: 10px; margin-bottom: 18px; }
.tiles { display: flex; flex-direction: column; gap: 16px; }

.btn { filter: drop-shadow(6px 6px 0 rgba(0,0,0,.55)); width: 430px; }
.btn.on { margin-left: 22px; }
.btn.big { width: 520px; }
.body { position: relative; display: flex; align-items: center; height: 74px; background: #1a1822;
  clip-path: polygon(${SL}px 0, 100% 0, calc(100% - ${SL}px) 100%, 0 100%);
  box-shadow: inset 0 0 0 3px ${INK}; }
.big .body { height: 176px; clip-path: polygon(${SL * 2}px 0, 100% 0, calc(100% - ${SL * 2}px) 100%, 0 100%); }
.on .body { background: ${YELLOW}; }
.stripe { align-self: stretch; width: 30px; flex: none; clip-path: polygon(${SL}px 0, 100% 0, calc(100% - ${SL}px) 100%, 0 100%); margin-left: 4px; }
.big .stripe { width: 50px; clip-path: polygon(${SL * 2}px 0, 100% 0, calc(100% - ${SL * 2}px) 100%, 0 100%); }
.block { align-self: stretch; width: 108px; flex: none; display: flex; align-items: center; justify-content: center;
  clip-path: polygon(${SL}px 0, 100% 0, calc(100% - ${SL}px) 100%, 0 100%); border-right: 4px solid ${INK}; }
.big .block { width: 200px; clip-path: polygon(${SL * 2}px 0, 100% 0, calc(100% - ${SL * 2}px) 100%, 0 100%); }
.ic { flex: none; margin: 0 14px 0 8px; display: flex; }
.big .ic { margin: 0 22px 0 10px; }
.text { padding-left: 4px; }
.block + .text { padding-left: 18px; }
.name { font-family: Dela; font-size: 30px; line-height: 1.1; }
.big .name { font-size: 50px; }
.sub { font-size: 17px; color: #d8cfbd; margin-top: 2px; }
.big .sub { font-size: 22px; margin-top: 6px; }
.on .name, .on .sub { color: ${INK}; }
</style></head><body>
<h1>アイコンの置き方（見本）</h1>
<div class="cols">${columns}</div>
</body></html>`);
console.log('ok');

// 星で行くときの、アーツの枠（メイン・サブ・スペシャル）のアイコンの案をいくつか作って、見くらべる1枚にする。
// 使い方: node make_star_options.js  →  star_options.html
const { INK, CREAM } = require('./make_icons.js');
const { build, poly, sparkle, sparkles, halo, ACCENT } = require('./make_arts_options.js');

const RED = '#ff4d5e';
const st = (w) => `stroke="${INK}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"`;

// ふつうの星（中はクリーム）
const star = (cx, cy, r, fill = CREAM, w = 6) => `<polygon points="${poly(cx, cy, r, r * 0.43, 5)}" fill="${fill}" ${st(w)}/>`;
// 黒いふちつきの太い線（流れ星の尾・光の線・星座の線）
const oline = (d, w = 8, color = CREAM) =>
  `<path d="${d}" fill="none" ${st(w + 12)}/><path d="${d}" fill="none" stroke="${color}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"/>`;
// 中がぬけた星（ふちだけ）
const hollow = (cx, cy, r) => {
  const p = poly(cx, cy, r, r * 0.43, 5);
  return `<polygon points="${p}" fill="none" ${st(20)}/><polygon points="${p}" fill="none" stroke="${CREAM}" stroke-width="8" stroke-linejoin="round"/>`;
};
// 星のまわりの短い光の線（星の角と角のあいだから出す）
const rays = (cx, cy, r1, r2) => {
  let s = '';
  for (let i = 0; i < 5; i++) {
    const a = (-90 + 36 + 72 * i) * Math.PI / 180;
    s += oline(`M${(cx + Math.cos(a) * r1).toFixed(1)} ${(cy + Math.sin(a) * r1).toFixed(1)} L${(cx + Math.cos(a) * r2).toFixed(1)} ${(cy + Math.sin(a) * r2).toFixed(1)}`, 5);
  }
  return s;
};
// 勲章（丸いメダルの中に星）
const medal = (cx, cy, r, starFill = INK) =>
  `<circle cx="${cx}" cy="${cy}" r="${r}" fill="${CREAM}" ${st(6)}/>` +
  `<circle cx="${cx}" cy="${cy}" r="${(r * 0.8).toFixed(1)}" fill="none" ${st(3)}/>` +
  star(cx, cy + r * 0.04, r * 0.6, starFill, 4);
const ribbons = () =>
  `<polygon points="36,60 22,96 33,90 41,99 50,66" fill="${RED}" ${st(6)}/>` +
  `<polygon points="64,60 78,96 67,90 59,99 50,66" fill="${RED}" ${st(6)}/>`;

const OPTIONS = [
  {
    name: '星1　大きさと光',
    note: 'さっきの案1。メイン＝大きな星／サブ＝小さな星2つ／スペシャル＝光の輪の中の星',
    icons: [
      star(50, 53, 42),
      star(34, 38, 27) + star(68, 66, 24),
      halo() + star(50, 51, 27) + sparkles(),
    ],
  },
  {
    name: '星2　中ぬき',
    note: 'メイン＝ぬりつぶした星／サブ＝ふちだけの星（ひかえ）／スペシャル＝光の線と、中にオレンジの星',
    icons: [
      star(50, 53, 42),
      hollow(50, 53, 38),
      rays(50, 53, 37, 47) + star(50, 53, 33) + star(50, 54, 13, ACCENT, 4),
    ],
  },
  {
    name: '星3　流れ星',
    note: 'メイン＝流れ星／サブ＝小さな流れ星2つ／スペシャル＝尾が3本の大きな流れ星',
    icons: [
      oline('M12 90 L46 58') + star(60, 42, 32),
      oline('M10 58 L28 42', 6) + star(38, 33, 19) + oline('M38 94 L58 76', 6) + star(68, 64, 19),
      oline('M6 70 L44 52', 7, ACCENT) + oline('M10 94 L48 60', 7, ACCENT) + oline('M30 98 L56 66', 7, ACCENT)
        + star(62, 42, 32) + sparkle(88, 84, 8) + sparkle(14, 18, 7),
    ],
  },
  {
    name: '星4　かどの数',
    note: 'メイン＝5つかどの星／サブ＝4つかどのキラッ／スペシャル＝8つかどの光の中の星',
    icons: [
      star(50, 53, 42),
      sparkle(50, 50, 40),
      `<polygon points="${poly(50, 50, 48, 30, 8, -Math.PI / 2)}" fill="${ACCENT}" ${st(6)}/>` + star(50, 52, 25),
    ],
  },
  {
    name: '星5　星座',
    note: 'メイン＝星1つ／サブ＝線でつないだ星2つ／スペシャル＝3つつないだ星座と、まんなかの光る星',
    icons: [
      star(50, 52, 40),
      oline('M28 70 L70 34', 4) + star(28, 70, 20) + star(70, 34, 23),
      oline('M18 74 L50 30 L82 70', 4) + star(18, 74, 15) + star(82, 70, 15)
        + `<polygon points="${poly(50, 30, 30, 20, 10, 0)}" fill="${ACCENT}" ${st(5)}/>` + star(50, 31, 20) + sparkle(84, 18, 7),
    ],
  },
  {
    name: '星6　勲章',
    note: 'メイン＝星のメダル／サブ＝小さなメダル／スペシャル＝リボンつきの、オレンジの星のメダル',
    icons: [
      medal(50, 50, 40),
      medal(50, 50, 30),
      ribbons() + medal(50, 44, 34, ACCENT) + sparkle(87, 16, 8) + sparkle(13, 18, 7),
    ],
  },
];

build(OPTIONS, 'アーツの枠のアイコン（星の6案）',
  '星で行くときの、ちがう描き方。左の3つは大きく描いたもの、右はバトルのアーツの列に置いたときの大きさ（実際の画面とほぼ同じ）。',
  'star_options.html');
console.log('ok');

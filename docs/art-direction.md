# 絵の方向性と、生成プロンプト

> プロンプトの原本は `DevTools/ArtPrompts/prompts_data.py`。直したら `python3 DevTools/ArtPrompts/build.py` で
> この文書とスマホ用のページ（`DevTools/ArtPrompts/prompts.html`）が作り直される。

## 方向性

- **キャラはアニメ調のイラスト、背景はアニメ寄りのリアル調**
  - 背景は表情差分が要らないので、AI でもリアル寄りが安定する。夏の空気（日差し・夕焼け・ネオン）を背景で出す
  - キャラは差分の一貫性が要るので、シンプルなアニメ塗りで安定させる
- **キャラの絵柄**：線ははっきり、影は1段のアニメ塗り、彩度高めの夏色。6.5頭身前後の大人の体型
- **重い場面は絵柄を変えず、時間帯と色温度で落とす**（夕方・夜・雨）
- **バトル画面だけ2〜3頭身のちびキャラ**。背景はぼかして、集中線や色の帯を重ねた抽象的なものにする

### キャラのイメージカラーとワンポイント

装飾は少なめにして特徴を1つだけ持たせる。AI で同じキャラを安定させやすく、そのまま伏線にもなる。

| | イメージカラー | ワンポイント |
|---|---|---|
| りぼん | シアン（差し色はやさしい紫） | 髪に結んだ、やさしい紫のリボン（白髪と水色の中の差し色）と、大きなヘッドホン（手首のサポーターは、痛めたことが分かってから） |
| めあ | ピンク（差し色は金） | 金のハートの髪留め（アザは立ち絵にもイベントCGにも描かない。会話の文で伝える） |
| るん | パステルのミントグリーン（差し色は銀） | 左目の下の泣きぼくろ（素顔の「るい」と共通。正体の伏線） |
| 井上 | 紺（差し色は深い緑） | 大きめの黒縁の伊達メガネ（変装）。山場の解決で外す |
| なーちゃん | 向日葵の黄色（差し色はさくらんぼの赤） | 左手首の病院のリストバンド（本人は「フェスの」と嘘をつく） |
| 主人公 | ネイビーと黒 | 目が完全に隠れるほど長い前髪（目は絶対に見せない） |
| しゃる | オレンジ | 使った形跡のないエプロン（料理をしない） |
| フライ | 赤 | レーシングジャケットと、くるくる回す車のキー |
| ワフワフさん | くすんだ茶色 | 少し古びて毛玉だらけの、たぬきの着ぐるみ。子どもにだけ配る赤い風船 |
| ヤンキー | 赤紫 | きっちり固めたリーゼント |
| チャンピオン | 黒と金 | 黒地に金のラインのジャージ。手首に古いテーピング |
| 宇宙人 | 青白い光 | たくさんの触手のうち3本の先が、グー・チョキ・パーの形の小さな手になっている |
| あき | カーキ | 付箋だらけのボロボロのノート（ジャンブレのデータ帳） |
| エドガー | ネオングリーンとさび色 | ネオングリーンのモヒカンと、両腕にじゃらじゃら巻いた分解途中のスマートウォッチ |
| 風船の女の子 | 赤（風船）と水色 | 赤い風船と、水色のボーダーTシャツ |
| 小山 | 濃紺と銀 | ゆるいウェーブの紺色の髪と、仕立てのいい濃紺のスーツ、襟の小さな星のピンバッジ |
| ジャン王子 | 白と金 | 白いジャケットと、口にくわえた赤いバラ |
| 数見 | 白と青緑 | もじゃもじゃの青緑のくせっ毛と、白衣、手にしたタブレット |
| ご主人様（富豪） | 黒とワインレッド | 宝石を鑑定するルーペ（人も「品定め」する目） |
| すず | 灰色 | もじゃもじゃの眉毛とひげの、ぽかんとしたおじいちゃん顔 |
| 厄介オタ | ミントグリーン（るんの色） | ミント色のペンライト1本（指のあいだにはさまず、拳で握って持つ） |
| 店員 | オレンジ | 注文用の端末 |
| BONBORI | あたたかいオレンジ | 首にかけた、くたびれた白いヘッドホン |

### 気をつけること

- リアルな背景にキャラが**浮いて見えないように**：背景を少しぼかす、キャラに時間帯の色を乗せる、背景の細かさを少し落とす
- **看板の文字**：AI は読めない変な文字を出しがち。後から消すか描き直す
- **実在の場所・店に似せない**：架空の町にして、ロゴは使わない
- **昼と夜で同じ場所に見えるように**：昼夜どちらも出る場所（デンキ街など）は、昼の絵を元に夜版を作る

### 枚数の目安

1日1行動で昼夜の区別は無いので、基本は**1か所1枚**（その場所らしい時間帯で）。デンキ街のような場所だけ昼夜2枚。合わせて**20枚前後**。夕方や雨は必要な場面だけ足す。

---

## プロンプト（Gemini 向け）

英語の方が指示どおりに出やすいので英語で書いている。

### 手順

1. りぼんの立ち絵を作り、気に入る1枚が出るまで作り直す。これが全員の「絵柄の見本」になる
2. 同じ会話のまま、りぼんの表情差分とちびキャラを作る
3. 他のキャラは1人ごとに新しい会話で、りぼんの見本の画像を貼ってからプロンプトを送る（このページのプロンプトは、見本に合わせる一文が先頭に入っている）
4. 背景を作る。デンキ街のように昼も夜も出てくる場所は、昼を作ったら同じ会話で夜版にする
5. 合成テストと、全員を並べた確認をする

### 共通の部分

絵柄の指定（全キャラ共通。各プロンプトに含まれている）:

```
Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look.
```

見本に合わせる一文（りぼん以外のプロンプトの先頭に入っている）:

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.
```

表情差分の型（最後の部分を入れ替える。男性キャラは `her` を `his` に）:

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: a small, shy smile.
```

### キャラ

#### りぼん（蝶野 結・20）

- 攻略対象・ゲーセン店員の音ゲーマー
- イメージカラー：シアン（差し色はやさしい紫）
- ワンポイント：髪に結んだ、やさしい紫のリボン（白髪と水色の中の差し色）と、大きなヘッドホン（手首のサポーターは、痛めたことが分かってから）
- これが全員の絵柄の見本になる。気に入る1枚が出るまで作り直し、必ず保存しておく。怖い・地味に出たら、同じ会話で下の「かわいく直す」を送る。

```
Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer with her head tilted slightly, one hand resting on the strap of her crossbody bag and the other raised in a small, lazy wave near her face.

Character: a cute 20-year-old woman who works part-time at an arcade and is secretly a top rhythm-game player. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. A cool, slightly aloof girl who is adorable when she lets her guard down. Glossy shoulder-length pure white hair (snow-white, not gray, not silver-blue) with a bright cyan inner color and soft side bangs, a small cyan hair clip, and a thin soft, muted violet ribbon tied in a small bow on one side of her hair. Big, cat-like cyan eyes with a relaxed, slightly sleepy look and a faint, teasing smile. Big, chunky over-ear gaming headphones, white with glowing cyan accents, resting around her neck. A soft, cute gamer-girl outfit with as much fine detail as her face and hair: an oversized, slightly cropped hoodie in a soft pastel sky-blue (a gentle light cyan, clearly blue, never gray), with long, loose sleeves that cover her hands up to the knuckles (fingers still visible), white drawstrings with small cyan tips, a white hood lining, a thin white line along the hem and cuffs, and a small white music-note print on one sleeve, with soft folds and shading in the fabric; the slightly cropped hem ends just above the skirt's waistband, leaving only a thin strip of bare skin (about two fingers wide) between the hoodie and the skirt, the navel not visible, with no shirt or top under it; a navy pleated mini skirt with two thin white lines near the hem and a slim white belt; white knee socks with a thin cyan line at the top; light, low-cut white sneakers with cyan accents (not chunky, not platform); a small white crossbody bag with a cyan strap. A small blank staff name tag clipped to the hoodie. Nothing on her wrists. Light, airy colors overall, so the white hair stands out against the blue hoodie.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**店員の服：通常の立ち絵を貼って（staff_normal）**

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, cyan inner hair color, soft, muted violet hair ribbon, body proportions, pose, art style, and full-body framing at the same size. Change only her outfit to the staff uniform of an original game arcade: a white short-sleeve collared shirt with the sleeves rolled up once, a black staff vest with thin cyan piping, a small blank staff name badge clipped to the vest, a cyan staff armband on one arm, black slim pants, and her usual chunky gray-and-cyan sneakers. Keep her big white headphones with cyan accents resting around her neck. A ring of small keys for the crane game machines hanging from her belt. No logos, no text, not based on any real arcade chain's uniform. Plain solid light gray background.
```

**中学のころ（6年前の回想）：通常の立ち絵を貼って（young_normal）**

```
Edit the attached image. Keep the same character recognizable: same face shape, cat-like cyan eyes, and art style, at the same full-body framing and size. Make her look like a 14-year-old junior high school girl: a little shorter, a rounder and more childlike face, and slimmer, younger proportions. Her hair is plain snow-white, chin-length, with no cyan inner color yet, and only the thin soft, muted violet ribbon tied in a small bow on one side. An ordinary, modest original junior high school winter uniform: a navy blazer, a white shirt with a simple red ribbon tie, a navy knee-length pleated skirt, black tights, and brown loafers, with a plain gray scarf. Instead of the big headphones, she wears small, cheap white wired earbuds in both ears: the two thin white cords run straight down from her ears, join just under her chin, and disappear neatly inside the front of the scarf. No loops, no cords hanging over the scarf, blazer or bag, and no earbuds dangling on her chest. Change the pose to standing with both hands holding the strap of a school bag in front of her, a faint, shy smile. Plain solid light gray background.
```

**中学のころの笑顔：上の中学のころの絵を作った会話で（young_smile）**

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: a gentle, happy smile, looking a little embarrassed.
```

**中学のころの驚き：上の中学のころの絵を作った会話で（young_surprised）**

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: surprised and frightened, eyes wide open, lips slightly parted.
```

**水着：海のデート。通常の立ち絵を貼って（swim_normal）**

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Change only her outfit to a cute, tasteful swimsuit for a day at the beach (stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): a pastel sky-blue and white bikini with thin cyan trim and a small soft, muted violet ribbon at one hip, worn under an oversized white zip-up hoodie that is open at the front and slipping off one shoulder, with long loose sleeves covering her hands up to the knuckles and a small cyan music-note print on one sleeve; simple white beach sandals. Keep exactly one pair of big white headphones with cyan accents resting around her neck and the thin violet ribbon bow in her hair. Nothing on her wrists. Change the pose to standing a little shyly, one hand holding the edge of the open hoodie closed at her waist, the other hanging loosely, a calm, slightly sleepy look. No logos, no text, not based on any real brand. Plain solid light gray background.
```

**水着：笑顔（swim_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair with straight bangs and a bright cyan inner color; cyan eyes; thin soft, muted violet ribbon bow in her hair; exactly one pair of big white headphones with cyan accents around her neck; pastel sky-blue and white bikini with cyan trim and a small violet ribbon at the hip; oversized open white zip-up hoodie with long sleeves and a cyan music-note print; white beach sandals; nothing on her wrists. Change only her facial expression to: a small, rare, genuine smile, eyes soft, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding an inflatable white swim ring with cyan stripes under one arm, the other hand giving a small wave. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：照れ（swim_blush）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair with straight bangs and a bright cyan inner color; cyan eyes; thin soft, muted violet ribbon bow in her hair; exactly one pair of big white headphones with cyan accents around her neck; pastel sky-blue and white bikini with cyan trim and a small violet ribbon at the hip; oversized open white zip-up hoodie with long sleeves and a cyan music-note print; white beach sandals; nothing on her wrists. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pulling the open hoodie closed in front of her body with both sleeves, turning her face away. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：驚き（swim_surprised）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair with straight bangs and a bright cyan inner color; cyan eyes; thin soft, muted violet ribbon bow in her hair; exactly one pair of big white headphones with cyan accents around her neck; pastel sky-blue and white bikini with cyan trim and a small violet ribbon at the hip; oversized open white zip-up hoodie with long sleeves and a cyan music-note print; white beach sandals; nothing on her wrists. Change only her facial expression to: surprised, eyes wide open, lips slightly parted, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning back a little, both sleeve-covered hands raised in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a lazy little wave near her face, the other hand resting on the strap of her crossbody bag. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pulling her big headphones up over her ears with both hands, turning her face away. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, weight on one leg, both feet on the ground, glaring sideways with a sharp look. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging her headphones against her chest, shoulders drooping. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning back a little, both hands raised in front of her chest with fingers spread, one foot stepping back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: putting her headphones on with both hands, ready to play, in game mode. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: scratching the back of her head, the other hand hanging loosely at her side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands behind her head, swaying slightly as if listening to music. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 疲れ（手首を押さえる）（tired）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: exhausted, wincing in pain, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hunched slightly, holding her right wrist tightly with her left hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（パー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same snow-white hair with a cyan inner color and soft, muted violet hair ribbon, the same pastel sky-blue hoodie and navy skirt, and the big headphones around her neck. Energetic pose thrusting her open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### めあ（春日 愛（かすが あい）・22）

- 攻略対象・メイドカフェのキャスト（富豪の屋敷の住み込みメイド）
- イメージカラー：ピンク（差し色は金）
- ワンポイント：金のハートの髪留め（アザは立ち絵にもイベントCGにも描かない。会話の文で伝える）

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer with her head tilted, leaning in slightly with her hands clasped together near her chest, as if greeting a customer.

Character: a cute 22-year-old woman who works at a maid café, cheerful and sweet, with a bright smile and eyes that quietly read people. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Glossy long, soft pink hair (pink all over, from root to tip, no black), tied in low twin tails with black-and-pink ribbon bows, and fluffy bangs. Big, sparkling pink eyes with long lashes and soft pink eye makeup, and a sweet smile. A stylish pastel pink and black café uniform in a 'jirai-kei' fashion style: a black dress with puffed sleeves and a lace collar, a frilly white apron with a small heart-shaped pocket, a pink ribbon at the collar, black frilled knee socks, and chunky black platform Mary Jane shoes. A small shiny gold heart hair clip and a row of tiny gold buttons down the front of the dress (her one gold accent). Nothing on her fingers: no rings and no bandages.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**私服：デート・屋敷の外・独り立ちのあと。通常の立ち絵を貼って（casual_normal）**

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, soft pink twin tails (the whole hair is pink from root to tip, no black hair at all), gold heart hair clip, body proportions, art style, and full-body framing at the same size. Change only her outfit to plain, modest everyday clothes that look a little old and carefully looked after: a loose white blouse with long sleeves buttoned at the wrists even though it is summer, a long dusty-pink flared skirt, simple black flat shoes, and a small, worn black shoulder bag. Tie her twin tails with plain black hair ties instead of the ribbon bows. Change the pose to standing quietly with both hands holding the strap of her shoulder bag in front of her, a small, reserved smile. No bruises or marks anywhere. Plain solid light gray background.
```

**水着：海のデート。通常の立ち絵を貼って（swim_normal）**

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Change only her outfit to a cute, tasteful swimsuit for a day at the beach (stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): a soft pink bikini with black lace trim and small black ribbon bows at the hips (a sweet 'jirai-kei' style), worn under a sheer, see-through pale pink long-sleeved cover-up blouse that is open at the front and buttoned only at the wrists; white strappy beach sandals. Keep her soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with black-and-pink ribbon bows, and the small gold heart hair clip. No bruises or marks anywhere. Change the pose to leaning forward toward the viewer with her hands clasped behind her back, head tilted, a sweet, teasing smile. No logos, no text, not based on any real brand. Plain solid light gray background.
```

**水着：笑顔（swim_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) with black-and-pink ribbon bows; gold heart hair clip; soft pink bikini with black lace trim; sheer pale pink long-sleeved cover-up open at the front and buttoned at the wrists; white sandals; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a big, bright, happy smile with her mouth open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a heart shape with both hands in front of her chest, leaning in. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：照れ（swim_blush）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) with black-and-pink ribbon bows; gold heart hair clip; soft pink bikini with black lace trim; sheer pale pink long-sleeved cover-up open at the front and buttoned at the wrists; white sandals; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: blushing deeply and looking away, embarrassed but happy, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands covering her mouth, twisting her body shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：驚き（swim_surprised）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) with black-and-pink ribbon bows; gold heart hair clip; soft pink bikini with black lace trim; sheer pale pink long-sleeved cover-up open at the front and buttoned at the wrists; white sandals; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands over her mouth, leaning back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：笑顔（casual_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a big, bright, happy smile with her mouth open and eyes curved in joy, clearly much happier than the attached image, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning forward toward the viewer and waving with one hand raised near her face, the other hand on the strap of her shoulder bag; this pose must look clearly different from the attached image. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：悲しみ（casual_sad）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging herself, her right hand gently holding the long sleeve of her left arm. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：作り笑い（casual_forced）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a forced, hollow smile with sad eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands clasped stiffly together in front of her, shoulders tense. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：照れ（casual_blush）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: blushing deeply and looking away, embarrassed but happy, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands covering her mouth, twisting her body shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：驚き（casual_surprised）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands raised in front of her chest, leaning back a little. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：困り（casual_troubled）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pressing the tips of her index fingers together in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：目を閉じた笑顔（casual_eyesclosed）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: palms pressed together beside her cheek, head tilted sweetly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：むくれ（casual_pout）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: pouting with puffed cheeks, a little sulky but cute, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands balled into small fists at her sides, leaning forward slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a heart shape with both hands in front of her chest, leaning in. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands covering her mouth, twisting her body shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands balled into small fists at her sides, leaning forward slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging herself, her right hand gently holding her bare left hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands over her mouth, leaning back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding an empty serving tray tightly against her chest with both hands. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pressing the tips of her index fingers together in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: palms pressed together beside her cheek, head tilted sweetly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 作り笑い（forced）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a forced, hollow smile with sad eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands clasped stiffly together near her chest in a too-perfect customer-service pose. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（グー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and ribbon bows, the same café uniform, and the gold heart hair clip. Energetic pose thrusting her clenched fist forward, as if throwing "rock" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### るん（月島 瑠偉・20）

- 攻略対象・地下アイドルのセンター
- イメージカラー：パステルのミントグリーン（差し色は銀）
- ワンポイント：左目の下の泣きぼくろ（素顔の「るい」と共通。正体の伏線）
- るいでは、泣きぼくろと目が残っているかがいちばん大事。ぱっと見では気づかず、見比べると分かるくらいが理想。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer in a cute idol pose, winking, with one hand making a peace sign near her face and the other hand on her hip.

Character: an adorable 20-year-old underground idol, the center of her group, with a slender, slightly androgynous build. Long, fluffy soft pastel mint-green twin tails (clearly green-tinted mint, not blue) with shiny silver star-shaped hair clips (her one silver accent) and see-through mint ribbons. Large sparkling light-blue eyes with star-shaped highlights and a perfect, practiced idol smile. Exactly one tiny, perfectly round dark-brown dot-shaped mole on her upper cheek, just below the outer corner of the eye on the left side of the picture as the viewer sees it: a simple small dot, not a tear, not a teardrop, not a drop shape. No other moles or marks anywhere on her face (none near the mouth). A completely flat chest, no visible bust. A stylish soft pastel mint-green and white idol stage costume: a frilled top with a big ribbon at the chest, puffed sleeves, a layered tulle skirt with small star motifs, white lace gloves, and white knee-high boots with mint ribbons. No microphone anywhere.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**水着：海のデート。通常の立ち絵を貼って（swim_normal）**

```
Edit the attached image. Keep the same character exactly: same face, light-blue eyes, the one tiny round mole below the eye, the same bangs, the long soft pastel mint-green twin tails with silver star clips, body proportions (slender, slightly androgynous, a completely flat chest), art style, and full-body framing at the same size. Change only the outfit to a cute idol-style swimsuit for a day at the beach (stylish, not revealing, like a summer outfit in a commercial dating sim): a pastel mint-green and white two-piece swimsuit whose top is a wide layered ruffle off-shoulder top that fully covers the chest, high-waisted mint swim bottoms with a short white frilled swim skirt, a thin silver star anklet, and white beach sandals. Remove the gloves and boots. Change the pose to an idol pose on the beach: one hand making a peace sign near her face, the other on her hip, a bright, practiced idol smile with a playful wink. No logos, no text, not based on any real brand. Plain solid light gray background.
```

**水着：笑顔（swim_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, slightly androgynous build and a completely flat chest (he is a young man dressed as the idol); light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot), no other moles; slender, slightly androgynous build with a completely flat chest; pastel mint-green and white ruffle off-shoulder swim top that fully covers the chest; high-waisted mint swim bottoms with a short white frilled swim skirt; thin silver star anklet; white beach sandals; no gloves, no boots, no microphone. Change only her facial expression to: a big, bright idol smile, eyes sparkling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands making a heart shape in front of her chest, leaning toward the viewer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：照れ（swim_blush）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, slightly androgynous build and a completely flat chest (he is a young man dressed as the idol); light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot), no other moles; slender, slightly androgynous build with a completely flat chest; pastel mint-green and white ruffle off-shoulder swim top that fully covers the chest; high-waisted mint swim bottoms with a short white frilled swim skirt; thin silver star anklet; white beach sandals; no gloves, no boots, no microphone. Change only her facial expression to: blushing, a shy, genuine smile instead of the idol smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding one twin tail with both hands in front of her mouth, looking away. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：驚き（swim_surprised）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, slightly androgynous build and a completely flat chest (he is a young man dressed as the idol); light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot), no other moles; slender, slightly androgynous build with a completely flat chest; pastel mint-green and white ruffle off-shoulder swim top that fully covers the chest; high-waisted mint swim bottoms with a short white frilled swim skirt; thin silver star anklet; white beach sandals; no gloves, no boots, no microphone. Change only her facial expression to: surprised, eyes wide open, lips slightly parted, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands raised in front of her chest, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a perfect idol pose, winking and making a finger heart toward the viewer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands pressed against her flushed cheeks, shoulders raised shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on her hip, pointing at the viewer like scolding a fan. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms hanging down, hands loosely clasped in front of her skirt, shoulders drooping. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands raised in front of her chest with fingers spread, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands clasped tightly together in front of her chest, standing straight in a firm stage stance. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on her hip, the other index finger touching her cheek, head tilted. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms raised high in a cheerful idol cheer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- こらえた笑顔（holding）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: a strained idol smile, as if holding back tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a half-hearted idol pose, one hand gripping the hem of her skirt. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（チョキ）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same soft pastel mint-green twin tails, the same mint and white idol costume, and a tiny round dark dot-shaped mole just below the eye on the left side of the picture as the viewer sees it (a simple small dot, not a tear and not a drop shape). Energetic pose thrusting a V sign with her index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### 井上（井上 一花・20）

- 攻略対象・同じ大学のゼミ仲間（元ジャンブレ Jr. チャンピオン）
- イメージカラー：紺（差し色は深い緑）
- ワンポイント：大きめの黒縁の伊達メガネ（変装）。山場の解決で外す
- 10歳のころの服は、ふつうの夏の私服（ゼッケンなし）。10歳のころの絵は、家で昔の動画を見る回想（dlg_inoue_past）にだけ出る。回想の背景は白黒（flashback_arena。今の arena を白黒にして、まわりを暗くした）。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer with a cool, composed posture, one hand pushing up her glasses and the other holding a paperback book in a plain navy bookstore cover with a deep forest-green ribbon bookmark against her chest.

Character: a pretty 20-year-old university student with a cool, dry personality who keeps people at arm's length, but is quietly cute. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Glossy straight black hair in a neat chin-length bob with soft bangs and a thin deep forest-green hairpin (her one green accent). Calm, sharp deep-blue eyes with long lashes that seem to read everything, and a faint, knowing look. Large round black-rimmed glasses with clear lenses, worn as a disguise. Neat, stylish campus fashion: a slightly oversized navy knit cardigan worn off the shoulders over a white collared blouse with a thin deep forest-green ribbon tie, a dark pleated midi skirt, sheer black tights, and brown loafers. A small leather shoulder bag.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**10歳のころ（10年前の回想）：通常の立ち絵を貼って（young_normal）**

```
Edit the attached image. Keep the same character recognizable: same face shape, calm deep-blue eyes, and art style, at the same full-body framing and size. Make her look like a 10-year-old elementary school girl: much shorter, a round, childlike face with soft cheeks, and small, young proportions. The same glossy straight black hair, but in a short bob with neat bangs and a small deep forest-green hairpin, and no glasses. Change her outfit completely (nothing from the adult outfit remains: no cardigan, no tights, no loafers). Ordinary, casual summer clothes a 10-year-old girl would wear on a day out: a navy and white horizontal-striped short-sleeved T-shirt, a light-blue denim skirt just above the knees, white ankle socks, and navy canvas sneakers. A small round star-shaped charm hanging from her wrist strap. No number bib, no name tag, no badge, nothing pinned on her clothes. A serious, focused face, looking straight ahead, standing straight with her hands at her sides. No logos, no readable text. Plain solid light gray background.
```

**10歳のころの笑顔：上の10歳のころの絵を作った会話で（young_smile）**

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: a bright, innocent, happy smile.
```

**10歳のころのあわてた顔：上の10歳のころの絵を作った会話で（young_surprised）**

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: flustered and surprised, eyes wide, as if she realized she said something wrong.
```

**水着：海のデート。通常の立ち絵を貼って（swim_normal）**

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Change only her outfit to a cute, tasteful swimsuit for a day at the beach (stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): a simple, elegant navy halter-neck one-piece swimsuit with a thin deep forest-green line along the neckline, worn under a thin white button-up beach shirt that is open at the front with the sleeves rolled up to the elbows; navy flip-flops. Keep her large round black-rimmed glasses and the thin deep forest-green hairpin. In one hand she holds a small white tube of sunscreen (no text on it). Change the pose to standing coolly with her weight on one leg, the free hand pushing up her glasses, a dry, slightly unimpressed look. No logos, no text, not based on any real brand. Plain solid light gray background.
```

**水着：笑顔（swim_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy halter-neck one-piece swimsuit with a thin deep forest-green line; thin white beach shirt worn open with rolled sleeves; navy flip-flops; a small white tube of sunscreen with no text. Change only her facial expression to: a small, quiet, satisfied smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding the sunscreen tube against her chest with both hands. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：照れ（swim_blush）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy halter-neck one-piece swimsuit with a thin deep forest-green line; thin white beach shirt worn open with rolled sleeves; navy flip-flops; a small white tube of sunscreen with no text. Change only her facial expression to: blushing, looking away, trying to stay composed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pushing up her glasses with one finger to hide her face, the other arm crossed under it. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：驚き（swim_surprised）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy halter-neck one-piece swimsuit with a thin deep forest-green line; thin white beach shirt worn open with rolled sleeves; navy flip-flops; a small white tube of sunscreen with no text. Change only her facial expression to: eyes wide behind her glasses, caught off guard, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand raised to her chest, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her paperback book against her chest, a small, quiet smile. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hiding the lower half of her face behind her paperback book. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: snapping her paperback book shut, arms crossed. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: gripping the strap of her shoulder bag tightly with both hands, looking down. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: eyes wide behind her glasses, one hand raised to her chest, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pushing up her glasses with one finger, a sharp glint on the lenses. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her neck, looking off to the side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her paperback book behind her back, head tilted. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 冷たい（見透かす）（cold）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: a cool, detached look with a faint knowing smirk, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, one hand pushing up her glasses. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（グー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same black bob, the same navy cardigan and deep forest-green ribbon tie, and the black-rimmed glasses. Energetic pose thrusting her clenched fist forward, as if throwing "rock" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### なーちゃん（七海 夏希・20）

- 攻略対象・ジャンブレ好きの嘘つき
- イメージカラー：向日葵の黄色（差し色はさくらんぼの赤）
- ワンポイント：左手首の病院のリストバンド（本人は「フェスの」と嘘をつく）
- 色白なのは病気のさりげない伏線。顔色が悪く見えすぎると最初から重くなるので、明るさ優先で出方を見て調整する。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer, leaning forward energetically and holding out her fist toward the viewer as if challenging them to rock-paper-scissors. Her slim legs stay straight and natural, feet about hip-width apart, no wide stance.

Character: a cheerful, adorable 20-year-old woman who loves rock-paper-scissors more than anything and is always grinning. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body. Fluffy light brown hair in a messy side ponytail tied with a big cherry-red scrunchie, with a single small sunflower hair clip. Big, lively amber eyes with sparkling highlights and a mischievous grin showing a small fang. A cute, stylish summer-festival look (no rock-paper-scissors prints anywhere): a sunny-yellow and white gingham short-sleeved blouse with a scoop neckline open just enough to show a little cleavage (a casual summer look, more modest than an off-the-shoulder top, shoulders covered), a short ruffled hem and small puffed sleeves, white high-waisted denim shorts with a slim yellow belt, chunky white platform sandals, a small plain woven straw shoulder bag, and a thin gold anklet. A thin white plastic ID wristband, like the ones used in hospitals, on her left wrist. A delicate, fair complexion.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**入院着：病室の場面。通常の立ち絵を貼って（hospital_normal）**

```
Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown side ponytail with the big cherry-red scrunchie, body proportions, art style, and full-body framing at the same size. Remove the sunflower hair clip. Change only her outfit to a hospital patient's clothes: a loose light-blue pajama-style hospital gown top and matching pants with a faint check pattern, a pale-yellow knitted cardigan draped over her shoulders, and simple white hospital slippers. Keep the thin white plastic hospital wristband on her left wrist. Change the pose to standing with her hands behind her back, leaning forward a little with a cheeky grin, as if nothing were wrong. A slightly paler complexion, but still bright and cute, not sickly. Plain solid light gray background.
```

**すぴかの衣装：手作りの衣装を主人公にだけ見せる場面。通常の立ち絵を貼って（spika_smile）**

```
Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown side ponytail with the big cherry-red scrunchie, body proportions, art style, and full-body framing at the same size. Remove the sunflower hair clip. Change only her outfit to a handmade cosplay costume of an original magical-girl heroine whose motif is a single bright star: a short white dress with a pale-lavender layered skirt, puffed short sleeves, a big star-shaped yellow felt brooch at the chest, small hand-sewn yellow felt stars along the hem (a little uneven, clearly homemade), a short lavender cape tied at the neck with a ribbon, white knee socks and white canvas sneakers, and a small star hair clip next to the scrunchie. A few visible safety pins and slightly uneven seams show she made it herself. Keep the thin white plastic hospital wristband on her left wrist. No sailor collar, no school-uniform look, no tiara, no wand, no wings. Change the pose to twirling on one foot with the skirt and cape swirling, both arms open, smiling brightly. Plain solid light gray background.
```

**メイド服：ぱすてるで一日だけ働く場面（dlg_nana_maid_work）。通常の立ち絵を貼って（maid_normal）**

```
Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown side ponytail with the big cherry-red scrunchie and the single small sunflower clip, body proportions (slender, long slim legs, the fuller but natural bust), art style, and full-body framing at the same size. Change only her outfit to an original maid-café uniform in cherry red and white (clearly different from a black-and-pink uniform): a cherry-red short-sleeved dress with puffed sleeves and a flared knee-length skirt with a white petticoat peeking out, a laced-up red corset-style bodice that shapes her waist, a sweetheart neckline with white frilled trim that shows a little cleavage (tasteful, not deeply open), a frilly white apron, a white frilled maid headband, white knee socks and red Mary Jane shoes. Keep the thin white plastic hospital wristband on her left wrist. No logo, no text. Change the pose to a cheerful maid greeting: a slight bow with both hands held together in front of her apron, smiling at the viewer. Plain solid light gray background.
```

**水着：海のデート。通常の立ち絵を貼って（swim_normal）**

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an adult woman in her twenties, with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body. Change only her outfit to a cute, tasteful swimsuit for a day at the beach (stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): a sunny-yellow and white gingham bikini with small ruffles along the edges (matching her usual blouse) and cherry-red string ties at the hips; a thin gold anklet; white beach sandals. Keep the light brown side ponytail with the big cherry-red scrunchie, the single small sunflower hair clip, and the thin white plastic hospital ID wristband on her left wrist. A delicate, fair complexion. Change the pose to jumping lightly toward the viewer with one arm raised high and the other making a peace sign (scissors), a big grin showing her small fang. No logos, no text, not based on any real brand. Plain solid light gray background.
```

**水着：笑顔（swim_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body; adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; sunny-yellow and white gingham ruffled bikini with cherry-red string ties; thin gold anklet; white beach sandals; thin white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy grin showing her small fang, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: thrusting a big peace sign (scissors) toward the viewer, leaning forward. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：照れ（swim_blush）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body; adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; sunny-yellow and white gingham ruffled bikini with cherry-red string ties; thin gold anklet; white beach sandals; thin white hospital wristband on her left wrist. Change only her facial expression to: blushing, laughing it off, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her head with one hand, the other hand on her hip. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**水着：驚き（swim_surprised）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body; adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; sunny-yellow and white gingham ruffled bikini with cherry-red string ties; thin gold anklet; white beach sandals; thin white hospital wristband on her left wrist. Change only her facial expression to: surprised, eyes wide open, mouth open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms raised in surprise, standing on her toes, as if cold water just touched her feet. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**入院着：笑顔（hospital_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and no sunflower clip; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a small peace sign (scissors) beside her face. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**入院着：真剣（hospital_serious）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and no sunflower clip; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding out her fist toward the viewer as a challenge, ready to play rock-paper-scissors. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**入院着：泣き笑い（hospital_tearsmile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and no sunflower clip; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: crying, but smiling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: wiping tears with the back of one hand, the other hand making a small peace sign. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**すぴかの衣装：ふつう（spika_normal）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a small star hair clip, no sunflower clip; small fang; the handmade star costume: short white dress, pale-lavender layered skirt, yellow felt star brooch, uneven felt stars on the hem, short lavender cape, white knee socks, white canvas sneakers; thin white hospital wristband on her left wrist. Change only her facial expression to: a nervous little smile, waiting for an opinion, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: standing with both hands holding the edge of her cape in front of her, peeking up at the viewer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**すぴかの衣装：照れ（spika_blush）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a small star hair clip, no sunflower clip; small fang; the handmade star costume: short white dress, pale-lavender layered skirt, yellow felt star brooch, uneven felt stars on the hem, short lavender cape, white knee socks, white canvas sneakers; thin white hospital wristband on her left wrist. Change only her facial expression to: blushing deeply, happy and embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her head, laughing it off, the cape hanging down. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**メイド服：笑顔（maid_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and one small sunflower clip; small fang; slender figure with long slim legs and a fuller but natural, proportionate bust; the cherry-red and white maid-café uniform: puffed short sleeves, laced-up red corset-style bodice, sweetheart neckline with white frilled trim showing a little cleavage (not deeply open), frilly white apron, white frilled maid headband, flared knee-length skirt, white knee socks, red Mary Jane shoes; thin white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a small heart shape with both hands in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**メイド服：困り顔（maid_troubled）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and one small sunflower clip; small fang; slender figure with long slim legs and a fuller but natural, proportionate bust; the cherry-red and white maid-café uniform: puffed short sleeves, laced-up red corset-style bodice, sweetheart neckline with white frilled trim showing a little cleavage (not deeply open), frilly white apron, white frilled maid headband, flared knee-length skirt, white knee socks, red Mary Jane shoes; thin white hospital wristband on her left wrist. Change only her facial expression to: flustered and embarrassed, an awkward smile, cheeks red, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging a round silver serving tray to her chest with both arms. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**メイド服：泣き笑い（maid_tearsmile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and one small sunflower clip; small fang; slender figure with long slim legs and a fuller but natural, proportionate bust; the cherry-red and white maid-café uniform: puffed short sleeves, laced-up red corset-style bodice, sweetheart neckline with white frilled trim showing a little cleavage (not deeply open), frilly white apron, white frilled maid headband, flared knee-length skirt, white knee socks, red Mary Jane shoes; thin white hospital wristband on her left wrist. Change only her facial expression to: crying, but smiling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: wiping tears with the back of one hand, holding a small signed card to her chest with the other. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: thrusting a big peace sign (scissors) toward the viewer, leaning forward. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her head, laughing it off. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both fists pushed down by her sides, leaning forward, feet planted firmly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her left wrist with the hospital wristband in her right hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms raised in surprise, standing on her toes. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding out her fist toward the viewer as a challenge, ready to play rock-paper-scissors. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands behind her back, rocking on her heels, eyes darting away as if caught in a lie. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms spread wide, standing happily. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 泣き笑い（tearsmile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: crying, but smiling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: wiping tears with the back of one hand, the other hand making a small peace sign. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（チョキ）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same light brown side ponytail with the cherry-red scrunchie and one sunflower clip, the same yellow gingham short-sleeved blouse and white shorts, and the white wristband on her left wrist. Energetic pose thrusting a V sign with her index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### 主人公（（名前はプレイヤーが決める）・20）

- 主人公・振られたばかりの大学生
- イメージカラー：ネイビーと黒
- ワンポイント：目が完全に隠れるほど長い前髪（目は絶対に見せない）
- ギャルゲーの主人公らしく、目は前髪で隠す。基本はクールでかっこいい。照れ顔はヒロインの前だけの差分。目が見えたら「Make the bangs longer so his eyes are completely hidden.」と送る。ちびキャラがグーなのは「最初は絶対グー」のクセから。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing in a relaxed, cool stance with his weight on one leg, one hand in his pants pocket and the other hanging loosely, his body turned slightly to the side, his face toward the viewer.

Character: a handsome, cool 20-year-old university student, the protagonist of a Japanese dating sim. Quiet and composed; he rarely shows his feelings. Sleek, slightly messy jet-black hair with long, heavy bangs that completely cover his eyes, so his eyes are never visible; a clean, sharp jawline and a calm, neutral mouth with the faintest hint of a smile. Tall and slim. Simple but stylish summer fashion: an open dark navy short-sleeve shirt over a plain white T-shirt, a thin silver chain necklace, black slim-fit pants, and clean white low-top sneakers. A chunky, square sports smartwatch on his left wrist, the official watch of the rock-paper-scissors tournament: a deep teal (dark blue-green) body and strap, a screen glowing soft light blue, and two small amber buttons on the side (no text, no logo on it).

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**後ろ姿：イベントCGに貼る用（back）**

```
Same character, same outfit and art style, seen from behind at a slight angle, standing with his right fist clenched at his side, facing an unseen opponent.
```

表情差分:

- ふっと笑う（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: jet-black hair with long, heavy bangs that completely cover his eyes (never show his eyes); open dark navy short-sleeve shirt over a white T-shirt; thin silver chain; black pants; white sneakers; chunky square deep-teal smartwatch on his left wrist with a glowing light-blue screen and two small amber buttons. Change only his facial expression to: a small, cool half-smile; his eyes stay hidden by his bangs, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand in his pants pocket, the other hand raised in a casual wave. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ショック（shock）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: jet-black hair with long, heavy bangs that completely cover his eyes (never show his eyes); open dark navy short-sleeve shirt over a white T-shirt; thin silver chain; black pants; white sneakers; chunky square deep-teal smartwatch on his left wrist with a glowing light-blue screen and two small amber buttons. Change only his facial expression to: shocked, mouth hanging open; his eyes stay hidden by his bangs, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: frozen stiffly with both hands half-raised, shoulders hunched, a big drop of sweat on his temple. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（グー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same jet-black hair with bangs covering his eyes and the same navy shirt over a white T-shirt. Energetic pose thrusting his clenched fist forward, as if throwing "rock" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### しゃる（朝倉 灯（ともる）・20）

- 攻略対象外・主人公の挑戦を撮る配信者
- イメージカラー：オレンジ
- ワンポイント：使った形跡のないエプロン（料理をしない）

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, facing the viewer, cheerfully waving with one hand and holding a smartphone in the other as if filming himself.

Character: a cheerful, puppy-like 20-year-old man who runs a tiny video channel and is always upbeat. Fluffy orange-brown hair with his bangs pinned back by two colorful hair clips, bright round orange eyes, and a wide, energetic smile. Playful streamer-style street fashion: an oversized white graphic T-shirt, a loose orange overshirt with rolled-up sleeves, baggy denim pants, and colorful high-top sneakers. A spotless orange cooking apron on top that looks like it has never been used, and a small clip-on microphone on the collar.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: a wide, energetic smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding his smartphone up as if filming, other hand waving big. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: surprised, eyes wide open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: nearly dropping his smartphone, fumbling to catch it. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 寂しい笑顔（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: a sad smile, looking down, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: looking down at his smartphone screen, the other hand gripping the edge of his apron. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（パー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same fluffy orange-brown hair with the two colorful hair clips, the orange overshirt over the white graphic T-shirt, and the spotless orange apron. Energetic pose thrusting his open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### フライ（早瀬 翔（仮）・24）

- 攻略対象外・峠の走り屋（裏ボスに繋がるキーマン）
- イメージカラー：赤
- ワンポイント：レーシングジャケットと、くるくる回す車のキー
- 見た目は仮。ヒロイン時代の女性版のプロンプトは DevTools/OnHold/fly/ にある。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, leaning back against an invisible car with his arms loosely crossed, a car key dangling from one finger, grinning confidently at the viewer.

Character: a cool, good-looking 24-year-old man, the fastest street racer on the city's mountain pass, cocky and loud-mouthed but kind-hearted. Spiky dark red-brown hair swept back, sharp red eyes, and a bold grin showing his teeth. A black racing jacket with red stripes worn open over a white T-shirt, black slim cargo pants, fingerless driving gloves, and chunky black boots. A small silver earring.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- ニヤリ（smirk）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: swept-back red-brown hair; red eyes; small silver earring; black racing jacket with red stripes; fingerless gloves. Change only his facial expression to: a cocky grin, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pointing his thumb at himself proudly, car key dangling from his other hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: swept-back red-brown hair; red eyes; small silver earring; black racing jacket with red stripes; fingerless gloves. Change only his facial expression to: terrified, eyes wide, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: stepping back with arms flailing, the car key flying from his hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 冷や汗（見なかったことに）（sweat）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: swept-back red-brown hair; red eyes; small silver earring; black racing jacket with red stripes; fingerless gloves. Change only his facial expression to: a stiff, blank face, cold sweat, pretending nothing happened, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: standing stiffly with both hands raised slightly, looking away to the side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（パー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same swept-back red-brown hair and the black racing jacket with red stripes. Energetic pose thrusting his open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### ワフワフさん（犬飼 善三（中の人）・50）

- 攻略対象外・着ぐるみの怪しいおじさん（裏ボスへの導線）
- イメージカラー：くすんだ茶色
- ワンポイント：少し古びて毛玉だらけの、たぬきの着ぐるみ。子どもにだけ配る赤い風船
- 着ぐるみなので表情は変わらない。表情差分はポーズで出す。実在のマスコットに似ないよう、毎回確かめる。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look.

Full-body illustration of an original visual novel character, standing in a slightly stiff pose, holding a bunch of red balloons in one paw and waving with the other.

Character: an original, slightly shabby homemade-looking mascot costume of a round, chubby tanuki (Japanese raccoon dog). Warm brown fur with a dark brown mask around the eyes, a cream-colored round belly, small round ears, and a big fluffy striped tail. Clearly old and well-worn: the fur has gone dull, matted and pilled, a few visible seams and a small mended patch, slightly faded colors. Big round black eyes with a fixed, unreadable stare, and a small red bow tie. It looks cute from far away and a little unsettling up close. An original design, not based on or resembling any existing mascot, anime, or video game tanuki character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**中の人：面会室の一枚絵に貼る用（inner）**

```
The man who wears the costume, without it: a short, gentle-looking man in his 50s with thinning hair, sweat-damp hair stuck to his forehead, a plain gray T-shirt, sitting tired and sad on a metal chair. Same anime art style.
```


バトル用ちびキャラ（パー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same shabby, matted tanuki costume, the fixed round black eyes and the small red bow tie. Energetic pose thrusting its open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### ヤンキー（（名前なし）・19）

- 対戦相手・チュートリアルの相手
- イメージカラー：赤紫
- ワンポイント：きっちり固めたリーゼント

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing with a swagger, leaning forward and glaring at the viewer, one fist raised.

Character: a 19-year-old delinquent from the neighborhood, more comical and lovable than scary. A tall, glossy pompadour hairstyle, thin eyebrows, sharp but youthful eyes, and a toothpick in his mouth. A long, embroidered dark purple school-style jacket with dragon and flower embroidery (pictures only, no kanji or letters) worn open over a white undershirt, baggy pants, and sandals. An original design, not resembling any famous anime or manga character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: tall glossy pompadour; thin eyebrows; toothpick in his mouth; open embroidered dark purple jacket over a white undershirt; baggy pants; sandals. Change only his facial expression to: furious, teeth bared, the toothpick clenched in his teeth, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning forward and pointing at the viewer, other fist clenched at his side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ニヤリ（grin）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: tall glossy pompadour; thin eyebrows; toothpick in his mouth; open embroidered dark purple jacket over a white undershirt; baggy pants; sandals. Change only his facial expression to: a cocky, confident grin with the toothpick tilted up, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, chin raised, leaning back with his weight on one leg. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（グー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same pompadour, the toothpick, and the open purple jacket. Energetic pose thrusting his clenched fist forward, as if throwing "rock" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### チャンピオン（（名前は未定）・28）

- 対戦相手・決勝の王者（4日目の駅前カップに飛び入りしてくる）
- イメージカラー：黒と金
- ワンポイント：黒地に金のラインのジャージ。手首に古いテーピング
- 見た目は仮。違ったら言ってもらえれば直す。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing still with arms crossed, looking down at the viewer with calm, cold confidence.

Character: a handsome 28-year-old reigning rock-paper-scissors champion with an intimidating, quiet presence, like a rival character in a sports anime. Slicked-back dark hair with a few loose strands, sharp narrow golden eyes, a thin scar on his chin. A black track jacket with gold lines, zipped halfway, black pants, and old athletic tape wrapped around his right wrist.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- わずかに笑う（calm）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: slicked-back dark hair; sharp narrow golden eyes; thin scar on the chin; black track jacket with gold lines zipped halfway; old athletic tape on the right wrist. Change only his facial expression to: a thin, almost invisible smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms still crossed, chin slightly raised. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 冷たい目（cold）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: slicked-back dark hair; sharp narrow golden eyes; thin scar on the chin; black track jacket with gold lines zipped halfway; old athletic tape on the right wrist. Change only his facial expression to: cold, sharp eyes, no smile at all, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms uncrossed, one hand slowly raised in front of him as if about to throw a hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（チョキ）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same slicked-back hair and the black-and-gold track jacket. Energetic pose thrusting a V sign with his index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### 宇宙人（（裏ボス））

- 裏ボス・ジャンケンの発祥者を名乗る
- イメージカラー：青白い光
- ワンポイント：たくさんの触手のうち3本の先が、グー・チョキ・パーの形の小さな手になっている
- 人型だと気持ち悪く見えるので、タコ・クラゲのような姿にしている。人の体が出たら「No human body.」と送る。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. This is not a human character; do not give it a human body.

Full-body illustration of an original visual novel character, floating in the air with its tentacles spread out in a wide circle, facing the viewer.

Character: an original, non-humanoid alien shaped like a floating octopus or jellyfish. A big, round, smooth dome head that glows a soft blue-white from inside, with exactly two large black glossy eyes side by side (two eyes only, not one or three) and no mouth. Below the head, many long, wavy, semi-transparent tentacles that fade to violet at the tips. Three of the tentacles end in small, smooth hands: one is clenched as rock, one makes a scissors V sign, and one is an open paper palm. A thin metallic ring floats around its head like a halo. Strange and a little eerie, but also a bit cute and comical, not gross. No human body, no human limbs. Not based on any existing alien character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```


バトル用ちびキャラ（パー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same round glowing dome head with its two big eyes and the wavy tentacles with rock, scissors and paper hands. Energetic pose thrusting its open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### あき（秋山 誠・20）

- 攻略対象外・主人公の幼なじみで相棒（解説役）
- イメージカラー：カーキ
- ワンポイント：付箋だらけのボロボロのノート（ジャンブレのデータ帳）
- ノートは、試合前に相手のクセを教えてくれる解説役のしるし。主人公より少し目立たない程度に。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, facing the viewer in a relaxed pose, raising one hand in a casual greeting, with a notebook tucked under his other arm.

Character: a good-natured, good-looking 20-year-old university student, the main character's childhood friend and self-appointed rock-paper-scissors analyst. Short, messy light brown hair with a few strands sticking up, warm amber eyes that droop slightly, and a friendly, easygoing grin. Relaxed but stylish summer outfit: an open khaki short-sleeve camp-collar shirt over a white T-shirt, olive cargo shorts, a canvas tote bag, and sporty sandals. A ballpoint pen tucked behind one ear and a battered notebook stuffed with colorful sticky notes.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light brown messy hair; amber eyes; pen behind one ear; open khaki shirt over a white T-shirt; notebook with sticky notes. Change only his facial expression to: a friendly, cheerful smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: giving a thumbs-up, notebook tucked under his other arm. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ニヤリ（grin）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light brown messy hair; amber eyes; pen behind one ear; open khaki shirt over a white T-shirt; notebook with sticky notes. Change only his facial expression to: a teasing grin, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on his chin, holding the notebook against his side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（解説中）（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light brown messy hair; amber eyes; pen behind one ear; open khaki shirt over a white T-shirt; notebook with sticky notes. Change only his facial expression to: serious and focused, as if explaining a strategy, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding the open notebook toward the viewer and pointing at a page with his pen. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light brown messy hair; amber eyes; pen behind one ear; open khaki shirt over a white T-shirt; notebook with sticky notes. Change only his facial expression to: surprised, eyes wide open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: jumping back slightly, nearly dropping the notebook, pen flying. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- あせる（あきれる）（sweat）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light brown messy hair; amber eyes; pen behind one ear; open khaki shirt over a white T-shirt; notebook with sticky notes. Change only his facial expression to: an awkward, exasperated face with a drop of sweat on his temple, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding a pink paper fan (uchiwa) limply in one hand, other hand scratching the back of his head. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（グー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same messy light brown hair, the open khaki camp-collar shirt over a white T-shirt, the pen behind the ear and the sticky-note notebook. Energetic pose thrusting his clenched fist forward, as if throwing "rock" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### エドガー（（ジャンク屋の店主）・41）

- 攻略対象外・デンキ街のジャンク屋の店主（宇宙人への対抗手段をくれる）
- イメージカラー：ネオングリーンとさび色
- ワンポイント：ネオングリーンのモヒカンと、両腕にじゃらじゃら巻いた分解途中のスマートウォッチ
- どこの国の人かは決めない（見た目で国籍を決めつけない）。2026-12-06：おじいさんすぎて地味だったので、40歳くらいの濃いキャラにした。UFOとガジェットのオタク。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, leaning toward the viewer with a huge, mischievous grin, one hand raised in a dramatic "listen to this!" gesture with the index finger up, the other hand twirling a soldering iron like a gunslinger.

Character: a tall, wiry, wildly eccentric man around 40 who runs a cluttered junk electronics shop and is obsessed with UFOs and gadgets. Loud, theatrical and unforgettable, a little suspicious at first glance but clearly lovable. A neon-green mohawk with shaved sides, thick sideburns, a sharp jaw with stubble, wide light-green eyes full of excitement, and a big toothy grin. Chunky orange-lensed welding goggles pushed up on his forehead and a tiny homemade antenna clipped over one ear. A rust-orange mechanic's jumpsuit with the top half pulled down and tied at the waist by the sleeves, over a black tank top; a work belt with a soldering iron holstered like a pistol, pliers and coiled wires; heavy, scuffed boots. Both forearms are covered in several opened-up smartwatches and cable bracelets, and fingerless work gloves. Patches shaped like planets, rockets and a flying saucer (pictures only, no text) on the jumpsuit. An original character, not resembling any famous character from anime, film or video games.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 得意げ（happy）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neon-green mohawk with shaved sides; thick sideburns and stubble; light-green eyes; orange-lensed welding goggles on his forehead; tiny antenna over one ear; rust-orange jumpsuit tied at the waist over a black tank top; soldering iron in a holster; opened-up smartwatches on both forearms; fingerless gloves. Change only his facial expression to: a proud, beaming toothy grin with his chest puffed out, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands on his hips, chest puffed out, the soldering iron back in its holster. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 落ち込む（ノー…）（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neon-green mohawk with shaved sides; thick sideburns and stubble; light-green eyes; orange-lensed welding goggles on his forehead; tiny antenna over one ear; rust-orange jumpsuit tied at the waist over a black tank top; soldering iron in a holster; opened-up smartwatches on both forearms; fingerless gloves. Change only his facial expression to: dismayed and heartbroken, eyebrows drooping, mouth open in a silent "no", with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands pressed against his cheeks, shoulders slumped, mohawk drooping a little. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（機械の話）（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neon-green mohawk with shaved sides; thick sideburns and stubble; light-green eyes; orange-lensed welding goggles on his forehead; tiny antenna over one ear; rust-orange jumpsuit tied at the waist over a black tank top; soldering iron in a holster; opened-up smartwatches on both forearms; fingerless gloves. Change only his facial expression to: suddenly sharp and serious, the orange welding goggles pulled down over his eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding a tiny circuit board up to the light with tweezers. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### 風船の女の子（（名前は出さない）・7）

- 攻略対象外・ワフワフさんに一度も負けない子（宇宙人の本当の狙い）
- イメージカラー：赤（風船）と水色
- ワンポイント：赤い風船と、水色のボーダーTシャツ
- 子どもの頭身（約4.5頭身）。名前は出さない。2026-12-06：赤いスカートだと「トイレの花子さん」っぽく、黄色いTシャツとデニムはなーちゃんとかぶるので、水色のボーダーTシャツと紺の短パンにした。赤は風船だけ。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Child proportions: a small elementary-school child about 7 years old, about 4.5 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, standing with her feet apart, holding the string of one red balloon in one hand and making a proud V sign with the other.

Character: an ordinary, energetic little girl about 7 years old who lives in the neighborhood. Fair, light skin like other Japanese children, with only slightly rosy cheeks (not tanned, not dark-skinned). Black hair in two short, bouncy pigtails tied with light-blue hair ties, big round dark-brown eyes, a band-aid on one cheek. A straw hat with a light-blue ribbon pushed back on her head, a light-blue and white horizontal-striped T-shirt, navy blue shorts, a small crossbody pouch shaped like a cat's face, white socks, and white sneakers with light-blue lines. One red balloon on a white string floats above her. A cool, sporty, boyish summer look in blue and white, so the red balloon stands out. No yellow clothes, no denim, no overalls, no sunflowers, no skirt. Nothing that looks like a ghost story or a doll. An original design, not resembling any famous anime character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- にっこり（勝った）（happy）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: a small 7-year-old child, about 4.5 heads tall; fair light skin (not tanned); black hair in two short pigtails with light-blue hair ties; dark-brown eyes; band-aid on one cheek; straw hat with a light-blue ribbon; light-blue and white striped T-shirt; navy shorts; small cat-face crossbody pouch; white sneakers. Change only her facial expression to: a big, proud smile showing a missing front tooth, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding the balloon string up high with one hand and waving with the other. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- さみしい（しぼんだ風船）（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: a small 7-year-old child, about 4.5 heads tall; fair light skin (not tanned); black hair in two short pigtails with light-blue hair ties; dark-brown eyes; band-aid on one cheek; straw hat with a light-blue ribbon; light-blue and white striped T-shirt; navy shorts; small cat-face crossbody pouch; white sneakers. Change only her facial expression to: quiet and lonely, looking down, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding the string of a deflated, shriveled red balloon that hangs limply by her feet, other hand clutching the strap of her cat pouch. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### 小山（小山 昴（こやま すばる）・32）

- 攻略対象外・星見電機の若社長（宇宙人に洗脳されている。59日目に戦う）
- イメージカラー：濃紺と銀
- ワンポイント：ゆるいウェーブの紺色の髪と、仕立てのいい濃紺のスーツ、襟の小さな星のピンバッジ
- バトルのちびキャラは、洗脳されている姿（目が青く光る）。立ち絵の「うつろ（blank）」も目が青く光る。2026-12-06：くたびれたおじさんから、かっこいいエリート若社長に変えた。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing confidently with one hand in his trouser pocket, the other hand lightly adjusting his cuff so that a sleek black smartwatch shows on his wrist, giving the viewer a calm, charming smile.

Character: a cool, handsome 32-year-old elite young company president, the founder of a fast-growing local smartwatch maker, like the stylish young CEO in a TV drama. Glossy dark navy-blue hair (clearly deep navy, not black), in soft loose waves with a neat center part, ear-length, sharp but gentle deep-indigo eyes, a clean-shaven, refined face. No glasses. A perfectly tailored dark navy three-piece suit with a crisp white shirt and a slim silver-gray tie, a tiny silver star-shaped pin on his lapel (he loves stargazing), polished black leather shoes, and a sleek black smartwatch on his left wrist. Smart, charismatic and a little mysterious, but not evil-looking. An original design, not resembling any famous anime character or real person.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 笑顔（星の話）（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy dark navy-blue hair in soft loose waves with a center part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: a warm, boyish smile, as if talking about his favorite hobby, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pointing up at the sky with one finger, his suit jacket unbuttoned. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- さみしい（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy dark navy-blue hair in soft loose waves with a center part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: a sad, apologetic smile, eyes downcast, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: head bowed slightly, hands folded in front of him. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- うつろ（洗脳）（blank）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy dark navy-blue hair in soft loose waves with a center part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: an empty, expressionless face, his eyes glowing a faint, eerie blue, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: standing perfectly straight, arms hanging stiffly at his sides, the watch on his wrist glowing blue. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（チョキ）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same tailored navy three-piece suit, the star lapel pin and the black smartwatch, with faintly glowing blue eyes. Energetic pose thrusting a V sign with his index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### ジャン王子（王寺 煌（おうじ きらめき）・22）

- 対戦相手・本戦1回戦（黄色い声援のアイドル王子。ネタ枠）
- イメージカラー：白と金
- ワンポイント：白いジャケットと、口にくわえた赤いバラ
- ネタ寄り。キラキラはやりすぎくらいでいい。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, a dramatic, over-the-top princely pose: one hand on his chest, the other hand flung out to the side, chin up, holding a single red rose between his teeth, winking at the viewer.

Character: a dazzling, self-absorbed 22-year-old 'prince' of the rock-paper-scissors world who is treated like a pop idol, slightly comical. Silky, wavy platinum-blond hair with a sparkle, long eyelashes, bright violet eyes, a perfect smile. A white double-breasted jacket with gold buttons, gold epaulettes and gold trim (stage costume, not a real military uniform), a pale pink scarf, white slim pants and white boots, and white gloves. Small sparkles around him. An original design, not resembling any famous anime character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- キラキラ笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: wavy platinum-blond hair; violet eyes; white double-breasted jacket with gold buttons, epaulettes and trim; pale pink scarf; white gloves; white boots; one red rose. Change only his facial expression to: a dazzling, confident smile with sparkles, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: running a hand through his hair, rose in the other hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ウインク（wink）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: wavy platinum-blond hair; violet eyes; white double-breasted jacket with gold buttons, epaulettes and trim; pale pink scarf; white gloves; white boots; one red rose. Change only his facial expression to: a playful wink and a smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: blowing a kiss toward the viewer with one hand, the rose held in the other. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（パー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same platinum-blond hair, white jacket with gold trim and the red rose. Energetic pose thrusting his open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### 数見（数見 理（かずみ おさむ）・26）

- 対戦相手・準決勝（手を「数える」理系の大学院生）
- イメージカラー：白と青緑
- ワンポイント：もじゃもじゃの青緑のくせっ毛と、白衣、手にしたタブレット

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing straight, holding a tablet in one hand and pushing his glasses up with the middle finger of the other hand, looking at the viewer calmly.

Character: a calm, analytical 26-year-old science graduate student who wins rock-paper-scissors with statistics. Messy, very curly short hair in a dark teal (deep blue-green, clearly not black and not bright green), fluffy and untamed, sharp but tired teal eyes, thin rectangular glasses. A white lab coat worn open over a dark teal turtleneck, gray slacks, and plain sneakers. A tablet in one hand whose screen shows only abstract bar graphs and dots (no text or numbers). Quiet and intelligent, a little cold but not evil. An original design, not resembling any famous anime character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 小さく笑う（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: messy, very curly short dark-teal hair; teal eyes; thin rectangular glasses; open white lab coat over a dark teal turtleneck; a tablet. Change only his facial expression to: a faint, satisfied smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: glancing at his tablet, one hand on his chin. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（計算が外れた）（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: messy, very curly short dark-teal hair; teal eyes; thin rectangular glasses; open white lab coat over a dark teal turtleneck; a tablet. Change only his facial expression to: surprised, eyes wide behind his glasses, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: nearly dropping his tablet, glasses slipping down his nose. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: messy, very curly short dark-teal hair; teal eyes; thin rectangular glasses; open white lab coat over a dark teal turtleneck; a tablet. Change only his facial expression to: serious and sharp, focused on the viewer, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: tablet lowered, pointing at the viewer with the stylus. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（チョキ）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same lab coat, rectangular glasses and the tablet. Energetic pose thrusting a V sign with his index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### ご主人様（富豪）（鳳 麗司（おおとり れいじ）（仮）・28）

- 攻略対象外・めあを住み込みのメイドにしている、貴族気取りの若い富豪。犬が大好き
- イメージカラー：黒とワインレッド
- ワンポイント：宝石を鑑定するルーペ（人も「品定め」する目）
- めあの話の「ご主人様」。貴族気取りの日本の若い富豪（20代後半）。人もコレクションとして扱うが、犬にだけは別人のように優しい（2026-12-07 本人）。ジャン王子（白と金・金髪）や小山（紺のスーツ・紺のウェーブ髪）と並べて見分けがつくか確かめる。暴力の場面は描かない。ちびキャラは山場のジャンブレの勝負で使う

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing elegantly with his weight on one leg, one gloved hand in his trouser pocket, the other hand holding a small jeweler's loupe up near one eye, looking at the viewer as if appraising an object.

Character: a strikingly handsome, wealthy young heir in his late 20s and an eccentric collector who treats people like items in his collection. Tall and slim. Glossy black hair, a little long, swept back with a few loose strands falling over his forehead and tied in a short low ponytail. Sharp, cool pale-gray eyes and a polite, charming smile that never reaches his eyes; elegant, magnetic and quietly unsettling. A tailored black three-piece suit with a dark wine-red waistcoat, a gold pocket-watch chain, a black silk cravat with a small wine-red jewel pin, white gloves, polished black shoes, and a long black coat draped over his shoulders like a cape. An original design, not resembling any famous anime or manga character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 薄笑い（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy swept-back black hair with a few loose strands and a short low ponytail; pale-gray eyes; black three-piece suit with a dark wine-red waistcoat; gold pocket-watch chain; black cravat with a wine-red jewel pin; white gloves; long black coat over his shoulders. Change only his facial expression to: a thin, polite smile that does not reach his eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on his chest in a slight, theatrical bow, the loupe dangling from a gold chain in the other hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 冷たい（cold）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy swept-back black hair with a few loose strands and a short low ponytail; pale-gray eyes; black three-piece suit with a dark wine-red waistcoat; gold pocket-watch chain; black cravat with a wine-red jewel pin; white gloves; long black coat over his shoulders. Change only his facial expression to: cold, emotionless eyes looking down at the viewer, no smile at all, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: slowly pulling on one white glove, chin raised. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（パー）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same swept-back black hair with a short low ponytail, the black suit with the wine-red waistcoat, the coat over his shoulders, and the loupe. Energetic pose thrusting his open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### すず（すず（しゃるの犬・シュナウザー））

- 攻略対象外・しゃるの飼い犬。めあを連れ出す作戦で、ご主人様を屋敷の外へおびき出す
- イメージカラー：灰色
- ワンポイント：もじゃもじゃの眉毛とひげの、ぽかんとしたおじいちゃん顔
- 2026-12-07 本人：しゃるの犬。シュナウザーのすずちゃん。だいぶポンコツな、愛らしい間抜けなおじいちゃんの顔。ご主人様が思わずなでに出てくる。立ち絵だけ（ちびキャラは要らない）

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. This is not a human character; do not give it a human body.

Full-body illustration of an original visual novel character, sitting on the ground facing the viewer, head tilted slightly, mouth a little open, looking up blankly.

Character: an original pet dog: an elderly miniature schnauzer with salt-and-pepper gray fur. Huge, bushy white eyebrows that droop over its eyes and a long, shaggy white beard and mustache, which make it look like a dopey, lovable old grandpa. Small, round, sleepy black eyes half hidden under the eyebrows, a slightly crooked expression with the tip of its pink tongue sticking out, one ear flopped a little differently from the other. A plain orange collar with a small round silver tag (no letters). Clumsy, goofy and endearing, a bit of a 'ponkotsu' face, but clearly well loved and well groomed. A real dog, not anthropomorphic: four legs, no clothes, no human pose. Not based on any famous dog character or mascot.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```


#### 厄介オタ（（名前なし）・27）

- 対戦相手・るんのライブの厄介なファン
- イメージカラー：ミントグリーン（るんの色）
- ワンポイント：ミント色のペンライト1本（指のあいだにはさまず、拳で握って持つ）
- るんのルートで、グッズ売り場の帰りに絡んでくる相手（バトルあり）。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing with his feet apart, his right fist raised to shoulder height holding the single glow stick upright, his left hand on his hip, grinning smugly at the viewer.

Character: a pushy, self-important idol superfan in his late 20s, comical rather than creepy. Messy hair under a mint-green bandana, round glasses, a smug grin. A mint-green happi coat with only star patterns (no letters) over a T-shirt covered in round pin badges that show only stars and hearts, cargo pants, and a bulging backpack with rolled-up posters sticking out. He holds exactly one mint-green glow stick: a simple straight glowing mint-green tube with a short plain black handle, gripped by the handle in his closed right fist like a torch, all four fingers wrapped around the handle and the thumb on top, the glowing tube pointing straight up. Only one glow stick in the whole picture, nothing held between his fingers, no other glow sticks in his backpack or pockets. An original design, not making fun of any real person or group.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: messy hair under a mint-green bandana; round glasses; mint-green happi coat with star patterns; T-shirt with star and heart pin badges; cargo pants; backpack with posters; exactly one mint-green glow stick with a short black handle, always gripped in a closed fist by the handle, never held between the fingers. Change only his facial expression to: red-faced and indignant, shouting, glasses glinting, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: stamping one foot, thrusting the single glow stick at the viewer like a sword, still gripped in his right fist by its black handle, left hand clenched in a fist. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ニヤリ（grin）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: messy hair under a mint-green bandana; round glasses; mint-green happi coat with star patterns; T-shirt with star and heart pin badges; cargo pants; backpack with posters; exactly one mint-green glow stick with a short black handle, always gripped in a closed fist by the handle, never held between the fingers. Change only his facial expression to: a smug, know-it-all grin, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: left hand resting on his hip, right fist holding the single glow stick by its handle and resting it on his right shoulder, chin slightly raised; both hands stay away from his face and glasses. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

バトル用ちびキャラ（チョキ）:

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same bandana, round glasses, mint-green happi coat, and one mint-green glow stick gripped in his other fist by its black handle (only one, nothing between his fingers). Energetic pose thrusting a V sign with his index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

#### 店員（（名前なし）・24）

- 攻略対象外・ファミレスの店員
- イメージカラー：オレンジ
- ワンポイント：注文用の端末
- 井上が来なくなったときに、ファミレスで話を聞く相手。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, standing politely, holding an order tablet against her chest with both hands, a friendly customer-service smile.

Character: a friendly 24-year-old family-restaurant server. Brown hair tied in a neat low bun, warm brown eyes. An original restaurant uniform: a white short-sleeve blouse, an orange apron with no logo, a black skirt, black shoes, and a small blank name badge. Ordinary and approachable.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```


#### BONBORI（（りぼんの中学の友達。名前は出さない）・15）

- 攻略対象外・りぼんの回想にだけ出る、音ゲーの友達（中三の冬に事故で亡くなった）
- イメージカラー：あたたかいオレンジ
- ワンポイント：首にかけた、くたびれた白いヘッドホン
- りぼんの河川敷の回想（dlg_ribbon_found）にだけ出る。回想の背景は白黒（flashback_riverbank）。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing with one hand in his jacket pocket and the other drumming on the air like a rhythm game, a big, carefree grin.

Character: a 15-year-old junior high school boy, a little shorter and younger-looking than the adult characters, with a bright, carefree personality; the best rhythm-game player in town. Messy, slightly long black hair with a few stray strands, warm brown eyes. An ordinary, original junior high school winter uniform: a black gakuran-style jacket worn open over a gray hoodie, black pants, and worn-out white sneakers. A pair of slightly scuffed white over-ear headphones around his neck, and a thin orange wristband on his left wrist.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**笑顔：通常の立ち絵を貼って（smile）**

```
Edit the attached image. Keep the same character exactly: same face, hair, outfit, headphones, pose, art style, and full-body framing at the same size. Change only his expression to a wide, open-mouthed laugh with his eyes squeezed shut. Plain solid light gray background.
```


### タイトル・メニューの背景（書き下ろし）

#### メニュー画面の背景（キャラなし）

貼るもの：なし（タイトルの背景を作った会話の続きで送る）

```
Using the same scene, lighting and art style as the previous image, make a new version for the game's main menu screen.

Composition: the left 40% of the picture must be calm and simple, because menu buttons will be placed on top of it: just soft, slightly out-of-focus sky and distant buildings, low detail and low contrast, nothing eye-catching there. The right 60% shows the overpass and the electric town. No characters.

No text, letters, numbers, logos, signs with writing, user interface, buttons or frames anywhere in the image. No other people in the foreground; a few tiny, blurred passersby in the far distance are fine. 16:9 landscape.
```

タイトルの背景と同じ会話で作ると、場所と光が揃う。左側にメニューを置く。ファイル名：Backgrounds/menu.png

### 背景

共通の決まり：人物なし、看板は読める文字・ロゴなし、16:9。

#### 主人公の部屋（昼）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The room of a 20-year-old male university student in a modern one-room apartment (a Japanese 1K flat built in the 2020s) on an upper floor in a big Japanese city, on a bright summer afternoon. Clean white walls, light wood-look flooring (no tatami), a wall-mounted air conditioner, a flat LED ceiling light, and a large aluminum-framed window with a sheer white curtain moving in the breeze. Simple modern furniture: a white desk with a laptop, a gaming monitor, a wireless mouse, a smartphone on a charging stand, an open notebook, university textbooks, and a battered training glove; a low bed with gray bedding; a small bookshelf; a simple black backpack and a pair of headphones; a game controller on a floor cushion; a small white circulator fan; a wall calendar and a few sticky notes; a subtle LED strip light behind the monitor. Through the window: a dense city view of apartment buildings, office towers and an elevated train line under a blue sky with tall summer clouds. It must look like a present-day young adult's room: not retro, not Showa-era, no school satchel, no randoseru, no children's items. No people. Posters show only abstract shapes; posters and books have no readable text, no logos. Eye-level camera. 16:9 landscape.
```

日常画面の背景になる。夜版は下の「部屋を夜にする」を同じ会話で送る。

#### 部屋を夜にする（同じ会話で）

```
Turn this exact same room into a summer night. Keep the layout, furniture and camera angle identical. The ceiling light is off; only the desk lamp and the soft LED strip behind the monitor are on, and the laptop screen glows faintly. Through the window: the city lights at night, lit apartment windows, the elevated train line, and the pink and cyan neon of the electric town in the distance under a dark blue night sky. Still no people and no readable text.
```

行動のあとの夜のイベント（ニュース・ネットの記事など）は、ほとんどこの部屋で起きる。昼の絵（取り込み済みの room の元絵）を貼ってから送ってもよい。ファイル名：Backgrounds/room_night.png

#### デンキ街（昼）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The main street of a busy electric town in Japan, in the style of Akihabara, on a bright summer afternoon. Tall, narrow buildings packed with shops, every wall covered in colorful billboards and vertical banners, an elevated railway crossing in the background, a game center entrance with crane game machines on the right, electronics and hobby shops with goods spilling onto the sidewalk, a narrow back alley leading off to the side. Deep blue sky with tall summer clouds. No people. Billboards and signs show only colorful abstract shapes and anime-like silhouettes: no readable text, no logos, no brand names, no real characters. Eye-level camera. 16:9 landscape.
```

#### デンキ街を夜にする（同じ会話で）

```
Turn this exact same street into a summer night. Keep the layout, buildings, and camera angle identical. Every billboard and sign is now lit: cyan, pink and purple neon, the glowing screens of the game center, light spilling onto the pavement under a dark blue night sky. Still no people and no readable text.
```

昼の絵を元に作るので、同じ場所に見えるかがポイント。他の場所も、昼を作ったらこの文を応用して夜版にする。

#### 駅前広場（野良試合・日曜は大会）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The busy plaza in front of a large train station in a big Japanese city on a summer afternoon, surrounded by tall buildings with big screens. A paved square with a clock pole, benches, and planters, and a small temporary outdoor stage on one side with a blank cloth banner. Bright and lively, the kind of place where people gather. No people. No readable text, no logos. Eye-level camera. 16:9 landscape.
```

#### デンキ街の裏路地（夜・めあ／るん）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A narrow back alley in a Japanese electric town in the style of Akihabara, on a summer night. Small multi-tenant buildings with maid cafés and a basement live venue, stairs going down to a glowing door, pink and purple neon signs, wet pavement reflecting the lights. No people. Neon signs show only abstract shapes: no readable text, no logos. Eye-level camera. 16:9 landscape.
```

#### ゲーセン（デンキ街・りぼん）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of a big, lively game center (video arcade) on the ground floor of a building in an Akihabara-like electric town, on a summer afternoon. Rows of glowing arcade cabinets, crane game machines full of plush toys near the entrance (plain colored frames with no words on them), and in the center a row of original rhythm-game cabinets, each with one flat rectangular upright screen and a single straight row of square buttons below it (not a round screen, not a ring of buttons around the screen), screens showing only colorful abstract shapes. Colorful LED lights reflecting on the dark polished floor, a few stools, a change machine against the wall. Exciting and noisy-looking, but clean and modern. No people. Screens and signs show only abstract shapes: no readable text, no words in English or Japanese, no logos, no real game machines or characters. 16:9 landscape.
```

りぼんのいる場所。音ゲーの台は実在の機種に似せない。1回目はクレーンゲームに実在の商標の文字が入り、音ゲーの台が丸い画面の実在機種に似たので、「文字なし」「四角い画面＋ボタン1列」と書き足した。ファイル名：Backgrounds/game_center.png

#### メイドカフェ（夜・めあ）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of a small maid café in a Japanese electric town at night. Pastel pink and black interior, a small counter, cute decorations, string lights, and a neon heart sign glowing softly on the wall. Cozy but slightly lonely atmosphere. No people. No readable text, no logos. Eye-level camera. 16:9 landscape.
```

#### ライブハウス（夜・るん）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A small underground live music venue in the basement of a building in a Japanese electric town, seen from the audience floor. A low stage with pastel blue and pink stage lights, haze in the air, speakers stacked on both sides, a microphone stand in the center. Empty, just before the show. No people. No readable text, no logos. 16:9 landscape.
```

#### 河原（昼・るい）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A wide riverbank of a big river running through a Japanese city on a hot summer afternoon, the city skyline in the distance. A grassy embankment, a calm river, a long concrete bridge in the distance, tall summer clouds in a deep blue sky. Quiet and peaceful. No people. No readable text. 16:9 landscape.
```

#### 峠（夜）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A mountain pass viewpoint parking lot in Japan on a summer night. A winding road with guardrails, a few parked sports cars with red tail lights glowing, and the glittering lights of a huge city spread out far below. Deep blue night sky with stars. No people. No readable text, no logos, no real car brands. 16:9 landscape.
```

#### 峠のてっぺん（夜・灯台）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The open summit of a mountain above a Japanese coastal city on a clear summer night. A small grassy clearing at the very top with a short gravel path and a low wooden fence along the edge. At one side of the clearing stands an old, retired white lighthouse, a short round tower with a dark glass lamp room on top; its lamp is off. Beyond the fence, far below, the glittering lights of a big city spread out to a dark sea and a thin curve of the coast. A huge, wide night sky full of stars fills the upper half of the picture, open and empty, with room for something to come down from the sky. Cool blue moonlight on the grass and the tower. The camera stands on the clearing at eye level; the ground is level and the tower stands straight. No people. No readable text, no logos. 16:9 landscape.
```

#### 峠のてっぺん（昼・灯台）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The same open summit of a mountain above a Japanese coastal city on a bright summer afternoon, seen from the same place and angle. A small grassy clearing at the very top with a short gravel path and a low wooden fence along the edge. At one side of the clearing stands an old, retired white lighthouse, a short round tower with a glass lamp room on top. Beyond the fence, far below, the city spreads out to a blue sea and the curve of the coast. A wide deep-blue sky with tall summer clouds fills the upper half of the picture. Tall summer grass moving in the wind. The camera stands on the clearing at eye level; the ground is level and the tower stands straight. No people. No readable text, no logos. 16:9 landscape.
```

#### ファミレス（昼・井上）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of an ordinary family restaurant on the second floor of a building in a busy Japanese city on a summer afternoon. Booth seats by a large window looking down on a crowded street, sunlight on the table, a drink bar in the background, glasses of iced tea on the table. Calm, everyday atmosphere. No people. No readable text, no logos. 16:9 landscape.
```

#### アニメショップの店先（昼・なーちゃん）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The street-level storefront of an original anime goods shop in a busy Japanese electric town on a bright summer afternoon, seen from the sidewalk. In front of the shop, under a short awning, a long row of colorful capsule toy vending machines (gashapon) stacked two high, their clear domes full of small colorful capsules. A small bench at the end of the row. Through the big glass windows, shelves of figures, plush toys, acrylic stands and character goods are visible; the plush toys are simple original animals (round bunnies, bears, cats) and none of them looks like any famous character. Posters on the windows show only colorful abstract illustrations of anime characters, with no letters. The shop sign above the awning shows only an abstract colorful pattern, no letters. No trains, no cables lying on the ground. Lively, bright and modern, present-day Japan. Not modeled on any real shop chain: no real store design, colors or logos. No people. No readable text, no logos. 16:9 landscape.
```

なーちゃんと出会う場所。架空のアニメショップと、店先のガチャの列。実在のチェーン（店名・ロゴ・店の色）に似せない。1回目は窓の中に有名キャラに似たぬいぐるみが入り、看板に英字が出たので書き足した。ファイル名：Backgrounds/anime_shop.png

#### 留置所の面会室（ワフワフさんとの面会）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The visitor's side of an ordinary, slightly old visiting room in a Japanese police station (keisatsusho no menkaishitsu), in the morning. A small, plain, everyday room, not futuristic and not a prison cell. Walls painted flat pale mint green, a beige vinyl tile floor with a brown baseboard. On the left, a wide horizontal window of thick glass in a simple silver aluminum frame divides the room; through the glass you can see the detainee's side, a smaller identical mint-green room with a cream-colored door that has a frosted glass panel. In the middle of the glass is a small round speaking hole made of concentric clear plastic rings, about the size of a hand. Under the window runs a long, white, rounded counter shelf fixed to the wall. One black folding pipe chair stands at the counter facing the glass, and a second folding chair leans against the right wall. On the right wall, a cream door with a small frosted window, a light switch, and a plain round wall clock high up near the ceiling, a small air vent above the window. Flat, slightly greenish fluorescent light; quiet and a little lonely, realistic and mundane. No bars, no sci-fi glass booth, no grille plates, no people. No readable text. 16:9 landscape.
```

未来的なガラスの箱になりやすいので、ふつうの警察署の面会室（ミントグリーンの壁・横長の窓・丸い通話穴・白いカウンター・パイプ椅子）と細かく書いた。イメージの写真があれば一緒に貼って「この写真のような部屋を、ほかの背景と同じアニメ調で」と足すとよい

#### 閉めたままの喫茶店シャルロット（しゃるの母の店）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of a tiny, cozy neighborhood coffee shop (kissaten) in present-day Japan that has been closed for three years, in the afternoon. A short wooden counter with four round stools, and two small tables by the window; the chairs are turned upside down on the tables. Behind the counter, a small, tidy kitchen: a two-burner gas stove, a frying pan hanging on the wall, a shelf with white cups and plates, and a few jars of spices. Soft sunlight comes through half-closed blinds and lights up floating dust. A thin layer of dust on the counter, but the place was clearly loved: a small potted plant, now dried, and a framed abstract drawing of a cake on the wall. Warm wood and cream colors, quiet and a little lonely. Not retro or Showa-era, not a chain cafe. No people. No readable text, no logos. 16:9 landscape.
```

しゃるの料理配信の話で、会話の途中にちび主人公ダッシュで入る。ファイル名：Backgrounds/cafe_charlotte.png

#### 町はずれの遊園地（しゃるの企画・なーちゃんの後日談）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A small, slightly old-fashioned local amusement park on the edge of a Japanese town, on a bright summer afternoon in the present day. Seen from the main path just inside the entrance: a medium-sized Ferris wheel with pastel gondolas towers in the back, a small family roller coaster with a white steel track loops beside it, and a merry-go-round with a striped canopy and simple original horses sits in the middle. Along the path, a cotton candy and soft-serve ice cream stand with a striped awning, a few benches, flower beds, and strings of small triangular flags. The paint is a little faded in places, but everything is clean and cheerful. Blue sky with big summer clouds. Not modeled on any real amusement park or theme park: no famous castle, no mascot characters, no real ride designs or logos. No people. No readable text, no logos. 16:9 landscape.
```

しゃるの連続企画の3回目『インキャと行く遊園地』と、なーちゃんの一番いい後日談で使う。実在の遊園地（城・マスコット・有名な乗りもの）に似せない。ファイル名：Backgrounds/amusement_park.png

#### 夏祭り（夜・28日目）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A small Japanese summer festival at night on the approach to a shrine tucked between city buildings. Rows of food stalls with glowing paper lanterns, strings of lights, a goldfish scooping stall, fireworks blooming in the dark sky. No people. No readable text, no logos. 16:9 landscape.
```

#### ジャンク屋の店内（エドガーの店）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The cramped interior of a tiny junk electronics shop down a back alley of an Akihabara-like electric town. Shelves crammed to the ceiling with old circuit boards, cables, radios, vacuum tubes and disassembled gadgets; a messy workbench with a soldering iron, a magnifying lamp and an opened smartwatch; a hanging bare bulb mixed with modern LED strips. Warm, cluttered and a little mysterious, but friendly. No people. No readable text, no logos. 16:9 landscape.
```

#### RSPトーナメントの会場（本戦・準決勝・決勝）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A large indoor tournament arena in Japan just before the grand final. A raised square stage under bright spotlights, big screens above it, rows of seats rising in the dark, light haze in the air. Grand and tense. No people. Screens and banners show only abstract shapes: no readable text, no logos. 16:9 landscape.
```

#### ジムのメニュー：ベンチプレス（グー）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. Match the attached picture exactly: it is the same modern city gym on the same bright summer afternoon, in the same art style, with the same lighting and colors, the same dark rubber floor, bare concrete pillars, black ceiling with long LED light strips, and tall windows looking out on dense city buildings and an elevated railway. Draw a different spot inside this same gym, seen at eye level, with the equipment large and near the center of the picture so it is easy to recognize even when the picture is cropped. No people. No readable text, no logos, no numbers. 16:9 landscape. The spot: the free-weight corner. In the center, a flat black padded bench-press bench, seen slightly from the side, with a barbell loaded with red weight plates resting on its rack. Behind it, a large wall mirror and a long rack of black dumbbells. A chalk bucket and a folded towel on the floor nearby. Do not draw treadmills.
```

日常画面でジムのメニューを選んでいるときに右に出る絵（2026-12-07 に、同じジムの別の場所を4枚描く、に決めた）。取り込めば、選んだあとの場面の背景（特訓の枠の後ろ）もこの絵になる。昼夜の切り替えは無いので夜版は要らない。新しい会話で、取り込み済みのジムの絵（Assets/Art/Backgrounds/training.png）を貼ってから送る。ファイル名：Backgrounds/gym_bench.png

#### ジムのメニュー：サンドバッグ（チョキ）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. Match the attached picture exactly: it is the same modern city gym on the same bright summer afternoon, in the same art style, with the same lighting and colors, the same dark rubber floor, bare concrete pillars, black ceiling with long LED light strips, and tall windows looking out on dense city buildings and an elevated railway. Draw a different spot inside this same gym, seen at eye level, with the equipment large and near the center of the picture so it is easy to recognize even when the picture is cropped. No people. No readable text, no logos, no numbers. 16:9 landscape. The spot: the boxing corner. In the center, a heavy red punching bag hanging straight down from a chain on a ceiling bracket, clearly the focus. Behind it, a padded wall with a smaller second bag and a speed bag, a pair of red boxing gloves and a jump rope hanging on hooks. Do not draw a boxing ring or treadmills.
```

ベンチプレスと同じ会話で続けて送る。絵柄やジムの様子がずれてきたら、ジムの絵をもう一度貼る。ファイル名：Backgrounds/gym_sandbag.png

#### ジムのメニュー：スパーリング（パー）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. Match the attached picture exactly: it is the same modern city gym on the same bright summer afternoon, in the same art style, with the same lighting and colors, the same dark rubber floor, bare concrete pillars, black ceiling with long LED light strips, and tall windows looking out on dense city buildings and an elevated railway. Draw a different spot inside this same gym, seen at eye level, with the equipment large and near the center of the picture so it is easy to recognize even when the picture is cropped. No people. No readable text, no logos, no numbers. 16:9 landscape. The spot: the boxing ring. A raised boxing ring with a blue canvas floor, red ropes and red corner pads, seen from outside the ring at a slight angle from one corner, so the whole ring fits in the picture. Spotlights hang above the ring, and the tall windows with the city view are behind it. The ring is empty.
```

同じ会話で続けて送る。ファイル名：Backgrounds/gym_sparring.png

#### ジムのメニュー：ランニング（メモリ）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. Match the attached picture exactly: it is the same modern city gym on the same bright summer afternoon, in the same art style, with the same lighting and colors, the same dark rubber floor, bare concrete pillars, black ceiling with long LED light strips, and tall windows looking out on dense city buildings and an elevated railway. Draw a different spot inside this same gym, seen at eye level, with the equipment large and near the center of the picture so it is easy to recognize even when the picture is cropped. No people. No readable text, no logos, no numbers. 16:9 landscape. The spot: the cardio area by the windows. A row of three modern treadmills facing the tall windows, seen from behind and a little to the side, so both the running belts and the city view beyond the windows are clearly visible. A water cooler and a small potted plant at the side. This must look like a different camera angle from the attached picture, not a copy of it.
```

今のジムの絵にもランニングマシンが写っているので、同じ構図にならないよう「後ろから」と指定している。ファイル名：Backgrounds/gym_running.png

#### 病室（昼・なーちゃん）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A private room in a large, modern city hospital in Japan on a bright summer afternoon. A single hospital bed with white sheets and a light-yellow blanket, an IV stand beside it, a bedside table with a single sunflower in a paper cup, a few small colorful capsule toys lined up in a row and a smartphone, a folding chair for visitors, and a big window with a sheer curtain showing the city skyline and tall summer clouds. Calm and bright, not gloomy. No people. No readable text, no logos. 16:9 landscape.
```

なーちゃんが倒れたあと。病室の場面は明るく、重さは会話で出す。ファイル名：Backgrounds/hospital_room.png

#### 富豪の屋敷の門（夜・めあ）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The front gate of a huge, old Western-style mansion in an exclusive residential district on a hill above the city, on a summer night. A tall black wrought-iron gate, a high stone wall with a small security camera, and a long driveway lined with trimmed trees leading to a grand mansion where only a few windows are lit. A long black luxury sedan with tinted windows is parked inside the gate. The glittering city spreads out far below. Beautiful but cold and oppressive, like a gilded cage. No people. No readable text, no logos, no real car brands. 16:9 landscape.
```

めあが住み込みで働いている屋敷。屋敷の中は描かない（外から見るだけ）。夜明けの版は「Turn this exact same gate into early morning just after dawn...」と同じ会話で頼めば、独り立ちの場面にも使える。ファイル名：Backgrounds/mansion.png

#### めあの新しい部屋（朝・独り立ちのあと）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of a small, freshly rented Japanese one-room apartment with light wood-look flooring (no tatami) on a bright summer morning. Camera and room shape: a simple rectangular, box-shaped room seen in straight one-point perspective from the doorway, at standing eye level, looking straight at the back wall. The back wall is a flat rectangle that faces the viewer directly, parallel to the picture, in the center of the image; the left wall, the right wall, the floor and the ceiling recede evenly toward it, so the room looks like an ordinary box, not a trapezoid. All vertical lines are perfectly vertical, the floor and ceiling are level, normal lens, no wide-angle or fisheye distortion. All walls are solid. The back wall has one ordinary aluminum-framed sliding glass window in its center, with a single pink curtain pushed by the breeze; through the glass, only the upper floors of nearby apartment buildings and a blue sky with tall summer clouds. Almost empty: a folded futon with a light-blue cover against the left wall, three unopened cardboard boxes stacked in the back right corner, a small low wooden table in the middle of the floor with a mug and a pink notebook on it, one small potted plant on the windowsill, and a simple round LED ceiling light. Nothing else: no kitchen, no front door, no balcony, no railing, no open gaps; the room is fully enclosed by walls except for the one window. Simple and modest, but full of morning light and new beginnings. No people. No readable text, no logos. 16:9 landscape.
```

めあが自分のお金で借りた部屋。エピローグで使う。絵柄の見本として主人公の部屋（room.png）を貼ってから、新しい会話で送る。2026-12-07：1回目は写真のようにリアル、2回目は正面の壁が抜けて部屋が台形にゆがんだので、カメラの向き（奥の壁に正面から向く）と部屋の形（ただの箱）を細かく書き、窓の外の電車（実在の路線の色に似やすい）と台所・玄関は描かないことにした。ファイル名：Backgrounds/mea_room.png

#### 映画館の中（デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of a small, modern movie theater in a city building, during a film. Rows of plush dark-red seats seen from a few rows back, slightly from the side, so the backs of the seats and the armrests are clearly visible; the big screen ahead glows with soft white and blue light from the film, which lights the edges of the seats; tiny aisle step lights on the floor; dark walls with acoustic panels. The theater is almost empty and quiet. Keep the screen itself plain glowing light with no picture on it. No people. No readable text, no logos. 16:9 landscape.
```

デートの映画（りぼんの「映画で寝る」・井上の「レイトショー」・なーちゃんの「アニメ映画」）。ファイル名：Backgrounds/cinema.png

#### プリクラの中（デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of a photo sticker booth in a Japanese game center, seen from where the people stand. A bright, white and pastel-pink booth: a big camera lens and a touch screen at eye level in the front wall, soft box lights above and on both sides, a plain white backdrop curtain, a bright floor, and a small shelf with a few cute hair clips for customers. Very bright and soft lighting, cheerful. The screen shows only soft pastel shapes. No people. No readable text, no logos, no brand names. 16:9 landscape.
```

るいの「プリクラ」・りぼんの「写真ぎらい」。ファイル名：Backgrounds/purikura.png

#### せまい物置（デート・閉じ込め）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A cramped, windowless back storeroom, seen from just inside the closed door. Metal shelves on both sides packed with stacked cardboard boxes, clear plastic bags full of small plush toys, a few folded winter blankets and a rolled-up rug; a narrow walkway down the middle; a single bare bulb with a pull cord hanging from the ceiling, giving warm, dim light, with deep shadows in the corners. Dusty but not dirty, a little cozy. No people. No readable text on the boxes, no logos. 16:9 landscape.
```

めあの「物置に閉じ込め」（アパートの物置）と、りぼんの「景品の倉庫に閉じ込め」（ゲーセンの景品倉庫）の両方に使う（本人「物置と倉庫は一緒でもいい」）。だから、ぬいぐるみの袋と冬の毛布の両方を置いている。ファイル名：Backgrounds/storage_room.png

#### カラオケの部屋（デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A small private karaoke room in a modern Japanese karaoke shop at night. A U-shaped dark sofa around a low table with two glasses of soda, a tablet-style song remote and two microphones lying on the table; a big wall screen glowing with soft colorful abstract light; colorful LED lights in pink and blue along the ceiling; a small tambourine on the sofa. Cozy and lively. No people. No readable text, no logos. 16:9 landscape.
```

るいの「カラオケ」。ファイル名：Backgrounds/karaoke.png

#### せまいエレベーターの中（デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of a small, old elevator in a narrow multi-tenant building in the electric town, seen from the back corner toward the closed doors. Brushed steel walls with a few scratches, a handrail, a panel of round floor buttons with a red emergency button and a small speaker grille, a flat ceiling light. The elevator has stopped, so the light is slightly dim and still. Small and cramped: just enough room for two people. No people. Buttons show only simple dots, no readable numbers or text, no logos. 16:9 landscape.
```

るいの「止まったエレベーター」。ここだけは、古いビルなので少し古びていてよい。ファイル名：Backgrounds/elevator.png

#### 図書館（デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The quiet reading area of a modern public library in the city on a summer afternoon. Long light-wood reading tables with small desk lamps, tall bookshelves in neat rows, a big window with sunlight coming through a sheer blind and falling on the tables, a few books stacked on one table. Calm, cool and quiet. No people. Book spines show only plain colors, no readable text, no logos. 16:9 landscape.
```

井上の「図書館」。ファイル名：Backgrounds/library.png

#### 夜の公園（デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A small neighborhood park between apartment buildings on a summer night. A set of two swings in the center, a small slide and a sandbox to the side, a single tall street lamp giving a pool of white light around the swings, a few trees, a bench, and a vending machine glowing at the edge of the park. Lit apartment windows behind the trees, a dark blue night sky with a few stars. Quiet and a little lonely, but gentle. No people. No readable text, no logos. 16:9 landscape.
```

井上の「夜のブランコ」。ファイル名：Backgrounds/park_night.png

#### 井上の家の玄関（雨・デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The small entrance hall (genkan) of a modern one-room apartment of a female university student, seen from the step up into the room, looking toward the open front door, on a summer afternoon in heavy rain. A small tiled genkan with a pair of navy sneakers, a shoe cabinet with a neat stack of books and a small pudding-shaped key holder on top, an umbrella stand, a light-blue towel hanging on a hook; through the open door, heavy rain falling on the outside corridor of the apartment building and gray sky. Neat, simple and quiet. No people. No readable text, no logos. 16:9 landscape.
```

井上の「タオルを借りる」。部屋の中は描かない（玄関だけ）。ファイル名：Backgrounds/inoue_entrance.png

#### 大学のゼミ室（夏休み・デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A small university seminar room during summer vacation, on a hot afternoon. A long table made of two desks pushed together, a few office chairs, stacks of papers and binders, a whiteboard with only a few erased smudges, a wall air conditioner that is clearly turned off, and a single small electric fan on the table. A big window with the blinds half open, bright summer sunlight and tall summer clouds outside, and the green trees of the campus. A bit messy and warm. No people. No readable text, no logos. 16:9 landscape.
```

井上の「ゼミ室の扇風機」。ファイル名：Backgrounds/seminar_room.png

#### 夜の病院の中庭（なーちゃん）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inner courtyard garden of a large, modern city hospital at night in summer. A small stone path between low trimmed hedges and flower beds, a wooden bench, a few garden lights glowing softly on the ground, the tall hospital building around the courtyard with only some windows lit, and a dark blue night sky with many stars above. Quiet, a little secret, and gentle, not scary. No people. No readable text, no logos. 16:9 landscape.
```

なーちゃんの「夜の中庭」（こっそり抜け出す）。病室の絵（hospital_room.png）を貼ると、同じ病院らしくなる。ファイル名：Backgrounds/hospital_courtyard_night.png

#### バスの中（夕方・デート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The inside of a city bus in Japan in the early evening, seen from a seat in the middle, looking toward the front. Rows of blue seats, hanging straps and yellow handrails, a stop button on a pole, and big windows with warm orange sunset light coming through and passing city buildings outside. Almost empty and quiet. No people, no driver visible. No readable text on signs or the display, no logos. 16:9 landscape.
```

なーちゃんの「帰りのバス」。ファイル名：Backgrounds/bus.png

#### 海水浴場（昼・海のデート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A lively public swimming beach in Japan on a bright, hot summer afternoon, about an hour by train from a big city. A wide stretch of pale sand in the foreground, gentle turquoise waves with white foam, and a deep blue sea under a clear sky with tall white summer clouds. Colorful beach umbrellas and a few small groups of beachgoers far away in the middle distance (tiny, simple figures, no faces), a red-and-white lifeguard tower, a yellow buoy line on the water, and on one side a small wooden beach hut snack stand with a shaved-ice banner that has no readable text. Green hills and a small lighthouse along the far shore. Cheerful, bright and summery. Leave the center of the foreground open for characters. No readable text, no logos. 16:9 landscape.
```

5人の「海」のデート（ev_date_*_beach）。人は遠くに小さく。ファイル名：Backgrounds/beach.png

#### 夕方の海（海のデート）

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The same public swimming beach in Japan at sunset on a summer evening, after most people have gone home. The sun sinking into the sea and painting the sky orange, pink and soft violet, long golden reflections on the calm waves, the wet sand shining near the water's edge, a few closed beach umbrellas, a red-and-white lifeguard tower seen as a silhouette, and the small lighthouse on the far shore with its light just turning on. Quiet, warm and a little wistful. Leave the center of the foreground open for characters. No people. No readable text, no logos. 16:9 landscape.
```

海のデートの帰りぎわ。昼の海の絵（beach.png）を貼ると、同じ浜らしくなる。ファイル名：Backgrounds/beach_evening.png

### 画面イメージ

タイトル：ジャンブレ！。主人公は顔を見せない。バトルは格闘ゲーム風。日常画面は主人公の部屋。まず「日常・夜」を作り、気に入った1枚を「UIの見本」として毎回貼る。

- 日常画面の背景は主人公の部屋。先に背景の「主人公の部屋」を作っておくと、それも貼れて安定する
- まず「日常・朝」を作り、気に入った1枚を「UIの見本」として保存する。以降は毎回それを貼ってから送る
- キャラが出る画面は、UIの見本とその子の立ち絵の2枚を貼る（2枚目がキャラ）
- 文字が崩れるのは気にしない。色・質感・光・配置の雰囲気だけを見る
- 一度に変えたいことが多いときは、2〜3個ずつに分けて頼む

#### タイトルとロゴ

##### タイトルロゴ（3案）

```
Game logo design only, on a plain white background. The title "ジャンブレ！" in bold, energetic Japanese lettering, with a stylized hand forming rock, scissors and paper worked into the letters. The feel of a retro Japanese hobby anime, but clean and modern. Show three different variations side by side.
```

ロゴは何度か作り直して、いちばん読みやすいものを選ぶ。

#### 野良の相手（ちびキャラだけ）

##### 近所の小学生

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a cheeky little elementary-school boy, clearly the shortest of all, in a backward red cap, a white tank top, blue shorts and sneakers, with a bandage on one knee and a grin showing a missing front tooth. A loose, casual pose, not taking the match too seriously, thrusting their clenched fist forward, as if throwing "rock" in rock-paper-scissors.
```

ファイル名：Characters/street_kid/street_kid_chibi.png。最初にこれを作る。残りの8人は、主人公とこの子の2枚を貼って作る（大きさと線をそろえる）

##### 昼休みのサラリーマン

貼るもの：主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）

```
Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a tired, slightly slouching office worker in his 30s, average height, in a white short-sleeved shirt, a loosened blue tie and gray slacks, an ID card on a lanyard tucked into his breast pocket, holding a half-eaten convenience-store rice ball in his other hand. A loose, casual pose, not taking the match too seriously, thrusting their open palm forward, as if throwing "paper" in rock-paper-scissors.
```

ファイル名：Characters/street_salaryman/street_salaryman_chibi.png

##### 買い物帰りのおばちゃん

貼るもの：主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）

```
Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a cheerful, plump middle-aged woman on her way home from the supermarket, short and round, with tight permed hair, a floral blouse, a cardigan and comfortable flat shoes, a big reusable shopping bag with green onions sticking out hanging from her arm. A loose, casual pose, not taking the match too seriously, thrusting their open palm forward, as if throwing "paper" in rock-paper-scissors.
```

ファイル名：Characters/street_obachan/street_obachan_chibi.png

##### 暇な大学生

貼るもの：主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）

```
Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a lanky, sleepy university student with messy bed hair and half-closed eyes, in an oversized gray hoodie, shorts and slides, holding a smartphone in his other hand. A ready, confident fighting stance, thrusting a V sign with their index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors.
```

ファイル名：Characters/street_student/street_student_chibi.png

##### 広場の常連

貼るもの：主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）

```
Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a friendly, sun-tanned regular of the plaza in his 40s, a little round in the belly, with a towel around his neck, a faded green polo shirt, beige work pants and a bucket fishing hat. A ready, confident fighting stance, thrusting their open palm forward, as if throwing "paper" in rock-paper-scissors.
```

ファイル名：Characters/street_regular/street_regular_chibi.png。あきの続きの話で「パーのおっさん」と呼ばれる人。だからパーを出している

##### ストリートの勝負師

貼るもの：主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）

```
Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a sly, grinning street gambler in his 30s, thin and wiry, in round tinted sunglasses and a loud aloha shirt worn open over a tank top, with a toothpick in his mouth and a thin gold chain. A shady, talkative charm, not scary. A ready, confident fighting stance, thrusting a V sign with their index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors.
```

ファイル名：Characters/street_gambler/street_gambler_chibi.png

##### 元選手のおじさん

貼るもの：主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）

```
Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a big, burly former pro player in his 50s, broad-shouldered, with a gray crew cut and a thick neck, in an old, faded plain navy team jacket with no marks or lettering, his fingers wrapped in white tape. A calm, composed but intimidating stance with a strong presence, thrusting their clenched fist forward, as if throwing "rock" in rock-paper-scissors.
```

ファイル名：Characters/street_veteran/street_veteran_chibi.png

##### 賭けジャンブレの猛者

貼るもの：主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）

```
Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a wild-looking, intimidating hustler in his 30s, medium build, with long, unkempt dark-brown hair tied back in a loose low ponytail, stubble, and a wide, fearless grin with sharp, gleaming eyes. A dark-red embroidered souvenir jacket with an original white crane design on the back, worn open over a plain white T-shirt, baggy black pants, and wooden geta sandals. A thick wad of play money sticking out of his jacket pocket. Not sleek or stylish: rough and dangerous. A calm, composed but intimidating stance with a strong presence, thrusting their open palm forward, as if throwing "paper" in rock-paper-scissors.
```

ファイル名：Characters/street_hustler/street_hustler_chibi.png。チャンピオン（オールバック・黒と金のジャージ・静かでクール）と似ないように、長髪をしばった荒っぽい見た目と赤いスカジャンにした

##### 謎の老人

貼るもの：主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）

```
Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: a tiny, mysterious old man, about as short as the kid, with a long white beard and bushy eyebrows, in a plain gray yukata and wooden sandals, leaning on a cane with one hand, eyes closed and smiling calmly. A calm, composed but intimidating stance with a strong presence, thrusting a V sign with their index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors.
```

ファイル名：Characters/street_oldman/street_oldman_chibi.png。ちびキャラが無くても、通常の立ち絵があればそれが出る

#### 演出用（場面転換・日付）

##### 主人公のちびキャラ（走る・2コマ目）

貼るもの：走るちびの1コマ目（player_run1）

```
The attached image is one frame of a running animation of this chibi character, dashing to the right. Draw the other frame of the same run: the same character, same size, same scale, same head position and same side view, but with the arms and legs swapped. In this frame the LEFT leg is forward and the RIGHT leg pushes off behind, the RIGHT arm swings forward and the LEFT arm swings back. The pose must clearly differ from the attached frame; everything else stays identical: outfit, hair (long bangs still hide the eyes), smartwatch, colors and line style. Only one image. No speed lines, no dust, no shadow on the floor. Plain white background. No text.
```

1コマ目（player_run1）は取り込み済み。最初に頼んだときは2枚とも同じ形で出てきたので、1コマ目だけ使っている。2026-12-06 に2コマ目だけ頼み直したが、また同じ形だったので使っていない（急がない）。今は1コマを上下に弾ませて走らせているので、無くても演出は成り立つ。2コマ目ができたら交互に出す。土ぼこりや集中線はコードで足すので、絵には入れない。ファイル名：Characters/player/player_run2.png

#### 休む（河原で昼寝）

##### 「休む」のアイコン

貼るもの：前のアイコンの一覧（gemini_icons.jpg か、ジムの4つのアイコンの画像）

```
Make one new button icon in exactly the same style as the attached icon sheet: one simple object drawn in cream off-white with thick black outlines and a little comic halftone-dot shading, centered on its own slightly tilted square color card with a thick black border and a hard black drop shadow. The card is green. Plain white background around the card. Keep the object bold, chunky and simple so it still reads at a very small size. No text, no letters, no numbers, no people, no hands.
The object: a straw sun hat lying on a small tuft of grass, as if someone is napping under it, with three small zigzag sleep marks floating up from it on the upper right (simple zigzag shapes, not real letters).
```

日常の画面の「休む」（1列目の2番目）と、右の大きい絵に使う。ほかのボタンと同じ描き方にそろえるため、前に作ったアイコンの一覧を貼る。色の面はゲームで塗るので、カードの色はちがっても絵だけ切り抜いて使う。2026-12-08 に取り込んだ（草と Zz の絵）。ファイル名：UI/Icons/icon_rest.png

##### 休むときの枠の背景（河原・昼）

貼るもの：今の河原の枠の背景（rest_panel。絵柄をそろえるため）

```
Redraw the attached background picture in exactly the same art style (clean dark lineart, flat cel shading, soft bright colors, simple shapes, not realistic), but change the composition. A landscape 4:3 picture that fills the whole image edge to edge (no white margins, no frame). A peaceful grassy riverbank on a bright summer afternoon, seen from close to the ground, as if lying in the grass. The lower two thirds of the picture must be only a wide, gently sloping lawn of plain, soft green grass with a few small wildflowers scattered near the bottom edge: no water, no path, no stairs, no trees and nothing tall in this area, because a chibi character lying on his back will be placed across the middle and lower part of the picture. The river is only a thin, sparkling strip far away near the horizon, at about one third from the top, with a tiny bridge and a few small distant houses and trees. Above it, a wide blue sky with big fluffy white clouds. No people, no text, no numbers, no logos.
```

1枚目は川が画面の真ん中を横切っていて、寝ころんだちびの頭が川にかかってしまった（本人「川に被ってない？」）。下の3分の2を草だけにして、川は遠くの細い帯にする。2枚目（作り直し）は川が描かれず、草原になった。ちびが草の上にきれいに収まるので、これを使う（2026-12-08）。ファイル名：Backgrounds/rest_panel.png

##### 主人公のちびキャラ（河原で昼寝・2コマ）

貼るもの：主人公のちびキャラ（ジムの特訓のちびと同じもの）

```
Using the attached chibi character, make a two-frame napping animation of the same character for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same character at exactly the same size and scale, seen from the side, in the same outfit (keep his long bangs hiding his eyes), lying on his back on the ground for a relaxed afternoon nap: both hands behind his head, one knee bent up, mouth slightly open, completely at ease. Everything is the same in both frames except the breathing: in frame 1 his chest and belly are slightly raised (breathing in); in frame 2 they are slightly lowered and his mouth is a little more open (breathing out), and the tip of his hair is blown a little by the breeze. Do not draw grass, ground, a shadow, sleep marks or text. Plain white background. 
```

2コマを交互に出して寝息を見せる。「Zz」はコードで出すので、絵には入れない。地面の草は背景（rest_panel）の方にある。ファイル名：Characters/player/player_nap1.png・Characters/player/player_nap2.png

##### すずのちびキャラ（もと）

貼るもの：すずの立ち絵（suzu_normal）

```
Make a chibi version of this same dog: a miniature schnauzer drawn in cute super-deformed proportions, with a big head about as large as the body, short stubby legs and a small round body, sitting and facing the viewer. Keep the same gray and silver fur, the same bushy white eyebrows and big shaggy white beard, the same floppy folded ears, the same orange collar with a round silver tag, and the same blank, slightly dopey old-man face: small dark eyes looking at nothing in particular, mouth a little open with the tongue tip showing. Same clean lineart and flat cel shading as the attached image. Full body, centered. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.
```

時間の経過の窓（timePass）に出す、すずのちびの元の絵。これを貼ってから、下の4つのパターンを頼む。ファイル名：Characters/suzu/suzu_chibi.png

##### ちびすず：あくび（2コマ）

貼るもの：すずのちびキャラ（suzu_chibi）

```
Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. The dog sits facing the viewer in both frames. Frame 1: the usual blank, dopey face with the mouth slightly open. Frame 2: a huge, lazy yawn, mouth wide open showing the pink tongue curled up, eyes squeezed shut, head tilted back a little, ears drooping. Everything else is the same in both frames. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.
```

窓が出たら1 → 2 →（少し止めて）1。ファイル名：Characters/suzu/suzu_yawn1.png・suzu_yawn2.png

##### ちびすず：ぐるぐる駆け回る（2コマ）

貼るもの：すずのちびキャラ（suzu_chibi）

```
Using the attached chibi dog, make a two-frame running animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Both frames show the dog seen from the side, facing right, running happily at full speed with the same dopey face, tongue flapping out and the beard and ears blown back. Frame 1: front legs stretched forward and back legs stretched back, body in the air. Frame 2: all four legs tucked together under the body. Everything else is the same in both frames. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.
```

2コマを速く交互に出しながら、窓の中をぐるっと一周（または左右に行ったり来たり）させるのは画面の動きでやる。左向きは絵を左右反転。ファイル名：Characters/suzu/suzu_run1.png・suzu_run2.png

##### ちびすず：しっぽをふる（2コマ）

貼るもの：すずのちびキャラ（suzu_chibi）

```
Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Both frames show the dog from behind at a three-quarter angle, sitting and looking back over its shoulder at the viewer with the same blank, dopey face, so the short stubby tail is clearly visible. Frame 1: the tail points up and to the left. Frame 2: the tail points up and to the right, and the head tilts very slightly. Everything else is the same in both frames. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.
```

2コマを交互に出して、しっぽをぱたぱた。ファイル名：Characters/suzu/suzu_tail1.png・suzu_tail2.png

##### ちびすず：うとうと（2コマ）

貼るもの：すずのちびキャラ（suzu_chibi）

```
Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. The dog sits facing the viewer in both frames, getting sleepy. Frame 1: eyes half closed, head upright. Frame 2: eyes fully closed, head drooped forward and down so the beard rests on the chest, ears flopping forward. Everything else is the same in both frames. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.
```

1と2をゆっくり交互に出して、こっくりこっくり。ファイル名：Characters/suzu/suzu_doze1.png・suzu_doze2.png

##### ちびすず：ロゴにぶつかって転ぶ（2コマ）

貼るもの：すずのちびキャラ（suzu_chibi）

```
Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Frame 1: the moment the dog, running to the right, smacks face-first into an invisible flat wall on its right side: seen from the side, the face is squashed flat against the right edge, the body is still leaning forward, the eyes are squeezed shut, the ears and beard fly forward from the impact. Frame 2: the dog has fallen over on its back, belly up, all four short legs sticking up in the air, head on the ground, with cartoon "X X" eyes (each eye drawn as a small x), tongue hanging out of the side of the mouth, completely knocked out in a funny way. Draw only the dog, not the wall. No ground, no shadow, no motion lines, no stars, no sweat drops, no text. Plain white background.
```

走ってきて（suzu_run）、ロゴにぶつかった瞬間に1、はね返って2で止まる。目の「×」は絵に描く。星やぴよぴよを足すなら画面の方で。ファイル名：Characters/suzu/suzu_crash1.png・suzu_crash2.png

##### ちびすず：縄をくわえてロゴを引っぱる（2コマ）

貼るもの：すずのちびキャラ（suzu_chibi）

```
Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Both frames show the dog seen from the side, facing left, playing tug-of-war with a thick, light brown twisted rope: the dog bites down firmly on the rope with its teeth clearly gripping it, and the rope runs straight out of its mouth horizontally to the left for a short length, about the length of the dog's head, and simply ends there with a clean cut end (it will be continued separately). The dog is leaning back to the right with all four short legs braced and digging in, looking very determined with the bushy eyebrows pulled down. Frame 1: leaning back hard, head pulled back, the rope stretched straight and tight. Frame 2: shaking its head to the side while still pulling, eyes squeezed shut, one front paw lifted, ears flapping, the rope tilted slightly downward. In both frames the rope leaves the mouth at the same height. Draw only the dog and the short piece of rope; nothing tied to the rope. No ground, no shadow, no motion lines, no sweat drops, no text. Plain white background.
```

縄の短いはしをくわえて、ぐいぐい引っぱる。絵の縄は頭くらいの長さで切れていて、その先からロゴまでの縄は画面の方で線として描いてつなぐ（縄の色はこの絵に合わせる）。2コマを交互に出しながら、ロゴを少しずつ右に寄せて、かたむける。ファイル名：Characters/suzu/suzu_pull1.png・suzu_pull2.png（今の、何もくわえていない絵と入れかえ）

##### ちびすず：ロゴの端の字をかじる（2コマ）

貼るもの：すずのちびキャラ（suzu_chibi）

```
Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Both frames show the dog seen from the side, facing right, standing up on its short hind legs with both front paws reaching forward and resting on the top edge of an invisible thick board in front of it on the right, gnawing on the top corner of that board like a chew toy. Frame 1: mouth wide open, about to chomp down, eyes wide and excited, ears perked up. Frame 2: jaws clamped down hard on the invisible edge, cheeks puffed, eyes squeezed shut in satisfaction, head tilted to one side as if tugging and chewing, ears flapping. In both frames the mouth stays at the same height and position. Draw only the dog; nothing in its mouth, no board, no crumbs. No ground, no shadow, no motion lines, no sweat drops, no text. Plain white background.
```

ロゴの左はしの「ジ」に、うしろ足で立って前足をかけて、がじがじかじる。すずはロゴより奥に出して、口のところに「ジ」の角を重ねる。1と2を交互に出す。ファイル名：Characters/suzu/suzu_bite1.png・suzu_bite2.png

##### 主人公のちびキャラ（時間の経過・後ろ姿で手元を動かす・2コマ）

貼るもの：主人公のちびキャラ（ジムの特訓のちびと同じもの）

```
Using the attached chibi character, make a two-frame looping animation of the same character for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same character at exactly the same size and scale, in the same outfit, seen from directly behind (we see only the back of his head and his back, no face), standing with his upper body leaning slightly forward, both elbows bent and both hands busy in front of his chest, hidden by his own body, as if he is absorbed in doing something with his hands. Everything is the same in both frames except the hands and head: in frame 1 the right elbow is raised and the head tilts slightly left; in frame 2 the left elbow is raised and the head tilts slightly right, so alternating them looks like he is busily working away. Do not draw any object, desk, machine, game controller, pen or tool in his hands; nothing in front of him. No ground, no shadow, no motion lines, no sweat drops, no text. Plain white background.
```

時間がたつだけの場面（ゲーセンで何曲か遊ぶ・課題でなやむ など）で、白い縁の枠の中に出す。どの場面でも使うので、手元の物は描かない（体で隠れる）。枠の中は白。「・・・・」は画面で出す。2コマを交互に出す。ファイル名：Characters/player/player_busy1.png・Characters/player/player_busy2.png

#### イベントCG（物語の山場）：劇場アニメのワンシーンのように・立ち絵を貼る・GPTで1枚ごとに新しいチャット

##### プロローグ（雨に打たれる主人公と、去っていく彼女）

貼るもの：主人公の通常の立ち絵

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Scene: a pedestrian crossing under an elevated train line in the electric-town district of Hoshimi, at dusk on the last day before summer vacation, in a sudden heavy summer downpour. The wet asphalt reflects blurred pink and cyan neon from billboards that show only abstract shapes, and the traffic lights glow red. The rain has emptied the usually crowded street: nobody else is there except the two of them.

A wide cinematic shot of the moment right after the hero has been dumped. On the left side, the hero from the attached image stands still in the rain, seen from behind at a three-quarter angle: no umbrella, completely soaked, his black hair and navy shirt dripping and clinging to him, shoulders slightly dropped, head tilted down, arms hanging at his sides, his right hand still loosely clenched in a fist. His eyes are not visible. On the right side, a few steps away, his girlfriend is walking away from him toward the far side of the crossing: a slim young woman in a white short-sleeved blouse, a long pale-gray pleated skirt and white sneakers, holding a large dark navy umbrella low over her head, so that her head, face and hair are always completely hidden by the umbrella. She glances back at him over her shoulder as she leaves, but the tilted umbrella keeps her face completely hidden; only the turn of her shoulder shows that she is looking back. Lots of empty rainy space between them to show the distance.

Keep the bottom quarter of the picture simple (wet road and reflections only), because a dialogue box will be placed there. Cold blue-gray tones with small spots of neon color. Melancholic and quiet, like the breakup scene of a TV drama.

No text, letters, logos or user interface anywhere. 16:9.
```

名前を決めた直後のプロローグ。この一枚絵の上で、振られるやり取りを文字だけで流してから、暗転して夜のデンキ街であきの場面。元カノは頭と髪を傘でいつも隠す（顔を見せない。誰なのかを決めないため）。右手のこぶしは「最初は絶対グー」のクセ（グーを出して負けた）の小ネタ。元カノの顔や髪が見えたら「Her face and hair must be completely hidden by the umbrella.」、主人公の目が見えたら「His eyes must not be visible.」と送る。ファイル名：Backgrounds/prologue_rain.png（会話がこの名前で使っている）

##### 風船を配るたぬき（出会い）

貼るもの：ワフワフさんの立ち絵（wafuwafu_normal）＋ 風船の女の子（girl_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A blazing summer afternoon in the pedestrian-only main street of an Akihabara-like electric town, heat haze over the asphalt, colorful shop signs with only abstract shapes. The shabby tanuki mascot costume from the attached image hands red balloons to a crowd of happy children. In front of it, a small girl (the girl from the attached image) has just won rock-paper-scissors against the mascot and throws both arms up in triumph, while the mascot holds out its losing paw. A little apart, the hero has just asked to play too, pointing at himself; the mascot keeps its body toward the children and only turns its head away from him, coldly snubbing him, and does not offer him a balloon. Bright, cheerful and a little funny.
```

ev_wafu_meet（歩行者天国）。大人の相手はしない、と断られる場面。ファイル名：Backgrounds/cg_wafu_meet.png

##### ステージの上で、ウィッグが落ちる（るんの正体）

貼るもの：るんの立ち絵（run_surprised）＋ るいの立ち絵（rui_surprised）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A small, packed underground live house. A scuffle breaks out in the front row, and the idol from the attached image leans far out from the edge of the stage, one hand stretched toward the crowd to stop the fight. In that instant her soft pastel mint-green twin-tail wig slips off and hangs in mid-air, revealing short black hair underneath: the young man from the second attached image, wide-eyed. Frozen moment: the crowd's glow sticks stop in the air, every face turned to the stage, pastel blue and pink stage lights cutting through the haze, a few loose strands of the wig glittering in the light.
```

ev_run_reveal。物販の前の客がもめて、止めに入ったところで落ちる（前の案の「扇風機で飛ぶ」はやめた）。ファイル名：Backgrounds/cg_run_reveal.png

##### 路地裏のたぬき（目が青く光る）

貼るもの：ワフワフさんの立ち絵（wafuwafu_blank）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Night in a narrow back alley of an Akihabara-like electric town, wet pavement, tangled cables and air conditioner units, pink and cyan neon spilling in from the main street. The shabby tanuki mascot costume from the attached image crouches at the back door of an electronics shop, its arms full of stolen circuit boards, and slowly turns its head toward the viewer; its eyes glow an eerie blue. In the near foreground, the hero's wrist device lights up blue by itself. Creepy, but a little sad.
```

ev_tanuki_stakeout。メイドカフェで張り込んだ夜。この絵のあと、たぬきとバトル。ファイル名：Backgrounds/cg_tanuki_alley.png

##### 逮捕のニュース（夜の部屋のテレビ）

貼るもの：ワフワフさんの立ち絵（wafuwafu_blank）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The hero's small apartment room at night, lit only by a TV. On the TV screen, a night news report: the shabby tanuki mascot costume from the attached image is being led to a police car by two officers, red lights flashing. It does not resist at all; its head is tilted back, looking up at the night sky. The hero's silhouette sits in the dark in the foreground, seen from behind, frozen. The TV is the focus.
```

ev_wafu_arrest_news（家のテレビで見る。前の案のコンビニはやめた）。テレビの字幕は入れない。ファイル名：Backgrounds/cg_wafu_news.png

##### 面会室のワフワフさん（中の人）

貼るもの：ワフワフさんの「中の人」（wafuwafu_inner）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

An ordinary, slightly old visiting room in a Japanese police station with flat pale mint-green walls, morning light. Behind a wide glass window in a silver aluminum frame, with a small round speaking hole, sits the tired middle-aged man from the attached image, the person inside the mascot costume, smiling faintly and a little sadly. The hero's reflection is faint on the glass.
```

ev_wafu_visit。今は背景（detention_room）と立ち絵で出しているので、後回しでよい。ファイル名：Backgrounds/cg_interrogation.png

##### 峠の草むらのアンテナ

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Night at the far end of a mountain pass, tall summer grass under a starry sky, the lights of the city glittering far below. The hero's hands part the grass to reveal a crooked homemade antenna built from scavenged electronic parts: an amplifier wrapped round and round with wire, half-finished, a tiny red light blinking at its base, and a single strand of brown tanuki-costume fur stuck at its base. Quiet and ominous.
```

ev_touge_receiver。組みかけで半分止まっている（前の案の「59」の画面はやめた）。ファイル名：Backgrounds/cg_antenna.png

##### 峠の上の小山社長（決勝前夜）

貼るもの：小山の「うつろ（koyama_blank）」

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The summit of a mountain pass at night, the lights of a huge city spread far below and a sky full of stars. Beside a now fully built, tall homemade antenna that hums with pale blue light, stands the handsome young company president from the attached image, in his tailored navy three-piece suit with the star lapel pin. He turns toward the viewer with a calm, empty smile; his eyes and the smartwatch on his wrist glow an eerie blue. In the foreground, the hero, out of breath, seen from behind; his own wrist device glows blue too, the light leaking out around a small homemade cover shaped like a cute robot face with three round eyes in a row.
```

ev_touge_koyama。前の案の「くたびれた中年」はまちがい（32歳の若社長）。ファイル名：Backgrounds/cg_koyama_touge.png

##### 光の中から降りてきたもの（決勝前夜）

貼るもの：宇宙人の立ち絵（alien_normal）＋ 小山（koyama_sad）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The summit of a mountain pass at night, the sky glowing in strange, unnatural colors. A huge column of blue light pierces the sky, and the alien from the first attached image descends slowly inside it, its three glowing arms joined into a ring above it, the ends shaped like rock, scissors and paper hands. Grass and dust blow outward, the city lights far below. The hero stands facing it, small in the frame, seen from behind, fists clenched. On his wrist device is a small homemade cover shaped like a cute robot face with three round eyes in a row (the middle one a tiny camera lens), shining softly. Behind him, the young company president from the second attached image sits dazed on the ground, as if just waking up.
```

ev_alien_invasion。小山社長に勝ったあと、峠で見る（前の案の「町の上・あきと一緒」はやめた）。小山は正気にもどったばかりで、うしろに座りこんでいる。主人公のジャケッチには、エドガーの「ロボの顔のカバー」（目が3つ）が付いている（「ロボの顔のおかげだよ」）。3本の腕の輪は、星見電機のロゴと同じ形。ファイル名：Backgrounds/cg_alien.png

##### 駅前カップに王者が飛び入り（4日目）

貼るもの：チャンピオンの立ち絵（champion_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Sunday morning in a station-front plaza in a big Japanese city, summer sun. A small, homemade tournament stage with a hand-painted banner showing only abstract shapes and a few folding chairs. The reigning champion from the attached image steps onto the little stage with his arms crossed, and the small crowd of locals turns in shock. Beside the stage, a cheerful young streamer with fluffy orange-brown hair, two colorful hair clips and an orange apron holds a microphone, mouth wide open in surprise. In the foreground, seen from behind, the hero and the hero's best friend, a friendly young man with messy light brown hair and a pen behind one ear, in an open khaki shirt freeze.
```

ev_cup_champion。司会はしゃる。ここで負けて「決勝であいつに勝つ」が目標になる。ファイル名：Backgrounds/cg_champion_cup.png

##### ジャン王子の入場（本戦1回戦）

貼るもの：ジャン王子の立ち絵（prince_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A big indoor tournament arena. Pink smoke and spotlights; the dazzling prince character from the attached image walks out of the smoke down the runway holding a red rose in his teeth, giving a dazzling wink, while the audience screams, waving pink paper fans (uchiwa) and glow sticks. The fans show only hearts and abstract shapes, no letters. Comical and over the top.
```

ev_tournament_round1。ネタ枠。会場の9割が王子のファン。ファイル名：Backgrounds/cg_prince_entrance.png

##### 決勝の相手は井上

貼るもの：井上の「メガネなし（inoue_noglasses）」

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A huge tournament arena under blinding spotlights, the crowd a blur of light and pink paper fans behind. The young woman from the attached image walks up the steps onto the final stage without her glasses, holding them folded in one hand, her eyes fixed on the viewer, calm and fierce. Light glints off the glasses' lenses. Her hair moves slightly in the air from the stage fans.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

ev_finals_inoue。メガネはもう外している（伊達だった）。ファイル名：Backgrounds/cg_inoue_finals.png

##### 優勝インタビューのあと、井上が呼ぶ

貼るもの：井上の「メガネなし（inoue_noglasses）」と「照れ（inoue_shy）」

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Right after the final, in the arena. Gold confetti still drifts through the spotlights over the stage far behind, where the victory interview has just ended, and the crowd is still cheering. In the dim side passage near the stage, the young woman from the attached image, without glasses, leans out from the shadow a few steps in front of us and looks straight at us, cheeks red, a small, embarrassed but happy smile, one hand slightly raised as if calling "over here."

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at eye level from the passage; she leans out from the shadow in the middle; the bright stage far behind her.
```

dlg_inoue_confess（優勝インタビューで井上のことを話したあと「ねえ。こっち」）。ファイル名：Backgrounds/cg_inoue_confess.png

##### 2人ともナンバーワン（りぼん）

貼るもの：りぼんの立ち絵（ribbon_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A riverbank at sunset in late summer, the grassy slope and the river glowing gold, a railway bridge far off behind her. We are sitting on the slope right next to the young woman from the attached image, and she has turned to us: her face is very close, only a hand's width away, filling the middle of the picture, and she looks straight into our eyes with a gentle, shy smile, cheeks red. Her wrist is free of bandages. No name tag on her hoodie. Warm backlight around her, the wind moving the grass and the small, muted violet ribbon bow in her snow-white hair. Quiet, tender and full of promise.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at her eye level, very close; her face in the middle; the river and bridge softly blurred behind.
```

ev_ribbon_number1（河原のデート）。2026-12-19 本人：チャームを付けるところは意識しなくてよい。同じような画角で、すごく近くで見つめ合う。ファイル名：Backgrounds/cg_ribbon_number1.png

##### バイトの日：ネコ耳の衣装（りぼん）

貼るもの：りぼんの立ち絵（ribbon_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The rhythm-game corner of a busy arcade in an electric-town district in the evening, colorful neon and screens showing only abstract shapes and falling notes. A small crowd is gathered around the rhythm-game cabinets in the background, blurred, holding up smartphones whose screens show only light. Right in front of us, beside her rhythm-game cabinet, the young woman from the attached image has been made to wear an original collab-event costume instead of her usual clothes: a black cat-ear headband, a short white-and-black sleeveless top that leaves her midriff bare, a short frilly black skirt, black thigh-high socks, fingerless cat-paw gloves and a small cat-tail accessory. It shows much more skin than she ever would choose, but nothing is explicit and no underwear is visible. The small, muted violet ribbon bow is still in her snow-white hair. She has just noticed us: she tugs the hem of the skirt down with one hand and covers her bare stomach with the other arm, face bright red, eyes turned away from us, lips pressed together. Embarrassed, cute and a little funny. No name tag. No readable text, no logos.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing at eye level, a few steps away; she is in the middle from head to knees; her cabinet stands straight beside her; the crowd small and blurred behind.
```

ev_date_ribbon_cosplay（バイトの日：来ないで）。2026-12-19 本人：ネコ耳で露出多めの衣装を着せられて恥ずかしがる。全年齢の範囲（下着は見せない）。ファイル名：Backgrounds/cg_ribbon_cosplay.png

##### 新しいメイド服の試着（めあ）

貼るもの：めあの立ち絵（mea_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The inside of a cute pastel-pink maid café at night after closing time: chairs turned up on some tables, only the warm lights over the counter on. The young woman from the attached image steps out from behind the curtain of the staff room in front of us, trying on a new maid outfit the café owner designed: it is the same pink-and-black maid style, but far too daring, a tiny frilly skirt, a small apron, bare shoulders, and a back made of only a few thin crossed ribbons. It shows much more skin than a normal maid uniform, but nothing is explicit and no underwear is visible. She hugs her own arms across her chest, knees pressed together, face bright red, looking at us with an embarrassed, half-angry, half-laughing expression, as if saying "this is impossible." Her long pink twin tails and black ribbons as in the attached image. Comical and sweet. No readable text, no logos.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing at eye level, a few steps away; she is in the middle from head to knees; the café counter and tables level behind her.
```

ev_date_mea_costume（新しいメイド服）。2026-12-19 本人：オーナーが作った新作を主人公にだけ見せるが、露出がすごすぎて「これは着れないね」。全年齢の範囲（下着は見せない）。ファイル名：Backgrounds/cg_mea_costume.png

##### 観客ひとりの引退ライブ（るん）

貼るもの：るんの立ち絵（run_normal）＋ 主人公（player_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A small, cozy underground live house for about fifty people, empty except for two people. On the low stage, the idol from the first attached image, in her full mint-green and white idol stage costume and long mint-green twin tails, sings into a microphone with her eyes closed, swaying gently. Soft pastel mint-green and pink stage lights glow through the haze with small sparkles of light. In the center of the floor, only a few steps from the stage, the hero from the second attached image stands alone, seen from behind, raising one glowing mint-green penlight. Warm, intimate and beautiful: the only fan at her last concert.
```

ev_run_private_live。最後は「るん」の衣装で歌う（2026-12-16 に変更）。ファイル名：Backgrounds/cg_run_private_live.png

##### 一生のお願い（なーちゃん）

貼るもの：なーちゃんの入院服の立ち絵（nana_hospital_tearsmile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A hospital room in the evening, orange light through the window. The windowsill behind her is crowded with a small trophy, an acrylic character stand and a photo from a maid café day. We stand beside the bed. The young woman from the attached image, in hospital clothes, sits on the bed and holds the sleeve of our arm with both hands (our short dark navy sleeve and forearm at the edge of the picture), looking up at us with a shy, serious, slightly teary smile, cheeks red.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing beside the bed, looking down a little; the bed runs straight across the picture; her face and her hands on our sleeve in the middle.
```

ev_nana_couple。「一生のお願い。あたしの、彼氏になって」。アクスタの絵柄は、実在のキャラにしない。ファイル名：Backgrounds/cg_nana_couple.png

##### 屋敷の窓から連れ出す（めあ）

貼るもの：めあの立ち絵（mea_surprised）＋ ご主人様（master_smile）＋ すず（suzu_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Night at a grand Western-style mansion on a hill. In the foreground, the hero has climbed up to a lit second-floor window and holds out his hand; the young woman from the first attached image, in her maid outfit, leans out of the window and grabs it, eyes wide and teary. Far below, by the open front door, the aristocratic young man from the second attached image kneels hugging a scruffy gray miniature schnauzer (the dog from the third attached image) in pure bliss, not noticing anything. Moonlight and warm window light, a little funny and very romantic.
```

ev_mea_rescue。すずにご主人様の気を引かせて、そのすきに連れ出す。ファイル名：Backgrounds/cg_mea_rescue.png

##### 夏の終わり、ワフワフさんが戻る（トゥルーエンド）

貼るもの：ワフワフさんの立ち絵（wafuwafu_happy）＋ 風船の女の子（girl_happy）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The last day of summer vacation, late afternoon in the crowded pedestrian-only main street of an Akihabara-like electric town, golden light and long shadows. The shabby tanuki mascot costume from the attached image is back, surrounded by laughing children; the little girl from the attached image jumps beside it. The mascot holds out a single red balloon to the hero, who reaches up to take the string, seen from a three-quarter back angle. Bright, warm and a little bittersweet, like the last shot of a summer movie.
```

ev_end_true。「大人に配る風船は、ないのです。今日だけ、なのです」。ファイル名：Backgrounds/cg_end_true.png

#### イベントCG：彼女ごとの5枚（2026-12-19 本人が選んだ。cg_ribbon_number1・cg_nana_couple・cg_inoue_confess は上のものを使う）

##### 隣の台の店員さん（りぼん・序盤）

貼るもの：りぼんの立ち絵（ribbon_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The rhythm-game corner of a busy arcade in an electric-town district in the evening, colorful neon and screens showing only abstract shapes and falling notes. We are sitting at our own rhythm-game cabinet and have turned to look at the identical cabinet right next to us. At that cabinet, the young woman from the attached image, on her day off, plays with lightning-fast hands; her fingertips are really pressing down the glowing round buttons. We see her side profile: headphones on her ears, the small, muted violet ribbon bow in her snow-white hair, eyes calm and half-closed, the faintest smile. No name tag on her hoodie. At the near edge of the picture, the side of our own cabinet. Cool and a little magical: the moment we learn that she is the top-ranked player.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at sitting eye level, turned to the side; her cabinet straight in front of us in the same perspective as ours; framed from her head down to the button panel.
```

ev_ribbon_neighbor。ランキング1位が本人だとわかる場面。2026-12-19 本人：台の向きと紫のリボン、ボタンを押していない手を直す。ファイル名：Backgrounds/cg_ribbon_neighbor.png

##### 夏祭り、パーカーで射的（りぼん）

貼るもの：りぼんの立ち絵（ribbon_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A summer festival at night: strings of red and white paper lanterns, a crowd in yukata blurred in the background, a taiko drum stage glowing far off. Seen from the side and a little in front of a shooting-gallery counter: the young woman from the attached image, in her usual hoodie and skirt (not a yukata, no name tag), leans over the counter and aims a toy cork gun with calm, perfect focus, one eye closed; a small round cork has just popped out of the muzzle and flies out of the picture. The shelf of prizes is outside the picture; we only see the counter, her and the hero. Beside her, the hero watches, impressed, holding a clear bag of the prizes she has already won. Warm lantern light, cool and cute.

Camera: at eye level from the customer side of the counter, a little to her front-left; the counter runs straight across the picture; framed from the waist up for both people; no prize shelf in view.
```

ev_festival_ribbon。「的、止まってるから。譜面より簡単」。2026-12-19 本人：コルク銃にして、景品の棚は映さない。ファイル名：Backgrounds/cg_ribbon_festival.png

##### 海、浮き輪（りぼん）

貼るもの：りぼんの水着の立ち絵（ribbon_swim_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A bright summer beach with clear turquoise water and white sand, the shore and beach umbrellas behind. We are standing waist-deep in the water, looking down a little: right in front of us, the young woman from the attached image, in the same swimsuit (she has left the white hoodie and the headphones on the sand), floats in a big pastel inner tube; she is inside the ring, her body goes down through the hole of the tube into the water, and her arms rest on top of the tube. She looks up at us with a small, satisfied, sleepy smile. Our own hand holds the edge of the tube at the bottom of the picture. Sparkling water and light reflections, calm and sweet.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, from a little above, looking down at her in the float; the inner tube is a flat ring lying on the water.
```

ev_date_ribbon_beach（海のデート）。泳げないので浮き輪。「浮いてる」。2026-12-19 本人：主人公は水着、りぼんは浮き輪の輪の中に入る。ファイル名：Backgrounds/cg_ribbon_beach.png

##### 映画で寝る（りぼん）

貼るもの：りぼんの「目を閉じた（ribbon_eyesclosed）」

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Inside a dark movie theater, seen from the front, from below the big screen: the screen is behind the camera, and its soft blue-white light shines straight onto the two of them and the rows of seats behind them; there is no other light. The young woman from the attached image has fallen fast asleep with her head on the hero's shoulder, mouth slightly open, her headphones around her neck, one sleeve-covered hand still holding a half-eaten bucket of popcorn on her lap. No name tag on her hoodie. The hero sits stiffly upright and stares at the screen, not daring to move; both of his hands rest naturally on his knees. A few empty seats around them. Quiet, warm and a little funny.

Camera: from the front at seat height, facing the two of them, as if from the screen; the row of seats runs straight across the picture; framed from their heads to their laps.
```

ev_date_ribbon_10（デートの小さいイベント）。「肩、いい枕だった」。2026-12-19 本人：名札を外す、光はスクリーンから、主人公の腕を自然に。ファイル名：Backgrounds/cg_ribbon_movie.png

##### じゃんけんチェキ（めあ・序盤）

貼るもの：めあの立ち絵（mea_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Inside a cute pastel maid café with cream walls, pink accents and warm lights. Seen from the point of view of the instant camera: the young woman from the attached image, in her maid outfit, poses for an instant photo (cheki) side by side with the hero. Together they make one heart shape with their hands between them: she makes her half perfectly, he makes the other half awkwardly. She leans toward him with a teasing, confident smile; he looks stiff and embarrassed. Soft camera-flash light. Sweet and funny.

Camera: straight on at chest height, like the instant camera itself; both people from the waist up, centered; a plain café wall behind them.
```

ev_mea_cheki（じゃんけんで負けたあとのチェキ）。ファイル名：Backgrounds/cg_mea_cheki.png

##### しゃるとすず（めあ・序盤）

貼るもの：めあの私服（mea_casual_smile）＋ すず（suzu_normal）＋ しゃる（shal_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A sunny station-front plaza on a summer afternoon, trees and a small fountain behind. In front of us, the young woman from the first attached image, in her casual clothes, crouches down and happily ruffles the face of the scruffy gray miniature schnauzer from the second attached image, which sits with a deadpan, old-man expression. Behind them, the young man from the third attached image films them with a smartphone on a selfie stick, looking flustered. We are watching them. Bright, funny and gentle.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing, looking down a little; she and the dog large in the middle, the young man behind them.
```

ev_mea_dog（「かわいい〜！」。ご主人様は犬好きだと知る）。ファイル名：Backgrounds/cg_mea_suzu.png

##### 夏祭り、金魚すくい（めあ）

貼るもの：めあの私服（mea_casual_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A summer festival at night: food stalls under red and white paper lanterns, a crowd blurred in the background. We are crouching at a goldfish-scooping stall. Across the shallow blue tub, the young woman from the attached image, in her casual clothes (not a yukata), proudly holds up a small clear plastic bag with three red goldfish toward us, beaming. Our own hand holds a torn paper scoop at the bottom of the picture. Lantern light reflects in the water. Warm, happy and a little teasing.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at crouching height, across the goldfish tub; the tub's rim runs straight across the bottom.
```

ev_festival_mea。「見て、三匹。お兄さんは？」「……ゼロ。」。ファイル名：Backgrounds/cg_mea_festival.png

##### 海、はじめての海（めあ）

貼るもの：めあの水着の立ち絵（mea_swim_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A bright summer beach with clear turquoise water and white sand. The young woman from the attached image, in the same swimsuit and sheer long-sleeved cover-up, stands at the water's edge a few steps in front of us with one foot in a small wave, the first time she has ever been in the sea, and looks back at us over her shoulder with a sweet, teasing smile, cheeks pink. A half-built sandcastle on the sand nearby. No bruises or marks anywhere. Bright and happy.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing on the sand at eye level; she is in the middle, full body, looking back at us.
```

ev_date_mea_beach（海のデート）。上着は脱がない。アザは描かない。ファイル名：Backgrounds/cg_mea_beach.png

##### お母さんの退院（めあ）

貼るもの：めあの私服（mea_casual_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

In front of the entrance of a hospital on a bright summer morning, green trees and a clear sky. The young woman from the attached image, in her casual clothes, has just tied a small pink ribbon onto the small heart charm on the hero's wrist device; she still holds his wrist with both hands and smiles up at him, happy and a little teary. A step behind her, her mother, a gentle, slender woman in her late forties with long dark-brown hair tied low, in a pale cardigan and holding a small bouquet, smiles warmly at them. Soft, bright and full of relief.

Camera: at eye level from the side, medium shot; the two of them in front, the mother a step behind between them; the hospital entrance straight behind.
```

ev_mea_discharge（好感度70）。お母さんの立ち絵は無いので、文で描く。ファイル名：Backgrounds/cg_mea_discharge.png

##### 夏祭り、端っこを歩く（井上）

貼るもの：井上の立ち絵（inoue_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A summer festival at night, seen from its quiet edge: the bright, crowded street of stalls and red and white paper lanterns glows on one side, while the young woman from the attached image walks along the dim edge by an old stone wall, away from the crowd. The lantern lights reflect in her glasses. She glances sideways at the hero walking next to her with a cool, slightly amused look, as if she is reading his habits. A calm, quiet moment between them.

Camera: at eye level from slightly in front of them as they walk toward the camera; the stone wall on one side, the bright stalls on the other side.
```

ev_festival_inoue。「人混み、苦手そうなのに」「だから、端っこ歩くの」。ファイル名：Backgrounds/cg_inoue_festival.png

##### 海、平日の昼なら空いてる（井上）

貼るもの：井上の水着の立ち絵（inoue_swim_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A crowded summer beach at midday under a bright blue sky, clear turquoise water and white sand, colorful beach umbrellas and people all around. We are standing in the shade of a big beach umbrella, looking down. On the beach towel at our feet, the young woman from the attached image, in the same swimsuit, lies face down, propped up a little on her elbows, her open white beach shirt laid beside her. Glasses on, cheeks faintly red, she holds the small tube of sunscreen up toward us without quite looking at us, trying to look cool and rational. Bright summer light and the umbrella's cool shade. No text on the tube.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing and looking down at her on the towel; the umbrella's edge at the top; the bright sea and the crowded beach behind.
```

ev_date_inoue_beach。「日焼け止め、塗り直すから。背中、届かない」「変な意味じゃない。合理的な判断」。2026-12-19 本人：昼にした。うしろを向く形はうまくいかなかったので、寝転がる形にした。ファイル名：Backgrounds/cg_inoue_beach.png

##### タオルを借りる（井上）

貼るもの：井上の「照れ（inoue_blush）」

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The small entrance hall (genkan) of an apartment on a rainy summer evening. We are standing in the open doorway, soaked, the rain behind us. Just inside, the young woman from the attached image, also soaked, her hair dripping, holds out a fluffy white towel to us with both hands. Her black-rimmed glasses are completely fogged up white, so her eyes cannot be seen, and her cheeks are red. Warm hallway light behind her: an awkward, close moment.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, from the doorway at eye level, looking into the hallway; the door frame straight at the edges.
```

ev_date_inoue_47（デートの小さいイベント）。「メガネ、曇ってる」「……上がってく？」。ファイル名：Backgrounds/cg_inoue_towel.png

##### あーん（井上）

貼るもの：井上の「照れ（inoue_blush）」

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A grassy riverbank on a sunny summer afternoon, the river sparkling and a bridge far off. We are sitting on the grass right next to the young woman from the attached image, who has turned to us with a plastic container of homemade pudding on her lap. She holds out a spoonful of pudding toward our mouth, close to us, staring at the spoon with a serious, focused face, glasses on, cheeks slightly red. Soft, cute and awkward.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, sitting at her side, close; her face and the spoon in the middle of the picture.
```

ev_date_inoue_35（デートの小さいイベント）。「口、開けて」「……今の、なし」。ファイル名：Backgrounds/cg_inoue_aan.png

##### 一日だけのメイド（なーちゃん）

貼るもの：なーちゃんのメイド服（nana_maid_smile）＋ めあ（mea_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Inside a cute pastel maid café with cream walls, pink accents and warm lights. We are the customer sitting at the table. Across the table, the young woman from the first attached image, in her maid outfit, makes a heart shape with both hands toward us over a plate of omelette rice with a ketchup heart in front of us, face bright red but giving it everything, eyes squeezed shut. Behind her, the experienced maid from the second attached image claps and cheers her on with a wink. Bright, sweet and comical.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, sitting at the table; the table runs straight across the bottom with the plate in front of us; she stands across it.
```

ev_nana_maid_work。萌え萌えきゅん。ファイル名：Backgrounds/cg_nana_maid.png

##### 夏祭り、光る腕輪（なーちゃん）

貼るもの：なーちゃんの立ち絵（nana_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A summer festival at night: rows of food stalls under red and white paper lanterns, a crowd blurred in the background. The young woman from the attached image stands right in front of us, with a bag of cotton candy and a water-balloon yo-yo hanging from her wrist, and proudly holds her arm up toward us to show off a cheap glowing bracelet (thin rings of light in pink, green and blue), grinning with her small fang. Right behind her, a stall sells dozens of the very same glowing bracelets. Lantern light and glow colors, lively and cute.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at eye level, a step away; her raised arm and the bracelet in the upper middle; the stall straight behind her.
```

ev_festival_nana。「世界に三個しかないやつ」。ファイル名：Backgrounds/cg_nana_festival.png

##### 海、波打ちぎわ（なーちゃん）

貼るもの：なーちゃんの水着の立ち絵（nana_swim_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A summer beach in the late afternoon, the light turning golden over the sea. We stand on the wet sand. A step in front of us, the young woman from the attached image, in the same swimsuit, stands ankle-deep as a small wave washes over her feet; she has turned back to us, laughing at how cold it is, holding her hair back with one hand and reaching her other hand out toward us. The thin hospital wristband on her left wrist catches the light. Sparkling, happy, and a little fragile.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing on the sand, at eye level; she is in the middle, full body, the waves coming in from the side.
```

ev_date_nana_beach・ev_date_nana_beach2（入院の前と後の2本で同じ絵を使う）。「冷たっ」。ファイル名：Backgrounds/cg_nana_beach.png

##### 夜の中庭（なーちゃん）

貼るもの：なーちゃんの入院着（nana_hospital_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A hospital courtyard at night: trimmed hedges, a path lit by a few low lamps, the hospital windows mostly dark, a clear sky full of stars. We are crouching behind a hedge, very close to the young woman from the attached image, in her hospital pajamas and cardigan; her face is right in front of us. She holds a finger to her lips and looks at us with a mischievous, blushing smile. Behind her, a nurse's flashlight beam sweeps along the path. Cool blue night light and warm lamp glow, tense and sweet.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at crouching height, very close; the hedge at one edge, the path and the flashlight beam behind her.
```

ev_date_nana_31（デートの小さいイベント）。「{player}くんの心臓の音、聞こえる」。ファイル名：Backgrounds/cg_nana_courtyard.png

##### グッズ売り場の男の子（るい・序盤）

貼るもの：るいの立ち絵（rui_surprised）＋ 厄介オタ（otaku_angry）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The merchandise table in the lobby of a small underground live house before a show: pin badges, towels and posters showing only abstract shapes and stars, a line of fans, warm lobby lights. The young man from the first attached image, in his black cap and with his black face mask pulled up over his nose and mouth, shrinks back as the big fan from the second attached image points his glow stick at him accusingly. The hero steps in between them from the side, one arm out to shield him, seen from a three-quarter back angle. Under the cap brim, light-blue eyes look up at the hero in surprise.

Camera: at eye level from the side of the merchandise table, medium shot; the table runs straight along the back; the three people from the waist up.
```

ev_run_goods（助ける）。帽子とマスクで、まだ誰かわからない。ファイル名：Backgrounds/cg_rui_goods.png

##### 夏祭り、キツネのお面（るい）

貼るもの：るいの立ち絵（rui_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A summer festival at night: food stalls under red and white paper lanterns, a crowd blurred in the background, the first fireworks just blooming in the sky. The young man from the attached image stands right in front of us, without his cap tonight, a plain white festival fox mask pushed up on the side of his head and his black face mask pulled down to his chin. He holds out a plastic tray of yakisoba toward us to share, split so that we get the bigger half, and smiles softly at us. Lantern light on his face, gentle and warm.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at eye level, a step away; the yakisoba tray held out toward us at the bottom middle.
```

ev_festival_run。「焼きそば、半分こしよっか」。ファイル名：Backgrounds/cg_rui_festival.png

##### 海、今日だけ、るんで（るん）

貼るもの：るんの水着の立ち絵（run_swim_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A bright summer beach with clear turquoise water and white sand. A few steps in front of us, the idol from the attached image, in the same swimsuit with long mint-green twin tails, stands at the water's edge facing us, hands clasped behind her back, with a shy, happy, slightly nervous smile, as if asking us "is this okay?" Sparkling water, a clear blue sky, bright and a little bashful.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing at eye level, a few steps away; she is in the middle, full body.
```

ev_date_run_beach（るいで来て、着替えたらるん）。ファイル名：Backgrounds/cg_run_beach.png

##### 高架下で、ほんとの名前（るい）

貼るもの：るいの立ち絵（rui_sad）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Dusk under an elevated railway in the electric-town district: concrete pillars, the underside of the tracks, a train with lit windows passing overhead, an orange sky at the end of the street and neon just starting to glow. The young man from the attached image stands facing us, close. He has just taken off his black cap and holds it against his chest, his black face mask pulled down to his chin, eyes wet with tears but smiling softly at us; his short black hair moves in the wind of the passing train. Quiet and honest, a turning point.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at eye level, close; the street and the elevated tracks go straight back behind him.
```

ev_run_outside（正解のあと）。「ばかだな。泣かせないでよ」。ファイル名：Backgrounds/cg_rui_outside.png

##### おそろいの帽子（るい）

貼るもの：るいの立ち絵（rui_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A busy pedestrian street of an Akihabara-like electric town on a sunny afternoon, shop signs with only abstract shapes. The young man from the attached image and the hero wear exactly the same brand-new black baseball caps. He has just put the cap on the hero's head himself and is fixing the brim, smiling happily, while two girls passing by in the background point at them and whisper with smiles. The hero looks embarrassed, his eyes hidden by his bangs and the brim. Bright and playful.

Camera: at eye level from the front, medium shot of both from the waist up; the passers-by small in the background.
```

ev_date_run_38（デートの小さいイベント）。「2人とも同じなら、2人とも目立たない」。ファイル名：Backgrounds/cg_rui_cap.png

#### イベントCG：男友だちと大会（2026-12-19。準々決勝は上の cg_prince_entrance を使う）

##### あきと、一回だけ本気で（あき）

貼るもの：あきの立ち絵（aki_serious）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A sunny station-front plaza on a summer afternoon, trees and a small fountain behind, a few people watching from a distance. The hero's best friend from the attached image faces us a few steps away, in the middle of throwing his first hand of rock-paper-scissors at us with full seriousness; his face is tense and determined for once. At the bottom of the picture, our own fist comes forward to meet his. His notebook full of sticky notes lies closed on a bench behind him. A frozen, decisive moment, warm and a little nostalgic.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at eye level, a few steps away; his whole upper body in the middle; our fist at the bottom.
```

ev_aki_match。「ノートは置いてきた。今日は読まない」。ファイル名：Backgrounds/cg_aki_match.png

##### はじめての料理配信（しゃる）

貼るもの：しゃるの立ち絵（shal_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The inside of a tiny, cozy old neighborhood coffee shop in present-day Japan, in the afternoon, soft sunlight through the window. We sit at the short wooden counter. Across it, the young man from the attached image, in his apron, stands at the small kitchen with a smartphone on a little tripod pointed at him and a plate of freshly made spaghetti napolitan in front of him. He has just read a comment on the phone screen and smiles at us with wet eyes. On the counter in front of us lies an old, worn recipe notebook open to a blank page. The phone screen shows only blurred light, no letters. Warm, quiet and moving.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, sitting at the counter; the counter runs straight across the bottom; he is in the middle behind it.
```

ev_shal_cook4。「常連さんだ。母の」「白紙のページに、なんて書くんだ」。ファイル名：Backgrounds/cg_shal_stream.png

##### 峠の夜明けにお守り（フライ）

貼るもの：フライの立ち絵（fly_smile）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The top of a mountain pass at dawn, the eastern sky turning white and gold, the last stars fading, the city far below still asleep in blue haze. The young man from the attached image leans against the side of his car at the edge of the road and holds out a small cloth charm (omamori) toward us without quite looking at us, a slightly embarrassed half smile. Our own hand reaches in from the bottom of the picture to take it. Fresh, quiet morning air.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, at eye level, a step away; the car and the road edge run straight across; the sunrise sky fills the upper half.
```

ev_fly_dawn。「夜明けまで付き合ったやつにやることにしてる」「お前が一人目だ」。お守りに字は入れない。ファイル名：Backgrounds/cg_fly_dawn.png

##### 準決勝、数見と向き合う

貼るもの：数見の立ち絵（kazumi_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A huge tournament arena for the semifinal, bright spotlights on a square stage, the crowd a blur of light around it. We stand on the stage. Across from us, the young researcher from the attached image, in his white lab coat, holds his tablet up toward us; its screen glows with only abstract bar charts and dots, no letters or numbers. He looks calm and certain, as if he has already calculated the result. Cool, tense, analytical.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.

Camera: first-person, standing on the stage at eye level; the stage floor is level and straight; he is in the middle.
```

ev_tournament_semi。「手を読むんじゃない。数えるんだ」。タブレットに字や数字は入れない。ファイル名：Backgrounds/cg_kazumi_semi.png

##### 決勝、王者と向き合う（客席に仲間）

貼るもの：王者（champion_calm）＋ ジャン王子（prince_smile）＋ あき（aki_grin）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A huge, packed tournament arena for the final under blinding spotlights. On the square stage, the champion from the first attached image stands facing the hero, calm and heavy, one fist lowered at his side. In the front row of the stands behind the hero, the dazzling prince from the second attached image and the hero's best friend from the third attached image cheer wildly, waving pink paper fans (uchiwa) that show only hearts, no letters; around them, local fans hold a long hand-painted banner with only simple shapes. The hero stands in the foreground, seen from behind. Electric, the biggest moment of the summer.

Camera: at eye level from behind the hero's shoulder; the champion in the middle of the level stage; the front row of the stands at one side, clearly behind the hero.
```

ev_finals（井上のルートでないとき）。「ジャンブレは運じゃない」。うちわと横断幕に字は入れない。ファイル名：Backgrounds/cg_champion_finals.png

#### 動画：決勝の井上の登場（4カット・約16秒。どのカットも「始まり」と「終わり」の2枚を作って、Hailuo で間を動かす）

##### ①-始まり 一枚絵：満員のアリーナ（引き・照明は客席）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A huge indoor tournament arena a moment before the final match, seen from high in the stands behind the crowd. Every seat is full; thousands of people hold up glow sticks and pink paper fans (uchiwa) that show only hearts and abstract shapes. A long, straight runway leads from a dark entrance tunnel at the far end to a square stage in the center. The stage is empty and still dark; colored spotlights sweep over the crowd. Light stage haze in the air. Electric, expectant atmosphere.
```

1カット目の「始まり」。人物はいない。ファイル名：Art/Source/movie/inoue_finals/k1a.png

##### ①-終わり 一枚絵：照明が通路の入り口に集まる

貼るもの：①-始まりの絵（k1a）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached picture: the same arena, the same camera position and framing, the same crowd. Only changes: all the spotlights have swung to the far end of the runway and meet on the dark entrance tunnel, making a bright white circle of light there; the rest of the arena is a little darker, and the glow sticks in the crowd shine brighter. The camera has moved only a little closer.
```

1カット目の「終わり」。始まりとの差は照明だけ。ファイル名：Art/Source/movie/inoue_finals/k1b.png

##### ②-始まり 一枚絵：通路の奥の人影（逆光・遠い）

貼るもの：井上の「メガネなし（inoue_noglasses）」

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Inside the long entrance tunnel of a huge arena, seen from the stage end, at eye level, looking straight down the tunnel. Blinding white backlight floods in from the far end and light haze drifts in the beam; the tunnel walls and floor run straight back to the light. Far away, small in the middle of the picture, stands the young woman from the attached image as an almost black silhouette: her chin-length bob and slim shape are recognizable, one hand hanging at her side holding a pair of glasses. Her face cannot be seen. Dramatic and mysterious.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

2カット目の「始まり」。顔は見せない。ファイル名：Art/Source/movie/inoue_finals/k2a.png

##### ②-終わり 一枚絵：人影が近づく（逆光・腰から上）

貼るもの：②-始まりの絵（k2a）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached picture: the same tunnel, the same camera position, the same backlight and haze. Only change: the young woman has walked toward the camera and is now much closer, framed from the waist up in the middle of the picture, still an almost black silhouette against the light, with only a thin rim of light along her hair and shoulders. The glasses are still in her hanging hand. Her face still cannot be seen.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

2カット目の「終わり」。歩く動きは Hailuo に任せる。ファイル名：Art/Source/movie/inoue_finals/k2b.png

##### ③-始まり 一枚絵：メガネに手をかける（寄り）

貼るもの：井上の立ち絵（inoue_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A close-up, at her eye level, of the young woman from the attached image at the foot of the stage steps in a huge arena, framed from the chest up in the middle of the picture; spotlights behind her and the crowd a soft blur of pink light. She wears her black-rimmed glasses, eyes lowered, and has just put the fingers of her right hand on the frame of the glasses. Her mouth is closed. Calm and tense.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

3カット目の「始まり」。ファイル名：Art/Source/movie/inoue_finals/k3a.png

##### ③-終わり 一枚絵：メガネを外して顔を上げる（寄り）

貼るもの：③-始まりの絵（k3a）＋ 井上の「メガネなし（inoue_noglasses）」

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached first picture: same place, same framing, same lighting, same outfit and hair. Only change: she has taken off the black-rimmed glasses and lowered her right hand to her chest, holding them folded, and she has raised her eyes to look straight into the camera, calm and fierce. Her mouth is closed. A few strands of hair are lifted by the air from the stage fans.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

3カット目の「終わり」。ファイル名：Art/Source/movie/inoue_finals/k3b.png

##### ④-始まり 一枚絵：最後の一段（cg_inoue_finals のほんの少し前）

貼るもの：④-終わりの絵（cg_inoue_finals）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached picture: the same arena, the same camera position and framing, the same lights and crowd. Only change: she is one step lower on the stage stairs, so she is a little lower in the picture, her eyes lowered to the step, the folded glasses in her hand, in the middle of the last step up.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

4カット目の「始まり」。先に④-終わり（cg_inoue_finals）を作ってから、それを貼って作る。ファイル名：Art/Source/movie/inoue_finals/k4a.png

##### ④-終わり 一枚絵：決勝の相手は井上（にらみ合い）

```
上の「イベントCG」の cg_inoue_finals をそのまま使う（新しく作らない）。
```

4カット目の「終わり」。動画の最後のコマがこの一枚絵と同じなので、そのまま会話の「黙っててごめん。」に戻れる

##### ① 動画：アリーナ、照明が通路へ（約4秒）

貼るもの：最初のフレーム：①-始まり（k1a）・最後のフレーム：①-終わり（k1b）

```
[Push in] Very slow, smooth camera push forward over the crowd toward the stage. The colored spotlights sweep over the audience and then swing together to the dark entrance tunnel at the end of the runway. The crowd waves glow sticks and pink paper fans in rhythm, the haze drifts slowly in the light beams. Hand-drawn anime look, natural motion like a theatrical anime film at 24 frames per second. No people walk out, no text, no subtitles, no added characters, no morphing.
```

Hailuo の「最初と最後のフレーム」で作る（6秒で作って、いいところを4秒に切る）。音は付けない。ファイル名：Art/Source/movie/inoue_finals/v1.mp4

##### ② 動画：逆光の中を歩いてくる（約4秒）

貼るもの：最初のフレーム：②-始まり（k2a）・最後のフレーム：②-終わり（k2b）

```
[Static shot] The camera stays still. The silhouette walks slowly and calmly toward the camera out of the blinding backlight, with natural, unhurried steps and a slight sway of the shoulders; the glasses swing a little in her hanging hand. Her bob hair moves softly with each step, the haze swirls around her legs, the light flickers once. Her face stays dark the whole time. Hand-drawn anime look, natural motion at 24 frames per second. No text, no subtitles, no talking, no added characters, no morphing.
```

足がおかしくなったら、最後のフレームを腰から上にしてあるので「her legs stay hidden in the haze」と足す。ファイル名：Art/Source/movie/inoue_finals/v2.mp4

##### ③ 動画：メガネを外して、顔を上げる（約4秒）

貼るもの：最初のフレーム：③-始まり（k3a）・最後のフレーム：③-終わり（k3b）

```
[Static shot, slight push in] She takes one quiet breath, her shoulders rising a little. Then she slowly slides the black-rimmed glasses off with her right hand, folds them and lowers them to her chest, and lifts her eyes to look straight into the camera. She blinks once, naturally. Her hair sways gently in the air from the stage fans, the spotlights behind her shift slightly. Her mouth stays closed. Keep her face, hair and outfit exactly as in the frames. Subtle, realistic acting, hand-drawn anime look at 24 frames per second. No text, no subtitles, no added characters, no morphing.
```

いちばん大事なカット。指やメガネの形がくずれたら作り直す（何回か作っていちばんいいものを選ぶ）。ファイル名：Art/Source/movie/inoue_finals/v3.mp4

##### ④ 動画：最後の一段を上がって、にらみ合い（約4秒）

貼るもの：最初のフレーム：④-始まり（k4a）・最後のフレーム：④-終わり（cg_inoue_finals）

```
[Static shot] She takes the last step up onto the stage with a calm, steady stride, her body weight shifting naturally, then stops and raises her eyes to stare straight into the camera, calm and fierce. Her hair and skirt settle after the movement, a spotlight flares across the lens, the crowd's lights twinkle in the blurred background, and light glints on the glasses in her hand. Mouth closed. Hand-drawn anime look, natural motion at 24 frames per second. No text, no subtitles, no talking, no added characters, no morphing.
```

最後は一枚絵と同じコマで止まる。ここから会話の「黙っててごめん。」に続く。4本をつないだもの（音なし）：ファイル名 Art/Source/movie/inoue_finals/inoue_finals.mp4

#### 動画：るんの引退ライブ（4カット・約16秒。暗いところから始まって、歌い出したら、るんの色（ミント）の照明が点いて明るくなる）

##### ① 一枚絵：暗い客席、ペンライトを1本持って（引き）

貼るもの：背景のライブハウス（live_house）＋ 主人公（player_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep the same place as the attached background picture, but make it feel small and cozy: a tiny underground live house for about fifty people, the stage close to the audience floor. All the stage lights are off and the room is dark, only one soft white spotlight falls on the empty microphone stand in the center of the stage, with dust floating in the beam. The hero from the second attached image stands alone in the center of the floor, only a few steps from the stage, seen from behind and slightly to the side, holding one unlit penlight (glow stick) in his hand. Nobody is on the stage yet. Quiet and expectant, not scary: the room should feel like a beloved little venue, not an abandoned warehouse.
```

1カット目の元の絵。主人公は真ん中の前のほう。ペンライトはまだ点いていない。ファイル名：Art/Source/movie/run_live/k1.png

##### ②-1 一枚絵：マイクを握って、息を吸う（寄り・始まり）

貼るもの：るんの立ち絵（run_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A close-up from the front, slightly low, of the idol from the attached image on a small dark stage, under a single soft white spotlight from above, the background almost black with a little haze. Same long mint-green twin tails, star hair clips, idol stage costume, and the same tiny dot mole below the eye as in the picture. She grips the microphone on the stand with both hands, eyes closed, shoulders raised a little, as if taking a deep breath before singing. No idol smile, no wink: her mouth is closed. Nervous but determined.
```

2カット目の「始まりのコマ」。前に作ったものがよければ、そのまま使う。ファイル名：Art/Source/movie/run_live/k2a.png

##### ②-2 一枚絵：歌い出すと、照明が点く（寄り・終わり）

貼るもの：②-1 の絵 ＋ るんの立ち絵（run_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached first picture: same framing, same face, hair and costume. Changes: her shoulders have relaxed, her eyes are half open and soft, and her lips are parted as she sings. Behind her, the stage lights have come on in soft pastel mint green and pink, glowing through the haze, with small sparkles of light. Warm and beautiful.
```

2カット目の「終わりのコマ」。ここで、るんの色（ミント）の照明が点く。ファイル名：Art/Source/movie/run_live/k2b.png

##### ③ 一枚絵：観客ひとりのライブ（客席から）

```
上の「イベントCG」の cg_run_private_live をそのまま使う（新しく作らない）。
```

3カット目と4カット目の「始まりのコマ」。照明が点いて、主人公がペンライトを振っている絵

##### ④ 一枚絵：歌い終わって、こっちにだけ笑う（主人公の目線・終わり）

貼るもの：るんの立ち絵（run_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A small, cozy underground live house, seen from the audience floor only a few steps from the low stage. On the stage, the idol from the attached image, in her mint-green and white idol stage costume, has just finished the song: she has lowered the microphone, opened her eyes and looks straight at us with a small, shy, happy smile, slightly teary, bowing her head just a little. Soft pastel mint-green and pink stage lights glow through the haze behind her. At the bottom edge of the picture, our own hand holds a glowing mint-green penlight, lowered.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

4カット目の「終わり」。主人公の目線にした（2026-12-19）。③からはカットか短いフェードでつなぐ。ファイル名：Art/Source/movie/run_live/k4.png

##### ① 動画：暗い客席、ペンライトが点く（約4秒）

貼るもの：始まりのコマ：①（k1）

```
Slow camera move forward over the hero's shoulder toward the lit microphone stand on the small stage. Dust floats in the spotlight beam. Near the end, the hero switches on his penlight, and it starts to glow soft mint green in the dark. Nobody walks onto the stage. Keep the anime art style of the picture. No text, no subtitles, no talking, no added characters. About 4 seconds.
```

音は付けない（歌と音はゲームで入れる）。ファイル名：Art/Source/movie/run_live/v1.mp4

##### ② 動画：息を吸って、歌い出す（約4秒）

貼るもの：始まりのコマ：②-1（k2a）・終わりのコマ：②-2（k2b）

```
She takes one slow, deep breath with her eyes closed, holding the microphone with both hands; then her shoulders relax, she opens her eyes halfway and begins to sing softly. As she starts singing, pastel mint-green and pink stage lights fade on behind her and glow through the haze. Only small mouth movements, the twin tails sway a little. Keep her face, hair, mole and costume exactly as in the pictures. Smooth, slow, cinematic motion. No text, no subtitles, no added characters. About 4 seconds.
```

いちばん大事なカット。照明が点いて、画面が一気にあたたかくなる。ファイル名：Art/Source/movie/run_live/v2.mp4

##### ③ 動画：観客ひとりのライブ（約5秒）

貼るもの：始まりのコマ：③（cg_run_private_live）

```
The idol sings on the small stage, swaying gently to the music, her twin tails and skirt moving, the pastel mint-green and pink lights slowly sweeping and sparkling in the haze. In the foreground the hero slowly waves his glowing mint-green penlight from side to side to the rhythm. Very slow camera push in toward the stage. Warm and lively, not lonely. No text, no subtitles, no added characters. About 5 seconds.
```

いちばん長く見せるカット。ファイル名：Art/Source/movie/run_live/v3.mp4

##### ④ 動画：歌い終わって、笑う（約3秒）

貼るもの：始まりのコマ：③（cg_run_private_live）・終わりのコマ：④（k4）

```
The song ends. She slowly lowers the microphone, opens her eyes, looks at the hero and gives him a small, shy, happy smile and a little bow. The stage lights soften but stay on. The hero lowers his penlight. The last frame must be exactly the same as the end picture. No text, no subtitles, no talking. About 3 seconds.
```

ここから会話の「……どうだった？」に戻る。4本をつないだもの（音なし）：ファイル名 Art/Source/movie/run_live/run_live.mp4

#### 動画：河川敷でりぼんを見つける（4カット・約14秒）

##### ① 一枚絵：土手の階段を駆け上がる足（寄り）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Night, a concrete staircase going up a grassy river embankment in a Japanese city, lit by one street lamp. A low-angle close shot of the hero's lower legs only: black pants and white sneakers, one foot landing hard on a step in the middle of running up, the grass at the side bent by the wind. Nothing above his knees is visible. Blue night light and warm lamp light, urgent and breathless.
```

1カット目の元の絵。顔も体も見せない（足だけ）ので、くずれにくい。ファイル名：Art/Source/movie/ribbon_found/k1.png

##### ② 一枚絵：土手の上から、座っている姿を見つける（肩ごし）

貼るもの：背景の夜の河川敷（riverbank_night）＋ りぼんの立ち絵（ribbon_surprised）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep the same place and the same night sky as the attached background picture: the same river, bridge and city lights. The camera is high, at the very top of the river embankment, looking down the long, steep grassy slope toward the river, so the slope clearly goes down and away from us. In the near foreground on one side of the picture are the back of the hero's head (jet-black hair) and his shoulder. Far down the slope, near the bottom by the riverside path and under a street lamp, the young woman from the second attached image sits alone on the slope with her back to us, facing the river: her knees are pulled up and point down the slope toward the water, and her arms hug her knees. She is small in the picture. Her snow-white hair and the small, muted violet ribbon bow in it catch the lamp light. Lonely and quiet.
```

2カット目の元の絵。りぼんは小さく、後ろ姿。ファイル名：Art/Source/movie/ribbon_found/k2.png

##### ③ 一枚絵：草の上の、湿布をした手首（大写し）

貼るもの：りぼんの立ち絵（ribbon_surprised）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A close-up at night of the right hand of the young woman from the attached image resting on the grass beside her as she sits on a river embankment. A white medical compress patch is taped on her wrist. The long sleeve of her pastel sky-blue hoodie is pushed back a little from the wrist. Only her hand, wrist and the grass are in the picture: no legs, no knees, no face. The river and the city lights are a soft blur behind.
```

3カット目の元の絵。足はくずれやすいので写さない。ファイル名：Art/Source/movie/ribbon_found/k3.png

##### ④-1 一枚絵：川を見ている（後ろ斜め・始まり）

貼るもの：りぼんの立ち絵（ribbon_surprised）＋ 背景の夜の河川敷（riverbank_night）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Night on a grassy river embankment, the river and the city lights across it glowing in the background, one street lamp above. A close shot from behind and slightly to the side of the young woman from the attached image, framed from the chest up (a bust shot): the bottom edge of the picture cuts across her upper back and shoulders. She sits on the slope facing the river, her legs stretched out down the slope far below the frame; she is not hugging her knees, and no legs, knees, thighs or skirt appear anywhere in the picture. Her hands are not in the picture either. She looks down at the water. The camera is a little higher up the slope behind her, looking slightly down. Her white headphones with cyan accents hang around her neck (exactly one pair). The small, muted violet ribbon bow is clearly visible in her snow-white hair, on the side of her head facing the camera, moving in the wind. No name tag on her hoodie. Her face is only seen a little from the side, sad and tired.
```

4カット目の「始まりのコマ」。ひざを抱えると足がくずれたので（2026-12-19）、胸から上だけにして足と手を画面に入れない。ファイル名：Art/Source/movie/ribbon_found/k4a.png

##### ④-2 一枚絵：足音に気づいて振り返る（終わり）

貼るもの：④-1 の絵 ＋ りぼんの立ち絵（ribbon_surprised）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached first picture: same place, same framing, same lighting, same outfit and hair, framed from the chest up with no legs, knees or hands in the picture. Only change: she has turned her head and shoulders to look back over her shoulder straight at the viewer, cyan eyes wide open in surprise, lips slightly parted. A few strands of hair are blown across her cheek. The small, muted violet ribbon bow stays clearly visible in her hair.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

4カット目の「終わりのコマ」。④-1 と同じチャットで続けて頼む。ファイル名：Art/Source/movie/ribbon_found/k4b.png

##### ① 動画：駆け上がる足（約3秒）

貼るもの：始まりのコマ：①（k1）

```
Fast, handheld-feeling camera that follows low behind the running feet as they run up three or four concrete steps of the embankment. The grass at the side sways, the street lamp light flickers past. Only the legs and sneakers are visible the whole time. Keep the anime art style of the picture. No text, no subtitles, no added characters. About 3 seconds.
```

足音と荒い息は、ゲームで音を入れる。ファイル名：Art/Source/movie/ribbon_found/v1.mp4

##### ② 動画：立ち止まって、見つける（約4秒）

貼るもの：始まりのコマ：②（k2）

```
The hero has just stopped at the top of the embankment, his shoulders rising and falling as he catches his breath. Then the camera slowly pushes in past his shoulder toward the small sitting figure far down by the river. The grass moves in the night wind, the city lights twinkle and reflect on the water. She does not move. No text, no subtitles, no talking, no added characters. About 4 seconds.
```

ファイル名：Art/Source/movie/ribbon_found/v2.mp4

##### ③ 動画：湿布の手首（約3秒）

貼るもの：始まりのコマ：③（k3）

```
Her fingers tap a quick little rhythm on the grass, as if playing a rhythm game, then stop, and the hand slowly closes into a loose fist. The grass and the blurred city lights move slightly. Keep the hand and the compress patch exactly as in the picture, five fingers. No text, no subtitles, no added characters. About 3 seconds.
```

指がくずれやすいので、何回か作っていちばんいいものを選ぶ。ファイル名：Art/Source/movie/ribbon_found/v3.mp4

##### ④ 動画：振り返る（約4秒）

貼るもの：始まりのコマ：④-1（k4a）・終わりのコマ：④-2（k4b）

```
She sits still looking at the river for a moment, the wind moving her hair ribbon. Then, as if she hears footsteps behind her, she slowly turns her head and shoulders to look back over her shoulder straight at the camera, eyes widening in surprise. Her mouth stays almost closed: she does not speak. Keep her face, hair and outfit exactly as in the pictures. The last frame must be exactly the same as the end picture. No text, no subtitles, no added characters. About 4 seconds.
```

振り返った顔で止まり、会話の「なんで、ここ。」（dlg_ribbon_found の r2）に続く。4本をつないだもの（音なし）：ファイル名 Art/Source/movie/ribbon_found/ribbon_found.mp4

#### 動画：なーちゃんの病室の前（3カット・約14秒。倒れる場面は入れない）

##### ① 一枚絵：病室の前の廊下（ドア）

貼るもの：背景の病室（hospital_room）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep the same hospital as the attached picture: the same bright, clean, modern style and colors. A quiet corridor outside a private room on a bright summer afternoon. A light-colored sliding door, closed, with a small blank white name plate beside it (no letters or numbers on it). Sunlight comes in from a big window at the end of the corridor and makes long stripes of light on the shiny floor. A handrail along the wall. No people. Calm, but too quiet.
```

1カット目の元の絵。病室の絵を貼ると、同じ病院らしくなる。名札は文字なし（文字はくずれるので）。ファイル名：Art/Source/movie/nana_hospital/k1.png

##### ②-1 一枚絵：ノックしかけた手が止まる（寄り・始まり）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A close-up from the side of the hero's right hand raised to knock on the light-colored sliding door of a hospital room, knuckles stopped just before touching it. His bare forearm and the edge of his short dark navy sleeve are visible (no watch on this wrist). Soft afternoon light from the side. Only his hand and forearm are in the picture, no face.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

2カット目の「始まりのコマ」。手だけ。ファイル名：Art/Source/movie/nana_hospital/k2a.png

##### ②-2 一枚絵：指がゆっくり下がる（寄り・終わり）

貼るもの：②-1 の絵

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached first picture: same door, same framing, same light, same arm and sleeve. Only change: his hand has dropped lower, near the bottom of the picture, the fingers loosened and slightly open, no longer about to knock.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

2カット目の「終わりのコマ」。②-1 と同じチャットで続けて頼む。ファイル名：Art/Source/movie/nana_hospital/k2b.png

##### ③ 一枚絵：ドアの前から動けない（引き）

貼るもの：①の絵（k1）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep the same corridor as the attached picture. A wider shot from a little down the corridor: the hero stands still in front of the closed sliding door, seen from the side, head bowed, his eyes hidden by his bangs, one hand hanging at his side. He stands in the shadow between the stripes of sunlight. The corridor is empty and very quiet.
```

3カット目の元の絵。ファイル名：Art/Source/movie/nana_hospital/k3.png

##### ① 動画：病室の前（約4秒）

貼るもの：始まりのコマ：①（k1）

```
Slow, smooth camera move forward along the corridor toward the closed door and its blank name plate, tilting up slightly to the plate. Dust floats in the sunlight, the light on the floor shifts a little as a cloud passes outside. Nobody appears. Keep the anime art style of the picture. No text, no subtitles, no people, no added characters. About 4 seconds.
```

ファイル名：Art/Source/movie/nana_hospital/v1.mp4

##### ② 動画：手が止まって、下がる（約5秒）

貼るもの：始まりのコマ：②-1（k2a）・終わりのコマ：②-2（k2b）

```
The raised hand stays frozen just before the door for a moment, trembling very slightly. Then the fingers slowly loosen and the hand slowly lowers down and away from the door. Nothing else moves. Keep the hand, five fingers and the sleeve exactly as in the pictures. Slow and heavy. No text, no subtitles, no added characters. About 5 seconds.
```

いちばん大事なカット。医師の声（h7「半年。次の夏までは、難しいでしょう」）はこのカットにかぶせて、ゲームで出す。指がくずれたら作り直す。ファイル名：Art/Source/movie/nana_hospital/v2.mp4

##### ③ 動画：動けない（約5秒）

貼るもの：始まりのコマ：③（k3）

```
Almost a still shot. The hero stands frozen in front of the door, head bowed. Only small movements: his hand at his side slowly closes into a fist, a cloud shadow slowly passes over the stripes of sunlight on the floor, a curtain at the far window moves slightly. The door stays closed. No text, no subtitles, no talking, no added characters. About 5 seconds.
```

ここで会話に戻り、（半年？）→ 医師が出てくる（dlg_nana_hospital の h8〜）。3本をつないだもの（音なし）：ファイル名 Art/Source/movie/nana_hospital/nana_hospital.mp4

#### 動画：屋敷の門の前のすず（めあ。3カット・約12秒。最後は cg_mea_rescue で止まる）

##### ① 一枚絵：玄関でご主人様がすずに夢中（引き）

貼るもの：背景の屋敷の門（mansion）＋ ご主人様（master_smile）＋ すず（suzu_normal）＋ 主人公（player_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep the same place as the attached background picture: the gate and front garden of a grand Western-style mansion on a hill at night, moonlight and warm light from the windows. By the open front door, the aristocratic young man from the second attached image kneels on the stone path hugging the scruffy gray miniature schnauzer from the third attached image in pure bliss, eyes closed, rubbing his cheek against its face; the dog looks deadpan. In the dark foreground, the hero from the fourth attached image crouches behind a trimmed hedge, seen from behind, about to slip away toward the side of the house. A little funny and tense.
```

1カット目の元の絵。ファイル名：Art/Source/movie/mea_rescue/k1.png

##### ② 一枚絵：塀を越える手（寄り）

貼るもの：主人公（player_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Night, a close shot from below of the hero's hands and forearms gripping the top of a tall stone wall covered with ivy, one sneaker pushing against the wall, as he pulls himself up. Only his arms, shoulders and the back of his head (jet-black hair) are visible; his face is not. Above the wall, out of focus, a lit second-floor window of a mansion glows warm. Moonlight, blue night tones. Urgent and breathless.
```

2カット目の元の絵。顔は見せない。ファイル名：Art/Source/movie/mea_rescue/k2.png

##### ③ 一枚絵：明かりのついた窓（始まり）

貼るもの：④の絵（cg_mea_rescue）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached picture: same place, same framing, same lighting, same people far below by the door. Only changes: the second-floor window is still closed, with a pale curtain glowing warm and the soft shadow of a young woman with twin tails behind it; nobody leans out. The hero has just reached the window and lifts one hand to knock on the glass.
```

3カット目の「始まりのコマ」。先に④（cg_mea_rescue）を作ってから、それを貼って作る。ファイル名：Art/Source/movie/mea_rescue/k3.png

##### ④ 一枚絵：屋敷の窓から連れ出す（終わり）

```
上の「イベントCG」の cg_mea_rescue をそのまま使う（新しく作らない）。
```

3カット目の「終わりのコマ」。ここから会話の「お兄さん!?　なんで。」に戻る

##### ① 動画：すずに夢中のご主人様（約4秒）

貼るもの：始まりのコマ：①（k1）

```
The aristocratic man keeps hugging and petting the dog, rubbing his cheek against its face in bliss; the dog puffs out its cheeks once with a deadpan look. In the foreground, the hero quietly rises from behind the hedge and slips out of the picture to the side. Slow camera drift. Keep the anime art style of the picture. No text, no subtitles, no talking, no added characters. About 4 seconds.
```

音は付けない（すずの「ぶふっ」はゲームで入れる）。ファイル名：Art/Source/movie/mea_rescue/v1.mp4

##### ② 動画：塀を越える（約3秒）

貼るもの：始まりのコマ：②（k2）

```
Handheld-feeling camera from below as the hero pulls himself up over the stone wall, his sneaker scraping the ivy, a few leaves falling. The lit window above stays out of focus. His face is never shown. No text, no subtitles, no added characters. About 3 seconds.
```

手と足がくずれやすいので、何回か作っていちばんいいものを選ぶ。ファイル名：Art/Source/movie/mea_rescue/v2.mp4

##### ③ 動画：窓が開いて、手をつかむ（約5秒）

貼るもの：始まりのコマ：③（k3）・終わりのコマ：④（cg_mea_rescue）

```
The hero knocks lightly on the glass. The curtain is pulled aside, the window opens, and the young woman in the maid outfit leans out, eyes wide and teary, and grabs his outstretched hand. Far below, the man by the door keeps hugging the dog and notices nothing. Keep her face, hair and outfit exactly as in the pictures. Smooth, cinematic motion. The last frame must be exactly the same as the end picture. No text, no subtitles, no talking. About 5 seconds.
```

いちばん大事なカット。「始まりと終わりのコマ」が使えるAIで作る。3本をつないだもの（音なし）：ファイル名 Art/Source/movie/mea_rescue/mea_rescue.mp4

#### 動画：光の中から降りてきたもの（宇宙人。4カット・約16秒。最後は cg_alien で止まる）

##### ①-始まり 一枚絵：勝負のあとの峠（引き・静か）

貼るもの：小山（koyama_sad）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

The summit of a mountain pass at night, a clear sky full of stars, the city lights far below. The hero stands in the middle of the small clearing, seen from behind, catching his breath after a hard match, fists still clenched. A few steps in front of him, the young company president from the attached image sits collapsed on the grass, dazed, as if just waking up. Quiet and still: the fight is over.

Camera: at eye level from behind the hero, wide shot; the summit clearing is level; the president small in front of him.
```

1カット目の「始まり」。連れてきた人は出さない（だれを連れてくるかで変わるので）。ファイル名：Art/Source/movie/alien_invasion/k1a.png

##### ①-終わり 一枚絵：空が光りはじめる

貼るもの：①-始まりの絵（k1a）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached picture: same place, same camera, same people and poses. Only change: high in the sky above the summit, the stars are fading behind a wide ring of strange, pale blue light that has appeared in the thin clouds, and the whole scene is lit faintly blue from above. The hero has raised his head to look up.
```

1カット目の「終わり」。ファイル名：Art/Source/movie/alien_invasion/k1b.png

##### ②-始まり 一枚絵：光の柱が落ちてくる（見上げ）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A low angle looking straight up from the summit of a mountain pass at night. A huge column of blue light pierces down through a ring in the clouds onto the summit, the grass at the bottom of the picture blown flat outward, dust and light particles swirling. Nothing is inside the light yet. Awe and dread.
```

2カット目の「始まり」。人物なし。ファイル名：Art/Source/movie/alien_invasion/k2a.png

##### ②-終わり 一枚絵：光の中に影

貼るもの：②-始まりの絵（k2a）＋ 宇宙人の立ち絵（alien_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached picture: same camera, same column of light, same clouds and grass. Only change: high inside the column of light, a dark silhouette has appeared, slowly coming down: the alien from the second attached image, its three arms joined into a ring above it, still small and hard to make out.
```

2カット目の「終わり」。宇宙人はまだ小さい影。ファイル名：Art/Source/movie/alien_invasion/k2b.png

##### ③-始まり 一枚絵：ジャケッチのロボの顔のカバー（寄り）

貼るもの：主人公（player_normal）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

A close-up at night of the hero's clenched left fist and wrist, blue light falling on it from above. On his chunky square deep-teal smartwatch is a small homemade cover shaped like a cute robot face with three round eyes in a row (the middle one a tiny camera lens); the eyes are dark. Only his hand, wrist and forearm are in the picture, and the edge of his short dark navy sleeve.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

3カット目の「始まり」。エドガーの「ロボの顔のカバー」。ファイル名：Art/Source/movie/alien_invasion/k3a.png

##### ③-終わり 一枚絵：ロボの目が光る

貼るもの：③-始まりの絵（k3a）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached picture: same framing, same hand, same light. Only change: the three round eyes of the little robot-face cover now shine with a soft, warm light, pushing back the cold blue light around the wrist.

Point of view: first-person, through the hero's own eyes. "We" and "us" mean the hero. Do not draw the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the picture. The other person looks at or acts toward the viewer.
```

3カット目の「終わり」。ファイル名：Art/Source/movie/alien_invasion/k3b.png

##### ④-始まり 一枚絵：降りてくる途中（cg_alien の少し前）

貼るもの：④-終わりの絵（cg_alien）

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Keep everything the same as the attached picture: same place, same camera, same people and light. Only change: the alien is still higher up inside the column of light, a little smaller in the picture, coming down.
```

4カット目の「始まり」。先に④-終わり（cg_alien）を作ってから、それを貼って作る。ファイル名：Art/Source/movie/alien_invasion/k4a.png

##### ④-終わり 一枚絵：光の中から降りてきたもの

```
上の cg_alien をそのまま使う（新しく作らない）。
```

4カット目の「終わり」。ここから会話の「なんだ、あれ。腕が3本、輪になってる。」に戻る

#### ストア用（あとで）

##### 横長のバナー

貼るもの：ヒロイン全員の立ち絵 ＋ ロゴ

```
Wide store banner, about twice as wide as it is tall: bright summer key art with the characters from the attached images gathered around the logo "ジャンブレ！", a summer sky and a big Japanese city behind them. Energetic and readable even at a small size.
```

正式なサイズは、出すときに Steam の最新の指定に合わせる。

##### 縦長のポスター

貼るもの：ヒロイン全員の立ち絵 ＋ ロゴ

```
Vertical poster, 2:3: the characters from the attached images stacked in a dynamic composition with the logo "ジャンブレ！" at the top, a summer sunset sky behind them.
```

##### 文字なしの横長背景

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. Body shape: keep each character's figure and proportions exactly as in the attached character images, including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image.

Wide panoramic background with no text and no characters: a busy district of a big Japanese city on a summer evening, elevated train tracks, a station plaza with a small stage, and the neon glow of an Akihabara-like electric town.
```

#### アーツの絵（グー）：GPTで1技ごとに新しいチャット・基準の絵を貼る・明るい背景・画角は全部ちがう

##### ラピッドブロウ（グー・メイン・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：正面のアップ。拳がこちらへ飛んでくる（魚眼っぽく拳が大きい）。この画角を必ず守る
体の動き：半身に構えて、前の手で軽く素早く突く。体はほとんど動かない。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：拳が速すぎて、赤い残像の拳が何十本も扇のように重なって見えるジャブ。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ラピッドブロウ（グーのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：正面のアップ。拳がこちらへ飛んでくる（魚眼っぽく拳が大きい）。ファイル名：UI/Arts/art_rapid_blow.png

##### ツインクロー（グー・メイン・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真横（横顔）。2つの拳が横一列。この画角を必ず守る
体の動き：左右の拳を交互に打ち出すワン・ツー。後ろの拳が前に出た瞬間。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：ワン・ツーの2発が当たった空間に、赤く光る虎の爪あとが2本、X字に刻まれる。背後に赤い虎の顔の幻。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ツインクロー（グーのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真横（横顔）。2つの拳が横一列。ファイル名：UI/Arts/art_twin_blow.png

##### サンライズナックル（グー・メイン・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真下からのあおり。突き上げた拳の後ろに太陽。この画角を必ず守る
体の動き：片方の拳を真上に突き上げ、もう片方は腰で握る。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：握った拳に朝日が宿り、オレンジの光の柱が拳から空へ昇る。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：サンライズナックル（グーのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真下からのあおり。突き上げた拳の後ろに太陽。ファイル名：UI/Arts/art_sunrise_knuckle.png

##### フロストジャブ（グー・メイン・水色）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：相手の肩ごし（相手の背中が手前に大きく）。主人公はこちら向き。この画角を必ず守る
体の動き：前に踏み込み、相手のガードした腕に拳を当てる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：当たったところから相手の腕に氷が走り、白い冷気が噴き出す。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：フロストジャブ（グーのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は水色（白っぽくならない、はっきりした明るい水色）。背景は暗くしないで、明るい水色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋水色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：相手の肩ごし（相手の背中が手前に大きく）。主人公はこちら向き。ファイル名：UI/Arts/art_frost_jab.png

##### ドラゴンナックル（グー・サブ・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：斜め前からの全身の引き。竜が絵の半分。この画角を必ず守る
体の動き：全身をひねった大振りのストレート。後ろ足で地面を蹴り、体ごと前へ。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：拳の後ろから巨大な赤い竜が現れ、竜の頭と拳が一体になって突き進む。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ドラゴンナックル（グーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：斜め前からの全身の引き。竜が絵の半分。ファイル名：UI/Arts/art_buster_knuckle.png

##### ボルケーノナックル（グー・サブ・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真上から見下ろし。足元に放射状のひび。この画角を必ず守る
体の動き：まだ殴らない。拳を胸の前で握りしめて力を溜め、歯を食いしばる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：足もとの地面が火山のように噴火し、拳から腕までマグマのように赤く割れて燃える（自分の腕も焦げる）。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ボルケーノナックル（グーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真上から見下ろし。足元に放射状のひび。ファイル名：UI/Arts/art_blaze_knuckle.png

##### リベンジファング（グー・サブ・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：地面すれすれの低い位置から見上げる。この画角を必ず守る
体の動き：片膝をついた低い体勢から、起き上がりざまに突き上げるアッパー。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：傷ついた赤い狼の幻が吠えながら、主人公と一緒に下から跳ね上がる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：リベンジファング（グーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：地面すれすれの低い位置から見上げる。ファイル名：UI/Arts/art_revenge_blow.png

##### ストーンガード（グー・サブ・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：正面のアップ。交差した岩の腕。この画角を必ず守る
体の動き：両腕を顔の前で交差して守り、足を踏ん張る。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：地面から岩がせり上がって腕を覆い、オレンジに光るひびの入った岩の籠手になる。相手の拳を受け止める。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ストーンガード（グーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：正面のアップ。交差した岩の腕。ファイル名：UI/Arts/art_iron_guard.png

##### バーニングソウル（グー・サブ・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真正面の全身。少しあおり、左右対称。この画角を必ず守る
体の動き：両拳を腰で握り、胸を張って天に向かって吠える。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：全身から金色の闘気が噴き上がり、背後で金色の獅子の顔の形になって吠える。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：バーニングソウル（グーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真正面の全身。少しあおり、左右対称。ファイル名：UI/Arts/art_burning_soul.png

##### グラビティブロウ（グー・サブ・紫）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：右肩の後ろ上から（俯瞰の肩ごし）。この画角を必ず守る
体の動き：相手の胸の手前で拳をぴたりと止める（寸止め）。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：拳の先に黒紫の重力の球。相手のオーラが吸い込まれていく。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：グラビティブロウ（グーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は紫。背景は暗くしないで、明るい紫のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋紫のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：右肩の後ろ上から（俯瞰の肩ごし）。ファイル名：UI/Arts/art_gravity_blow.png

##### フォレストブロウ（グー・サブ・緑）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：斜め前の上半身。画面を20度かたむける。この画角を必ず守る
体の動き：片膝をつき、拳を地面に当てる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：地面に当てた拳から大樹の根と若葉が伸び広がり、自分の体を包んで傷を緑に光らせてふさぐ。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：フォレストブロウ（グーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はエメラルドグリーン。背景は暗くしないで、明るいエメラルドグリーンのなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋エメラルドグリーンのふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：斜め前の上半身。画面を20度かたむける。ファイル名：UI/Arts/art_forest_blow.png

##### ファイナルインパクト（グー・スペシャル・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：はるか上から見下ろし。主人公が下へ急降下。この画角を必ず守る
体の動き：空から頭を下にして急降下し、両拳をそろえて叩き込む。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：真紅の隕石のように燃えながら空から落ち、拳で地面を砕く。地面が大きく割れて岩が舞い上がる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ファイナルインパクト（グーのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：はるか上から見下ろし。主人公が下へ急降下。ファイル名：UI/Arts/art_final_impact.png

##### グレイシャルインパクト（グー・スペシャル・水色）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：低い真横からの全身の引き。氷の柱が並ぶ。この画角を必ず守る
体の動き：片膝立ちで、拳を地面に振り下ろした直後。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：地面を殴ると、あたり一面から巨大な氷山が突き出し、相手を氷漬けにする。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：グレイシャルインパクト（グーのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は水色（白っぽくならない、はっきりした明るい水色）。背景は暗くしないで、明るい水色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋水色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：低い真横からの全身の引き。氷の柱が並ぶ。ファイル名：UI/Arts/art_glacial_impact.png

##### オーバードライブ（グー・スペシャル・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真正面の超あおり（ヒーローの構図）。この画角を必ず守る
体の動き：両腕を左右に広げ、胸を反らして空を仰ぐ。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：全身が黄金に輝き、背中から金色の不死鳥の翼が大きく広がる。髪も服も光の風で逆立つ。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：オーバードライブ（グーのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真正面の超あおり（ヒーローの構図）。ファイル名：UI/Arts/art_overdrive.png

##### イクリプスブロウ（グー・スペシャル・紫）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：主人公の後ろ姿。相手はこちら向き。後ろに黒い日食の輪。この画角を必ず守る
体の動き：相手の腹に拳をめり込ませたまま動きを止める。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：黒い太陽（日食）を背に、殴った相手の力が紫の光になって主人公へ流れ込む。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：イクリプスブロウ（グーのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：ぎゅっと握った拳。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は紫。背景は暗くしないで、明るい紫のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋紫のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：主人公の後ろ姿。相手はこちら向き。後ろに黒い日食の輪。ファイル名：UI/Arts/art_eclipse_blow.png

#### アーツの絵（チョキ）：GPTで1技ごとに新しいチャット・基準の絵を貼る・明るい背景・画角は全部ちがう

##### エッジスラッシュ（チョキ・メイン・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真横の引き。駆け抜けた刃の軌跡が横一直線。この画角を必ず守る
体の動き：相手の横を駆け抜けたあと。振り抜いた腕を後ろへ伸ばしている。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：2本の指から赤い光の刃が伸び、一閃。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：エッジスラッシュ（チョキのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真横の引き。駆け抜けた刃の軌跡が横一直線。ファイル名：UI/Arts/art_edge_slash.png

##### ファルコンエッジ（チョキ・メイン・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：右斜め下からのあおり。対角線の構図。この画角を必ず守る
体の動き：跳び上がり、空中から斜め下へ二本指を振り下ろす。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：雷のようにジグザグに折れる赤い斬撃が、赤い隼の形になって急降下する。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ファルコンエッジ（チョキのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：右斜め下からのあおり。対角線の構図。ファイル名：UI/Arts/art_zigzag_edge.png

##### ニードルショット（チョキ・メイン・水色）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：相手の目線（主観）。針がこちらへ飛んでくる。この画角を必ず守る
体の動き：二本指をピストルのようにこちらへ向けて撃つ。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：指先から細い氷の針を何本も飛ばす。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ニードルショット（チョキのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は水色（白っぽくならない、はっきりした明るい水色）。背景は暗くしないで、明るい水色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋水色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：相手の目線（主観）。針がこちらへ飛んでくる。ファイル名：UI/Arts/art_needle_shot.png

##### スピリットカット（チョキ・メイン・紫）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：斜め上前からの俯瞰（60度）。この画角を必ず守る
体の動き：相手の横をすり抜けながら、振り返らずに背中ごしに切る。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：相手の体ではなく、相手のまわりの紫のオーラだけを切る半透明の刃。切れたオーラが鬼火のように散る。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：スピリットカット（チョキのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は紫。背景は暗くしないで、明るい紫のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋紫のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：斜め上前からの俯瞰（60度）。ファイル名：UI/Arts/art_spirit_cut.png

##### スパイダースレッド（チョキ・サブ・紫）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：引きの全身。糸がクモの巣のように広がる。この画角を必ず守る
体の動き：両手の指を広げて糸を操る（操り人形師のように）。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：背後に紫に光る大蜘蛛の幻。蜘蛛の糸で相手の腕を空中に縫いとめる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：スパイダースレッド（チョキのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は紫。背景は暗くしないで、明るい紫のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋紫のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：引きの全身。糸がクモの巣のように広がる。ファイル名：UI/Arts/art_bind_thread.png

##### マンティスクロス（チョキ・サブ・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真正面。X の刃とカマキリの鎌がこちらへ。この画角を必ず守る
体の動き：両腕を体の前で交差させて、X 字に振り抜く。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：背後に巨大な赤いカマキリの幻が現れ、両方の鎌といっしょに X 字に斬る。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：マンティスクロス（チョキのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真正面。X の刃とカマキリの鎌がこちらへ。ファイル名：UI/Arts/art_cross_cutter.png

##### フロストバイト（チョキ・サブ・水色）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：主人公の斜め後ろ。振り抜いたあと。相手は凍っていく。この画角を必ず守る
体の動き：振り抜いたあと、相手に背を向けて歩き去る。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：斬った跡から氷の結晶が広がり、じわじわと凍えさせる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：フロストバイト（チョキのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は水色（白っぽくならない、はっきりした明るい水色）。背景は暗くしないで、明るい水色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋水色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：主人公の斜め後ろ。振り抜いたあと。相手は凍っていく。ファイル名：UI/Arts/art_frostbite.png

##### ミストシザー（チョキ・サブ・水色）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：横から。霧の中に幻の主人公が何人も。この画角を必ず守る
体の動き：霧の中で身を低くし、二本指を顔の前に構える。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：霧の中から、幻の刃が何本も現れて相手を惑わせる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ミストシザー（チョキのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は水色（白っぽくならない、はっきりした明るい水色）。背景は暗くしないで、明るい水色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋水色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：横から。霧の中に幻の主人公が何人も。ファイル名：UI/Arts/art_mist_scissor.png

##### クイックシザー（チョキ・サブ・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：二本指の手を手前に大きくピント、残像が後ろへカーブ。この画角を必ず守る
体の動き：前傾で地面を蹴り、低く駆け抜ける。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：オレンジに光るチーターと並んで走り、残像を残して一瞬で相手の背後に回る。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：クイックシザー（チョキのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：二本指の手を手前に大きくピント、残像が後ろへカーブ。ファイル名：UI/Arts/art_quick_scissor.png

##### シャドウステッチ（チョキ・サブ・紫）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：床に寝かせたカメラ。相手の影がこちらへ伸びる。この画角を必ず守る
体の動き：しゃがみ込み、二本指を地面（相手の影）に突き立てる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：相手の影に刃を突き立て、影ごと地面に縫いとめる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：シャドウステッチ（チョキのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は紫。背景は暗くしないで、明るい紫のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋紫のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：床に寝かせたカメラ。相手の影がこちらへ伸びる。ファイル名：UI/Arts/art_shadow_stitch.png

##### リーフカッター（チョキ・サブ・緑）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：少し上からの引き。葉の竜巻の中心に主人公。この画角を必ず守る
体の動き：その場でくるりと回り、腕を振って葉を舞わせる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：舞い散る木の葉が刃になり、残った葉が自分を包んで癒す。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：リーフカッター（チョキのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はエメラルドグリーン。背景は暗くしないで、明るいエメラルドグリーンのなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋エメラルドグリーンのふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：少し上からの引き。葉の竜巻の中心に主人公。ファイル名：UI/Arts/art_leaf_cutter.png

##### ギロチンエッジ（チョキ・スペシャル・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真下から見上げる超あおり。頭上に巨大な赤い刃。この画角を必ず守る
体の動き：二本指を天に高く掲げ、まっすぐ振り下ろす合図。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：空に巨大な赤い刃が現れ、まっすぐ振り下ろされる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ギロチンエッジ（チョキのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真下から見上げる超あおり。頭上に巨大な赤い刃。ファイル名：UI/Arts/art_guillotine_edge.png

##### サウザンドニードル（チョキ・スペシャル・水色）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：針の上から相手を見下ろす高い俯瞰。この画角を必ず守る
体の動き：片手を高く上げて指を鳴らすように合図する。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：空一面に浮かんだ氷の針が、雨のように降りそそぐ。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：サウザンドニードル（チョキのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は水色（白っぽくならない、はっきりした明るい水色）。背景は暗くしないで、明るい水色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋水色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：針の上から相手を見下ろす高い俯瞰。ファイル名：UI/Arts/art_thousand_needle.png

##### シャドウサーペント（チョキ・スペシャル・紫）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：相手が手前でこちら向き、主人公は相手の後ろ。この画角を必ず守る
体の動き：相手の後ろで、二本指を胸の前に立てて念じる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：相手の足もとの影から、紫の大蛇が何匹も伸びて相手に巻きつく。相手のオーラが大蛇に吸われていく。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：シャドウサーペント（チョキのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は紫。背景は暗くしないで、明るい紫のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋紫のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：相手が手前でこちら向き、主人公は相手の後ろ。ファイル名：UI/Arts/art_shadow_bind.png

##### タイムスライサー（チョキ・スペシャル・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：大きな時計の文字盤ごし。斜めに切り裂く。この画角を必ず守る
体の動き：体をひねって、斜め上から斜め下へ大きく切り裂く。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：時計の文字盤ごと時間を切り裂く。金色の歯車が飛び散る。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：タイムスライサー（チョキのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：大きな時計の文字盤ごし。斜めに切り裂く。ファイル名：UI/Arts/art_time_slicer.png

#### アーツの絵（パー）：GPTで1技ごとに新しいチャット・基準の絵を貼る・明るい背景・画角は全部ちがう

##### パームショット（パー・メイン・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：掌が手前いっぱいの極端なアップ。この画角を必ず守る
体の動き：腰を落とし、片手の掌底をまっすぐ前へ突き出す。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：掌から赤い衝撃波の輪が何重にも広がって、相手を弾く。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：パームショット（パーのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：掌が手前いっぱいの極端なアップ。ファイル名：UI/Arts/art_palm_shot.png

##### シールドパーム（パー・メイン・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：相手の拳の側から。相手の拳が手前。この画角を必ず守る
体の動き：片手の掌を前にかざし、もう片手で手首を支える。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：掌の前に、オレンジに光る亀の甲羅のような六角形の盾が組み上がる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：シールドパーム（パーのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：相手の拳の側から。相手の拳が手前。ファイル名：UI/Arts/art_shield_palm.png

##### プッシュウェーブ（パー・メイン・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真横の横長の引き。波が右へ押し出す。この画角を必ず守る
体の動き：両手を前に突き出し、足を大きく開いて踏ん張る。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：押し出した両手から、オレンジの大波が相手の攻撃ごと押し返す。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：プッシュウェーブ（パーのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真横の横長の引き。波が右へ押し出す。ファイル名：UI/Arts/art_push_wave.png

##### ブリーズパーム（パー・メイン・緑）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：主人公の後ろ上から（背中ごしの俯瞰）。この画角を必ず守る
体の動き：片手を前へ差し出し、もう片手を胸に当てる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：掌からやさしい緑の風が吹き、風に乗った緑の小鳥の群れが自分を包む。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ブリーズパーム（パーのメインアーツ。基本の技。すばやく鋭い一瞬）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はエメラルドグリーン。背景は暗くしないで、明るいエメラルドグリーンのなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋エメラルドグリーンのふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：主人公の後ろ上から（背中ごしの俯瞰）。ファイル名：UI/Arts/art_breeze_palm.png

##### オーラパーム（パー・サブ・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：下から。両手の平が手前に大きく。この画角を必ず守る
体の動き：両手を大きく広げ、熊のように上から覆いかぶさる構え。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：背後に金色の大きな熊の幻が立ち上がる。両手に金色のオーラが燃え、構えるだけで空気が震える。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：オーラパーム（パーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：下から。両手の平が手前に大きく。ファイル名：UI/Arts/art_aura_palm.png

##### ドレインハンド（パー・サブ・紫）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：二人の横顔のアップ（主人公の目は前髪で隠す）。この画角を必ず守る
体の動き：片手を相手の胸に当てたまま静かに立つ。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：掌が相手の胸に触れ、紫のコウモリの群れが相手から力を運んでくる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ドレインハンド（パーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は紫。背景は暗くしないで、明るい紫のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋紫のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：二人の横顔のアップ（主人公の目は前髪で隠す）。ファイル名：UI/Arts/art_drain_hand.png

##### ツイストスロー（パー・サブ・水色）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真上から。渦の模様。この画角を必ず守る
体の動き：相手の腕をつかみ、体を大きくひねって投げる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：相手を投げると、水の竜巻が相手を巻き込んで回し、渦の中を青いサメの影が泳ぐ。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ツイストスロー（パーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は水色（白っぽくならない、はっきりした明るい水色）。背景は暗くしないで、明るい水色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋水色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真上から。渦の模様。ファイル名：UI/Arts/art_twist_throw.png

##### グラウンドブレイク（パー・サブ・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：手が地面を叩くところの地面の高さ。ひびが手前へ。この画角を必ず守る
体の動き：片膝をつき、片手の掌を地面に叩きつける。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：掌で地面を叩き割る。赤く光る地割れが相手まで走り、割れた岩の板が次々に持ち上がる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：グラウンドブレイク（パーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：手が地面を叩くところの地面の高さ。ひびが手前へ。ファイル名：UI/Arts/art_ground_smash.png

##### ラストスタンド（パー・サブ・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：低い位置からの斜め後ろの全身。この画角を必ず守る
体の動き：ふらつきながらも足を開いて仁王立ちし、片手を前へ出す。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：傷だらけで立つ背中から、赤い炎の巨人の上半身の幻が燃え上がる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ラストスタンド（パーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：低い位置からの斜め後ろの全身。ファイル名：UI/Arts/art_last_stand.png

##### フローズンパーム（パー・サブ・水色）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：相手の腕のアップ（つかんだ手と霜）。この画角を必ず守る
体の動き：相手の手首を片手でがっちりつかむ。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：掌で触れた相手の腕が凍りつき、技が出せない。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：フローズンパーム（パーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は水色（白っぽくならない、はっきりした明るい水色）。背景は暗くしないで、明るい水色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋水色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：相手の腕のアップ（つかんだ手と霜）。ファイル名：UI/Arts/art_frozen_palm.png

##### スプリングヒール（パー・サブ・緑）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：目の高さの真横。水のらせんが上へ。この画角を必ず守る
体の動き：胸の前で両手を重ねて、まっすぐ立つ。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：足元から泉が湧き、緑に光る水が体を包む。泉の上に光る鹿が寄りそう。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：スプリングヒール（パーのサブアーツ。強い技。エフェクトが大きく力強い）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はエメラルドグリーン。背景は暗くしないで、明るいエメラルドグリーンのなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋エメラルドグリーンのふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：目の高さの真横。水のらせんが上へ。ファイル名：UI/Arts/art_spring_heal.png

##### ギガントスロー（パー・スペシャル・赤）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：とても引いた全身。相手が上へ放り投げられる。この画角を必ず守る
体の動き：両手を天へ突き上げる（巨人の手と同じ動き）。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：巨人の掌の幻が相手をつかみ、空高く投げ飛ばす。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ギガントスロー（パーのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は赤。背景は暗くしないで、明るい赤のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋赤のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：とても引いた全身。相手が上へ放り投げられる。ファイル名：UI/Arts/art_gigant_throw.png

##### グランドドレイン（パー・スペシャル・紫）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：斜め上から。魔法陣が楕円に見える。この画角を必ず守る
体の動き：しゃがんで両手を地面につき、魔法陣を広げる。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：地面いっぱいに紫の魔法陣。相手の力が地中から吸い上げられる。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：グランドドレイン（パーのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色は紫。背景は暗くしないで、明るい紫のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋紫のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：斜め上から。魔法陣が楕円に見える。ファイル名：UI/Arts/art_grand_drain.png

##### イージスウォール（パー・スペシャル・オレンジ）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：相手の側から見上げる。巨大な金色の壁。この画角を必ず守る
体の動き：片手を前へかざして、壁を呼び出す。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：金色に光る巨大な盾の壁がそびえ、攻撃を全部はね返す。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：イージスウォール（パーのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）

色：この技の色はオレンジと金色。背景は暗くしないで、明るいオレンジと金色のなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋オレンジと金色のふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：相手の側から見上げる。巨大な金色の壁。ファイル名：UI/Arts/art_aegis_wall.png

##### ライフブルーム（パー・スペシャル・緑）

貼るもの：基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る

```
添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。

【いちばん大事】
画角：真正面の左右対称。花が絵の半分。この画角を必ず守る
体の動き：両手を胸の前で、花を包むように開く。このポーズで、シルエットだけでも何をしているかわかるように
この技だけの見どころ：掌から巨大な花が咲き、光の花びらがあたりに舞う。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く

技：ライフブルーム（パーのスペシャルアーツ。必殺技。圧倒的で派手、エフェクトがとても大きい）
手の形：5本の指を大きく広げた手のひら。その手がはっきり見えるように
描くのは主人公と技のエフェクトだけ（ほかの人はなし）

色：この技の色はエメラルドグリーン。背景は暗くしないで、明るいエメラルドグリーンのなめらかなグラデーション＋集中線だけのシンプルなもの（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。エフェクトは白く光る芯＋エメラルドグリーンのふちで、背景より明るくくっきり
主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）
正方形。文字・ロゴ・数字なし。血や傷なし。
```

GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：真正面の左右対称。花が絵の半分。ファイル名：UI/Arts/art_life_bloom.png

#### チャームの絵：GPTで作る・1個目のおかわりを貼ってタッチをそろえる・進化はもとの絵を貼る

##### おかわり（あき（焼き鳥屋の大将のおまけ））

```
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：焼き鳥の串。丸いお肉とねぎが交互に3つ刺さっていて、たれがつやっと光っている。お肉に小さなにっこり顔。
```

最初に作る。これが残り19個の見本になる。白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_okawari.png

##### 最初の一手（あき）

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：小さな赤い拳（グーの形）のお守り。小学生のころから使っている古い物なので、色が少しはげて、角がすり減っている。手首のところに小さな絆創膏。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_hatsute.png

##### テンション（しゃる）

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：すずの顔。すずは灰色のもじゃもじゃの犬で、太い眉毛と口ひげの、ぽかんとしたおじいちゃん顔。首にオレンジのバンダナ。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_tension.png

##### 逃げ足（フライ）

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：赤い小さなスポーツカー（おもちゃのような丸っこい形）。車の横に小さな白い翼、うしろに短いスピード線、屋根の上に小さな星。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_nigeashi.png

##### たぬきのお守り（ワフワフさん）

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：ずんぐりしたたぬきのぬいぐるみ。くすんだ茶色で少し毛玉がある。しっぽの先が少しすり切れている。片手に小さな赤い風船。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_tanuki.png

##### 調整ずみ（エドガー）

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：小さなスパナ。持ち手の先の丸い穴に、目が3つあるロボットの顔（真ん中の目はカメラのレンズ）がはまっている。ネオングリーンとさび色。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_chousei.png

##### 背水（駅前カップ（2回目の優勝））

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：小さな金色のメダルの上に、はちまきをしめた水のしずく。きりっとした顔で、うしろに小さな波。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_haisui.png

##### 根性（駅前カップ（3回目の優勝））

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：小さな金色のメダルの上に、アスファルトのひびから元気に生えた小さな双葉。双葉にがんばっている顔。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_konjou.png

##### 気合い（駅前カップ（4回目の優勝））

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：小さな金色のメダルの上に、こぶしを握ったような形の赤い炎。燃えている目。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_kiai.png

##### 連勝ボーナス（駅前カップ（5回目の優勝））

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：小さな金色のメダルの上に、小・中・大の3つの星が階段のように並んでいる。いちばん大きい星がにっこり。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_renshou.png

##### 音符のチャーム（りぼん）

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：シアンの八分音符。音符の旗のところに小さなシアンのリボン結び。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_onpu.png

##### フルコンボ（りぼん（音符のチャームが進化））

貼るもの：進化する前のチャームの絵（UI/Charms/ab_onpu.png）

```
添付のチャームが、誰かの強い思いで進化して「この世に1つしかない特別なチャーム」になった姿を描いて。モチーフ・色・形はそのまま残して、ひと目で同じチャームの進化版だとわかるようにする。金色のふち取り、きらきらした光、小さな飾りを足して、少し大きく豪華に。でも、かわいさはそのまま。絵柄・線の太さ・塗り・金具は添付と同じ。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：シアンの八分音符のまわりに、小さな音符がいくつも輪になって並び、きらきら光っている。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_fullcombo.png

##### センターピース（るい（るん））

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：パステルの水色のアイドルのハンドマイク。持ち手に小さな星の飾り。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_centerpiece.png

##### アンコール（るい（センターピースが進化））

貼るもの：進化する前のチャームの絵（UI/Charms/ab_centerpiece.png）

```
添付のチャームが、誰かの強い思いで進化して「この世に1つしかない特別なチャーム」になった姿を描いて。モチーフ・色・形はそのまま残して、ひと目で同じチャームの進化版だとわかるようにする。金色のふち取り、きらきらした光、小さな飾りを足して、少し大きく豪華に。でも、かわいさはそのまま。絵柄・線の太さ・塗り・金具は添付と同じ。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：パステルの水色のアイドルのマイクに、上からスポットライトの光が当たり、まわりに小さな星と紙ふぶき。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_encore.png

##### 読み切り（井上）

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：大きめの黒縁メガネ（紺色のつる）。片方のレンズに、きらっと光る小さな星。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_yomikiri.png

##### 見切り（井上（読み切りが進化））

貼るもの：進化する前のチャームの絵（UI/Charms/ab_yomikiri.png）

```
添付のチャームが、誰かの強い思いで進化して「この世に1つしかない特別なチャーム」になった姿を描いて。モチーフ・色・形はそのまま残して、ひと目で同じチャームの進化版だとわかるようにする。金色のふち取り、きらきらした光、小さな飾りを足して、少し大きく豪華に。でも、かわいさはそのまま。絵柄・線の太さ・塗り・金具は添付と同じ。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：大きめの黒縁メガネのフレームが金色になり、両方のレンズが澄んだ宝石のように光っている。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_mikiri.png

##### ヘビーラブ（めあ）

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：ピンクのハート。小さな黒い悪魔の角と、こうもりの羽、先がハートの形の細いしっぽ。悪魔っぽいけど、とてもかわいい。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_heavylove.png

##### ヘビーヘビーラブ（めあ（ヘビーラブが進化））

貼るもの：進化する前のチャームの絵（UI/Charms/ab_heavylove.png）

```
添付のチャームが、誰かの強い思いで進化して「この世に1つしかない特別なチャーム」になった姿を描いて。モチーフ・色・形はそのまま残して、ひと目で同じチャームの進化版だとわかるようにする。金色のふち取り、きらきらした光、小さな飾りを足して、少し大きく豪華に。でも、かわいさはそのまま。絵柄・線の太さ・塗り・金具は添付と同じ。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：ピンクのハートが2つ重なって、悪魔の羽が大きくなり、小さな王冠をかぶっている。まわりにピンクの光。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_heavyheavy.png

##### 一生のお願い（なーちゃん（推しのガチャのシークレット））

貼るもの：1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため

```
添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：半分開いたガチャのカプセル（ひまわりの黄色と白）。中から、にっこり顔の黄色い星がのぞいている。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_isshou.png

##### チャンピオンのお願い（なーちゃん（一生のお願いが進化））

貼るもの：進化する前のチャームの絵（UI/Charms/ab_isshou.png）

```
添付のチャームが、誰かの強い思いで進化して「この世に1つしかない特別なチャーム」になった姿を描いて。モチーフ・色・形はそのまま残して、ひと目で同じチャームの進化版だとわかるようにする。金色のふち取り、きらきらした光、小さな飾りを足して、少し大きく豪華に。でも、かわいさはそのまま。絵柄・線の太さ・塗り・金具は添付と同じ。
ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。
絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、大きく、シンプルに、真ん中に1つだけ。
背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。
チャームのモチーフ：金色になったガチャのカプセルから、小さなチャンピオンベルトを巻いた黄色い星が飛び出している。
```

白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/ab_champion.png

#### たぬきゲームの顔：ちびを貼る・顔だけ・髪型や小物の出っぱりで凸凹・小さい順（最後がたぬき）

##### 1. 主人公

貼るもの：主人公のちびキャラ（player_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the messy black hair with long bangs makes a few chunky tufts sticking out on top and at the sides. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a goofy, wide-open grin; his eyes stay completely hidden by his bangs. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（1番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/player/player_tanuki.png

##### 2. りぼん

貼るもの：りぼんのちびキャラ（ribbon_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the soft, muted violet hair ribbon on one side of the head sticks out as a big bow with its two tails hanging down, the cyan hair clip sits just above it, and the cyan inner color at the ends of the white bob flares out a little at the bottom. (Her headphones are around her neck, so leave them out.) Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: puffed-out cheeks, sulky, eyes looking away. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（2番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/ribbon/ribbon_tanuki.png

##### 3. めあ

貼るもの：めあのちびキャラ（mea_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the soft pink twin tails stick out to both sides as thick bundles with the ribbon bows on them; keep the gold heart hair clip. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a cheeky wink with the tongue sticking out. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（3番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/mea/mea_tanuki.png

##### 4. 井上

貼るもの：井上のちびキャラ（inoue_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the black bob makes a squarish outline with straight-cut ends at the sides, and the black-rimmed glasses stick out a little past the sides of the face. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a deadpan, unimpressed stare with flat half-closed eyes. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（4番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/inoue/inoue_tanuki.png

##### 5. るん

貼るもの：るんのちびキャラ（run_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the soft pastel mint-green twin tails hang down at both sides as thick bundles; keep the tiny round mole just below the eye on the left side of the picture. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: an idol's sparkly smile that is clearly strained, one eye twitching. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（5番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/run/run_tanuki.png

##### 6. なーちゃん

貼るもの：なーちゃんのちびキャラ（nana_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the light brown side ponytail sticks out on one side as a big fluffy bundle tied with the big cherry-red scrunchie, and the single sunflower hair clip makes a small round bump on the outline. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a huge open-mouthed laugh, eyes squeezed shut. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（6番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/nana/nana_tanuki.png

##### 7. あき

貼るもの：あきのちびキャラ（aki_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the messy light brown hair makes uneven chunky tufts, and the pen behind his ear sticks out as a short thick nub. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a tired, troubled half-smile. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（7番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/aki/aki_tanuki.png

##### 8. しゃる

貼るもの：しゃるのちびキャラ（shal_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the fluffy orange-brown hair makes a bumpy outline of round puffs, and the two colorful hair clips stick out a little. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: excited, eyes wide and sparkling, mouth open as if shouting "look at this!". Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（8番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/shal/shal_tanuki.png

##### 9. フライ

貼るもの：フライのちびキャラ（fly_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the spiky red-brown hair is swept back into a few thick, chunky points sticking out behind the head; keep the small silver earring. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a cocky toothy grin with one eyebrow raised. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（9番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/fly/fly_tanuki.png

##### 10. エドガー

貼るもの：エドガーの立ち絵（edgar_normal）。ちびが無いので立ち絵を貼る

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the neon-green mohawk stands up on top as one big chunky fin, the orange-lensed welding goggles sit on the forehead and stick out a little, and the tiny homemade antenna over one ear sticks out as a short thick nub. Draw him in a simple chibi style (big head, big eyes, thick lines, flat colors) so he matches the other pieces. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a huge mischievous toothy grin, eyes wide with excitement. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（10番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/edgar/edgar_tanuki.png

##### 11. ワフワフさん（たぬき）

貼るもの：ワフワフさんのちびキャラ（wafuwafu_chibi）

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the head of the shabby tanuki mascot costume, the biggest piece: the two round ears stick up on top, and the cheek fur puffs out a little at both sides; keep the dull, matted fur and a small mended patch. It is a costume head, so the face does not change. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: the same fixed round black eyes and blank costume face as always. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

たぬきゲームのコマ（11番目に小さい）。丸い地は付けず、この形のまま転がす。丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら「Merge the thin strands into chunky rounded lumps.」と送る。ファイル名：Characters/wafuwafu/wafuwafu_tanuki.png

### 曲（BGM）

- どのプロンプトも1行目が曲名（Title: …）。できた曲をダウンロードしたとき、どの曲か分かるように、曲名を付けたまま保存する
- Gemini：下の「コピー」でプロンプト全体（曲名ごと）を貼って送る。気に入るまで何回か作り直してOK
- Suno：Custom モードで Instrumental をオンにし、1行目の曲名を Title に、2行目を Style of Music に貼る
- 作品名・ゲーム機・作曲者の名前は入れない（弾かれたり、似すぎて問題になるため）
- できた曲はここ（Claude）に送れば、始まりと終わりを切ってループ用に加工し、ゲームに入れる
- 勝利・レベルアップなどの数秒のジングルや効果音は、AI より Claude が作る方が合わせやすい（下の「ジングル」）

#### 画面の曲

##### スタート画面（タイトル）（Hoshimi Summer Jamble）

```
Title: Hoshimi Summer Jamble
Energetic and nostalgic title theme for a summer-vacation dating sim with rock-paper-scissors battles, bright brass hook and synth lead, driving pop drums, sparkling bells, feels like the first day of summer vacation, a little heroic and a little goofy, major key, 140 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

ゲームの顔になる曲。いちばん耳に残る1曲を選ぶ

##### メニュー画面（Pause and Plan）

```
Title: Pause and Plan
Calm, cozy menu theme, soft electric piano and vibraphone, gentle bass, light brushed drums or no drums, relaxed and unobtrusive, easy to listen to for a long time, major key, 96 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

長く聞いても疲れない、控えめな曲

##### 名前入力画面（Who Are You?）

```
Title: Who Are You?
Short, light and curious theme for a name entry screen, plucky pizzicato strings and marimba, bouncy bass, playful and welcoming, like getting ready for a new adventure, major key, 112 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

短いループで十分

#### 日常

##### 日常・朝（部屋で今日の行き先を決める）（Summer Plans in Hoshimi）

```
Title: Summer Plans in Hoshimi
Cheerful slice-of-life town theme, summer vacation morning, bright and nostalgic, catchy simple flute melody, vibraphone and electric piano offbeat chords, warm finger bass, light pop drums, gentle strings, major key, 128 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

うまくいった曲のプロンプト。作り直すときもこれをもとにする

##### 日常・本戦が始まってから（1回戦の日〜決勝の4日前）（Focus Before the Bell）

```
Title: Focus Before the Bell
Serious and focused slice-of-life theme during a big tournament, the same summer town but the mood has changed, steady driving piano ostinato, determined string melody, low brass swells, muted electric guitar pulse, steady kick drum and tight snare, tense but hopeful, quiet resolve before the next match, minor key that lifts to major at the end of each phrase, 120 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```


別の案 A：朝の曲の真剣な版（熱い）：

```
Title: Same Town, New Fire
Serious, driven version of a cheerful summer-town morning theme, sports-anime training-day feeling, steady eighth-note electric guitar and piano, bold flute and brass melody, pumping bass, tight rock drums, focused and determined, not sad, not dark, major key with strong minor chords, 132 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```


別の案 B：静かな覚悟（落ち着いた）：

```
Title: Quiet Resolve
Calm but serious everyday theme, the hero quietly preparing for a big match, solo piano melody over a steady pulsing synth pad, soft strings, light ticking percussion like a clock, a heartbeat-like bass, focused and restrained, minor key, no big drums, 96 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```


別の案 C：試合の前の作戦会議（クール）：

```
Title: Game Plan
Cool and tense strategy theme between tournament matches, tight funk-rock groove, clean electric guitar riff, slap-style bass, crisp drums, short synth stabs, confident and focused like planning the next move, minor key, stylish rather than dramatic, 116 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

本戦の日々。明るい日常の曲から、真剣で張りつめた空気に変える（ふざけた感じは入れない）。1回戦の日（46日目）から、決勝の3日前に夏の終わりの曲になるまで。うまくいかないときは、下の A〜C の別の方向も試す。Suno なら、日常・朝の曲（Seven O'Clock Sun）を「Cover」して、スタイルに A のプロンプトを入れると、同じメロディのまま真剣な版にできることがある

##### 1日の終わり（夜のふりかえり）（After Today）

```
Title: After Today
Quiet late-night room theme, warm lo-fi electric piano chords, soft music-box melody, mellow bass, gentle lo-fi drums, crickets-like calm, peaceful and a little wistful, major key, 80 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

##### 夏の終わり（残りわずかの日常）（Three Days Left）

```
Title: Three Days Left
Bittersweet late-summer theme, the same cheerful town feeling but slower and more wistful, solo piano melody with soft strings and acoustic guitar, golden evening light, nostalgic, major key with a few minor chords, 92 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

#### 会話・イベント

##### デート（汎用。ふつうのデート）（Hanging Out Today）

```
Title: Hanging Out Today
Light and sweet dating theme, hanging out together on a summer day, soft electric piano and acoustic guitar, playful glockenspiel melody, bouncy bass, light shuffle drums, a little shy and happy, major key, 108 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

ふつうのデートで毎回流れる曲。話の転換点のデートには使わない。何度聞いても飽きない控えめな曲に

##### デート（にぎやかな場所：デンキ街・ゲーセン・駅前など）（Oops, Wrong Switch）

```
Title: Oops, Wrong Switch
Comical slapstick theme, bassoon and pizzicato strings, tuba bass, wood blocks and slide whistle accents, goofy and lively, 132 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

ドタバタのプロンプトで作った Oops, Wrong Switch を、にぎやかな場所のデートに使う。河原など落ち着いた場所は Hanging Out Today（date）

##### 会話（しんみり・重い場面）（Unspoken）

```
Title: Unspoken
Sad and tender theme for heavy emotional scenes, solo piano with soft strings, slow and quiet, minor key, gentle rather than dramatic, 70 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

##### 会話（ドタバタ・ギャグ）（What Just Happened）

```
Title: What Just Happened
Comical slapstick theme, bassoon and pizzicato strings, tuba bass, wood blocks and slide whistle accents, goofy and lively, 132 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

取り込み済みの曲は Last Save Before Sleep（もとは本戦の日常のプロンプトで作った曲）

##### 怪しい場面（ワフワフさん・UFO）（Something in the Sky）

```
Title: Something in the Sky
Mysterious and slightly funny sci-fi theme, theremin-like synth, eerie music box, soft pulsing bass, quiet suspense with a playful twist, minor key, 90 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

##### 告白・恋人になった瞬間（Just the Two of Us）

```
Title: Just the Two of Us
Romantic confession theme, warm piano and strings, soft acoustic guitar, gentle and heartfelt, summer evening, major key, 76 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

#### バトル（ジャンブレ）

##### バトル（野良試合）（Jamble Showdown）

```
Title: Jamble Showdown
Fast and catchy battle theme for a rock-paper-scissors fighting game, synth brass melody, overdriven guitar riffs, driving synth bass, energetic drums, competitive but fun, minor key, 168 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

##### バトル（駅前ジャンブレカップ）（Station Cup Bracket）

```
Title: Station Cup Bracket
Upbeat tournament battle theme, heroic brass and synth lead, rock guitar, crowd-pumping drums, a step more serious than a street match, 172 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals
```

##### バトル（RSPトーナメント本戦・決勝）（Crown of the Summer）

```
Title: Crown of the Summer
Cool and heroic grand final battle theme on the biggest stage of the summer, a bold catchy guitar riff that opens the track, soaring lead electric guitar, punchy synth brass stabs, dramatic fast string runs, driving rock drums with double kick, thick synth bass, stylish and confident, minor key building to a triumphant, chant-like chorus, makes the player feel like the main character, 178 BPM, 2000s video game soundtrack, polished and powerful full-band and orchestral sound, catchy main riff, loopable background music, instrumental, no vocals
```

とにかくかっこよく。最初の数秒のリフで「本番だ」と分かる曲

##### バトル（決勝の相手が井上）（Two Hands, One Answer）

```
Title: Two Hands, One Answer
Cool and emotional rival final battle theme, a fast, sharp piano riff over driving rock drums, electric guitar lead trading phrases with soaring strings, heavy synth bass, intense and stylish, two rivals who understand each other giving everything, bittersweet minor key that breaks into a hopeful, soaring chorus, 172 BPM, 2000s video game soundtrack, polished and powerful full-band and orchestral sound, catchy main riff, loopable background music, instrumental, no vocals
```

決勝の曲と同じくらいかっこよく、そこに切なさを足す。ピアノが主役

##### バトル（裏ボス・宇宙人）（Last Stand Against the Sky）

```
Title: Last Stand Against the Sky
Deadly serious final boss battle against an alien invader threatening the whole town, overwhelming and intense, dark orchestral strings and choir-like synth pads, heavy distorted guitar riffs, pounding taiko and timpani, aggressive pulsing synth bass, an eerie otherworldly synth lead, relentless fast drums, desperate and heroic, the fate of everything on the line, minor key, 170 BPM, 2000s video game soundtrack, polished and powerful full-band and orchestral sound, catchy main riff, loopable background music, instrumental, no vocals
```

ふざけた感じは入れない。いちばん迫力のある、真剣な戦いの曲

#### 節目

##### ゲームオーバー（大会で負けたとき）（Not Over Yet）

```
Title: Not Over Yet
Short, quiet game over theme, slow piano with soft strings, disappointed but leaving room for hope, ends softly, 72 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, short piece, instrumental, no vocals
```

##### エンディング（End of Summer）

```
Title: End of Summer
Warm and nostalgic ending theme, the end of summer vacation, piano and acoustic guitar with full strings, gentle drums building up, bittersweet and grateful, major key, 96 BPM, 2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and slightly lo-fi, catchy simple melody, short piece, instrumental, no vocals
```

ループしない長めの1曲。エンディングの長さに合わせて Extend で伸ばす

#### ジングル・効果音（Claude が作る）

- 勝利：バトルに勝ったとき（2〜3秒のファンファーレ）
- 敗北：バトルに負けたとき
- レベルアップ：手のレベルが上がったとき
- 新しい技・特殊能力：新しく手に入れたとき
- 日付が進む：日めくりがめくれるとき
- 決定・キャンセル・カーソル：メニューの操作音
- じゃんけんの手を出す・あいこ・ヒット：バトルの効果音

### 仕上げ

#### かわいく直す（どのヒロインでも、同じ会話で）

```
Make her much cuter and more appealing, like the heroine of a popular dating sim. Bigger, brighter eyes with sparkling highlights and long lashes, a softer and rounder face, a faint smile and a light blush, glossier hair. Keep her hairstyle, colors, outfit, and pose the same.
```

怖い・地味・大人びすぎに出たら、作った会話でそのまま送る。服や髪型は変えずに顔と雰囲気だけ直る。

#### 合成テスト（夜のデンキ街と、りぼんの立ち絵を両方貼って）

```
Place the character from the second image into the first image, standing on the street in front of the game center entrance, full body, at a natural scale. Keep her anime cel-shaded style exactly as it is; do not make her realistic. Match the lighting to the scene: cool cyan light from the game center on one side and pink neon on the other. Slightly blur the background to keep the focus on her. 16:9.
```

背景とキャラが馴染むかを見る。キャラだけ浮いていたら、背景のぼかしを強くするよう頼む。

#### 全員を並べて確認（全員の気に入った1枚を貼って）

```
Line up the characters from all attached images side by side in one image, full body, at the same scale, keeping each one exactly as drawn. Plain light gray background. 16:9.
```

絵柄が揃っているか、背の高さの差が自然かを一目で確かめる。

### 見るポイント

- 差分で別人になっていないか（髪の色、ワンポイント、目の形、服）
- 20歳以上に見えるか。幼く見えたら、立ち絵のプロンプトの Character: のあとに mature face を足す
- 背景とキャラが馴染むか
- 看板に変な文字が出ていないか
- るんとるいで、目と泣きぼくろが同じか

### コツ

- 差分は、基準を作った会話の中で頼む。会話が長くなって崩れてきたら、基準の画像を貼り直してから頼む
- 背景は透明にできないので、立ち絵は単色背景で出して、あとで切り抜く
- プロンプトに作家名やスタジオ名（「〇〇風」）は入れない
- 製品に使う前に、生成ツールの商用利用の条件を確認する
- 主人公のプロンプトは、見た目が決まってから足す

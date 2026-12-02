# 絵の方向性と、試作用プロンプト

## 方向性

- **キャラはアニメ調のイラスト、背景はアニメ寄りのリアル調**
  - 背景は表情差分が要らないので、AI でもリアル寄りが安定する。夏の空気（日差し・夕焼け・ネオン）を背景で出す
  - キャラは差分の一貫性が要るので、シンプルなアニメ塗りで安定させる
- **キャラの絵柄**：線ははっきり、影は1段のアニメ塗り、彩度高めの夏色。6.5頭身前後の大人の体型
- **重い場面は絵柄を変えず、時間帯と色温度で落とす**（夕方・夜・雨）
- **バトル画面だけ2〜3頭身のちびキャラ**。背景はぼかして集中線や色の帯を重ねた抽象的なものにする

### キャラのイメージカラーとワンポイント

装飾は少なめにして特徴を1つだけ持たせる。AI で同じキャラを安定させやすく、そのまま伏線にもなる。

| | イメージカラー | ワンポイント |
|---|---|---|
| めあ | ピンク | 左手の薬指だけ、いつも絆創膏（指輪の跡を隠している） |
| るん／るい | パステルの水色 | **二つの顔に同じ泣きぼくろ**（正体の伏線） |
| りぼん | シアン | 手首のサポーターにリボンを結んでいる |
| フライ | 赤 | 運送会社の作業着の上着を腰に巻いている |
| 井上 | 紺 | 大きめの黒縁の伊達メガネ（変装）。山場の解決で外す |
| なーちゃん | 向日葵の黄色 | 左手首の病院のリストバンド（本人は「フェスの」と嘘をつく） |
| しゃる | オレンジ | エプロンをしているのに料理をしない |

### 気をつけること

- リアルな背景にキャラが**浮いて見えないように**：背景を少しぼかす、キャラに時間帯の色を乗せる、背景の細かさを少し落とす
- **看板の文字**：AI は読めない変な文字を出しがち。後から消すか描き直す
- **実在の場所・店に似せない**：架空の町にして、ロゴは使わない
- **昼と夜で同じ場所に見えるように**：昼の絵を元に夜版を作る
- プロンプトに**作家名・スタジオ名を入れない**
- 製品に使う前に、生成ツールの商用利用の条件を確認する

### 枚数の目安

エリア4つと行き先10か所 × 昼夜で**30枚弱**。夕方や雨は必要な場面だけ足す。

---

## 試作用プロンプト（Gemini 向け・りぼん）

英語の方が指示どおりに出やすいので英語で書いている。

### ① 背景：商店街（昼）

```
Anime film background art with realistic lighting and rich detail. A shopping arcade street (shotengai) in a small Japanese town on a bright summer afternoon. Strong sunlight, deep blue sky with tall summer clouds visible beyond the arcade roof. Small shops on both sides with awnings, a few bicycles parked, and a game center entrance with crane game machines on the right side. No people. Shop signs are blank or show only abstract shapes: no readable text, no logos, no brand names. Eye-level camera. 16:9 landscape.
```

### ② ①を夜にする（同じ会話で）

```
Turn this exact same street into a summer night. Keep the layout, buildings, and camera angle identical. Shop lights and the glowing screens of the game center light up the street, with warm light and cyan light spilling onto the pavement under a dark blue night sky. Still no people and no readable text.
```

### ③ りぼんの立ち絵（新しい会話で。これが基準になる）

```
Japanese anime-style character illustration. Clean lineart with medium-weight outlines. Flat cel shading with a single shadow tone, no gradients, no painterly texture. Bright, saturated colors. Natural adult proportions, about 6.5 heads tall. Not chibi, not semi-realistic.

Full-body standing illustration of an original visual novel character, facing the viewer in a relaxed neutral pose with her arms at her sides.

Character: a 20-year-old woman who works part-time at an arcade. Shoulder-length black hair with a cyan inner color. Half-lidded, sleepy eyes and a slightly unfriendly expression. Oversized light gray hoodie with cyan accents, black shorts, and sneakers. A small blank staff name tag clipped to the hoodie. A white wrist support on her right wrist with a cyan ribbon tied around it.

Plain solid light gray background, no scenery, no text. Portrait orientation, 2:3.
```

### ④ 表情差分（③と同じ会話で、1つずつ）

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: a small, shy smile.
```

最後の部分を入れ替える:
- `annoyed and angry, with furrowed eyebrows`（怒り）
- `blushing and looking away, embarrassed`（照れ）
- `surprised, eyes wide open`（驚き）

ポーズも変える差分:

```
Same character, same outfit and art style. She looks exhausted and is holding her right wrist in pain, wincing.
```

### ⑤ 合成テスト（②と③を両方貼って）

```
Place the character from the second image into the first image, standing on the street in front of the game center entrance, full body, at a natural scale. Keep her anime cel-shaded style exactly as it is; do not make her realistic. Match the lighting to the scene: cool cyan light from the game center on one side and warm shop light on the other. Slightly blur the background to keep the focus on her. 16:9.
```

### ⑥ バトル用のちびキャラ（③と同じ会話で）

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, with the same black hair and cyan inner color, the same hoodie, and the cyan ribbon on her wrist. Energetic pose thrusting her open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 見るポイント

- 差分で別人になっていないか（髪のインナーカラー、手首のリボン、目の形、服）
- 20歳に見えるか（幼く見えたら ③ に `mature face` を足す）
- 背景とキャラが馴染むか
- 看板に変な文字が出ていないか

### 使うときのコツ

- 差分は基準を作った会話の中で頼む。崩れてきたら基準の画像を貼り直してから頼む
- 背景は透明にできないので、立ち絵は単色背景で出して後で切り抜く

---

## 試作用プロンプト（残りの登場キャラ）

年齢は仮（めあ22、るん20、りぼん20、フライ24、井上20、なーちゃん20、しゃる20）。

### 絵柄を揃えるコツ

りぼんの気に入った1枚を「絵柄の見本」として貼り、各プロンプトの先頭にこれを足す。1人ごとに新しい会話で作る。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy her face, hair, or outfit; draw the new character described below.
```

表情差分は、りぼんの ④ と同じ文の最後を入れ替える。

### めあ（ピンク／左手の薬指に絆創膏）

```
Japanese anime-style character illustration. Clean lineart with medium-weight outlines. Flat cel shading with a single shadow tone, no gradients, no painterly texture. Bright, saturated colors. Natural adult proportions, about 6.5 heads tall. Not chibi, not semi-realistic.

Full-body standing illustration of an original visual novel character, facing the viewer in a relaxed pose with her hands clasped in front of her.

Character: a 22-year-old woman who works at a concept café. Long black hair with pink tips, tied in low twin tails. Big, bright eyes with soft pink eye makeup, and a sweet smile that looks a little too eager to please. A pastel pink and black café uniform with a frilly white apron and a knee-length skirt, and black platform shoes. A small adhesive bandage wrapped around the ring finger of her left hand.

Plain solid light gray background, no scenery, no text. Portrait orientation, 2:3.
```

表情差分: `surprised, eyes wide open` ／ `sad, on the verge of tears` ／ `a forced, hollow smile with sad eyes`

### るん（パステルの水色／左目の下に泣きぼくろ）

```
Japanese anime-style character illustration. Clean lineart with medium-weight outlines. Flat cel shading with a single shadow tone, no gradients, no painterly texture. Bright, saturated colors. Natural adult proportions, about 6.5 heads tall. Not chibi, not semi-realistic.

Full-body standing illustration of an original visual novel character, facing the viewer in a cute idol pose, with one hand making a peace sign near her face.

Character: a 20-year-old underground idol, the center of her group, with a slender, slightly androgynous build. Long pastel light-blue twin tails. Large sparkling eyes and a perfect, practiced idol smile. A small teardrop mole under her left eye. A pastel blue and white idol stage costume with frills and small star motifs, and white knee-high boots.

Plain solid light gray background, no scenery, no text. Portrait orientation, 2:3.
```

表情差分: `surprised, eyes wide open` ／ `a strained smile, as if holding back tears`

### るい（るんの素顔。るんと同じ会話で続けて）

```
Draw the same person as in this image, as he looks in private. The twin tails were a wig: his real hair is short, messy black hair. No makeup. Keep exactly the same face shape, the same eyes and eye color, and the same teardrop mole under the left eye, so that someone looking closely could tell it is the same person. He looks like a slender young man in an oversized plain navy hoodie and jeans, standing with his hands in the hoodie pocket, with a calm, slightly lonely expression. Same art style. Plain solid light gray background, no text. Portrait orientation, 2:3.
```

確認ポイント: 泣きぼくろと目が残っているか。ぱっと見では気づかず、見比べると分かるくらいが理想。

### フライ（赤／腰に巻いた作業着）

```
Japanese anime-style character illustration. Clean lineart with medium-weight outlines. Flat cel shading with a single shadow tone, no gradients, no painterly texture. Bright, saturated colors. Natural adult proportions, about 6.5 heads tall. Not chibi, not semi-realistic.

Full-body standing illustration of an original visual novel character, facing the viewer with a confident, slightly cocky posture and her hands in her pockets.

Character: a 24-year-old woman, the fastest street racer on the local mountain pass, with a tough, tomboyish personality. Short black hair in a wolf cut, sharp eyes, and a bold grin. Faint dark circles under her eyes that she does not bother to hide. A fitted red T-shirt, black cargo pants, and work boots. A gray delivery company work jacket tied around her waist by the sleeves, with no logo or text.

Plain solid light gray background, no scenery, no text. Portrait orientation, 2:3.
```

表情差分: `surprised, caught off guard` ／ `exhausted, eyes half-closed, forcing a smile` ／ `crying with relief, finally letting her guard down`

### 井上（紺／黒縁の伊達メガネ）

```
Japanese anime-style character illustration. Clean lineart with medium-weight outlines. Flat cel shading with a single shadow tone, no gradients, no painterly texture. Bright, saturated colors. Natural adult proportions, about 6.5 heads tall. Not chibi, not semi-realistic.

Full-body standing illustration of an original visual novel character, facing the viewer with a cool, detached posture, one hand holding the strap of a shoulder bag.

Character: a 20-year-old university student with a cool, dry personality who keeps people at arm's length. Straight black hair in a neat chin-length bob. Calm, sharp eyes that seem to read everything. Large black-rimmed glasses with clear lenses, worn as a disguise. A loose navy cardigan over a white blouse, a long dark skirt, and loafers.

Plain solid light gray background, no scenery, no text. Portrait orientation, 2:3.
```

表情差分: `a faint, knowing smirk` ／ `startled and tense, as if she has been recognized` ／ 山場の解決用（服装はそのまま、メガネだけ外す）:

```
Same character, same outfit and art style, but she has taken off her glasses. A fierce, determined look, as if facing an opponent at last.
```

### なーちゃん（向日葵の黄色／病院のリストバンド）

```
Japanese anime-style character illustration. Clean lineart with medium-weight outlines. Flat cel shading with a single shadow tone, no gradients, no painterly texture. Bright, saturated colors. Natural adult proportions, about 6.5 heads tall. Not chibi, not semi-realistic.

Full-body standing illustration of an original visual novel character, facing the viewer, leaning forward energetically and holding out her fist toward the viewer as if challenging them to rock-paper-scissors.

Character: a 20-year-old woman who loves rock-paper-scissors more than anything and is always grinning. Light brown hair in a messy side ponytail tied with a yellow scrunchie. Big, lively eyes and a mischievous grin. A bright yellow oversized T-shirt, denim shorts, and sneakers. A thin white plastic ID wristband, like the ones used in hospitals, on her left wrist. Her skin is slightly pale.

Plain solid light gray background, no scenery, no text. Portrait orientation, 2:3.
```

表情差分: `pouting, caught in a lie` ／ `a quiet, sincere expression without her usual grin` ／ `crying, but smiling`

### しゃる（オレンジ／使った形跡のないエプロン）

```
Japanese anime-style character illustration. Clean lineart with medium-weight outlines. Flat cel shading with a single shadow tone, no gradients, no painterly texture. Bright, saturated colors. Natural adult proportions, about 6.5 heads tall. Not chibi, not semi-realistic.

Full-body standing illustration of an original visual novel character, facing the viewer, cheerfully waving with one hand and holding a smartphone in the other as if filming herself.

Character: a 20-year-old woman who runs a tiny video channel and is always upbeat. Orange-brown bob haircut with a big hair clip, bright round eyes, and a wide, energetic smile. A casual white T-shirt and denim overalls, with a spotless orange cooking apron on top that looks like it has never been used. Sneakers.

Plain solid light gray background, no scenery, no text. Portrait orientation, 2:3.
```

表情差分: `surprised, eyes wide open` ／ `flustered and panicking` ／ `a sad smile, looking down`

### 全員を並べて確認

全員の気に入った1枚を貼って:

```
Line up the characters from all attached images side by side in one image, full body, at the same scale, keeping each one exactly as drawn. Plain light gray background. 16:9.
```

---

## 背景の試作用プロンプト（各キャラの居場所）

共通の決まり: 人物なし、看板は読める文字・ロゴなし、16:9。昼の絵を作ったら、同じ会話で ② と同じ要領で夜版にする。

### コンカフェ（夜・めあ）

```
Anime film background art with realistic lighting and rich detail. The inside of a small concept café in a Japanese nightlife district at night. Pastel pink and black interior, a small counter, cute decorations, string lights, and a neon heart sign glowing softly on the wall. Cozy but slightly lonely atmosphere. No people. No readable text, no logos. Eye-level camera. 16:9 landscape.
```

### ライブハウス（夜・るん）

```
Anime film background art with realistic lighting and rich detail. A small underground live music venue in Japan, seen from the audience floor. A low stage with pastel blue and pink stage lights, haze in the air, speakers stacked on both sides, a microphone stand in the center. Empty, just before the show. No people. No readable text, no logos. 16:9 landscape.
```

### 河原（昼・るい）

```
Anime film background art with realistic lighting and rich detail. A wide riverbank in a Japanese town on a hot summer afternoon. A grassy embankment, a calm river, a long concrete bridge in the distance, tall summer clouds in a deep blue sky. Quiet and peaceful. No people. No readable text. 16:9 landscape.
```

### 峠（夜・フライ）

```
Anime film background art with realistic lighting and rich detail. A mountain pass viewpoint parking lot in Japan on a summer night. A winding road with guardrails, a few parked sports cars with red tail lights glowing, and the lights of a small town spread out far below. Deep blue night sky with stars. No people. No readable text, no logos, no real car brands. 16:9 landscape.
```

### 公園（昼・しゃる）

```
Anime film background art with realistic lighting and rich detail. A small neighborhood park next to a Japanese shopping street on a bright summer day. A bench under a large tree, a drinking fountain, pigeons on the ground, dappled sunlight through the leaves. Cheerful and warm. No people. No readable text. 16:9 landscape.
```

### ファミレス（昼・井上）

```
Anime film background art with realistic lighting and rich detail. The inside of an ordinary family restaurant in a Japanese town on a summer afternoon. Booth seats by a large window, sunlight on the table, a drink bar in the background, glasses of iced tea on the table. Calm, everyday atmosphere. No people. No readable text, no logos. 16:9 landscape.
```

### 駄菓子屋（昼・なーちゃん）

```
Anime film background art with realistic lighting and rich detail. An old-fashioned Japanese candy shop (dagashiya) on a corner of a shopping street on a hot summer afternoon. Colorful cheap sweets in glass jars, a small bench out front, a faded awning, a vending machine, and a wind chime hanging at the entrance. Nostalgic and warm. No people. No readable text, no logos. 16:9 landscape.
```

### 病院の屋上（夕方・なーちゃんの山場）

```
Anime film background art with realistic lighting and rich detail. The rooftop of a hospital in a Japanese town at sunset in late summer. White laundry sheets drying on lines and swaying in the wind, a chain-link fence, a bench, and the town spread out below under an orange and purple sky. Quiet and bittersweet. No people. No readable text. 16:9 landscape.
```

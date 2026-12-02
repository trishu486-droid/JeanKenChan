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

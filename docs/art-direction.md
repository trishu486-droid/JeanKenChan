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
| りぼん | シアン | 髪に結んだシアンのリボンと、大きなヘッドホン（手首のサポーターは、痛めたことが分かってから） |
| めあ | ピンク | ハートの髪留め（アザは立ち絵にもイベントCGにも描かない。会話の文で伝える） |
| るん | パステルの水色 | 左目の下の泣きぼくろ（素顔の「るい」と共通。正体の伏線） |
| 井上 | 紺 | 大きめの黒縁の伊達メガネ（変装）。山場の解決で外す |
| なーちゃん | 向日葵の黄色 | 左手首の病院のリストバンド（本人は「フェスの」と嘘をつく） |
| 主人公 | ネイビーと黒 | 目が完全に隠れるほど長い前髪（目は絶対に見せない） |
| しゃる | オレンジ | 使った形跡のないエプロン（料理をしない） |
| フライ | 赤 | レーシングジャケットと、くるくる回す車のキー |
| ワフワフさん | くすんだ茶色 | 少し古びて毛玉だらけの、たぬきの着ぐるみ。子どもにだけ配る赤い風船 |
| ヤンキー | 赤紫 | きっちり固めたリーゼント |
| RSPチャンピオン | 黒と金 | 黒地に金のラインのジャージ。手首に古いテーピング |
| 宇宙人 | 青白い光 | たくさんの触手のうち3本の先が、グー・チョキ・パーの形の小さな手になっている |
| あき | カーキ | 付箋だらけのボロボロのノート（ジャンブレのデータ帳） |
| エドガー | ネオングリーンとさび色 | ネオングリーンのモヒカンと、両腕にじゃらじゃら巻いた分解途中のスマートウォッチ |
| 風船の女の子 | 赤（風船）と水色 | 赤い風船と、水色のボーダーTシャツ |
| 小山 | 濃紺と銀 | 仕立てのいい濃紺のスーツと、襟の小さな星のピンバッジ |
| ジャン王子 | 白と金 | 白いジャケットと、口にくわえた赤いバラ |
| 数見 | 白と青緑 | 白衣と、手にしたタブレット |
| ご主人様（富豪） | 黒とワインレッド | 宝石を鑑定するルーペ（人も「品定め」する目） |
| すず | 灰色 | もじゃもじゃの眉毛とひげの、ぽかんとしたおじいちゃん顔 |
| 厄介オタ | パステルブルー | 水色のペンライト1本（指のあいだにはさまず、拳で握って持つ） |
| 店員 | オレンジ | 注文用の端末 |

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
Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic.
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
- イメージカラー：シアン
- ワンポイント：髪に結んだシアンのリボンと、大きなヘッドホン（手首のサポーターは、痛めたことが分かってから）
- これが全員の絵柄の見本になる。気に入る1枚が出るまで作り直し、必ず保存しておく。怖い・地味に出たら、同じ会話で下の「かわいく直す」を送る。

```
Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Cute and feminine: long eyelashes, a small nose and mouth, a soft blush on the cheeks.

Full-body standing illustration of an original visual novel character, facing the viewer with her head tilted slightly, one hand resting on the strap of her crossbody bag and the other raised in a small, lazy wave near her face.

Character: a cute 20-year-old woman who works part-time at an arcade and is secretly a top rhythm-game player. A cool, slightly aloof girl who is adorable when she lets her guard down. Glossy shoulder-length black hair with a bright cyan inner color and soft side bangs, a small cyan hair clip, and a thin cyan ribbon tied in a small bow on one side of her hair. Big, cat-like cyan eyes with a relaxed, slightly sleepy look and a faint, teasing smile. Big, chunky over-ear gaming headphones, white with glowing cyan accents, resting around her neck. Stylish Japanese street fashion built around a hoodie: a slightly oversized, cropped light gray hoodie with a small cyan graphic print on one sleeve, cyan drawstrings and a cyan hood lining, layered over a fitted black top; a black pleated mini skirt with a thin cyan trim and a slim black belt with a small chain; black knee socks with a cyan line at the top; chunky platform sneakers in gray and cyan; a small black crossbody bag. A small blank staff name tag clipped to the hoodie. Nothing on her wrists.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**店員の服：通常の立ち絵を貼って（staff_normal）**

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, cyan inner hair color, cyan hair ribbon, body proportions, pose, art style, and full-body framing at the same size. Change only her outfit to the staff uniform of an original game arcade: a white short-sleeve collared shirt with the sleeves rolled up once, a black staff vest with thin cyan piping, a small blank staff name badge clipped to the vest, a cyan staff armband on one arm, black slim pants, and her usual chunky gray-and-cyan sneakers. Keep her big white headphones with cyan accents resting around her neck. A ring of small keys for the crane game machines hanging from her belt. No logos, no text, not based on any real arcade chain's uniform. Plain solid light gray background.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a lazy little wave near her face, the other hand resting on the strap of her crossbody bag. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pulling her big headphones up over her ears with both hands, turning her face away. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, weight on one leg, both feet on the ground, glaring sideways with a sharp look. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging her headphones against her chest, shoulders drooping. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning back a little, both hands raised in front of her chest with fingers spread, one foot stepping back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: putting her headphones on with both hands, ready to play, in game mode. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: scratching the back of her head, the other hand hanging loosely at her side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands behind her head, swaying slightly as if listening to music. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 疲れ（手首を押さえる）（tired）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length black hair with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; light gray cropped hoodie with no front pocket, cyan drawstrings, cyan hood lining and a small cyan print on one sleeve, plain clean fabric with no stains or extra patterns, nothing worn under it at the neck; small blank staff name tag; thin cyan ribbon bow in her hair; black pleated skirt with cyan trim and no pockets. Change only her facial expression to: exhausted, wincing in pain, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hunched slightly, holding her right wrist tightly with her left hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### めあ（春日 愛（かすが あい）・22）

- 攻略対象・メイドカフェのキャスト（富豪の屋敷の住み込みメイド）
- イメージカラー：ピンク
- ワンポイント：ハートの髪留め（アザは立ち絵にもイベントCGにも描かない。会話の文で伝える）

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Cute and feminine: long eyelashes, a small nose and mouth, a soft blush on the cheeks.

Full-body standing illustration of an original visual novel character, facing the viewer with her head tilted, leaning in slightly with her hands clasped together near her chest, as if greeting a customer.

Character: a cute 22-year-old woman who works at a maid café, cheerful and sweet, with a bright smile and eyes that quietly read people. Glossy long black hair with soft pink tips, tied in low twin tails with black-and-pink ribbon bows, and fluffy bangs. Big, sparkling pink eyes with long lashes and soft pink eye makeup, and a sweet smile. A stylish pastel pink and black café uniform in a 'jirai-kei' fashion style: a black dress with puffed sleeves and a lace collar, a frilly white apron with a small heart-shaped pocket, a pink ribbon at the collar, black frilled knee socks, and chunky black platform Mary Jane shoes. A small heart hair clip. Nothing on her fingers: no rings and no bandages.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**私服：デート・屋敷の外・独り立ちのあと。通常の立ち絵を貼って（casual_normal）**

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, black twin tails with pink tips, heart hair clip, body proportions, art style, and full-body framing at the same size. Change only her outfit to plain, modest everyday clothes that look a little old and carefully looked after: a loose white blouse with long sleeves buttoned at the wrists even though it is summer, a long dusty-pink flared skirt, simple black flat shoes, and a small, worn black shoulder bag. Tie her twin tails with plain black hair ties instead of the ribbon bows. Change the pose to standing quietly with both hands holding the strap of her shoulder bag in front of her, a small, reserved smile. No bruises or marks anywhere. Plain solid light gray background.
```

**私服：笑顔（casual_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips tied with plain black hair ties (no ribbon bows); heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a soft, genuine smile, a little shy, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands holding the strap of her shoulder bag in front of her, head tilted slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：悲しみ（casual_sad）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips tied with plain black hair ties (no ribbon bows); heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging herself, her right hand gently holding the long sleeve of her left arm. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**私服：作り笑い（casual_forced）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips tied with plain black hair ties (no ribbon bows); heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a forced, hollow smile with sad eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands clasped stiffly together in front of her, shoulders tense. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a heart shape with both hands in front of her chest, leaning in. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands covering her mouth, twisting her body shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands balled into small fists at her sides, leaning forward slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging herself, her right hand gently holding her bare left hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands over her mouth, leaning back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding an empty serving tray tightly against her chest with both hands. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pressing the tips of her index fingers together in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: palms pressed together beside her cheek, head tilted sweetly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 作り笑い（forced）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy bangs; black twin tails with pink tips and black-and-pink ribbon bows; heart hair clip; black dress with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a forced, hollow smile with sad eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands clasped stiffly together near her chest in a too-perfect customer-service pose. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### るん（月島 瑠偉・20）

- 攻略対象・地下アイドルのセンター
- イメージカラー：パステルの水色
- ワンポイント：左目の下の泣きぼくろ（素顔の「るい」と共通。正体の伏線）
- るいでは、泣きぼくろと目が残っているかがいちばん大事。ぱっと見では気づかず、見比べると分かるくらいが理想。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Cute and feminine: long eyelashes, a small nose and mouth, a soft blush on the cheeks.

Full-body standing illustration of an original visual novel character, facing the viewer in a cute idol pose, winking, with one hand making a peace sign near her face and the other hand on her hip.

Character: an adorable 20-year-old underground idol, the center of her group, with a slender, slightly androgynous build. Long, fluffy pastel light-blue twin tails with white star-shaped hair clips and see-through blue ribbons. Large sparkling light-blue eyes with star-shaped highlights and a perfect, practiced idol smile. Exactly one tiny, perfectly round dark-brown dot-shaped mole on her upper cheek, just below the outer corner of the eye on the left side of the picture as the viewer sees it: a simple small dot, not a tear, not a teardrop, not a drop shape. No other moles or marks anywhere on her face (none near the mouth). A completely flat chest, no visible bust. A stylish pastel blue and white idol stage costume: a frilled top with a big ribbon at the chest, puffed sleeves, a layered tulle skirt with small star motifs, white lace gloves, and white knee-high boots with blue ribbons. A small microphone-shaped charm on her belt.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a perfect idol pose, winking and making a finger heart toward the viewer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands pressed against her flushed cheeks, shoulders raised shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on her hip, pointing at the viewer like scolding a fan. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms hanging down, hands loosely clasped in front of her skirt, shoulders drooping. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands raised in front of her chest with fingers spread, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands clasped tightly together in front of her chest, standing straight in a firm stage stance. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on her hip, the other index finger touching her cheek, head tilted. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms raised high in a cheerful idol cheer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- こらえた笑顔（holding）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long pastel light-blue twin tails with star clips; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; pastel blue idol costume with white lace gloves on both hands and white boots; star-studded belt with a small microphone-shaped charm hanging from it (never a microphone in her hands). Change only her facial expression to: a strained idol smile, as if holding back tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a half-hearted idol pose, one hand gripping the hem of her skirt. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### 井上（井上 一花・20）

- 攻略対象・同じ大学のゼミ仲間（元ジャンブレ Jr. チャンピオン）
- イメージカラー：紺
- ワンポイント：大きめの黒縁の伊達メガネ（変装）。山場の解決で外す

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Cute and feminine: long eyelashes, a small nose and mouth, a soft blush on the cheeks.

Full-body standing illustration of an original visual novel character, facing the viewer with a cool, composed posture, one hand pushing up her glasses and the other holding a notebook against her chest.

Character: a pretty 20-year-old university student with a cool, dry personality who keeps people at arm's length, but is quietly cute. Glossy straight black hair in a neat chin-length bob with soft bangs and a thin navy hairpin. Calm, sharp deep-blue eyes with long lashes that seem to read everything, and a faint, knowing look. Large round black-rimmed glasses with clear lenses, worn as a disguise. Neat, stylish campus fashion: a slightly oversized navy knit cardigan worn off the shoulders over a white collared blouse with a thin navy ribbon tie, a dark pleated midi skirt, sheer black tights, and brown loafers. A small leather shoulder bag.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her notebook against her chest, a small, quiet smile. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hiding the lower half of her face behind her notebook. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: snapping her notebook shut, arms crossed. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: gripping the strap of her shoulder bag tightly with both hands, looking down. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: eyes wide behind her glasses, one hand raised to her chest, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pushing up her glasses with one finger, a sharp glint on the lenses. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her neck, looking off to the side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her notebook behind her back, head tilted. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 冷たい（見透かす）（cold）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt. Change only her facial expression to: a cool, detached look with a faint knowing smirk, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, one hand pushing up her glasses. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### なーちゃん（七海 夏希・20）

- 攻略対象・ジャンブレ好きの嘘つき
- イメージカラー：向日葵の黄色
- ワンポイント：左手首の病院のリストバンド（本人は「フェスの」と嘘をつく）
- 色白なのは病気のさりげない伏線。顔色が悪く見えすぎると最初から重くなるので、明るさ優先で出方を見て調整する。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Cute and feminine: long eyelashes, a small nose and mouth, a soft blush on the cheeks.

Full-body standing illustration of an original visual novel character, facing the viewer, leaning forward energetically and holding out her fist toward the viewer as if challenging them to rock-paper-scissors.

Character: a cheerful, adorable 20-year-old woman who loves rock-paper-scissors more than anything and is always grinning. Fluffy light brown hair in a messy side ponytail tied with a big yellow scrunchie, with a few sunflower hair clips. Big, lively amber eyes with sparkling highlights and a mischievous grin showing a small fang. Cute summer street fashion: a bright yellow oversized T-shirt with a small rock-paper-scissors hand print, tied at the waist, a denim overall skirt with one strap hanging loose, white socks with yellow lines, and colorful sneakers. A thin white plastic ID wristband, like the ones used in hospitals, on her left wrist. A delicate, fair complexion.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**入院着：病室の場面。通常の立ち絵を貼って（hospital_normal）**

```
Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown side ponytail with the big yellow scrunchie, body proportions, art style, and full-body framing at the same size. Remove the sunflower hair clips. Change only her outfit to a hospital patient's clothes: a loose light-blue pajama-style hospital gown top and matching pants with a faint check pattern, a pale-yellow knitted cardigan draped over her shoulders, and simple white hospital slippers. Keep the thin white plastic hospital wristband on her left wrist. Change the pose to standing with her hands behind her back, leaning forward a little with a cheeky grin, as if nothing were wrong. A slightly paler complexion, but still bright and cute, not sickly. Plain solid light gray background.
```

**入院着：笑顔（hospital_smile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and no sunflower clips; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a small peace sign (scissors) beside her face. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**入院着：真剣（hospital_serious）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and no sunflower clips; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding out her fist toward the viewer as a challenge, ready to play rock-paper-scissors. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

**入院着：泣き笑い（hospital_tearsmile）**

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and no sunflower clips; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: crying, but smiling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: wiping tears with the back of one hand, the other hand making a small peace sign. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: thrusting a big peace sign (scissors) toward the viewer, leaning forward. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 照れ（blush）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her head, laughing it off. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both fists pushed down by her sides, leaning forward, feet planted firmly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 悲しみ（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her left wrist with the hospital wristband in her right hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms raised in surprise, standing on her toes. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding out her fist toward the viewer as a challenge, ready to play rock-paper-scissors. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 困り（troubled）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands behind her back, rocking on her heels, eyes darting away as if caught in a lie. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 目を閉じた笑顔（eyesclosed）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms spread wide, standing happily. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 泣き笑い（tearsmile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big yellow scrunchie and sunflower clips; small fang; yellow T-shirt with a rock-paper-scissors print; denim overall skirt; white hospital wristband on her left wrist. Change only her facial expression to: crying, but smiling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: wiping tears with the back of one hand, the other hand making a small peace sign. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### 主人公（（名前はプレイヤーが決める）・20）

- 主人公・振られたばかりの大学生
- イメージカラー：ネイビーと黒
- ワンポイント：目が完全に隠れるほど長い前髪（目は絶対に見せない）
- ギャルゲーの主人公らしく、目は前髪で隠す。基本はクールでかっこいい。照れ顔はヒロインの前だけの差分。目が見えたら「Make the bangs longer so his eyes are completely hidden.」と送る。ちびキャラがグーなのは「最初は絶対グー」のクセから。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing in a relaxed, cool stance with his weight on one leg, one hand in his pants pocket and the other hanging loosely, his body turned slightly to the side, his face toward the viewer.

Character: a handsome, cool 20-year-old university student, the protagonist of a Japanese dating sim. Quiet and composed; he rarely shows his feelings. Sleek, slightly messy jet-black hair with long, heavy bangs that completely cover his eyes, so his eyes are never visible; a clean, sharp jawline and a calm, neutral mouth with the faintest hint of a smile. Tall and slim. Simple but stylish summer fashion: an open dark navy short-sleeve shirt over a plain white T-shirt, a thin silver chain necklace, black slim-fit pants, and clean white low-top sneakers. A black wristwatch.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**後ろ姿：イベントCGに貼る用（back）**

```
Same character, same outfit and art style, seen from behind at a slight angle, standing with his right fist clenched at his side, facing an unseen opponent.
```

表情差分:

- ふっと笑う（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: jet-black hair with long, heavy bangs that completely cover his eyes (never show his eyes); open dark navy short-sleeve shirt over a white T-shirt; thin silver chain; black pants; white sneakers; black wristwatch. Change only his facial expression to: a small, cool half-smile; his eyes stay hidden by his bangs, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand in his pants pocket, the other hand raised in a casual wave. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ショック（shock）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: jet-black hair with long, heavy bangs that completely cover his eyes (never show his eyes); open dark navy short-sleeve shirt over a white T-shirt; thin silver chain; black pants; white sneakers; black wristwatch. Change only his facial expression to: shocked, mouth hanging open; his eyes stay hidden by his bangs, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: frozen stiffly with both hands half-raised, shoulders hunched, a big drop of sweat on his temple. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### しゃる（朝倉 灯（ともる）・20）

- 攻略対象外・主人公の挑戦を撮る配信者
- イメージカラー：オレンジ
- ワンポイント：使った形跡のないエプロン（料理をしない）

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, facing the viewer, cheerfully waving with one hand and holding a smartphone in the other as if filming himself.

Character: a cheerful, puppy-like 20-year-old man who runs a tiny video channel and is always upbeat. Fluffy orange-brown hair with his bangs pinned back by two colorful hair clips, bright round orange eyes, and a wide, energetic smile. Playful streamer-style street fashion: an oversized white graphic T-shirt, a loose orange overshirt with rolled-up sleeves, baggy denim pants, and colorful high-top sneakers. A spotless orange cooking apron on top that looks like it has never been used, and a small clip-on microphone on the collar.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: a wide, energetic smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding his smartphone up as if filming, other hand waving big. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: surprised, eyes wide open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: nearly dropping his smartphone, fumbling to catch it. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 寂しい笑顔（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: a sad smile, looking down, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: looking down at his smartphone screen, the other hand gripping the edge of his apron. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### フライ（早瀬 翔（仮）・24）

- 攻略対象外・峠の走り屋（裏ボスに繋がるキーマン）
- イメージカラー：赤
- ワンポイント：レーシングジャケットと、くるくる回す車のキー
- 見た目は仮。ヒロイン時代の女性版のプロンプトは DevTools/OnHold/fly/ にある。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, leaning back against an invisible car with his arms loosely crossed, a car key dangling from one finger, grinning confidently at the viewer.

Character: a cool, good-looking 24-year-old man, the fastest street racer on the city's mountain pass, cocky and loud-mouthed but kind-hearted. Spiky dark red-brown hair swept back, sharp red eyes, and a bold grin showing his teeth. A black racing jacket with red stripes worn open over a white T-shirt, black slim cargo pants, fingerless driving gloves, and chunky black boots. A small silver earring.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- ニヤリ（smirk）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: swept-back red-brown hair; red eyes; small silver earring; black racing jacket with red stripes; fingerless gloves. Change only his facial expression to: a cocky grin, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pointing his thumb at himself proudly, car key dangling from his other hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: swept-back red-brown hair; red eyes; small silver earring; black racing jacket with red stripes; fingerless gloves. Change only his facial expression to: terrified, eyes wide, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: stepping back with arms flailing, the car key flying from his hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 冷や汗（見なかったことに）（sweat）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: swept-back red-brown hair; red eyes; small silver earring; black racing jacket with red stripes; fingerless gloves. Change only his facial expression to: a stiff, blank face, cold sweat, pretending nothing happened, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: standing stiffly with both hands raised slightly, looking away to the side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### ワフワフさん（犬飼 善三（中の人）・50）

- 攻略対象外・着ぐるみの怪しいおじさん（裏ボスへの導線）
- イメージカラー：くすんだ茶色
- ワンポイント：少し古びて毛玉だらけの、たぬきの着ぐるみ。子どもにだけ配る赤い風船
- 着ぐるみなので表情は変わらない。表情差分はポーズで出す。実在のマスコットに似ないよう、毎回確かめる。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Not chibi, not semi-realistic.

Full-body illustration of an original visual novel character, standing in a slightly stiff pose, holding a bunch of red balloons in one paw and waving with the other.

Character: an original, slightly shabby homemade-looking mascot costume of a round, chubby tanuki (Japanese raccoon dog). Warm brown fur with a dark brown mask around the eyes, a cream-colored round belly, small round ears, and a big fluffy striped tail. Clearly old and well-worn: the fur has gone dull, matted and pilled, a few visible seams and a small mended patch, slightly faded colors. Big round black eyes with a fixed, unreadable stare, and a small red bow tie. It looks cute from far away and a little unsettling up close. An original design, not based on or resembling any existing mascot, anime, or video game tanuki character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

**中の人：面会室の一枚絵に貼る用（inner）**

```
The man who wears the costume, without it: a short, gentle-looking man in his 50s with thinning hair, sweat-damp hair stuck to his forehead, a plain gray T-shirt, sitting tired and sad on a metal chair. Same anime art style.
```


#### ヤンキー（（名前なし）・19）

- 対戦相手・チュートリアルの相手
- イメージカラー：赤紫
- ワンポイント：きっちり固めたリーゼント

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing with a swagger, leaning forward and glaring at the viewer, one fist raised.

Character: a 19-year-old delinquent from the neighborhood, more comical and lovable than scary. A tall, glossy pompadour hairstyle, thin eyebrows, sharp but youthful eyes, and a toothpick in his mouth. A long, embroidered dark purple school-style jacket with dragon and flower embroidery (pictures only, no kanji or letters) worn open over a white undershirt, baggy pants, and sandals. An original design, not resembling any famous anime or manga character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: tall glossy pompadour; thin eyebrows; toothpick in his mouth; open embroidered dark purple jacket over a white undershirt; baggy pants; sandals. Change only his facial expression to: furious, teeth bared, the toothpick clenched in his teeth, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning forward and pointing at the viewer, other fist clenched at his side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ニヤリ（grin）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: tall glossy pompadour; thin eyebrows; toothpick in his mouth; open embroidered dark purple jacket over a white undershirt; baggy pants; sandals. Change only his facial expression to: a cocky, confident grin with the toothpick tilted up, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, chin raised, leaning back with his weight on one leg. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### RSPチャンピオン（（名前は未定）・28）

- 対戦相手・決勝の王者（4日目の駅前カップに飛び入りしてくる）
- イメージカラー：黒と金
- ワンポイント：黒地に金のラインのジャージ。手首に古いテーピング
- 見た目は仮。違ったら言ってもらえれば直す。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing still with arms crossed, looking down at the viewer with calm, cold confidence.

Character: a handsome 28-year-old reigning rock-paper-scissors champion with an intimidating, quiet presence, like a rival character in a sports anime. Slicked-back dark hair with a few loose strands, sharp narrow golden eyes, a thin scar on his chin. A black track jacket with gold lines, zipped halfway, black pants, and old athletic tape wrapped around his right wrist.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- わずかに笑う（calm）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: slicked-back dark hair; sharp narrow golden eyes; thin scar on the chin; black track jacket with gold lines zipped halfway; old athletic tape on the right wrist. Change only his facial expression to: a thin, almost invisible smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms still crossed, chin slightly raised. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 冷たい目（cold）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: slicked-back dark hair; sharp narrow golden eyes; thin scar on the chin; black track jacket with gold lines zipped halfway; old athletic tape on the right wrist. Change only his facial expression to: cold, sharp eyes, no smile at all, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms uncrossed, one hand slowly raised in front of him as if about to throw a hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### 宇宙人（（裏ボス））

- 裏ボス・ジャンケンの発祥者を名乗る
- イメージカラー：青白い光
- ワンポイント：たくさんの触手のうち3本の先が、グー・チョキ・パーの形の小さな手になっている
- 人型だと気持ち悪く見えるので、タコ・クラゲのような姿にしている。人の体が出たら「No human body.」と送る。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Not chibi, not semi-realistic. This is not a human character; do not give it a human body.

Full-body illustration of an original visual novel character, floating in the air with its tentacles spread out in a wide circle, facing the viewer.

Character: an original, non-humanoid alien shaped like a floating octopus or jellyfish. A big, round, smooth dome head that glows a soft blue-white from inside, with three large black glossy eyes in a row and no mouth. Below the head, many long, wavy, semi-transparent tentacles that fade to violet at the tips. Three of the tentacles end in small, smooth hands: one is clenched as rock, one makes a scissors V sign, and one is an open paper palm. A thin metallic ring floats around its head like a halo. Strange and a little eerie, but also a bit cute and comical, not gross. No human body, no human limbs. Not based on any existing alien character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```


#### あき（秋山 誠・20）

- 攻略対象外・主人公の幼なじみで相棒（解説役）
- イメージカラー：カーキ
- ワンポイント：付箋だらけのボロボロのノート（ジャンブレのデータ帳）
- ノートは、試合前に相手のクセを教えてくれる解説役のしるし。主人公より少し目立たない程度に。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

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

#### エドガー（（ジャンク屋の店主）・41）

- 攻略対象外・デンキ街のジャンク屋の店主（宇宙人への対抗手段をくれる）
- イメージカラー：ネオングリーンとさび色
- ワンポイント：ネオングリーンのモヒカンと、両腕にじゃらじゃら巻いた分解途中のスマートウォッチ
- どこの国の人かは決めない（見た目で国籍を決めつけない）。2026-12-06：おじいさんすぎて地味だったので、40歳くらいの濃いキャラにした。UFOとガジェットのオタク。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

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

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Child proportions: a small elementary-school child about 7 years old, about 4.5 heads tall. Not chibi, not semi-realistic. Cute and feminine: long eyelashes, a small nose and mouth, a soft blush on the cheeks.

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
- ワンポイント：仕立てのいい濃紺のスーツと、襟の小さな星のピンバッジ
- バトルのちびキャラは、洗脳されている姿（目が青く光る）。立ち絵の「うつろ（blank）」も目が青く光る。2026-12-06：くたびれたおじさんから、かっこいいエリート若社長に変えた。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing confidently with one hand in his trouser pocket, the other hand lightly adjusting his cuff so that a sleek black smartwatch shows on his wrist, giving the viewer a calm, charming smile.

Character: a cool, handsome 32-year-old elite young company president, the founder of a fast-growing local smartwatch maker, like the stylish young CEO in a TV drama. Neatly styled glossy black hair with a clean side part and a few loose strands over the forehead, sharp but gentle deep-indigo eyes, a clean-shaven, refined face. No glasses. A perfectly tailored dark navy three-piece suit with a crisp white shirt and a slim silver-gray tie, a tiny silver star-shaped pin on his lapel (he loves stargazing), polished black leather shoes, and a sleek black smartwatch on his left wrist. Smart, charismatic and a little mysterious, but not evil-looking. An original design, not resembling any famous anime character or real person.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 笑顔（星の話）（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy black hair with a clean side part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: a warm, boyish smile, as if talking about his favorite hobby, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pointing up at the sky with one finger, his suit jacket unbuttoned. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- さみしい（sad）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy black hair with a clean side part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: a sad, apologetic smile, eyes downcast, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: head bowed slightly, hands folded in front of him. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- うつろ（洗脳）（blank）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy black hair with a clean side part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: an empty, expressionless face, his eyes glowing a faint, eerie blue, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: standing perfectly straight, arms hanging stiffly at his sides, the watch on his wrist glowing blue. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### ジャン王子（王寺 煌（おうじ きらめき）・22）

- 対戦相手・本戦1回戦（黄色い声援のアイドル王子。ネタ枠）
- イメージカラー：白と金
- ワンポイント：白いジャケットと、口にくわえた赤いバラ
- ネタ寄り。キラキラはやりすぎくらいでいい。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, a dramatic, over-the-top princely pose: one hand on his chest, the other hand flung out to the side, chin up, holding a single red rose between his teeth, winking at the viewer.

Character: a dazzling, self-absorbed 22-year-old 'prince' of the rock-paper-scissors world who is treated like a pop idol, slightly comical. Silky, wavy platinum-blond hair with a sparkle, long eyelashes, bright violet eyes, a perfect smile. A white double-breasted jacket with gold buttons, gold epaulettes and gold trim (stage costume, not a real military uniform), a pale pink scarf, white slim pants and white boots, and white gloves. Small sparkles around him. An original design, not resembling any famous anime character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- キラキラ笑顔（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: wavy platinum-blond hair; violet eyes; white double-breasted jacket with gold buttons, epaulettes and trim; pale pink scarf; white gloves; white boots; one red rose. Change only his facial expression to: a dazzling, confident smile with sparkles, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: running a hand through his hair, rose in the other hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ウインク（wink）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: wavy platinum-blond hair; violet eyes; white double-breasted jacket with gold buttons, epaulettes and trim; pale pink scarf; white gloves; white boots; one red rose. Change only his facial expression to: a playful wink and a smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: blowing a kiss toward the viewer with one hand, the rose held in the other. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### 数見（数見 理（かずみ おさむ）・26）

- 対戦相手・準決勝（手を「数える」理系の大学院生）
- イメージカラー：白と青緑
- ワンポイント：白衣と、手にしたタブレット

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing straight, holding a tablet in one hand and pushing his glasses up with the middle finger of the other hand, looking at the viewer calmly.

Character: a calm, analytical 26-year-old science graduate student who wins rock-paper-scissors with statistics. Neat short dark hair with a slightly messy cowlick, sharp but tired teal eyes, thin rectangular glasses. A white lab coat worn open over a dark teal turtleneck, gray slacks, and plain sneakers. A tablet in one hand whose screen shows only abstract bar graphs and dots (no text or numbers). Quiet and intelligent, a little cold but not evil. An original design, not resembling any famous anime character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 小さく笑う（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neat short dark hair with a cowlick; teal eyes; thin rectangular glasses; open white lab coat over a dark teal turtleneck; a tablet. Change only his facial expression to: a faint, satisfied smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: glancing at his tablet, one hand on his chin. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 驚き（計算が外れた）（surprised）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neat short dark hair with a cowlick; teal eyes; thin rectangular glasses; open white lab coat over a dark teal turtleneck; a tablet. Change only his facial expression to: surprised, eyes wide behind his glasses, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: nearly dropping his tablet, glasses slipping down his nose. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 真剣（serious）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neat short dark hair with a cowlick; teal eyes; thin rectangular glasses; open white lab coat over a dark teal turtleneck; a tablet. Change only his facial expression to: serious and sharp, focused on the viewer, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: tablet lowered, pointing at the viewer with the stylus. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### ご主人様（富豪）（鳳 麗司（おおとり れいじ）（仮）・28）

- 攻略対象外・めあを住み込みのメイドにしている、貴族気取りの若い富豪。犬が大好き
- イメージカラー：黒とワインレッド
- ワンポイント：宝石を鑑定するルーペ（人も「品定め」する目）
- めあの話の「ご主人様」。貴族気取りの日本の若い富豪（20代後半）。人もコレクションとして扱うが、犬にだけは別人のように優しい（2026-12-07 本人）。ジャン王子（白と金・金髪）や小山（紺のスーツ・黒髪の七三）と並べて見分けがつくか確かめる。暴力の場面は描かない。ちびキャラは山場のジャンブレの勝負で使う

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing elegantly with his weight on one leg, one gloved hand in his trouser pocket, the other hand holding a small jeweler's loupe up near one eye, looking at the viewer as if appraising an object.

Character: a strikingly handsome, wealthy young heir in his late 20s and an eccentric collector who treats people like items in his collection. Tall and slim. Glossy black hair, a little long, swept back with a few loose strands falling over his forehead and tied in a short low ponytail. Sharp, cool pale-gray eyes and a polite, charming smile that never reaches his eyes; elegant, magnetic and quietly unsettling. A tailored black three-piece suit with a dark wine-red waistcoat, a gold pocket-watch chain, a black silk cravat with a small wine-red jewel pin, white gloves, polished black shoes, and a long black coat draped over his shoulders like a cape. An original design, not resembling any famous anime or manga character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 薄笑い（smile）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy swept-back black hair with a few loose strands and a short low ponytail; pale-gray eyes; black three-piece suit with a dark wine-red waistcoat; gold pocket-watch chain; black cravat with a wine-red jewel pin; white gloves; long black coat over his shoulders. Change only his facial expression to: a thin, polite smile that does not reach his eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on his chest in a slight, theatrical bow, the loupe dangling from a gold chain in the other hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- 冷たい（cold）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy swept-back black hair with a few loose strands and a short low ponytail; pale-gray eyes; black three-piece suit with a dark wine-red waistcoat; gold pocket-watch chain; black cravat with a wine-red jewel pin; white gloves; long black coat over his shoulders. Change only his facial expression to: cold, emotionless eyes looking down at the viewer, no smile at all, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: slowly pulling on one white glove, chin raised. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### すず（すず（しゃるの犬・シュナウザー））

- 攻略対象外・しゃるの飼い犬。めあを連れ出す作戦で、ご主人様を屋敷の外へおびき出す
- イメージカラー：灰色
- ワンポイント：もじゃもじゃの眉毛とひげの、ぽかんとしたおじいちゃん顔
- 2026-12-07 本人：しゃるの犬。シュナウザーのすずちゃん。だいぶポンコツな、愛らしい間抜けなおじいちゃんの顔。ご主人様が思わずなでに出てくる。立ち絵だけ（ちびキャラは要らない）

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Not chibi, not semi-realistic. This is not a human character; do not give it a human body.

Full-body illustration of an original visual novel character, sitting on the ground facing the viewer, head tilted slightly, mouth a little open, looking up blankly.

Character: an original pet dog: an elderly miniature schnauzer with salt-and-pepper gray fur. Huge, bushy white eyebrows that droop over its eyes and a long, shaggy white beard and mustache, which make it look like a dopey, lovable old grandpa. Small, round, sleepy black eyes half hidden under the eyebrows, a slightly crooked expression with the tip of its pink tongue sticking out, one ear flopped a little differently from the other. A plain orange collar with a small round silver tag (no letters). Clumsy, goofy and endearing, a bit of a 'ponkotsu' face, but clearly well loved and well groomed. A real dog, not anthropomorphic: four legs, no clothes, no human pose. Not based on any famous dog character or mascot.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```


#### 厄介オタ（（名前なし）・27）

- 対戦相手・るんのライブの厄介なファン
- イメージカラー：パステルブルー
- ワンポイント：水色のペンライト1本（指のあいだにはさまず、拳で握って持つ）
- るんのルートで、グッズ売り場の帰りに絡んでくる相手（バトルあり）。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing with his feet apart, his right fist raised to shoulder height holding the single glow stick upright, his left hand on his hip, grinning smugly at the viewer.

Character: a pushy, self-important idol superfan in his late 20s, comical rather than creepy. Messy hair under a pastel-blue bandana, round glasses, a smug grin. A pastel-blue happi coat with only star patterns (no letters) over a T-shirt covered in round pin badges that show only stars and hearts, cargo pants, and a bulging backpack with rolled-up posters sticking out. He holds exactly one light-blue glow stick: a simple straight glowing light-blue tube with a short plain black handle, gripped by the handle in his closed right fist like a torch, all four fingers wrapped around the handle and the thumb on top, the glowing tube pointing straight up. Only one glow stick in the whole picture, nothing held between his fingers, no other glow sticks in his backpack or pockets. An original design, not making fun of any real person or group.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

表情差分:

- 怒り（angry）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: messy hair under a pastel-blue bandana; round glasses; pastel-blue happi coat with star patterns; T-shirt with star and heart pin badges; cargo pants; backpack with posters; exactly one light-blue glow stick with a short black handle, always gripped in a closed fist by the handle, never held between the fingers. Change only his facial expression to: red-faced and indignant, shouting, glasses glinting, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: stamping one foot, thrusting the single glow stick at the viewer like a sword, still gripped in his right fist by its black handle, left hand clenched in a fist. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`
- ニヤリ（grin）：`Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: messy hair under a pastel-blue bandana; round glasses; pastel-blue happi coat with star patterns; T-shirt with star and heart pin badges; cargo pants; backpack with posters; exactly one light-blue glow stick with a short black handle, always gripped in a closed fist by the handle, never held between the fingers. Change only his facial expression to: a smug, know-it-all grin, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: left hand resting on his hip, right fist holding the single glow stick by its handle and resting it on his right shoulder, chin slightly raised; both hands stay away from his face and glasses. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.`

#### 店員（（名前なし）・24）

- 攻略対象外・ファミレスの店員
- イメージカラー：オレンジ
- ワンポイント：注文用の端末
- 井上が来なくなったときに、ファミレスで話を聞く相手。

```
Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.

Japanese anime-style character illustration in the style of a modern Japanese dating sim (bishoujo game). Attractive, appealing character design. Large, expressive eyes with detailed, colorful irises and bright sparkling highlights. Clean, fine lineart. Cel shading with soft shadows and subtle highlights on the hair and eyes; no painterly texture. Bright, saturated colors. Slender, youthful adult proportions, about 6 heads tall. Not chibi, not semi-realistic. Cute and feminine: long eyelashes, a small nose and mouth, a soft blush on the cheeks.

Full-body standing illustration of an original visual novel character, standing politely, holding an order tablet against her chest with both hands, a friendly customer-service smile.

Character: a friendly 24-year-old family-restaurant server. Brown hair tied in a neat low bun, warm brown eyes. An original restaurant uniform: a white short-sleeve blouse, an orange apron with no logo, a black skirt, black shoes, and a small blank name badge. Ordinary and approachable.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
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

#### 夏祭り（夜・35日目）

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
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: a cheeky elementary-school boy in a cap, tank top, shorts and sneakers, with a bandage on his knee. Energetic pose thrusting their clenched fist forward, as if throwing "rock" in rock-paper-scissors.
```

ファイル名：Characters/street_kid/street_kid_chibi.png

##### 昼休みのサラリーマン

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: a tired office worker in his 30s in a white shirt and loosened tie, holding a convenience-store rice ball. Energetic pose thrusting their open palm forward, as if throwing "paper" in rock-paper-scissors.
```

ファイル名：Characters/street_salaryman/street_salaryman_chibi.png

##### 商店街のおばちゃん

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: a lively middle-aged shopkeeper woman with permed hair, an apron and a shopping bag full of leeks. Energetic pose thrusting their open palm forward, as if throwing "paper" in rock-paper-scissors.
```

ファイル名：Characters/street_obachan/street_obachan_chibi.png

##### 暇な大学生

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: a sleepy university student with bed hair, a hoodie, shorts and slides, holding a smartphone. Energetic pose thrusting a V sign with their index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors.
```

ファイル名：Characters/street_student/street_student_chibi.png

##### 広場の常連

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: a cheerful regular of the plaza in his 40s with a towel around his neck, a polo shirt and a fishing hat. Energetic pose thrusting their clenched fist forward, as if throwing "rock" in rock-paper-scissors.
```

ファイル名：Characters/street_regular/street_regular_chibi.png

##### ストリートの勝負師

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: a sly street gambler in sunglasses and a flashy aloha shirt, with a toothpick and gold chain. Energetic pose thrusting a V sign with their index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors.
```

ファイル名：Characters/street_gambler/street_gambler_chibi.png

##### 元選手のおじさん

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: a burly former pro player in his 50s with a gray crew cut, an old faded team jacket and taped fingers. Energetic pose thrusting their clenched fist forward, as if throwing "rock" in rock-paper-scissors.
```

ファイル名：Characters/street_veteran/street_veteran_chibi.png

##### 賭けジャンブレの猛者

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: an intimidating hustler with a scarred eyebrow, a black leather jacket and many rings. Energetic pose thrusting their open palm forward, as if throwing "paper" in rock-paper-scissors.
```

ファイル名：Characters/street_hustler/street_hustler_chibi.png

##### 謎の老人

貼るもの：主人公のちびキャラ（player_chibi）

```
Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, plain white background. No text, letters or logos anywhere. The character: a small, mysterious old man with a long white beard, a cane and a plain gray yukata, eyes closed and smiling. Energetic pose thrusting a V sign with their index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors.
```

ファイル名：Characters/street_oldman/street_oldman_chibi.png。ちびキャラが無くても、通常の立ち絵があればそれが出る

#### 演出用（場面転換・日付）

##### 主人公のちびキャラ（走る・2コマ目）

貼るもの：走るちびの1コマ目（player_run1）

```
The attached image is one frame of a running animation of this chibi character, dashing to the right. Draw the other frame of the same run: the same character, same size, same scale, same head position and same side view, but with the arms and legs swapped. In this frame the LEFT leg is forward and the RIGHT leg pushes off behind, the RIGHT arm swings forward and the LEFT arm swings back. The pose must clearly differ from the attached frame; everything else stays identical: outfit, hair (long bangs still hide the eyes), wristwatch, colors and line style. Only one image. No speed lines, no dust, no shadow on the floor. Plain white background. No text.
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

#### イベントCG（物語の山場）

##### プロローグ（雨に打たれる主人公と、去っていく彼女）

貼るもの：主人公の通常の立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

Scene: a pedestrian crossing under an elevated train line in the electric-town district of Hoshimi, at dusk on the last day before summer vacation, in a sudden heavy summer downpour. The wet asphalt reflects blurred pink and cyan neon from billboards that show only abstract shapes, and the traffic lights glow red. The rain has emptied the usually crowded street: nobody else is there except the two of them.

A wide cinematic shot of the moment right after the hero has been dumped. On the left side, the hero from the attached image stands still in the rain, seen from behind at a three-quarter angle: no umbrella, completely soaked, his black hair and navy shirt dripping and clinging to him, shoulders slightly dropped, head tilted down, arms hanging at his sides, his right hand still loosely clenched in a fist. His eyes are not visible. On the right side, a few steps away, his girlfriend is walking away from him toward the far side of the crossing: a slim young woman in a white short-sleeved blouse, a long pale-gray pleated skirt and white sneakers, holding a large dark navy umbrella low over her head, so that her head, face and hair are always completely hidden by the umbrella. She glances back at him over her shoulder as she leaves, but the tilted umbrella keeps her face completely hidden; only the turn of her shoulder shows that she is looking back. Lots of empty rainy space between them to show the distance.

Keep the bottom quarter of the picture simple (wet road and reflections only), because a dialogue box will be placed there. Cold blue-gray tones with small spots of neon color. Melancholic and quiet, like the breakup scene of a TV drama.

No text, letters, logos or user interface anywhere. 16:9.
```

名前を決めた直後のプロローグ。この一枚絵の上で、振られるやり取りを文字だけで流してから、暗転して夜のデンキ街であきの場面。元カノは頭と髪を傘でいつも隠す（顔を見せない。誰なのかを決めないため）。右手のこぶしは「最初は絶対グー」のクセ（グーを出して負けた）の小ネタ。元カノの顔や髪が見えたら「Her face and hair must be completely hidden by the umbrella.」、主人公の目が見えたら「His eyes must not be visible.」と送る。ファイル名：Backgrounds/prologue_rain.png（会話がこの名前で使っている）

##### るんの正体が明かされる（ライブ）

貼るもの：るんの立ち絵 ＋ るいの立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

A small underground live stage. A sudden gust from a stage fan blows the twin-tail wig off the idol from the attached image in the middle of a song, revealing short black hair. Frozen moment, the crowd's lightsticks stopped in the air, pastel blue and pink stage lights.
```

##### ワフワフさんと子どもたち

貼るもの：ワフワフさんの立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

A hot summer afternoon on the main street of an Akihabara-like electric town. The shabby mascot from the attached image hands red balloons to a crowd of happy children, while in the foreground the hero's hand reaches out and is ignored. Heat haze, bright sunlight.
```

##### 路地裏のたぬき（目が青く光る）

貼るもの：ワフワフさんの立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

Night in a narrow back alley of an Akihabara-like electric town. The shabby tanuki mascot costume from the attached image crouches at the back door of an electronics shop, holding stolen circuit boards, and slowly turns its head toward the viewer; its eyes glow an eerie blue. Neon light spills in from the main street. Creepy, but a little sad.
```

メイドカフェで張り込んだ夜（ev_tanuki_stakeout）。この絵のあと、たぬきとバトル。ファイル名：Backgrounds/cg_tanuki_alley.png

##### 逮捕のニュース

貼るもの：ワフワフさんの立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

A small TV screen in a convenience store showing a news report: a mascot costume being pushed into a police car at night, red lights flashing, and a caption bar at the bottom. The TV is the focus, the shop blurred around it.
```

##### 面会室の中の人

貼るもの：ワフワフさんの「中の人」

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

An ordinary, slightly old visiting room in a Japanese police station with flat pale mint-green walls, in the morning. Behind a wide glass window in a silver aluminum frame, with a small round speaking hole, sits the tired man from the attached image, the person inside the mascot costume, looking down sadly. The reflection of the hero is faint on the glass.
```

##### 峠のアンテナ

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

Night at the far end of a mountain pass. The hero, seen from behind with a flashlight, discovers a crooked homemade antenna built from electronic parts, pointing at the starry sky. A tiny screen at its base shows the number "59".
```

##### 峠の上の小山（59日目の夜）

貼るもの：小山の「うつろ（blank）」

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

The summit of a mountain pass at night, the lights of a huge city spread far below. The tired middle-aged man in a worn navy suit from the attached image stands alone in a small clearing, looking up at the starry sky; the smartwatch on his wrist and his empty eyes glow an eerie blue, and a pale light gathers above the mountaintop. Seen from a little behind and to the side, as if the hero has secretly followed him.
```

ファイル名：Backgrounds/cg_koyama_touge.png

##### 宇宙人襲来（59日目の夜）

貼るもの：宇宙人の立ち絵 ＋ あきの立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

The night before the grand final. The sky over a big Japanese city glows an impossible blue, and the octopus-like alien from the attached image descends slowly, its glowing tentacles trailing, three of them ending in rock, scissors and paper hands. The hero and the hero's best friend, a friendly young man with messy light brown hair and a pen behind one ear, in an open khaki shirt look up from the street, stunned.
```

##### 駅前カップに王者が飛び入り（4日目）

貼るもの：RSPチャンピオンの立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

Sunday morning in a station-front plaza in a big Japanese city. A small, homemade tournament stage with a hand-painted banner showing only abstract shapes and a few folding chairs. The reigning champion from the attached image steps onto the little stage with his arms crossed, and the small crowd of locals turns in shock. In the foreground, seen from behind, the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants and the hero's best friend, a friendly young man with messy light brown hair and a pen behind one ear, in an open khaki shirt freeze.
```

最初の日曜の強制イベント。ここで負けて「決勝であいつに勝つ」が目標になる。ファイル名：Backgrounds/cg_champion_cup.png

##### ジャン王子の入場（本戦1回戦）

貼るもの：ジャン王子の立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

A big indoor tournament arena. Pink smoke and spotlights; the dazzling prince character from the attached image walks down the runway holding a red rose in his teeth, blowing a kiss, while the audience screams, waving pink paper fans (uchiwa) and glow sticks. The fans show only hearts and abstract shapes, no letters. Comical and over the top.
```

ネタ枠。会場の9割が王子のファン。ファイル名：Backgrounds/cg_prince_entrance.png

##### 決勝に井上が上がってくる

貼るもの：井上の「メガネを外す」

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

A huge tournament stage under spotlights. The young woman from the attached image walks up the steps onto the stage, taking off her black-rimmed glasses with one hand, eyes fixed on the viewer. The crowd is a blur of light behind her.
```

##### 井上の告白（決勝のあと）

貼るもの：井上の「メガネを外す」

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

Behind the tournament arena after the award ceremony, late summer evening. The young woman from the attached image, without glasses, leans on a railing and looks back at the viewer with a small, shy smile. Soft orange light.
```

##### 恋人になった瞬間

貼るもの：その子の立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

The moment two characters become a couple: the character from the attached image, blushing, under soft summer evening light, with an elegant banner "恋人になった" and a gentle glow.
```

##### エンディング

貼るもの：その子の立ち絵

```
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

Ending illustration: a late-summer evening, the hero and the character from the attached image walking side by side seen from behind on a riverside path at sunset. Small text at the bottom: "9/29 — 夏の終わり".
```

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
Anime visual novel event illustration in the style of a modern Japanese dating sim. Anime-film-style background with realistic lighting; attractive, appealing characters with large expressive eyes, clean fine lineart and cel shading with soft highlights. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Cinematic composition. 16:9.

Wide panoramic background with no text and no characters: a busy district of a big Japanese city on a summer evening, elevated train tracks, a station plaza with a small stage, and the neon glow of an Akihabara-like electric town.
```

#### アーツの絵（グー）：背景は真っ白で作る（あとで透明にする）・何も貼らない・画角は全部ちがう

##### ラピッドブロウ（グー・メイン・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: a jab so fast that dozens of crimson afterimage fists overlap in a fan around the real fist, red speed streaks everywhere. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: extreme close front view with fisheye-like foreshortening: his fist flies straight at the viewer and is huge in the foreground, his body small behind it. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：正面のアップ。拳がこちらへ飛んでくる（魚眼っぽく拳が大きい）。ファイル名：UI/Arts/art_rapid_blow.png

##### ツインブロウ（グー・メイン・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: a one-two combo: the left jab is snapping back while the right straight punch shoots out; a ring of red fire circles each fist. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: strict side view (profile), full body from head to feet, both arms stretched along one horizontal line. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真横（横顔）。2つの拳が横一列。ファイル名：UI/Arts/art_twin_blow.png

##### サンライズナックル（グー・メイン・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: a rising sun of orange light blazes inside his clenched fist and a pillar of orange-gold light shoots upward from it. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: worm's-eye view from directly below his fist, which is thrust straight up toward the top of the picture. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真下からのあおり。突き上げた拳の後ろに太陽。ファイル名：UI/Arts/art_sunrise_knuckle.png

##### フロストジャブ（グー・メイン・水色）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: his jab lands on the rival's raised forearm, and from the point of impact ice spreads over the rival's arm with bursts of icy blue mist. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are light icy blue and cyan (a clear, saturated light blue, never white); this color dominates the picture.

Camera: over the rival's shoulder: the rival's back and shoulder are large in the near foreground, cut off at the bottom edge, and the hero faces the viewer. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：相手の肩ごし（相手の背中が手前に大きく）。主人公はこちら向き。ファイル名：UI/Arts/art_frost_jab.png

##### バスターナックル（グー・サブ・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: his punch turns into a gigantic crimson fist of fire, several times bigger than his body, blasting forward and taking up half of the picture. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: full-body wide shot from the front-left at a three-quarter angle. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：斜め前からの全身の引き。炎の拳が絵の半分。ファイル名：UI/Arts/art_buster_knuckle.png

##### ブレイズナックル（グー・サブ・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: his whole arm cracks open like glowing red magma up to the shoulder, burning even himself, as he punches down; a small round patch of shattered ground with radiating red cracks lies under his feet and fades out. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: bird's-eye view looking straight down from directly above his head. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真上から見下ろし。足元に放射状のひび。ファイル名：UI/Arts/art_blaze_knuckle.png

##### リベンジブロウ（グー・サブ・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: he springs up from a crouch that looks like he was about to fall, throwing a rising uppercut; red lightning bolts crackle around his fist and his torn clothes flap. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: ground-level camera at his feet looking up, very low and tilted. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：地面すれすれの低い位置から見上げる。ファイル名：UI/Arts/art_revenge_blow.png

##### アイアンガード（グー・サブ・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: he blocks with both forearms crossed in front of him, his hands making fists, and a large orange shield emblem of glowing steel appears in front of his arms; the rival's fist, coming in from the bottom-left corner, is stopped dead by the shield with orange sparks. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: tight close-up from the front on his crossed forearms; his face is half hidden behind his arms. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：正面のアップ。交差した腕と盾の紋章。ファイル名：UI/Arts/art_iron_guard.png

##### バーニングソウル（グー・サブ・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: he roars with both fists clenched at his sides, and golden-orange fighting spirit erupts from his whole body like a huge bonfire, his hair and shirt blown upward. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: symmetrical front view of his whole body from a slightly low angle. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真正面の全身。少しあおり、左右対称。ファイル名：UI/Arts/art_burning_soul.png

##### グラビティブロウ（グー・サブ・紫）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: a black-violet sphere of gravity forms at the tip of his punch, and the rival's aura is sucked into it as violet streams spiraling inward. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are violet and deep purple; this color dominates the picture.

Camera: high over-the-shoulder view from above and behind his right shoulder, looking down past him. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：右肩の後ろ上から（俯瞰の肩ごし）。ファイル名：UI/Arts/art_gravity_blow.png

##### フォレストブロウ（グー・サブ・緑）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: fresh green leaves and wind whirl around his fist as he punches, and the cuts on his arm glow green and close up. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are emerald green and fresh leaf green; this color dominates the picture.

Camera: medium shot of his upper body from the front-right with the camera tilted about 20 degrees (dutch angle). Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：斜め前の上半身。画面を20度かたむける。ファイル名：UI/Arts/art_forest_blow.png

##### ファイナルインパクト（グー・スペシャル・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: his falling punch becomes a crimson meteor wrapped in fire, trailing a long red tail; huge chunks of broken ground fly up around the impact point below him. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: extreme high-angle view from far above: he dives head-first downward, away from the viewer, with his fist leading. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：はるか上から見下ろし。主人公が下へ急降下。ファイル名：UI/Arts/art_final_impact.png

##### グレイシャルインパクト（グー・スペシャル・水色）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: he punches the ground and a row of giant pale-blue ice pillars bursts up toward the rival, freezing the rival halfway inside the ice. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are light icy blue and cyan (a clear, saturated light blue, never white); this color dominates the picture.

Camera: wide full-body shot from a low side angle. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：低い真横からの全身の引き。氷の柱が並ぶ。ファイル名：UI/Arts/art_glacial_impact.png

##### オーバードライブ（グー・スペシャル・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: his whole body shines like a golden sun with orange flames of light, and a ring of orange-gold energy spins around him. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: extreme low-angle heroic shot from directly in front, looking up at him. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真正面の超あおり（ヒーローの構図）。ファイル名：UI/Arts/art_overdrive.png

##### イクリプスブロウ（グー・スペシャル・紫）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes rock: a tightly clenched fist, and that hand is easy to see. The move: behind them hangs a black sun with a violet ring of fire like a solar eclipse, and the strength of the punched rival flows into the hero's fist as violet light. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are violet and deep purple; this color dominates the picture.

Camera: back view of the hero facing the rival; the rival faces the viewer on the far side. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：主人公の後ろ姿。相手はこちら向き。後ろに黒い日食の輪。ファイル名：UI/Arts/art_eclipse_blow.png

#### アーツの絵（チョキ）：背景は真っ白で作る（あとで透明にする）・何も貼らない・画角は全部ちがう

##### エッジスラッシュ（チョキ・メイン・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: two crimson blades of light extend from his two fingers and leave one long red slash trail straight across the whole picture. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: wide side view, the hero mid-dash from left to right with his whole body in the picture. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真横の引き。駆け抜けた刃の軌跡が横一直線。ファイル名：UI/Arts/art_edge_slash.png

##### ジグザグエッジ（チョキ・メイン・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: a red slash that bends sharply in a zigzag like lightning crackles from his two fingers. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: low angle from the front-right, composition along a strong diagonal. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：右斜め下からのあおり。対角線の構図。ファイル名：UI/Arts/art_zigzag_edge.png

##### ニードルショット（チョキ・メイン・水色）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: dozens of thin icy-blue needles shoot from his fingertips straight toward the viewer. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are light icy blue and cyan (a clear, saturated light blue, never white); this color dominates the picture.

Camera: first-person view through the rival's eyes: the hero stands facing the viewer at mid distance. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：相手の目線（主観）。針がこちらへ飛んでくる。ファイル名：UI/Arts/art_needle_shot.png

##### スピリットカット（チョキ・メイン・紫）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: a translucent violet blade slices only through the violet aura around the rival, not his body; the cut aura scatters like torn violet smoke. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are violet and deep purple; this color dominates the picture.

Camera: high angle from above and in front, about 60 degrees down. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：斜め上前からの俯瞰（60度）。ファイル名：UI/Arts/art_spirit_cut.png

##### バインドスレッド（チョキ・サブ・紫）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: glowing violet threads shoot from his two fingers and spread like a spider web, sewing the rival's arms in mid-air. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are violet and deep purple; this color dominates the picture.

Camera: wide full-body shot of both of them, straight on. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：引きの全身。糸がクモの巣のように広がる。ファイル名：UI/Arts/art_bind_thread.png

##### クロスカッター（チョキ・サブ・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: a cross-shaped crimson slash spins as it flies forward from his crossed two-finger blades. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: straight front view: an X-shaped slash flies at the viewer, the hero behind it at mid distance. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真正面。X の刃がこちらへ。ファイル名：UI/Arts/art_cross_cutter.png

##### フロストバイト（チョキ・サブ・水色）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: where the slash passed, ice crystals spread across the rival's body in a pale-blue line, slowly freezing him. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are light icy blue and cyan (a clear, saturated light blue, never white); this color dominates the picture.

Camera: three-quarter rear view of the hero just after the follow-through, the rival in front of him. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：主人公の斜め後ろ。振り抜いたあと。相手は凍っていく。ファイル名：UI/Arts/art_frostbite.png

##### ミストシザー（チョキ・サブ・水色）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: light-blue mist swirls around the rival, and several translucent phantom copies of the hero appear in the mist with their two-finger blades, confusing the rival. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are light icy blue and cyan (a clear, saturated light blue, never white); this color dominates the picture.

Camera: side view at eye level, mid distance. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：横から。霧の中に幻の主人公が何人も。ファイル名：UI/Arts/art_mist_scissor.png

##### クイックシザー（チョキ・サブ・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: orange afterimages of the hero curve around in an arc behind him as he moves in an instant. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: extreme close-up of his V-sign hand in sharp focus in the near foreground, his body slightly blurred behind it. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：二本指の手を手前に大きくピント、残像が後ろへカーブ。ファイル名：UI/Arts/art_quick_scissor.png

##### シャドウステッチ（チョキ・サブ・紫）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: the hero stabs violet blades of light into the rival's shadow and sews it to the floor, so the rival cannot move. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are violet and deep purple; this color dominates the picture.

Camera: camera lying on the floor: the rival's long shadow stretches toward the viewer and both figures stand beyond it. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：床に寝かせたカメラ。相手の影がこちらへ伸びる。ファイル名：UI/Arts/art_shadow_stitch.png

##### リーフカッター（チョキ・サブ・緑）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: a tornado of green leaves turns into blades around him, and the leaves that remain wrap his body in a soft green light. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are emerald green and fresh leaf green; this color dominates the picture.

Camera: wide shot from slightly above, the hero at the center. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：少し上からの引き。葉の竜巻の中心に主人公。ファイル名：UI/Arts/art_leaf_cutter.png

##### ギロチンエッジ（チョキ・スペシャル・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: a gigantic crimson blade of light, many times his size, appears above him and swings straight down as he lowers his two fingers. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: extreme worm's-eye view looking straight up at him. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真下から見上げる超あおり。頭上に巨大な赤い刃。ファイル名：UI/Arts/art_guillotine_edge.png

##### サウザンドニードル（チョキ・スペシャル・水色）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: thousands of icy-blue needles float in the air above the rival and rain down on him. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are light icy blue and cyan (a clear, saturated light blue, never white); this color dominates the picture.

Camera: high angle from above and behind the hero, looking down at the rival below. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：針の上から相手を見下ろす高い俯瞰。ファイル名：UI/Arts/art_thousand_needle.png

##### シャドウバインド（チョキ・スペシャル・紫）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: countless violet threads rise from the rival's own shadow and wrap him up, and the rival's aura drains away into the threads. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are violet and deep purple; this color dominates the picture.

Camera: front view of the rival, bound and struggling in the foreground; the hero stands behind him, raising his two fingers. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：相手が手前でこちら向き、主人公は相手の後ろ。ファイル名：UI/Arts/art_shadow_bind.png

##### タイムスライサー（チョキ・スペシャル・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes scissors: a V sign with only the index and middle fingers straight, used like two blades, and that hand is easy to see. The move: he slices the giant golden clock face in two along a diagonal, and orange-gold gears and clock hands fly apart. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: the hero seen through a giant clock face that fills the picture in front of him. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：大きな時計の文字盤ごし。斜めに切り裂く。ファイル名：UI/Arts/art_time_slicer.png

#### アーツの絵（パー）：背景は真っ白で作る（あとで透明にする）・何も貼らない・画角は全部ちがう

##### パームショット（パー・メイン・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: crimson shockwave rings spread out from the center of his palm. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: extreme close-up: his open palm fills the foreground, his face and body small and slightly out of focus behind it. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：掌が手前いっぱいの極端なアップ。ファイル名：UI/Arts/art_palm_shot.png

##### シールドパーム（パー・メイン・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: a shield of orange hexagons of light assembles in front of his open palm and stops the rival's punch. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: from the rival's side: the rival's fist is large in the near foreground, hitting the shield, and the hero is behind the shield. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：相手の拳の側から。相手の拳が手前。ファイル名：UI/Arts/art_shield_palm.png

##### プッシュウェーブ（パー・メイン・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: he pushes both open palms forward and an orange wave of energy pushes the rival's attack back toward him. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: wide horizontal side view with both of them in the picture. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真横の横長の引き。波が右へ押し出す。ファイル名：UI/Arts/art_push_wave.png

##### ブリーズパーム（パー・メイン・緑）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: a gentle emerald-green wind flows from his open palm and wraps around his own body, and small green lights rise from him. This is a basic move: a quick, sharp moment.

Main color: the whole effect, the glow and the accents are emerald green and fresh leaf green; this color dominates the picture.

Camera: high angle from above and behind the hero, looking over his back. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：主人公の後ろ上から（背中ごしの俯瞰）。ファイル名：UI/Arts/art_breeze_palm.png

##### オーラパーム（パー・サブ・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: golden-orange aura burns on both of his open palms and the air ripples around his hands. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: low angle from the front with both open palms large in the near foreground. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：下から。両手の平が手前に大きく。ファイル名：UI/Arts/art_aura_palm.png

##### ドレインハンド（パー・サブ・紫）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: the hero's open palm touches the rival's chest, and violet streams of light flow from the rival into his palm. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are violet and deep purple; this color dominates the picture.

Camera: close-up profile two-shot of both of their faces and shoulders, the hero's eyes hidden by his bangs. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：二人の横顔のアップ（主人公の目は前髪で隠す）。ファイル名：UI/Arts/art_drain_hand.png

##### ツイストスロー（パー・サブ・水色）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: he grabs the rival with an open hand and throws him, and a light-blue water tornado swirls around the rival in a spiral. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are light icy blue and cyan (a clear, saturated light blue, never white); this color dominates the picture.

Camera: top-down view from directly above both of them. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真上から。渦の模様。ファイル名：UI/Arts/art_twist_throw.png

##### グラウンドスマッシュ（パー・サブ・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: a glowing crimson crack shoots across a small slab of broken ground from his palm toward the viewer, with chunks of rock flying. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: ground-level close shot at his palm as it slams the ground, the crack running toward the viewer. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：手が地面を叩くところの地面の高さ。ひびが手前へ。ファイル名：UI/Arts/art_ground_smash.png

##### ラストスタンド（パー・サブ・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: battered with torn clothes, he still stands with one open palm raised forward, and crimson flames of fighting spirit rise from his back. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: low three-quarter rear view of his whole body. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：低い位置からの斜め後ろの全身。ファイル名：UI/Arts/art_last_stand.png

##### フローズンパーム（パー・サブ・水色）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: where his open hand grips, pale-blue frost and ice crystals spread over the rival's forearm and freeze it stiff. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are light icy blue and cyan (a clear, saturated light blue, never white); this color dominates the picture.

Camera: macro close-up on the rival's forearm gripped by the hero's open hand. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：相手の腕のアップ（つかんだ手と霜）。ファイル名：UI/Arts/art_frozen_palm.png

##### スプリングヒール（パー・サブ・緑）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: a spring of glowing green water rises in a spiral from his feet and wraps around him, healing him. This is a strong move: the effect is big and powerful.

Main color: the whole effect, the glow and the accents are emerald green and fresh leaf green; this color dominates the picture.

Camera: eye-level side view of his whole body. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：目の高さの真横。水のらせんが上へ。ファイル名：UI/Arts/art_spring_heal.png

##### ギガントスロー（パー・スペシャル・赤）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: a giant crimson phantom hand, as big as a building, appears behind his open palm and hurls the rival high into the air. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are crimson red and scarlet; this color dominates the picture.

Camera: very wide shot with lots of vertical space, the hero at the bottom and the rival thrown high near the top. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：とても引いた全身。相手が上へ放り投げられる。ファイル名：UI/Arts/art_gigant_throw.png

##### グランドドレイン（パー・スペシャル・紫）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: a huge violet magic circle (only geometric shapes, no letters) glows under both of them, and the rival's strength is drawn up out of it into the hero's palm. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are violet and deep purple; this color dominates the picture.

Camera: high diagonal angle from above and to the side. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：斜め上から。魔法陣が楕円に見える。ファイル名：UI/Arts/art_grand_drain.png

##### イージスウォール（パー・スペシャル・オレンジ）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: an enormous golden-orange wall of shields rises in front of the hero's raised open palm and bounces back every attack; the hero is visible through the translucent wall. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are bright orange and gold; this color dominates the picture.

Camera: from behind the rival, looking up at a huge wall in front of him. The rival is a generic tough-looking street fighter in plain casual clothes with no logos. The rival is drawn large and close to the hero, overlapping or near him, never as a tiny figure in the distance.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：相手の側から見上げる。巨大な金色の壁。ファイル名：UI/Arts/art_aegis_wall.png

##### ライフブルーム（パー・スペシャル・緑）

```
A dramatic action illustration of one special move in a Japanese rock-paper-scissors battle game, like the picture on a collectible arcade battle card: one decisive moment full of tension and impact, so anyone can feel the power of the move even without knowing its name. Modern anime action key art: bold clean lineart, vivid cel shading with sharp highlights, dramatic lighting, strong perspective, speed lines. Cool and intense, not cute, not chibi. The fighter is the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants. Bare hands, no gloves, no accessories. His face may be seen, but his eyes are always hidden by his bangs.

His hand clearly makes paper: an open palm with all five fingers spread, and that hand is easy to see. The move: a gigantic flower of green light blooms from his two open palms, and glowing petals swirl around him. This is an ultimate finishing move: overwhelming and spectacular, the effect is huge.

Main color: the whole effect, the glow and the accents are emerald green and fresh leaf green; this color dominates the picture.

Camera: symmetrical straight front view of his whole body. Draw only the hero and the effect of the move; no rival, no other people.

BACKGROUND: plain, flat, pure white (#FFFFFF) everywhere behind the figures, with no scenery, no floor, no horizon, no sky, no shadows on the background, no gradient and no vignette, because the background will be cut out later. Everything (the people and the whole effect, including flames, sparks and flying pieces) fits completely inside the picture with a clear white margin on all four sides; nothing touches or is cut off by the edges. Give the figures and the effect clean dark outlines so they separate clearly from the white, and do not use white or very pale glows.

Square 1:1 picture. No blood. No text, no letters, no numbers, no logos, no UI.
```

何も貼らずに送る。【背景は真っ白】で出てくればOK（取り込みで透明にする）。人物や炎が絵のふちで切れていたら、「Zoom out so everything fits inside with a white margin on all sides」と送って作り直す。画角：真正面の左右対称。花が絵の半分。ファイル名：UI/Arts/art_life_bloom.png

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

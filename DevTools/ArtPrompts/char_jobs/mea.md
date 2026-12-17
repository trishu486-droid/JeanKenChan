# めあの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/mea.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/mea.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 春日 愛（かすが あい）（22）。攻略対象・メイドカフェのキャスト（富豪の屋敷の住み込みメイド）
- イメージカラー：ピンク（差し色は金）（#E85A9B）
- ワンポイント：金のハートの髪留め（アザは立ち絵にもイベントCGにも描かない。会話の文で伝える）
- 崩れやすいので必ず守るところ：adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers
- 中身は全部架空。実在のキャラ・ブランドに似せない。絵の中に字・ロゴを入れない

## Codex へのお願い

- 絵のファイル（.png）は Git LFS に入っている。中身のない小さいファイルに見えるときは `git lfs pull` してから使う
- **1回に1枚だけ作って、止まって本人に見せる。** 本人が OK と言うまで次の番号に進まない
- `refs` の絵を、書いてある順に参考として渡し、`prompt` を英語のまま使う（言いかえない）
- 絵柄の基準は `Art/Source/characters_v2/ribbon/ribbon_normal.png`（りぼん）。線の細さ・色・目・髪・服の描きこみをこの絵にそろえる
- `refs` の `Art/Source/characters_v2/...` は、この表の前の番号で作った絵
- できた絵は `out` に PNG で保存する（縦長 2:3、背景は無地の明るい灰色。ちびとたぬきの顔は白）。同じ名前の絵があるときは、前の絵に `_old` を付けて残す
- 今の絵（`old`）は見本として見るだけ。上書きしない
- 2番からは、顔・髪・服・色が新しい通常の立ち絵（1番）とずれたり、手や足がくずれたら作り直す
- ゲームへの取り込み、`Assets/` の中の変更、git の commit と push はしない

## 表（25枚）

### 1. mea_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw her completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer with her head tilted, leaning in slightly with her hands clasped together near her chest, as if greeting a customer.

Character: a cute 22-year-old woman who works at a maid café, cheerful and sweet, with a bright smile and eyes that quietly read people. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Glossy long, soft pink hair (pink all over, from root to tip, no black), tied in low twin tails with black-and-pink ribbon bows, and fluffy bangs. Big, sparkling pink eyes with long lashes and soft pink eye makeup, and a sweet smile. A stylish pastel pink and black café uniform in a 'jirai-kei' fashion style: a black dress with puffed sleeves and a lace collar, a frilly white apron with a small heart-shaped pocket, a pink ribbon at the collar, black frilled knee socks, and chunky black platform Mary Jane shoes. A small shiny gold heart hair clip and a row of tiny gold buttons down the front of the dress (her one gold accent). Nothing on her fingers: no rings and no bandages.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. mea_smile：笑顔（smile）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a heart shape with both hands in front of her chest, leaning in. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. mea_blush：照れ（blush）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_blush.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands covering her mouth, twisting her body shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. mea_angry：怒り（angry）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_angry.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_angry.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands balled into small fists at her sides, leaning forward slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. mea_sad：悲しみ（sad）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging herself, her right hand gently holding her bare left hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 6. mea_surprised：驚き（surprised）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_surprised.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands over her mouth, leaning back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 7. mea_serious：真剣（serious）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_serious.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_serious.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding an empty serving tray tightly against her chest with both hands. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 8. mea_troubled：困り（troubled）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_troubled.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_troubled.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pressing the tips of her index fingers together in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 9. mea_eyesclosed：目を閉じた笑顔（eyesclosed）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_eyesclosed.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_eyesclosed.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: palms pressed together beside her cheek, head tilted sweetly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 10. mea_forced：作り笑い（forced）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_forced.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_forced.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons with white frilly apron and heart pocket; nothing on her fingers. Change only her facial expression to: a forced, hollow smile with sad eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands clasped stiffly together near her chest in a too-perfect customer-service pose. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 11. mea_casual_normal：私服：デート・屋敷の外・独り立ちのあと。通常の立ち絵を貼って（casual_normal）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_normal.png`

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, soft pink twin tails (the whole hair is pink from root to tip, no black hair at all), gold heart hair clip, body proportions, art style, and full-body framing at the same size. Change only her outfit to plain, modest everyday clothes that look a little old and carefully looked after: a loose white blouse with long sleeves buttoned at the wrists even though it is summer, a long dusty-pink flared skirt, simple black flat shoes, and a small, worn black shoulder bag. Tie her twin tails with plain black hair ties instead of the ribbon bows. Change the pose to standing quietly with both hands holding the strap of her shoulder bag in front of her, a small, reserved smile. No bruises or marks anywhere. Plain solid light gray background.
```

### 12. mea_swim_normal：水着：海のデート。通常の立ち絵を貼って（swim_normal）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_swim_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Change only her outfit to a cute, tasteful swimsuit for a day at the beach (stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): a soft pink bikini with black lace trim and small black ribbon bows at the hips (a sweet 'jirai-kei' style), worn under a sheer, see-through pale pink long-sleeved cover-up blouse that is open at the front and buttoned only at the wrists; white strappy beach sandals. Keep her soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with black-and-pink ribbon bows, and the small gold heart hair clip. No bruises or marks anywhere. Change the pose to leaning forward toward the viewer with her hands clasped behind her back, head tilted, a sweet, teasing smile. No logos, no text, not based on any real brand. Plain solid light gray background.
```

### 13. mea_swim_smile：水着：笑顔（swim_smile）

- refs: `Art/Source/characters_v2/mea/mea_swim_normal.png`
- out: `Art/Source/characters_v2/mea/mea_swim_smile.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) with black-and-pink ribbon bows; gold heart hair clip; soft pink bikini with black lace trim; sheer pale pink long-sleeved cover-up open at the front and buttoned at the wrists; white sandals; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a big, bright, happy smile with her mouth open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a heart shape with both hands in front of her chest, leaning in. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 14. mea_swim_blush：水着：照れ（swim_blush）

- refs: `Art/Source/characters_v2/mea/mea_swim_normal.png`
- out: `Art/Source/characters_v2/mea/mea_swim_blush.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) with black-and-pink ribbon bows; gold heart hair clip; soft pink bikini with black lace trim; sheer pale pink long-sleeved cover-up open at the front and buttoned at the wrists; white sandals; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: blushing deeply and looking away, embarrassed but happy, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands covering her mouth, twisting her body shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 15. mea_swim_surprised：水着：驚き（swim_surprised）

- refs: `Art/Source/characters_v2/mea/mea_swim_normal.png`
- out: `Art/Source/characters_v2/mea/mea_swim_surprised.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) with black-and-pink ribbon bows; gold heart hair clip; soft pink bikini with black lace trim; sheer pale pink long-sleeved cover-up open at the front and buttoned at the wrists; white sandals; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands over her mouth, leaning back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 16. mea_casual_smile：私服：笑顔（casual_smile）

- refs: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a big, bright, happy smile with her mouth open and eyes curved in joy, clearly much happier than the attached image, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning forward toward the viewer and waving with one hand raised near her face, the other hand on the strap of her shoulder bag; this pose must look clearly different from the attached image. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 17. mea_casual_sad：私服：悲しみ（casual_sad）

- refs: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging herself, her right hand gently holding the long sleeve of her left arm. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 18. mea_casual_forced：私服：作り笑い（casual_forced）

- refs: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_forced.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_forced.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a forced, hollow smile with sad eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands clasped stiffly together in front of her, shoulders tense. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 19. mea_casual_blush：私服：照れ（casual_blush）

- refs: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_blush.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: blushing deeply and looking away, embarrassed but happy, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands covering her mouth, twisting her body shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 20. mea_casual_surprised：私服：驚き（casual_surprised）

- refs: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_surprised.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands raised in front of her chest, leaning back a little. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 21. mea_casual_troubled：私服：困り（casual_troubled）

- refs: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_troubled.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_troubled.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pressing the tips of her index fingers together in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 22. mea_casual_eyesclosed：私服：目を閉じた笑顔（casual_eyesclosed）

- refs: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_eyesclosed.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_eyesclosed.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: palms pressed together beside her cheek, head tilted sweetly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 23. mea_casual_pout：私服：むくれ（casual_pout）

- refs: `Art/Source/characters_v2/mea/mea_casual_normal.png`
- out: `Art/Source/characters_v2/mea/mea_casual_pout.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_casual_pout.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers. Change only her facial expression to: pouting with puffed cheeks, a little sulky but cute, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands balled into small fists at her sides, leaning forward slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 24. mea_chibi：バトル用ちびキャラ（グー）

- refs: `Art/Source/characters_v2/mea/mea_normal.png`
- out: `Art/Source/characters_v2/mea/mea_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and ribbon bows, the same café uniform, and the gold heart hair clip. Energetic pose thrusting her clenched fist forward, as if throwing "rock" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 25. mea_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/mea/mea_chibi.png`
- out: `Art/Source/characters_v2/mea/mea_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/mea/mea_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the soft pink twin tails stick out to both sides as thick bundles with the ribbon bows on them; keep the gold heart hair clip. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a cheeky wink with the tongue sticking out. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

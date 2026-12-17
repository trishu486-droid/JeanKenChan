# なーちゃんの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/nana.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/nana.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 七海 夏希（20）。攻略対象・ジャンブレ好きの嘘つき
- イメージカラー：向日葵の黄色（差し色はさくらんぼの赤）（#F2B705）
- ワンポイント：左手首の病院のリストバンド（本人は「フェスの」と嘘をつく）
- 崩れやすいので必ず守るところ：adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist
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

## 表（27枚）

### 1. nana_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw her completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer, leaning forward energetically and holding out her fist toward the viewer as if challenging them to rock-paper-scissors. Her slim legs stay straight and natural, feet about hip-width apart, no wide stance.

Character: a cheerful, adorable 20-year-old woman who loves rock-paper-scissors more than anything and is always grinning. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body. Fluffy light brown hair in a messy side ponytail tied with a big cherry-red scrunchie, with a single small sunflower hair clip. Big, lively amber eyes with sparkling highlights and a mischievous grin showing a small fang. A cute, stylish summer-festival look (no rock-paper-scissors prints anywhere): a sunny-yellow and white gingham short-sleeved blouse with a scoop neckline open just enough to show a little cleavage (a casual summer look, more modest than an off-the-shoulder top, shoulders covered), a short ruffled hem and small puffed sleeves, white high-waisted denim shorts with a slim yellow belt, chunky white platform sandals, a small plain woven straw shoulder bag, and a thin gold anklet. A thin white plastic ID wristband, like the ones used in hospitals, on her left wrist. A delicate, fair complexion.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. nana_smile：笑顔（smile）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: thrusting a big peace sign (scissors) toward the viewer, leaning forward. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. nana_blush：照れ（blush）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_blush.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her head, laughing it off. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. nana_angry：怒り（angry）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_angry.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_angry.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both fists pushed down by her sides, leaning forward, feet planted firmly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. nana_sad：悲しみ（sad）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her left wrist with the hospital wristband in her right hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 6. nana_surprised：驚き（surprised）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_surprised.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms raised in surprise, standing on her toes. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 7. nana_serious：真剣（serious）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_serious.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_serious.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding out her fist toward the viewer as a challenge, ready to play rock-paper-scissors. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 8. nana_troubled：困り（troubled）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_troubled.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_troubled.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands behind her back, rocking on her heels, eyes darting away as if caught in a lie. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 9. nana_eyesclosed：目を閉じた笑顔（eyesclosed）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_eyesclosed.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_eyesclosed.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms spread wide, standing happily. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 10. nana_tearsmile：泣き笑い（tearsmile）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_tearsmile.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_tearsmile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist. Change only her facial expression to: crying, but smiling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: wiping tears with the back of one hand, the other hand making a small peace sign. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 11. nana_hospital_normal：入院着：病室の場面。通常の立ち絵を貼って（hospital_normal）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_hospital_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_hospital_normal.png`

```
Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown side ponytail with the big cherry-red scrunchie, body proportions, art style, and full-body framing at the same size. Remove the sunflower hair clip. Change only her outfit to a hospital patient's clothes: a loose light-blue pajama-style hospital gown top and matching pants with a faint check pattern, a pale-yellow knitted cardigan draped over her shoulders, and simple white hospital slippers. Keep the thin white plastic hospital wristband on her left wrist. Change the pose to standing with her hands behind her back, leaning forward a little with a cheeky grin, as if nothing were wrong. A slightly paler complexion, but still bright and cute, not sickly. Plain solid light gray background.
```

### 12. nana_spika_smile：すぴかの衣装：手作りの衣装を主人公にだけ見せる場面。通常の立ち絵を貼って（spika_smile）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_spika_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_spika_smile.png`

```
Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown side ponytail with the big cherry-red scrunchie, body proportions, art style, and full-body framing at the same size. Remove the sunflower hair clip. Change only her outfit to a handmade cosplay costume of an original magical-girl heroine whose motif is a single bright star: a short white dress with a pale-lavender layered skirt, puffed short sleeves, a big star-shaped yellow felt brooch at the chest, small hand-sewn yellow felt stars along the hem (a little uneven, clearly homemade), a short lavender cape tied at the neck with a ribbon, white knee socks and white canvas sneakers, and a small star hair clip next to the scrunchie. A few visible safety pins and slightly uneven seams show she made it herself. Keep the thin white plastic hospital wristband on her left wrist. No sailor collar, no school-uniform look, no tiara, no wand, no wings. Change the pose to twirling on one foot with the skirt and cape swirling, both arms open, smiling brightly. Plain solid light gray background.
```

### 13. nana_maid_normal：メイド服：ぱすてるで一日だけ働く場面（dlg_nana_maid_work）。通常の立ち絵を貼って（maid_normal）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_maid_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown side ponytail with the big cherry-red scrunchie and the single small sunflower clip, body proportions (slender, long slim legs, the fuller but natural bust), art style, and full-body framing at the same size. Change only her outfit to an original maid-café uniform in cherry red and white (clearly different from a black-and-pink uniform): a cherry-red short-sleeved dress with puffed sleeves and a flared knee-length skirt with a white petticoat peeking out, a laced-up red corset-style bodice that shapes her waist, a sweetheart neckline with white frilled trim that shows a little cleavage (tasteful, not deeply open), a frilly white apron, a white frilled maid headband, white knee socks and red Mary Jane shoes. Keep the thin white plastic hospital wristband on her left wrist. No logo, no text. Change the pose to a cheerful maid greeting: a slight bow with both hands held together in front of her apron, smiling at the viewer. Plain solid light gray background.
```

### 14. nana_swim_normal：水着：海のデート。通常の立ち絵を貼って（swim_normal）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_swim_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an adult woman in her twenties, with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body. Change only her outfit to a cute, tasteful swimsuit for a day at the beach (stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): a sunny-yellow and white gingham bikini with small ruffles along the edges (matching her usual blouse) and cherry-red string ties at the hips; a thin gold anklet; white beach sandals. Keep the light brown side ponytail with the big cherry-red scrunchie, the single small sunflower hair clip, and the thin white plastic hospital ID wristband on her left wrist. A delicate, fair complexion. Change the pose to jumping lightly toward the viewer with one arm raised high and the other making a peace sign (scissors), a big grin showing her small fang. No logos, no text, not based on any real brand. Plain solid light gray background.
```

### 15. nana_swim_smile：水着：笑顔（swim_smile）

- refs: `Art/Source/characters_v2/nana/nana_swim_normal.png`
- out: `Art/Source/characters_v2/nana/nana_swim_smile.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body; adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; sunny-yellow and white gingham ruffled bikini with cherry-red string ties; thin gold anklet; white beach sandals; thin white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy grin showing her small fang, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: thrusting a big peace sign (scissors) toward the viewer, leaning forward. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 16. nana_swim_blush：水着：照れ（swim_blush）

- refs: `Art/Source/characters_v2/nana/nana_swim_normal.png`
- out: `Art/Source/characters_v2/nana/nana_swim_blush.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body; adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; sunny-yellow and white gingham ruffled bikini with cherry-red string ties; thin gold anklet; white beach sandals; thin white hospital wristband on her left wrist. Change only her facial expression to: blushing, laughing it off, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her head with one hand, the other hand on her hip. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 17. nana_swim_surprised：水着：驚き（swim_surprised）

- refs: `Art/Source/characters_v2/nana/nana_swim_normal.png`
- out: `Art/Source/characters_v2/nana/nana_swim_surprised.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body; adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; sunny-yellow and white gingham ruffled bikini with cherry-red string ties; thin gold anklet; white beach sandals; thin white hospital wristband on her left wrist. Change only her facial expression to: surprised, eyes wide open, mouth open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms raised in surprise, standing on her toes, as if cold water just touched her feet. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 18. nana_hospital_smile：入院着：笑顔（hospital_smile）

- refs: `Art/Source/characters_v2/nana/nana_hospital_normal.png`
- out: `Art/Source/characters_v2/nana/nana_hospital_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_hospital_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and no sunflower clip; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a small peace sign (scissors) beside her face. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 19. nana_hospital_serious：入院着：真剣（hospital_serious）

- refs: `Art/Source/characters_v2/nana/nana_hospital_normal.png`
- out: `Art/Source/characters_v2/nana/nana_hospital_serious.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_hospital_serious.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and no sunflower clip; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding out her fist toward the viewer as a challenge, ready to play rock-paper-scissors. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 20. nana_hospital_tearsmile：入院着：泣き笑い（hospital_tearsmile）

- refs: `Art/Source/characters_v2/nana/nana_hospital_normal.png`
- out: `Art/Source/characters_v2/nana/nana_hospital_tearsmile.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_hospital_tearsmile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and no sunflower clip; small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist. Change only her facial expression to: crying, but smiling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: wiping tears with the back of one hand, the other hand making a small peace sign. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 21. nana_spika_normal：すぴかの衣装：ふつう（spika_normal）

- refs: `Art/Source/characters_v2/nana/nana_spika_smile.png`
- out: `Art/Source/characters_v2/nana/nana_spika_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_spika_normal.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a small star hair clip, no sunflower clip; small fang; the handmade star costume: short white dress, pale-lavender layered skirt, yellow felt star brooch, uneven felt stars on the hem, short lavender cape, white knee socks, white canvas sneakers; thin white hospital wristband on her left wrist. Change only her facial expression to: a nervous little smile, waiting for an opinion, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: standing with both hands holding the edge of her cape in front of her, peeking up at the viewer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 22. nana_spika_blush：すぴかの衣装：照れ（spika_blush）

- refs: `Art/Source/characters_v2/nana/nana_spika_smile.png`
- out: `Art/Source/characters_v2/nana/nana_spika_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_spika_blush.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a small star hair clip, no sunflower clip; small fang; the handmade star costume: short white dress, pale-lavender layered skirt, yellow felt star brooch, uneven felt stars on the hem, short lavender cape, white knee socks, white canvas sneakers; thin white hospital wristband on her left wrist. Change only her facial expression to: blushing deeply, happy and embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her head, laughing it off, the cape hanging down. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 23. nana_maid_smile：メイド服：笑顔（maid_smile）

- refs: `Art/Source/characters_v2/nana/nana_maid_normal.png`
- out: `Art/Source/characters_v2/nana/nana_maid_smile.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and one small sunflower clip; small fang; slender figure with long slim legs and a fuller but natural, proportionate bust; the cherry-red and white maid-café uniform: puffed short sleeves, laced-up red corset-style bodice, sweetheart neckline with white frilled trim showing a little cleavage (not deeply open), frilly white apron, white frilled maid headband, flared knee-length skirt, white knee socks, red Mary Jane shoes; thin white hospital wristband on her left wrist. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: making a small heart shape with both hands in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 24. nana_maid_troubled：メイド服：困り顔（maid_troubled）

- refs: `Art/Source/characters_v2/nana/nana_maid_normal.png`
- out: `Art/Source/characters_v2/nana/nana_maid_troubled.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and one small sunflower clip; small fang; slender figure with long slim legs and a fuller but natural, proportionate bust; the cherry-red and white maid-café uniform: puffed short sleeves, laced-up red corset-style bodice, sweetheart neckline with white frilled trim showing a little cleavage (not deeply open), frilly white apron, white frilled maid headband, flared knee-length skirt, white knee socks, red Mary Jane shoes; thin white hospital wristband on her left wrist. Change only her facial expression to: flustered and embarrassed, an awkward smile, cheeks red, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging a round silver serving tray to her chest with both arms. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 25. nana_maid_tearsmile：メイド服：泣き笑い（maid_tearsmile）

- refs: `Art/Source/characters_v2/nana/nana_maid_normal.png`
- out: `Art/Source/characters_v2/nana/nana_maid_tearsmile.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and one small sunflower clip; small fang; slender figure with long slim legs and a fuller but natural, proportionate bust; the cherry-red and white maid-café uniform: puffed short sleeves, laced-up red corset-style bodice, sweetheart neckline with white frilled trim showing a little cleavage (not deeply open), frilly white apron, white frilled maid headband, flared knee-length skirt, white knee socks, red Mary Jane shoes; thin white hospital wristband on her left wrist. Change only her facial expression to: crying, but smiling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: wiping tears with the back of one hand, holding a small signed card to her chest with the other. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 26. nana_chibi：バトル用ちびキャラ（チョキ）

- refs: `Art/Source/characters_v2/nana/nana_normal.png`
- out: `Art/Source/characters_v2/nana/nana_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same light brown side ponytail with the cherry-red scrunchie and one sunflower clip, the same yellow gingham short-sleeved blouse and white shorts, and the white wristband on her left wrist. Energetic pose thrusting a V sign with her index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 27. nana_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/nana/nana_chibi.png`
- out: `Art/Source/characters_v2/nana/nana_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/nana/nana_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the light brown side ponytail sticks out on one side as a big fluffy bundle tied with the big cherry-red scrunchie, and the single sunflower hair clip makes a small round bump on the outline. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a huge open-mouthed laugh, eyes squeezed shut. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

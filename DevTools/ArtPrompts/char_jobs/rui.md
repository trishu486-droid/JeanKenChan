# るいの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/rui.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/rui.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 月島 瑠偉（るんの素顔）（20）。るんの素顔。オフの日のアイドルの変装
- イメージカラー：チャコールと水色（#3A3F47）
- ワンポイント：るんと同じ星のハイライトの水色の目と泣きぼくろ。黒い野球帽とマスク。差し色はるんと同じ銀（星のピアス）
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

## 表（9枚）

### 1. rui_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/rui/rui_normal.png`、`Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/rui/rui_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/rui/rui_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw him completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

The third attached image is the same person as an idol, for the face, eye color and mole. Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing casually, one hand in the pocket of his hoodie, the other hand lightly touching the brim of his cap.

Character: the off-duty, real self of the idol in the third attached image: a gentle-faced but clearly male 20-year-old with short black hair above the collar, the same light-blue eyes with star-shaped highlights and exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear shape). Dressed like an idol hiding on a day off: a black baseball cap worn low, a black face mask pulled down to his chin, small silver star earrings (the same silver accent as the idol), an oversized charcoal hoodie with mint-green drawstrings, loose black pants and white sneakers with mint-green soles. No long hair, no leggings, not a girl.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. rui_swim_normal：水着：海のデート。通常の立ち絵を貼って（swim_normal）

- refs: `Art/Source/characters_v2/rui/rui_normal.png`
- out: `Art/Source/characters_v2/rui/rui_swim_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same person exactly: same gentle but clearly male face, light-blue eyes with star-shaped highlights, the one tiny round mole below the eye, short black hair, small silver star earrings, body proportions, art style, and full-body framing at the same size. He is a 20-year-old man with a slender build. Remove the cap and the mask. Change only his outfit to beachwear: a charcoal long-sleeved zip-up rash guard zipped up to the chest, with a mint-green zipper and thin mint-green lines down the sides, black knee-length board shorts with mint-green drawstrings, and white slides. Change the pose to standing a little shyly, one hand holding the opposite elbow, a soft, slightly nervous smile. No logos, no text. Plain solid light gray background.
```

### 3. rui_swim_smile：水着：笑顔（swim_smile）

- refs: `Art/Source/characters_v2/rui/rui_swim_normal.png`
- out: `Art/Source/characters_v2/rui/rui_swim_smile.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: short black hair above the collar; light-blue eyes with star-shaped highlights; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it; small silver star earrings; charcoal long-sleeved zip-up rash guard with mint-green zipper and side lines; black knee-length board shorts with mint-green drawstrings; white slides; clearly male, not a girl. Change only his facial expression to: a bright, relaxed, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand raised in a small wave, the other hand at his side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. rui_swim_blush：水着：照れ（swim_blush）

- refs: `Art/Source/characters_v2/rui/rui_swim_normal.png`
- out: `Art/Source/characters_v2/rui/rui_swim_blush.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: short black hair above the collar; light-blue eyes with star-shaped highlights; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it; small silver star earrings; charcoal long-sleeved zip-up rash guard with mint-green zipper and side lines; black knee-length board shorts with mint-green drawstrings; white slides; clearly male, not a girl. Change only his facial expression to: blushing and looking away, embarrassed but happy, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of his neck with one hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. rui_swim_surprised：水着：驚き（swim_surprised）

- refs: `Art/Source/characters_v2/rui/rui_swim_normal.png`
- out: `Art/Source/characters_v2/rui/rui_swim_surprised.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: short black hair above the collar; light-blue eyes with star-shaped highlights; exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it; small silver star earrings; charcoal long-sleeved zip-up rash guard with mint-green zipper and side lines; black knee-length board shorts with mint-green drawstrings; white slides; clearly male, not a girl. Change only his facial expression to: surprised, eyes wide open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands raised in front of his chest, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 6. rui_blush：今の絵と同じ表情・ポーズ（blush）

- refs: `Art/Source/characters_v2/rui/rui_normal.png`、`Assets/Art/Characters/rui/rui_blush.png`
- out: `Art/Source/characters_v2/rui/rui_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/rui/rui_blush.png`
- メモ：プロンプトが無い絵なので、今の絵を見本にしている

```
Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, the body pose and the hand gestures to match the second attached image as closely as possible. Do not copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light gray background.
```

### 7. rui_sad：今の絵と同じ表情・ポーズ（sad）

- refs: `Art/Source/characters_v2/rui/rui_normal.png`、`Assets/Art/Characters/rui/rui_sad.png`
- out: `Art/Source/characters_v2/rui/rui_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/rui/rui_sad.png`
- メモ：プロンプトが無い絵なので、今の絵を見本にしている

```
Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, the body pose and the hand gestures to match the second attached image as closely as possible. Do not copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light gray background.
```

### 8. rui_smile：今の絵と同じ表情・ポーズ（smile）

- refs: `Art/Source/characters_v2/rui/rui_normal.png`、`Assets/Art/Characters/rui/rui_smile.png`
- out: `Art/Source/characters_v2/rui/rui_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/rui/rui_smile.png`
- メモ：プロンプトが無い絵なので、今の絵を見本にしている

```
Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, the body pose and the hand gestures to match the second attached image as closely as possible. Do not copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light gray background.
```

### 9. rui_surprised：今の絵と同じ表情・ポーズ（surprised）

- refs: `Art/Source/characters_v2/rui/rui_normal.png`、`Assets/Art/Characters/rui/rui_surprised.png`
- out: `Art/Source/characters_v2/rui/rui_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/rui/rui_surprised.png`
- メモ：プロンプトが無い絵なので、今の絵を見本にしている

```
Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, the body pose and the hand gestures to match the second attached image as closely as possible. Do not copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light gray background.
```

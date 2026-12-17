# るんの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/run.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/run.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 月島 瑠偉（20）。攻略対象・地下アイドルのセンター
- イメージカラー：パステルのミントグリーン（差し色は銀）（#8EDCC0）
- ワンポイント：左目の下の泣きぼくろ（素顔の「るい」と共通。正体の伏線）
- 崩れやすいので必ず守るところ：light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset)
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

## 表（16枚）

### 1. run_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw her completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer in a cute idol pose, winking, with one hand making a peace sign near her face and the other hand on her hip.

Character: an adorable 20-year-old underground idol, the center of her group, with a slender, slightly androgynous build. Long, fluffy soft pastel mint-green twin tails (clearly green-tinted mint, not blue) with shiny silver star-shaped hair clips (her one silver accent) and see-through mint ribbons. Large sparkling light-blue eyes with star-shaped highlights and a perfect, practiced idol smile. Exactly one tiny, perfectly round dark-brown dot-shaped mole on her upper cheek, just below the outer corner of the eye on the left side of the picture as the viewer sees it: a simple small dot, not a tear, not a teardrop, not a drop shape. No other moles or marks anywhere on her face (none near the mouth). A completely flat chest, no visible bust. A stylish soft pastel mint-green and white idol stage costume: a frilled top with a big ribbon at the chest, puffed sleeves, a layered tulle skirt with small star motifs, white lace gloves, and white knee-high boots with mint ribbons. No microphone anywhere.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. run_smile：笑顔（smile）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a perfect idol pose, winking and making a finger heart toward the viewer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. run_blush：照れ（blush）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_blush.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands pressed against her flushed cheeks, shoulders raised shyly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. run_angry：怒り（angry）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_angry.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_angry.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on her hip, pointing at the viewer like scolding a fan. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. run_sad：悲しみ（sad）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms hanging down, hands loosely clasped in front of her skirt, shoulders drooping. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 6. run_surprised：驚き（surprised）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_surprised.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands raised in front of her chest with fingers spread, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 7. run_serious：真剣（serious）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_serious.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_serious.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands clasped tightly together in front of her chest, standing straight in a firm stage stance. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 8. run_troubled：困り（troubled）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_troubled.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_troubled.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand on her hip, the other index finger touching her cheek, head tilted. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 9. run_eyesclosed：目を閉じた笑顔（eyesclosed）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_eyesclosed.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_eyesclosed.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both arms raised high in a cheerful idol cheer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 10. run_holding：こらえた笑顔（holding）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_holding.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_holding.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset). Change only her facial expression to: a strained idol smile, as if holding back tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a half-hearted idol pose, one hand gripping the hem of her skirt. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 11. run_swim_normal：水着：海のデート。通常の立ち絵を貼って（swim_normal）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_swim_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face, light-blue eyes, the one tiny round mole below the eye, the same bangs, the long soft pastel mint-green twin tails with silver star clips, body proportions (slender, slightly androgynous, a completely flat chest), art style, and full-body framing at the same size. Change only the outfit to a cute idol-style swimsuit for a day at the beach (stylish, not revealing, like a summer outfit in a commercial dating sim): a pastel mint-green and white two-piece swimsuit whose top is a wide layered ruffle off-shoulder top that fully covers the chest, high-waisted mint swim bottoms with a short white frilled swim skirt, a thin silver star anklet, and white beach sandals. Remove the gloves and boots. Change the pose to an idol pose on the beach: one hand making a peace sign near her face, the other on her hip, a bright, practiced idol smile with a playful wink. No logos, no text, not based on any real brand. Plain solid light gray background.
```

### 12. run_swim_smile：水着：笑顔（swim_smile）

- refs: `Art/Source/characters_v2/run/run_swim_normal.png`
- out: `Art/Source/characters_v2/run/run_swim_smile.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, slightly androgynous build and a completely flat chest (he is a young man dressed as the idol); light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot), no other moles; slender, slightly androgynous build with a completely flat chest; pastel mint-green and white ruffle off-shoulder swim top that fully covers the chest; high-waisted mint swim bottoms with a short white frilled swim skirt; thin silver star anklet; white beach sandals; no gloves, no boots, no microphone. Change only her facial expression to: a big, bright idol smile, eyes sparkling, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands making a heart shape in front of her chest, leaning toward the viewer. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 13. run_swim_blush：水着：照れ（swim_blush）

- refs: `Art/Source/characters_v2/run/run_swim_normal.png`
- out: `Art/Source/characters_v2/run/run_swim_blush.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, slightly androgynous build and a completely flat chest (he is a young man dressed as the idol); light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot), no other moles; slender, slightly androgynous build with a completely flat chest; pastel mint-green and white ruffle off-shoulder swim top that fully covers the chest; high-waisted mint swim bottoms with a short white frilled swim skirt; thin silver star anklet; white beach sandals; no gloves, no boots, no microphone. Change only her facial expression to: blushing, a shy, genuine smile instead of the idol smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding one twin tail with both hands in front of her mouth, looking away. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 14. run_swim_surprised：水着：驚き（swim_surprised）

- refs: `Art/Source/characters_v2/run/run_swim_normal.png`
- out: `Art/Source/characters_v2/run/run_swim_surprised.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, slightly androgynous build and a completely flat chest (he is a young man dressed as the idol); light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot), no other moles; slender, slightly androgynous build with a completely flat chest; pastel mint-green and white ruffle off-shoulder swim top that fully covers the chest; high-waisted mint swim bottoms with a short white frilled swim skirt; thin silver star anklet; white beach sandals; no gloves, no boots, no microphone. Change only her facial expression to: surprised, eyes wide open, lips slightly parted, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands raised in front of her chest, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 15. run_chibi：バトル用ちびキャラ（チョキ）

- refs: `Art/Source/characters_v2/run/run_normal.png`
- out: `Art/Source/characters_v2/run/run_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same soft pastel mint-green twin tails, the same mint and white idol costume, and a tiny round dark dot-shaped mole just below the eye on the left side of the picture as the viewer sees it (a simple small dot, not a tear and not a drop shape). Energetic pose thrusting a V sign with her index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 16. run_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/run/run_chibi.png`
- out: `Art/Source/characters_v2/run/run_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/run/run_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the soft pastel mint-green twin tails hang down at both sides as thick bundles; keep the tiny round mole just below the eye on the left side of the picture. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: an idol's sparkly smile that is clearly strained, one eye twitching. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

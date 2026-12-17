# 井上の立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/inoue.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/inoue.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 井上 一花（20）。攻略対象・同じ大学のゼミ仲間（元ジャンブレ Jr. チャンピオン）
- イメージカラー：紺（差し色は深い緑）（#24345E）
- ワンポイント：大きめの黒縁の伊達メガネ（変装）。山場の解決で外す
- 崩れやすいので必ず守るところ：adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt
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

## 表（21枚）

### 1. inoue_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw her completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer with a cool, composed posture, one hand pushing up her glasses and the other holding a paperback book in a plain navy bookstore cover with a deep forest-green ribbon bookmark against her chest.

Character: a pretty 20-year-old university student with a cool, dry personality who keeps people at arm's length, but is quietly cute. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Glossy straight black hair in a neat chin-length bob with soft bangs and a thin deep forest-green hairpin (her one green accent). Calm, sharp deep-blue eyes with long lashes that seem to read everything, and a faint, knowing look. Large round black-rimmed glasses with clear lenses, worn as a disguise. Neat, stylish campus fashion: a slightly oversized navy knit cardigan worn off the shoulders over a white collared blouse with a thin deep forest-green ribbon tie, a dark pleated midi skirt, sheer black tights, and brown loafers. A small leather shoulder bag.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. inoue_smile：笑顔（smile）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her paperback book against her chest, a small, quiet smile. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. inoue_blush：照れ（blush）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_blush.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hiding the lower half of her face behind her paperback book. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. inoue_angry：怒り（angry）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_angry.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_angry.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: snapping her paperback book shut, arms crossed. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. inoue_sad：悲しみ（sad）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: gripping the strap of her shoulder bag tightly with both hands, looking down. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 6. inoue_surprised：驚き（surprised）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_surprised.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: eyes wide behind her glasses, one hand raised to her chest, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 7. inoue_serious：真剣（serious）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_serious.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_serious.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pushing up her glasses with one finger, a sharp glint on the lenses. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 8. inoue_troubled：困り（troubled）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_troubled.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_troubled.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: rubbing the back of her neck, looking off to the side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 9. inoue_eyesclosed：目を閉じた笑顔（eyesclosed）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_eyesclosed.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_eyesclosed.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding her paperback book behind her back, head tilted. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 10. inoue_cold：冷たい（見透かす）（cold）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_cold.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_cold.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: a cool, detached look with a faint knowing smirk, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, one hand pushing up her glasses. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 11. inoue_noglasses：メガネなし（山場のあと・決勝）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_noglasses.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_noglasses.png`

```
Edit the attached image. Keep the same character exactly: same face, hair, outfit, pose, framing, colors and art style. Only change: she is no longer wearing her glasses at all (remove them completely, no marks left on her face), so her calm, sharp deep-blue eyes are fully visible. Her free hand that was pushing up the glasses now rests lightly at her collar. A quiet, open, slightly softer look. Keep these details unchanged: deep-blue eyes; black chin-length bob with soft bangs and a navy hairpin; navy cardigan over a white blouse with a navy ribbon tie; dark pleated midi skirt; sheer black tights; brown loafers; exactly one small leather shoulder bag. Plain solid light gray background.
```

### 12. inoue_shy：照れ（小さく照れる。メガネあり）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_shy.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_shy.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt. Change only her facial expression to: a small, shy smile, cheeks lightly flushed, glancing away, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand lightly touching the hair at her ear, the other holding her paperback book (navy cover, green ribbon bookmark) at her side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 13. inoue_young_normal：10歳のころ（10年前の回想）：通常の立ち絵を貼って（young_normal）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_young_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_young_normal.png`

```
Edit the attached image. Keep the same character recognizable: same face shape, calm deep-blue eyes, and art style, at the same full-body framing and size. Make her look like a 10-year-old elementary school girl: much shorter, a round, childlike face with soft cheeks, and small, young proportions. The same glossy straight black hair, but in a short bob with neat bangs and a small deep forest-green hairpin, and no glasses. Change her outfit completely (nothing from the adult outfit remains: no cardigan, no tights, no loafers). Ordinary, casual summer clothes a 10-year-old girl would wear on a day out: a navy and white horizontal-striped short-sleeved T-shirt, a light-blue denim skirt just above the knees, white ankle socks, and navy canvas sneakers. A small round star-shaped charm hanging from her wrist strap. No number bib, no name tag, no badge, nothing pinned on her clothes. A serious, focused face, looking straight ahead, standing straight with her hands at her sides. No logos, no readable text. Plain solid light gray background.
```

### 14. inoue_young_smile：10歳のころの笑顔：上の10歳のころの絵を作った会話で（young_smile）

- refs: `Art/Source/characters_v2/inoue/inoue_young_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_young_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_young_smile.png`

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: a bright, innocent, happy smile.
```

### 15. inoue_young_surprised：10歳のころのあわてた顔：上の10歳のころの絵を作った会話で（young_surprised）

- refs: `Art/Source/characters_v2/inoue/inoue_young_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_young_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_young_surprised.png`

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: flustered and surprised, eyes wide, as if she realized she said something wrong.
```

### 16. inoue_swim_normal：水着：海のデート。通常の立ち絵を貼って（swim_normal）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_swim_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Change only her outfit to a cute, tasteful swimsuit for a day at the beach (stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): a simple, elegant navy halter-neck one-piece swimsuit with a thin deep forest-green line along the neckline, worn under a thin white button-up beach shirt that is open at the front with the sleeves rolled up to the elbows; navy flip-flops. Keep her large round black-rimmed glasses and the thin deep forest-green hairpin. In one hand she holds a small white tube of sunscreen (no text on it). Change the pose to standing coolly with her weight on one leg, the free hand pushing up her glasses, a dry, slightly unimpressed look. No logos, no text, not based on any real brand. Plain solid light gray background.
```

### 17. inoue_swim_smile：水着：笑顔（swim_smile）

- refs: `Art/Source/characters_v2/inoue/inoue_swim_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_swim_smile.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy halter-neck one-piece swimsuit with a thin deep forest-green line; thin white beach shirt worn open with rolled sleeves; navy flip-flops; a small white tube of sunscreen with no text. Change only her facial expression to: a small, quiet, satisfied smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding the sunscreen tube against her chest with both hands. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 18. inoue_swim_blush：水着：照れ（swim_blush）

- refs: `Art/Source/characters_v2/inoue/inoue_swim_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_swim_blush.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy halter-neck one-piece swimsuit with a thin deep forest-green line; thin white beach shirt worn open with rolled sleeves; navy flip-flops; a small white tube of sunscreen with no text. Change only her facial expression to: blushing, looking away, trying to stay composed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pushing up her glasses with one finger to hide her face, the other arm crossed under it. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 19. inoue_swim_surprised：水着：驚き（swim_surprised）

- refs: `Art/Source/characters_v2/inoue/inoue_swim_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_swim_surprised.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy halter-neck one-piece swimsuit with a thin deep forest-green line; thin white beach shirt worn open with rolled sleeves; navy flip-flops; a small white tube of sunscreen with no text. Change only her facial expression to: eyes wide behind her glasses, caught off guard, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand raised to her chest, leaning back slightly. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 20. inoue_chibi：バトル用ちびキャラ（グー）

- refs: `Art/Source/characters_v2/inoue/inoue_normal.png`
- out: `Art/Source/characters_v2/inoue/inoue_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same black bob, the same navy cardigan and deep forest-green ribbon tie, and the black-rimmed glasses. Energetic pose thrusting her clenched fist forward, as if throwing "rock" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 21. inoue_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/inoue/inoue_chibi.png`
- out: `Art/Source/characters_v2/inoue/inoue_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/inoue/inoue_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the black bob makes a squarish outline with straight-cut ends at the sides, and the black-rimmed glasses stick out a little past the sides of the face. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a deadpan, unimpressed stare with flat half-closed eyes. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

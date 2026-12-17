# りぼんの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py ribbon` が作る。手で直さない。

## キャラの決まり

- 蝶野 結（20）。攻略対象・ゲーセン店員の音ゲーマー
- イメージカラー：シアン（#12A9C4）
- ワンポイント：髪に結んだシアンのリボンと、大きなヘッドホン（手首のサポーターは、痛めたことが分かってから）
- 崩れやすいので必ず守るところ：glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers
- 中身は全部架空。実在のキャラ・ブランドに似せない。絵の中に字・ロゴを入れない

## Codex へのお願い

- 絵のファイル（.png）は Git LFS に入っている。中身のない小さいファイルに見えるときは `git lfs pull` してから使う
- 下の表を上から順に、画像生成で1枚ずつ作る。`refs` の絵を参考に渡し、`prompt` を英語のまま使う
- `refs` の `Art/Source/characters_v2/...` は、この表の前の行で作った絵。先に作ってから使う
- **1枚目（通常の立ち絵）ができたら、いったん止まって本人に見せる。** 本人がよいと言ってから残りを作る
- できた絵は `out` に PNG で保存する（縦長 2:3、背景は無地の明るい灰色。ちびとたぬきの顔は白）
- 今の絵（`old`）は見本として見るだけ。上書きしない
- 絵柄は今の絵とわざと変える（今っぽいギャルゲーの絵。線が細く、色がやわらかく、目のハイライトが多い）。今の絵は髪型・服・色の見本
- 2枚目からは、顔・髪・服・色が新しい通常の立ち絵とずれたり、手や足がくずれたら作り直す
- ゲームへの取り込み、`Assets/` の中の変更、git の commit と push はしない

## 表（21枚）

### 1. ribbon_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Assets/Art/Characters/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_normal.png`
- メモ：いちばん大事な1枚。できたら、ほかを作る前に止まって本人に見せる

```
Use the attached image only as a reference for this character's design: hairstyle, outfit, accessories and colors. Redraw her completely from scratch in the new art style described below. Do not keep the old picture's art style, line weight, shading or face; this must look like a different, more modern artist drew it.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, facing the viewer with her head tilted slightly, one hand resting on the strap of her crossbody bag and the other raised in a small, lazy wave near her face.

Character: a cute 20-year-old woman who works part-time at an arcade and is secretly a top rhythm-game player. A cool, slightly aloof girl who is adorable when she lets her guard down. Glossy shoulder-length pure white hair (snow-white, not gray, not silver-blue) with a bright cyan inner color and soft side bangs, a small cyan hair clip, and a thin cyan ribbon tied in a small bow on one side of her hair. Big, cat-like cyan eyes with a relaxed, slightly sleepy look and a faint, teasing smile. Big, chunky over-ear gaming headphones, white with glowing cyan accents, resting around her neck. A soft, cute gamer-girl outfit with as much fine detail as her face and hair: an oversized, slightly cropped hoodie in a soft pastel sky-blue (a gentle light cyan, clearly blue, never gray), with long, loose sleeves that cover her hands up to the knuckles (fingers still visible), white drawstrings with small cyan tips, a white hood lining, a thin white line along the hem and cuffs, and a small white music-note print on one sleeve, with soft folds and shading in the fabric; the slightly cropped hem ends just above the skirt's waistband, leaving only a thin strip of bare skin (about two fingers wide) between the hoodie and the skirt, the navel not visible, with no shirt or top under it; a navy pleated mini skirt with two thin white lines near the hem and a slim white belt; white knee socks with a thin cyan line at the top; light, low-cut white sneakers with cyan accents (not chunky, not platform); a small white crossbody bag with a cyan strap. A small blank staff name tag clipped to the hoodie. Nothing on her wrists. Light, airy colors overall, so the white hair stands out against the blue hoodie.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. ribbon_smile：笑顔（smile）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a lazy little wave near her face, the other hand resting on the strap of her crossbody bag. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. ribbon_blush：照れ（blush）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_blush.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pulling her big headphones up over her ears with both hands, turning her face away. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. ribbon_angry：怒り（angry）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_angry.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_angry.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, weight on one leg, both feet on the ground, glaring sideways with a sharp look. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. ribbon_sad：悲しみ（sad）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging her headphones against her chest, shoulders drooping. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 6. ribbon_surprised：驚き（surprised）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_surprised.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning back a little, both hands raised in front of her chest with fingers spread, one foot stepping back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 7. ribbon_serious：真剣（serious）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_serious.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_serious.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: putting her headphones on with both hands, ready to play, in game mode. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 8. ribbon_troubled：困り（troubled）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_troubled.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_troubled.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: scratching the back of her head, the other hand hanging loosely at her side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 9. ribbon_eyesclosed：目を閉じた笑顔（eyesclosed）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_eyesclosed.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_eyesclosed.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands behind her head, swaying slightly as if listening to music. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 10. ribbon_tired：疲れ（手首を押さえる）（tired）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_tired.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_tired.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin cyan ribbon bow in her hair; navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: exhausted, wincing in pain, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hunched slightly, holding her right wrist tightly with her left hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 11. ribbon_accent_normal：差し色の案A：ヘアピンだけうすい紫（今の水色版は残す）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_accent_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep everything exactly the same: same face, hair, outfit, pose, framing, colors and art style. Change only one small detail: the small hair clip above her ribbon becomes a soft lavender color (a gentle pastel purple) and takes the shape of a small music note. Everything else, including the cyan hair ribbon, the cyan inner hair color and the sky-blue hoodie, stays exactly as it is. Plain solid light gray background.
```

### 12. ribbon_accent2_normal：差し色の案B：ヘアピンと袖の音符をうすい紫

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_accent2_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep everything exactly the same: same face, hair, outfit, pose, framing, colors and art style. Change only two small details to a soft lavender color (a gentle pastel purple): the small hair clip above her ribbon becomes a lavender music-note-shaped clip, and the small music-note print on her hoodie sleeve becomes lavender. Everything else, including the cyan hair ribbon, the cyan inner hair color and the sky-blue hoodie, stays exactly as it is. Plain solid light gray background.
```

### 13. ribbon_accent3_normal：差し色の案C：髪のリボンを濃いめの紫（いちばん目立つ）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_accent3_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep everything exactly the same: same face, hair, outfit, pose, framing, colors and art style. Change only the color of the thin ribbon tied in a small bow on one side of her hair: make it a clear, medium violet purple (richer and more saturated than lavender, clearly purple at a glance, not pink, not blue). Make the bow slightly bigger so it stands out next to her face, with its two short tails hanging down. Everything else, including the cyan hair clip, the cyan inner hair color, the white headphones and the sky-blue hoodie, stays exactly as it is. Plain solid light gray background.
```

### 14. ribbon_accent4_normal：差し色の案D：リボンを少しおさえた紫＋おへそが見える丈

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_accent4_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same face, hair, pose, framing, colors and art style. Change only two things. 1) The thin ribbon tied in a small bow on one side of her hair becomes a soft, muted violet purple: clearly purple, but gentle and a little dusty, between pale lavender and vivid violet, keeping the bow its original small size. 2) Remove the white shirt or top under the hoodie completely: the cropped sky-blue hoodie now ends just above her navel, showing a little of her bare midriff between the hoodie hem and the skirt belt. Everything else, including the cyan hair clip, the cyan inner hair color, the white headphones, the sky-blue hoodie and the navy skirt, stays exactly as it is. Plain solid light gray background.
```

### 15. ribbon_accent5_normal：差し色の案E：案Dの丈を少しのばす（少し肌が見えるくらい）

- refs: `Art/Source/characters_v2/ribbon/ribbon_accent4_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_accent5_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep everything exactly the same: same face, hair, purple hair ribbon, outfit, pose, framing, colors and art style. Change only the length of the sky-blue hoodie: make its hem a little longer so it ends just above the skirt's white belt, leaving only a thin strip of bare skin (about two fingers wide) between the hoodie and the skirt. Her navel is no longer visible. Do not add any shirt or top under the hoodie. Plain solid light gray background.
```

### 16. ribbon_staff_normal：店員の服：通常の立ち絵を貼って（staff_normal）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_staff_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_staff_normal.png`

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, cyan inner hair color, cyan hair ribbon, body proportions, pose, art style, and full-body framing at the same size. Change only her outfit to the staff uniform of an original game arcade: a white short-sleeve collared shirt with the sleeves rolled up once, a black staff vest with thin cyan piping, a small blank staff name badge clipped to the vest, a cyan staff armband on one arm, black slim pants, and her usual chunky gray-and-cyan sneakers. Keep her big white headphones with cyan accents resting around her neck. A ring of small keys for the crane game machines hanging from her belt. No logos, no text, not based on any real arcade chain's uniform. Plain solid light gray background.
```

### 17. ribbon_young_normal：中学のころ（6年前の回想）：通常の立ち絵を貼って（young_normal）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_young_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_young_normal.png`

```
Edit the attached image. Keep the same character recognizable: same face shape, cat-like cyan eyes, and art style, at the same full-body framing and size. Make her look like a 14-year-old junior high school girl: a little shorter, a rounder and more childlike face, and slimmer, younger proportions. Her hair is plain snow-white, chin-length, with no cyan inner color yet, and only the thin cyan ribbon tied in a small bow on one side. An ordinary, modest original junior high school winter uniform: a navy blazer, a white shirt with a simple red ribbon tie, a navy knee-length pleated skirt, black tights, and brown loafers, with a plain gray scarf. Instead of the big headphones, she wears small, cheap white wired earbuds in both ears: the two thin white cords run straight down from her ears, join just under her chin, and disappear neatly inside the front of the scarf. No loops, no cords hanging over the scarf, blazer or bag, and no earbuds dangling on her chest. Change the pose to standing with both hands holding the strap of a school bag in front of her, a faint, shy smile. Plain solid light gray background.
```

### 18. ribbon_young_smile：中学のころの笑顔：上の中学のころの絵を作った会話で（young_smile）

- refs: `Art/Source/characters_v2/ribbon/ribbon_young_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_young_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_young_smile.png`

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: a gentle, happy smile, looking a little embarrassed.
```

### 19. ribbon_young_surprised：中学のころの驚き：上の中学のころの絵を作った会話で（young_surprised）

- refs: `Art/Source/characters_v2/ribbon/ribbon_young_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_young_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_young_surprised.png`

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: surprised and frightened, eyes wide open, lips slightly parted.
```

### 20. ribbon_chibi：バトル用ちびキャラ（パー）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same snow-white hair with a cyan inner color and cyan hair ribbon, the same pastel sky-blue hoodie and navy skirt, and the big headphones around her neck. Energetic pose thrusting her open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 21. ribbon_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/ribbon/ribbon_chibi.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the cyan hair ribbon on one side of the head sticks out as a big bow with its two tails hanging down, the cyan hair clip sits just above it, and the cyan inner color at the ends of the white bob flares out a little at the bottom. (Her headphones are around her neck, so leave them out.) Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: puffed-out cheeks, sulky, eyes looking away. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

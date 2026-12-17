# りぼんの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/ribbon.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/ribbon.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 蝶野 結（20）。攻略対象・ゲーセン店員の音ゲーマー
- イメージカラー：シアン（差し色はやさしい紫）（#12A9C4）
- ワンポイント：髪に結んだ、やさしい紫のリボン（白髪と水色の中の差し色）と、大きなヘッドホン（手首のサポーターは、痛めたことが分かってから）
- 崩れやすいので必ず守るところ：adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers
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

## 表（20枚）

### 1. ribbon_normal：通常の立ち絵（案Eの絵から、体型だけ少し直す）

- refs: `Art/Source/characters_v2/ribbon/ribbon_accent5_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_normal.png`
- メモ：案Eの絵を貼って、体型だけ直す。ほかの子の絵柄の基準にもなる1枚

```
Edit the attached image. Keep everything exactly the same: same face, hair, outfit, pose, framing, colors and art style. She is an adult woman in her twenties. Change only her figure slightly: give her a moderately full, natural bust in proportion to her body (only slightly fuller than now), with the hoodie fitting naturally over it. Keep her slender waist and long slim legs. Plain solid light gray background.
```

### 2. ribbon_smile：笑顔（smile）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: a bright, happy smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: a lazy little wave near her face, the other hand resting on the strap of her crossbody bag. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. ribbon_blush：照れ（blush）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_blush.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_blush.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pulling her big headphones up over her ears with both hands, turning her face away. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. ribbon_angry：怒り（angry）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_angry.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_angry.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: arms crossed, weight on one leg, both feet on the ground, glaring sideways with a sharp look. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. ribbon_sad：悲しみ（sad）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: sad, eyes downcast, on the verge of tears, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hugging her headphones against her chest, shoulders drooping. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 6. ribbon_surprised：驚き（surprised）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_surprised.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: surprised, eyes wide open, mouth slightly open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning back a little, both hands raised in front of her chest with fingers spread, one foot stepping back. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 7. ribbon_serious：真剣（serious）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_serious.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_serious.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: serious and determined, a focused gaze, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: putting her headphones on with both hands, ready to play, in game mode. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 8. ribbon_troubled：困り（troubled）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_troubled.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_troubled.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: troubled, eyebrows raised in worry, a wry, awkward smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: scratching the back of her head, the other hand hanging loosely at her side. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 9. ribbon_eyesclosed：目を閉じた笑顔（eyesclosed）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_eyesclosed.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_eyesclosed.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: a happy smile with eyes closed, cheeks slightly flushed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands behind her head, swaying slightly as if listening to music. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 10. ribbon_tired：疲れ（手首を押さえる）（tired）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_tired.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_tired.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers. Change only her facial expression to: exhausted, wincing in pain, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hunched slightly, holding her right wrist tightly with her left hand. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 11. ribbon_staff_normal：店員の服：通常の立ち絵を貼って（staff_normal）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_staff_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_staff_normal.png`

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, cyan inner hair color, soft, muted violet hair ribbon, body proportions, pose, art style, and full-body framing at the same size. Change only her outfit to the staff uniform of an original game arcade: a white short-sleeve collared shirt with the sleeves rolled up once, a black staff vest with thin cyan piping, a small blank staff name badge clipped to the vest, a cyan staff armband on one arm, black slim pants, and her usual chunky gray-and-cyan sneakers. Keep her big white headphones with cyan accents resting around her neck. A ring of small keys for the crane game machines hanging from her belt. No logos, no text, not based on any real arcade chain's uniform. Plain solid light gray background.
```

### 12. ribbon_young_normal：中学のころ（6年前の回想）：通常の立ち絵を貼って（young_normal）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_young_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_young_normal.png`

```
Edit the attached image. Keep the same character recognizable: same face shape, cat-like cyan eyes, and art style, at the same full-body framing and size. Make her look like a 14-year-old junior high school girl: a little shorter, a rounder and more childlike face, and slimmer, younger proportions. Her hair is plain snow-white, chin-length, with no cyan inner color yet, and only the thin soft, muted violet ribbon tied in a small bow on one side. An ordinary, modest original junior high school winter uniform: a navy blazer, a white shirt with a simple red ribbon tie, a navy knee-length pleated skirt, black tights, and brown loafers, with a plain gray scarf. Instead of the big headphones, she wears small, cheap white wired earbuds in both ears: the two thin white cords run straight down from her ears, join just under her chin, and disappear neatly inside the front of the scarf. No loops, no cords hanging over the scarf, blazer or bag, and no earbuds dangling on her chest. Change the pose to standing with both hands holding the strap of a school bag in front of her, a faint, shy smile. Plain solid light gray background.
```

### 13. ribbon_young_smile：中学のころの笑顔：上の中学のころの絵を作った会話で（young_smile）

- refs: `Art/Source/characters_v2/ribbon/ribbon_young_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_young_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_young_smile.png`

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: a gentle, happy smile, looking a little embarrassed.
```

### 14. ribbon_young_surprised：中学のころの驚き：上の中学のころの絵を作った会話で（young_surprised）

- refs: `Art/Source/characters_v2/ribbon/ribbon_young_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_young_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_young_surprised.png`

```
Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art style. Only change her facial expression to: surprised and frightened, eyes wide open, lips slightly parted.
```

### 15. ribbon_swim_normal：水着：海のデート。通常の立ち絵を貼って（swim_normal）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_swim_normal.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Change only her outfit to a cute, tasteful swimsuit for a day at the beach (stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): a pastel sky-blue and white bikini with thin cyan trim and a small soft, muted violet ribbon at one hip, worn under an oversized white zip-up hoodie that is open at the front and slipping off one shoulder, with long loose sleeves covering her hands up to the knuckles and a small cyan music-note print on one sleeve; simple white beach sandals. Keep exactly one pair of big white headphones with cyan accents resting around her neck and the thin violet ribbon bow in her hair. Nothing on her wrists. Change the pose to standing a little shyly, one hand holding the edge of the open hoodie closed at her waist, the other hanging loosely, a calm, slightly sleepy look. No logos, no text, not based on any real brand. Plain solid light gray background.
```

### 16. ribbon_swim_smile：水着：笑顔（swim_smile）

- refs: `Art/Source/characters_v2/ribbon/ribbon_swim_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_swim_smile.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair with straight bangs and a bright cyan inner color; cyan eyes; thin soft, muted violet ribbon bow in her hair; exactly one pair of big white headphones with cyan accents around her neck; pastel sky-blue and white bikini with cyan trim and a small violet ribbon at the hip; oversized open white zip-up hoodie with long sleeves and a cyan music-note print; white beach sandals; nothing on her wrists. Change only her facial expression to: a small, rare, genuine smile, eyes soft, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding an inflatable white swim ring with cyan stripes under one arm, the other hand giving a small wave. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 17. ribbon_swim_blush：水着：照れ（swim_blush）

- refs: `Art/Source/characters_v2/ribbon/ribbon_swim_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_swim_blush.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair with straight bangs and a bright cyan inner color; cyan eyes; thin soft, muted violet ribbon bow in her hair; exactly one pair of big white headphones with cyan accents around her neck; pastel sky-blue and white bikini with cyan trim and a small violet ribbon at the hip; oversized open white zip-up hoodie with long sleeves and a cyan music-note print; white beach sandals; nothing on her wrists. Change only her facial expression to: blushing and looking away, embarrassed, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pulling the open hoodie closed in front of her body with both sleeves, turning her face away. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 18. ribbon_swim_surprised：水着：驚き（swim_surprised）

- refs: `Art/Source/characters_v2/ribbon/ribbon_swim_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_swim_surprised.png`
- old（今の絵・見本）: なし（新しく作る）

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body; adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair with straight bangs and a bright cyan inner color; cyan eyes; thin soft, muted violet ribbon bow in her hair; exactly one pair of big white headphones with cyan accents around her neck; pastel sky-blue and white bikini with cyan trim and a small violet ribbon at the hip; oversized open white zip-up hoodie with long sleeves and a cyan music-note print; white beach sandals; nothing on her wrists. Change only her facial expression to: surprised, eyes wide open, lips slightly parted, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: leaning back a little, both sleeve-covered hands raised in front of her chest. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 19. ribbon_chibi：バトル用ちびキャラ（パー）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same snow-white hair with a cyan inner color and soft, muted violet hair ribbon, the same pastel sky-blue hoodie and navy skirt, and the big headphones around her neck. Energetic pose thrusting her open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 20. ribbon_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/ribbon/ribbon_chibi.png`
- out: `Art/Source/characters_v2/ribbon/ribbon_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/ribbon/ribbon_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the soft, muted violet hair ribbon on one side of the head sticks out as a big bow with its two tails hanging down, the cyan hair clip sits just above it, and the cyan inner color at the ends of the white bob flares out a little at the bottom. (Her headphones are around her neck, so leave them out.) Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: puffed-out cheeks, sulky, eyes looking away. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

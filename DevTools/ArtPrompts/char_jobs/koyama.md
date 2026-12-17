# 小山の立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/koyama.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/koyama.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 小山 昴（こやま すばる）（32）。攻略対象外・星見電機の若社長（宇宙人に洗脳されている。59日目に戦う）
- イメージカラー：濃紺と銀（#1F2A44）
- ワンポイント：ゆるいウェーブの紺色の髪と、仕立てのいい濃紺のスーツ、襟の小さな星のピンバッジ
- 崩れやすいので必ず守るところ：glossy dark navy-blue hair in soft loose waves with a center part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist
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

## 表（5枚）

### 1. koyama_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/koyama/koyama_normal.png`
- out: `Art/Source/characters_v2/koyama/koyama_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/koyama/koyama_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw him completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing confidently with one hand in his trouser pocket, the other hand lightly adjusting his cuff so that a sleek black smartwatch shows on his wrist, giving the viewer a calm, charming smile.

Character: a cool, handsome 32-year-old elite young company president, the founder of a fast-growing local smartwatch maker, like the stylish young CEO in a TV drama. Glossy dark navy-blue hair (clearly deep navy, not black), in soft loose waves with a neat center part, ear-length, sharp but gentle deep-indigo eyes, a clean-shaven, refined face. No glasses. A perfectly tailored dark navy three-piece suit with a crisp white shirt and a slim silver-gray tie, a tiny silver star-shaped pin on his lapel (he loves stargazing), polished black leather shoes, and a sleek black smartwatch on his left wrist. Smart, charismatic and a little mysterious, but not evil-looking. An original design, not resembling any famous anime character or real person.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. koyama_smile：笑顔（星の話）（smile）

- refs: `Art/Source/characters_v2/koyama/koyama_normal.png`
- out: `Art/Source/characters_v2/koyama/koyama_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/koyama/koyama_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy dark navy-blue hair in soft loose waves with a center part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: a warm, boyish smile, as if talking about his favorite hobby, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: pointing up at the sky with one finger, his suit jacket unbuttoned. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. koyama_sad：さみしい（sad）

- refs: `Art/Source/characters_v2/koyama/koyama_normal.png`
- out: `Art/Source/characters_v2/koyama/koyama_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/koyama/koyama_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy dark navy-blue hair in soft loose waves with a center part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: a sad, apologetic smile, eyes downcast, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: head bowed slightly, hands folded in front of him. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. koyama_blank：うつろ（洗脳）（blank）

- refs: `Art/Source/characters_v2/koyama/koyama_normal.png`
- out: `Art/Source/characters_v2/koyama/koyama_blank.png`
- old（今の絵・見本）: `Assets/Art/Characters/koyama/koyama_blank.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: glossy dark navy-blue hair in soft loose waves with a center part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist. Change only his facial expression to: an empty, expressionless face, his eyes glowing a faint, eerie blue, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: standing perfectly straight, arms hanging stiffly at his sides, the watch on his wrist glowing blue. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. koyama_chibi：バトル用ちびキャラ（チョキ）

- refs: `Art/Source/characters_v2/koyama/koyama_normal.png`
- out: `Art/Source/characters_v2/koyama/koyama_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/koyama/koyama_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same tailored navy three-piece suit, the star lapel pin and the black smartwatch, with faintly glowing blue eyes. Energetic pose thrusting a V sign with his index and middle fingers forward, as if throwing "scissors" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

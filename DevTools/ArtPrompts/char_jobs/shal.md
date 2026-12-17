# しゃるの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/shal.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/shal.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 朝倉 灯（ともる）（20）。攻略対象外・主人公の挑戦を撮る配信者
- イメージカラー：オレンジ（#F07C24）
- ワンポイント：使った形跡のないエプロン（料理をしない）
- 崩れやすいので必ず守るところ：orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone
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

## 表（6枚）

### 1. shal_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/shal/shal_normal.png`
- out: `Art/Source/characters_v2/shal/shal_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/shal/shal_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw him completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, facing the viewer, cheerfully waving with one hand and holding a smartphone in the other as if filming himself.

Character: a cheerful, puppy-like 20-year-old man who runs a tiny video channel and is always upbeat. Fluffy orange-brown hair with his bangs pinned back by two colorful hair clips, bright round orange eyes, and a wide, energetic smile. Playful streamer-style street fashion: an oversized white graphic T-shirt, a loose orange overshirt with rolled-up sleeves, baggy denim pants, and colorful high-top sneakers. A spotless orange cooking apron on top that looks like it has never been used, and a small clip-on microphone on the collar.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. shal_smile：笑顔（smile）

- refs: `Art/Source/characters_v2/shal/shal_normal.png`
- out: `Art/Source/characters_v2/shal/shal_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/shal/shal_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: a wide, energetic smile, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding his smartphone up as if filming, other hand waving big. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. shal_surprised：驚き（surprised）

- refs: `Art/Source/characters_v2/shal/shal_normal.png`
- out: `Art/Source/characters_v2/shal/shal_surprised.png`
- old（今の絵・見本）: `Assets/Art/Characters/shal/shal_surprised.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: surprised, eyes wide open, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: nearly dropping his smartphone, fumbling to catch it. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. shal_sad：寂しい笑顔（sad）

- refs: `Art/Source/characters_v2/shal/shal_normal.png`
- out: `Art/Source/characters_v2/shal/shal_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/shal/shal_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone. Change only his facial expression to: a sad smile, looking down, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: looking down at his smartphone screen, the other hand gripping the edge of his apron. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. shal_chibi：バトル用ちびキャラ（パー）

- refs: `Art/Source/characters_v2/shal/shal_normal.png`
- out: `Art/Source/characters_v2/shal/shal_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/shal/shal_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same fluffy orange-brown hair with the two colorful hair clips, the orange overshirt over the white graphic T-shirt, and the spotless orange apron. Energetic pose thrusting his open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 6. shal_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/shal/shal_chibi.png`
- out: `Art/Source/characters_v2/shal/shal_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/shal/shal_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the fluffy orange-brown hair makes a bumpy outline of round puffs, and the two colorful hair clips stick out a little. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: excited, eyes wide and sparkling, mouth open as if shouting "look at this!". Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

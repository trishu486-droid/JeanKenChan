# 主人公の立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/hero.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/hero.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- （名前はプレイヤーが決める）（20）。主人公・振られたばかりの大学生
- イメージカラー：ネイビーと黒（#2E3A59）
- ワンポイント：目が完全に隠れるほど長い前髪（目は絶対に見せない）
- 崩れやすいので必ず守るところ：jet-black hair with long, heavy bangs that completely cover his eyes (never show his eyes); open dark navy short-sleeve shirt over a white T-shirt; thin silver chain; black pants; white sneakers; chunky square deep-teal smartwatch on his left wrist with a glowing light-blue screen and two small amber buttons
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

### 1. player_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/player/player_normal.png`
- out: `Art/Source/characters_v2/player/player_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/player/player_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw him completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, standing in a relaxed, cool stance with his weight on one leg, one hand in his pants pocket and the other hanging loosely, his body turned slightly to the side, his face toward the viewer.

Character: a handsome, cool 20-year-old university student, the protagonist of a Japanese dating sim. Quiet and composed; he rarely shows his feelings. Sleek, slightly messy jet-black hair with long, heavy bangs that completely cover his eyes, so his eyes are never visible; a clean, sharp jawline and a calm, neutral mouth with the faintest hint of a smile. Tall and slim. Simple but stylish summer fashion: an open dark navy short-sleeve shirt over a plain white T-shirt, a thin silver chain necklace, black slim-fit pants, and clean white low-top sneakers. A chunky, square sports smartwatch on his left wrist, the official watch of the rock-paper-scissors tournament: a deep teal (dark blue-green) body and strap, a screen glowing soft light blue, and two small amber buttons on the side (no text, no logo on it).

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. player_smile：ふっと笑う（smile）

- refs: `Art/Source/characters_v2/player/player_normal.png`
- out: `Art/Source/characters_v2/player/player_smile.png`
- old（今の絵・見本）: `Assets/Art/Characters/player/player_smile.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: jet-black hair with long, heavy bangs that completely cover his eyes (never show his eyes); open dark navy short-sleeve shirt over a white T-shirt; thin silver chain; black pants; white sneakers; chunky square deep-teal smartwatch on his left wrist with a glowing light-blue screen and two small amber buttons. Change only his facial expression to: a small, cool half-smile; his eyes stay hidden by his bangs, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: one hand in his pants pocket, the other hand raised in a casual wave. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. player_shock：ショック（shock）

- refs: `Art/Source/characters_v2/player/player_normal.png`
- out: `Art/Source/characters_v2/player/player_shock.png`
- old（今の絵・見本）: `Assets/Art/Characters/player/player_shock.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: jet-black hair with long, heavy bangs that completely cover his eyes (never show his eyes); open dark navy short-sleeve shirt over a white T-shirt; thin silver chain; black pants; white sneakers; chunky square deep-teal smartwatch on his left wrist with a glowing light-blue screen and two small amber buttons. Change only his facial expression to: shocked, mouth hanging open; his eyes stay hidden by his bangs, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: frozen stiffly with both hands half-raised, shoulders hunched, a big drop of sweat on his temple. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. player_back：後ろ姿：イベントCGに貼る用（back）

- refs: `Art/Source/characters_v2/player/player_normal.png`
- out: `Art/Source/characters_v2/player/player_back.png`
- old（今の絵・見本）: なし（新しく作る）

```
Same character, same outfit and art style, seen from behind at a slight angle, standing with his right fist clenched at his side, facing an unseen opponent.
```

### 5. player_chibi：バトル用ちびキャラ（グー）

- refs: `Art/Source/characters_v2/player/player_normal.png`
- out: `Art/Source/characters_v2/player/player_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/player/player_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same jet-black hair with bangs covering his eyes and the same navy shirt over a white T-shirt. Energetic pose thrusting his clenched fist forward, as if throwing "rock" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

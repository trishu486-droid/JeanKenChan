# ワフワフさんの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/wafuwafu.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/wafuwafu.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- 犬飼 善三（中の人）（50）。攻略対象外・着ぐるみの怪しいおじさん（裏ボスへの導線）
- イメージカラー：くすんだ茶色（#8A6A4A）
- ワンポイント：少し古びて毛玉だらけの、たぬきの着ぐるみ。子どもにだけ配る赤い風船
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

## 表（8枚）

### 1. wafuwafu_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/wafuwafu/wafuwafu_normal.png`
- out: `Art/Source/characters_v2/wafuwafu/wafuwafu_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/wafuwafu/wafuwafu_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw it completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look.

Full-body illustration of an original visual novel character, standing in a slightly stiff pose, holding a bunch of red balloons in one paw and waving with the other.

Character: an original, slightly shabby homemade-looking mascot costume of a round, chubby tanuki (Japanese raccoon dog). Warm brown fur with a dark brown mask around the eyes, a cream-colored round belly, small round ears, and a big fluffy striped tail. Clearly old and well-worn: the fur has gone dull, matted and pilled, a few visible seams and a small mended patch, slightly faded colors. Big round black eyes with a fixed, unreadable stare, and a small red bow tie. It looks cute from far away and a little unsettling up close. An original design, not based on or resembling any existing mascot, anime, or video game tanuki character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. wafuwafu_inner：中の人：面会室の一枚絵に貼る用（inner）

- refs: `Art/Source/characters_v2/wafuwafu/wafuwafu_normal.png`
- out: `Art/Source/characters_v2/wafuwafu/wafuwafu_inner.png`
- old（今の絵・見本）: `Assets/Art/Characters/wafuwafu/wafuwafu_inner.png`

```
The man who wears the costume, without it: a short, gentle-looking man in his 50s with thinning hair, sweat-damp hair stuck to his forehead, a plain gray T-shirt, sitting tired and sad on a metal chair. Same anime art style.
```

### 3. wafuwafu_blank：今の絵と同じ表情・ポーズ（blank）

- refs: `Art/Source/characters_v2/wafuwafu/wafuwafu_normal.png`、`Assets/Art/Characters/wafuwafu/wafuwafu_blank.png`
- out: `Art/Source/characters_v2/wafuwafu/wafuwafu_blank.png`
- old（今の絵・見本）: `Assets/Art/Characters/wafuwafu/wafuwafu_blank.png`
- メモ：プロンプトが無い絵なので、今の絵を見本にしている

```
Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, the body pose and the hand gestures to match the second attached image as closely as possible. Do not copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light gray background.
```

### 4. wafuwafu_cold：今の絵と同じ表情・ポーズ（cold）

- refs: `Art/Source/characters_v2/wafuwafu/wafuwafu_normal.png`、`Assets/Art/Characters/wafuwafu/wafuwafu_cold.png`
- out: `Art/Source/characters_v2/wafuwafu/wafuwafu_cold.png`
- old（今の絵・見本）: `Assets/Art/Characters/wafuwafu/wafuwafu_cold.png`
- メモ：プロンプトが無い絵なので、今の絵を見本にしている

```
Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, the body pose and the hand gestures to match the second attached image as closely as possible. Do not copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light gray background.
```

### 5. wafuwafu_happy：今の絵と同じ表情・ポーズ（happy）

- refs: `Art/Source/characters_v2/wafuwafu/wafuwafu_normal.png`、`Assets/Art/Characters/wafuwafu/wafuwafu_happy.png`
- out: `Art/Source/characters_v2/wafuwafu/wafuwafu_happy.png`
- old（今の絵・見本）: `Assets/Art/Characters/wafuwafu/wafuwafu_happy.png`
- メモ：プロンプトが無い絵なので、今の絵を見本にしている

```
Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, the body pose and the hand gestures to match the second attached image as closely as possible. Do not copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light gray background.
```

### 6. wafuwafu_sad：今の絵と同じ表情・ポーズ（sad）

- refs: `Art/Source/characters_v2/wafuwafu/wafuwafu_normal.png`、`Assets/Art/Characters/wafuwafu/wafuwafu_sad.png`
- out: `Art/Source/characters_v2/wafuwafu/wafuwafu_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/wafuwafu/wafuwafu_sad.png`
- メモ：プロンプトが無い絵なので、今の絵を見本にしている

```
Edit the first attached image. Keep the same character exactly as in the first image: same face, hair, outfit, colors, art style, body proportions and full-body framing. Change only the facial expression, the body pose and the hand gestures to match the second attached image as closely as possible. Do not copy the second image's art style. Do not add any new objects, text, logos or effects. Plain solid light gray background.
```

### 7. wafuwafu_chibi：バトル用ちびキャラ（パー）

- refs: `Art/Source/characters_v2/wafuwafu/wafuwafu_normal.png`
- out: `Art/Source/characters_v2/wafuwafu/wafuwafu_chibi.png`
- old（今の絵・見本）: `Assets/Art/Characters/wafuwafu/wafuwafu_chibi.png`
- メモ：白い背景

```
Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, keeping the same shabby, matted tanuki costume, the fixed round black eyes and the small red bow tie. Energetic pose thrusting its open palm forward, as if throwing "paper" in rock-paper-scissors. Same clean lineart and flat cel shading. Plain white background.
```

### 8. wafuwafu_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/wafuwafu/wafuwafu_chibi.png`
- out: `Art/Source/characters_v2/wafuwafu/wafuwafu_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/wafuwafu/wafuwafu_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the head of the shabby tanuki mascot costume, the biggest piece: the two round ears stick up on top, and the cheek fur puffs out a little at both sides; keep the dull, matted fur and a small mended patch. It is a costume head, so the face does not change. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: the same fixed round black eyes and blank costume face as always. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

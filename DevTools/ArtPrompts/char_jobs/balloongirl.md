# 風船の女の子の立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/balloongirl.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/balloongirl.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- （名前は出さない）（7）。攻略対象外・ワフワフさんに一度も負けない子（宇宙人の本当の狙い）
- イメージカラー：赤（風船）と水色（#E0413A）
- ワンポイント：赤い風船と、水色のボーダーTシャツ
- 崩れやすいので必ず守るところ：a small 7-year-old child, about 4.5 heads tall; fair light skin (not tanned); black hair in two short pigtails with light-blue hair ties; dark-brown eyes; band-aid on one cheek; straw hat with a light-blue ribbon; light-blue and white striped T-shirt; navy shorts; small cat-face crossbody pouch; white sneakers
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

## 表（3枚）

### 1. girl_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/girl/girl_normal.png`
- out: `Art/Source/characters_v2/girl/girl_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/girl/girl_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw her completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Child proportions: a small elementary-school child about 7 years old, about 4.5 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, and a gentle, lively expression.

Full-body standing illustration of an original visual novel character, standing with her feet apart, holding the string of one red balloon in one hand and making a proud V sign with the other.

Character: an ordinary, energetic little girl about 7 years old who lives in the neighborhood. Fair, light skin like other Japanese children, with only slightly rosy cheeks (not tanned, not dark-skinned). Black hair in two short, bouncy pigtails tied with light-blue hair ties, big round dark-brown eyes, a band-aid on one cheek. A straw hat with a light-blue ribbon pushed back on her head, a light-blue and white horizontal-striped T-shirt, navy blue shorts, a small crossbody pouch shaped like a cat's face, white socks, and white sneakers with light-blue lines. One red balloon on a white string floats above her. A cool, sporty, boyish summer look in blue and white, so the red balloon stands out. No yellow clothes, no denim, no overalls, no sunflowers, no skirt. Nothing that looks like a ghost story or a doll. An original design, not resembling any famous anime character.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. girl_happy：にっこり（勝った）（happy）

- refs: `Art/Source/characters_v2/girl/girl_normal.png`
- out: `Art/Source/characters_v2/girl/girl_happy.png`
- old（今の絵・見本）: `Assets/Art/Characters/girl/girl_happy.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: a small 7-year-old child, about 4.5 heads tall; fair light skin (not tanned); black hair in two short pigtails with light-blue hair ties; dark-brown eyes; band-aid on one cheek; straw hat with a light-blue ribbon; light-blue and white striped T-shirt; navy shorts; small cat-face crossbody pouch; white sneakers. Change only her facial expression to: a big, proud smile showing a missing front tooth, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding the balloon string up high with one hand and waving with the other. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. girl_sad：さみしい（しぼんだ風船）（sad）

- refs: `Art/Source/characters_v2/girl/girl_normal.png`
- out: `Art/Source/characters_v2/girl/girl_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/girl/girl_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: a small 7-year-old child, about 4.5 heads tall; fair light skin (not tanned); black hair in two short pigtails with light-blue hair ties; dark-brown eyes; band-aid on one cheek; straw hat with a light-blue ribbon; light-blue and white striped T-shirt; navy shorts; small cat-face crossbody pouch; white sneakers. Change only her facial expression to: quiet and lonely, looking down, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding the string of a deflated, shriveled red balloon that hangs limply by her feet, other hand clutching the strap of her cat pouch. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

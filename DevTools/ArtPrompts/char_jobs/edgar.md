# エドガーの立ち絵の作り直し（Codex 用の仕事表）

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。全体の一覧は [README.md](README.md)。

## 進め方（1枚ずつ、本人が見て OK なら次へ）

1. 下の「最初に送る文」を Codex に貼る。Codex は1番を作って止まる
2. 本人が見て、よければ「OK、次」を貼る。Codex は out の絵がまだ無い番号のうち、いちばん小さいものを1枚作って止まる
3. だめなら「やり直し」を貼って、気になる所を一言そえる
4. 全部の番号の out がそろったら、このキャラは終わり。一覧（README.md）の次のキャラへ

**最初に送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/edgar.md を読んで、「Codex へのお願い」の通りに、1番だけ作って止まって見せて。
```

**OK のときに送る文**

```
OK。DevTools/ArtPrompts/char_jobs/edgar.md で、out の絵がまだ無い番号のうち、いちばん小さいものを1枚だけ作って止まって見せて。
```

**やり直しのときに送る文**（「」の中を書きかえる）

```
やり直し。さっきの番号を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」
```

## キャラの決まり

- （ジャンク屋の店主）（41）。攻略対象外・デンキ街のジャンク屋の店主（宇宙人への対抗手段をくれる）
- イメージカラー：ネオングリーンとさび色（#7CFC4A）
- ワンポイント：ネオングリーンのモヒカンと、両腕にじゃらじゃら巻いた分解途中のスマートウォッチ
- 崩れやすいので必ず守るところ：neon-green mohawk with shaved sides; thick sideburns and stubble; light-green eyes; orange-lensed welding goggles on his forehead; tiny antenna over one ear; rust-orange jumpsuit tied at the waist over a black tank top; soldering iron in a holster; opened-up smartwatches on both forearms; fingerless gloves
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

### 1. edgar_normal：通常の立ち絵（ほかの絵は全部これを元にする）

- refs: `Art/Source/characters_v2/ribbon/ribbon_normal.png`、`Assets/Art/Characters/edgar/edgar_normal.png`
- out: `Art/Source/characters_v2/edgar/edgar_normal.png`
- old（今の絵・見本）: `Assets/Art/Characters/edgar/edgar_normal.png`
- メモ：いちばん大事な1枚。ここで絵柄と見た目を本人に決めてもらう

```
The first attached image is the art-style reference: match its art style exactly (the same thin, colored lineart, soft pastel palette, glossy layered eyes, fine hair strands, soft shading with a light glow, the same amount of fine detail in the clothes, and the same plain light gray background and full-body framing). Do not copy that girl's face, hair, outfit or body shape: the body shape and bust size must follow the written description below, not the reference image. The second attached image shows this character's design: keep the same hairstyle, outfit, accessories and colors as in it, but redraw him completely from scratch in the new art style; do not keep the old picture's art style, line weight, shading or face. Give the clothes as much fine detail as the face and hair (soft folds, small trims, lines or accents), with light, airy colors.

Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims (bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned anime look. Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural eyebrows, no makeup, no blush.

Full-body standing illustration of an original visual novel character, leaning toward the viewer with a huge, mischievous grin, one hand raised in a dramatic "listen to this!" gesture with the index finger up, the other hand twirling a soldering iron like a gunslinger.

Character: a tall, wiry, wildly eccentric man around 40 who runs a cluttered junk electronics shop and is obsessed with UFOs and gadgets. Loud, theatrical and unforgettable, a little suspicious at first glance but clearly lovable. A neon-green mohawk with shaved sides, thick sideburns, a sharp jaw with stubble, wide light-green eyes full of excitement, and a big toothy grin. Chunky orange-lensed welding goggles pushed up on his forehead and a tiny homemade antenna clipped over one ear. A rust-orange mechanic's jumpsuit with the top half pulled down and tied at the waist by the sleeves, over a black tank top; a work belt with a soldering iron holstered like a pistol, pliers and coiled wires; heavy, scuffed boots. Both forearms are covered in several opened-up smartwatches and cable bracelets, and fingerless work gloves. Patches shaped like planets, rockets and a flying saucer (pictures only, no text) on the jumpsuit. An original character, not resembling any famous character from anime, film or video games.

No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos (for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. Portrait orientation, 2:3.
```

### 2. edgar_happy：得意げ（happy）

- refs: `Art/Source/characters_v2/edgar/edgar_normal.png`
- out: `Art/Source/characters_v2/edgar/edgar_happy.png`
- old（今の絵・見本）: `Assets/Art/Characters/edgar/edgar_happy.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neon-green mohawk with shaved sides; thick sideburns and stubble; light-green eyes; orange-lensed welding goggles on his forehead; tiny antenna over one ear; rust-orange jumpsuit tied at the waist over a black tank top; soldering iron in a holster; opened-up smartwatches on both forearms; fingerless gloves. Change only his facial expression to: a proud, beaming toothy grin with his chest puffed out, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: hands on his hips, chest puffed out, the soldering iron back in its holster. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 3. edgar_sad：落ち込む（ノー…）（sad）

- refs: `Art/Source/characters_v2/edgar/edgar_normal.png`
- out: `Art/Source/characters_v2/edgar/edgar_sad.png`
- old（今の絵・見本）: `Assets/Art/Characters/edgar/edgar_sad.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neon-green mohawk with shaved sides; thick sideburns and stubble; light-green eyes; orange-lensed welding goggles on his forehead; tiny antenna over one ear; rust-orange jumpsuit tied at the waist over a black tank top; soldering iron in a holster; opened-up smartwatches on both forearms; fingerless gloves. Change only his facial expression to: dismayed and heartbroken, eyebrows drooping, mouth open in a silent "no", with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: both hands pressed against his cheeks, shoulders slumped, mohawk drooping a little. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 4. edgar_serious：真剣（機械の話）（serious）

- refs: `Art/Source/characters_v2/edgar/edgar_normal.png`
- out: `Art/Source/characters_v2/edgar/edgar_serious.png`
- old（今の絵・見本）: `Assets/Art/Characters/edgar/edgar_serious.png`

```
Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, accessories, colors, art style, body proportions, and full-body framing at the same size. The hairstyle and bangs must stay exactly as in the attached image. Keep these details unchanged: neon-green mohawk with shaved sides; thick sideburns and stubble; light-green eyes; orange-lensed welding goggles on his forehead; tiny antenna over one ear; rust-orange jumpsuit tied at the waist over a black tank top; soldering iron in a holster; opened-up smartwatches on both forearms; fingerless gloves. Change only his facial expression to: suddenly sharp and serious, the orange welding goggles pulled down over his eyes, with a clean face and no extra lines or marks on it. Also change the body pose and hand gestures to match the emotion: holding a tiny circuit board up to the light with tweezers. Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, symbols, motion lines, or effects. Plain solid light gray background.
```

### 5. edgar_tanuki：たぬきゲームの顔

- refs: `Art/Source/characters_v2/edgar/edgar_chibi.png`
- out: `Art/Source/characters_v2/edgar/edgar_tanuki.png`
- old（今の絵・見本）: `Assets/Art/Characters/edgar/edgar_tanuki.png`
- メモ：白い背景。顔だけ

```
Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: the neon-green mohawk stands up on top as one big chunky fin, the orange-lensed welding goggles sit on the forehead and stick out a little, and the tiny homemade antenna over one ear sticks out as a short thick nub. Draw him in a simple chibi style (big head, big eyes, thick lines, flat colors) so he matches the other pieces. Let these parts stick out clearly past the round shape of the head so the outline is bumpy and uneven. Expression: a huge mischievous toothy grin, eyes wide with excitement. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. Plain white background, the head centered with plenty of empty space around it.
```

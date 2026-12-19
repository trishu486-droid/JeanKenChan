# イベントCGと背景の仕事表（ChatGPT の Dots 用）

このファイルは `python3 DevTools/ArtPrompts/cg_jobs.py` が作る。手で直さない。

## お願い

- 絵のファイル（.png）は Git LFS に入っている。開くと中身のない小さいファイルに見えるときは、`git lfs pull` で取ってきてから使う
- 下の表を上から順に、画像生成で1枚ずつ作る。`refs` のファイルを参考の絵として渡し、`prompt` をそのまま使う（英語のまま、言いかえない）
- `refs` は、プロンプトに出てくる順（first attached image、second attached image …）に並んでいる。この順のまま渡す。`refs` が空の絵は、何も貼らずに作る
- できた絵は `out` に PNG で保存する（16:9 の横長）。前にあった絵は上書きせず、`_old` を付けて残す
- 人物の顔・髪・服が `refs` の立ち絵と違ったり、手や足がくずれていたら、作り直す
- 主人公（player_normal）は黒髪で、前髪で目が見えない。目は描かない
- 絵の中に字・ロゴを入れない（看板・うちわ・テレビの画面も、形だけ）
- 全部できたら止まって、本人に見せる。できた絵は本人がダウンロードできるようにする。ゲームへの取り込みはしない
- `Assets/Scripts/Game/` とデータのファイルは触らない。git の commit と push はしない
- 引退ライブ（cg_run_private_live）・決勝の井上（cg_inoue_finals）・屋敷の窓（cg_mea_rescue）は、映像の仕事表（`movie_jobs.md`）で作る
- 表は3つに分かれている：「彼女のCG」「ほかのCG」「背景」。頼まれた分だけ作る
- 最後の「背景：」の絵は人物なし。`refs` に前の背景の out があるときは、その絵ができてから貼って作る（同じ浜に見えるように）

# 彼女のCG（1人5枚。2026-12-19 本人が選んだ）

## cg_ribbon_neighbor：隣の台の店員さん（りぼん・序盤）

- refs: `Assets/Art/Characters/ribbon/ribbon_normal.png`
- out: `Art/Source/backgrounds/cg_ribbon_neighbor.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

The rhythm-game corner of a busy arcade in an electric-town district in the evening, colorful neon and screens showing only abstract shapes and falling notes. Two identical rhythm-game cabinets stand side by side in a straight row, facing the same way, and the camera looks at both from behind and a little to the side at the same angle, so both players and both screens are seen the same way. At the left cabinet, the hero sits with his hands resting on the edge of the panel, turning only his head toward his neighbor in surprise. At the right cabinet, the young woman from the attached image, on her day off, plays with lightning-fast hands; her fingertips are really pressing down the glowing round buttons. Her headphones are on her ears, the small, muted violet ribbon bow is in her snow-white hair, eyes calm and half-closed, the faintest smile. No name tag on her hoodie. Cool and a little magical: the moment he learns that she is the top-ranked player.

Camera: from behind the two players at shoulder height, a little to the left; both cabinets in the same straight row and the same perspective; framed from their heads down to the button panels.
```

## cg_ribbon_festival：夏祭り、パーカーで射的（りぼん）

- refs: `Assets/Art/Characters/ribbon/ribbon_normal.png`
- out: `Art/Source/backgrounds/cg_ribbon_festival.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A summer festival at night: strings of red and white paper lanterns, a crowd in yukata blurred in the background, a taiko drum stage glowing far off. Seen from the side and a little in front of a shooting-gallery counter: the young woman from the attached image, in her usual hoodie and skirt (not a yukata, no name tag), leans over the counter and aims a toy cork gun with calm, perfect focus, one eye closed; a small round cork has just popped out of the muzzle and flies out of the picture. The shelf of prizes is outside the picture; we only see the counter, her and the hero. Beside her, the hero watches, impressed, holding a clear bag of the prizes she has already won. Warm lantern light, cool and cute.

Camera: at eye level from the customer side of the counter, a little to her front-left; the counter runs straight across the picture; framed from the waist up for both people; no prize shelf in view.
```

## cg_ribbon_beach：海、浮き輪（りぼん）

- refs: `Assets/Art/Characters/ribbon/ribbon_swim_normal.png`
- out: `Art/Source/backgrounds/cg_ribbon_beach.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A bright summer beach with clear turquoise water and white sand, the shore and beach umbrellas a little behind. The young woman from the attached image, in the same swimsuit (she has left the white hoodie and the headphones on the sand for the water), floats in a big pastel inner tube: she is inside the ring, her body goes down through the hole of the tube into the water, and her arms rest on the top of the tube in front of her. She looks up at the hero with a small, satisfied, sleepy smile. The hero stands waist-deep in the water beside her in plain dark navy swim trunks, bare-chested (no shirt, no T-shirt), holding the tube so she does not drift. Sparkling water and light reflections, calm and sweet.

Camera: at water level from the side, a few steps away; the inner tube is a flat ring lying on the water; both shown from the chest up.
```

## cg_ribbon_movie：映画で寝る（りぼん）

- refs: `Assets/Art/Characters/ribbon/ribbon_eyesclosed.png`
- out: `Art/Source/backgrounds/cg_ribbon_movie.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

Inside a dark movie theater, seen from the front, from below the big screen: the screen is behind the camera, and its soft blue-white light shines straight onto the two of them and the rows of seats behind them; there is no other light. The young woman from the attached image has fallen fast asleep with her head on the hero's shoulder, mouth slightly open, her headphones around her neck, one sleeve-covered hand still holding a half-eaten bucket of popcorn on her lap. No name tag on her hoodie. The hero sits stiffly upright and stares at the screen, not daring to move; both of his hands rest naturally on his knees. A few empty seats around them. Quiet, warm and a little funny.

Camera: from the front at seat height, facing the two of them, as if from the screen; the row of seats runs straight across the picture; framed from their heads to their laps.
```

## cg_ribbon_number1：2人ともナンバーワン（りぼん）

- refs: `Assets/Art/Characters/ribbon/ribbon_smile.png`
- out: `Art/Source/backgrounds/cg_ribbon_number1.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A riverbank at sunset in late summer, the grassy slope and the river glowing gold, a railway bridge far off. The hero and the young woman from the attached image sit side by side on the slope, turned toward each other, very close: their faces are only a hand's width apart and they look straight into each other's eyes. She has a gentle, shy smile, cheeks red; her own wrist is free of bandages. No name tag on her hoodie. Warm backlight between them, the wind moving the grass and the small, muted violet ribbon bow in her snow-white hair. Quiet, tender and full of promise.

Camera: at their eye level from the side, close up; both faces in profile, filling the middle of the picture; the river and the bridge softly blurred behind.
```

## cg_nana_courtyard：夜の中庭（なーちゃん）

- refs: `Assets/Art/Characters/nana/nana_hospital_smile.png`
- out: `Art/Source/backgrounds/cg_nana_courtyard.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A hospital courtyard at night: a small garden with trimmed hedges, a bench and a path lit by a few low lamps, the hospital building's windows mostly dark, a clear sky full of stars. The young woman from the attached image, in her hospital pajamas and cardigan, crouches with the hero behind a hedge, hiding from a nurse whose flashlight beam sweeps along the path in the background. They are pressed very close together; she holds a finger to her lips and looks up at him with a mischievous, blushing smile. The hero, seen from the side, freezes. Cool blue night light and warm lamp glow, tense and sweet.

Camera: low, at crouching height, from the side, close up; the hedge in the foreground at the bottom, the path and the flashlight beam behind them.
```

## cg_nana_festival：夏祭り、光る腕輪（なーちゃん）

- refs: `Assets/Art/Characters/nana/nana_smile.png`
- out: `Art/Source/backgrounds/cg_nana_festival.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A summer festival at night: rows of food stalls under red and white paper lanterns, a crowd blurred in the background. The young woman from the attached image, with a bag of cotton candy and a water-balloon yo-yo hanging from her wrist, holds up her arm to show off a cheap glowing bracelet (thin rings of light in pink, green and blue) with a proud grin and her small fang. Right behind her, a stall sells dozens of the very same glowing bracelets. The hero beside her looks half fed up, half smiling. Lantern light and glow colors, lively and cute.

Camera: at eye level, a few steps in front of her; her raised arm and bracelet in the upper middle; the stall of bracelets straight behind.
```

## cg_nana_beach：海、波打ちぎわ（なーちゃん）

- refs: `Assets/Art/Characters/nana/nana_swim_smile.png`
- out: `Art/Source/backgrounds/cg_nana_beach.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A summer beach in the late afternoon, the light turning golden over the sea. At the water's edge, the young woman from the attached image, in the same swimsuit, stands ankle-deep as a small wave washes over her feet; she laughs at how cold it is, holding her hair back with one hand and reaching back toward the hero with the other. The hero stands on the wet sand a step behind her. The thin hospital wristband on her left wrist catches the light. Sparkling, happy, and a little fragile.

Camera: low, near the water, from the side; the waves come in from the side of the picture; she is in the middle, full body.
```

## cg_nana_couple：一生のお願い（なーちゃん）

- refs: `Assets/Art/Characters/nana/nana_hospital_tearsmile.png`
- out: `Art/Source/backgrounds/cg_nana_couple.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A hospital room in the evening, orange light through the window. The windowsill is crowded with a small trophy, an acrylic character stand and a photo from a maid café day. The young woman from the attached image, in hospital clothes, sits on the bed and holds the hero's sleeve with both hands, looking up at him with a shy, serious, slightly teary smile, cheeks red. The hero stands beside the bed, seen from the side, his eyes hidden by his bangs.

Camera: at sitting eye level from the side of the bed, medium shot; the bed runs straight across the picture; her face and her hands on his sleeve in the middle.
```

## cg_nana_maid：一日だけのメイド（なーちゃん）

- refs: `Assets/Art/Characters/nana/nana_maid_smile.png`、`Assets/Art/Characters/mea/mea_smile.png`
- out: `Art/Source/backgrounds/cg_nana_maid.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

Inside a cute pastel maid café with cream walls, pink accents and warm lights. The young woman from the first attached image, in her maid outfit, stands at a table and makes a heart shape with both hands over a plate of omelette rice with a ketchup heart on top, her face bright red but giving it everything, eyes squeezed shut. Behind her, the experienced maid from the second attached image claps and cheers her on with a wink. In the foreground the hero sits at the table, seen from behind and to the side. Bright, sweet and comical.

Camera: from across the table at sitting eye level, facing her; the table runs straight across the bottom; the plate in front of her, the other maid just behind her.
```

## cg_mea_beach：海、はじめての海（めあ）

- refs: `Assets/Art/Characters/mea/mea_swim_smile.png`
- out: `Art/Source/backgrounds/cg_mea_beach.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A bright summer beach with clear turquoise water and white sand. The young woman from the attached image, in the same swimsuit and sheer long-sleeved cover-up, stands at the water's edge with one foot in a small wave, the first time she has ever been in the sea, and looks back at the hero over her shoulder with a sweet, teasing smile, cheeks pink. A half-built sandcastle on the sand nearby. No bruises or marks anywhere. Bright and happy.

Camera: at eye level from the sand, a few steps behind the hero; she is in the middle, full body, looking back at the camera.
```

## cg_mea_festival：夏祭り、金魚すくい（めあ）

- refs: `Assets/Art/Characters/mea/mea_casual_smile.png`
- out: `Art/Source/backgrounds/cg_mea_festival.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A summer festival at night: rows of food stalls under red and white paper lanterns, a crowd blurred in the background. At a goldfish-scooping stall, the young woman from the attached image, in her casual clothes (not a yukata), crouches by the shallow blue tub and proudly holds up a small clear plastic bag with three red goldfish toward the hero, beaming. The hero crouches beside her, holding a torn paper scoop. Lantern light reflects in the water. Warm, happy and a little teasing.

Camera: low, at crouching height, from across the goldfish tub; the tub's rim runs straight across the bottom; both faces clear.
```

## cg_mea_suzu：しゃるとすず（めあ・序盤）

- refs: `Assets/Art/Characters/mea/mea_casual_smile.png`、`Assets/Art/Characters/suzu/suzu_normal.png`、`Assets/Art/Characters/shal/shal_smile.png`
- out: `Art/Source/backgrounds/cg_mea_suzu.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A sunny station-front plaza on a summer afternoon, trees and a small fountain behind. The young woman from the first attached image, in her casual clothes, crouches down and happily ruffles the face of the scruffy gray miniature schnauzer from the second attached image, which sits with a deadpan, old-man expression. Behind them, the young man from the third attached image films them with a smartphone on a selfie stick, looking flustered. The hero stands at the side, smiling. Bright, funny and gentle.

Camera: low, at the height of a crouching person, a few steps in front of her; the dog and her face large in the picture; the other two smaller behind and to the side.
```

## cg_mea_discharge：お母さんの退院（めあ）

- refs: `Assets/Art/Characters/mea/mea_casual_smile.png`
- out: `Art/Source/backgrounds/cg_mea_discharge.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

In front of the entrance of a hospital on a bright summer morning, green trees and a clear sky. The young woman from the attached image, in her casual clothes, has just tied a small pink ribbon onto the small heart charm on the hero's wrist device; she still holds his wrist with both hands and smiles up at him, happy and a little teary. A step behind her, her mother, a gentle, slender woman in her late forties with long dark-brown hair tied low, in a pale cardigan and holding a small bouquet, smiles warmly at them. Soft, bright and full of relief.

Camera: at eye level from the side, medium shot; the two of them in front, the mother a step behind between them; the hospital entrance straight behind.
```

## cg_mea_cheki：じゃんけんチェキ（めあ・序盤）

- refs: `Assets/Art/Characters/mea/mea_smile.png`
- out: `Art/Source/backgrounds/cg_mea_cheki.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

Inside a cute pastel maid café with cream walls, pink accents and warm lights. Seen from the point of view of the instant camera: the young woman from the attached image, in her maid outfit, poses for an instant photo (cheki) side by side with the hero. Together they make one heart shape with their hands between them: she makes her half perfectly, he makes the other half awkwardly. She leans toward him with a teasing, confident smile; he looks stiff and embarrassed. Soft camera-flash light. Sweet and funny.

Camera: straight on at chest height, like the instant camera itself; both people from the waist up, centered; a plain café wall behind them.
```

## cg_inoue_beach：海、平日の昼なら空いてる（井上）

- refs: `Assets/Art/Characters/inoue/inoue_swim_normal.png`
- out: `Art/Source/backgrounds/cg_inoue_beach.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A crowded summer beach at midday under a bright blue sky, clear turquoise water and white sand, colorful beach umbrellas and people all around. Under a big beach umbrella, the young woman from the attached image, in the same swimsuit with the open white beach shirt slipped down off her shoulders, sits on a beach towel in the shade with her back half turned to the hero. Without looking at him, she holds the small tube of sunscreen out to him over her shoulder, glasses on, cheeks faintly red, trying to look cool and rational. The hero stands frozen beside the towel. Bright summer light and the umbrella's cool shade. No text on the tube.

Camera: at standing eye level from behind and to the side of the hero, looking down a little at her on the towel under the umbrella; the bright sea and the crowded beach behind her.
```

## cg_inoue_festival：夏祭り、端っこを歩く（井上）

- refs: `Assets/Art/Characters/inoue/inoue_normal.png`
- out: `Art/Source/backgrounds/cg_inoue_festival.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A summer festival at night, seen from its quiet edge: the bright, crowded street of stalls and red and white paper lanterns glows on one side, while the young woman from the attached image walks along the dim edge by an old stone wall, away from the crowd. The lantern lights reflect in her glasses. She glances sideways at the hero walking next to her with a cool, slightly amused look, as if she is reading his habits. A calm, quiet moment between them.

Camera: at eye level from slightly in front of them as they walk toward the camera; the stone wall on one side, the bright stalls on the other side.
```

## cg_inoue_towel：タオルを借りる（井上）

- refs: `Assets/Art/Characters/inoue/inoue_blush.png`
- out: `Art/Source/backgrounds/cg_inoue_towel.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

The small entrance hall (genkan) of an apartment on a rainy summer evening, the front door still open behind to heavy rain and a gray street. The young woman from the attached image, soaked from the rain, stands just inside and holds out a fluffy white towel to the hero while her own hair drips. Her black-rimmed glasses are completely fogged up white, so her eyes cannot be seen, and her cheeks are red. The hero, also soaked, stands at the doorway and takes the towel. Warm hallway light against the cool rain: an awkward, close moment.

Camera: from inside the hallway at eye level, looking toward the open door; she is near the camera, the hero in the doorway; the door frame straight.
```

## cg_inoue_aan：あーん（井上）

- refs: `Assets/Art/Characters/inoue/inoue_blush.png`
- out: `Art/Source/backgrounds/cg_inoue_aan.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A grassy riverbank on a sunny summer afternoon, the river sparkling and a bridge far off. The young woman from the attached image sits next to the hero on the grass with a plastic container of homemade pudding on her lap. She holds out a spoonful of pudding to his mouth, staring at the spoon with a serious, focused face, glasses on, while her cheeks are slightly red. The hero, seen from the side, leans in, startled. Soft, cute and awkward.

Camera: at sitting eye level from the side, close up; both faces and the spoon between them in the middle of the picture.
```

## cg_inoue_confess：優勝インタビューのあと、井上が呼ぶ

- refs: `Assets/Art/Characters/inoue/inoue_noglasses.png`、`Assets/Art/Characters/inoue/inoue_shy.png`
- out: `Art/Source/backgrounds/cg_inoue_confess.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

Right after the final, in the arena. Gold confetti still drifts through the spotlights over the stage in the background, where the victory interview has just ended, and the crowd is still cheering. In the dim side passage near the stage, the young woman from the attached image, without glasses, leans out from the shadow and looks back at the viewer, cheeks red, a small, embarrassed but happy smile, one hand slightly raised as if calling "over here."

Camera: at eye level from the hero's side of the passage, medium shot; she leans out from the left edge of the shadow; the bright stage far behind her.
```

## cg_rui_goods：グッズ売り場の男の子（るい・序盤）

- refs: `Assets/Art/Characters/rui/rui_surprised.png`、`Assets/Art/Characters/otaku/otaku_angry.png`
- out: `Art/Source/backgrounds/cg_rui_goods.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

The merchandise table in the lobby of a small underground live house before a show: pin badges, towels and posters showing only abstract shapes and stars, a line of fans, warm lobby lights. The young man from the first attached image, in his black cap and with his black face mask pulled up over his nose and mouth, shrinks back as the big fan from the second attached image points his glow stick at him accusingly. The hero steps in between them from the side, one arm out to shield him, seen from a three-quarter back angle. Under the cap brim, light-blue eyes look up at the hero in surprise.

Camera: at eye level from the side of the merchandise table, medium shot; the table runs straight along the back; the three people from the waist up.
```

## cg_rui_festival：夏祭り、キツネのお面（るい）

- refs: `Assets/Art/Characters/rui/rui_smile.png`
- out: `Art/Source/backgrounds/cg_rui_festival.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A summer festival at night: rows of food stalls under red and white paper lanterns, a crowd blurred in the background, the first fireworks just blooming in the sky. The young man from the attached image, without his cap tonight, wears a plain white festival fox mask pushed up on the side of his head and his black face mask pulled down to his chin. He holds out a plastic tray of yakisoba to share, split unevenly so the hero gets the bigger half, and smiles softly at him. Lantern light on his face, gentle and warm.

Camera: at eye level from in front of him, medium shot; the yakisoba tray held out toward the camera and the hero.
```

## cg_run_beach：海、今日だけ、るんで（るん）

- refs: `Assets/Art/Characters/run/run_swim_smile.png`
- out: `Art/Source/backgrounds/cg_run_beach.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A bright summer beach with clear turquoise water and white sand. The idol from the attached image, in the same swimsuit with long mint-green twin tails, stands at the water's edge turned toward the hero, hands clasped behind her back, with a shy, happy, slightly nervous smile, as if asking "is this okay?" The hero, seen from behind in the foreground, is caught completely off guard. Sparkling water, a clear blue sky, bright and a little bashful.

Camera: at eye level from behind the hero's shoulder; she stands in the middle, full body, facing the camera.
```

## cg_rui_outside：高架下で、ほんとの名前（るい）

- refs: `Assets/Art/Characters/rui/rui_sad.png`
- out: `Art/Source/backgrounds/cg_rui_outside.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

Dusk under an elevated railway in the electric-town district: concrete pillars, the underside of the tracks, a train with lit windows passing overhead, an orange sky at the end of the street and neon just starting to glow. The young man from the attached image stands facing the hero. He has just taken off his black cap and holds it against his chest, his black face mask pulled down to his chin, eyes wet with tears but smiling softly; his short black hair moves in the wind of the passing train. The hero stands in the foreground, seen from behind. Quiet and honest, a turning point.

Camera: at eye level from behind the hero's shoulder; the street and the elevated tracks go straight back into the distance; he is in the middle.
```

## cg_rui_cap：おそろいの帽子（るい）

- refs: `Assets/Art/Characters/rui/rui_smile.png`
- out: `Art/Source/backgrounds/cg_rui_cap.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A busy pedestrian street of an Akihabara-like electric town on a sunny afternoon, shop signs with only abstract shapes. The young man from the attached image and the hero wear exactly the same brand-new black baseball caps. He has just put the cap on the hero's head himself and is fixing the brim, smiling happily, while two girls passing by in the background point at them and whisper with smiles. The hero looks embarrassed, his eyes hidden by his bangs and the brim. Bright and playful.

Camera: at eye level from the front, medium shot of both from the waist up; the passers-by small in the background.
```

# ほかのCG（男友だち・大会・宇宙人などは、あとで選び直す）

## cg_wafu_meet：風船を配るたぬき（出会い）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_normal.png`、`Assets/Art/Characters/girl/girl_normal.png`
- out: `Art/Source/backgrounds/cg_wafu_meet.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A blazing summer afternoon in the pedestrian-only main street of an Akihabara-like electric town, heat haze over the asphalt, colorful shop signs with only abstract shapes. The shabby tanuki mascot costume from the attached image hands red balloons to a crowd of happy children. In front of it, a small girl (the girl from the attached image) has just won rock-paper-scissors against the mascot and throws both arms up in triumph, while the mascot holds out its losing paw. A little apart, the hero has just asked to play too, pointing at himself; the mascot keeps its body toward the children and only turns its head away from him, coldly snubbing him, and does not offer him a balloon. Bright, cheerful and a little funny.
```

## cg_run_reveal：ステージの上で、ウィッグが落ちる（るんの正体）

- refs: `Assets/Art/Characters/run/run_surprised.png`、`Assets/Art/Characters/rui/rui_surprised.png`
- out: `Art/Source/backgrounds/cg_run_reveal.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A small, packed underground live house. A scuffle breaks out in the front row, and the idol from the attached image leans far out from the edge of the stage, one hand stretched toward the crowd to stop the fight. In that instant her soft pastel mint-green twin-tail wig slips off and hangs in mid-air, revealing short black hair underneath: the young man from the second attached image, wide-eyed. Frozen moment: the crowd's glow sticks stop in the air, every face turned to the stage, pastel blue and pink stage lights cutting through the haze, a few loose strands of the wig glittering in the light.
```

## cg_tanuki_alley：路地裏のたぬき（目が青く光る）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_blank.png`
- out: `Art/Source/backgrounds/cg_tanuki_alley.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

Night in a narrow back alley of an Akihabara-like electric town, wet pavement, tangled cables and air conditioner units, pink and cyan neon spilling in from the main street. The shabby tanuki mascot costume from the attached image crouches at the back door of an electronics shop, its arms full of stolen circuit boards, and slowly turns its head toward the viewer; its eyes glow an eerie blue. In the near foreground, the hero's wrist device lights up blue by itself. Creepy, but a little sad.
```

## cg_wafu_news：逮捕のニュース（夜の部屋のテレビ）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_blank.png`
- out: `Art/Source/backgrounds/cg_wafu_news.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

The hero's small apartment room at night, lit only by a TV. On the TV screen, a night news report: the shabby tanuki mascot costume from the attached image is being led to a police car by two officers, red lights flashing. It does not resist at all; its head is tilted back, looking up at the night sky. The hero's silhouette sits in the dark in the foreground, seen from behind, frozen. The TV is the focus.
```

## cg_interrogation：面会室のワフワフさん（中の人）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_inner.png`
- out: `Art/Source/backgrounds/cg_interrogation.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

An ordinary, slightly old visiting room in a Japanese police station with flat pale mint-green walls, morning light. Behind a wide glass window in a silver aluminum frame, with a small round speaking hole, sits the tired middle-aged man from the attached image, the person inside the mascot costume, smiling faintly and a little sadly. The hero's reflection is faint on the glass.
```

## cg_antenna：峠の草むらのアンテナ

- refs: なし
- out: `Art/Source/backgrounds/cg_antenna.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

Night at the far end of a mountain pass, tall summer grass under a starry sky, the lights of the city glittering far below. The hero's hands part the grass to reveal a crooked homemade antenna built from scavenged electronic parts: an amplifier wrapped round and round with wire, half-finished, a tiny red light blinking at its base, and a single strand of brown tanuki-costume fur stuck at its base. Quiet and ominous.
```

## cg_koyama_touge：峠の上の小山社長（決勝前夜）

- refs: `Assets/Art/Characters/koyama/koyama_blank.png`
- out: `Art/Source/backgrounds/cg_koyama_touge.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

The summit of a mountain pass at night, the lights of a huge city spread far below and a sky full of stars. Beside a now fully built, tall homemade antenna that hums with pale blue light, stands the handsome young company president from the attached image, in his tailored navy three-piece suit with the star lapel pin. He turns toward the viewer with a calm, empty smile; his eyes and the smartwatch on his wrist glow an eerie blue. In the foreground, the hero, out of breath, seen from behind; his own wrist device glows blue too, the light leaking out around a small homemade cover shaped like a cute robot face with three round eyes in a row.
```

## cg_alien：光の中から降りてきたもの（決勝前夜）

- refs: `Assets/Art/Characters/alien/alien_normal.png`、`Assets/Art/Characters/koyama/koyama_sad.png`
- out: `Art/Source/backgrounds/cg_alien.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

The summit of a mountain pass at night, the sky glowing in strange, unnatural colors. A huge column of blue light pierces the sky, and the alien from the first attached image descends slowly inside it, its three glowing arms joined into a ring above it, the ends shaped like rock, scissors and paper hands. Grass and dust blow outward, the city lights far below. The hero stands facing it, small in the frame, seen from behind, fists clenched. On his wrist device is a small homemade cover shaped like a cute robot face with three round eyes in a row (the middle one a tiny camera lens), shining softly. Behind him, the young company president from the second attached image sits dazed on the ground, as if just waking up.
```

## cg_champion_cup：駅前カップに王者が飛び入り（4日目）

- refs: `Assets/Art/Characters/champion/champion_normal.png`
- out: `Art/Source/backgrounds/cg_champion_cup.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

Sunday morning in a station-front plaza in a big Japanese city, summer sun. A small, homemade tournament stage with a hand-painted banner showing only abstract shapes and a few folding chairs. The reigning champion from the attached image steps onto the little stage with his arms crossed, and the small crowd of locals turns in shock. Beside the stage, a cheerful young streamer with fluffy orange-brown hair, two colorful hair clips and an orange apron holds a microphone, mouth wide open in surprise. In the foreground, seen from behind, the hero and the hero's best friend, a friendly young man with messy light brown hair and a pen behind one ear, in an open khaki shirt freeze.
```

## cg_prince_entrance：ジャン王子の入場（本戦1回戦）

- refs: `Assets/Art/Characters/prince/prince_normal.png`
- out: `Art/Source/backgrounds/cg_prince_entrance.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

A big indoor tournament arena. Pink smoke and spotlights; the dazzling prince character from the attached image walks out of the smoke down the runway holding a red rose in his teeth, giving a dazzling wink, while the audience screams, waving pink paper fans (uchiwa) and glow sticks. The fans show only hearts and abstract shapes, no letters. Comical and over the top.
```

## cg_end_true：夏の終わり、ワフワフさんが戻る（トゥルーエンド）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_happy.png`、`Assets/Art/Characters/girl/girl_happy.png`
- out: `Art/Source/backgrounds/cg_end_true.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen. Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats and walls must face a sensible direction and line up with each other and with the people using them; nothing may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: leave out extra props and furniture that are not mentioned, and keep the main characters large and clear.

The last day of summer vacation, late afternoon in the crowded pedestrian-only main street of an Akihabara-like electric town, golden light and long shadows. The shabby tanuki mascot costume from the attached image is back, surrounded by laughing children; the little girl from the attached image jumps beside it. The mascot holds out a single red balloon to the hero, who reaches up to take the string, seen from a three-quarter back angle. Bright, warm and a little bittersweet, like the last shot of a summer movie.
```

# 背景

## beach：背景：海水浴場（昼・海のデート）

- refs: なし
- out: `Art/Source/backgrounds/beach.png`

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. A lively public swimming beach in Japan on a bright, hot summer afternoon, about an hour by train from a big city. A wide stretch of pale sand in the foreground, gentle turquoise waves with white foam, and a deep blue sea under a clear sky with tall white summer clouds. Colorful beach umbrellas and a few small groups of beachgoers far away in the middle distance (tiny, simple figures, no faces), a red-and-white lifeguard tower, a yellow buoy line on the water, and on one side a small wooden beach hut snack stand with a shaved-ice banner that has no readable text. Green hills and a small lighthouse along the far shore. Cheerful, bright and summery. Leave the center of the foreground open for characters. No readable text, no logos. 16:9 landscape.
```

## beach_evening：背景：夕方の海（海のデート）

- refs: `Art/Source/backgrounds/beach.png`
- out: `Art/Source/backgrounds/beach_evening.png`

```
Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the 2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, not Showa-era; only places described as old should look old. The same public swimming beach in Japan at sunset on a summer evening, after most people have gone home. The sun sinking into the sea and painting the sky orange, pink and soft violet, long golden reflections on the calm waves, the wet sand shining near the water's edge, a few closed beach umbrellas, a red-and-white lifeguard tower seen as a silhouette, and the small lighthouse on the far shore with its light just turning on. Quiet, warm and a little wistful. Leave the center of the foreground open for characters. No people. No readable text, no logos. 16:9 landscape.
```

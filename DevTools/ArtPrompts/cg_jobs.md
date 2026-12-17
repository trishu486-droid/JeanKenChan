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
- 引退ライブ（cg_run_private_live）は、映像の仕事表（`movie_jobs.md` の run_live / k3）で作る
- 最後の「背景：」の絵は人物なし。`refs` に前の背景の out があるときは、その絵ができてから貼って作る（同じ浜に見えるように）

## cg_wafu_meet：風船を配るたぬき（出会い）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_normal.png`、`Assets/Art/Characters/girl/girl_normal.png`
- out: `Art/Source/backgrounds/cg_wafu_meet.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

A blazing summer afternoon in the pedestrian-only main street of an Akihabara-like electric town, heat haze over the asphalt, colorful shop signs with only abstract shapes. The shabby tanuki mascot costume from the attached image hands red balloons to a crowd of happy children. In front of it, a small girl (the girl from the attached image) has just won rock-paper-scissors against the mascot and throws both arms up in triumph, while the mascot holds out its losing paw. A little apart, the hero has just asked to play too, pointing at himself; the mascot keeps its body toward the children and only turns its head away from him, coldly snubbing him, and does not offer him a balloon. Bright, cheerful and a little funny.
```

## cg_run_reveal：ステージの上で、ウィッグが落ちる（るんの正体）

- refs: `Assets/Art/Characters/run/run_surprised.png`、`Assets/Art/Characters/rui/rui_surprised.png`
- out: `Art/Source/backgrounds/cg_run_reveal.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

A small, packed underground live house. A scuffle breaks out in the front row, and the idol from the attached image leans far out from the edge of the stage, one hand stretched toward the crowd to stop the fight. In that instant her soft pastel mint-green twin-tail wig slips off and hangs in mid-air, revealing short black hair underneath: the young man from the second attached image, wide-eyed. Frozen moment: the crowd's glow sticks stop in the air, every face turned to the stage, pastel blue and pink stage lights cutting through the haze, a few loose strands of the wig glittering in the light.
```

## cg_tanuki_alley：路地裏のたぬき（目が青く光る）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_blank.png`
- out: `Art/Source/backgrounds/cg_tanuki_alley.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

Night in a narrow back alley of an Akihabara-like electric town, wet pavement, tangled cables and air conditioner units, pink and cyan neon spilling in from the main street. The shabby tanuki mascot costume from the attached image crouches at the back door of an electronics shop, its arms full of stolen circuit boards, and slowly turns its head toward the viewer; its eyes glow an eerie blue. In the near foreground, the hero's wrist device lights up blue by itself. Creepy, but a little sad.
```

## cg_wafu_news：逮捕のニュース（夜の部屋のテレビ）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_blank.png`
- out: `Art/Source/backgrounds/cg_wafu_news.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

The hero's small apartment room at night, lit only by a TV. On the TV screen, a night news report: the shabby tanuki mascot costume from the attached image is being led to a police car by two officers, red lights flashing. It does not resist at all; its head is tilted back, looking up at the night sky. The hero's silhouette sits in the dark in the foreground, seen from behind, frozen. The TV is the focus.
```

## cg_interrogation：面会室のワフワフさん（中の人）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_inner.png`
- out: `Art/Source/backgrounds/cg_interrogation.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

An ordinary, slightly old visiting room in a Japanese police station with flat pale mint-green walls, morning light. Behind a wide glass window in a silver aluminum frame, with a small round speaking hole, sits the tired middle-aged man from the attached image, the person inside the mascot costume, smiling faintly and a little sadly. The hero's reflection is faint on the glass.
```

## cg_antenna：峠の草むらのアンテナ

- refs: なし
- out: `Art/Source/backgrounds/cg_antenna.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

Night at the far end of a mountain pass, tall summer grass under a starry sky, the lights of the city glittering far below. The hero's hands part the grass to reveal a crooked homemade antenna built from scavenged electronic parts: an amplifier wrapped round and round with wire, half-finished, a tiny red light blinking at its base, and a single strand of brown tanuki-costume fur stuck at its base. Quiet and ominous.
```

## cg_koyama_touge：峠の上の小山社長（決勝前夜）

- refs: `Assets/Art/Characters/koyama/koyama_blank.png`
- out: `Art/Source/backgrounds/cg_koyama_touge.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

The summit of a mountain pass at night, the lights of a huge city spread far below and a sky full of stars. Beside a now fully built, tall homemade antenna that hums with pale blue light, stands the handsome young company president from the attached image, in his tailored navy three-piece suit with the star lapel pin. He turns toward the viewer with a calm, empty smile; his eyes and the smartwatch on his wrist glow an eerie blue. In the foreground, the hero, out of breath, seen from behind; his own wrist device glows blue too, the light leaking out around a small homemade cover shaped like a cute robot face with three round eyes in a row.
```

## cg_alien：光の中から降りてきたもの（決勝前夜）

- refs: `Assets/Art/Characters/alien/alien_normal.png`、`Assets/Art/Characters/koyama/koyama_sad.png`
- out: `Art/Source/backgrounds/cg_alien.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

The summit of a mountain pass at night, the sky glowing in strange, unnatural colors. A huge column of blue light pierces the sky, and the alien from the first attached image descends slowly inside it, its three glowing arms joined into a ring above it, the ends shaped like rock, scissors and paper hands. Grass and dust blow outward, the city lights far below. The hero stands facing it, small in the frame, seen from behind, fists clenched. On his wrist device is a small homemade cover shaped like a cute robot face with three round eyes in a row (the middle one a tiny camera lens), shining softly. Behind him, the young company president from the second attached image sits dazed on the ground, as if just waking up.
```

## cg_champion_cup：駅前カップに王者が飛び入り（4日目）

- refs: `Assets/Art/Characters/champion/champion_normal.png`
- out: `Art/Source/backgrounds/cg_champion_cup.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

Sunday morning in a station-front plaza in a big Japanese city, summer sun. A small, homemade tournament stage with a hand-painted banner showing only abstract shapes and a few folding chairs. The reigning champion from the attached image steps onto the little stage with his arms crossed, and the small crowd of locals turns in shock. Beside the stage, a cheerful young streamer with fluffy orange-brown hair, two colorful hair clips and an orange apron holds a microphone, mouth wide open in surprise. In the foreground, seen from behind, the hero and the hero's best friend, a friendly young man with messy light brown hair and a pen behind one ear, in an open khaki shirt freeze.
```

## cg_prince_entrance：ジャン王子の入場（本戦1回戦）

- refs: `Assets/Art/Characters/prince/prince_normal.png`
- out: `Art/Source/backgrounds/cg_prince_entrance.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

A big indoor tournament arena. Pink smoke and spotlights; the dazzling prince character from the attached image walks out of the smoke down the runway holding a red rose in his teeth, giving a dazzling wink, while the audience screams, waving pink paper fans (uchiwa) and glow sticks. The fans show only hearts and abstract shapes, no letters. Comical and over the top.
```

## cg_inoue_finals：決勝の相手は井上

- refs: `Assets/Art/Characters/inoue/inoue_noglasses.png`
- out: `Art/Source/backgrounds/cg_inoue_finals.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

A huge tournament arena under blinding spotlights, the crowd a blur of light and pink paper fans behind. The young woman from the attached image walks up the steps onto the final stage without her glasses, holding them folded in one hand, her eyes fixed on the viewer, calm and fierce. Light glints off the glasses' lenses. Her hair moves slightly in the air from the stage fans.
```

## cg_inoue_confess：優勝インタビューのあと、井上が呼ぶ

- refs: `Assets/Art/Characters/inoue/inoue_noglasses.png`、`Assets/Art/Characters/inoue/inoue_shy.png`
- out: `Art/Source/backgrounds/cg_inoue_confess.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

Right after the final, in the arena. Gold confetti still drifts through the spotlights over the stage in the background, where the victory interview has just ended, and the crowd is still cheering. In the dim side passage near the stage, the young woman from the attached image, without glasses, leans out from the shadow and looks back at the viewer, cheeks red, a small, embarrassed but happy smile, one hand slightly raised as if calling "over here."
```

## cg_ribbon_number1：2人ともナンバーワン（りぼん）

- refs: `Assets/Art/Characters/ribbon/ribbon_smile.png`
- out: `Art/Source/backgrounds/cg_ribbon_number1.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

A riverbank at sunset in late summer, the grassy slope and the river glowing gold, a railway bridge far off. The hero and the young woman from the attached image sit side by side on the slope. She is carefully tying a second tiny music-note charm onto the small charm on the hero's wrist device, her head bowed, a gentle smile, her own wrist free of bandages. Warm backlight, the wind moving the grass and her soft, muted violet hair ribbon.
```

## cg_nana_couple：一生のお願い（なーちゃん）

- refs: `Assets/Art/Characters/nana/nana_hospital_tearsmile.png`
- out: `Art/Source/backgrounds/cg_nana_couple.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

A hospital room in the evening, orange light through the window. The windowsill is crowded with a small trophy, an acrylic character stand and a photo from a maid café day. The young woman from the attached image, in hospital clothes, sits on the bed and holds the hero's sleeve with both hands, looking up at him with a shy, serious, slightly teary smile, cheeks red. The hero stands beside the bed, seen from the side, his eyes hidden by his bangs.
```

## cg_mea_rescue：屋敷の窓から連れ出す（めあ）

- refs: `Assets/Art/Characters/mea/mea_surprised.png`、`Assets/Art/Characters/master/master_smile.png`、`Assets/Art/Characters/suzu/suzu_normal.png`
- out: `Art/Source/backgrounds/cg_mea_rescue.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

Night at a grand Western-style mansion on a hill. In the foreground, the hero has climbed up to a lit second-floor window and holds out his hand; the young woman from the first attached image, in her maid outfit, leans out of the window and grabs it, eyes wide and teary. Far below, by the open front door, the aristocratic young man from the second attached image kneels hugging a scruffy gray miniature schnauzer (the dog from the third attached image) in pure bliss, not noticing anything. Moonlight and warm window light, a little funny and very romantic.
```

## cg_end_true：夏の終わり、ワフワフさんが戻る（トゥルーエンド）

- refs: `Assets/Art/Characters/wafuwafu/wafuwafu_happy.png`、`Assets/Art/Characters/girl/girl_happy.png`
- out: `Art/Source/backgrounds/cg_end_true.png`

```
A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single most memorable shot of a movie. Whenever the hero appears, draw him as the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely hide his eyes, in an open dark navy shirt over a white T-shirt and black pants; never show his eyes. Keep the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, letters, logos, watermarks or user interface anywhere. 16:9 widescreen.

The last day of summer vacation, late afternoon in the crowded pedestrian-only main street of an Akihabara-like electric town, golden light and long shadows. The shabby tanuki mascot costume from the attached image is back, surrounded by laughing children; the little girl from the attached image jumps beside it. The mascot holds out a single red balloon to the hero, who reaches up to take the string, seen from a three-quarter back angle. Bright, warm and a little bittersweet, like the last shot of a summer movie.
```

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

"""絵の生成プロンプトの原本。ここを直して build.py を実行すると、仕様書とページの両方に反映される。"""

# 2026-12-17：本人「イメージ自体を変えないとね」「今っぽい絵の方がいい」。2015年以降の主流のギャルゲーの絵柄に寄せた
# （線が細い・色の線・パステル寄り・目のハイライトが多い・髪の透け感）。実在の作品やキャラの名前は入れない
STYLE = ("Modern Japanese visual novel character art, in the polished, high-end style of 2020s commercial PC dating sims "
         "(bishoujo games). Very thin, delicate lineart with colored lines that match the colors next to them, not heavy "
         "black outlines. A soft, airy, slightly pastel palette with gentle gradients; luminous, clear skin. Large, glossy "
         "eyes with layered, gradient-colored irises and several bright sparkling highlights and reflections. Hair drawn "
         "in many fine strands with soft gradient shading, a glossy ring of highlight, and slightly see-through tips. "
         "Soft cel shading blended with a light airbrushed glow and a subtle rim light. Slender, youthful adult proportions, about 6 heads "
         "tall. A small face and long, slim limbs. Not chibi, not semi-realistic, no thick outlines, no flat old-fashioned "
         "anime look.")

# 性別ごとに足す一文（STYLE のあとに入る）
HER_STYLE = ("Cute and feminine: long, fine eyelashes, a tiny nose and small mouth, a soft pink blush on the cheeks, "
             "and a gentle, lively expression.")
HIS_STYLE = ("Good-looking in the way male characters in Japanese dating sims are: a clean, friendly face, natural "
             "eyebrows, no makeup, no blush.")

STYLE_REF = ("Match the art style of the attached image exactly: the same line weight, cel shading, color saturation, "
             "and way of drawing eyes. Do not copy the face, hair, or outfit; draw the new character described below.")

BG_STYLE = ("Hand-painted anime film background art with natural lighting and rich detail. It must clearly look like a painted anime background, not a photograph and not a 3D render. The story is set in Hoshimi, a "
            "fictional, busy district of a big Japanese city like Tokyo: dense buildings, elevated train tracks, "
            "convenience stores, and crowded streets. Never a rural or countryside town. It is present-day Japan in the "
            "2020s (the Reiwa era): modern, clean buildings and interiors, LED lighting, digital signage. Not retro, "
            "not Showa-era; only places described as old should look old.")

FOOTER = ("No text, letters, or kanji anywhere, including on clothing and accessories. No real brand logos "
          "(for example, no swoosh or stripes logos on shoes). Plain solid light gray background, no scenery. "
          "Portrait orientation, 2:3.")

GESTURES = {
    "gu": "thrusting {pos} clenched fist forward, as if throwing \"rock\" in rock-paper-scissors",
    "choki": "thrusting a V sign with {pos} index and middle fingers forward, as if throwing \"scissors\" in rock-paper-scissors",
    "pa": "thrusting {pos} open palm forward, as if throwing \"paper\" in rock-paper-scissors",
}
HAND_LABEL = {"gu": "グー", "choki": "チョキ", "pa": "パー"}


def expression(pos, text):
    """表情差分のプロンプト。text は「表情」か「表情 || ポーズ」。ポーズがあれば体と手の動きも変える。"""
    if "||" in text:
        parts = [part.strip() for part in text.split("||")]
        face, pose = parts[0], parts[1]
        keep = parts[2] if len(parts) > 2 else ""
        return ("Edit the attached image. Keep the same character exactly: same face shape, eye color, hair, outfit, "
                "accessories, colors, art style, body proportions, and full-body framing at the same size. The "
                "hairstyle and bangs must stay exactly as in the attached image. "
                + ("Keep these details unchanged: " + keep + ". " if keep else "")
                + "Change only " + pos + " facial expression to: " + face + ", with a clean face and no extra lines or "
                "marks on it. Also change the body pose and hand gestures to match the emotion: " + pose + ". "
                "Both feet stay on the ground unless the pose says otherwise. Natural hands with five fingers each, both arms "
                "complete and connected, gloves and sleeves unchanged. The hands do not grab or hold the hair, and the "
                "character holds nothing that is not already in the attached image. Do not add any new objects, text, logos, "
                "symbols, motion lines, or effects. Plain solid light gray background.")
    return ("Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, "
            "and art style. Only change " + pos + " facial expression to: " + text + ".")


def chibi(pos, keep, hand):
    return ("Make a chibi version of this same character: about 2.5 heads tall, cute super-deformed proportions, "
            "keeping " + keep + ". Energetic pose " + GESTURES[hand].format(pos=pos) + ". "
            "Same clean lineart and flat cel shading. Plain white background.")


CHILD_PROPORTIONS = "Child proportions: a small elementary-school child about 7 years old, about 4.5 heads tall."


def character_prompt(pose, body, base=False, pos="her", nonhuman=False, child=False):
    parts = []
    if not base:
        parts.append(STYLE_REF)
    if pos == "its":
        # 人ではないキャラ（着ぐるみ・宇宙人）には、頭身の指定を入れない（人型に寄ってしまうため）
        style = STYLE.replace(" Slender, youthful adult proportions, about 6 heads tall.", "")
        parts.append(style + (" This is not a human character; do not give it a human body." if nonhuman else ""))
        parts.append("Full-body illustration of an original visual novel character, " + pose)
    else:
        extra = {"her": HER_STYLE, "his": HIS_STYLE}.get(pos)
        style = STYLE
        if child:
            # 子どものキャラは、大人の頭身の指定を子どもの頭身に差し替える
            style = STYLE.replace("Slender, youthful adult proportions, about 6 heads tall.", CHILD_PROPORTIONS)
        parts.append(style + (" " + extra if extra else ""))
        parts.append("Full-body standing illustration of an original visual novel character, " + pose)
    parts.append("Character: " + body)
    parts.append(FOOTER)
    return "\n\n".join(parts)


# id, 表示名, 本名, 年齢, 役割, イメージカラー（名前, 色コード）, ワンポイント, 代名詞
CHARACTERS = [
    dict(
        id="ribbon", name="りぼん", full="蝶野 結", age=20, role="攻略対象・ゲーセン店員の音ゲーマー",
        color=("シアン（差し色はやさしい紫）", "#12A9C4"), point="髪に結んだ、やさしい紫のリボン（白髪と水色の中の差し色）と、大きなヘッドホン（手首のサポーターは、痛めたことが分かってから）",
        pos="her", base=True,
        pose=("facing the viewer with her head tilted slightly, one hand resting on the strap of her crossbody bag and the other raised in "
              "a small, lazy wave near her face."),
        body=("a cute 20-year-old woman who works part-time at an arcade and is secretly a top rhythm-game player. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. "
              "A cool, slightly aloof girl who is adorable when she lets her guard down. Glossy shoulder-length pure white "
              "hair (snow-white, not gray, not silver-blue) with a bright cyan inner color and soft side bangs, a small cyan hair clip, and a thin soft, muted violet ribbon "
              "tied in a small bow on one side of her hair. Big, cat-like cyan eyes with a relaxed, slightly sleepy look "
              "and a faint, teasing smile. Big, chunky over-ear gaming headphones, white with glowing cyan accents, "
              "resting around her neck. A soft, cute gamer-girl outfit with as much fine detail as her face and hair: "
              # 2026-12-17：白髪＋灰色のパーカーでぼやけ、黒いスカート・ごつい靴が重く見えた（本人「服と絵が合ってない」）。
              # 水色のパーカー＋紺のスカートにして、かざりと描きこみを増やした
              "an oversized, slightly cropped hoodie in a soft pastel sky-blue (a gentle light cyan, clearly blue, never gray), "
              "with long, loose sleeves that cover her hands up to the knuckles (fingers still visible), white drawstrings "
              "with small cyan tips, a white hood lining, a thin white line along the hem and cuffs, and a small white "
              "music-note print on one sleeve, with soft folds and shading in the fabric; the slightly cropped hem ends just "
              "above the skirt's waistband, leaving only a thin strip of bare skin (about two fingers wide) between the "
              "hoodie and the skirt, the navel not visible, with no shirt or top under it; a navy pleated mini skirt with two thin white lines near the hem and a slim white belt; white "
              "knee socks with a thin cyan line at the top; light, low-cut white sneakers with cyan accents (not chunky, "
              "not platform); a small white crossbody bag with a cyan strap. A small blank staff name tag clipped to the "
              "hoodie. Nothing on her wrists. Light, airy colors overall, so the white hair stands out against the blue "
              "hoodie."),
        expressions=[("はにかみ", "a small, shy smile"), ("怒り", "annoyed and angry, with furrowed eyebrows"),
                     ("照れ", "blushing and looking away, embarrassed"), ("驚き", "surprised, eyes wide open")],
        extras=[("店員の服：通常の立ち絵を貼って（staff_normal）",
                 "Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, "
                 "cyan inner hair color, soft, muted violet hair ribbon, body proportions, pose, art style, and full-body framing at "
                 "the same size. Change only her outfit to the staff uniform of an original game arcade: a white "
                 "short-sleeve collared shirt with the sleeves rolled up once, a black staff vest with thin cyan piping, a "
                 "small blank staff name badge clipped to the vest, a cyan staff armband on one arm, black slim pants, "
                 "and her usual chunky gray-and-cyan sneakers. Keep her big white headphones with cyan accents resting "
                 "around her neck. A ring of small keys for the crane game machines hanging from her belt. No logos, no "
                 "text, not based on any real arcade chain's uniform. Plain solid light gray background."),
                ("中学のころ（6年前の回想）：通常の立ち絵を貼って（young_normal）",
                 "Edit the attached image. Keep the same character recognizable: same face shape, cat-like cyan eyes, and art "
                 "style, at the same full-body framing and size. Make her look like a 14-year-old junior high school girl: a "
                 "little shorter, a rounder and more childlike face, and slimmer, younger proportions. Her hair is plain "
                 "snow-white, chin-length, with no cyan inner color yet, and only the thin soft, muted violet ribbon tied in a small bow on one "
                 "side. An ordinary, modest original junior high school winter uniform: a navy blazer, a white shirt with a "
                 "simple red ribbon tie, a navy knee-length pleated skirt, black tights, and brown loafers, with a plain gray "
                 "scarf. Instead of the big headphones, she wears small, cheap white wired earbuds in both ears: the two thin "
                 "white cords run straight down from her ears, join just under her chin, and disappear neatly inside the "
                 "front of the scarf. No loops, no cords hanging over the scarf, blazer or bag, and no earbuds dangling on "
                 "her chest. Change the pose to "
                 "standing with both hands holding the strap of a school bag in front of her, a faint, shy smile. Plain solid "
                 "light gray background."),
                ("中学のころの笑顔：上の中学のころの絵を作った会話で（young_smile）",
                 "Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art "
                 "style. Only change her facial expression to: a gentle, happy smile, looking a little embarrassed."),
                ("中学のころの驚き：上の中学のころの絵を作った会話で（young_surprised）",
                 "Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art "
                 "style. Only change her facial expression to: surprised and frightened, eyes wide open, lips slightly parted.")],
        chibi=("the same snow-white hair with a cyan inner color and soft, muted violet hair ribbon, the same pastel sky-blue hoodie and navy skirt, and the big headphones around her neck", "pa"),
        note=("これが全員の絵柄の見本になる。気に入る1枚が出るまで作り直し、必ず保存しておく。"
              "怖い・地味に出たら、同じ会話で下の「かわいく直す」を送る。"),
    ),
    dict(
        id="mea", name="めあ", full="春日 愛（かすが あい）", age=22, role="攻略対象・メイドカフェのキャスト（富豪の屋敷の住み込みメイド）",
        color=("ピンク（差し色は金）", "#E85A9B"), point="金のハートの髪留め（アザは立ち絵にもイベントCGにも描かない。会話の文で伝える）",
        pos="her",
        pose=("facing the viewer with her head tilted, leaning in slightly with her hands clasped together near her "
              "chest, as if greeting a customer."),
        body=("a cute 22-year-old woman who works at a maid café, cheerful and sweet, with a bright smile and eyes that "
              "quietly read people. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Glossy long, soft pink hair (pink all over, from root to tip, no black), tied in low twin tails with "
              "black-and-pink ribbon bows, and fluffy bangs. Big, sparkling pink eyes with long lashes and soft pink eye makeup, and a "
              "sweet smile. A stylish pastel pink and black café uniform in a 'jirai-kei' fashion style: a black dress "
              "with puffed sleeves and a lace collar, a frilly white apron with a small heart-shaped pocket, a pink "
              "ribbon at the collar, black frilled knee socks, and chunky black platform Mary Jane shoes. A small shiny gold heart "
              "hair clip and a row of tiny gold buttons down the front of the dress (her one gold accent). Nothing on her fingers: no rings and no bandages."),
        expressions=[("驚き", "surprised, eyes wide open"), ("泣きそう", "sad, on the verge of tears"),
                     ("作り笑い（重い場面）", "a forced, hollow smile with sad eyes")],
        extras=[("私服：デート・屋敷の外・独り立ちのあと。通常の立ち絵を貼って（casual_normal）",
                 "Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, "
                 "soft pink twin tails (the whole hair is pink from root to tip, no black hair at all), gold heart hair clip, body proportions, art style, and full-body framing at "
                 "the same size. Change only her outfit to plain, modest everyday clothes that look a little old and "
                 "carefully looked after: a loose white blouse with long sleeves buttoned at the wrists even though it is "
                 "summer, a long dusty-pink flared skirt, simple black flat shoes, and a small, worn black shoulder bag. Tie "
                 "her twin tails with plain black hair ties instead of the ribbon bows. Change the pose to standing quietly "
                 "with both hands holding the strap of her shoulder bag in front of her, a small, reserved smile. No "
                 "bruises or marks anywhere. Plain solid light gray background.")],
        chibi=("the same soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and ribbon bows, the same café uniform, and the gold heart hair clip", "gu"),
    ),
    dict(
        id="run", name="るん", full="月島 瑠偉", age=20, role="攻略対象・地下アイドルのセンター",
        color=("パステルのミントグリーン（差し色は銀）", "#8EDCC0"), point="左目の下の泣きぼくろ（素顔の「るい」と共通。正体の伏線）",
        pos="her",
        pose=("facing the viewer in a cute idol pose, winking, with one hand making a peace sign near her face and the "
              "other hand on her hip."),
        body=("an adorable 20-year-old underground idol, the center of her group, with a slender, slightly androgynous "
              "build. Long, fluffy soft pastel mint-green twin tails (clearly green-tinted mint, not blue) with shiny silver star-shaped hair clips (her one silver accent) and "
              "see-through mint ribbons. Large sparkling light-blue eyes with star-shaped highlights and a perfect, practiced idol smile. "
              "Exactly one tiny, perfectly round dark-brown dot-shaped mole on her upper cheek, just below the outer corner of the eye on the left side of the picture as the viewer sees it: a simple small dot, not a tear, not a teardrop, not a drop shape. No other moles or marks anywhere on her face (none near the mouth). A completely flat chest, no visible bust. A stylish soft pastel mint-green and white idol stage costume: a frilled "
              "top with a big ribbon at the chest, puffed sleeves, a layered tulle skirt with small star motifs, white "
              "lace gloves, and white knee-high boots with mint ribbons. No microphone anywhere."),
        expressions=[("驚き", "surprised, eyes wide open"),
                     ("こらえた笑顔（正体がばれそうな場面）", "a strained smile, as if holding back tears")],
        extras=[],
        chibi=("the same soft pastel mint-green twin tails, the same mint and white idol costume, and a tiny round dark dot-shaped mole just below the eye on the left side of the picture as the viewer sees it (a simple small dot, not a tear and not a drop shape)", "choki"),
        note="るいでは、泣きぼくろと目が残っているかがいちばん大事。ぱっと見では気づかず、見比べると分かるくらいが理想。",
    ),
    dict(
        id="inoue", name="井上", full="井上 一花", age=20, role="攻略対象・同じ大学のゼミ仲間（元ジャンブレ Jr. チャンピオン）",
        color=("紺（差し色は深い緑）", "#24345E"), point="大きめの黒縁の伊達メガネ（変装）。山場の解決で外す",
        pos="her",
        pose=("facing the viewer with a cool, composed posture, one hand pushing up her glasses and the other holding "
              "a paperback book in a plain navy bookstore cover with a deep forest-green ribbon bookmark against her chest."),
        body=("a pretty 20-year-old university student with a cool, dry personality who keeps people at arm's length, "
              "but is quietly cute. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body. Glossy straight black hair in a neat chin-length bob with soft bangs and a thin deep forest-green "
              "hairpin (her one green accent). Calm, sharp deep-blue eyes with long lashes that seem to read everything, and a faint, knowing "
              "look. Large round black-rimmed glasses with clear lenses, worn as a disguise. Neat, stylish campus fashion: "
              "a slightly oversized navy knit cardigan worn off the shoulders over a white collared blouse with a thin "
              "deep forest-green ribbon tie, a dark pleated midi skirt, sheer black tights, and brown loafers. A small leather "
              "shoulder bag."),
        expressions=[("見透かした笑み", "a faint, knowing smirk"),
                     ("気づかれて身構える", "startled and tense, as if she has been recognized")],
        extras=[("10歳のころ（10年前の回想）：通常の立ち絵を貼って（young_normal）",
                 "Edit the attached image. Keep the same character recognizable: same face shape, calm deep-blue eyes, and art "
                 "style, at the same full-body framing and size. Make her look like a 10-year-old elementary school girl: much "
                 "shorter, a round, childlike face with soft cheeks, and small, young proportions. The same glossy straight "
                 "black hair, but in a short bob with neat bangs and a small deep forest-green hairpin, and no glasses. "
                 "Change her outfit completely (nothing from the adult outfit remains: no cardigan, no tights, no loafers). "
                 "Ordinary, casual summer clothes a 10-year-old girl would wear on a day out: a navy and white horizontal-striped "
                 "short-sleeved T-shirt, a light-blue denim skirt just above the knees, white ankle socks, and navy canvas "
                 "sneakers. A small round star-shaped charm hanging from her wrist strap. No number bib, no name tag, no badge, "
                 "nothing pinned on her clothes. A serious, focused face, looking straight ahead, standing straight with her "
                 "hands at her sides. No logos, no readable text. Plain solid light gray background."),
                ("10歳のころの笑顔：上の10歳のころの絵を作った会話で（young_smile）",
                 "Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art "
                 "style. Only change her facial expression to: a bright, innocent, happy smile."),
                ("10歳のころのあわてた顔：上の10歳のころの絵を作った会話で（young_surprised）",
                 "Keep everything about this character exactly the same: same face, hair, outfit, pose, framing, and art "
                 "style. Only change her facial expression to: flustered and surprised, eyes wide, as if she realized she "
                 "said something wrong.")],
        chibi=("the same black bob, the same navy cardigan and deep forest-green ribbon tie, and the black-rimmed glasses", "gu"),
        note="10歳のころの服は、ふつうの夏の私服（ゼッケンなし）。10歳のころの絵は、家で昔の動画を見る回想（dlg_inoue_past）にだけ出る。回想の背景は白黒（flashback_arena。今の arena を白黒にして、まわりを暗くした）。",
    ),
    dict(
        id="nana", name="なーちゃん", full="七海 夏希", age=20, role="攻略対象・ジャンブレ好きの嘘つき",
        color=("向日葵の黄色（差し色はさくらんぼの赤）", "#F2B705"), point="左手首の病院のリストバンド（本人は「フェスの」と嘘をつく）",
        pos="her",
        pose=("facing the viewer, leaning forward energetically and holding out her fist toward the viewer as if "
              "challenging them to rock-paper-scissors. Her slim legs stay straight and natural, feet about "
              "hip-width apart, no wide stance."),
        body=("a cheerful, adorable 20-year-old woman who loves rock-paper-scissors more than anything and is always "
              "grinning. She is clearly an adult woman in her twenties, with a slender, womanly figure, long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body. Fluffy light brown hair in a messy side ponytail tied with a big cherry-red scrunchie, with a single "
              "small sunflower hair clip. Big, lively amber eyes with sparkling highlights and a mischievous grin showing a "
              "small fang. A cute, stylish summer-festival look (no rock-paper-scissors prints anywhere): a sunny-yellow "
              "and white gingham short-sleeved blouse with a scoop neckline open just enough to show a little cleavage (a casual summer look, "
              "more modest than an off-the-shoulder top, shoulders covered), a "
              "short ruffled hem and small puffed sleeves, white high-waisted "
              "denim shorts with a slim yellow belt, chunky white platform sandals, a small plain woven straw shoulder bag, and a thin gold anklet. A thin white plastic ID wristband, like the ones used in hospitals, "
              "on her left wrist. A delicate, fair complexion."),
        expressions=[("嘘がばれてむくれる", "pouting, caught in a lie"),
                     ("嘘のない顔", "a quiet, sincere expression without her usual grin"),
                     ("泣き笑い", "crying, but smiling")],
        extras=[("入院着：病室の場面。通常の立ち絵を貼って（hospital_normal）",
                 "Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown "
                 "side ponytail with the big cherry-red scrunchie, body proportions, art style, and full-body framing at the "
                 "same size. Remove the sunflower hair clip. Change only her outfit to a hospital patient's clothes: a "
                 "loose light-blue pajama-style hospital gown top and matching pants with a faint check pattern, a "
                 "pale-yellow knitted cardigan draped over her shoulders, and simple white hospital slippers. Keep the thin "
                 "white plastic hospital wristband on her left wrist. Change the pose to standing with her hands behind her "
                 "back, leaning forward a little with a cheeky grin, as if nothing were wrong. A slightly paler complexion, "
                 "but still bright and cute, not sickly. Plain solid light gray background."),
                ("すぴかの衣装：手作りの衣装を主人公にだけ見せる場面。通常の立ち絵を貼って（spika_smile）",
                 "Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown "
                 "side ponytail with the big cherry-red scrunchie, body proportions, art style, and full-body framing at the "
                 "same size. Remove the sunflower hair clip. Change only her outfit to a handmade cosplay costume of an "
                 "original magical-girl heroine whose motif is a single bright star: a short white dress with a "
                 "pale-lavender layered skirt, puffed short sleeves, a big star-shaped yellow felt brooch at the chest, "
                 "small hand-sewn yellow felt stars along the hem (a little uneven, clearly homemade), a short lavender "
                 "cape tied at the neck with a ribbon, white knee socks and white canvas sneakers, and a small star "
                 "hair clip next to the scrunchie. A few visible safety pins and slightly uneven seams show she made it "
                 "herself. Keep the thin white plastic hospital wristband on her left wrist. No sailor collar, no "
                 "school-uniform look, no tiara, no wand, no wings. Change the pose to twirling on one foot with the "
                 "skirt and cape swirling, both arms open, smiling brightly. Plain solid light gray background."),
                ("メイド服：ぱすてるで一日だけ働く場面（dlg_nana_maid_work）。通常の立ち絵を貼って（maid_normal）",
                 "Edit the attached image. Keep the same character exactly: same face, amber eyes, small fang, light brown "
                 "side ponytail with the big cherry-red scrunchie and the single small sunflower clip, body proportions "
                 "(slender, long slim legs, the fuller but natural bust), art style, and full-body framing at the same size. "
                 "Change only her outfit to an original maid-café uniform in cherry red and white (clearly different from "
                 "a black-and-pink uniform): a cherry-red short-sleeved dress with puffed sleeves and a flared knee-length "
                 "skirt with a white petticoat peeking out, a laced-up red corset-style bodice that shapes her waist, a "
                 "sweetheart neckline with white frilled trim that shows a little cleavage (tasteful, not deeply open), a "
                 "frilly white apron, a white frilled maid headband, white knee socks and red Mary Jane shoes. Keep the "
                 "thin white plastic hospital wristband on her left wrist. No logo, no text. Change the pose to a cheerful "
                 "maid greeting: a slight bow with both hands held together in front of her apron, smiling at the viewer. "
                 "Plain solid light gray background.")],
        chibi=("the same light brown side ponytail with the cherry-red scrunchie and one sunflower clip, the same yellow gingham short-sleeved blouse and white shorts, and the white wristband on her left wrist", "choki"),
        note="色白なのは病気のさりげない伏線。顔色が悪く見えすぎると最初から重くなるので、明るさ優先で出方を見て調整する。",
    ),
    dict(
        id="hero", name="主人公", full="（名前はプレイヤーが決める）", age=20, role="主人公・振られたばかりの大学生",
        color=("ネイビーと黒", "#2E3A59"), point="目が完全に隠れるほど長い前髪（目は絶対に見せない）",
        pos="his",
        pose=("standing in a relaxed, cool stance with his weight on one leg, one hand in his pants pocket and the "
              "other hanging loosely, his body turned slightly to the side, his face toward the viewer."),
        body=("a handsome, cool 20-year-old university student, the protagonist of a Japanese dating sim. Quiet and "
              "composed; he rarely shows his feelings. Sleek, slightly messy jet-black hair with long, heavy bangs "
              "that completely cover his eyes, so his eyes are never visible; a clean, sharp jawline and a calm, "
              "neutral mouth with the faintest hint of a smile. Tall and slim. Simple but stylish summer fashion: an "
              "open dark navy short-sleeve shirt over a plain white T-shirt, a thin silver chain necklace, black "
              "slim-fit pants, and clean white low-top sneakers. "
              "A chunky, square sports smartwatch on his left wrist, the official watch of the rock-paper-scissors tournament: a deep teal (dark blue-green) body and strap, a screen glowing soft light blue, and two small amber buttons on the side (no text, no logo on it)."),
        expressions=[("ふっと笑う", "a small, cool half-smile; his eyes stay hidden by his bangs"),
                     ("驚き", "slightly surprised, lips parted; his eyes stay hidden by his bangs"),
                     ("本気（決勝）", "jaw set and lips pressed together in determination; his eyes stay hidden by his bangs"),
                     ("照れ（ヒロインの前だけ）", "a faint blush, looking away; his eyes stay hidden by his bangs")],
        extras=[("後ろ姿：イベントCGに貼る用（back）",
                 "Same character, same outfit and art style, seen from behind at a slight angle, standing with his right "
                 "fist clenched at his side, facing an unseen opponent.")],
        chibi=("the same jet-black hair with bangs covering his eyes and the same navy shirt over a white T-shirt", "gu"),
        note=("ギャルゲーの主人公らしく、目は前髪で隠す。基本はクールでかっこいい。照れ顔はヒロインの前だけの差分。"
              "目が見えたら「Make the bangs longer so his eyes are completely hidden.」と送る。ちびキャラがグーなのは「最初は絶対グー」のクセから。"),
    ),
    dict(
        id="shal", name="しゃる", full="朝倉 灯（ともる）", age=20, role="攻略対象外・主人公の挑戦を撮る配信者",
        color=("オレンジ", "#F07C24"), point="使った形跡のないエプロン（料理をしない）",
        pos="his",
        pose="facing the viewer, cheerfully waving with one hand and holding a smartphone in the other as if filming himself.",
        body=("a cheerful, puppy-like 20-year-old man who runs a tiny video channel and is always upbeat. Fluffy "
              "orange-brown hair with his bangs pinned back by two colorful hair clips, bright round orange eyes, and a "
              "wide, energetic smile. Playful streamer-style street fashion: an oversized white graphic T-shirt, a "
              "loose orange overshirt with rolled-up sleeves, baggy denim pants, and colorful high-top sneakers. A "
              "spotless orange cooking apron on top that looks like it has never been used, and a small clip-on "
              "microphone on the collar."),
        expressions=[("驚き", "surprised, eyes wide open"), ("あたふた", "flustered and panicking"),
                     ("寂しい笑顔（お母さんの話）", "a sad smile, looking down")],
        extras=[],
        chibi=("the same fluffy orange-brown hair with the two colorful hair clips, the orange overshirt over the white graphic T-shirt, and the spotless orange apron", "pa"),
        note="",
    ),
    dict(
        id="fly", name="フライ", full="早瀬 翔（仮）", age=24, role="攻略対象外・峠の走り屋（裏ボスに繋がるキーマン）",
        color=("赤", "#D93A2B"), point="レーシングジャケットと、くるくる回す車のキー",
        pos="his",
        pose=("leaning back against an invisible car with his arms loosely crossed, a car key dangling from one finger, "
              "grinning confidently at the viewer."),
        body=("a cool, good-looking 24-year-old man, the fastest street racer on the city's mountain pass, cocky and "
              "loud-mouthed but kind-hearted. Spiky dark red-brown hair swept back, sharp red eyes, and a bold grin "
              "showing his teeth. A black racing jacket with red stripes worn open over a white T-shirt, black slim "
              "cargo pants, fingerless driving gloves, and chunky black boots. A small silver earring."),
        expressions=[("にやり", "a cocky grin"), ("ビビる（UFO）", "terrified, eyes wide, cold sweat"),
                     ("真顔（見なかったことに）", "a stiff, blank face, sweating, pretending nothing happened")],
        extras=[],
        chibi=("the same swept-back red-brown hair and the black racing jacket with red stripes", "pa"),
        note="見た目は仮。ヒロイン時代の女性版のプロンプトは DevTools/OnHold/fly/ にある。",
    ),
    dict(
        id="wafuwafu", name="ワフワフさん", full="犬飼 善三（中の人）", age=50, role="攻略対象外・着ぐるみの怪しいおじさん（裏ボスへの導線）",
        color=("くすんだ茶色", "#8A6A4A"), point="少し古びて毛玉だらけの、たぬきの着ぐるみ。子どもにだけ配る赤い風船",
        pos="its",
        pose="standing in a slightly stiff pose, holding a bunch of red balloons in one paw and waving with the other.",
        body=("an original, slightly shabby homemade-looking mascot costume of a round, chubby tanuki (Japanese raccoon "
              "dog). Warm brown fur with a dark brown mask around the eyes, a cream-colored round belly, small round ears, "
              "and a big fluffy striped tail. Clearly old and well-worn: the fur has gone dull, matted and pilled, a few "
              "visible seams and a small mended patch, slightly faded colors. Big round black eyes with a fixed, "
              "unreadable stare, and a small red bow tie. It looks cute from far away and a little unsettling up close. "
              "An original design, not based on or resembling any existing mascot, anime, or video game tanuki "
              "character."),
        expressions=[],
        extras=[("中の人：面会室の一枚絵に貼る用（inner）",
                 "The man who wears the costume, without it: a short, gentle-looking man in his 50s with thinning hair, "
                 "sweat-damp hair stuck to his forehead, a plain gray T-shirt, sitting tired and sad on a metal chair. "
                 "Same anime art style.")],
        chibi=("the same shabby, matted tanuki costume, the fixed round black eyes and the small red bow tie", "pa"),
        note="着ぐるみなので表情は変わらない。表情差分はポーズで出す。実在のマスコットに似ないよう、毎回確かめる。",
    ),
    dict(
        id="yankee", name="ヤンキー", full="（名前なし）", age=19, role="対戦相手・チュートリアルの相手",
        color=("赤紫", "#8E2C5A"), point="きっちり固めたリーゼント",
        pos="his",
        pose="standing with a swagger, leaning forward and glaring at the viewer, one fist raised.",
        body=("a 19-year-old delinquent from the neighborhood, more comical and lovable than scary. A tall, glossy "
              "pompadour hairstyle, thin eyebrows, sharp but youthful eyes, and a toothpick in his mouth. A long, "
              "embroidered dark purple school-style jacket with dragon and flower embroidery (pictures only, no "
              "kanji or letters) worn open over a white undershirt, baggy pants, and sandals. An original design, not "
              "resembling any famous anime or manga character."),
        expressions=[("負けて悔しい", "frustrated, gritting his teeth, eyes watering a little")],
        extras=[],
        chibi=("the same pompadour, the toothpick, and the open purple jacket", "gu"),
        note="",
    ),
    dict(
        id="champion", name="チャンピオン", full="（名前は未定）", age=28, role="対戦相手・決勝の王者（4日目の駅前カップに飛び入りしてくる）",
        color=("黒と金", "#1E1E1E"), point="黒地に金のラインのジャージ。手首に古いテーピング",
        pos="his",
        pose="standing still with arms crossed, looking down at the viewer with calm, cold confidence.",
        body=("a handsome 28-year-old reigning rock-paper-scissors champion with an intimidating, quiet presence, like a "
              "rival character in a sports anime. Slicked-back dark hair with a few loose strands, sharp narrow golden "
              "eyes, a thin scar on his chin. A black track jacket with gold lines, zipped halfway, black pants, and "
              "old athletic tape wrapped around his right wrist."),
        expressions=[("わずかに笑う", "a thin, almost invisible smile"), ("驚き（負けそうになる）", "surprised, eyes slightly widened")],
        extras=[],
        chibi=("the same slicked-back hair and the black-and-gold track jacket", "choki"),
        note="見た目は仮。違ったら言ってもらえれば直す。",
    ),
    dict(
        id="alien", name="宇宙人", full="（裏ボス）", age=0, role="裏ボス・ジャンケンの発祥者を名乗る", nonhuman=True,
        color=("青白い光", "#7FD6FF"), point="たくさんの触手のうち3本の先が、グー・チョキ・パーの形の小さな手になっている",
        pos="its",
        pose="floating in the air with its tentacles spread out in a wide circle, facing the viewer.",
        body=("an original, non-humanoid alien shaped like a floating octopus or jellyfish. A big, round, smooth dome "
              "head that glows a soft blue-white from inside, with exactly two large black glossy eyes side by side (two eyes only, not one or three) and no "
              "mouth. Below the head, many long, wavy, semi-transparent tentacles that fade to violet at the tips. "
              "Three of the tentacles end in small, smooth hands: one is clenched as rock, one makes a scissors V sign, "
              "and one is an open paper palm. A thin metallic ring floats around its head like a halo. Strange and a "
              "little eerie, but also a bit cute and comical, not gross. No human body, no human limbs. Not based on "
              "any existing alien character."),
        expressions=[("負けて崩れる", "its glow flickering and fading, tentacles drooping limply")],
        extras=[],
        chibi=("the same round glowing dome head with its two big eyes and the wavy tentacles with rock, scissors and paper hands", "pa"),
        note="人型だと気持ち悪く見えるので、タコ・クラゲのような姿にしている。人の体が出たら「No human body.」と送る。",
    ),
    dict(
        id="aki", name="あき", full="秋山 誠", age=20, role="攻略対象外・主人公の幼なじみで相棒（解説役）",
        color=("カーキ", "#7A7A3A"), point="付箋だらけのボロボロのノート（ジャンブレのデータ帳）",
        pos="his",
        pose=("facing the viewer in a relaxed pose, raising one hand in a casual greeting, with a notebook tucked under "
              "his other arm."),
        body=("a good-natured, good-looking 20-year-old university student, the main character's childhood friend and "
              "self-appointed rock-paper-scissors analyst. Short, messy light brown hair with a few strands sticking up, "
              "warm amber eyes that droop slightly, and a friendly, easygoing grin. Relaxed but stylish summer outfit: "
              "an open khaki short-sleeve camp-collar shirt over a white T-shirt, olive cargo shorts, a canvas tote "
              "bag, and sporty sandals. A ballpoint pen tucked behind one ear and a battered notebook stuffed with "
              "colorful sticky notes."),
        expressions=[("にやり", "a teasing grin"), ("真面目な顔（解説中）", "serious and focused, as if explaining a strategy"),
                     ("驚き", "surprised, eyes wide open")],
        extras=[],
        chibi=("the same messy light brown hair, the open khaki camp-collar shirt over a white T-shirt, the pen behind the ear and the sticky-note notebook", "gu"),
        note="ノートは、試合前に相手のクセを教えてくれる解説役のしるし。主人公より少し目立たない程度に。",
    ),
    dict(
        id="edgar", name="エドガー", full="（ジャンク屋の店主）", age=41, role="攻略対象外・デンキ街のジャンク屋の店主（宇宙人への対抗手段をくれる）",
        color=("ネオングリーンとさび色", "#7CFC4A"), point="ネオングリーンのモヒカンと、両腕にじゃらじゃら巻いた分解途中のスマートウォッチ",
        pos="his",
        pose=("leaning toward the viewer with a huge, mischievous grin, one hand raised in a dramatic \"listen to this!\" "
              "gesture with the index finger up, the other hand twirling a soldering iron like a gunslinger."),
        body=("a tall, wiry, wildly eccentric man around 40 who runs a cluttered junk electronics shop and is obsessed with "
              "UFOs and gadgets. Loud, theatrical and unforgettable, a little suspicious at first glance but clearly "
              "lovable. A neon-green mohawk with shaved sides, thick sideburns, a sharp jaw with stubble, wide light-green "
              "eyes full of excitement, and a big toothy grin. Chunky orange-lensed welding goggles pushed up on his "
              "forehead and a tiny homemade antenna clipped over one ear. A rust-orange mechanic's jumpsuit with the top "
              "half pulled down and tied at the waist by the sleeves, over a black tank top; a work belt with a soldering "
              "iron holstered like a pistol, pliers and coiled wires; heavy, scuffed boots. Both forearms are covered in "
              "several opened-up smartwatches and cable bracelets, and fingerless work gloves. Patches shaped like "
              "planets, rockets and a flying saucer (pictures only, no text) on the jumpsuit. An original character, not "
              "resembling any famous character from anime, film or video games."),
        expressions=[],
        extras=[],
        chibi=None,
        note="どこの国の人かは決めない（見た目で国籍を決めつけない）。2026-12-06：おじいさんすぎて地味だったので、40歳くらいの濃いキャラにした。UFOとガジェットのオタク。",
    ),
    dict(
        id="balloongirl", name="風船の女の子", full="（名前は出さない）", age=7, role="攻略対象外・ワフワフさんに一度も負けない子（宇宙人の本当の狙い）",
        color=("赤（風船）と水色", "#E0413A"), point="赤い風船と、水色のボーダーTシャツ",
        pos="her", child=True,
        pose="standing with her feet apart, holding the string of one red balloon in one hand and making a proud V sign with the other.",
        body=("an ordinary, energetic little girl about 7 years old who lives in the neighborhood. Fair, light skin like "
              "other Japanese children, with only slightly rosy cheeks (not tanned, not dark-skinned). Black hair in two "
              "short, bouncy pigtails tied with light-blue hair ties, big round dark-brown eyes, a band-aid on one cheek. "
              "A straw hat with a light-blue ribbon pushed back on her head, a light-blue and white horizontal-striped "
              "T-shirt, navy blue shorts, a small crossbody pouch shaped like a cat's face, white socks, and white "
              "sneakers with light-blue lines. One red balloon on a white string floats above her. A cool, sporty, "
              "boyish summer look in blue and white, so the red balloon stands out. No yellow clothes, no denim, no "
              "overalls, no sunflowers, no skirt. Nothing that looks like a ghost story or a doll. An original design, "
              "not resembling any famous anime character."),
        expressions=[],
        extras=[],
        chibi=None,
        note="子どもの頭身（約4.5頭身）。名前は出さない。2026-12-06：赤いスカートだと「トイレの花子さん」っぽく、黄色いTシャツとデニムはなーちゃんとかぶるので、水色のボーダーTシャツと紺の短パンにした。赤は風船だけ。",
    ),
    dict(
        id="koyama", name="小山", full="小山 昴（こやま すばる）", age=32, role="攻略対象外・星見電機の若社長（宇宙人に洗脳されている。59日目に戦う）",
        color=("濃紺と銀", "#1F2A44"), point="ゆるいウェーブの紺色の髪と、仕立てのいい濃紺のスーツ、襟の小さな星のピンバッジ",
        pos="his",
        pose=("standing confidently with one hand in his trouser pocket, the other hand lightly adjusting his cuff so that "
              "a sleek black smartwatch shows on his wrist, giving the viewer a calm, charming smile."),
        body=("a cool, handsome 32-year-old elite young company president, the founder of a fast-growing local smartwatch "
              "maker, like the stylish young CEO in a TV drama. Glossy dark navy-blue hair (clearly deep navy, not black), "
              "in soft loose waves with a neat center part, ear-length, sharp but gentle deep-indigo eyes, a clean-shaven, refined face. No "
              "glasses. A perfectly tailored dark navy three-piece suit with a crisp white shirt and a slim silver-gray tie, "
              "a tiny silver star-shaped pin on his lapel (he loves stargazing), polished black leather shoes, and a sleek "
              "black smartwatch on his left wrist. Smart, charismatic and a little mysterious, but not evil-looking. "
              "An original design, not resembling any famous anime character or real person."),
        expressions=[],
        extras=[],
        chibi=("the same tailored navy three-piece suit, the star lapel pin and the black smartwatch, with faintly glowing blue eyes", "choki"),
        note="バトルのちびキャラは、洗脳されている姿（目が青く光る）。立ち絵の「うつろ（blank）」も目が青く光る。2026-12-06：くたびれたおじさんから、かっこいいエリート若社長に変えた。",
    ),
    dict(
        id="prince", name="ジャン王子", full="王寺 煌（おうじ きらめき）", age=22, role="対戦相手・本戦1回戦（黄色い声援のアイドル王子。ネタ枠）",
        color=("白と金", "#F2D16B"), point="白いジャケットと、口にくわえた赤いバラ",
        pos="his",
        pose=("a dramatic, over-the-top princely pose: one hand on his chest, the other hand flung out to the side, "
              "chin up, holding a single red rose between his teeth, winking at the viewer."),
        body=("a dazzling, self-absorbed 22-year-old 'prince' of the rock-paper-scissors world who is treated like a "
              "pop idol, slightly comical. Silky, wavy platinum-blond hair with a sparkle, long eyelashes, bright violet "
              "eyes, a perfect smile. A white double-breasted jacket with gold buttons, gold epaulettes and gold trim "
              "(stage costume, not a real military uniform), a pale pink scarf, white slim pants and white boots, and "
              "white gloves. Small sparkles around him. An original design, not resembling any famous anime character."),
        expressions=[],
        extras=[],
        chibi=("the same platinum-blond hair, white jacket with gold trim and the red rose", "pa"),
        note="ネタ寄り。キラキラはやりすぎくらいでいい。",
    ),
    dict(
        id="kazumi", name="数見", full="数見 理（かずみ おさむ）", age=26, role="対戦相手・準決勝（手を「数える」理系の大学院生）",
        color=("白と青緑", "#2E8B8B"), point="もじゃもじゃの青緑のくせっ毛と、白衣、手にしたタブレット",
        pos="his",
        pose="standing straight, holding a tablet in one hand and pushing his glasses up with the middle finger of the other hand, looking at the viewer calmly.",
        body=("a calm, analytical 26-year-old science graduate student who wins rock-paper-scissors with statistics. "
              "Messy, very curly short hair in a dark teal (deep blue-green, clearly not black and not bright green), fluffy and untamed, sharp but tired teal eyes, thin rectangular "
              "glasses. A white lab coat worn open over a dark teal turtleneck, gray slacks, and plain sneakers. "
              "A tablet in one hand whose screen shows only abstract bar graphs and dots (no text or numbers). "
              "Quiet and intelligent, a little cold but not evil. An original design, not resembling any famous "
              "anime character."),
        expressions=[],
        extras=[],
        chibi=("the same lab coat, rectangular glasses and the tablet", "choki"),
        note="",
    ),
    dict(
        id="master", name="ご主人様（富豪）", full="鳳 麗司（おおとり れいじ）（仮）", age=28, role="攻略対象外・めあを住み込みのメイドにしている、貴族気取りの若い富豪。犬が大好き",
        color=("黒とワインレッド", "#6E1F2E"), point="宝石を鑑定するルーペ（人も「品定め」する目）",
        pos="his",
        pose=("standing elegantly with his weight on one leg, one gloved hand in his trouser pocket, the other hand "
              "holding a small jeweler's loupe up near one eye, looking at the viewer as if appraising an object."),
        body=("a strikingly handsome, wealthy young heir in his late 20s and an eccentric collector who treats people "
              "like items in his collection. Tall and slim. Glossy black hair, a little long, swept back with a few loose "
              "strands falling over his forehead and tied in a short low ponytail. Sharp, cool pale-gray eyes and a "
              "polite, charming smile that never reaches his eyes; elegant, magnetic and quietly unsettling. A tailored "
              "black three-piece suit with a dark wine-red waistcoat, a gold pocket-watch chain, a black silk cravat with "
              "a small wine-red jewel pin, white gloves, polished black shoes, and a long black coat draped over his "
              "shoulders like a cape. An original design, not resembling any famous anime or manga character."),
        expressions=[],
        extras=[],
        chibi=("the same swept-back black hair with a short low ponytail, the black suit with the wine-red waistcoat, "
               "the coat over his shoulders, and the loupe", "pa"),
        note=("めあの話の「ご主人様」。貴族気取りの日本の若い富豪（20代後半）。人もコレクションとして扱うが、犬にだけは"
              "別人のように優しい（2026-12-07 本人）。ジャン王子（白と金・金髪）や小山（紺のスーツ・紺のウェーブ髪）と並べて"
              "見分けがつくか確かめる。暴力の場面は描かない。ちびキャラは山場のジャンブレの勝負で使う"),
    ),
    dict(
        id="suzu", name="すず", full="すず（しゃるの犬・シュナウザー）", age=0, role="攻略対象外・しゃるの飼い犬。めあを連れ出す作戦で、ご主人様を屋敷の外へおびき出す", nonhuman=True,
        color=("灰色", "#9A9A9A"), point="もじゃもじゃの眉毛とひげの、ぽかんとしたおじいちゃん顔",
        pos="its",
        pose="sitting on the ground facing the viewer, head tilted slightly, mouth a little open, looking up blankly.",
        body=("an original pet dog: an elderly miniature schnauzer with salt-and-pepper gray fur. Huge, bushy white "
              "eyebrows that droop over its eyes and a long, shaggy white beard and mustache, which make it look like a "
              "dopey, lovable old grandpa. Small, round, sleepy black eyes half hidden under the eyebrows, a slightly "
              "crooked expression with the tip of its pink tongue sticking out, one ear flopped a little differently "
              "from the other. A plain orange collar with a small round silver tag (no letters). Clumsy, goofy and "
              "endearing, a bit of a 'ponkotsu' face, but clearly well loved and well groomed. A real dog, not "
              "anthropomorphic: four legs, no clothes, no human pose. Not based on any famous dog character or mascot."),
        expressions=[],
        extras=[],
        chibi=None,
        note="2026-12-07 本人：しゃるの犬。シュナウザーのすずちゃん。だいぶポンコツな、愛らしい間抜けなおじいちゃんの顔。ご主人様が思わずなでに出てくる。立ち絵だけ（ちびキャラは要らない）",
    ),
    dict(
        id="otaku", name="厄介オタ", full="（名前なし）", age=27, role="対戦相手・るんのライブの厄介なファン",
        color=("ミントグリーン（るんの色）", "#8EDCC0"), point="ミント色のペンライト1本（指のあいだにはさまず、拳で握って持つ）",
        pos="his",
        pose="standing with his feet apart, his right fist raised to shoulder height holding the single glow stick upright, his left hand on his hip, grinning smugly at the viewer.",
        body=("a pushy, self-important idol superfan in his late 20s, comical rather than creepy. Messy hair under a "
              "mint-green bandana, round glasses, a smug grin. A mint-green happi coat with only star patterns (no "
              "letters) over a T-shirt covered in round pin badges that show only stars and hearts, cargo pants, and a "
              "bulging backpack with rolled-up posters sticking out. He holds exactly one mint-green glow stick: a simple straight glowing mint-green tube with a short plain black handle, gripped by the handle in his closed right fist like a torch, all four fingers wrapped around the handle and the thumb on top, the glowing tube pointing straight up. Only one glow stick in the whole picture, nothing held between his fingers, no other glow sticks in his backpack or pockets. An "
              "original design, not making fun of any real person or group."),
        expressions=[],
        extras=[],
        chibi=("the same bandana, round glasses, mint-green happi coat, and one mint-green glow stick gripped in his other fist by its black handle (only one, nothing between his fingers)", "choki"),
        note="るんのルートで、グッズ売り場の帰りに絡んでくる相手（バトルあり）。",
    ),
    dict(
        id="clerk", name="店員", full="（名前なし）", age=24, role="攻略対象外・ファミレスの店員",
        color=("オレンジ", "#F08A24"), point="注文用の端末",
        pos="her",
        pose="standing politely, holding an order tablet against her chest with both hands, a friendly customer-service smile.",
        body=("a friendly 24-year-old family-restaurant server. Brown hair tied in a neat low bun, warm brown eyes. An "
              "original restaurant uniform: a white short-sleeve blouse, an orange apron with no logo, a black skirt, "
              "black shoes, and a small blank name badge. Ordinary and approachable."),
        expressions=[],
        extras=[],
        chibi=None,
        note="井上が来なくなったときに、ファミレスで話を聞く相手。",
    ),
    dict(
        id="bonbori", name="BONBORI", full="（りぼんの中学の友達。名前は出さない）", age=15, role="攻略対象外・りぼんの回想にだけ出る、音ゲーの友達（中三の冬に事故で亡くなった）",
        color=("あたたかいオレンジ", "#F2A33A"), point="首にかけた、くたびれた白いヘッドホン",
        pos="his",
        pose="standing with one hand in his jacket pocket and the other drumming on the air like a rhythm game, a big, carefree grin.",
        body=("a 15-year-old junior high school boy, a little shorter and younger-looking than the adult characters, with a "
              "bright, carefree personality; the best rhythm-game player in town. Messy, slightly long black hair with a few "
              "stray strands, warm brown eyes. An ordinary, original junior high school winter uniform: a black gakuran-style "
              "jacket worn open over a gray hoodie, black pants, and worn-out white sneakers. A pair of slightly scuffed white "
              "over-ear headphones around his neck, and a thin orange wristband on his left wrist."),
        expressions=[],
        extras=[("笑顔：通常の立ち絵を貼って（smile）",
                 "Edit the attached image. Keep the same character exactly: same face, hair, outfit, headphones, pose, art "
                 "style, and full-body framing at the same size. Change only his expression to a wide, open-mouthed laugh "
                 "with his eyes squeezed shut. Plain solid light gray background.")],
        chibi=None,
        note="りぼんの河川敷の回想（dlg_ribbon_found）にだけ出る。回想の背景は白黒（flashback_riverbank）。",
    ),
]

GYM_REF = ("Match the attached picture exactly: it is the same modern city gym on the same bright summer afternoon, in the same "
           "art style, with the same lighting and colors, the same dark rubber floor, bare concrete pillars, black ceiling with "
           "long LED light strips, and tall windows looking out on dense city buildings and an elevated railway. Draw a "
           "different spot inside this same gym, seen at eye level, with the equipment large and near the center of the "
           "picture so it is easy to recognize even when the picture is cropped. No people. No readable text, no logos, no "
           "numbers. 16:9 landscape. The spot: ")

BACKGROUNDS = [
    ("主人公の部屋（昼）", "room",
     "The room of a 20-year-old male university student in a modern one-room apartment (a Japanese 1K flat built in "
     "the 2020s) on an upper floor in a big Japanese city, on a bright summer afternoon. Clean white walls, light "
     "wood-look flooring (no tatami), a wall-mounted air conditioner, a flat LED ceiling light, and a large aluminum-"
     "framed window with a sheer white curtain moving in the breeze. Simple modern furniture: a white desk with a "
     "laptop, a gaming monitor, a wireless mouse, a smartphone on a charging stand, an open notebook, university "
     "textbooks, and a battered training glove; a low bed with gray bedding; a small bookshelf; a simple black "
     "backpack and a pair of headphones; a game controller on a floor cushion; a small white circulator fan; a "
     "wall calendar and a few sticky notes; a subtle LED strip light behind the monitor. Through the window: a dense "
     "city view of apartment buildings, office towers and an elevated train line under a blue sky with tall summer "
     "clouds. It must look like a present-day young adult's room: not retro, not Showa-era, no school satchel, no "
     "randoseru, no children's items. No people. Posters show only abstract shapes; posters and books have no "
     "readable text, no logos. Eye-level camera. 16:9 landscape.",
     "日常画面の背景になる。夜版は下の「部屋を夜にする」を同じ会話で送る。"),
    ("部屋を夜にする（同じ会話で）", "room_night",
     "Turn this exact same room into a summer night. Keep the layout, furniture and camera angle identical. The ceiling "
     "light is off; only the desk lamp and the soft LED strip behind the monitor are on, and the laptop screen glows "
     "faintly. Through the window: the city lights at night, lit apartment windows, the elevated train line, and the pink "
     "and cyan neon of the electric town in the distance under a dark blue night sky. Still no people and no readable text.",
     "行動のあとの夜のイベント（ニュース・ネットの記事など）は、ほとんどこの部屋で起きる。昼の絵（取り込み済みの room の元絵）を貼ってから送ってもよい。"
     "ファイル名：Backgrounds/room_night.png"),
    ("デンキ街（昼）", "denkigai",
     "The main street of a busy electric town in Japan, in the style of Akihabara, on a bright summer afternoon. Tall, "
     "narrow buildings packed with shops, every wall covered in colorful billboards and vertical banners, an elevated "
     "railway crossing in the background, a game center entrance with crane game machines on the right, electronics "
     "and hobby shops with goods spilling onto the sidewalk, a narrow back alley leading off to the side. Deep blue sky "
     "with tall summer clouds. No people. Billboards and signs show only colorful abstract shapes and anime-like "
     "silhouettes: no readable text, no logos, no brand names, no real characters. Eye-level camera. 16:9 landscape.", None),
    ("デンキ街を夜にする（同じ会話で）", "denkigai_night",
     "Turn this exact same street into a summer night. Keep the layout, buildings, and camera angle identical. Every "
     "billboard and sign is now lit: cyan, pink and purple neon, the glowing screens of the game center, light spilling "
     "onto the pavement under a dark blue night sky. Still no people and no readable text.",
     "昼の絵を元に作るので、同じ場所に見えるかがポイント。他の場所も、昼を作ったらこの文を応用して夜版にする。"),
    ("駅前広場（野良試合・日曜は大会）", "street_square",
     "The busy plaza in front of a large train station in a big Japanese city on a summer afternoon, surrounded by tall buildings with big screens. A paved square with a clock "
     "pole, benches, and planters, and a small temporary outdoor stage on one side with a blank cloth banner. Bright and "
     "lively, the kind of place where people gather. No people. No readable text, no logos. Eye-level camera. "
     "16:9 landscape.", None),
    ("デンキ街の裏路地（夜・めあ／るん）", "denkigai_alley",
     "A narrow back alley in a Japanese electric town in the style of Akihabara, on a summer night. Small multi-tenant "
     "buildings with maid cafés and a basement live venue, stairs going down to a glowing door, pink and purple neon "
     "signs, wet pavement reflecting the lights. No people. Neon signs show only abstract shapes: no readable text, no "
     "logos. Eye-level camera. 16:9 landscape.", None),
    ("ゲーセン（デンキ街・りぼん）", "game_center",
     "The inside of a big, lively game center (video arcade) on the ground floor of a building in an Akihabara-like "
     "electric town, on a summer afternoon. Rows of glowing arcade cabinets, crane game machines full of plush toys "
     "near the entrance (plain colored frames with no words on them), and in the center a row of original rhythm-game "
     "cabinets, each with one flat rectangular upright screen and a single straight row of square buttons below it "
     "(not a round screen, not a ring of buttons around the screen), screens showing only colorful abstract shapes. Colorful LED lights reflecting on the dark polished floor, "
     "a few stools, a change machine against the wall. Exciting and noisy-looking, but clean and modern. No people. "
     "Screens and signs show only abstract shapes: no readable text, no words in English or Japanese, no logos, no real "
     "game machines or characters. 16:9 landscape.",
     "りぼんのいる場所。音ゲーの台は実在の機種に似せない。1回目はクレーンゲームに実在の商標の文字が入り、音ゲーの台が丸い画面の実在機種に似たので、"
     "「文字なし」「四角い画面＋ボタン1列」と書き足した。ファイル名：Backgrounds/game_center.png"),
    ("メイドカフェ（夜・めあ）", "maid_cafe",
     "The inside of a small maid café in a Japanese electric town at night. Pastel pink and black interior, a small "
     "counter, cute decorations, string lights, and a neon heart sign glowing softly on the wall. Cozy but slightly lonely "
     "atmosphere. No people. No readable text, no logos. Eye-level camera. 16:9 landscape.", None),
    ("ライブハウス（夜・るん）", "live_house",
     "A small underground live music venue in the basement of a building in a Japanese electric town, seen from the audience floor. A low stage with pastel blue and pink "
     "stage lights, haze in the air, speakers stacked on both sides, a microphone stand in the center. Empty, just before "
     "the show. No people. No readable text, no logos. 16:9 landscape.", None),
    ("河原（昼・るい）", "riverbank",
     "A wide riverbank of a big river running through a Japanese city on a hot summer afternoon, the city skyline in the distance. A grassy embankment, a calm river, a long concrete "
     "bridge in the distance, tall summer clouds in a deep blue sky. Quiet and peaceful. No people. No readable text. "
     "16:9 landscape.", None),
    ("峠（夜）", "touge",
     "A mountain pass viewpoint parking lot in Japan on a summer night. A winding road with guardrails, a few parked sports "
     "cars with red tail lights glowing, and the glittering lights of a huge city spread out far below. Deep blue night sky with "
     "stars. No people. No readable text, no logos, no real car brands. 16:9 landscape.", None),
    ("峠のてっぺん（夜・灯台）", "touge_summit_night",
     "The open summit of a mountain above a Japanese coastal city on a clear summer night. A small grassy clearing at "
     "the very top with a short gravel path and a low wooden fence along the edge. At one side of the clearing stands an "
     "old, retired white lighthouse, a short round tower with a dark glass lamp room on top; its lamp is off. Beyond the "
     "fence, far below, the glittering lights of a big city spread out to a dark sea and a thin curve of the coast. A "
     "huge, wide night sky full of stars fills the upper half of the picture, open and empty, with room for something to "
     "come down from the sky. Cool blue moonlight on the grass and the tower. The camera stands on the clearing at eye "
     "level; the ground is level and the tower stands straight. No people. No readable text, no logos. 16:9 landscape.", None),
    ("峠のてっぺん（昼・灯台）", "touge_summit",
     "The same open summit of a mountain above a Japanese coastal city on a bright summer afternoon, seen from the same "
     "place and angle. A small grassy clearing at the very top with a short gravel path and a low wooden fence along the "
     "edge. At one side of the clearing stands an old, retired white lighthouse, a short round tower with a glass lamp "
     "room on top. Beyond the fence, far below, the city spreads out to a blue sea and the curve of the coast. A wide "
     "deep-blue sky with tall summer clouds fills the upper half of the picture. Tall summer grass moving in the wind. "
     "The camera stands on the clearing at eye level; the ground is level and the tower stands straight. No people. No "
     "readable text, no logos. 16:9 landscape.", None),
    ("ファミレス（昼・井上）", "family_restaurant",
     "The inside of an ordinary family restaurant on the second floor of a building in a busy Japanese city on a summer afternoon. Booth seats by a large window looking down on a crowded street, "
     "sunlight on the table, a drink bar in the background, glasses of iced tea on the table. Calm, everyday atmosphere. "
     "No people. No readable text, no logos. 16:9 landscape.", None),
    ("アニメショップの店先（昼・なーちゃん）", "anime_shop",
     "The street-level storefront of an original anime goods shop in a busy Japanese electric town on a bright summer "
     "afternoon, seen from the sidewalk. In front of the shop, under a short awning, a long row of colorful capsule toy "
     "vending machines (gashapon) stacked two high, their clear domes full of small colorful capsules. A small bench at "
     "the end of the row. Through the big glass windows, shelves of figures, plush toys, acrylic stands and character "
     "goods are visible; the plush toys are simple original animals (round bunnies, bears, cats) and none of them looks "
     "like any famous character. Posters on the windows show only colorful abstract illustrations of anime "
     "characters, with no letters. The shop sign above the awning shows only an abstract colorful pattern, no letters. "
     "No trains, no cables lying on the ground. Lively, bright and modern, present-day Japan. Not modeled on any real shop chain: no real store design, "
     "colors or logos. No people. No readable text, no logos. 16:9 landscape.",
     "なーちゃんと出会う場所。架空のアニメショップと、店先のガチャの列。実在のチェーン（店名・ロゴ・店の色）に似せない。1回目は窓の中に有名キャラに似たぬいぐるみが入り、看板に英字が出たので書き足した。ファイル名：Backgrounds/anime_shop.png"),
    ("留置所の面会室（ワフワフさんとの面会）", "detention_room",
     "The visitor's side of an ordinary, slightly old visiting room in a Japanese police station (keisatsusho no "
     "menkaishitsu), in the morning. A small, plain, everyday room, not futuristic and not a prison cell. "
     "Walls painted flat pale mint green, a beige vinyl tile floor with a brown baseboard. "
     "On the left, a wide horizontal window of thick glass in a simple silver aluminum frame divides the room; through "
     "the glass you can see the detainee's side, a smaller identical mint-green room with a cream-colored door that has "
     "a frosted glass panel. In the middle of the glass is a small round speaking hole made of concentric clear plastic "
     "rings, about the size of a hand. Under the window runs a long, white, rounded counter shelf fixed to the wall. "
     "One black folding pipe chair stands at the counter facing the glass, and a second folding chair leans against the "
     "right wall. On the right wall, a cream door with a small frosted window, a light switch, and a plain round wall "
     "clock high up near the ceiling, a small air vent above the window. Flat, slightly greenish fluorescent light; quiet "
     "and a little lonely, realistic and mundane. No bars, no sci-fi glass booth, no grille plates, no people. "
     "No readable text. 16:9 landscape.",
     "未来的なガラスの箱になりやすいので、ふつうの警察署の面会室（ミントグリーンの壁・横長の窓・丸い通話穴・白いカウンター・パイプ椅子）と細かく書いた。"
     "イメージの写真があれば一緒に貼って「この写真のような部屋を、ほかの背景と同じアニメ調で」と足すとよい"),
    ("閉めたままの喫茶店シャルロット（しゃるの母の店）", "cafe_charlotte",
     "The inside of a tiny, cozy neighborhood coffee shop (kissaten) in present-day Japan that has been closed for three "
     "years, in the afternoon. A short wooden counter with four round stools, and two small tables by the window; the "
     "chairs are turned upside down on the tables. Behind the counter, a small, tidy kitchen: a two-burner gas stove, a "
     "frying pan hanging on the wall, a shelf with white cups and plates, and a few jars of spices. Soft sunlight comes "
     "through half-closed blinds and lights up floating dust. A thin layer of dust on the counter, but the place was "
     "clearly loved: a small potted plant, now dried, and a framed abstract drawing of a cake on the wall. Warm wood and "
     "cream colors, quiet and a little lonely. Not retro or Showa-era, not a chain cafe. No people. No readable text, no "
     "logos. 16:9 landscape.",
     "しゃるの料理配信の話で、会話の途中にちび主人公ダッシュで入る。ファイル名：Backgrounds/cafe_charlotte.png"),
    ("町はずれの遊園地（しゃるの企画・なーちゃんの後日談）", "amusement_park",
     "A small, slightly old-fashioned local amusement park on the edge of a Japanese town, on a bright summer afternoon "
     "in the present day. Seen from the main path just inside the entrance: a medium-sized Ferris wheel with pastel "
     "gondolas towers in the back, a small family roller coaster with a white steel track loops beside it, and a "
     "merry-go-round with a striped canopy and simple original horses sits in the middle. Along the path, a cotton "
     "candy and soft-serve ice cream stand with a striped awning, a few benches, flower beds, and strings of small "
     "triangular flags. The paint is a little faded in places, but everything is clean and cheerful. Blue sky with big "
     "summer clouds. Not modeled on any real amusement park or theme park: no famous castle, no mascot characters, no "
     "real ride designs or logos. No people. No readable text, no logos. 16:9 landscape.",
     "しゃるの連続企画の3回目『インキャと行く遊園地』と、なーちゃんの一番いい後日談で使う。実在の遊園地（城・マスコット・有名な乗りもの）に似せない。ファイル名：Backgrounds/amusement_park.png"),
    ("夏祭り（夜・28日目）", "festival",
     "A small Japanese summer festival at night on the approach to a shrine tucked between city buildings. Rows of food stalls with glowing paper lanterns, "
     "strings of lights, a goldfish scooping stall, fireworks blooming in the dark sky. No people. No readable text, no "
     "logos. 16:9 landscape.", None),
    ("ジャンク屋の店内（エドガーの店）", "junk_shop",
     "The cramped interior of a tiny junk electronics shop down a back alley of an Akihabara-like electric town. Shelves "
     "crammed to the ceiling with old circuit boards, cables, radios, vacuum tubes and disassembled gadgets; a messy "
     "workbench with a soldering iron, a magnifying lamp and an opened smartwatch; a hanging bare bulb mixed with modern "
     "LED strips. Warm, cluttered and a little mysterious, but friendly. No people. No readable text, no logos. 16:9 landscape.", None),
    ("RSPトーナメントの会場（本戦・準決勝・決勝）", "arena",
     "A large indoor tournament arena in Japan just before the grand final. A raised square stage under bright "
     "spotlights, big screens above it, rows of seats rising in the dark, light haze in the air. Grand and tense. No "
     "people. Screens and banners show only abstract shapes: no readable text, no logos. 16:9 landscape.", None),
    ("ジムのメニュー：ベンチプレス（グー）", "gym_bench",
     GYM_REF + "the free-weight corner. In the center, a flat black padded bench-press bench, seen slightly from the side, "
     "with a barbell loaded with red weight plates resting on its rack. Behind it, a large wall mirror and a long rack of "
     "black dumbbells. A chalk bucket and a folded towel on the floor nearby. Do not draw treadmills.",
     "日常画面でジムのメニューを選んでいるときに右に出る絵（2026-12-07 に、同じジムの別の場所を4枚描く、に決めた）。"
     "取り込めば、選んだあとの場面の背景（特訓の枠の後ろ）もこの絵になる。昼夜の切り替えは無いので夜版は要らない。"
     "新しい会話で、取り込み済みのジムの絵（Assets/Art/Backgrounds/training.png）を貼ってから送る。ファイル名：Backgrounds/gym_bench.png"),
    ("ジムのメニュー：サンドバッグ（チョキ）", "gym_sandbag",
     GYM_REF + "the boxing corner. In the center, a heavy red punching bag hanging straight down from a chain on a ceiling "
     "bracket, clearly the focus. Behind it, a padded wall with a smaller second bag and a speed bag, a pair of red boxing "
     "gloves and a jump rope hanging on hooks. Do not draw a boxing ring or treadmills.",
     "ベンチプレスと同じ会話で続けて送る。絵柄やジムの様子がずれてきたら、ジムの絵をもう一度貼る。ファイル名：Backgrounds/gym_sandbag.png"),
    ("ジムのメニュー：スパーリング（パー）", "gym_sparring",
     GYM_REF + "the boxing ring. A raised boxing ring with a blue canvas floor, red ropes and red corner pads, seen from "
     "outside the ring at a slight angle from one corner, so the whole ring fits in the picture. Spotlights hang above the "
     "ring, and the tall windows with the city view are behind it. The ring is empty.",
     "同じ会話で続けて送る。ファイル名：Backgrounds/gym_sparring.png"),
    ("ジムのメニュー：ランニング（メモリ）", "gym_running",
     GYM_REF + "the cardio area by the windows. A row of three modern treadmills facing the tall windows, seen from behind "
     "and a little to the side, so both the running belts and the city view beyond the windows are clearly visible. A "
     "water cooler and a small potted plant at the side. This must look like a different camera angle from the attached "
     "picture, not a copy of it.",
     "今のジムの絵にもランニングマシンが写っているので、同じ構図にならないよう「後ろから」と指定している。ファイル名：Backgrounds/gym_running.png"),
    ("病室（昼・なーちゃん）", "hospital_room",
     "A private room in a large, modern city hospital in Japan on a bright summer afternoon. A single hospital bed with "
     "white sheets and a light-yellow blanket, an IV stand beside it, a bedside table with a single sunflower in a paper cup, "
     "a few small colorful capsule toys lined up in a row and a smartphone, a folding chair for visitors, and a big "
     "window with a sheer curtain showing the city skyline and tall summer clouds. Calm and bright, not gloomy. No people. "
     "No readable text, no logos. 16:9 landscape.",
     "なーちゃんが倒れたあと。病室の場面は明るく、重さは会話で出す。ファイル名：Backgrounds/hospital_room.png"),
    ("富豪の屋敷の門（夜・めあ）", "mansion",
     "The front gate of a huge, old Western-style mansion in an exclusive residential district on a hill above the city, "
     "on a summer night. A tall black wrought-iron gate, a high stone wall with a small security camera, and a long "
     "driveway lined with trimmed trees leading to a grand mansion where only a few windows are lit. A long black luxury "
     "sedan with tinted windows is parked inside the gate. The glittering city spreads out far below. Beautiful but cold "
     "and oppressive, like a gilded cage. No people. No readable text, no logos, no real car brands. 16:9 landscape.",
     "めあが住み込みで働いている屋敷。屋敷の中は描かない（外から見るだけ）。夜明けの版は「Turn this exact same gate into "
     "early morning just after dawn...」と同じ会話で頼めば、独り立ちの場面にも使える。ファイル名：Backgrounds/mansion.png"),
    ("めあの新しい部屋（朝・独り立ちのあと）", "mea_room",
     "The inside of a small, freshly rented Japanese one-room apartment with light wood-look flooring (no tatami) on a "
     "bright summer morning. Camera and room shape: a simple rectangular, box-shaped room seen in straight one-point "
     "perspective from the doorway, at standing eye level, looking straight at the back wall. The back wall is a flat "
     "rectangle that faces the viewer directly, parallel to the picture, in the center of the image; the left wall, the "
     "right wall, the floor and the ceiling recede evenly toward it, so the room looks like an ordinary box, not a "
     "trapezoid. All vertical lines are perfectly vertical, the floor and ceiling are level, normal lens, no wide-angle "
     "or fisheye distortion. All walls are solid. The back wall has one ordinary aluminum-framed sliding glass window in "
     "its center, with a single pink curtain pushed by the breeze; through the glass, only the upper floors of nearby "
     "apartment buildings and a blue sky with tall summer clouds. Almost empty: a folded futon with a light-blue cover "
     "against the left wall, three unopened cardboard boxes stacked in the back right corner, a small low wooden table "
     "in the middle of the floor with a mug and a pink notebook on it, one small potted plant on the windowsill, and a "
     "simple round LED ceiling light. Nothing else: no kitchen, no front door, no balcony, no railing, no open gaps; the "
     "room is fully enclosed by walls except for the one window. Simple and modest, but full of morning light and new "
     "beginnings. No people. No readable text, no logos. 16:9 landscape.",
     "めあが自分のお金で借りた部屋。エピローグで使う。絵柄の見本として主人公の部屋（room.png）を貼ってから、新しい会話で送る。"
     "2026-12-07：1回目は写真のようにリアル、2回目は正面の壁が抜けて部屋が台形にゆがんだので、カメラの向き（奥の壁に正面から向く）と"
     "部屋の形（ただの箱）を細かく書き、窓の外の電車（実在の路線の色に似やすい）と台所・玄関は描かないことにした。ファイル名：Backgrounds/mea_room.png"),
    # ---- デートの小さいイベントの背景（2026-12-13。本人「物置と倉庫は一緒でいい。他は全部作る」）----
    # どれも新しい会話で、絵柄の見本として主人公の部屋（room.png）を貼ってから送る
    ("映画館の中（デート）", "cinema",
     "The inside of a small, modern movie theater in a city building, during a film. Rows of plush dark-red seats seen "
     "from a few rows back, slightly from the side, so the backs of the seats and the armrests are clearly visible; the "
     "big screen ahead glows with soft white and blue light from the film, which lights the edges of the seats; tiny "
     "aisle step lights on the floor; dark walls with acoustic panels. The theater is almost empty and quiet. Keep the "
     "screen itself plain glowing light with no picture on it. No people. No readable text, no logos. 16:9 landscape.",
     "デートの映画（りぼんの「映画で寝る」・井上の「レイトショー」・なーちゃんの「アニメ映画」）。ファイル名：Backgrounds/cinema.png"),
    ("プリクラの中（デート）", "purikura",
     "The inside of a photo sticker booth in a Japanese game center, seen from where the people stand. A bright, white "
     "and pastel-pink booth: a big camera lens and a touch screen at eye level in the front wall, soft box lights above "
     "and on both sides, a plain white backdrop curtain, a bright floor, and a small shelf with a few cute hair clips "
     "for customers. Very bright and soft lighting, cheerful. The screen shows only soft pastel shapes. No people. No "
     "readable text, no logos, no brand names. 16:9 landscape.",
     "るいの「プリクラ」・りぼんの「写真ぎらい」。ファイル名：Backgrounds/purikura.png"),
    ("せまい物置（デート・閉じ込め）", "storage_room",
     "A cramped, windowless back storeroom, seen from just inside the closed door. Metal shelves on both sides packed "
     "with stacked cardboard boxes, clear plastic bags full of small plush toys, a few folded winter blankets and a "
     "rolled-up rug; a narrow walkway down the middle; a single bare bulb with a pull cord hanging from the ceiling, "
     "giving warm, dim light, with deep shadows in the corners. Dusty but not dirty, a little cozy. No people. No "
     "readable text on the boxes, no logos. 16:9 landscape.",
     "めあの「物置に閉じ込め」（アパートの物置）と、りぼんの「景品の倉庫に閉じ込め」（ゲーセンの景品倉庫）の両方に使う"
     "（本人「物置と倉庫は一緒でもいい」）。だから、ぬいぐるみの袋と冬の毛布の両方を置いている。ファイル名：Backgrounds/storage_room.png"),
    ("カラオケの部屋（デート）", "karaoke",
     "A small private karaoke room in a modern Japanese karaoke shop at night. A U-shaped dark sofa around a low table "
     "with two glasses of soda, a tablet-style song remote and two microphones lying on the table; a big wall screen "
     "glowing with soft colorful abstract light; colorful LED lights in pink and blue along the ceiling; a small "
     "tambourine on the sofa. Cozy and lively. No people. No readable text, no logos. 16:9 landscape.",
     "るいの「カラオケ」。ファイル名：Backgrounds/karaoke.png"),
    ("せまいエレベーターの中（デート）", "elevator",
     "The inside of a small, old elevator in a narrow multi-tenant building in the electric town, seen from the back "
     "corner toward the closed doors. Brushed steel walls with a few scratches, a handrail, a panel of round floor "
     "buttons with a red emergency button and a small speaker grille, a flat ceiling light. The elevator has stopped, "
     "so the light is slightly dim and still. Small and cramped: just enough room for two people. No people. Buttons "
     "show only simple dots, no readable numbers or text, no logos. 16:9 landscape.",
     "るいの「止まったエレベーター」。ここだけは、古いビルなので少し古びていてよい。ファイル名：Backgrounds/elevator.png"),
    ("図書館（デート）", "library",
     "The quiet reading area of a modern public library in the city on a summer afternoon. Long light-wood reading "
     "tables with small desk lamps, tall bookshelves in neat rows, a big window with sunlight coming through a sheer "
     "blind and falling on the tables, a few books stacked on one table. Calm, cool and quiet. No people. Book spines "
     "show only plain colors, no readable text, no logos. 16:9 landscape.",
     "井上の「図書館」。ファイル名：Backgrounds/library.png"),
    ("夜の公園（デート）", "park_night",
     "A small neighborhood park between apartment buildings on a summer night. A set of two swings in the center, a "
     "small slide and a sandbox to the side, a single tall street lamp giving a pool of white light around the swings, a "
     "few trees, a bench, and a vending machine glowing at the edge of the park. Lit apartment windows behind the trees, "
     "a dark blue night sky with a few stars. Quiet and a little lonely, but gentle. No people. No readable text, no "
     "logos. 16:9 landscape.",
     "井上の「夜のブランコ」。ファイル名：Backgrounds/park_night.png"),
    ("井上の家の玄関（雨・デート）", "inoue_entrance",
     "The small entrance hall (genkan) of a modern one-room apartment of a female university student, seen from the "
     "step up into the room, looking toward the open front door, on a summer afternoon in heavy rain. A small tiled "
     "genkan with a pair of navy sneakers, a shoe cabinet with a neat stack of books and a small pudding-shaped key "
     "holder on top, an umbrella stand, a light-blue towel hanging on a hook; through the open door, heavy rain falling "
     "on the outside corridor of the apartment building and gray sky. Neat, simple and quiet. No people. No readable "
     "text, no logos. 16:9 landscape.",
     "井上の「タオルを借りる」。部屋の中は描かない（玄関だけ）。ファイル名：Backgrounds/inoue_entrance.png"),
    ("大学のゼミ室（夏休み・デート）", "seminar_room",
     "A small university seminar room during summer vacation, on a hot afternoon. A long table made of two desks pushed "
     "together, a few office chairs, stacks of papers and binders, a whiteboard with only a few erased smudges, a wall "
     "air conditioner that is clearly turned off, and a single small electric fan on the table. A big window with the "
     "blinds half open, bright summer sunlight and tall summer clouds outside, and the green trees of the campus. A bit "
     "messy and warm. No people. No readable text, no logos. 16:9 landscape.",
     "井上の「ゼミ室の扇風機」。ファイル名：Backgrounds/seminar_room.png"),
    ("夜の病院の中庭（なーちゃん）", "hospital_courtyard_night",
     "The inner courtyard garden of a large, modern city hospital at night in summer. A small stone path between low "
     "trimmed hedges and flower beds, a wooden bench, a few garden lights glowing softly on the ground, the tall hospital "
     "building around the courtyard with only some windows lit, and a dark blue night sky with many stars above. Quiet, "
     "a little secret, and gentle, not scary. No people. No readable text, no logos. 16:9 landscape.",
     "なーちゃんの「夜の中庭」（こっそり抜け出す）。病室の絵（hospital_room.png）を貼ると、同じ病院らしくなる。ファイル名：Backgrounds/hospital_courtyard_night.png"),
    ("バスの中（夕方・デート）", "bus",
     "The inside of a city bus in Japan in the early evening, seen from a seat in the middle, looking toward the front. "
     "Rows of blue seats, hanging straps and yellow handrails, a stop button on a pole, and big windows with warm orange "
     "sunset light coming through and passing city buildings outside. Almost empty and quiet. No people, no driver "
     "visible. No readable text on signs or the display, no logos. 16:9 landscape.",
     "なーちゃんの「帰りのバス」。ファイル名：Backgrounds/bus.png"),
    # 2026-12-17：海のデート（好感度60で1回だけ行ける行き先）。町から電車で1時間ほどの、架空の海水浴場
    ("海水浴場（昼・海のデート）", "beach",
     "A lively public swimming beach in Japan on a bright, hot summer afternoon, about an hour by train from a big "
     "city. A wide stretch of pale sand in the foreground, gentle turquoise waves with white foam, and a deep blue sea "
     "under a clear sky with tall white summer clouds. Colorful beach umbrellas and a few small groups of beachgoers "
     "far away in the middle distance (tiny, simple figures, no faces), a red-and-white lifeguard tower, a yellow "
     "buoy line on the water, and on one side a small wooden beach hut snack stand with a shaved-ice banner that has "
     "no readable text. Green hills and a small lighthouse along the far shore. Cheerful, bright and summery. Leave "
     "the center of the foreground open for characters. No readable text, no logos. 16:9 landscape.",
     "5人の「海」のデート（ev_date_*_beach）。人は遠くに小さく。ファイル名：Backgrounds/beach.png"),
    ("夕方の海（海のデート）", "beach_evening",
     "The same public swimming beach in Japan at sunset on a summer evening, after most people have gone home. The "
     "sun sinking into the sea and painting the sky orange, pink and soft violet, long golden reflections on the calm "
     "waves, the wet sand shining near the water's edge, a few closed beach umbrellas, a red-and-white lifeguard tower "
     "seen as a silhouette, and the small lighthouse on the far shore with its light just turning on. Quiet, warm and "
     "a little wistful. Leave the center of the foreground open for characters. No people. No readable text, no "
     "logos. 16:9 landscape.",
     "海のデートの帰りぎわ。昼の海の絵（beach.png）を貼ると、同じ浜らしくなる。ファイル名：Backgrounds/beach_evening.png"),
]

FINISHING = [
    ("かわいく直す（どのヒロインでも、同じ会話で）",
     "Make her much cuter and more appealing, like the heroine of a popular dating sim. Bigger, brighter eyes with "
     "sparkling highlights and long lashes, a softer and rounder face, a faint smile and a light blush, glossier hair. "
     "Keep her hairstyle, colors, outfit, and pose the same.",
     "怖い・地味・大人びすぎに出たら、作った会話でそのまま送る。服や髪型は変えずに顔と雰囲気だけ直る。"),
    ("合成テスト（夜のデンキ街と、りぼんの立ち絵を両方貼って）",
     "Place the character from the second image into the first image, standing on the street in front of the game center "
     "entrance, full body, at a natural scale. Keep her anime cel-shaded style exactly as it is; do not make her realistic. "
     "Match the lighting to the scene: cool cyan light from the game center on one side and pink neon on the other. "
     "Slightly blur the background to keep the focus on her. 16:9.",
     "背景とキャラが馴染むかを見る。キャラだけ浮いていたら、背景のぼかしを強くするよう頼む。"),
    ("全員を並べて確認（全員の気に入った1枚を貼って）",
     "Line up the characters from all attached images side by side in one image, full body, at the same scale, keeping "
     "each one exactly as drawn. Plain light gray background. 16:9.",
     "絵柄が揃っているか、背の高さの差が自然かを一目で確かめる。"),
]

# 通常立ち絵だけを先に一通り作るときの順番（id, ひとこと）
STANDING_ORDER = [
    ("ribbon", "見本。完成版を保存しておく（もう作ってあればとばす）"),
    ("mea", "ここから、りぼんの完成版を貼って送る"),
    ("run", ""),
    ("inoue", ""),
    ("nana", ""),
    ("hero", "目が見えたら「前髪をもっと長く」と送る"),
    ("aki", ""),
    ("shal", ""),
    ("yankee", ""),
    ("champion", "見た目は仮"),
    ("fly", "見た目は仮（男性）"),
    ("wafuwafu", "実在のマスコットに似ていないか確かめる"),
    ("alien", "見た目は仮"),
    ("edgar", ""),
    ("balloongirl", "子どもの頭身になっているか確かめる"),
    ("koyama", "かっこいい若社長。悪人顔にしない。59日目の目が青く光る差分も作る"),
    ("prince", "本戦1回戦。ネタ寄り"),
    ("kazumi", "準決勝"),
    ("master", "めあの「ご主人様」。貴族気取りの20代後半。犬好き"),
    ("suzu", "しゃるの犬（シュナウザー）。ポンコツなおじいちゃん顔"),
    ("otaku", "るんのルートの相手。実在の人や団体をからかう感じにしない"),
    ("clerk", "ファミレスの店員"),
]

WORKFLOW = [
    "りぼんの立ち絵を作り、気に入る1枚が出るまで作り直す。これが全員の「絵柄の見本」になる",
    "同じ会話のまま、りぼんの表情差分とちびキャラを作る",
    "他のキャラは1人ごとに新しい会話で、りぼんの見本の画像を貼ってからプロンプトを送る（このページのプロンプトは、見本に合わせる一文が先頭に入っている）",
    "背景を作る。デンキ街のように昼も夜も出てくる場所は、昼を作ったら同じ会話で夜版にする",
    "合成テストと、全員を並べた確認をする",
]

CHECKS = [
    "差分で別人になっていないか（髪の色、ワンポイント、目の形、服）",
    "20歳以上に見えるか。幼く見えたら、立ち絵のプロンプトの Character: のあとに mature face を足す",
    "背景とキャラが馴染むか",
    "看板に変な文字が出ていないか",
    "るんとるいで、目と泣きぼくろが同じか",
]

TIPS = [
    "差分は、基準を作った会話の中で頼む。会話が長くなって崩れてきたら、基準の画像を貼り直してから頼む",
    "背景は透明にできないので、立ち絵は単色背景で出して、あとで切り抜く",
    "プロンプトに作家名やスタジオ名（「〇〇風」）は入れない",
    "製品に使う前に、生成ツールの商用利用の条件を確認する",
    "主人公のプロンプトは、見た目が決まってから足す",
]


# =====================================================================
# 画面イメージ（UI のコンセプト画）
# =====================================================================

# ゲームのタイトル（確定）
TITLE = "ジャンブレ！"

UI_STYLE = (
    "Polished game UI concept art for a Japanese anime-style dating sim and rock-paper-scissors battle game, "
    "set in a busy district of a big Japanese city during summer vacation. Anime-film-style background with realistic lighting; "
    "attractive anime-style characters in a modern Japanese dating-sim style, with large expressive eyes, clean lineart "
    "and cel shading with soft highlights; whenever the hero appears, his long bangs hide his eyes. UI: modern translucent panels with soft "
    "shadows and a thin glowing edge; bright sky blue, white and warm orange by day, deep navy with cyan and pink "
    "neon by night. Recurring motifs: Japanese road direction signs (white text on blue) for places to go, a "
    "tear-off day calendar for the date, and a small cartoon hand making a rock-paper-scissors sign as the "
    "selection cursor. Keep on-screen text short. 16:9."
)

UI_STYLE_REF = (
    "Match the UI style of the attached screen exactly: the same panel shapes, colors, fonts, glow, and icon "
    "style. Draw the new screen described below."
)

HERO = ("the hero (the player character): a cool, handsome young man with jet-black hair whose long bangs completely "
        "hide his eyes, in an open dark navy short-sleeved shirt (short sleeves, never long or rolled-up sleeves) over a "
        "white T-shirt and black pants")

# プロローグの元カノ。頭と髪はいつも傘で隠す（誰なのかを決めないため。story-research.md 5-5）
EX = ("a slim young woman in a white short-sleeved blouse, a long pale-gray pleated skirt and "
      "white sneakers, holding a large dark navy umbrella low over her head, so that her head, face and hair are "
      "always completely hidden by the umbrella")

PROLOGUE_PLACE = ("a pedestrian crossing under an elevated train line in the electric-town district of Hoshimi, at dusk "
                  "on the last day before summer vacation, in a sudden heavy summer downpour. The wet asphalt reflects "
                  "blurred pink and cyan neon from billboards that show only abstract shapes, and the traffic lights "
                  "glow red. The rain has emptied the usually crowded street: nobody else is there")

PROLOGUE_TAIL = ("Keep the bottom quarter of the picture simple (wet road and reflections only), because a dialogue box "
                 "will be placed there. Cold blue-gray tones with small spots of neon color. Melancholic and quiet, like "
                 "the breakup scene of a TV drama.\n\nNo text, letters, logos or user interface anywhere. 16:9.")

CG_STYLE = (
    "A breathtaking key frame from a high-budget theatrical anime film, used as an event illustration in a modern "
    "Japanese dating sim. A highly detailed, painterly background with rich, realistic lighting and atmosphere: "
    "volumetric light, soft bloom, light particles in the air, reflections, gentle depth of field and cinematic color "
    "grading. The characters are drawn in the same clean anime style as the attached images and stay faithful to "
    "their designs (same face, hair, outfit and colors), with large expressive eyes, fine lineart and soft cel shading "
    "with delicate highlights. An emotional, story-telling composition with one clear focal point, like the single "
    "most memorable shot of a movie. Whenever the hero appears, draw him as " + HERO + "; never show his eyes. Keep "
    "the bottom quarter of the picture calm and simple, because a dialogue box will be placed there. No text, "
    "letters, logos, watermarks or user interface anywhere. 16:9 widescreen. "
    "Camera and perspective: use a natural, believable camera like a real film shot, at about eye level unless the "
    "scene says otherwise, with one consistent perspective for the whole picture. Tables, counters, machines, seats "
    "and walls must face a sensible direction and line up with each other and with the people using them; nothing "
    "may look tilted, warped or floating. Hands really touch what they hold or press. Show only what the scene needs: "
    "leave out extra props and furniture that are not mentioned, and keep the main characters large and clear. "
    "Body shape: keep each character's figure and proportions exactly as in the attached character images, "
    "including height, slimness and bust size; do not make the bust bigger or smaller than in the attached image."
)

FRIEND = ("the hero's best friend, a friendly young man with messy light brown hair and a pen behind one ear, in an "
          "open khaki shirt")


ROOM = ("the room of a 20-year-old male university student in a modern 2020s one-room city apartment with white walls, "
        "wood-look flooring, an air conditioner and an LED light: a desk by the window with a "
        "laptop, a smartphone, a notebook and a battered training glove, a bed against the wall, a black backpack, a "
        "calendar and a few sticky notes on the wall; a young adult's room with no school satchel or children's items. "
        "No people")


# 彼女のCGのカメラ（2026-12-19 本人「画角に気をつけてほしい」）。どこから・どの高さで・どこまで映すか
CAMERA = {
    "cg_ribbon_neighbor": "first-person, at sitting eye level, turned to the side; her cabinet straight in front of us in the same perspective as ours; framed from her head down to the button panel.",
    "cg_ribbon_festival": "at eye level from the customer side of the counter, a little to her front-left; the counter runs straight across the picture; framed from the waist up for both people; no prize shelf in view.",
    "cg_ribbon_beach": "first-person, from a little above, looking down at her in the float; the inner tube is a flat ring lying on the water.",
    "cg_ribbon_movie": "from the front at seat height, facing the two of them, as if from the screen; the row of seats runs straight across the picture; framed from their heads to their laps.",
    "cg_ribbon_cosplay": "first-person, standing at eye level, a few steps away; she is in the middle from head to knees; her cabinet stands straight beside her; the crowd small and blurred behind.",
    "cg_mea_costume": "first-person, standing at eye level, a few steps away; she is in the middle from head to knees; the café counter and tables level behind her.",
    "cg_ribbon_number1": "first-person, at her eye level, very close; her face in the middle; the river and bridge softly blurred behind.",
    "cg_mea_cheki": "straight on at chest height, like the instant camera itself; both people from the waist up, centered; a plain café wall behind them.",
    "cg_mea_suzu": "first-person, standing, looking down a little; she and the dog large in the middle, the young man behind them.",
    "cg_mea_festival": "first-person, at crouching height, across the goldfish tub; the tub's rim runs straight across the bottom.",
    "cg_mea_beach": "first-person, standing on the sand at eye level; she is in the middle, full body, looking back at us.",
    "cg_mea_discharge": "at eye level from the side, medium shot; the two of them in front, the mother a step behind between them; the hospital entrance straight behind.",
    "cg_inoue_festival": "at eye level from slightly in front of them as they walk toward the camera; the stone wall on one side, the bright stalls on the other side.",
    "cg_inoue_beach": "first-person, standing and looking down at her on the towel; the umbrella's edge at the top; the bright sea and the crowded beach behind.",
    "cg_inoue_towel": "first-person, from the doorway at eye level, looking into the hallway; the door frame straight at the edges.",
    "cg_inoue_aan": "first-person, sitting at her side, close; her face and the spoon in the middle of the picture.",
    "cg_nana_maid": "first-person, sitting at the table; the table runs straight across the bottom with the plate in front of us; she stands across it.",
    "cg_nana_festival": "first-person, at eye level, a step away; her raised arm and the bracelet in the upper middle; the stall straight behind her.",
    "cg_nana_beach": "first-person, standing on the sand, at eye level; she is in the middle, full body, the waves coming in from the side.",
    "cg_nana_courtyard": "first-person, at crouching height, very close; the hedge at one edge, the path and the flashlight beam behind her.",
    "cg_rui_goods": "at eye level from the side of the merchandise table, medium shot; the table runs straight along the back; the three people from the waist up.",
    "cg_rui_festival": "first-person, at eye level, a step away; the yakisoba tray held out toward us at the bottom middle.",
    "cg_run_beach": "first-person, standing at eye level, a few steps away; she is in the middle, full body.",
    "cg_rui_outside": "first-person, at eye level, close; the street and the elevated tracks go straight back behind him.",
    "cg_nana_couple": "first-person, standing beside the bed, looking down a little; the bed runs straight across the picture; her face and her hands on our sleeve in the middle.",
    "cg_inoue_confess": "first-person, at eye level from the passage; she leans out from the shadow in the middle; the bright stage far behind her.",
    "cg_aki_match": "first-person, at eye level, a few steps away; his whole upper body in the middle; our fist at the bottom.",
    "cg_shal_stream": "first-person, sitting at the counter; the counter runs straight across the bottom; he is in the middle behind it.",
    "cg_fly_dawn": "first-person, at eye level, a step away; the car and the road edge run straight across; the sunrise sky fills the upper half.",
    "cg_kazumi_semi": "first-person, standing on the stage at eye level; the stage floor is level and straight; he is in the middle.",
    "cg_champion_finals": "at eye level from behind the hero's shoulder; the champion in the middle of the level stage; the front row of the stands at one side, clearly behind the hero.",
    "mv_alien_k1a": "at eye level from behind the hero, wide shot; the summit clearing is level; the president small in front of him.",
    "cg_rui_cap": "at eye level from the front, medium shot of both from the waist up; the passers-by small in the background.",
}

# 主人公の目線で描く絵（2026-12-19 本人が仕分けを OK）。主人公は描かない（手や腕だけ出ることはある）
POV_KEYS = {"cg_ribbon_cosplay", "cg_mea_costume", "cg_ribbon_neighbor", "cg_ribbon_beach", "cg_ribbon_number1", "cg_nana_courtyard", "cg_nana_festival", "cg_nana_beach", "cg_nana_maid", "cg_nana_couple", "cg_mea_beach", "cg_mea_festival", "cg_mea_suzu", "cg_inoue_beach", "cg_inoue_towel", "cg_inoue_aan", "cg_inoue_confess", "cg_rui_festival", "cg_run_beach", "cg_rui_outside", "cg_aki_match", "cg_shal_stream", "cg_fly_dawn", "cg_kazumi_semi", "mv_inoue_k2a", "mv_inoue_k2b", "mv_inoue_k3a", "mv_inoue_k3b", "mv_inoue_k4a", "cg_inoue_finals", "mv_rui_k4", "mv_ribbon_k4b", "mv_nana_k2a", "mv_nana_k2b", "mv_alien_k3a", "mv_alien_k3b"}

def screen(key, title, body, note=None, attach=None, kind="ui", ref=True, redo=False):
    # redo=True：ファイルはもうあるが、作り直すのでページに出しておく
    return dict(key=key, title=title, body=body, note=note, attach=attach, kind=kind, ref=ref, redo=redo)


def screen_prompt(s):
    if s["kind"] == "cg":
        cam = CAMERA.get(s["key"])
        pov = ("\n\nPoint of view: first-person, through the hero's own eyes. \"We\" and \"us\" mean the hero. Do not draw "
               "the hero himself; at most his own hand or forearm (short dark navy sleeve) may appear at the edge of the "
               "picture. The other person looks at or acts toward the viewer.") if s["key"] in POV_KEYS else ""
        return CG_STYLE + "\n\n" + s["body"] + pov + ("\n\nCamera: " + cam if cam else "")
    if s["kind"] == "art":
        return s["body"]
    parts = []
    if s["ref"]:
        parts.append(UI_STYLE_REF)
    parts.append(UI_STYLE)
    parts.append(s["body"])
    return "\n\n".join(parts)


MOB_CHIBI = ("Make a chibi character for a rock-paper-scissors battle game, in the same art style as the attached chibi: "
             "about 2.5 heads tall, cute super-deformed proportions, clean lineart and flat cel shading, full body, "
             "plain white background. No text, letters, numbers or logos anywhere, not even on clothes. The character: ")
MOB_CHIBI_REF = ("Make another chibi character for the same rock-paper-scissors battle game, in exactly the same art style "
                 "as the attached chibis: the same head size, line weight, flat cel shading and colors, about 2.5 heads "
                 "tall, full body, plain white background. No text, letters, numbers or logos anywhere, not even on "
                 "clothes. The character: ")
# 強さの段で、ポーズの気合いを変える（弱い人はゆるく、強い人は落ち着いて迫力がある）
MOB_TIER = {
    1: "A loose, casual pose, not taking the match too seriously,",
    2: "A ready, confident fighting stance,",
    3: "A calm, composed but intimidating stance with a strong presence,",
}


def mob(key, title, desc, hand, tier, first=False, note=None):
    base = MOB_CHIBI if first else MOB_CHIBI_REF
    attach = "主人公のちびキャラ（player_chibi）" if first else "主人公のちびキャラ（player_chibi）と、近所の小学生のちび（street_kid_chibi）"
    return screen(key, title, base + desc + " " + MOB_TIER[tier] + " " + GESTURES[hand].format(pos="their") + ".",
                  attach=attach, kind="art",
                  note=("ファイル名：Characters/" + key + "/" + key + "_chibi.png" + ("。" + note if note else "")))

KEY_CAST = (
    "Attached are the standing illustrations of five characters, in this order: the white-haired girl with headphones and cyan "
    "inner hair color (Ribbon), the pink-haired girl in the black maid-style cafe dress with twin tails (Mea), the idol girl with "
    "soft pastel mint-green twin tails (Run), the girl with the black bob and round glasses (Inoue), and the girl with the "
    "light-brown side ponytail (Nana). Draw these exact five characters: the same faces, hair, eye colors, outfits "
    "and accessories, in the same anime art style as the attached images. Do not add or remove any accessories.")

KEY_POSES = (
    "Each girl has a pose that fits her personality: Ribbon, cool and a little smug, flashing a V sign with her "
    "headphones around her neck; Mea, cheerful and sweet, making a heart shape with both hands; Run, a sparkling idol, "
    "winking and pointing at the viewer; Inoue, standing slightly apart at the edge of the group, holding her paperback book "
    "to her chest with a small, reserved smile; Nana, bursting with energy, jumping with one fist raised high like "
    "\"rock\" in rock-paper-scissors.")

KEY_RULES = (
    "No text, letters, numbers, logos, signs with writing, user interface, buttons or frames anywhere in the image. "
    "No other people in the foreground; a few tiny, blurred passersby in the far distance are fine. 16:9 landscape.")

# タイトルとメニューのための書き下ろしの背景（キャラ入り）。ページでは「背景」に出す
KEY_ART = [
        screen("key_menu", "メニュー画面の背景（キャラなし）",
               "Using the same scene, lighting and art style as the previous image, make a new version for the game's "
               "main menu screen.\n\n"
               "Composition: the left 40% of the picture must be calm and simple, because menu buttons will be placed "
               "on top of it: just soft, slightly out-of-focus sky and distant buildings, low detail and low contrast, "
               "nothing eye-catching there. The right 60% shows the overpass and the electric town. No characters.\n\n" + KEY_RULES,
               attach="なし（タイトルの背景を作った会話の続きで送る）", kind="art",
               note="タイトルの背景と同じ会話で作ると、場所と光が揃う。左側にメニューを置く。ファイル名：Backgrounds/menu.png"),
]


GYM_PANEL = ("Draw a background for a small framed cut-in panel in a cute chibi-style game, in the same art style as "
             "the attached chibi picture: clean dark lineart, flat cel shading, soft bright colors, simple shapes, not "
             "realistic. Do not draw the character or the equipment from the attached picture; they will be layered on "
             "top later. Aspect ratio 4:3. The inside of a bright, modern city gym in the daytime, a close-up of one spot "
             "seen straight on. Keep the lower half of the picture simple and fairly empty (mostly plain dark-gray rubber "
             "floor), because the character will stand in front of it. No people, no text, no numbers, no logos. The spot: ")

GYM_PANEL_REF = ("Draw another background in exactly the same art style as the attached background picture: the same "
                 "flat, simple, picture-book look, clean dark lineart, flat cel shading, soft bright colors and no realistic "
                 "texture or lighting. It is the same bright, modern city gym in the daytime, a close-up of another spot seen "
                 "straight on. A landscape 4:3 picture that fills the whole image edge to edge (no white margins, no frame). "
                 "Keep the lower half simple and fairly empty (mostly plain dark-gray rubber floor, like the attached picture), "
                 "because a character will stand in front of it. No people, no text, no numbers, no logos. The spot: ")

GYM_SHEET = ("Using the attached chibi character, make a two-frame workout animation of the same character for a small "
             "cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 "
             "on the right half, with plenty of empty white space between them so they can be cut apart. Both frames "
             "show the same character at exactly the same size and scale, seen from the same angle, standing on the same "
             "ground line, in the same outfit (keep his long bangs hiding his eyes). The two poses must be clearly "
             "different, because they alternate quickly to show the movement. A few sweat drops are fine. No speed lines, "
             "no dust, no floor shadow, no text. Plain white background. ")

RUN_SHEET = ("Using the attached chibi character, make a three-frame running animation of the same character for a small "
             "cut-in panel in a game. One wide image with the three frames side by side, left to right, with plenty of empty "
             "white space between them so they can be cut apart. Every frame shows the same character at exactly the same "
             "size and scale, seen exactly from the side, facing right, in the same outfit (keep his long bangs hiding his "
             "eyes), running on the same simple dark-gray treadmill, drawn identically and in the same place in every frame. "
             "This is a fast, energetic sprint, not a walk or a jog. In every frame: his upper body leans clearly forward, "
             "both elbows are bent at a sharp right angle with fists clenched, the arms swing opposite to the legs, his hair "
             "and the hem of his open shirt flutter backward, his mouth is gritted with effort, and a few sweat drops fly off "
             "behind him. The three frames must look clearly different: "
             "Frame 1 (flying stride): both feet are in the air above the belt. The leg nearer to the viewer is in front, "
             "knee raised high to hip level, foot reaching forward; the far leg is behind, with the heel kicked up toward his "
             "bottom. The near arm is swung back, the far arm forward. His body is at its highest point. "
             "Frame 2 (landing): his body is at its lowest point, slightly crouched. One foot is planted flat on the belt "
             "right under his hips with the knee bent; the other leg is swinging through, knee bent, its foot beside the "
             "supporting knee. Both arms are close to the body, in mid-swing. "
             "Frame 3 (flying stride, legs swapped): the exact opposite of frame 1. Both feet are in the air; now the far "
             "leg is in front with the knee raised high, and the near leg is behind with the heel kicked up toward his "
             "bottom. The near arm is forward, the far arm back. His body is at its highest point. "
             "No speed lines, no dust, no floor shadow, no text. Plain white background.")

SCREEN_GROUPS = [
    ("タイトルとロゴ", [
        screen("logo", "タイトルロゴ（3案）",
               "Game logo design only, on a plain white background. The title \"" + TITLE + "\" in bold, energetic "
               "Japanese lettering, with a stylized hand forming rock, scissors and paper worked into the letters. "
               "The feel of a retro Japanese hobby anime, but clean and modern. Show three different variations side "
               "by side.", kind="art",
               note="ロゴは何度か作り直して、いちばん読みやすいものを選ぶ。"),
    ]),
    ("野良の相手（ちびキャラだけ）", [
        mob("street_kid", "近所の小学生", "a cheeky little elementary-school boy, clearly the shortest of all, in a backward red cap, a white tank top, blue shorts and sneakers, with a bandage on one knee and a grin showing a missing front tooth.", "gu", 1, first=True,
            note="最初にこれを作る。残りの8人は、主人公とこの子の2枚を貼って作る（大きさと線をそろえる）"),
        mob("street_salaryman", "昼休みのサラリーマン", "a tired, slightly slouching office worker in his 30s, average height, in a white short-sleeved shirt, a loosened blue tie and gray slacks, an ID card on a lanyard tucked into his breast pocket, holding a half-eaten convenience-store rice ball in his other hand.", "pa", 1),
        mob("street_obachan", "買い物帰りのおばちゃん", "a cheerful, plump middle-aged woman on her way home from the supermarket, short and round, with tight permed hair, a floral blouse, a cardigan and comfortable flat shoes, a big reusable shopping bag with green onions sticking out hanging from her arm.", "pa", 1),
        mob("street_student", "暇な大学生", "a lanky, sleepy university student with messy bed hair and half-closed eyes, in an oversized gray hoodie, shorts and slides, holding a smartphone in his other hand.", "choki", 2),
        mob("street_regular", "広場の常連", "a friendly, sun-tanned regular of the plaza in his 40s, a little round in the belly, with a towel around his neck, a faded green polo shirt, beige work pants and a bucket fishing hat.", "pa", 2,
            note="あきの続きの話で「パーのおっさん」と呼ばれる人。だからパーを出している"),
        mob("street_gambler", "ストリートの勝負師", "a sly, grinning street gambler in his 30s, thin and wiry, in round tinted sunglasses and a loud aloha shirt worn open over a tank top, with a toothpick in his mouth and a thin gold chain. A shady, talkative charm, not scary.", "choki", 2),
        mob("street_veteran", "元選手のおじさん", "a big, burly former pro player in his 50s, broad-shouldered, with a gray crew cut and a thick neck, in an old, faded plain navy team jacket with no marks or lettering, his fingers wrapped in white tape.", "gu", 3),
        mob("street_hustler", "賭けジャンブレの猛者", "a wild-looking, intimidating hustler in his 30s, medium build, with long, unkempt dark-brown hair tied back in a loose low ponytail, stubble, and a wide, fearless grin with sharp, gleaming eyes. A dark-red embroidered souvenir jacket with an original white crane design on the back, worn open over a plain white T-shirt, baggy black pants, and wooden geta sandals. A thick wad of play money sticking out of his jacket pocket. Not sleek or stylish: rough and dangerous.", "pa", 3,
            note="チャンピオン（オールバック・黒と金のジャージ・静かでクール）と似ないように、長髪をしばった荒っぽい見た目と赤いスカジャンにした"),
        mob("street_oldman", "謎の老人", "a tiny, mysterious old man, about as short as the kid, with a long white beard and bushy eyebrows, in a plain gray yukata and wooden sandals, leaning on a cane with one hand, eyes closed and smiling calmly.", "choki", 3,
            note="ちびキャラが無くても、通常の立ち絵があればそれが出る"),
    ]),
    ("演出用（場面転換・日付）", [
        screen("player_run", "主人公のちびキャラ（走る・2コマ目）",
               "The attached image is one frame of a running animation of this chibi character, dashing to the right. "
               "Draw the other frame of the same run: the same character, same size, same scale, same head position and "
               "same side view, but with the arms and legs swapped. In this frame the LEFT leg is forward and the RIGHT "
               "leg pushes off behind, the RIGHT arm swings forward and the LEFT arm swings back. The pose must clearly "
               "differ from the attached frame; everything else stays identical: outfit, hair (long bangs still hide the "
               "eyes), smartwatch, colors and line style. Only one image. No speed lines, no dust, no shadow on the floor. "
               "Plain white background. No text.",
               attach="走るちびの1コマ目（player_run1）", kind="art",
               note="1コマ目（player_run1）は取り込み済み。最初に頼んだときは2枚とも同じ形で出てきたので、1コマ目だけ使っている。2026-12-06 に2コマ目だけ頼み直したが、また同じ形だったので使っていない（急がない）。"
                    "今は1コマを上下に弾ませて走らせているので、無くても演出は成り立つ。2コマ目ができたら交互に出す。"
                    "土ぼこりや集中線はコードで足すので、絵には入れない。"
                    "ファイル名：Characters/player/player_run2.png"),
        ]),
    ("休む（河原で昼寝）", [
        screen("icon_rest", "「休む」のアイコン",
               "Make one new button icon in exactly the same style as the attached icon sheet: one simple object drawn in "
               "cream off-white with thick black outlines and a little comic halftone-dot shading, centered on its own "
               "slightly tilted square color card with a thick black border and a hard black drop shadow. The card is "
               "green. Plain white background around the card. Keep the object bold, chunky and simple so it still reads "
               "at a very small size. No text, no letters, no numbers, no people, no hands.\n"
               "The object: a straw sun hat lying on a small tuft of grass, as if someone is napping under it, with three "
               "small zigzag sleep marks floating up from it on the upper right (simple zigzag shapes, not real letters).",
               attach="前のアイコンの一覧（gemini_icons.jpg か、ジムの4つのアイコンの画像）", kind="art",
               note="日常の画面の「休む」（1列目の2番目）と、右の大きい絵に使う。ほかのボタンと同じ描き方にそろえるため、前に作ったアイコンの一覧を貼る。"
                    "色の面はゲームで塗るので、カードの色はちがっても絵だけ切り抜いて使う。"
                    "2026-12-08 に取り込んだ（草と Zz の絵）。ファイル名：UI/Icons/icon_rest.png"),
        screen("rest_panel", "休むときの枠の背景（河原・昼）",
               "Redraw the attached background picture in exactly the same art style (clean dark lineart, flat cel "
               "shading, soft bright colors, simple shapes, not realistic), but change the composition. A landscape 4:3 "
               "picture that fills the whole image edge to edge (no white margins, no frame). A peaceful grassy riverbank "
               "on a bright summer afternoon, seen from close to the ground, as if lying in the grass. The lower two "
               "thirds of the picture must be only a wide, gently sloping lawn of plain, soft green grass with a few small "
               "wildflowers scattered near the bottom edge: no water, no path, no stairs, no trees and nothing tall in "
               "this area, because a chibi character lying on his back will be placed across the middle and lower part "
               "of the picture. The river is only a thin, sparkling strip far away near the horizon, at about one third "
               "from the top, with a tiny bridge and a few small distant houses and trees. Above it, a wide blue sky with "
               "big fluffy white clouds. No people, no text, no numbers, no logos.",
               attach="今の河原の枠の背景（rest_panel。絵柄をそろえるため）", kind="art",
               note="1枚目は川が画面の真ん中を横切っていて、寝ころんだちびの頭が川にかかってしまった（本人「川に被ってない？」）。"
                    "下の3分の2を草だけにして、川は遠くの細い帯にする。"
                    "2枚目（作り直し）は川が描かれず、草原になった。ちびが草の上にきれいに収まるので、これを使う（2026-12-08）。"
                    "ファイル名：Backgrounds/rest_panel.png"),
        screen("player_nap", "主人公のちびキャラ（河原で昼寝・2コマ）",
               "Using the attached chibi character, make a two-frame napping animation of the same character for a small "
               "cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 "
               "on the right half, with plenty of empty white space between them so they can be cut apart. Both frames "
               "show the same character at exactly the same size and scale, seen from the side, in the same outfit (keep "
               "his long bangs hiding his eyes), lying on his back on the ground for a relaxed afternoon nap: both hands "
               "behind his head, one knee bent up, mouth slightly open, completely at ease. Everything is the same in both "
               "frames except the breathing: in frame 1 his chest and belly are slightly raised (breathing in); in frame 2 "
               "they are slightly lowered and his mouth is a little more open (breathing out), and the tip of his hair is "
               "blown a little by the breeze. Do not draw grass, ground, a shadow, sleep marks or text. Plain white "
               "background. ",
               attach="主人公のちびキャラ（ジムの特訓のちびと同じもの）", kind="art",
               note="2コマを交互に出して寝息を見せる。「Zz」はコードで出すので、絵には入れない。地面の草は背景（rest_panel）の方にある。"
                    "ファイル名：Characters/player/player_nap1.png・Characters/player/player_nap2.png"),
        screen('suzu_chibi', 'すずのちびキャラ（もと）',
               'Make a chibi version of this same dog: a miniature schnauzer drawn in cute super-deformed proportions, with a big head about as large as the body, short stubby legs and a small round body, sitting and facing the viewer. Keep the same gray and silver fur, the same bushy white eyebrows and big shaggy white beard, the same floppy folded ears, the same orange collar with a round silver tag, and the same blank, slightly dopey old-man face: small dark eyes looking at nothing in particular, mouth a little open with the tongue tip showing. Same clean lineart and flat cel shading as the attached image. Full body, centered. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.',
               attach='すずの立ち絵（suzu_normal）', kind="art",
               note='時間の経過の窓（timePass）に出す、すずのちびの元の絵。これを貼ってから、下の4つのパターンを頼む。ファイル名：Characters/suzu/suzu_chibi.png'),
        screen('suzu_yawn', 'ちびすず：あくび（2コマ）',
               'Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. The dog sits facing the viewer in both frames. Frame 1: the usual blank, dopey face with the mouth slightly open. Frame 2: a huge, lazy yawn, mouth wide open showing the pink tongue curled up, eyes squeezed shut, head tilted back a little, ears drooping. Everything else is the same in both frames. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.',
               attach='すずのちびキャラ（suzu_chibi）', kind="art",
               note='窓が出たら1 → 2 →（少し止めて）1。ファイル名：Characters/suzu/suzu_yawn1.png・suzu_yawn2.png'),
        screen('suzu_run', 'ちびすず：ぐるぐる駆け回る（2コマ）',
               'Using the attached chibi dog, make a two-frame running animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Both frames show the dog seen from the side, facing right, running happily at full speed with the same dopey face, tongue flapping out and the beard and ears blown back. Frame 1: front legs stretched forward and back legs stretched back, body in the air. Frame 2: all four legs tucked together under the body. Everything else is the same in both frames. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.',
               attach='すずのちびキャラ（suzu_chibi）', kind="art",
               note='2コマを速く交互に出しながら、窓の中をぐるっと一周（または左右に行ったり来たり）させるのは画面の動きでやる。左向きは絵を左右反転。ファイル名：Characters/suzu/suzu_run1.png・suzu_run2.png'),
        screen('suzu_tail', 'ちびすず：しっぽをふる（2コマ）',
               'Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Both frames show the dog from behind at a three-quarter angle, sitting and looking back over its shoulder at the viewer with the same blank, dopey face, so the short stubby tail is clearly visible. Frame 1: the tail points up and to the left. Frame 2: the tail points up and to the right, and the head tilts very slightly. Everything else is the same in both frames. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.',
               attach='すずのちびキャラ（suzu_chibi）', kind="art",
               note='2コマを交互に出して、しっぽをぱたぱた。ファイル名：Characters/suzu/suzu_tail1.png・suzu_tail2.png'),
        screen('suzu_doze', 'ちびすず：うとうと（2コマ）',
               'Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. The dog sits facing the viewer in both frames, getting sleepy. Frame 1: eyes half closed, head upright. Frame 2: eyes fully closed, head drooped forward and down so the beard rests on the chest, ears flopping forward. Everything else is the same in both frames. No ground, no shadow, no motion lines, no sweat drops, no "Zz" marks, no text. Plain white background.',
               attach='すずのちびキャラ（suzu_chibi）', kind="art",
               note='1と2をゆっくり交互に出して、こっくりこっくり。ファイル名：Characters/suzu/suzu_doze1.png・suzu_doze2.png'),
        screen('suzu_crash', 'ちびすず：ロゴにぶつかって転ぶ（2コマ）',
               'Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Frame 1: the moment the dog, running to the right, smacks face-first into an invisible flat wall on its right side: seen from the side, the face is squashed flat against the right edge, the body is still leaning forward, the eyes are squeezed shut, the ears and beard fly forward from the impact. Frame 2: the dog has fallen over on its back, belly up, all four short legs sticking up in the air, head on the ground, with cartoon "X X" eyes (each eye drawn as a small x), tongue hanging out of the side of the mouth, completely knocked out in a funny way. Draw only the dog, not the wall. No ground, no shadow, no motion lines, no stars, no sweat drops, no text. Plain white background.',
               attach='すずのちびキャラ（suzu_chibi）', kind="art",
               note='走ってきて（suzu_run）、ロゴにぶつかった瞬間に1、はね返って2で止まる。目の「×」は絵に描く。星やぴよぴよを足すなら画面の方で。ファイル名：Characters/suzu/suzu_crash1.png・suzu_crash2.png'),
        screen('suzu_pull', 'ちびすず：縄をくわえてロゴを引っぱる（2コマ）',
               'Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Both frames show the dog seen from the side, facing left, playing tug-of-war with a thick, light brown twisted rope: the dog bites down firmly on the rope with its teeth clearly gripping it, and the rope runs straight out of its mouth horizontally to the left for a short length, about the length of the dog\'s head, and simply ends there with a clean cut end (it will be continued separately). The dog is leaning back to the right with all four short legs braced and digging in, looking very determined with the bushy eyebrows pulled down. Frame 1: leaning back hard, head pulled back, the rope stretched straight and tight. Frame 2: shaking its head to the side while still pulling, eyes squeezed shut, one front paw lifted, ears flapping, the rope tilted slightly downward. In both frames the rope leaves the mouth at the same height. Draw only the dog and the short piece of rope; nothing tied to the rope. No ground, no shadow, no motion lines, no sweat drops, no text. Plain white background.',
               attach='すずのちびキャラ（suzu_chibi）', kind="art",
               note='縄の短いはしをくわえて、ぐいぐい引っぱる。絵の縄は頭くらいの長さで切れていて、その先からロゴまでの縄は画面の方で線として描いてつなぐ（縄の色はこの絵に合わせる）。2コマを交互に出しながら、ロゴを少しずつ右に寄せて、かたむける。ファイル名：Characters/suzu/suzu_pull1.png・suzu_pull2.png（今の、何もくわえていない絵と入れかえ）'),
        screen('suzu_bite', 'ちびすず：ロゴの端の字をかじる（2コマ）',
               'Using the attached chibi dog, make a two-frame animation of the same dog for a small cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 on the right half, with plenty of empty white space between them so they can be cut apart. Both frames show the same chibi dog at exactly the same size and scale. Both frames show the dog seen from the side, facing right, standing up on its short hind legs with both front paws reaching forward and resting on the top edge of an invisible thick board in front of it on the right, gnawing on the top corner of that board like a chew toy. Frame 1: mouth wide open, about to chomp down, eyes wide and excited, ears perked up. Frame 2: jaws clamped down hard on the invisible edge, cheeks puffed, eyes squeezed shut in satisfaction, head tilted to one side as if tugging and chewing, ears flapping. In both frames the mouth stays at the same height and position. Draw only the dog; nothing in its mouth, no board, no crumbs. No ground, no shadow, no motion lines, no sweat drops, no text. Plain white background.',
               attach='すずのちびキャラ（suzu_chibi）', kind="art",
               note='ロゴの左はしの「ジ」に、うしろ足で立って前足をかけて、がじがじかじる。すずはロゴより奥に出して、口のところに「ジ」の角を重ねる。1と2を交互に出す。ファイル名：Characters/suzu/suzu_bite1.png・suzu_bite2.png'),
        screen("player_busy", "主人公のちびキャラ（時間の経過・後ろ姿で手元を動かす・2コマ）",
               "Using the attached chibi character, make a two-frame looping animation of the same character for a small "
               "cut-in panel in a game. One wide image with the two frames side by side: frame 1 on the left half, frame 2 "
               "on the right half, with plenty of empty white space between them so they can be cut apart. Both frames "
               "show the same character at exactly the same size and scale, in the same outfit, seen from directly behind "
               "(we see only the back of his head and his back, no face), standing with his upper body leaning slightly "
               "forward, both elbows bent and both hands busy in front of his chest, hidden by his own body, as if he is "
               "absorbed in doing something with his hands. Everything is the same in both frames except the hands and "
               "head: in frame 1 the right elbow is raised and the head tilts slightly left; in frame 2 the left elbow is "
               "raised and the head tilts slightly right, so alternating them looks like he is busily working away. Do not "
               "draw any object, desk, machine, game controller, pen or tool in his hands; nothing in front of him. No "
               "ground, no shadow, no motion lines, no sweat drops, no text. Plain white background.",
               attach="主人公のちびキャラ（ジムの特訓のちびと同じもの）", kind="art",
               note="時間がたつだけの場面（ゲーセンで何曲か遊ぶ・課題でなやむ など）で、白い縁の枠の中に出す。どの場面でも使うので、手元の物は描かない（体で隠れる）。"
                    "枠の中は白。「・・・・」は画面で出す。2コマを交互に出す。"
                    "ファイル名：Characters/player/player_busy1.png・Characters/player/player_busy2.png"),
    ]),
    ("イベントCG（物語の山場）：劇場アニメのワンシーンのように・立ち絵を貼る・GPTで1枚ごとに新しいチャット", [
        screen("cg_prologue", "プロローグ（雨に打たれる主人公と、去っていく彼女）",
               "Scene: " + PROLOGUE_PLACE + " except the two of them.\n\n"
               "A wide cinematic shot of the moment right after the hero has been dumped. On the left side, the hero "
               "from the attached image stands still in the rain, seen from behind at a three-quarter angle: no "
               "umbrella, completely soaked, his black hair and navy shirt dripping and clinging to him, shoulders "
               "slightly dropped, head tilted down, arms hanging at his sides, his right hand still loosely clenched in "
               "a fist. His eyes are not visible. On the right side, a few steps away, his girlfriend is walking away from "
               "him toward the far side of the crossing: " + EX + ". She glances back at him over her shoulder as she leaves, but the "
               "tilted umbrella keeps her face completely hidden; only the turn of her shoulder shows that she is looking "
               "back. Lots of empty rainy space between them to show the distance.\n\n" + PROLOGUE_TAIL,
               kind="cg", attach="主人公の通常の立ち絵",
               note="名前を決めた直後のプロローグ。この一枚絵の上で、振られるやり取りを文字だけで流してから、暗転して夜のデンキ街であきの場面。"
                    "元カノは頭と髪を傘でいつも隠す（顔を見せない。誰なのかを決めないため）。"
                    "右手のこぶしは「最初は絶対グー」のクセ（グーを出して負けた）の小ネタ。"
                    "元カノの顔や髪が見えたら「Her face and hair must be completely hidden by the umbrella.」、"
                    "主人公の目が見えたら「His eyes must not be visible.」と送る。"
                    "ファイル名：Backgrounds/prologue_rain.png（会話がこの名前で使っている）"),
        screen("cg_wafu_meet", "風船を配るたぬき（出会い）",
               "A blazing summer afternoon in the pedestrian-only main street of an Akihabara-like electric town, heat "
               "haze over the asphalt, colorful shop signs with only abstract shapes. The shabby tanuki mascot costume "
               "from the attached image hands red balloons to a crowd of happy children. In front of it, a small girl "
               "(the girl from the attached image) has just won rock-paper-scissors against the mascot and throws both "
               "arms up in triumph, while the mascot holds out its losing paw. A little apart, the hero has just asked "
               "to play too, pointing at himself; the mascot keeps its body toward the children and only turns its "
               "head away from him, coldly snubbing him, and does not offer him a balloon. Bright, cheerful and a "
               "little funny.",
               kind="cg", attach="ワフワフさんの立ち絵（wafuwafu_normal）＋ 風船の女の子（girl_normal）",
               note="ev_wafu_meet（歩行者天国）。大人の相手はしない、と断られる場面。ファイル名：Backgrounds/cg_wafu_meet.png"),
        screen("cg_run_reveal", "ステージの上で、ウィッグが落ちる（るんの正体）",
               "A small, packed underground live house. A scuffle breaks out in the front row, and the idol from the "
               "attached image leans far out from the edge of the stage, one hand stretched toward the crowd to stop "
               "the fight. In that instant her soft pastel mint-green twin-tail wig slips off and hangs in mid-air, "
               "revealing short black hair underneath: the young man from the second attached image, wide-eyed. "
               "Frozen moment: the crowd's glow sticks stop in the air, every face turned to the stage, pastel blue and "
               "pink stage lights cutting through the haze, a few loose strands of the wig glittering in the light.",
               kind="cg", attach="るんの立ち絵（run_surprised）＋ るいの立ち絵（rui_surprised）",
               note="ev_run_reveal。物販の前の客がもめて、止めに入ったところで落ちる（前の案の「扇風機で飛ぶ」はやめた）。"
                    "ファイル名：Backgrounds/cg_run_reveal.png"),
        screen("cg_tanuki_alley", "路地裏のたぬき（目が青く光る）",
               "Night in a narrow back alley of an Akihabara-like electric town, wet pavement, tangled cables and air "
               "conditioner units, pink and cyan neon spilling in from the main street. The shabby tanuki mascot costume "
               "from the attached image crouches at the back door of an electronics shop, its arms full of stolen "
               "circuit boards, and slowly turns its head toward the viewer; its eyes glow an eerie blue. In the near "
               "foreground, the hero's wrist device lights up blue by itself. Creepy, but a little sad.",
               kind="cg", attach="ワフワフさんの立ち絵（wafuwafu_blank）",
               note="ev_tanuki_stakeout。メイドカフェで張り込んだ夜。この絵のあと、たぬきとバトル。ファイル名：Backgrounds/cg_tanuki_alley.png"),
        screen("cg_wafu_news", "逮捕のニュース（夜の部屋のテレビ）",
               "The hero's small apartment room at night, lit only by a TV. On the TV screen, a night news report: the "
               "shabby tanuki mascot costume from the attached image is being led to a police car by two officers, red "
               "lights flashing. It does not resist at all; its head is tilted back, looking up at the night sky. "
               "The hero's silhouette sits in the dark in the foreground, seen from behind, frozen. The TV is the focus.",
               kind="cg", attach="ワフワフさんの立ち絵（wafuwafu_blank）",
               note="ev_wafu_arrest_news（家のテレビで見る。前の案のコンビニはやめた）。テレビの字幕は入れない。ファイル名：Backgrounds/cg_wafu_news.png"),
        screen("cg_interrogation", "面会室のワフワフさん（中の人）",
               "An ordinary, slightly old visiting room in a Japanese police station with flat pale mint-green walls, "
               "morning light. Behind a wide glass window in a silver aluminum frame, with a small round speaking hole, "
               "sits the tired middle-aged man from the attached image, the person inside the mascot costume, smiling "
               "faintly and a little sadly. The hero's reflection is faint on the glass.",
               kind="cg", attach="ワフワフさんの「中の人」（wafuwafu_inner）",
               note="ev_wafu_visit。今は背景（detention_room）と立ち絵で出しているので、後回しでよい。ファイル名：Backgrounds/cg_interrogation.png"),
        screen("cg_antenna", "峠の草むらのアンテナ",
               "Night at the far end of a mountain pass, tall summer grass under a starry sky, the lights of the city "
               "glittering far below. The hero's hands part the grass to reveal a crooked homemade antenna built from "
               "scavenged electronic parts: an amplifier wrapped round and round with wire, half-finished, a tiny red "
               "light blinking at its base, and a single strand of brown tanuki-costume fur stuck at its base. Quiet "
               "and ominous.",
               kind="cg",
               note="ev_touge_receiver。組みかけで半分止まっている（前の案の「59」の画面はやめた）。ファイル名：Backgrounds/cg_antenna.png"),
        screen("cg_koyama_touge", "峠の上の小山社長（決勝前夜）",
               "The summit of a mountain pass at night, the lights of a huge city spread far below and a sky full of "
               "stars. Beside a now fully built, tall homemade antenna that hums with pale blue light, stands the "
               "handsome young company president from the attached image, in his tailored navy three-piece suit with "
               "the star lapel pin. He turns toward the viewer with a calm, empty smile; his eyes and the smartwatch on "
               "his wrist glow an eerie blue. In the foreground, the hero, out of breath, seen from behind; his own "
               "wrist device glows blue too, the light leaking out around a small homemade cover shaped like a cute "
               "robot face with three round eyes in a row.",
               kind="cg", attach="小山の「うつろ（koyama_blank）」",
               note="ev_touge_koyama。前の案の「くたびれた中年」はまちがい（32歳の若社長）。ファイル名：Backgrounds/cg_koyama_touge.png"),
        screen("cg_alien", "光の中から降りてきたもの（決勝前夜）",
               "The summit of a mountain pass at night, the sky glowing in strange, unnatural colors. A huge column of "
               "blue light pierces the sky, and the alien from "
               "the first attached image descends slowly inside it, its three glowing arms joined into a ring above it, "
               "the ends shaped like rock, scissors and paper hands. Grass and dust blow outward, the city lights far "
               "below. The hero stands facing it, small in the frame, seen from behind, fists clenched. On his wrist "
               "device is a small homemade cover shaped like a cute robot face with three round eyes in a row (the "
               "middle one a tiny camera lens), shining softly. Behind him, the young company president from the "
               "second attached image sits dazed on the ground, as if just waking up.",
               kind="cg", attach="宇宙人の立ち絵（alien_normal）＋ 小山（koyama_sad）",
               note="ev_alien_invasion。小山社長に勝ったあと、峠で見る（前の案の「町の上・あきと一緒」はやめた）。小山は正気にもどったばかりで、うしろに座りこんでいる。"
                    "主人公のジャケッチには、エドガーの「ロボの顔のカバー」（目が3つ）が付いている（「ロボの顔のおかげだよ」）。"
                    "3本の腕の輪は、星見電機のロゴと同じ形。ファイル名：Backgrounds/cg_alien.png"),
        screen("cg_champion_cup", "駅前カップに王者が飛び入り（4日目）",
               "Sunday morning in a station-front plaza in a big Japanese city, summer sun. A small, homemade tournament "
               "stage with a hand-painted banner showing only abstract shapes and a few folding chairs. The reigning "
               "champion from the attached image steps onto the little stage with his arms crossed, and the small "
               "crowd of locals turns in shock. Beside the stage, a cheerful young streamer with fluffy orange-brown "
               "hair, two colorful hair clips and an orange apron holds a microphone, mouth wide open in surprise. In "
               "the foreground, seen from behind, the hero and " + FRIEND + " freeze.",
               kind="cg", attach="チャンピオンの立ち絵（champion_normal）",
               note="ev_cup_champion。司会はしゃる。ここで負けて「決勝であいつに勝つ」が目標になる。ファイル名：Backgrounds/cg_champion_cup.png"),
        screen("cg_prince_entrance", "ジャン王子の入場（本戦1回戦）",
               "A big indoor tournament arena. Pink smoke and spotlights; the dazzling prince character from the attached "
               "image walks out of the smoke down the runway holding a red rose in his teeth, giving a dazzling wink, while the audience screams, "
               "waving pink paper fans (uchiwa) and glow sticks. The fans show only hearts and abstract shapes, no "
               "letters. Comical and over the top.",
               kind="cg", attach="ジャン王子の立ち絵（prince_normal）",
               note="ev_tournament_round1。ネタ枠。会場の9割が王子のファン。ファイル名：Backgrounds/cg_prince_entrance.png"),
        screen("cg_inoue_finals", "決勝の相手は井上",
               "A huge tournament arena under blinding spotlights, the crowd a blur of light and pink paper fans behind. "
               "The young woman from the attached image walks up the steps onto the final stage without her glasses, "
               "holding them folded in one hand, her eyes fixed on the viewer, calm and fierce. Light glints off the "
               "glasses' lenses. Her hair moves slightly in the air from the stage fans.",
               kind="cg", attach="井上の「メガネなし（inoue_noglasses）」",
               note="ev_finals_inoue。メガネはもう外している（伊達だった）。ファイル名：Backgrounds/cg_inoue_finals.png"),
        screen("cg_inoue_confess", "優勝インタビューのあと、井上が呼ぶ",
               "Right after the final, in the arena. Gold confetti still drifts through the spotlights over the "
               "stage far behind, where the victory interview has just ended, and the crowd is still cheering. In "
               "the dim side passage near the stage, the young woman from the attached image, without glasses, leans"
               " out from the shadow a few steps in front of us and looks straight at us, cheeks red, a small, "
               "embarrassed but happy smile, one hand slightly raised as if calling \"over here.\"",
               kind="cg", attach="井上の「メガネなし（inoue_noglasses）」と「照れ（inoue_shy）」",
               note="dlg_inoue_confess（優勝インタビューで井上のことを話したあと「ねえ。こっち」）。ファイル名：Backgrounds/cg_inoue_confess.png"),
        screen("cg_ribbon_number1", "2人ともナンバーワン（りぼん）",
               "A riverbank at sunset in late summer, the grassy slope and the river glowing gold, a railway bridge "
               "far off behind her. We are sitting on the slope right next to the young woman from the attached "
               "image, and she has turned to us: her face is very close, only a hand's width away, filling the "
               "middle of the picture, and she looks straight into our eyes with a gentle, shy smile, cheeks red. "
               "Her wrist is free of bandages. No name tag on her hoodie. Warm backlight around her, the wind moving"
               " the grass and the small, muted violet ribbon bow in her snow-white hair. Quiet, tender and full of "
               "promise.",
               kind="cg", attach="りぼんの立ち絵（ribbon_smile）",
               note="ev_ribbon_number1（河原のデート）。2026-12-19 本人：チャームを付けるところは意識しなくてよい。同じような画角で、すごく近くで見つめ合う。ファイル名：Backgrounds/cg_ribbon_number1.png"),
        screen("cg_ribbon_cosplay", "バイトの日：ネコ耳の衣装（りぼん）",
               "The rhythm-game corner of a busy arcade in an electric-town district in the evening, colorful neon "
               "and screens showing only abstract shapes and falling notes. A small crowd is gathered around the "
               "rhythm-game cabinets in the background, blurred, holding up smartphones whose screens show only "
               "light. Right in front of us, beside her rhythm-game cabinet, the young woman from the attached image "
               "has been made to wear an original collab-event costume instead of her usual clothes: a black "
               "cat-ear headband, a short white-and-black sleeveless top that leaves her midriff bare, a short "
               "frilly black skirt, black thigh-high socks, fingerless cat-paw gloves and a small cat-tail accessory. "
               "It shows much more skin than she ever would choose, but nothing is explicit and no underwear is "
               "visible. The small, muted violet ribbon bow is still in her snow-white hair. She has just noticed us: "
               "she tugs the hem of the skirt down with one hand and covers her bare stomach with the other arm, face "
               "bright red, eyes turned away from us, lips pressed together. Embarrassed, cute and a little funny. "
               "No name tag. No readable text, no logos.",
               kind="cg", attach="りぼんの立ち絵（ribbon_normal）",
               note="ev_date_ribbon_cosplay（バイトの日：来ないで）。2026-12-19 本人：ネコ耳で露出多めの衣装を着せられて恥ずかしがる。全年齢の範囲（下着は見せない）。ファイル名：Backgrounds/cg_ribbon_cosplay.png"),
        screen("cg_mea_costume", "新しいメイド服の試着（めあ）",
               "The inside of a cute pastel-pink maid café at night after closing time: chairs turned up on some "
               "tables, only the warm lights over the counter on. The young woman from the attached image steps out "
               "from behind the curtain of the staff room in front of us, trying on a new maid outfit the café owner "
               "designed: it is the same pink-and-black maid style, but far too daring, a tiny frilly skirt, a small "
               "apron, bare shoulders, and a back made of only a few thin crossed ribbons. It shows much more skin "
               "than a normal maid uniform, but nothing is explicit and no underwear is visible. She hugs her own "
               "arms across her chest, knees pressed together, face bright red, looking at us with an embarrassed, "
               "half-angry, half-laughing expression, as if saying \"this is impossible.\" Her long pink twin tails "
               "and black ribbons as in the attached image. Comical and sweet. No readable text, no logos.",
               kind="cg", attach="めあの立ち絵（mea_normal）",
               note="ev_date_mea_costume（新しいメイド服）。2026-12-19 本人：オーナーが作った新作を主人公にだけ見せるが、露出がすごすぎて「これは着れないね」。全年齢の範囲（下着は見せない）。ファイル名：Backgrounds/cg_mea_costume.png"),
        screen("cg_run_private_live", "観客ひとりの引退ライブ（るん）",
               "A small, cozy underground live house for about fifty people, empty except for two people. On the low "
               "stage, the idol from the first attached image, in her full mint-green and white idol stage costume and "
               "long mint-green twin tails, sings into a microphone with her eyes closed, swaying gently. Soft pastel "
               "mint-green and pink stage lights glow through the haze with small sparkles of light. In the center of "
               "the floor, only a few steps from the stage, the hero from the second attached image stands alone, seen "
               "from behind, raising one glowing mint-green penlight. Warm, intimate and beautiful: the only fan at "
               "her last concert.",
               kind="cg", attach="るんの立ち絵（run_normal）＋ 主人公（player_normal）",
               note="ev_run_private_live。最後は「るん」の衣装で歌う（2026-12-16 に変更）。ファイル名：Backgrounds/cg_run_private_live.png"),
        screen("cg_nana_couple", "一生のお願い（なーちゃん）",
               "A hospital room in the evening, orange light through the window. The windowsill behind her is "
               "crowded with a small trophy, an acrylic character stand and a photo from a maid café day. We stand "
               "beside the bed. The young woman from the attached image, in hospital clothes, sits on the bed and "
               "holds the sleeve of our arm with both hands (our short dark navy sleeve and forearm at the edge of "
               "the picture), looking up at us with a shy, serious, slightly teary smile, cheeks red.",
               kind="cg", attach="なーちゃんの入院服の立ち絵（nana_hospital_tearsmile）",
               note="ev_nana_couple。「一生のお願い。あたしの、彼氏になって」。アクスタの絵柄は、実在のキャラにしない。ファイル名：Backgrounds/cg_nana_couple.png"),
        screen("cg_mea_rescue", "屋敷の窓から連れ出す（めあ）",
               "Night at a grand Western-style mansion on a hill. In the foreground, the hero has climbed up to a "
               "lit second-floor window and holds out his hand; the young woman from the first attached image, in her "
               "maid outfit, leans out of the window and grabs it, eyes wide and teary. Far below, by the open front "
               "door, the aristocratic young man from the second attached image kneels hugging a scruffy gray "
               "miniature schnauzer (the dog from the third attached image) in pure bliss, not noticing anything. "
               "Moonlight and warm window light, a little funny and very romantic.",
               kind="cg", attach="めあの立ち絵（mea_surprised）＋ ご主人様（master_smile）＋ すず（suzu_normal）",
               note="ev_mea_rescue。すずにご主人様の気を引かせて、そのすきに連れ出す。ファイル名：Backgrounds/cg_mea_rescue.png"),
        screen("cg_end_true", "夏の終わり、ワフワフさんが戻る（トゥルーエンド）",
               "The last day of summer vacation, late afternoon in the crowded pedestrian-only main street of an "
               "Akihabara-like electric town, golden light and long shadows. The shabby tanuki mascot costume from the "
               "attached image is back, surrounded by laughing children; the little girl from the attached image jumps "
               "beside it. The mascot holds out a single red balloon to the hero, who reaches up to take the string, "
               "seen from a three-quarter back angle. Bright, warm and a little bittersweet, like the last shot of a "
               "summer movie.",
               kind="cg", attach="ワフワフさんの立ち絵（wafuwafu_happy）＋ 風船の女の子（girl_happy）",
               note="ev_end_true。「大人に配る風船は、ないのです。今日だけ、なのです」。ファイル名：Backgrounds/cg_end_true.png"),
    ]),
    # 2026-12-19 本人が選んだ、彼女ごとの5枚（序盤・夏祭り・海・小さいイベント・クライマックス）。
    # 盛り上がるところ（河川敷・病室の前・屋敷・決勝の井上・引退ライブ）は映像にする。
    ("イベントCG：彼女ごとの5枚（2026-12-19 本人が選んだ。cg_ribbon_number1・cg_nana_couple・cg_inoue_confess は上のものを使う）", [
        screen("cg_ribbon_neighbor", "隣の台の店員さん（りぼん・序盤）",
               "The rhythm-game corner of a busy arcade in an electric-town district in the evening, colorful neon "
               "and screens showing only abstract shapes and falling notes. We are sitting at our own rhythm-game "
               "cabinet and have turned to look at the identical cabinet right next to us. At that cabinet, the "
               "young woman from the attached image, on her day off, plays with lightning-fast hands; her fingertips"
               " are really pressing down the glowing round buttons. We see her side profile: headphones on her "
               "ears, the small, muted violet ribbon bow in her snow-white hair, eyes calm and half-closed, the "
               "faintest smile. No name tag on her hoodie. At the near edge of the picture, the side of our own "
               "cabinet. Cool and a little magical: the moment we learn that she is the top-ranked player.",
               kind="cg", attach="りぼんの立ち絵（ribbon_normal）",
               note="ev_ribbon_neighbor。ランキング1位が本人だとわかる場面。2026-12-19 本人：台の向きと紫のリボン、ボタンを押していない手を直す。ファイル名：Backgrounds/cg_ribbon_neighbor.png"),
        screen("cg_ribbon_festival", "夏祭り、パーカーで射的（りぼん）",
               "A summer festival at night: strings of red and white paper lanterns, a crowd in yukata blurred in the "
               "background, a taiko drum stage glowing far off. Seen from the side and a little in front of a "
               "shooting-gallery counter: the young woman from the attached image, in her usual hoodie and skirt (not a "
               "yukata, no name tag), leans over the counter and aims a toy cork gun with calm, perfect focus, one eye "
               "closed; a small round cork has just popped out of the muzzle and flies out of the picture. The shelf of "
               "prizes is outside the picture; we only see the counter, her and the hero. Beside her, the hero watches, "
               "impressed, holding a clear bag of the prizes she has already won. Warm lantern light, cool and cute.",
               kind="cg", attach="りぼんの立ち絵（ribbon_normal）",
               note="ev_festival_ribbon。「的、止まってるから。譜面より簡単」。2026-12-19 本人：コルク銃にして、景品の棚は映さない。ファイル名：Backgrounds/cg_ribbon_festival.png"),
        screen("cg_ribbon_beach", "海、浮き輪（りぼん）",
               "A bright summer beach with clear turquoise water and white sand, the shore and beach umbrellas "
               "behind. We are standing waist-deep in the water, looking down a little: right in front of us, the "
               "young woman from the attached image, in the same swimsuit (she has left the white hoodie and the "
               "headphones on the sand), floats in a big pastel inner tube; she is inside the ring, her body goes "
               "down through the hole of the tube into the water, and her arms rest on top of the tube. She looks up"
               " at us with a small, satisfied, sleepy smile. Our own hand holds the edge of the tube at the bottom "
               "of the picture. Sparkling water and light reflections, calm and sweet.",
               kind="cg", attach="りぼんの水着の立ち絵（ribbon_swim_normal）",
               note="ev_date_ribbon_beach（海のデート）。泳げないので浮き輪。「浮いてる」。2026-12-19 本人：主人公は水着、りぼんは浮き輪の輪の中に入る。ファイル名：Backgrounds/cg_ribbon_beach.png"),
        screen("cg_ribbon_movie", "映画で寝る（りぼん）",
               "Inside a dark movie theater, seen from the front, from below the big screen: the screen is behind the "
               "camera, and its soft blue-white light shines straight onto the two of them and the rows of seats behind "
               "them; there is no other light. The young woman from the attached image has fallen fast asleep with her "
               "head on the hero's shoulder, mouth slightly open, her headphones around her neck, one sleeve-covered "
               "hand still holding a half-eaten bucket of popcorn on her lap. No name tag on her hoodie. The hero sits "
               "stiffly upright and stares at the screen, not daring to move; both of his hands rest naturally on his "
               "knees. A few empty seats around them. Quiet, warm and a little funny.",
               kind="cg", attach="りぼんの「目を閉じた（ribbon_eyesclosed）」",
               note="ev_date_ribbon_10（デートの小さいイベント）。「肩、いい枕だった」。2026-12-19 本人：名札を外す、光はスクリーンから、主人公の腕を自然に。ファイル名：Backgrounds/cg_ribbon_movie.png"),
        screen("cg_mea_cheki", "じゃんけんチェキ（めあ・序盤）",
               "Inside a cute pastel maid café with cream walls, pink accents and warm lights. Seen from the point of "
               "view of the instant camera: the young woman from the attached image, in her maid outfit, poses for an "
               "instant photo (cheki) side by side with the hero. Together they make one heart shape with their hands "
               "between them: she makes her half perfectly, he makes the other half awkwardly. She leans toward him "
               "with a teasing, confident smile; he looks stiff and embarrassed. Soft camera-flash light. Sweet and "
               "funny.",
               kind="cg", attach="めあの立ち絵（mea_smile）",
               note="ev_mea_cheki（じゃんけんで負けたあとのチェキ）。ファイル名：Backgrounds/cg_mea_cheki.png"),
        screen("cg_mea_suzu", "しゃるとすず（めあ・序盤）",
               "A sunny station-front plaza on a summer afternoon, trees and a small fountain behind. In front of "
               "us, the young woman from the first attached image, in her casual clothes, crouches down and happily "
               "ruffles the face of the scruffy gray miniature schnauzer from the second attached image, which sits "
               "with a deadpan, old-man expression. Behind them, the young man from the third attached image films "
               "them with a smartphone on a selfie stick, looking flustered. We are watching them. Bright, funny and"
               " gentle.",
               kind="cg", attach="めあの私服（mea_casual_smile）＋ すず（suzu_normal）＋ しゃる（shal_smile）",
               note="ev_mea_dog（「かわいい〜！」。ご主人様は犬好きだと知る）。ファイル名：Backgrounds/cg_mea_suzu.png"),
        screen("cg_mea_festival", "夏祭り、金魚すくい（めあ）",
               "A summer festival at night: food stalls under red and white paper lanterns, a crowd blurred in the "
               "background. We are crouching at a goldfish-scooping stall. Across the shallow blue tub, the young "
               "woman from the attached image, in her casual clothes (not a yukata), proudly holds up a small clear "
               "plastic bag with three red goldfish toward us, beaming. Our own hand holds a torn paper scoop at the"
               " bottom of the picture. Lantern light reflects in the water. Warm, happy and a little teasing.",
               kind="cg", attach="めあの私服（mea_casual_smile）",
               note="ev_festival_mea。「見て、三匹。お兄さんは？」「……ゼロ。」。ファイル名：Backgrounds/cg_mea_festival.png"),
        screen("cg_mea_beach", "海、はじめての海（めあ）",
               "A bright summer beach with clear turquoise water and white sand. The young woman from the attached "
               "image, in the same swimsuit and sheer long-sleeved cover-up, stands at the water's edge a few steps "
               "in front of us with one foot in a small wave, the first time she has ever been in the sea, and looks"
               " back at us over her shoulder with a sweet, teasing smile, cheeks pink. A half-built sandcastle on "
               "the sand nearby. No bruises or marks anywhere. Bright and happy.",
               kind="cg", attach="めあの水着の立ち絵（mea_swim_smile）",
               note="ev_date_mea_beach（海のデート）。上着は脱がない。アザは描かない。ファイル名：Backgrounds/cg_mea_beach.png"),
        screen("cg_mea_discharge", "お母さんの退院（めあ）",
               "In front of the entrance of a hospital on a bright summer morning, green trees and a clear sky. The "
               "young woman from the attached image, in her casual clothes, has just tied a small pink ribbon onto the "
               "small heart charm on the hero's wrist device; she still holds his wrist with both hands and smiles up "
               "at him, happy and a little teary. A step behind her, her mother, a gentle, slender woman in her late "
               "forties with long dark-brown hair tied low, in a pale cardigan and holding a small bouquet, smiles "
               "warmly at them. Soft, bright and full of relief.",
               kind="cg", attach="めあの私服（mea_casual_smile）",
               note="ev_mea_discharge（好感度70）。お母さんの立ち絵は無いので、文で描く。ファイル名：Backgrounds/cg_mea_discharge.png"),
        screen("cg_inoue_festival", "夏祭り、端っこを歩く（井上）",
               "A summer festival at night, seen from its quiet edge: the bright, crowded street of stalls and red and "
               "white paper lanterns glows on one side, while the young woman from the attached image walks along the "
               "dim edge by an old stone wall, away from the crowd. The lantern lights reflect in her glasses. She "
               "glances sideways at the hero walking next to her with a cool, slightly amused look, as if she is "
               "reading his habits. A calm, quiet moment between them.",
               kind="cg", attach="井上の立ち絵（inoue_normal）",
               note="ev_festival_inoue。「人混み、苦手そうなのに」「だから、端っこ歩くの」。ファイル名：Backgrounds/cg_inoue_festival.png"),
        screen("cg_inoue_beach", "海、平日の昼なら空いてる（井上）",
               "A crowded summer beach at midday under a bright blue sky, clear turquoise water and white sand, "
               "colorful beach umbrellas and people all around. We are standing in the shade of a big beach "
               "umbrella, looking down. On the beach towel at our feet, the young woman from the attached image, in "
               "the same swimsuit, lies face down, propped up a little on her elbows, her open white beach shirt "
               "laid beside her. Glasses on, cheeks faintly red, she holds the small tube of sunscreen up toward us "
               "without quite looking at us, trying to look cool and rational. Bright summer light and the "
               "umbrella's cool shade. No text on the tube.",
               kind="cg", attach="井上の水着の立ち絵（inoue_swim_normal）",
               note="ev_date_inoue_beach。「日焼け止め、塗り直すから。背中、届かない」「変な意味じゃない。合理的な判断」。2026-12-19 本人：昼にした。うしろを向く形はうまくいかなかったので、寝転がる形にした。ファイル名：Backgrounds/cg_inoue_beach.png"),
        screen("cg_inoue_towel", "タオルを借りる（井上）",
               "The small entrance hall (genkan) of an apartment on a rainy summer evening. We are standing in the "
               "open doorway, soaked, the rain behind us. Just inside, the young woman from the attached image, also"
               " soaked, her hair dripping, holds out a fluffy white towel to us with both hands. Her black-rimmed "
               "glasses are completely fogged up white, so her eyes cannot be seen, and her cheeks are red. Warm "
               "hallway light behind her: an awkward, close moment.",
               kind="cg", attach="井上の「照れ（inoue_blush）」",
               note="ev_date_inoue_47（デートの小さいイベント）。「メガネ、曇ってる」「……上がってく？」。ファイル名：Backgrounds/cg_inoue_towel.png"),
        screen("cg_inoue_aan", "あーん（井上）",
               "A grassy riverbank on a sunny summer afternoon, the river sparkling and a bridge far off. We are "
               "sitting on the grass right next to the young woman from the attached image, who has turned to us "
               "with a plastic container of homemade pudding on her lap. She holds out a spoonful of pudding toward "
               "our mouth, close to us, staring at the spoon with a serious, focused face, glasses on, cheeks "
               "slightly red. Soft, cute and awkward.",
               kind="cg", attach="井上の「照れ（inoue_blush）」",
               note="ev_date_inoue_35（デートの小さいイベント）。「口、開けて」「……今の、なし」。ファイル名：Backgrounds/cg_inoue_aan.png"),
        screen("cg_nana_maid", "一日だけのメイド（なーちゃん）",
               "Inside a cute pastel maid café with cream walls, pink accents and warm lights. We are the customer "
               "sitting at the table. Across the table, the young woman from the first attached image, in her maid "
               "outfit, makes a heart shape with both hands toward us over a plate of omelette rice with a ketchup "
               "heart in front of us, face bright red but giving it everything, eyes squeezed shut. Behind her, the "
               "experienced maid from the second attached image claps and cheers her on with a wink. Bright, sweet "
               "and comical.",
               kind="cg", attach="なーちゃんのメイド服（nana_maid_smile）＋ めあ（mea_smile）",
               note="ev_nana_maid_work。萌え萌えきゅん。ファイル名：Backgrounds/cg_nana_maid.png"),
        screen("cg_nana_festival", "夏祭り、光る腕輪（なーちゃん）",
               "A summer festival at night: rows of food stalls under red and white paper lanterns, a crowd blurred "
               "in the background. The young woman from the attached image stands right in front of us, with a bag "
               "of cotton candy and a water-balloon yo-yo hanging from her wrist, and proudly holds her arm up "
               "toward us to show off a cheap glowing bracelet (thin rings of light in pink, green and blue), "
               "grinning with her small fang. Right behind her, a stall sells dozens of the very same glowing "
               "bracelets. Lantern light and glow colors, lively and cute.",
               kind="cg", attach="なーちゃんの立ち絵（nana_smile）",
               note="ev_festival_nana。「世界に三個しかないやつ」。ファイル名：Backgrounds/cg_nana_festival.png"),
        screen("cg_nana_beach", "海、波打ちぎわ（なーちゃん）",
               "A summer beach in the late afternoon, the light turning golden over the sea. We stand on the wet "
               "sand. A step in front of us, the young woman from the attached image, in the same swimsuit, stands "
               "ankle-deep as a small wave washes over her feet; she has turned back to us, laughing at how cold it "
               "is, holding her hair back with one hand and reaching her other hand out toward us. The thin hospital"
               " wristband on her left wrist catches the light. Sparkling, happy, and a little fragile.",
               kind="cg", attach="なーちゃんの水着の立ち絵（nana_swim_smile）",
               note="ev_date_nana_beach・ev_date_nana_beach2（入院の前と後の2本で同じ絵を使う）。「冷たっ」。ファイル名：Backgrounds/cg_nana_beach.png"),
        screen("cg_nana_courtyard", "夜の中庭（なーちゃん）",
               "A hospital courtyard at night: trimmed hedges, a path lit by a few low lamps, the hospital windows "
               "mostly dark, a clear sky full of stars. We are crouching behind a hedge, very close to the young "
               "woman from the attached image, in her hospital pajamas and cardigan; her face is right in front of "
               "us. She holds a finger to her lips and looks at us with a mischievous, blushing smile. Behind her, a"
               " nurse's flashlight beam sweeps along the path. Cool blue night light and warm lamp glow, tense and "
               "sweet.",
               kind="cg", attach="なーちゃんの入院着（nana_hospital_smile）",
               note="ev_date_nana_31（デートの小さいイベント）。「{player}くんの心臓の音、聞こえる」。ファイル名：Backgrounds/cg_nana_courtyard.png"),
        screen("cg_rui_goods", "グッズ売り場の男の子（るい・序盤）",
               "The merchandise table in the lobby of a small underground live house before a show: pin badges, "
               "towels and posters showing only abstract shapes and stars, a line of fans, warm lobby lights. The "
               "young man from the first attached image, in his black cap and with his black face mask pulled up over "
               "his nose and mouth, shrinks back as the big fan from the second attached image points his glow stick "
               "at him accusingly. The hero steps in between them from the side, one arm out to shield him, seen from "
               "a three-quarter back angle. Under the cap brim, light-blue eyes look up at the hero in surprise.",
               kind="cg", attach="るいの立ち絵（rui_surprised）＋ 厄介オタ（otaku_angry）",
               note="ev_run_goods（助ける）。帽子とマスクで、まだ誰かわからない。ファイル名：Backgrounds/cg_rui_goods.png"),
        screen("cg_rui_festival", "夏祭り、キツネのお面（るい）",
               "A summer festival at night: food stalls under red and white paper lanterns, a crowd blurred in the "
               "background, the first fireworks just blooming in the sky. The young man from the attached image "
               "stands right in front of us, without his cap tonight, a plain white festival fox mask pushed up on "
               "the side of his head and his black face mask pulled down to his chin. He holds out a plastic tray of"
               " yakisoba toward us to share, split so that we get the bigger half, and smiles softly at us. Lantern"
               " light on his face, gentle and warm.",
               kind="cg", attach="るいの立ち絵（rui_smile）",
               note="ev_festival_run。「焼きそば、半分こしよっか」。ファイル名：Backgrounds/cg_rui_festival.png"),
        screen("cg_run_beach", "海、今日だけ、るんで（るん）",
               "A bright summer beach with clear turquoise water and white sand. A few steps in front of us, the "
               "idol from the attached image, in the same swimsuit with long mint-green twin tails, stands at the "
               "water's edge facing us, hands clasped behind her back, with a shy, happy, slightly nervous smile, as"
               " if asking us \"is this okay?\" Sparkling water, a clear blue sky, bright and a little bashful.",
               kind="cg", attach="るんの水着の立ち絵（run_swim_smile）",
               note="ev_date_run_beach（るいで来て、着替えたらるん）。ファイル名：Backgrounds/cg_run_beach.png"),
        screen("cg_rui_outside", "高架下で、ほんとの名前（るい）",
               "Dusk under an elevated railway in the electric-town district: concrete pillars, the underside of the"
               " tracks, a train with lit windows passing overhead, an orange sky at the end of the street and neon "
               "just starting to glow. The young man from the attached image stands facing us, close. He has just "
               "taken off his black cap and holds it against his chest, his black face mask pulled down to his chin,"
               " eyes wet with tears but smiling softly at us; his short black hair moves in the wind of the passing"
               " train. Quiet and honest, a turning point.",
               kind="cg", attach="るいの立ち絵（rui_sad）",
               note="ev_run_outside（正解のあと）。「ばかだな。泣かせないでよ」。ファイル名：Backgrounds/cg_rui_outside.png"),
        screen("cg_rui_cap", "おそろいの帽子（るい）",
               "A busy pedestrian street of an Akihabara-like electric town on a sunny afternoon, shop signs with only "
               "abstract shapes. The young man from the attached image and the hero wear exactly the same brand-new "
               "black baseball caps. He has just put the cap on the hero's head himself and is fixing the brim, "
               "smiling happily, while two girls passing by in the background point at them and whisper with smiles. "
               "The hero looks embarrassed, his eyes hidden by his bangs and the brim. Bright and playful.",
               kind="cg", attach="るいの立ち絵（rui_smile）",
               note="ev_date_run_38（デートの小さいイベント）。「2人とも同じなら、2人とも目立たない」。ファイル名：Backgrounds/cg_rui_cap.png"),
    ]),
    # 2026-12-19 本人「もうちょっとリアルなアニメーションに」で作り直した。動画は Hailuo の「最初と最後のフレーム」で作る。
    # どのカットも「始まり」の絵を先に作り、「終わり」はその絵を貼って少しだけ変える（2枚の差を小さくすると、間の動きが自然になる）
    # 2026-12-19 本人：男友だちと大会のCGは、前に出したおすすめのまま。宇宙人はCGなしで映像だけ（cg_alien は映像の最後の絵）
    ("イベントCG：男友だちと大会（2026-12-19。準々決勝は上の cg_prince_entrance を使う）", [
        screen("cg_aki_match", "あきと、一回だけ本気で（あき）",
               "A sunny station-front plaza on a summer afternoon, trees and a small fountain behind, a few people "
               "watching from a distance. The hero's best friend from the attached image faces us a few steps away, "
               "in the middle of throwing his first hand of rock-paper-scissors at us with full seriousness; his "
               "face is tense and determined for once. At the bottom of the picture, our own fist comes forward to "
               "meet his. His notebook full of sticky notes lies closed on a bench behind him. A frozen, decisive "
               "moment, warm and a little nostalgic.",
               kind="cg", attach="あきの立ち絵（aki_serious）",
               note="ev_aki_match。「ノートは置いてきた。今日は読まない」。ファイル名：Backgrounds/cg_aki_match.png"),
        screen("cg_shal_stream", "はじめての料理配信（しゃる）",
               "The inside of a tiny, cozy old neighborhood coffee shop in present-day Japan, in the afternoon, soft"
               " sunlight through the window. We sit at the short wooden counter. Across it, the young man from the "
               "attached image, in his apron, stands at the small kitchen with a smartphone on a little tripod "
               "pointed at him and a plate of freshly made spaghetti napolitan in front of him. He has just read a "
               "comment on the phone screen and smiles at us with wet eyes. On the counter in front of us lies an "
               "old, worn recipe notebook open to a blank page. The phone screen shows only blurred light, no "
               "letters. Warm, quiet and moving.",
               kind="cg", attach="しゃるの立ち絵（shal_smile）",
               note="ev_shal_cook4。「常連さんだ。母の」「白紙のページに、なんて書くんだ」。ファイル名：Backgrounds/cg_shal_stream.png"),
        screen("cg_fly_dawn", "峠の夜明けにお守り（フライ）",
               "The top of a mountain pass at dawn, the eastern sky turning white and gold, the last stars fading, "
               "the city far below still asleep in blue haze. The young man from the attached image leans against "
               "the side of his car at the edge of the road and holds out a small cloth charm (omamori) toward us "
               "without quite looking at us, a slightly embarrassed half smile. Our own hand reaches in from the "
               "bottom of the picture to take it. Fresh, quiet morning air.",
               kind="cg", attach="フライの立ち絵（fly_smile）",
               note="ev_fly_dawn。「夜明けまで付き合ったやつにやることにしてる」「お前が一人目だ」。お守りに字は入れない。ファイル名：Backgrounds/cg_fly_dawn.png"),
        screen("cg_kazumi_semi", "準決勝、数見と向き合う",
               "A huge tournament arena for the semifinal, bright spotlights on a square stage, the crowd a blur of "
               "light around it. We stand on the stage. Across from us, the young researcher from the attached "
               "image, in his white lab coat, holds his tablet up toward us; its screen glows with only abstract bar"
               " charts and dots, no letters or numbers. He looks calm and certain, as if he has already calculated "
               "the result. Cool, tense, analytical.",
               kind="cg", attach="数見の立ち絵（kazumi_normal）",
               note="ev_tournament_semi。「手を読むんじゃない。数えるんだ」。タブレットに字や数字は入れない。ファイル名：Backgrounds/cg_kazumi_semi.png"),
        screen("cg_champion_finals", "決勝、王者と向き合う（客席に仲間）",
               "A huge, packed tournament arena for the final under blinding spotlights. On the square stage, the "
               "champion from the first attached image stands facing the hero, calm and heavy, one fist lowered at "
               "his side. In the front row of the stands behind the hero, the dazzling prince from the second attached "
               "image and the hero's best friend from the third attached image cheer wildly, waving pink paper fans "
               "(uchiwa) that show only hearts, no letters; around them, local fans hold a long hand-painted banner "
               "with only simple shapes. The hero stands in the foreground, seen from behind. Electric, the biggest "
               "moment of the summer.",
               kind="cg", attach="王者（champion_calm）＋ ジャン王子（prince_smile）＋ あき（aki_grin）",
               note="ev_finals（井上のルートでないとき）。「ジャンブレは運じゃない」。うちわと横断幕に字は入れない。ファイル名：Backgrounds/cg_champion_finals.png"),
    ]),
    ("動画：決勝の井上の登場（4カット・約16秒。どのカットも「始まり」と「終わり」の2枚を作って、Hailuo で間を動かす）", [
        screen("mv_inoue_k1a", "①-始まり 一枚絵：満員のアリーナ（引き・照明は客席）",
               "A huge indoor tournament arena a moment before the final match, seen from high in the stands behind the "
               "crowd. Every seat is full; thousands of people hold up glow sticks and pink paper fans (uchiwa) that show "
               "only hearts and abstract shapes. A long, straight runway leads from a dark entrance tunnel at the far end "
               "to a square stage in the center. The stage is empty and still dark; colored spotlights sweep over the "
               "crowd. Light stage haze in the air. Electric, expectant atmosphere.",
               kind="cg",
               note="1カット目の「始まり」。人物はいない。ファイル名：Art/Source/movie/inoue_finals/k1a.png"),
        screen("mv_inoue_k1b", "①-終わり 一枚絵：照明が通路の入り口に集まる",
               "Keep everything the same as the attached picture: the same arena, the same camera position and framing, "
               "the same crowd. Only changes: all the spotlights have swung to the far end of the runway and meet on the "
               "dark entrance tunnel, making a bright white circle of light there; the rest of the arena is a little "
               "darker, and the glow sticks in the crowd shine brighter. The camera has moved only a little closer.",
               kind="cg", attach="①-始まりの絵（k1a）",
               note="1カット目の「終わり」。始まりとの差は照明だけ。ファイル名：Art/Source/movie/inoue_finals/k1b.png"),
        screen("mv_inoue_k2a", "②-始まり 一枚絵：通路の奥の人影（逆光・遠い）",
               "Inside the long entrance tunnel of a huge arena, seen from the stage end, at eye level, looking straight "
               "down the tunnel. Blinding white backlight floods in from the far end and light haze drifts in the beam; "
               "the tunnel walls and floor run straight back to the light. Far away, small in the middle of the "
               "picture, stands the young woman from the attached image as an almost black silhouette: her chin-length "
               "bob and slim shape are recognizable, one hand hanging at her side holding a pair of glasses. Her face "
               "cannot be seen. Dramatic and mysterious.",
               kind="cg", attach="井上の「メガネなし（inoue_noglasses）」",
               note="2カット目の「始まり」。顔は見せない。ファイル名：Art/Source/movie/inoue_finals/k2a.png"),
        screen("mv_inoue_k2b", "②-終わり 一枚絵：人影が近づく（逆光・腰から上）",
               "Keep everything the same as the attached picture: the same tunnel, the same camera position, the same "
               "backlight and haze. Only change: the young woman has walked toward the camera and is now much closer, "
               "framed from the waist up in the middle of the picture, still an almost black silhouette against the "
               "light, with only a thin rim of light along her hair and shoulders. The glasses are still in her hanging "
               "hand. Her face still cannot be seen.",
               kind="cg", attach="②-始まりの絵（k2a）",
               note="2カット目の「終わり」。歩く動きは Hailuo に任せる。ファイル名：Art/Source/movie/inoue_finals/k2b.png"),
        screen("mv_inoue_k3a", "③-始まり 一枚絵：メガネに手をかける（寄り）",
               "A close-up, at her eye level, of the young woman from the attached image at the foot of the stage steps "
               "in a huge arena, framed from the chest up in the middle of the picture; spotlights behind her and the "
               "crowd a soft blur of pink light. She wears her black-rimmed glasses, eyes lowered, and has just put the "
               "fingers of her right hand on the frame of the glasses. Her mouth is closed. Calm and tense.",
               kind="cg", attach="井上の立ち絵（inoue_normal）",
               note="3カット目の「始まり」。ファイル名：Art/Source/movie/inoue_finals/k3a.png"),
        screen("mv_inoue_k3b", "③-終わり 一枚絵：メガネを外して顔を上げる（寄り）",
               "Keep everything the same as the attached first picture: same place, same framing, same lighting, same "
               "outfit and hair. Only change: she has taken off the black-rimmed glasses and lowered her right hand to "
               "her chest, holding them folded, and she has raised her eyes to look straight into the camera, calm and "
               "fierce. Her mouth is closed. A few strands of hair are lifted by the air from the stage fans.",
               kind="cg", attach="③-始まりの絵（k3a）＋ 井上の「メガネなし（inoue_noglasses）」",
               note="3カット目の「終わり」。ファイル名：Art/Source/movie/inoue_finals/k3b.png"),
        screen("mv_inoue_k4a", "④-始まり 一枚絵：最後の一段（cg_inoue_finals のほんの少し前）",
               "Keep everything the same as the attached picture: the same arena, the same camera position and framing, "
               "the same lights and crowd. Only change: she is one step lower on the stage stairs, so she is a little lower in "
               "the picture, her eyes lowered to the step, the folded glasses in her hand, in the middle of the last "
               "step up.",
               kind="cg", attach="④-終わりの絵（cg_inoue_finals）",
               note="4カット目の「始まり」。先に④-終わり（cg_inoue_finals）を作ってから、それを貼って作る。ファイル名：Art/Source/movie/inoue_finals/k4a.png"),
        screen("mv_inoue_k4b", "④-終わり 一枚絵：決勝の相手は井上（にらみ合い）",
               "上の「イベントCG」の cg_inoue_finals をそのまま使う（新しく作らない）。",
               kind="art",
               note="4カット目の「終わり」。動画の最後のコマがこの一枚絵と同じなので、そのまま会話の「黙っててごめん。」に戻れる"),
        screen("mv_inoue_v1", "① 動画：アリーナ、照明が通路へ（約4秒）",
               "[Push in] Very slow, smooth camera push forward over the crowd toward the stage. The colored spotlights "
               "sweep over the audience and then swing together to the dark entrance tunnel at the end of the runway. "
               "The crowd waves glow sticks and pink paper fans in rhythm, the haze drifts slowly in the light beams. "
               "Hand-drawn anime look, natural motion like a theatrical anime film at 24 frames per second. No people "
               "walk out, no text, no subtitles, no added characters, no morphing.",
               kind="art", attach="最初のフレーム：①-始まり（k1a）・最後のフレーム：①-終わり（k1b）",
               note="Hailuo の「最初と最後のフレーム」で作る（6秒で作って、いいところを4秒に切る）。音は付けない。ファイル名：Art/Source/movie/inoue_finals/v1.mp4"),
        screen("mv_inoue_v2", "② 動画：逆光の中を歩いてくる（約4秒）",
               "[Static shot] The camera stays still. The silhouette walks slowly and calmly toward the camera out of "
               "the blinding backlight, with natural, unhurried steps and a slight sway of the shoulders; the glasses "
               "swing a little in her hanging hand. Her bob hair moves softly with each step, the haze swirls around her "
               "legs, the light flickers once. Her face stays dark the whole time. Hand-drawn anime look, natural "
               "motion at 24 frames per second. No text, no subtitles, no talking, no added characters, no morphing.",
               kind="art", attach="最初のフレーム：②-始まり（k2a）・最後のフレーム：②-終わり（k2b）",
               note="足がおかしくなったら、最後のフレームを腰から上にしてあるので「her legs stay hidden in the haze」と足す。ファイル名：Art/Source/movie/inoue_finals/v2.mp4"),
        screen("mv_inoue_v3", "③ 動画：メガネを外して、顔を上げる（約4秒）",
               "[Static shot, slight push in] She takes one quiet breath, her shoulders rising a little. Then she slowly "
               "slides the black-rimmed glasses off with her right hand, folds them and lowers them to her chest, and "
               "lifts her eyes to look straight into the camera. She blinks once, naturally. Her hair sways gently in "
               "the air from the stage fans, the spotlights behind her shift slightly. Her mouth stays closed. Keep her "
               "face, hair and outfit exactly as in the frames. Subtle, realistic acting, hand-drawn anime look at 24 "
               "frames per second. No text, no subtitles, no added characters, no morphing.",
               kind="art", attach="最初のフレーム：③-始まり（k3a）・最後のフレーム：③-終わり（k3b）",
               note="いちばん大事なカット。指やメガネの形がくずれたら作り直す（何回か作っていちばんいいものを選ぶ）。ファイル名：Art/Source/movie/inoue_finals/v3.mp4"),
        screen("mv_inoue_v4", "④ 動画：最後の一段を上がって、にらみ合い（約4秒）",
               "[Static shot] She takes the last step up onto the stage with a calm, steady stride, her body weight "
               "shifting naturally, then stops and raises her eyes to stare straight into the camera, calm and fierce. "
               "Her hair and skirt settle after the movement, a spotlight flares across the lens, the crowd's lights "
               "twinkle in the blurred background, and light glints on the glasses in her hand. Mouth closed. "
               "Hand-drawn anime look, natural motion at 24 frames per second. No text, no subtitles, no talking, no "
               "added characters, no morphing.",
               kind="art", attach="最初のフレーム：④-始まり（k4a）・最後のフレーム：④-終わり（cg_inoue_finals）",
               note="最後は一枚絵と同じコマで止まる。ここから会話の「黙っててごめん。」に続く。"
                    "4本をつないだもの（音なし）：ファイル名 Art/Source/movie/inoue_finals/inoue_finals.mp4"),
    ]),
    ("動画：るんの引退ライブ（4カット・約16秒。暗いところから始まって、歌い出したら、るんの色（ミント）の照明が点いて明るくなる）", [
        screen("mv_rui_k1", "① 一枚絵：暗い客席、ペンライトを1本持って（引き）",
               "Keep the same place as the attached background picture, but make it feel small and cozy: a tiny "
               "underground live house for about fifty people, the stage close to the audience floor. All the stage "
               "lights are off and the room is dark, only one soft white spotlight falls on the empty microphone stand "
               "in the center of the stage, with dust floating in the beam. The hero from the second attached image "
               "stands alone in the center of the floor, only a few steps from the stage, seen from behind and "
               "slightly to the side, holding one unlit penlight (glow stick) in his hand. Nobody is on the stage yet. "
               "Quiet and expectant, not scary: the room should feel like a beloved little venue, not an abandoned "
               "warehouse.",
               kind="cg", attach="背景のライブハウス（live_house）＋ 主人公（player_normal）",
               note="1カット目の元の絵。主人公は真ん中の前のほう。ペンライトはまだ点いていない。ファイル名：Art/Source/movie/run_live/k1.png"),
        screen("mv_rui_k2a", "②-1 一枚絵：マイクを握って、息を吸う（寄り・始まり）",
               "A close-up from the front, slightly low, of the idol from the attached image on a small dark stage, "
               "under a single soft white spotlight from above, the background almost black with a little haze. Same "
               "long mint-green twin tails, star hair clips, idol stage costume, and the same tiny dot mole below the "
               "eye as in the picture. She grips the microphone on the stand with both hands, eyes closed, shoulders "
               "raised a little, as if taking a deep breath before singing. No idol smile, no wink: her mouth is "
               "closed. Nervous but determined.",
               kind="cg", attach="るんの立ち絵（run_normal）",
               note="2カット目の「始まりのコマ」。前に作ったものがよければ、そのまま使う。ファイル名：Art/Source/movie/run_live/k2a.png"),
        screen("mv_rui_k2b", "②-2 一枚絵：歌い出すと、照明が点く（寄り・終わり）",
               "Keep everything the same as the attached first picture: same framing, same face, hair and costume. "
               "Changes: her shoulders have relaxed, her eyes are half open and soft, and her lips are parted as she "
               "sings. Behind her, the stage lights have come on in soft pastel mint green and pink, glowing through "
               "the haze, with small sparkles of light. Warm and beautiful.",
               kind="cg", attach="②-1 の絵 ＋ るんの立ち絵（run_normal）",
               note="2カット目の「終わりのコマ」。ここで、るんの色（ミント）の照明が点く。ファイル名：Art/Source/movie/run_live/k2b.png"),
        screen("mv_rui_k3", "③ 一枚絵：観客ひとりのライブ（客席から）",
               "上の「イベントCG」の cg_run_private_live をそのまま使う（新しく作らない）。",
               kind="art",
               note="3カット目と4カット目の「始まりのコマ」。照明が点いて、主人公がペンライトを振っている絵"),
        screen("mv_rui_k4", "④ 一枚絵：歌い終わって、こっちにだけ笑う（主人公の目線・終わり）",
               "A small, cozy underground live house, seen from the audience floor only a few steps from the low "
               "stage. On the stage, the idol from the attached image, in her mint-green and white idol stage costume, "
               "has just finished the song: she has lowered the microphone, opened her eyes and looks straight at us "
               "with a small, shy, happy smile, slightly teary, bowing her head just a little. Soft pastel mint-green "
               "and pink stage lights glow through the haze behind her. At the bottom edge of the picture, our own hand "
               "holds a glowing mint-green penlight, lowered.",
               kind="cg", attach="るんの立ち絵（run_normal）",
               note="4カット目の「終わり」。主人公の目線にした（2026-12-19）。③からはカットか短いフェードでつなぐ。ファイル名：Art/Source/movie/run_live/k4.png"),
        screen("mv_rui_v1", "① 動画：暗い客席、ペンライトが点く（約4秒）",
               "Slow camera move forward over the hero's shoulder toward the lit microphone stand on the small stage. "
               "Dust floats in the spotlight beam. Near the end, the hero switches on his penlight, and it starts to "
               "glow soft mint green in the dark. Nobody walks onto the stage. Keep the anime art style of the picture. "
               "No text, no subtitles, no talking, no added characters. About 4 seconds.",
               kind="art", attach="始まりのコマ：①（k1）",
               note="音は付けない（歌と音はゲームで入れる）。ファイル名：Art/Source/movie/run_live/v1.mp4"),
        screen("mv_rui_v2", "② 動画：息を吸って、歌い出す（約4秒）",
               "She takes one slow, deep breath with her eyes closed, holding the microphone with both hands; then her "
               "shoulders relax, she opens her eyes halfway and begins to sing softly. As she starts singing, pastel "
               "mint-green and pink stage lights fade on behind her and glow through the haze. Only small mouth "
               "movements, the twin tails sway a little. Keep her face, hair, mole and costume exactly as in the "
               "pictures. Smooth, slow, cinematic motion. No text, no subtitles, no added characters. About 4 seconds.",
               kind="art", attach="始まりのコマ：②-1（k2a）・終わりのコマ：②-2（k2b）",
               note="いちばん大事なカット。照明が点いて、画面が一気にあたたかくなる。ファイル名：Art/Source/movie/run_live/v2.mp4"),
        screen("mv_rui_v3", "③ 動画：観客ひとりのライブ（約5秒）",
               "The idol sings on the small stage, swaying gently to the music, her twin tails and skirt moving, the "
               "pastel mint-green and pink lights slowly sweeping and sparkling in the haze. In the foreground the hero "
               "slowly waves his glowing mint-green penlight from side to side to the rhythm. Very slow camera push in "
               "toward the stage. Warm and lively, not lonely. No text, no subtitles, no added characters. About 5 "
               "seconds.",
               kind="art", attach="始まりのコマ：③（cg_run_private_live）",
               note="いちばん長く見せるカット。ファイル名：Art/Source/movie/run_live/v3.mp4"),
        screen("mv_rui_v4", "④ 動画：歌い終わって、笑う（約3秒）",
               "The song ends. She slowly lowers the microphone, opens her eyes, looks at the hero and gives him a "
               "small, shy, happy smile and a little bow. The stage lights soften but stay on. The hero lowers his "
               "penlight. The last frame must be exactly the same as the end picture. No text, no subtitles, no "
               "talking. About 3 seconds.",
               kind="art", attach="始まりのコマ：③（cg_run_private_live）・終わりのコマ：④（k4）",
               note="ここから会話の「……どうだった？」に戻る。4本をつないだもの（音なし）：ファイル名 Art/Source/movie/run_live/run_live.mp4"),
    ]),
    ("動画：河川敷でりぼんを見つける（4カット・約14秒）", [
        screen("mv_ribbon_k1", "① 一枚絵：土手の階段を駆け上がる足（寄り）",
               "Night, a concrete staircase going up a grassy river embankment in a Japanese city, lit by one street "
               "lamp. A low-angle close shot of the hero's lower legs only: black pants and white sneakers, one foot "
               "landing hard on a step in the middle of running up, the grass at the side bent by the wind. Nothing "
               "above his knees is visible. Blue night light and warm lamp light, urgent and breathless.",
               kind="cg",
               note="1カット目の元の絵。顔も体も見せない（足だけ）ので、くずれにくい。ファイル名：Art/Source/movie/ribbon_found/k1.png"),
        screen("mv_ribbon_k2", "② 一枚絵：土手の上から、座っている姿を見つける（肩ごし）",
               "Keep the same place and the same night sky as the attached background picture: the same river, bridge "
               "and city lights. The camera is high, at the very top of the river embankment, looking down the long, "
               "steep grassy slope toward the river, so the slope clearly goes down and away from us. In the near "
               "foreground on one side of the picture are the back of the hero's head (jet-black hair) and his "
               "shoulder. Far down the slope, near the bottom by the riverside path and under a street lamp, the "
               "young woman from the second attached image sits alone on the slope with her back to us, facing the "
               "river: her knees are pulled up and point down the slope toward the water, and her arms hug her "
               "knees. She is small in the picture. Her snow-white hair and the small, muted violet ribbon bow in it catch the lamp light. Lonely and quiet.",
               kind="cg", attach="背景の夜の河川敷（riverbank_night）＋ りぼんの立ち絵（ribbon_surprised）",
               note="2カット目の元の絵。りぼんは小さく、後ろ姿。ファイル名：Art/Source/movie/ribbon_found/k2.png"),
        screen("mv_ribbon_k3", "③ 一枚絵：草の上の、湿布をした手首（大写し）",
               "A close-up at night of the right hand of the young woman from the attached image resting on the grass "
               "beside her as she sits on a river embankment. A white medical compress patch is taped on her wrist. "
               "The long sleeve of her pastel sky-blue hoodie is pushed back a little from the wrist. Only her hand, wrist and the grass are in the picture: "
               "no legs, no knees, no face. The river and the city lights are a soft blur behind.",
               kind="cg", attach="りぼんの立ち絵（ribbon_surprised）",
               note="3カット目の元の絵。足はくずれやすいので写さない。ファイル名：Art/Source/movie/ribbon_found/k3.png"),
        screen("mv_ribbon_k4a", "④-1 一枚絵：川を見ている（後ろ斜め・始まり）",
               "Night on a grassy river embankment, the river and the city lights across it glowing in the background, "
               "one street lamp above. A close shot from behind and slightly to the side of the young woman from the "
               "attached image, framed from the chest up (a bust shot): the bottom edge of the picture cuts across "
               "her upper back and shoulders. She sits on the slope facing the river, her legs stretched out down the "
               "slope far below the frame; she is not hugging her knees, and no legs, knees, thighs or skirt appear "
               "anywhere in the picture. Her hands are not in the picture either. She looks down at the water. The "
               "camera is a little higher up the slope behind her, looking slightly down. Her white headphones with "
               "cyan accents hang around her neck (exactly one pair). The small, muted violet ribbon bow is clearly "
               "visible in her snow-white hair, on the side of her head facing the camera, moving in the wind. No "
               "name tag on her hoodie. Her face is only seen a little from the side, sad and tired.",
               kind="cg", attach="りぼんの立ち絵（ribbon_surprised）＋ 背景の夜の河川敷（riverbank_night）",
               note="4カット目の「始まりのコマ」。ひざを抱えると足がくずれたので（2026-12-19）、胸から上だけにして足と手を画面に入れない。ファイル名：Art/Source/movie/ribbon_found/k4a.png"),
        screen("mv_ribbon_k4b", "④-2 一枚絵：足音に気づいて振り返る（終わり）",
               "Keep everything the same as the attached first picture: same place, same framing, same lighting, same "
               "outfit and hair, framed from the chest up with no legs, knees or hands in the picture. Only change: "
               "she has turned her head and shoulders to look back over her shoulder straight at the viewer, cyan "
               "eyes wide open in surprise, lips slightly parted. A few strands of hair are blown across her cheek. "
               "The small, muted violet ribbon bow stays clearly visible in her hair.",
               kind="cg", attach="④-1 の絵 ＋ りぼんの立ち絵（ribbon_surprised）",
               note="4カット目の「終わりのコマ」。④-1 と同じチャットで続けて頼む。ファイル名：Art/Source/movie/ribbon_found/k4b.png"),
        screen("mv_ribbon_v1", "① 動画：駆け上がる足（約3秒）",
               "Fast, handheld-feeling camera that follows low behind the running feet as they run up three or four "
               "concrete steps of the embankment. The grass at the side sways, the street lamp light flickers past. "
               "Only the legs and sneakers are visible the whole time. Keep the anime art style of the picture. No "
               "text, no subtitles, no added characters. About 3 seconds.",
               kind="art", attach="始まりのコマ：①（k1）",
               note="足音と荒い息は、ゲームで音を入れる。ファイル名：Art/Source/movie/ribbon_found/v1.mp4"),
        screen("mv_ribbon_v2", "② 動画：立ち止まって、見つける（約4秒）",
               "The hero has just stopped at the top of the embankment, his shoulders rising and falling as he "
               "catches his breath. Then the camera slowly pushes in past his shoulder toward the small sitting figure "
               "far down by the river. The grass moves in the night wind, the city lights twinkle and reflect on the "
               "water. She does not move. No text, no subtitles, no talking, no added characters. About 4 seconds.",
               kind="art", attach="始まりのコマ：②（k2）",
               note="ファイル名：Art/Source/movie/ribbon_found/v2.mp4"),
        screen("mv_ribbon_v3", "③ 動画：湿布の手首（約3秒）",
               "Her fingers tap a quick little rhythm on the grass, as if playing a rhythm game, then stop, and the hand "
               "slowly closes into a loose fist. The grass and the blurred city lights move slightly. Keep the hand "
               "and the compress patch exactly as in the picture, five fingers. No text, no subtitles, no added "
               "characters. About 3 seconds.",
               kind="art", attach="始まりのコマ：③（k3）",
               note="指がくずれやすいので、何回か作っていちばんいいものを選ぶ。ファイル名：Art/Source/movie/ribbon_found/v3.mp4"),
        screen("mv_ribbon_v4", "④ 動画：振り返る（約4秒）",
               "She sits still looking at the river for a moment, the wind moving her hair ribbon. Then, as if she "
               "hears footsteps behind her, she slowly turns her head and shoulders to look back over her shoulder "
               "straight at the camera, eyes widening in surprise. Her mouth stays almost closed: she does not speak. "
               "Keep her face, hair and outfit exactly as in the pictures. The last frame must be exactly the same as "
               "the end picture. No text, no subtitles, no added characters. About 4 seconds.",
               kind="art", attach="始まりのコマ：④-1（k4a）・終わりのコマ：④-2（k4b）",
               note="振り返った顔で止まり、会話の「なんで、ここ。」（dlg_ribbon_found の r2）に続く。"
                    "4本をつないだもの（音なし）：ファイル名 Art/Source/movie/ribbon_found/ribbon_found.mp4"),
    ]),
    ("動画：なーちゃんの病室の前（3カット・約14秒。倒れる場面は入れない）", [
        screen("mv_nana_k1", "① 一枚絵：病室の前の廊下（ドア）",
               "Keep the same hospital as the attached picture: the same bright, clean, modern style and colors. A quiet "
               "corridor outside a private room on a bright summer afternoon. A light-colored sliding door, closed, "
               "with a small blank white name plate beside it (no letters or numbers on it). Sunlight comes in from a "
               "big window at the end of the corridor and makes long stripes of light on the shiny floor. A handrail "
               "along the wall. No people. Calm, but too quiet.",
               kind="cg", attach="背景の病室（hospital_room）",
               note="1カット目の元の絵。病室の絵を貼ると、同じ病院らしくなる。名札は文字なし（文字はくずれるので）。ファイル名：Art/Source/movie/nana_hospital/k1.png"),
        screen("mv_nana_k2a", "②-1 一枚絵：ノックしかけた手が止まる（寄り・始まり）",
               "A close-up from the side of the hero's right hand raised to knock on the light-colored sliding door of "
               "a hospital room, knuckles stopped just before touching it. His bare forearm and the edge of his short dark navy "
               "sleeve are visible (no watch on this wrist). Soft afternoon light from the side. Only his hand and forearm are in the picture, no face.",
               kind="cg",
               note="2カット目の「始まりのコマ」。手だけ。ファイル名：Art/Source/movie/nana_hospital/k2a.png"),
        screen("mv_nana_k2b", "②-2 一枚絵：指がゆっくり下がる（寄り・終わり）",
               "Keep everything the same as the attached first picture: same door, same framing, same light, same "
               "arm and sleeve. Only change: his hand has dropped lower, near the bottom of the picture, the fingers loosened "
               "and slightly open, no longer about to knock.",
               kind="cg", attach="②-1 の絵",
               note="2カット目の「終わりのコマ」。②-1 と同じチャットで続けて頼む。ファイル名：Art/Source/movie/nana_hospital/k2b.png"),
        screen("mv_nana_k3", "③ 一枚絵：ドアの前から動けない（引き）",
               "Keep the same corridor as the attached picture. A wider shot from a little down the corridor: the hero "
               "stands still in front of the closed sliding door, seen from the side, head bowed, his eyes hidden by "
               "his bangs, one hand hanging at his side. He stands in the shadow between the stripes of sunlight. "
               "The corridor is empty and very quiet.",
               kind="cg", attach="①の絵（k1）",
               note="3カット目の元の絵。ファイル名：Art/Source/movie/nana_hospital/k3.png"),
        screen("mv_nana_v1", "① 動画：病室の前（約4秒）",
               "Slow, smooth camera move forward along the corridor toward the closed door and its blank name plate, "
               "tilting up slightly to the plate. Dust floats in the sunlight, the light on the floor shifts a little "
               "as a cloud passes outside. Nobody appears. Keep the anime art style of the picture. No text, no "
               "subtitles, no people, no added characters. About 4 seconds.",
               kind="art", attach="始まりのコマ：①（k1）",
               note="ファイル名：Art/Source/movie/nana_hospital/v1.mp4"),
        screen("mv_nana_v2", "② 動画：手が止まって、下がる（約5秒）",
               "The raised hand stays frozen just before the door for a moment, trembling very slightly. Then the "
               "fingers slowly loosen and the hand slowly lowers down and away from the door. Nothing else moves. "
               "Keep the hand, five fingers and the sleeve exactly as in the pictures. Slow and heavy. No text, no "
               "subtitles, no added characters. About 5 seconds.",
               kind="art", attach="始まりのコマ：②-1（k2a）・終わりのコマ：②-2（k2b）",
               note="いちばん大事なカット。医師の声（h7「半年。次の夏までは、難しいでしょう」）はこのカットにかぶせて、ゲームで出す。"
                    "指がくずれたら作り直す。ファイル名：Art/Source/movie/nana_hospital/v2.mp4"),
        screen("mv_nana_v3", "③ 動画：動けない（約5秒）",
               "Almost a still shot. The hero stands frozen in front of the door, head bowed. Only small movements: "
               "his hand at his side slowly closes into a fist, a cloud shadow slowly passes over the stripes of "
               "sunlight on the floor, a curtain at the far window moves slightly. The door stays closed. No text, no "
               "subtitles, no talking, no added characters. About 5 seconds.",
               kind="art", attach="始まりのコマ：③（k3）",
               note="ここで会話に戻り、（半年？）→ 医師が出てくる（dlg_nana_hospital の h8〜）。"
                    "3本をつないだもの（音なし）：ファイル名 Art/Source/movie/nana_hospital/nana_hospital.mp4"),
    ]),
    ("動画：屋敷の門の前のすず（めあ。3カット・約12秒。最後は cg_mea_rescue で止まる）", [
        screen("mv_mea_k1", "① 一枚絵：玄関でご主人様がすずに夢中（引き）",
               "Keep the same place as the attached background picture: the gate and front garden of a grand "
               "Western-style mansion on a hill at night, moonlight and warm light from the windows. By the open "
               "front door, the aristocratic young man from the second attached image kneels on the stone path "
               "hugging the scruffy gray miniature schnauzer from the third attached image in pure bliss, eyes "
               "closed, rubbing his cheek against its face; the dog looks deadpan. In the dark foreground, the hero "
               "from the fourth attached image crouches behind a trimmed hedge, seen from behind, about to slip away "
               "toward the side of the house. A little funny and tense.",
               kind="cg", attach="背景の屋敷の門（mansion）＋ ご主人様（master_smile）＋ すず（suzu_normal）＋ 主人公（player_normal）",
               note="1カット目の元の絵。ファイル名：Art/Source/movie/mea_rescue/k1.png"),
        screen("mv_mea_k2", "② 一枚絵：塀を越える手（寄り）",
               "Night, a close shot from below of the hero's hands and forearms gripping the top of a tall stone wall "
               "covered with ivy, one sneaker pushing against the wall, as he pulls himself up. Only his arms, "
               "shoulders and the back of his head (jet-black hair) are visible; his face is not. Above the wall, out "
               "of focus, a lit second-floor window of a mansion glows warm. Moonlight, blue night tones. Urgent and "
               "breathless.",
               kind="cg", attach="主人公（player_normal）",
               note="2カット目の元の絵。顔は見せない。ファイル名：Art/Source/movie/mea_rescue/k2.png"),
        screen("mv_mea_k3", "③ 一枚絵：明かりのついた窓（始まり）",
               "Keep everything the same as the attached picture: same place, same framing, same lighting, same "
               "people far below by the door. Only changes: the second-floor window is still closed, with a pale "
               "curtain glowing warm and the soft shadow of a young woman with twin tails behind it; nobody leans "
               "out. The hero has just reached the window and lifts one hand to knock on the glass.",
               kind="cg", attach="④の絵（cg_mea_rescue）",
               note="3カット目の「始まりのコマ」。先に④（cg_mea_rescue）を作ってから、それを貼って作る。ファイル名：Art/Source/movie/mea_rescue/k3.png"),
        screen("mv_mea_k4", "④ 一枚絵：屋敷の窓から連れ出す（終わり）",
               "上の「イベントCG」の cg_mea_rescue をそのまま使う（新しく作らない）。",
               kind="art",
               note="3カット目の「終わりのコマ」。ここから会話の「お兄さん!?　なんで。」に戻る"),
        screen("mv_mea_v1", "① 動画：すずに夢中のご主人様（約4秒）",
               "The aristocratic man keeps hugging and petting the dog, rubbing his cheek against its face in bliss; "
               "the dog puffs out its cheeks once with a deadpan look. In the foreground, the hero quietly rises from "
               "behind the hedge and slips out of the picture to the side. Slow camera drift. Keep the anime art style "
               "of the picture. No text, no subtitles, no talking, no added characters. About 4 seconds.",
               kind="art", attach="始まりのコマ：①（k1）",
               note="音は付けない（すずの「ぶふっ」はゲームで入れる）。ファイル名：Art/Source/movie/mea_rescue/v1.mp4"),
        screen("mv_mea_v2", "② 動画：塀を越える（約3秒）",
               "Handheld-feeling camera from below as the hero pulls himself up over the stone wall, his sneaker "
               "scraping the ivy, a few leaves falling. The lit window above stays out of focus. His face is never "
               "shown. No text, no subtitles, no added characters. About 3 seconds.",
               kind="art", attach="始まりのコマ：②（k2）",
               note="手と足がくずれやすいので、何回か作っていちばんいいものを選ぶ。ファイル名：Art/Source/movie/mea_rescue/v2.mp4"),
        screen("mv_mea_v3", "③ 動画：窓が開いて、手をつかむ（約5秒）",
               "The hero knocks lightly on the glass. The curtain is pulled aside, the window opens, and the young "
               "woman in the maid outfit leans out, eyes wide and teary, and grabs his outstretched hand. Far below, "
               "the man by the door keeps hugging the dog and notices nothing. Keep her face, hair and outfit exactly "
               "as in the pictures. Smooth, cinematic motion. The last frame must be exactly the same as the end "
               "picture. No text, no subtitles, no talking. About 5 seconds.",
               kind="art", attach="始まりのコマ：③（k3）・終わりのコマ：④（cg_mea_rescue）",
               note="いちばん大事なカット。「始まりと終わりのコマ」が使えるAIで作る。"
                    "3本をつないだもの（音なし）：ファイル名 Art/Source/movie/mea_rescue/mea_rescue.mp4"),
    ]),
    # 2026-12-19 本人：宇宙人はCGなしで映像1本。紙芝居で作る。小山に勝った直後〜宇宙人が降りてくる（dlg_alien_invasion の最初）
    ("動画：光の中から降りてきたもの（宇宙人。4カット・約16秒。最後は cg_alien で止まる）", [
        screen("mv_alien_k1a", "①-始まり 一枚絵：勝負のあとの峠（引き・静か）",
               "The summit of a mountain pass at night, a clear sky full of stars, the city lights far below. The "
               "hero stands in the middle of the small clearing, seen from behind, catching his breath after a hard "
               "match, fists still clenched. A few steps in front of him, the young company president from the "
               "attached image sits collapsed on the grass, dazed, as if just waking up. Quiet and still: the fight "
               "is over.",
               kind="cg", attach="小山（koyama_sad）",
               note="1カット目の「始まり」。連れてきた人は出さない（だれを連れてくるかで変わるので）。ファイル名：Art/Source/movie/alien_invasion/k1a.png"),
        screen("mv_alien_k1b", "①-終わり 一枚絵：空が光りはじめる",
               "Keep everything the same as the attached picture: same place, same camera, same people and poses. "
               "Only change: high in the sky above the summit, the stars are fading behind a wide ring of strange, "
               "pale blue light that has appeared in the thin clouds, and the whole scene is lit faintly blue from "
               "above. The hero has raised his head to look up.",
               kind="cg", attach="①-始まりの絵（k1a）",
               note="1カット目の「終わり」。ファイル名：Art/Source/movie/alien_invasion/k1b.png"),
        screen("mv_alien_k2a", "②-始まり 一枚絵：光の柱が落ちてくる（見上げ）",
               "A low angle looking straight up from the summit of a mountain pass at night. A huge column of blue "
               "light pierces down through a ring in the clouds onto the summit, the grass at the bottom of the "
               "picture blown flat outward, dust and light particles swirling. Nothing is inside the light yet. Awe "
               "and dread.",
               kind="cg",
               note="2カット目の「始まり」。人物なし。ファイル名：Art/Source/movie/alien_invasion/k2a.png"),
        screen("mv_alien_k2b", "②-終わり 一枚絵：光の中に影",
               "Keep everything the same as the attached picture: same camera, same column of light, same clouds and "
               "grass. Only change: high inside the column of light, a dark silhouette has appeared, slowly coming "
               "down: the alien from the second attached image, its three arms joined into a ring above it, still "
               "small and hard to make out.",
               kind="cg", attach="②-始まりの絵（k2a）＋ 宇宙人の立ち絵（alien_normal）",
               note="2カット目の「終わり」。宇宙人はまだ小さい影。ファイル名：Art/Source/movie/alien_invasion/k2b.png"),
        screen("mv_alien_k3a", "③-始まり 一枚絵：ジャケッチのロボの顔のカバー（寄り）",
               "A close-up at night of the hero's clenched left fist and wrist, blue light falling on it from above. "
               "On his chunky square deep-teal smartwatch is a small homemade cover shaped like a cute robot face with "
               "three round eyes in a row (the middle one a tiny camera lens); the eyes are dark. Only his hand, "
               "wrist and forearm are in the picture, and the edge of his short dark navy sleeve.",
               kind="cg", attach="主人公（player_normal）",
               note="3カット目の「始まり」。エドガーの「ロボの顔のカバー」。ファイル名：Art/Source/movie/alien_invasion/k3a.png"),
        screen("mv_alien_k3b", "③-終わり 一枚絵：ロボの目が光る",
               "Keep everything the same as the attached picture: same framing, same hand, same light. Only change: "
               "the three round eyes of the little robot-face cover now shine with a soft, warm light, pushing back "
               "the cold blue light around the wrist.",
               kind="cg", attach="③-始まりの絵（k3a）",
               note="3カット目の「終わり」。ファイル名：Art/Source/movie/alien_invasion/k3b.png"),
        screen("mv_alien_k4a", "④-始まり 一枚絵：降りてくる途中（cg_alien の少し前）",
               "Keep everything the same as the attached picture: same place, same camera, same people and light. "
               "Only change: the alien is still higher up inside the column of light, a little smaller in the picture, "
               "coming down.",
               kind="cg", attach="④-終わりの絵（cg_alien）",
               note="4カット目の「始まり」。先に④-終わり（cg_alien）を作ってから、それを貼って作る。ファイル名：Art/Source/movie/alien_invasion/k4a.png"),
        screen("mv_alien_k4b", "④-終わり 一枚絵：光の中から降りてきたもの",
               "上の cg_alien をそのまま使う（新しく作らない）。",
               kind="art",
               note="4カット目の「終わり」。ここから会話の「なんだ、あれ。腕が3本、輪になってる。」に戻る"),
    ]),
    ("ストア用（あとで）", [
        screen("store_wide", "横長のバナー",
               "Wide store banner, about twice as wide as it is tall: bright summer key art with the characters from the "
               "attached images gathered around the logo \"" + TITLE + "\", a summer sky and a big Japanese city behind "
               "them. Energetic and readable even at a small size.",
               kind="art", attach="ヒロイン全員の立ち絵 ＋ ロゴ",
               note="正式なサイズは、出すときに Steam の最新の指定に合わせる。"),
        screen("store_tall", "縦長のポスター",
               "Vertical poster, 2:3: the characters from the attached images stacked in a dynamic composition with the "
               "logo \"" + TITLE + "\" at the top, a summer sunset sky behind them.",
               kind="art", attach="ヒロイン全員の立ち絵 ＋ ロゴ"),
        screen("store_bg", "文字なしの横長背景",
               "Wide panoramic background with no text and no characters: a busy district of a big Japanese city on a "
               "summer evening, elevated train tracks, a station plaza with a small stage, and the neon glow of an "
               "Akihabara-like electric town.",
               kind="cg"),
    ]),
]

SCREEN_TIPS = [
    "日常画面の背景は主人公の部屋。先に背景の「主人公の部屋」を作っておくと、それも貼れて安定する",
    "まず「日常・朝」を作り、気に入った1枚を「UIの見本」として保存する。以降は毎回それを貼ってから送る",
    "キャラが出る画面は、UIの見本とその子の立ち絵の2枚を貼る（2枚目がキャラ）",
    "文字が崩れるのは気にしない。色・質感・光・配置の雰囲気だけを見る",
    "一度に変えたいことが多いときは、2〜3個ずつに分けて頼む",
]


# =====================================================================
# 曲（BGM）のプロンプト。Gemini（音楽生成）と Suno のどちらでも使える
# =====================================================================

# 全曲に共通の音の方向性（うまくいった「日常・朝」の指定がもと）
MUSIC_BASE = ("2000s handheld video game soundtrack, small sampled-instrument ensemble, few instruments, clean and "
              "slightly lo-fi, catchy simple melody, loopable background music, instrumental, no vocals")

MUSIC_TIPS = [
    "どのプロンプトも1行目が曲名（Title: …）。できた曲をダウンロードしたとき、どの曲か分かるように、曲名を付けたまま保存する",
    "Gemini：下の「コピー」でプロンプト全体（曲名ごと）を貼って送る。気に入るまで何回か作り直してOK",
    "Suno：Custom モードで Instrumental をオンにし、1行目の曲名を Title に、2行目を Style of Music に貼る",
    "作品名・ゲーム機・作曲者の名前は入れない（弾かれたり、似すぎて問題になるため）",
    "できた曲はここ（Claude）に送れば、始まりと終わりを切ってループ用に加工し、ゲームに入れる",
    "勝利・レベルアップなどの数秒のジングルや効果音は、AI より Claude が作る方が合わせやすい（下の「ジングル」）",
]


# 迫力が要る曲（決勝・宇宙人など）の共通部分。小さな編成・ローファイをやめ、音を厚くする
MUSIC_BASE_EPIC = ("2000s video game soundtrack, polished and powerful full-band and orchestral sound, catchy main riff, "
                   "loopable background music, instrumental, no vocals")


def music(key, title, scene, prompt, bpm=None, loop=True, note=None, epic=False, alts=()):
    """alts：うまくいかないときに試す別の方向の案。(見出し, 曲名, プロンプト, BPM) のならび"""
    return dict(key=key, title=title, scene=scene, prompt=prompt, bpm=bpm, loop=loop, note=note, epic=epic, alts=alts)


def music_alt_prompt(mu, alt):
    _label, title, prompt, bpm = alt
    return music_prompt(dict(mu, title=title, prompt=prompt, bpm=bpm, alts=()))


def music_prompt(mu):
    tail = []
    if mu["bpm"]:
        tail.append(str(mu["bpm"]) + " BPM")
    base = MUSIC_BASE_EPIC if mu.get("epic") else MUSIC_BASE
    tail.append(base if mu["loop"] else base.replace("loopable background music, ", "short piece, "))
    return "Title: " + mu["title"] + "\n" + mu["prompt"] + ", " + ", ".join(tail)


MUSIC_GROUPS = [
    ("画面の曲", [
        music("title", "Hoshimi Summer Jamble", "スタート画面（タイトル）",
              "Energetic and nostalgic title theme for a summer-vacation dating sim with rock-paper-scissors battles, "
              "bright brass hook and synth lead, driving pop drums, sparkling bells, feels like the first day of summer "
              "vacation, a little heroic and a little goofy, major key", bpm=140,
              note="ゲームの顔になる曲。いちばん耳に残る1曲を選ぶ"),
        music("menu", "Pause and Plan", "メニュー画面",
              "Calm, cozy menu theme, soft electric piano and vibraphone, gentle bass, light brushed drums or no drums, "
              "relaxed and unobtrusive, easy to listen to for a long time, major key", bpm=96,
              note="長く聞いても疲れない、控えめな曲"),
        music("name_entry", "Who Are You?", "名前入力画面",
              "Short, light and curious theme for a name entry screen, plucky pizzicato strings and marimba, bouncy bass, "
              "playful and welcoming, like getting ready for a new adventure, major key", bpm=112,
              note="短いループで十分"),
    ]),
    ("日常", [
        music("daily_morning", "Summer Plans in Hoshimi", "日常・朝（部屋で今日の行き先を決める）",
              "Cheerful slice-of-life town theme, summer vacation morning, bright and nostalgic, catchy simple flute "
              "melody, vibraphone and electric piano offbeat chords, warm finger bass, light pop drums, gentle strings, "
              "major key", bpm=128,
              note="うまくいった曲のプロンプト。作り直すときもこれをもとにする"),
        music("daily_tournament", "Focus Before the Bell", "日常・本戦が始まってから（1回戦の日〜決勝の4日前）",
              "Serious and focused slice-of-life theme during a big tournament, the same summer town but the mood has "
              "changed, steady driving piano ostinato, determined string melody, low brass swells, muted electric guitar "
              "pulse, steady kick drum and tight snare, tense but hopeful, quiet resolve before the next match, minor key "
              "that lifts to major at the end of each phrase", bpm=120,
              note="本戦の日々。明るい日常の曲から、真剣で張りつめた空気に変える（ふざけた感じは入れない）。1回戦の日（46日目）から、決勝の3日前に夏の終わりの曲になるまで。"
                   "うまくいかないときは、下の A〜C の別の方向も試す。Suno なら、日常・朝の曲（Seven O'Clock Sun）を「Cover」して、"
                   "スタイルに A のプロンプトを入れると、同じメロディのまま真剣な版にできることがある",
              alts=(
                  ("A：朝の曲の真剣な版（熱い）", "Same Town, New Fire",
                   "Serious, driven version of a cheerful summer-town morning theme, sports-anime training-day feeling, "
                   "steady eighth-note electric guitar and piano, bold flute and brass melody, pumping bass, tight rock "
                   "drums, focused and determined, not sad, not dark, major key with strong minor chords", 132),
                  ("B：静かな覚悟（落ち着いた）", "Quiet Resolve",
                   "Calm but serious everyday theme, the hero quietly preparing for a big match, solo piano melody over a "
                   "steady pulsing synth pad, soft strings, light ticking percussion like a clock, a heartbeat-like bass, "
                   "focused and restrained, minor key, no big drums", 96),
                  ("C：試合の前の作戦会議（クール）", "Game Plan",
                   "Cool and tense strategy theme between tournament matches, tight funk-rock groove, clean electric "
                   "guitar riff, slap-style bass, crisp drums, short synth stabs, confident and focused like planning "
                   "the next move, minor key, stylish rather than dramatic", 116),
              )),
        music("daily_night", "After Today", "1日の終わり（夜のふりかえり）",
              "Quiet late-night room theme, warm lo-fi electric piano chords, soft music-box melody, mellow bass, gentle "
              "lo-fi drums, crickets-like calm, peaceful and a little wistful, major key", bpm=80),
        music("summer_end", "Three Days Left", "夏の終わり（残りわずかの日常）",
              "Bittersweet late-summer theme, the same cheerful town feeling but slower and more wistful, solo piano "
              "melody with soft strings and acoustic guitar, golden evening light, nostalgic, major key with a few minor "
              "chords", bpm=92),
    ]),
    ("会話・イベント", [
        music("date", "Hanging Out Today", "デート（汎用。ふつうのデート）",
              "Light and sweet dating theme, hanging out together on a summer day, soft electric piano and acoustic "
              "guitar, playful glockenspiel melody, bouncy bass, light shuffle drums, a little shy and happy, "
              "major key", bpm=108,
              note="ふつうのデートで毎回流れる曲。話の転換点のデートには使わない。何度聞いても飽きない控えめな曲に"),
        music("date_lively", "Oops, Wrong Switch", "デート（にぎやかな場所：デンキ街・ゲーセン・駅前など）",
              "Comical slapstick theme, bassoon and pizzicato strings, tuba bass, wood blocks and slide whistle "
              "accents, goofy and lively", bpm=132,
              note="ドタバタのプロンプトで作った Oops, Wrong Switch を、にぎやかな場所のデートに使う。河原など落ち着いた場所は Hanging Out Today（date）"),
        music("talk_sad", "Unspoken", "会話（しんみり・重い場面）",
              "Sad and tender theme for heavy emotional scenes, solo piano with soft strings, slow and quiet, minor "
              "key, gentle rather than dramatic", bpm=70),
        music("talk_comedy", "What Just Happened", "会話（ドタバタ・ギャグ）",
              "Comical slapstick theme, bassoon and pizzicato strings, tuba bass, wood blocks and slide whistle "
              "accents, goofy and lively", bpm=132,
              note="取り込み済みの曲は Last Save Before Sleep（もとは本戦の日常のプロンプトで作った曲）"),
        music("mystery", "Something in the Sky", "怪しい場面（ワフワフさん・UFO）",
              "Mysterious and slightly funny sci-fi theme, theremin-like synth, eerie music box, soft pulsing bass, "
              "quiet suspense with a playful twist, minor key", bpm=90),
        music("romance", "Just the Two of Us", "告白・恋人になった瞬間",
              "Romantic confession theme, warm piano and strings, soft acoustic guitar, gentle and heartfelt, summer "
              "evening, major key", bpm=76),
    ]),
    ("バトル（ジャンブレ）", [
        music("battle_normal", "Jamble Showdown", "バトル（野良試合）",
              "Fast and catchy battle theme for a rock-paper-scissors fighting game, synth brass melody, overdriven "
              "guitar riffs, driving synth bass, energetic drums, competitive but fun, minor key", bpm=168),
        music("battle_cup", "Station Cup Bracket", "バトル（駅前ジャンブレカップ）",
              "Upbeat tournament battle theme, heroic brass and synth lead, rock guitar, crowd-pumping drums, a step "
              "more serious than a street match", bpm=172),
        music("battle_finals", "Crown of the Summer", "バトル（RSPトーナメント本戦・決勝）",
              "Cool and heroic grand final battle theme on the biggest stage of the summer, a bold catchy guitar riff "
              "that opens the track, soaring lead electric guitar, punchy synth brass stabs, dramatic fast string runs, "
              "driving rock drums with double kick, thick synth bass, stylish and confident, minor key building to a "
              "triumphant, chant-like chorus, makes the player feel like the main character", bpm=178, epic=True,
              note="とにかくかっこよく。最初の数秒のリフで「本番だ」と分かる曲"),
        music("battle_inoue", "Two Hands, One Answer", "バトル（決勝の相手が井上）",
              "Cool and emotional rival final battle theme, a fast, sharp piano riff over driving rock drums, electric "
              "guitar lead trading phrases with soaring strings, heavy synth bass, intense and stylish, two rivals who "
              "understand each other giving everything, bittersweet minor key that breaks into a hopeful, soaring "
              "chorus", bpm=172, epic=True,
              note="決勝の曲と同じくらいかっこよく、そこに切なさを足す。ピアノが主役"),
        music("battle_alien", "Last Stand Against the Sky", "バトル（裏ボス・宇宙人）",
              "Deadly serious final boss battle against an alien invader threatening the whole town, overwhelming "
              "and intense, dark orchestral strings and choir-like synth pads, heavy distorted guitar riffs, pounding "
              "taiko and timpani, aggressive pulsing synth bass, an eerie otherworldly synth lead, relentless fast "
              "drums, desperate and heroic, the fate of everything on the line, minor key", bpm=170, epic=True,
              note="ふざけた感じは入れない。いちばん迫力のある、真剣な戦いの曲"),
    ]),
    ("節目", [
        music("game_over", "Not Over Yet", "ゲームオーバー（大会で負けたとき）",
              "Short, quiet game over theme, slow piano with soft strings, disappointed but leaving room for hope, ends "
              "softly", bpm=72, loop=False),
        music("ending", "End of Summer", "エンディング",
              "Warm and nostalgic ending theme, the end of summer vacation, piano and acoustic guitar with full strings, "
              "gentle drums building up, bittersweet and grateful, major key", bpm=96, loop=False,
              note="ループしない長めの1曲。エンディングの長さに合わせて Extend で伸ばす"),
    ]),
]

# 数秒のジングル・効果音は Claude がプログラムで作る（AI の音楽生成では短すぎてうまく出ないため）
JINGLES = [
    ("勝利", "バトルに勝ったとき（2〜3秒のファンファーレ）"),
    ("敗北", "バトルに負けたとき"),
    ("レベルアップ", "手のレベルが上がったとき"),
    ("新しい技・特殊能力", "新しく手に入れたとき"),
    ("日付が進む", "日めくりがめくれるとき"),
    ("決定・キャンセル・カーソル", "メニューの操作音"),
    ("じゃんけんの手を出す・あいこ・ヒット", "バトルの効果音"),
]


# =====================================================================
# 表情差分：主要キャラだけ（主人公は全身の立ち絵がほぼ出ないので、通常・後ろ姿・ちびキャラだけ）。名前（smile など）は会話データの expression とそろえる
# 画像は Assets/Art/Characters/<id>/<id>_<名前>.png になる
# =====================================================================

# ヒロイン共通の表情（顔）。体と手の動きはヒロインごとに変える（下の HEROINE_POSES）
_HEROINE_FACES = [
    ("笑顔", "smile", "a bright, happy smile"),
    ("照れ", "blush", "blushing and looking away, embarrassed"),
    ("怒り", "angry", "clearly angry, glaring with sharp eyes, eyebrows drawn together, mouth pressed into a tight frown"),
    ("悲しみ", "sad", "sad, eyes downcast, on the verge of tears"),
    ("驚き", "surprised", "surprised, eyes wide open, mouth slightly open"),
    ("真剣", "serious", "serious and determined, a focused gaze"),
    ("困り", "troubled", "troubled, eyebrows raised in worry, a wry, awkward smile"),
    ("目を閉じた笑顔", "eyesclosed", "a happy smile with eyes closed, cheeks slightly flushed"),
]

HEROINE_POSES = {
    # りぼん：クールな音ゲーマー。ヘッドホンとパーカーのポケットを使う
    "ribbon": {
        "smile": "a lazy little wave near her face, the other hand resting on the strap of her crossbody bag",
        "blush": "pulling her big headphones up over her ears with both hands, turning her face away",
        "angry": "arms crossed, weight on one leg, both feet on the ground, glaring sideways with a sharp look",
        "sad": "hugging her headphones against her chest, shoulders drooping",
        "surprised": "leaning back a little, both hands raised in front of her chest with fingers spread, one foot stepping back",
        "serious": "putting her headphones on with both hands, ready to play, in game mode",
        "troubled": "scratching the back of her head, the other hand hanging loosely at her side",
        "eyesclosed": "both hands behind her head, swaying slightly as if listening to music",
    },
    # めあ：甘えんぼのメイドカフェのメイド。ハートの仕草
    "mea": {
        "smile": "making a heart shape with both hands in front of her chest, leaning in",
        "blush": "both hands covering her mouth, twisting her body shyly",
        "angry": "both hands balled into small fists at her sides, leaning forward slightly",
        "sad": "hugging herself, her right hand gently holding her bare left hand",
        "surprised": "both hands over her mouth, leaning back",
        "serious": "holding an empty serving tray tightly against her chest with both hands",
        "troubled": "pressing the tips of her index fingers together in front of her chest",
        "eyesclosed": "palms pressed together beside her cheek, head tilted sweetly",
    },
    # るん：地下アイドル。アイドルらしい決めポーズ（マイクを手に持たせない・髪を触らせない）
    "run": {
        "smile": "a perfect idol pose, winking and making a finger heart toward the viewer",
        "blush": "both hands pressed against her flushed cheeks, shoulders raised shyly",
        "angry": "one hand on her hip, pointing at the viewer like scolding a fan",
        "sad": "both arms hanging down, hands loosely clasped in front of her skirt, shoulders drooping",
        "surprised": "both hands raised in front of her chest with fingers spread, leaning back slightly",
        "serious": "both hands clasped tightly together in front of her chest, standing straight in a firm stage stance",
        "troubled": "one hand on her hip, the other index finger touching her cheek, head tilted",
        "eyesclosed": "both arms raised high in a cheerful idol cheer",
    },
    # 井上：クールなゼミ仲間。ノートとメガネ、肩かけバッグ
    "inoue": {
        "smile": "holding her paperback book against her chest, a small, quiet smile",
        "blush": "hiding the lower half of her face behind her paperback book",
        "angry": "snapping her paperback book shut, arms crossed",
        "sad": "gripping the strap of her shoulder bag tightly with both hands, looking down",
        "surprised": "eyes wide behind her glasses, one hand raised to her chest, leaning back slightly",
        "serious": "pushing up her glasses with one finger, a sharp glint on the lenses",
        "troubled": "rubbing the back of her neck, looking off to the side",
        "eyesclosed": "holding her paperback book behind her back, head tilted",
    },
    # なーちゃん：元気でジャンブレ好きの嘘つき。手で「グー・チョキ・パー」
    "nana": {
        "smile": "thrusting a big peace sign (scissors) toward the viewer, leaning forward",
        "blush": "rubbing the back of her head, laughing it off",
        "angry": "both fists pushed down by her sides, leaning forward, feet planted firmly",
        "sad": "holding her left wrist with the hospital wristband in her right hand",
        "surprised": "both arms raised in surprise, standing on her toes",
        "serious": "holding out her fist toward the viewer as a challenge, ready to play rock-paper-scissors",
        "troubled": "hands behind her back, rocking on her heels, eyes darting away as if caught in a lie",
        "eyesclosed": "arms spread wide, standing happily",
    },
}

_HEROINE_SPECIAL = {
    "ribbon": ("疲れ（手首を押さえる）", "tired", "exhausted, wincing in pain",
               "hunched slightly, holding her right wrist tightly with her left hand"),
    "mea": ("作り笑い", "forced", "a forced, hollow smile with sad eyes",
            "hands clasped stiffly together near her chest in a too-perfect customer-service pose"),
    "run": ("こらえた笑顔", "holding", "a strained idol smile, as if holding back tears",
            "a half-hearted idol pose, one hand gripping the hem of her skirt"),
    "inoue": ("冷たい（見透かす）", "cold", "a cool, detached look with a faint knowing smirk",
              "arms crossed, one hand pushing up her glasses"),
    "nana": ("泣き笑い", "tearsmile", "crying, but smiling",
             "wiping tears with the back of one hand, the other hand making a small peace sign"),
}


def _heroine_set(hid):
    return ([(label, key, face, HEROINE_POSES[hid][key]) for label, key, face in _HEROINE_FACES]
            + [_HEROINE_SPECIAL[hid]])


EXPRESSION_SETS = {
    "ribbon": _heroine_set("ribbon"),
    "mea": _heroine_set("mea"),
    "run": _heroine_set("run"),
    "inoue": _heroine_set("inoue"),
    "nana": _heroine_set("nana"),
    "aki": [
        ("笑顔", "smile", "a friendly, cheerful smile", "giving a thumbs-up, notebook tucked under his other arm"),
        ("ニヤリ", "grin", "a teasing grin", "one hand on his chin, holding the notebook against his side"),
        ("真剣（解説中）", "serious", "serious and focused, as if explaining a strategy",
         "holding the open notebook toward the viewer and pointing at a page with his pen"),
        ("驚き", "surprised", "surprised, eyes wide open",
         "jumping back slightly, nearly dropping the notebook, pen flying"),
        ("あせる（あきれる）", "sweat", "an awkward, exasperated face with a drop of sweat on his temple",
         "holding a pink paper fan (uchiwa) limply in one hand, other hand scratching the back of his head"),
    ],
    "player": [
        ("ふっと笑う", "smile", "a small, cool half-smile; his eyes stay hidden by his bangs",
         "one hand in his pants pocket, the other hand raised in a casual wave"),
        ("ショック", "shock", "shocked, mouth hanging open; his eyes stay hidden by his bangs",
         "frozen stiffly with both hands half-raised, shoulders hunched, a big drop of sweat on his temple"),
    ],
    "yankee": [
        ("怒り", "angry", "furious, teeth bared, the toothpick clenched in his teeth",
         "leaning forward and pointing at the viewer, other fist clenched at his side"),
        ("ニヤリ", "grin", "a cocky, confident grin with the toothpick tilted up",
         "arms crossed, chin raised, leaning back with his weight on one leg"),
    ],
    "otaku": [
        ("怒り", "angry", "red-faced and indignant, shouting, glasses glinting",
         "stamping one foot, thrusting the single glow stick at the viewer like a sword, still gripped in his right fist by its black handle, left hand clenched in a fist"),
        ("ニヤリ", "grin", "a smug, know-it-all grin",
         "left hand resting on his hip, right fist holding the single glow stick by its handle and resting it on his right shoulder, chin slightly raised; both hands stay away from his face and glasses"),
    ],
    "master": [
        ("薄笑い", "smile", "a thin, polite smile that does not reach his eyes",
         "one hand on his chest in a slight, theatrical bow, the loupe dangling from a gold chain in the other hand"),
        ("冷たい", "cold", "cold, emotionless eyes looking down at the viewer, no smile at all",
         "slowly pulling on one white glove, chin raised"),
    ],
    "champion": [
        ("わずかに笑う", "calm", "a thin, almost invisible smile", "arms still crossed, chin slightly raised"),
        ("冷たい目", "cold", "cold, sharp eyes, no smile at all",
         "arms uncrossed, one hand slowly raised in front of him as if about to throw a hand"),
    ],
    "koyama": [
        ("笑顔（星の話）", "smile", "a warm, boyish smile, as if talking about his favorite hobby",
         "pointing up at the sky with one finger, his suit jacket unbuttoned"),
        ("さみしい", "sad", "a sad, apologetic smile, eyes downcast", "head bowed slightly, hands folded in front of him"),
        ("うつろ（洗脳）", "blank", "an empty, expressionless face, his eyes glowing a faint, eerie blue",
         "standing perfectly straight, arms hanging stiffly at his sides, the watch on his wrist glowing blue"),
    ],
    "prince": [
        ("キラキラ笑顔", "smile", "a dazzling, confident smile with sparkles", "running a hand through his hair, rose in the other hand"),
        ("ウインク", "wink", "a playful wink and a smile", "blowing a kiss toward the viewer with one hand, the rose held in the other"),
    ],
    "kazumi": [
        ("小さく笑う", "smile", "a faint, satisfied smile", "glancing at his tablet, one hand on his chin"),
        ("驚き（計算が外れた）", "surprised", "surprised, eyes wide behind his glasses", "nearly dropping his tablet, glasses slipping down his nose"),
        ("真剣", "serious", "serious and sharp, focused on the viewer", "tablet lowered, pointing at the viewer with the stylus"),
    ],
    "fly": [
        ("ニヤリ", "smirk", "a cocky grin", "pointing his thumb at himself proudly, car key dangling from his other hand"),
        ("驚き", "surprised", "terrified, eyes wide", "stepping back with arms flailing, the car key flying from his hand"),
        ("冷や汗（見なかったことに）", "sweat", "a stiff, blank face, cold sweat, pretending nothing happened",
         "standing stiffly with both hands raised slightly, looking away to the side"),
    ],
    "edgar": [
        ("得意げ", "happy", "a proud, beaming toothy grin with his chest puffed out",
         "hands on his hips, chest puffed out, the soldering iron back in its holster"),
        ("落ち込む（ノー…）", "sad", "dismayed and heartbroken, eyebrows drooping, mouth open in a silent \"no\"",
         "both hands pressed against his cheeks, shoulders slumped, mohawk drooping a little"),
        ("真剣（機械の話）", "serious", "suddenly sharp and serious, the orange welding goggles pulled down over his eyes",
         "holding a tiny circuit board up to the light with tweezers"),
    ],
    "balloongirl": [
        ("にっこり（勝った）", "happy", "a big, proud smile showing a missing front tooth",
         "holding the balloon string up high with one hand and waving with the other"),
        ("さみしい（しぼんだ風船）", "sad", "quiet and lonely, looking down",
         "holding the string of a deflated, shriveled red balloon that hangs limply by her feet, other hand clutching the strap of her cat pouch"),
    ],
    "shal": [
        ("笑顔", "smile", "a wide, energetic smile", "holding his smartphone up as if filming, other hand waving big"),
        ("驚き", "surprised", "surprised, eyes wide open", "nearly dropping his smartphone, fumbling to catch it"),
        ("寂しい笑顔", "sad", "a sad smile, looking down",
         "looking down at his smartphone screen, the other hand gripping the edge of his apron"),
    ],
}

# 表情・ポーズを変えても崩れやすい、そのキャラの決まった見た目（差分のプロンプトに毎回入れる）
KEEP_DETAILS = {
    "ribbon": ("adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length snow-white hair (pure white, not gray) with straight bangs that cover her forehead (no center parting, "
               "forehead not showing) and a bright cyan inner color; cyan eyes; exactly one pair of big white headphones with cyan accents (never two), resting around her neck unless the pose below says otherwise; oversized "
               "pastel sky-blue cropped hoodie (clearly blue, not gray) with no front pocket, long sleeves covering her hands up to the knuckles, white drawstrings, "
               "white hood lining and a small white music-note print on one sleeve, clean fabric with no stains; small blank "
               "staff name tag; thin soft, muted violet ribbon bow in her hair (gentle, slightly dusty purple, small); navy pleated mini skirt with two thin white lines and no pockets; white knee socks; light white sneakers"),
    "mea": ("adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) and black-and-pink ribbon bows; gold heart hair clip; black dress with tiny gold buttons "
            "with white frilly apron and heart pocket; nothing on her fingers"),
    "run": ("light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips (mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left side of the picture as the viewer sees it (a simple dot, not a tear or drop shape), no other moles on her face; completely flat chest; "
            "mint and white idol costume with white lace gloves on both hands and white boots; no microphone anywhere (none in her hands, none on the belt, no headset)"),
    "inoue": ("adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy "
              "cardigan over a white blouse with a deep forest-green ribbon tie; dark pleated midi skirt"),
    "nana": ("adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; yellow "
             "and white gingham short-sleeved blouse with a scoop neckline showing a little cleavage (not deeply open) and a ruffled hem; white denim shorts with a yellow belt; white platform sandals; white hospital wristband on her left wrist"),
    "aki": "light brown messy hair; amber eyes; pen behind one ear; open khaki shirt over a white T-shirt; notebook with sticky notes",
    "fly": "swept-back red-brown hair; red eyes; small silver earring; black racing jacket with red stripes; fingerless gloves",
    "edgar": ("neon-green mohawk with shaved sides; thick sideburns and stubble; light-green eyes; orange-lensed welding goggles on his "
              "forehead; tiny antenna over one ear; rust-orange jumpsuit tied at the waist over a black tank top; soldering iron in "
              "a holster; opened-up smartwatches on both forearms; fingerless gloves"),
    "balloongirl": ("a small 7-year-old child, about 4.5 heads tall; fair light skin (not tanned); black hair in two short pigtails with "
                    "light-blue hair ties; dark-brown eyes; band-aid on one cheek; straw hat with a light-blue ribbon; light-blue and "
                    "white striped T-shirt; navy shorts; small cat-face crossbody pouch; white sneakers"),
    "champion": ("slicked-back dark hair; sharp narrow golden eyes; thin scar on the chin; black track jacket with gold lines zipped "
                 "halfway; old athletic tape on the right wrist"),
    "koyama": ("glossy dark navy-blue hair in soft loose waves with a center part; deep-indigo eyes; no glasses; tailored dark navy three-piece suit; white "
               "shirt; slim silver-gray tie; tiny silver star lapel pin; sleek black smartwatch on his left wrist"),
    "prince": ("wavy platinum-blond hair; violet eyes; white double-breasted jacket with gold buttons, epaulettes and trim; pale pink "
               "scarf; white gloves; white boots; one red rose"),
    "kazumi": "messy, very curly short dark-teal hair; teal eyes; thin rectangular glasses; open white lab coat over a dark teal turtleneck; a tablet",
    "player": "jet-black hair with long, heavy bangs that completely cover his eyes (never show his eyes); open dark navy short-sleeve shirt over a white T-shirt; thin silver chain; black pants; white sneakers; chunky square deep-teal smartwatch on his left wrist with a glowing light-blue screen and two small amber buttons",
    "yankee": "tall glossy pompadour; thin eyebrows; toothpick in his mouth; open embroidered dark purple jacket over a white undershirt; baggy pants; sandals",
    "otaku": "messy hair under a mint-green bandana; round glasses; mint-green happi coat with star patterns; T-shirt with star and heart pin badges; cargo pants; backpack with posters; exactly one mint-green glow stick with a short black handle, always gripped in a closed fist by the handle, never held between the fingers",
    "master": "glossy swept-back black hair with a few loose strands and a short low ponytail; pale-gray eyes; black three-piece suit with a dark wine-red waistcoat; gold pocket-watch chain; black cravat with a wine-red jewel pin; white gloves; long black coat over his shoulders",
    "shal": "orange-brown hair with two colorful hair clips; orange eyes; orange overshirt; spotless orange apron; clip-on microphone",
}

# 立ち絵の id（絵のプロンプトの id）と、ゲームのデータの id の対応
EXPRESSION_ID = {"hero": "player", "balloongirl": "girl"}

for _c in CHARACTERS:
    _sid = EXPRESSION_ID.get(_c["id"], _c["id"])
    if _sid not in EXPRESSION_SETS:
        _sid = _c["id"]  # 風船の女の子は表の名前が balloongirl、ファイル名が girl
    if _sid in EXPRESSION_SETS:
        _keep = KEEP_DETAILS.get(_sid, "")
        _c["expressions"] = [(label + "（" + key + "）", face + " || " + pose + (" || " + _keep if _keep else ""))
                             for label, key, face, pose in EXPRESSION_SETS[_sid]]
    elif _c["id"] not in ("wafuwafu",):
        _c["expressions"] = []  # 主要キャラ以外は通常の1枚だけ

# 取り込み済みだが作り直す表情（ページに、もう一度プロンプトを出す）。作り直して取り込んだら消す
REDO_EXPRESSIONS = set()

# 服違いの表情差分（服違いの立ち絵を作った会話の続きで、その絵を貼って1つずつ）
OUTFIT_EXPRESSIONS = {
    "mea": ("私服", "casual",
            "pink eyes; fluffy pink bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) tied with plain black hair ties (no ribbon bows); "
            "gold heart hair clip; loose long-sleeved white blouse buttoned at the wrists; long dusty-pink flared skirt; "
            "black flat shoes; small worn black shoulder bag; no bruises or marks anywhere; nothing on her fingers",
            # 2026-12-13：1枚目はふつうと同じポーズで、口だけ笑った絵になった（本人「あんま変わってない」）。
            # 口を開けた明るい笑顔と、手を振るポーズにして、ふつうと見分けがつくようにした
            [("笑顔", "smile", "a big, bright, happy smile with her mouth open and eyes curved in joy, clearly much "
              "happier than the attached image",
              "leaning forward toward the viewer and waving with one hand raised near her face, the other hand on the "
              "strap of her shoulder bag; this pose must look clearly different from the attached image"),
             ("悲しみ", "sad", "sad, eyes downcast, on the verge of tears",
              "hugging herself, her right hand gently holding the long sleeve of her left arm"),
             ("作り笑い", "forced", "a forced, hollow smile with sad eyes",
              "hands clasped stiffly together in front of her, shoulders tense"),
             # 2026-12-13：デートの小さいイベント（照れる場面が多い）のために足した
             ("照れ", "blush", "blushing deeply and looking away, embarrassed but happy",
              "both hands covering her mouth, twisting her body shyly"),
             ("驚き", "surprised", "surprised, eyes wide open, mouth slightly open",
              "both hands raised in front of her chest, leaning back a little"),
             ("困り", "troubled", "troubled, eyebrows raised in worry, a wry, awkward smile",
              "pressing the tips of her index fingers together in front of her chest"),
             ("目を閉じた笑顔", "eyesclosed", "a happy smile with eyes closed, cheeks slightly flushed",
              "palms pressed together beside her cheek, head tilted sweetly"),
             ("むくれ", "pout", "pouting with puffed cheeks, a little sulky but cute",
              "both hands balled into small fists at her sides, leaning forward slightly")]),
    "nana": ("入院着", "hospital",
             "amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and no sunflower clip; "
             "small fang; light-blue pajama-style hospital gown top and pants with a faint check pattern; pale-yellow "
             "knitted cardigan over her shoulders; white hospital slippers; thin white hospital wristband on her left wrist",
             [("笑顔", "smile", "a bright, happy smile", "making a small peace sign (scissors) beside her face"),
              ("真剣", "serious", "serious and determined, a focused gaze",
               "holding out her fist toward the viewer as a challenge, ready to play rock-paper-scissors"),
              ("泣き笑い", "tearsmile", "crying, but smiling",
               "wiping tears with the back of one hand, the other hand making a small peace sign")]),
}

# 水着（2026-12-17。本人「好感度60で行ける海のデートに、彼女候補5人の水着を」）。
# 1枚目は通常の立ち絵を貼って水着に着替えさせ、2枚目からは水着の絵を貼って表情を変える（char_jobs.py が swim_normal を元にする）。
# 見せすぎない、Steam に出せるかわいい水着。どの子もイメージカラーと差し色をそのまま使う。
SWIM_LEAD = ("Edit the attached image. Keep the same character exactly: same face, eye color, hairstyle and bangs, hair "
             "color, hair accessories, body proportions, art style, and full-body framing at the same size. She is an "
             "adult woman in her twenties. Change only her outfit to a cute, tasteful swimsuit for a day at the beach "
             "(stylish and attractive, not overly revealing, like a summer outfit in a commercial dating sim): ")
SWIM_TAIL = " No logos, no text, not based on any real brand. Plain solid light gray background."
SWIM = {
    "ribbon": (
        SWIM_LEAD + "a pastel sky-blue and white bikini with thin cyan trim and a small soft, muted violet ribbon at one "
        "hip, worn under an oversized white zip-up hoodie that is open at the front and slipping off one shoulder, with "
        "long loose sleeves covering her hands up to the knuckles and a small cyan music-note print on one sleeve; simple "
        "white beach sandals. Keep exactly one pair of big white headphones with cyan accents resting around her neck and "
        "the thin violet ribbon bow in her hair. Nothing on her wrists. Change the pose to standing a little shyly, one "
        "hand holding the edge of the open hoodie closed at her waist, the other hanging loosely, a calm, slightly sleepy "
        "look." + SWIM_TAIL,
        "adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; glossy shoulder-length "
        "snow-white hair with straight bangs and a bright cyan inner color; cyan eyes; thin soft, muted violet ribbon bow in "
        "her hair; exactly one pair of big white headphones with cyan accents around her neck; pastel sky-blue and white "
        "bikini with cyan trim and a small violet ribbon at the hip; oversized open white zip-up hoodie with long sleeves and a "
        "cyan music-note print; white beach sandals; nothing on her wrists"),
    "mea": (
        SWIM_LEAD + "a soft pink bikini with black lace trim and small black ribbon bows at the hips (a sweet 'jirai-kei' "
        "style), worn under a sheer, see-through pale pink long-sleeved cover-up blouse that is open at the front and "
        "buttoned only at the wrists; white strappy beach sandals. Keep her soft pink twin tails (the whole hair is pink "
        "from root to tip, no black hair at all) tied with black-and-pink ribbon bows, and the small gold heart hair clip. "
        "No bruises or marks anywhere. Change the pose to leaning forward toward the viewer with her hands clasped "
        "behind her back, head tilted, a sweet, teasing smile." + SWIM_TAIL,
        "adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; pink eyes; fluffy pink "
        "bangs; soft pink twin tails (the whole hair is pink from root to tip, no black hair at all) with black-and-pink ribbon "
        "bows; gold heart hair clip; soft pink bikini with black lace trim; sheer pale pink long-sleeved cover-up open at the "
        "front and buttoned at the wrists; white sandals; no bruises or marks anywhere; nothing on her fingers"),
    "inoue": (
        SWIM_LEAD + "a simple, elegant navy halter-neck one-piece swimsuit with a thin deep forest-green line along the "
        "neckline, worn under a thin white button-up beach shirt that is open at the front with the sleeves rolled up to "
        "the elbows; navy flip-flops. Keep her large round black-rimmed glasses and the thin deep forest-green hairpin. In "
        "one hand she holds a small white tube of sunscreen (no text on it). Change the pose to standing coolly with her "
        "weight on one leg, the free hand pushing up her glasses, a dry, slightly unimpressed look." + SWIM_TAIL,
        "adult woman in her twenties; slender figure with long slim legs; moderately full, natural bust; deep-blue eyes; black "
        "chin-length bob with soft bangs and a deep forest-green hairpin; large round black-rimmed glasses; navy halter-neck "
        "one-piece swimsuit with a thin deep forest-green line; thin white beach shirt worn open with rolled sleeves; navy "
        "flip-flops; a small white tube of sunscreen with no text"),
    "nana": (
        SWIM_LEAD + "a sunny-yellow and white gingham bikini with small ruffles along the edges (matching her usual "
        "blouse) and cherry-red string ties at the hips; a thin gold anklet; white beach sandals. Keep the light brown "
        "side ponytail with the big cherry-red scrunchie, the single small sunflower hair clip, and the thin white plastic "
        "hospital ID wristband on her left wrist. A delicate, fair complexion. Change the pose to jumping lightly toward "
        "the viewer with one arm raised high and the other making a peace sign (scissors), a big grin showing her small "
        "fang." + SWIM_TAIL,
        "adult woman in her twenties; slender figure with long slim legs; a fuller but natural, proportionate bust; amber eyes; "
        "messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a single sunflower clip; small fang; "
        "sunny-yellow and white gingham ruffled bikini with cherry-red string ties; thin gold anklet; white beach sandals; "
        "thin white hospital wristband on her left wrist"),
}
SWIM_BODY = {
    "ribbon": "with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body",
    "mea": "with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body",
    "inoue": "with a slender, womanly figure, long slim legs and a moderately full, natural bust in proportion to her body",
    "nana": "with a slender, womanly figure and long slim legs like the other heroines, and a fuller bust than the others, still natural and in proportion to her body",
}
# るんの水着（2026-12-17・本人「るいとして来て、着替えたらるんになる」）。るんは男の子なので、胸は平らなまま、フリルで隠れる形にする
SWIM["run"] = (
    "Edit the attached image. Keep the same character exactly: same face, light-blue eyes, the one tiny round mole "
    "below the eye, the same bangs, the long soft pastel mint-green twin tails with silver star clips, body proportions "
    "(slender, slightly androgynous, a completely flat chest), art style, and full-body framing at the same size. "
    "Change only the outfit to a cute idol-style swimsuit for a day at the beach (stylish, not revealing, like a summer "
    "outfit in a commercial dating sim): a pastel mint-green and white two-piece swimsuit whose top is a wide layered "
    "ruffle off-shoulder top that fully covers the chest, high-waisted mint swim bottoms with a short white frilled "
    "swim skirt, a thin silver star anklet, and white beach sandals. Remove the gloves and boots. Change the pose to an "
    "idol pose on the beach: one hand making a peace sign near her face, the other on her hip, a bright, practiced "
    "idol smile with a playful wink." + SWIM_TAIL,
    "light-blue eyes; the same bangs as the original; long soft pastel mint-green twin tails with shiny silver star clips "
    "(mint, not blue); exactly one tiny round dark-brown dot-shaped mole just below the outer corner of the eye on the left "
    "side of the picture as the viewer sees it (a simple dot), no other moles; slender, slightly androgynous build with a "
    "completely flat chest; pastel mint-green and white ruffle off-shoulder swim top that fully covers the chest; high-waisted "
    "mint swim bottoms with a short white frilled swim skirt; thin silver star anklet; white beach sandals; no gloves, no boots, "
    "no microphone")
SWIM_BODY["run"] = "with a slender, slightly androgynous build and a completely flat chest (he is a young man dressed as the idol)"
SWIM_FACES = {
    "run": [("笑顔", "smile", "a big, bright idol smile, eyes sparkling",
             "both hands making a heart shape in front of her chest, leaning toward the viewer"),
            ("照れ", "blush", "blushing, a shy, genuine smile instead of the idol smile",
             "holding one twin tail with both hands in front of her mouth, looking away"),
            ("驚き", "surprised", "surprised, eyes wide open, lips slightly parted",
             "both hands raised in front of her chest, leaning back slightly")],
    "ribbon": [("笑顔", "smile", "a small, rare, genuine smile, eyes soft",
                "holding an inflatable white swim ring with cyan stripes under one arm, the other hand giving a small wave"),
               ("照れ", "blush", "blushing and looking away, embarrassed",
                "pulling the open hoodie closed in front of her body with both sleeves, turning her face away"),
               ("驚き", "surprised", "surprised, eyes wide open, lips slightly parted",
                "leaning back a little, both sleeve-covered hands raised in front of her chest")],
    "mea": [("笑顔", "smile", "a big, bright, happy smile with her mouth open",
             "making a heart shape with both hands in front of her chest, leaning in"),
            ("照れ", "blush", "blushing deeply and looking away, embarrassed but happy",
             "both hands covering her mouth, twisting her body shyly"),
            ("驚き", "surprised", "surprised, eyes wide open, mouth slightly open",
             "both hands over her mouth, leaning back")],
    "inoue": [("笑顔", "smile", "a small, quiet, satisfied smile",
               "holding the sunscreen tube against her chest with both hands"),
              ("照れ", "blush", "blushing, looking away, trying to stay composed",
               "pushing up her glasses with one finger to hide her face, the other arm crossed under it"),
              ("驚き", "surprised", "eyes wide behind her glasses, caught off guard",
               "one hand raised to her chest, leaning back slightly")],
    "nana": [("笑顔", "smile", "a bright, happy grin showing her small fang",
              "thrusting a big peace sign (scissors) toward the viewer, leaning forward"),
             ("照れ", "blush", "blushing, laughing it off",
              "rubbing the back of her head with one hand, the other hand on her hip"),
             ("驚き", "surprised", "surprised, eyes wide open, mouth open",
              "both arms raised in surprise, standing on her toes, as if cold water just touched her feet")],
}
for _c in CHARACTERS:
    if _c["id"] in SWIM:
        _prompt, _keep = SWIM[_c["id"]]
        # 体型は貼った絵まかせにせず、文で書く（2026-12-17 本人の体型の決まり。なーちゃんだけ大きめ）
        _prompt = _prompt.replace("She is an adult woman in her twenties.",
                                  "She is an adult woman in her twenties, " + SWIM_BODY[_c["id"]] + ".", 1)
        _keep = SWIM_BODY[_c["id"]] + "; " + _keep
        _c["extras"] = list(_c["extras"]) + [("水着：海のデート。通常の立ち絵を貼って（swim_normal）", _prompt)] + [
            ("水着：" + _label + "（swim_" + _key + "）", expression(_c["pos"], _face + " || " + _pose + " || " + _keep))
            for _label, _key, _face, _pose in SWIM_FACES[_c["id"]]]

# すぴかの衣装の表情（2026-12-13。なーちゃんの「すぴかの衣装」。衣装の立ち絵を作った会話の続きで）
SPIKA_KEEP = ("amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and a small star hair "
              "clip, no sunflower clip; small fang; the handmade star costume: short white dress, pale-lavender layered "
              "skirt, yellow felt star brooch, uneven felt stars on the hem, short lavender cape, white knee socks, white "
              "canvas sneakers; thin white hospital wristband on her left wrist")
SPIKA_EXPRESSIONS = [
    ("ふつう", "normal", "a nervous little smile, waiting for an opinion",
     "standing with both hands holding the edge of her cape in front of her, peeking up at the viewer"),
    ("照れ", "blush", "blushing deeply, happy and embarrassed",
     "rubbing the back of her head, laughing it off, the cape hanging down"),
]
# メイド服の表情（2026-12-17 本人。dlg_nana_maid_work で使う顔。メイド服の立ち絵を作った会話の続きで）
# めあ（黒とピンク）と色を変えて、さくらんぼ色と白。なーちゃんだけ胸元を少し強調したデザイン（本人）
MAID_KEEP = ("amber eyes; messy side bangs; light brown side ponytail with a big cherry-red scrunchie and one small "
             "sunflower clip; small fang; slender figure with long slim legs and a fuller but natural, proportionate bust; the cherry-red and white maid-café uniform: puffed short sleeves, laced-up red "
             "corset-style bodice, sweetheart neckline with white frilled trim showing a little cleavage (not deeply open), "
             "frilly white apron, white frilled maid headband, flared knee-length skirt, white knee socks, red Mary Jane "
             "shoes; thin white hospital wristband on her left wrist")
MAID_EXPRESSIONS = [
    ("笑顔", "smile", "a bright, happy smile", "making a small heart shape with both hands in front of her chest"),
    ("困り顔", "troubled", "flustered and embarrassed, an awkward smile, cheeks red",
     "hugging a round silver serving tray to her chest with both arms"),
    ("泣き笑い", "tearsmile", "crying, but smiling",
     "wiping tears with the back of one hand, holding a small signed card to her chest with the other"),
]
for _c in CHARACTERS:
    if _c["id"] in OUTFIT_EXPRESSIONS:
        _name, _prefix, _keep, _rows = OUTFIT_EXPRESSIONS[_c["id"]]
        _c["extras"] = list(_c["extras"]) + [
            (_name + "：" + _label + "（" + _prefix + "_" + _key + "）", expression(_c["pos"], _face + " || " + _pose + " || " + _keep))
            for _label, _key, _face, _pose in _rows]
    if _c["id"] == "nana":
        _c["extras"] = list(_c["extras"]) + [
            ("すぴかの衣装：" + _label + "（spika_" + _key + "）", expression(_c["pos"], _face + " || " + _pose + " || " + SPIKA_KEEP))
            for _label, _key, _face, _pose in SPIKA_EXPRESSIONS] + [
            ("メイド服：" + _label + "（maid_" + _key + "）", expression(_c["pos"], _face + " || " + _pose + " || " + MAID_KEEP))
            for _label, _key, _face, _pose in MAID_EXPRESSIONS]


# =====================================================================
# アーツの絵（ジャケッチでアーツを選んだときの、右の詳細の大きな絵）。2026-12-09 作り直し
# 技・色・イメージ・画角は DevTools/ArtsBook/arts.json（試案のページと同じデータ）。
# - GPT（ChatGPT の画像生成）で作る。Gemini はタッチが変わらず、Niji は目が出やすく暗くなりがちだった
# - 基準の絵 DevTools/ArtsBook/style_base.png（赤い拳の明るい絵）を貼って、同じ塗り・タッチ・主人公で描いてもらう
# - 背景は明るい属性色のグラデーション＋集中線（必殺技カットイン風）。本人「全体的に暗すぎてまだわからない」
#   → 小さく置いても色で属性がわかり、主人公の形も読める。背景は残して、取り込みでふちを丸くぼかす（枠なし）
# - 主人公は光を当てて明るく、濃いめの輪郭線。目は前髪で完全に隠す（暗いのは目元だけ）
# - 画角は45枚で全部ちがうもの（arts.json の camera は重ならない）。本人「同じ画角にならないように」
# - 日本語で送る（GPT は日本語の指示をよく聞く。英語の長いプロンプトより結果がよかった）
# =====================================================================

import json as _json
from pathlib import Path as _Path

ARTS_DATA = _json.loads((_Path(__file__).resolve().parents[1] / "ArtsBook" / "arts.json").read_text(encoding="utf-8"))

ART_HANDS = {
    "gu": ("グー", "ぎゅっと握った拳"),
    "choki": ("チョキ", "人差し指と中指の2本だけをまっすぐ立てたチョキ（2本の刃のように使う）"),
    "pa": ("パー", "5本の指を大きく広げた手のひら"),
}

ART_ATTR = {
    "red": ("赤", "赤", ""),
    "orange": ("オレンジ", "オレンジと金色", ""),
    "aqua": ("水色", "水色", "（白っぽくならない、はっきりした明るい水色）"),
    "purple": ("紫", "紫", ""),
    "green": ("緑", "エメラルドグリーン", ""),
}

ART_TIER = {
    "main": ("メイン", "基本の技。すばやく鋭い一瞬"),
    "sub": ("サブ", "強い技。エフェクトが大きく力強い"),
    "special": ("スペシャル", "必殺技。圧倒的で派手、エフェクトがとても大きい"),
}

ART_RIVAL = "相手あり：私服のいかつい不良っぽい相手（ロゴなし）。相手も大きく近くに描く（遠くに小さくしない）"
ART_SOLO = "描くのは主人公と技のエフェクトだけ（ほかの人はなし）"


def art_prompt(a):
    # 2026-12-09 本人「赤いのが全部同じに見えてきた」。同じチャットで続けると前の絵（赤いまだら模様・岩・拳を突き出すポーズ）を
    # まねして全部そろってしまうので、1技ごとに新しいチャットで、基準の絵は塗りとタッチだけの参考にする。
    # 画角と「この技だけの見どころ」を先に書き、背景はなめらかなグラデーションだけにして技の形を主役にする
    # 本人「殴るだけしかないから違いが出づらい」「竜を纏うとか、動物とか、地砕きとか、バリエーションを」「拳じゃなくてもいい」
    # → arts.json に体の動き（pose）を足し、生き物の幻や地面の技を混ぜた。画角・動きは45個とも別
    hand_jp, shape = ART_HANDS[a["hand"]]
    tier_jp, tier = ART_TIER[a["slot"]]
    _cjp, color, color_note = ART_ATTR[a["attr"]]
    return "\n".join([
        "添付の絵は「塗り・タッチ・主人公の見た目」の参考だけにして、新しい絵を1枚描いて。"
        "添付の絵のポーズ・構図・エフェクトの形・背景の模様はまねしないで。",
        "",
        "【いちばん大事】",
        "画角：" + a["camera"] + "。この画角を必ず守る",
        "体の動き：" + a["pose"] + "。このポーズで、シルエットだけでも何をしているかわかるように",
        "この技だけの見どころ：" + a["image"] + "。これが絵の主役。ほかの技の絵と並べても、形でひと目で区別できるように大きくはっきり描く",
        "",
        "技：" + a["name"] + "（" + hand_jp + "の" + tier_jp + "アーツ。" + tier + "）",
        "手の形：" + shape + "。その手がはっきり見えるように",
        ART_RIVAL if a["rival"] else ART_SOLO,
        "",
        "色：この技の色は" + color + color_note + "。背景は暗くしないで、明るい" + color + "のなめらかなグラデーション＋集中線だけのシンプルなもの"
        "（まだら模様・ひび・岩・破片は、技のイメージに書いてあるとき以外は入れない）。"
        "エフェクトは白く光る芯＋" + color + "のふちで、背景より明るくくっきり",
        "主人公：黒髪で、目は前髪で完全に隠す（暗いのは目元だけ）。紺の半袖シャツを前を開けて着て、白T、黒いズボン、素手（手袋なし）。"
        "しっかり光が当たって肌や服の色がはっきり見える明るさ。濃いめの輪郭線で背景からくっきり浮かせる。腕や体に模様やひびは描かない（技のイメージに書いてあるとき以外）",
        "正方形。文字・ロゴ・数字なし。血や傷なし。",
    ])


ART_GROUPS = []
for _hand, (_jp, _shape) in ART_HANDS.items():
    ART_GROUPS.append(("アーツの絵（" + _jp + "）：GPTで1技ごとに新しいチャット・基準の絵を貼る・明るい背景・画角は全部ちがう", [
        screen("art_" + _a["id"], _a["name"] + "（" + _jp + "・" + ART_TIER[_a["slot"]][0] + "・" + ART_ATTR[_a["attr"]][0] + "）",
               art_prompt(_a), attach="基準の絵（DevTools/ArtsBook/style_base.png：赤い拳の明るい絵）。1技ごとに新しいチャットで、毎回これだけを貼る",
               kind="art",
               note="GPT（ChatGPT）で、1技ごとに新しいチャットにして送る（同じチャットで続けると前の絵をまねして全部同じに見える）。"
                    "画角がちがっていたら「画角：…を守って描き直して」、目が見えていたら「前髪で目を完全に隠して」、暗かったら「背景も主人公ももっと明るく」と送って直す。"
                    "背景はそのままでOK（取り込みでふちを丸くぼかす）。画角：" + _a["camera"] + "。ファイル名：UI/Arts/art_" + _a["id"] + ".png")
        for _a in ARTS_DATA if _a["hand"] == _hand]))
SCREEN_GROUPS = SCREEN_GROUPS + ART_GROUPS
assert sum(len(i) for _, i in ART_GROUPS) == 45
assert len({_a["camera"] for _a in ARTS_DATA}) == 45
assert len({_a["pose"] for _a in ARTS_DATA}) == 45



# =====================================================================
# チャームの絵（2026-12-12）。ジャケッチのベルトの留め輪にぶら下げる、小さなお守りのキーホルダー
# - 本人「どれも全部可愛い感じにしたい」。めあは悪魔っぽい可愛さ、るんはマイク、りぼんは音符、しゃるはすず、エドガーはスパナ
# - 敵だけのチャーム（docs/enemy-charms.md）は入れない
# - GPT で作る（アーツと同じく日本語で送る）。1個目（おかわり）を作ったら、2個目からはそれを貼ってタッチをそろえる
# - 進化したチャームは、もとのチャームの絵を貼って「同じ物が特別になった姿」にする
# - 白い背景で作って、取り込み（ui）で背景を消す。ファイル名は UI/Charms/<チャームの id>.png
# =====================================================================

CHARM_BASE = (
    "ゲームのアイテムのアイコンを1つ描いて。腕時計のベルトにぶら下げる、小さなお守りのキーホルダー（チャーム）。"
    "上に小さな銀色の丸い金具（つり輪）が付いていて、そこからチャームが1つ下がっている。\n"
    "絵柄：かわいいデフォルメ。太めのはっきりした黒い輪郭線、ベタ塗り＋1段のアニメ塗り、ハイライトを少し。"
    "やわらかい丸っこい形で、ころんとしたぬいぐるみや缶バッジのような親しみやすさ。小さく表示しても形がすぐわかるように、"
    "大きく、シンプルに、真ん中に1つだけ。\n"
    "背景は真っ白（影も床もなし）。文字・ロゴ・数字なし。人や手は描かない。正方形。"
)
CHARM_SAME = "添付の絵と、まったく同じ絵柄・線の太さ・塗り・金具の形・大きさで、別のチャームを1つ描いて。添付の絵の中身（モチーフ）はまねしない。\n"
CHARM_EVOLVE = ("添付のチャームが、誰かの強い思いで進化して「この世に1つしかない特別なチャーム」になった姿を描いて。"
                "モチーフ・色・形はそのまま残して、ひと目で同じチャームの進化版だとわかるようにする。"
                "金色のふち取り、きらきらした光、小さな飾りを足して、少し大きく豪華に。でも、かわいさはそのまま。"
                "絵柄・線の太さ・塗り・金具は添付と同じ。\n")

# (id, 名前, だれから, モチーフ, 進化のもと)
CHARMS_ART = [
    ("ab_okawari", "おかわり", "あき（焼き鳥屋の大将のおまけ）",
     "焼き鳥の串。丸いお肉とねぎが交互に3つ刺さっていて、たれがつやっと光っている。お肉に小さなにっこり顔", None),
    ("ab_hatsute", "最初の一手", "あき",
     "小さな赤い拳（グーの形）のお守り。小学生のころから使っている古い物なので、色が少しはげて、角がすり減っている。手首のところに小さな絆創膏", None),
    ("ab_tension", "テンション", "しゃる",
     "すずの顔。すずは灰色のもじゃもじゃの犬で、太い眉毛と口ひげの、ぽかんとしたおじいちゃん顔。首にオレンジのバンダナ", None),
    ("ab_nigeashi", "逃げ足", "フライ",
     "赤い小さなスポーツカー（おもちゃのような丸っこい形）。車の横に小さな白い翼、うしろに短いスピード線、屋根の上に小さな星", None),
    ("ab_tanuki", "たぬきのお守り", "ワフワフさん",
     "ずんぐりしたたぬきのぬいぐるみ。くすんだ茶色で少し毛玉がある。しっぽの先が少しすり切れている。片手に小さな赤い風船", None),
    ("ab_chousei", "調整ずみ", "エドガー",
     "小さなスパナ。持ち手の先の丸い穴に、目が3つあるロボットの顔（真ん中の目はカメラのレンズ）がはまっている。ネオングリーンとさび色", None),
    ("ab_haisui", "背水", "駅前カップ（2回目の優勝）",
     "小さな金色のメダルの上に、はちまきをしめた水のしずく。きりっとした顔で、うしろに小さな波", None),
    ("ab_konjou", "根性", "駅前カップ（3回目の優勝）",
     "小さな金色のメダルの上に、アスファルトのひびから元気に生えた小さな双葉。双葉にがんばっている顔", None),
    ("ab_kiai", "気合い", "駅前カップ（4回目の優勝）",
     "小さな金色のメダルの上に、こぶしを握ったような形の赤い炎。燃えている目", None),
    ("ab_renshou", "連勝ボーナス", "駅前カップ（5回目の優勝）",
     "小さな金色のメダルの上に、小・中・大の3つの星が階段のように並んでいる。いちばん大きい星がにっこり", None),
    ("ab_onpu", "音符のチャーム", "りぼん",
     "シアンの八分音符。音符の旗のところに小さなシアンのリボン結び", None),
    ("ab_fullcombo", "フルコンボ", "りぼん（音符のチャームが進化）",
     "シアンの八分音符のまわりに、小さな音符がいくつも輪になって並び、きらきら光っている", "ab_onpu"),
    ("ab_centerpiece", "センターピース", "るい（るん）",
     "パステルの水色のアイドルのハンドマイク。持ち手に小さな星の飾り", None),
    ("ab_encore", "アンコール", "るい（センターピースが進化）",
     "パステルの水色のアイドルのマイクに、上からスポットライトの光が当たり、まわりに小さな星と紙ふぶき", "ab_centerpiece"),
    ("ab_yomikiri", "読み切り", "井上",
     "大きめの黒縁メガネ（紺色のつる）。片方のレンズに、きらっと光る小さな星", None),
    ("ab_mikiri", "見切り", "井上（読み切りが進化）",
     "大きめの黒縁メガネのフレームが金色になり、両方のレンズが澄んだ宝石のように光っている", "ab_yomikiri"),
    ("ab_heavylove", "ヘビーラブ", "めあ",
     "ピンクのハート。小さな黒い悪魔の角と、こうもりの羽、先がハートの形の細いしっぽ。悪魔っぽいけど、とてもかわいい", None),
    ("ab_heavyheavy", "ヘビーヘビーラブ", "めあ（ヘビーラブが進化）",
     "ピンクのハートが2つ重なって、悪魔の羽が大きくなり、小さな王冠をかぶっている。まわりにピンクの光", "ab_heavylove"),
    ("ab_isshou", "一生のお願い", "なーちゃん（推しのガチャのシークレット）",
     "半分開いたガチャのカプセル（ひまわりの黄色と白）。中から、にっこり顔の黄色い星がのぞいている", None),
    ("ab_champion", "チャンピオンのお願い", "なーちゃん（一生のお願いが進化）",
     "金色になったガチャのカプセルから、小さなチャンピオンベルトを巻いた黄色い星が飛び出している", "ab_isshou"),
]


def charm_prompt(c):
    cid, name, who, motif, base = c
    head = CHARM_EVOLVE if base else (CHARM_SAME if cid != "ab_okawari" else "")
    return head + CHARM_BASE + "\nチャームのモチーフ：" + motif + "。"


def _charm_attach(c):
    if c[4]:
        return "進化する前のチャームの絵（UI/Charms/" + c[4] + ".png）"
    if c[0] == "ab_okawari":
        return None
    return "1個目に作った「おかわり」の絵（UI/Charms/ab_okawari.png）。タッチをそろえるため"


CHARM_GROUPS = [("チャームの絵：GPTで作る・1個目のおかわりを貼ってタッチをそろえる・進化はもとの絵を貼る", [
    screen("charm_" + c[0], c[1] + "（" + c[2] + "）", charm_prompt(c), attach=_charm_attach(c), kind="art",
           note=("最初に作る。これが残り19個の見本になる。" if c[0] == "ab_okawari" else "")
                + "白い背景で作る（取り込みで背景を消す）。ファイル名：UI/Charms/" + c[0] + ".png")
    for c in CHARMS_ART])]
SCREEN_GROUPS = SCREEN_GROUPS + CHARM_GROUPS
assert len(CHARMS_ART) == 20


# たぬきゲーム用の顔（2026-12-13 本人「種類が少ない・形が歪じゃないから簡単・丸い背景があって正円」）。
# 11人。小さい順に並べる（最後がたぬき）。顔の形はふつうのまま、髪型・メガネ・アクセサリーの出っぱりで凸凹を出す
# （同日 本人「そんなに歪めなくていい」）。形はそのまま当たり判定に使う
TANUKI_FACE_BASE = (
    "Using the attached character, draw only this character's head (face and hair only, no neck, no body) as a "
    "game piece for a physics drop-and-merge puzzle game. Same art style as the attached image: clean dark lineart, "
    "flat cel shading, the same colors. Keep the face and head a normal, natural shape. Do not stretch or squash "
    "it. The outline should come from the character's own hairstyle and accessories, so it is not a plain circle: "
    "{shape} Let these parts stick out clearly past the round shape of the head so the outline is bumpy and "
    "uneven. Expression: {face}. Keep the sticking-out parts chunky and rounded: no thin spikes, no loose strands "
    "of hair, no parts floating apart, and no holes or gaps the background shows through, so the outline can be "
    "used as a solid collision shape. No circle, badge or frame behind the head, no shadow, no effects, no text. "
    "Plain white background, the head centered with plenty of empty space around it.")

TANUKI_FACES = [
    ("player", "主人公", "主人公のちびキャラ（player_chibi）",
     "the messy black hair with long bangs makes a few chunky tufts sticking out on top and at the sides.",
     "a goofy, wide-open grin; his eyes stay completely hidden by his bangs"),
    ("ribbon", "りぼん", "りぼんのちびキャラ（ribbon_chibi）",
     "the soft, muted violet hair ribbon on one side of the head sticks out as a big bow with its two tails hanging down, the "
     "cyan hair clip sits just above it, and the cyan inner color at the ends of the white bob flares out a little "
     "at the bottom. (Her headphones are around her neck, so leave them out.)",
     "puffed-out cheeks, sulky, eyes looking away"),
    ("mea", "めあ", "めあのちびキャラ（mea_chibi）",
     "the soft pink twin tails stick out to both sides as thick bundles with the ribbon bows on them; keep "
     "the gold heart hair clip.",
     "a cheeky wink with the tongue sticking out"),
    ("inoue", "井上", "井上のちびキャラ（inoue_chibi）",
     "the black bob makes a squarish outline with straight-cut ends at the sides, and the black-rimmed glasses stick "
     "out a little past the sides of the face.",
     "a deadpan, unimpressed stare with flat half-closed eyes"),
    ("run", "るん", "るんのちびキャラ（run_chibi）",
     "the soft pastel mint-green twin tails hang down at both sides as thick bundles; keep the tiny round mole just below "
     "the eye on the left side of the picture.",
     "an idol's sparkly smile that is clearly strained, one eye twitching"),
    ("nana", "なーちゃん", "なーちゃんのちびキャラ（nana_chibi）",
     "the light brown side ponytail sticks out on one side as a big fluffy bundle tied with the big cherry-red scrunchie, "
     "and the single sunflower hair clip makes a small round bump on the outline.",
     "a huge open-mouthed laugh, eyes squeezed shut"),
    ("aki", "あき", "あきのちびキャラ（aki_chibi）",
     "the messy light brown hair makes uneven chunky tufts, and the pen behind his ear sticks out as a short thick nub.",
     "a tired, troubled half-smile"),
    ("shal", "しゃる", "しゃるのちびキャラ（shal_chibi）",
     "the fluffy orange-brown hair makes a bumpy outline of round puffs, and the two colorful hair clips stick out "
     "a little.",
     "excited, eyes wide and sparkling, mouth open as if shouting \"look at this!\""),
    ("fly", "フライ", "フライのちびキャラ（fly_chibi）",
     "the spiky red-brown hair is swept back into a few thick, chunky points sticking out behind the head; keep the "
     "small silver earring.",
     "a cocky toothy grin with one eyebrow raised"),
    ("edgar", "エドガー", "エドガーの立ち絵（edgar_normal）。ちびが無いので立ち絵を貼る",
     "the neon-green mohawk stands up on top as one big chunky fin, the orange-lensed welding goggles sit on the "
     "forehead and stick out a little, and the tiny homemade antenna over one ear sticks out as a short thick nub. "
     "Draw him in a simple chibi style (big head, big eyes, thick lines, flat colors) so he matches the other pieces.",
     "a huge mischievous toothy grin, eyes wide with excitement"),
    ("wafuwafu", "ワフワフさん（たぬき）", "ワフワフさんのちびキャラ（wafuwafu_chibi）",
     "the head of the shabby tanuki mascot costume, the biggest piece: the two round ears stick up on top, and the "
     "cheek fur puffs out a little at both sides; keep the dull, matted fur and a small mended patch. It is a "
     "costume head, so the face does not change.",
     "the same fixed round black eyes and blank costume face as always"),
]

SCREEN_GROUPS = SCREEN_GROUPS + [("たぬきゲームの顔：ちびを貼る・顔だけ・髪型や小物の出っぱりで凸凹・小さい順（最後がたぬき）", [
    screen("tanuki_" + _id, str(_i + 1) + ". " + _name,
           TANUKI_FACE_BASE.format(shape=_shape, face=_face), attach=_attach, kind="art",
           note=("たぬきゲームのコマ（" + str(_i + 1) + "番目に小さい）。丸い地は付けず、この形のまま転がす。"
                 "丸っこくなったら「Let the hair and accessories stick out more past the head.」、細い毛先が出たら"
                 "「Merge the thin strands into chunky rounded lumps.」と送る。"
                 "ファイル名：Characters/" + _id + "/" + _id + "_tanuki.png"))
    for _i, (_id, _name, _attach, _shape, _face) in enumerate(TANUKI_FACES)])]
assert len(TANUKI_FACES) == 11 and TANUKI_FACES[-1][0] == "wafuwafu"

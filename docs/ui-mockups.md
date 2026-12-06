# 画面イメージ（Gemini 用プロンプト）

画面の**方向性を決めるための参考画像**を作るプロンプト。出てきた画像をそのまま使うのではなく、
気に入ったものを見本にして、UI Toolkit（`Assets/UI/`）の配置と見た目を寄せていく。

> 絵の方向性（キャラ・背景）は [art-direction.md](art-direction.md)。こちらは画面の枠組み（UI）の話。
>
> **新しい版は [art-direction.md](art-direction.md) の「画面イメージ」**（タイトル・日常・バトルなど33枚分。スマホ側のセッションで作成）。
> このファイルは最初の版で、会話画面まわりのプロンプトの参考に残してある。舞台の名前（商店街など）は古い。

## 手順

1. 下の「共通の指定」は各プロンプトに入れてある。そのまま貼って送ればよい
2. **りぼんの立ち絵（見本）と、背景を1枚**いっしょに貼ると、絵柄が揃ったイメージになりやすい
   （まだ無ければ貼らなくてよい）
3. 同じプロンプトで2〜3回出して、方向の違うものを見比べる
4. 気に入った画像を `docs/mockups/` に入れる（ファイル名は自由。例: `dialogue_a.png`）。
   「どこが気に入ったか」を一言添えてくれれば、それに合わせて画面を寄せる

## 見るポイント

- **文字は崩れて当然**。読めなくても気にしない。見るのは配置・形・色・雰囲気
- テキスト枠や選択肢の**形**（角丸・斜め・吹き出し・帯）
- 画面のどこに何があるか（日付、ステータス、メニューボタン）
- 立ち絵の大きさと位置、テキスト枠との重なり方
- 夏らしさ・重い話との両立（明るすぎると重い場面で浮く）

## 共通の指定

全プロンプトの先頭に入っている部分:

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. The game is a summer-vacation romance adventure about rock-paper-scissors battles. Clean, modern, readable game UI with a summer feeling: clear sky blue and cyan as the main accent colors, with white and deep navy. Flat design with soft rounded shapes, subtle translucency, and thin outlines. Use short placeholder Japanese-looking text or simple gray lines where text would go. No logos, no watermarks.
```

---

## 1. 会話画面

いちばん長く見る画面。**A（画面下に枠）が普通の形**で、今の仮組みもこの形。

### A. 画面下にテキスト枠（ADV 型）

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. The game is a summer-vacation romance adventure about rock-paper-scissors battles. Clean, modern, readable game UI with a summer feeling: clear sky blue and cyan as the main accent colors, with white and deep navy. Flat design with soft rounded shapes, subtle translucency, and thin outlines. Use short placeholder Japanese-looking text or simple gray lines where text would go. No logos, no watermarks.

Screen: the conversation screen. A Japanese shopping street on a summer afternoon fills the background. An anime girl character stands in the center, shown from the thighs up. A wide, semi-transparent dialogue box sits along the bottom of the screen with two to three lines of text, and a small name tag attached to its top-left corner. A small blinking arrow at the bottom-right of the box. In the top-right corner, a few small, unobtrusive icon buttons (log, auto, skip, menu).
```

### B. 選択肢が出ているところ

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. The game is a summer-vacation romance adventure about rock-paper-scissors battles. Clean, modern, readable game UI with a summer feeling: clear sky blue and cyan as the main accent colors, with white and deep navy. Flat design with soft rounded shapes, subtle translucency, and thin outlines. Use short placeholder Japanese-looking text or simple gray lines where text would go. No logos, no watermarks.

Screen: the conversation screen at a choice. An arcade interior at night is the background, and an anime girl character stands in the center. Three wide choice buttons are stacked in the middle of the screen, each with one short line of text; one of them is highlighted as if the mouse is over it. The dialogue box at the bottom shows the question that led to the choice.
```

### C. 重い場面（同じ画面を夜・雨の色で）

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. Same conversation screen layout as before: a semi-transparent dialogue box along the bottom with a name tag, and an anime character in the center. This time it is a serious, emotional scene: a quiet riverbank at night in the rain, with cold blue tones. The UI keeps the same shapes but looks calmer and more muted, so it does not feel too cheerful for the mood. No logos, no watermarks.
```

### D. 主人公のセリフ（顔アイコン）

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. The game is a summer-vacation romance adventure about rock-paper-scissors battles. Clean, modern, readable game UI with a summer feeling: clear sky blue and cyan as the main accent colors, with white and deep navy. Flat design with soft rounded shapes, subtle translucency, and thin outlines. Use short placeholder Japanese-looking text or simple gray lines where text would go. No logos, no watermarks.

Screen: the conversation screen while the main character (a young male university student) is speaking. He is not shown standing; instead, a small round face icon of him appears at the left end of the dialogue box at the bottom. The girl he is talking to still stands in the center of the screen.
```

---

## 2. ぶらつき画面（行き先を選ぶ）

毎ターン見る画面。**エリア → 行き先の2段**で選ぶ。地図にするかリストにするかで印象が大きく変わるので、両方出して比べる。

### A. 町の地図から選ぶ

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. The game is a summer-vacation romance adventure about rock-paper-scissors battles. Clean, modern, readable game UI with a summer feeling: clear sky blue and cyan as the main accent colors, with white and deep navy. Flat design with soft rounded shapes, subtle translucency, and thin outlines. Use short placeholder Japanese-looking text or simple gray lines where text would go. No logos, no watermarks.

Screen: the "where to go today" screen. An illustrated, stylized map of a small Japanese town fills the screen: a train station plaza, a shopping street, a nightlife district, a riverbank, and a mountain pass, each marked with a large round pin and a short label. Small character face icons appear next to some pins to show who might be there. At the top-left, a calendar-style panel shows the day number out of 60 and whether it is daytime or night (sun or moon icon). At the bottom, a row of buttons: status, deck, save, and menu.
```

### B. リストから選ぶ

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. The game is a summer-vacation romance adventure about rock-paper-scissors battles. Clean, modern, readable game UI with a summer feeling: clear sky blue and cyan as the main accent colors, with white and deep navy. Flat design with soft rounded shapes, subtle translucency, and thin outlines. Use short placeholder Japanese-looking text or simple gray lines where text would go. No logos, no watermarks.

Screen: the "where to go today" screen. A summer town scene is the background, slightly blurred. On the right side, a vertical list of five large destination cards, each with a small thumbnail image of the place, its name, and a small icon showing what you can gain there (a fist, a heart, or a star). At the top-left, a calendar-style panel shows the day number out of 60 and whether it is daytime or night (sun or moon icon). The main character's small face icon and level appear at the bottom-left.
```

---

## 3. ステータス画面

グー・チョキ・パーの3つの手それぞれに、レベル・攻撃力・会心・速さ（ヘイスト）がある。ほかにコスト上限と、ヒロインの好感度メーター。

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. The game is a summer-vacation romance adventure about rock-paper-scissors battles. Clean, modern, readable game UI with a summer feeling: clear sky blue and cyan as the main accent colors, with white and deep navy. Flat design with soft rounded shapes, subtle translucency, and thin outlines. Use short placeholder Japanese-looking text or simple gray lines where text would go. No logos, no watermarks.

Screen: the character status screen. Three large columns, one each for rock, scissors, and paper, each topped with a big hand icon (a fist, a V sign, an open palm) in its own color (red, yellow, and blue). Each column shows a level number and three horizontal stat bars (attack, critical, speed). Below the columns, a bar showing deck cost capacity. On the right side, a narrow panel with small heart-shaped affection meters next to small face icons of several girls.
```

---

## 4. バトル画面

**この画面だけ2〜3頭身のちびキャラ**で、背景はぼかして集中線や色の帯（[art-direction.md](art-direction.md)）。
毎ターン「手（グー・チョキ・パー）× ウェポン（メイン・サブ・スペシャル）」を選ぶ。

```
A UI design mockup for an anime-style game on PC, 1920x1080, 16:9 landscape. The game is about dramatic rock-paper-scissors battles. Clean, modern, readable game UI with bold summer colors: cyan, sky blue, and sunflower yellow, with deep navy. Use short placeholder text or simple gray lines where text would go. No logos, no watermarks.

Screen: the battle screen. The background is abstract: a blurred color gradient with dynamic speed lines and diagonal color bands. On the left, a cute chibi character (about 2.5 heads tall) of the player; on the right, a chibi opponent, facing each other. Above each, a long HP bar and a smaller special gauge bar. Along the bottom, a row of nine card-shaped buttons in three groups for rock, scissors, and paper (fist, V sign, and open palm icons), each group having a main, a sub, and a special card; some cards are grayed out with a small cooldown number. A turn counter at the top center.
```

### じゃんけんの決着の瞬間

```
A UI design mockup for an anime-style game on PC, 1920x1080, 16:9 landscape. Same battle screen as before, at the moment the hands are revealed: two giant hand signs (a fist and an open palm) clash in the center of the screen with a bright impact effect, a big "WIN" style burst on one side, and a damage number popping up over the opponent's HP bar. Energetic but clean. No logos, no watermarks.
```

---

## 5. 電話の画面

~~るんのルートで「電話をかける」がある。~~（2026-12-07 に無くした。電話は LIME の電話の見せ方にまとめた）会話画面の上にスマホを重ねる形か、スマホ画面そのものにするか。

```
A UI design mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. The game is a summer-vacation romance adventure. Clean, modern game UI with sky blue and cyan accents. No logos, no watermarks, no real phone brands.

Screen: a phone call scene. A dim bedroom at night is the background, slightly blurred. A large stylized smartphone is shown in the center-left of the screen, displaying an incoming-call style screen with a contact photo of an anime girl with pastel light-blue twin tails, a call timer, and red and green call buttons. The usual semi-transparent dialogue box is at the bottom with her line of dialogue and her name tag.
```

---

## 6. タイトル画面

```
A title screen mockup for an anime-style visual novel game on PC, 1920x1080, 16:9 landscape. A bright summer sky with tall clouds over a small Japanese town, seen from a riverbank. Several anime girls are lined up across the lower half, each striking a rock, scissors, or paper pose. A large playful game logo area in the upper middle (use an abstract shape, not readable text). A short vertical menu at the bottom right with four buttons (start, continue, settings, quit). Energetic and summery. No real logos, no watermarks.
```

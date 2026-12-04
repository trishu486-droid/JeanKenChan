# 引き継ぎメモ（スマホ側のセッション → PC の Unity 側のセッションへ）

ブランチ `claude/sharp-tesla-5cst0n` に、スマホ側のセッションで入れた変更のまとめ。
Unity 側で作業を始める前、または区切りのいいところで、まずこれを読む。

## 取り込み方

1. 今の作業をコミットする
2. `git pull`（または `git fetch origin claude/sharp-tesla-5cst0n && git merge FETCH_HEAD`）で取り込む
3. ぶつかった箇所は**両方の変更を残す**形で直す。リモート側の変更は、データ（JSON）、Core のコード、テスト、資料が中心
4. `dotnet test DevTools/CoreTests/CoreTests.csproj` を回して、全部通ることを確かめてからプッシュする

## Unity 側で対応が要ること（チェックリスト）

### 1. 1日の進め方が変わった（いちばん大事）

- **1日1行動**になった（60日＝60行動）。昼・夜の2行動制はやめた
- 1日は必ずこの順に進める。順番を飛ばすと `InvalidOperationException`

```
var start = session.BeginDay();        // 朝：行動の前のイベント
if (start.Event != null) { 会話・バトルを再生 }
if (!start.SkipsAction)
{
    var choice = session.ChooseArea(areaId);   // 今までどおり
    var result = choice.NeedsSpotChoice ? session.Visit(spotId) : choice.Result;
    会話・バトル・トレーニング結果を再生
}
var end = session.EndDay();            // 夜：行動の後のイベント。ここで日付が進む
if (end.Event != null) { 会話・バトルを再生 }
if (!end.HasNextDay) { 夏休みおわり }
```

- `Visit` はもう日付を進めない。日付は `EndDay` で進む
- `VisitResult.HasNextAction` は使わない（`[Obsolete]`）。代わりに `DayEnd.HasNextDay`
- `GameSession.Phase`（`BeforeAction` / `Action` / `AfterAction` / `Finished`）で、今どの段階かが分かる
- **決勝**は `BeginDay` で起きて、`DayStart.SkipsAction` が true になる（その日は行き先を選ばない）
- 警察の事情聴取（ワフワフさん）も同じく、朝に起きてその日の行動を使い切る
- `DayStart.Event` / `DayEnd.Event` は `VisitResult`。`Place` が null なだけで、会話・バトル・`FinishBattle` は今までと同じ扱い

### 2. バトルのあとの会話

- `FinishBattle` の結果（`BattleFinish`）に `Dialogue` が入ることがある。null でなければ、バトルのあとに再生する
- 今使っているのは、井上に決勝で勝ったあとの告白、宇宙人に勝ったあとの会話

### 3. 昼・夜の表示をなくす

- 日付表示は「8/14（日）」のように日付と曜日だけ。`GameCalendar.ToString()` も「14日目（日）」になった
- `Calendar.Slot` は常に `Day`。昼夜で背景や行き先を切り替える処理があれば外す
- 行き先の「昼だけ」「夜だけ」もなくなった（データから `timeSlots` を消した）

### 4. 名前の変更

| 前 | 今 |
|---|---|
| じゃんけん（この世界の勝負） | **ジャンブレ** |
| じゃけチャン（大会） | **RSPトーナメント** |
| じゃけチャン王者 | **RSPチャンピオン** |
| 駅前じゃんけんカップ | **駅前ジャンブレカップ** |
| ゲームのタイトル | **ジャンブレ！** |
| 舞台の町 | **星見町（ほしみちょう）** |
| 商店街・繁華街（2エリア） | **デンキ街**（1エリアにまとめた） |

- 行き先の id：`shopping_street` と `downtown` は、どちらも **`denkigai`** になった。Unity 側で id を直接書いていたら直す
- 遊びのじゃんけん（めあのじゃんけんチェキなど）と、手や勝敗判定そのものの説明は「じゃんけん」のまま
- コードの名前（`Janken` 名前空間など）とリポジトリ名は変えていない

### 5. 増えたデータ

- **キャラ（話し手）**：`inoue`（井上）、`wafuwafu`（ワフワフさん）、`detective`（刑事）、`clerk`（店員）、`announcer`（実況）
  - 使っている表情：井上 `normal` `cold` `smile` `shy` `surprised` `sad`、ワフワフさん `normal` `cold` `happy` `blank` `sad`
  - 仮画像は `Assets/Art/Characters/` に作ってある（`DevTools/Placeholders/make_placeholders.py`）
- **行き先**：`family_restaurant`（ファミレス。デンキ街の中、井上と出会うと行ける）。仮の背景あり
- **フライ**：ヒロインから外し、**男性のキーマン**（峠の走り屋）にした。峠（`touge`）は最初から行ける。表情 `normal` `smirk` `surprised` `sweat`
- **敵**：`en_inoue`（決勝の井上）
- **イベントの書き方**：`timing`（`"before"` / `"after"`）、`endsDay`、`winDialogueId` / `loseDialogueId`、`weekdays`（起きる曜日）を足した。詳しくは [data-format.md](data-format.md)

### 6. 本物の絵が入った（通常立ち絵と背景）

- **キャラの通常立ち絵**（背景を透明にした PNG、1696×2528）：`Assets/Art/Characters/<id>/<id>_normal.png`
  - ribbon, mea, run, nana, inoue, aki, champion, shal, fly, yankee, player（主人公）, alien, wafuwafu
  - 表情差分（`_smile` など）は、りぼんとめあは本物に差し替え済み、るんも本物に差し替え済み（井上も表情9つとちびキャラ `inoue_chibi.png` が本物。専用は `inoue_cold.png`（見透かす）。メガネを外した姿 `inoue_noglasses.png` もある。なーちゃんは真剣以外の表情と専用の `nana_tearsmile.png`（泣き笑い）、ちびキャラ `nana_chibi.png` が本物。るいも5枚すべて本物。ちびキャラ `run_chibi.png` もあり。泣きぼくろが涙の形になっていた5枚は、丸い点に描き直し済み。るん専用は `run_holding.png`（こらえた笑顔））（`ribbon_tired.png` だけまだ仮画像。めあは専用の `mea_forced.png`（作り笑い）とちびキャラ `mea_chibi.png` もある）。アキ・フライ・シャル・ワフワフさん（`happy` 子ども向け、`cold` 大人向け、`blank` 洗脳、`sad` 中の人）の差分も本物。ちびキャラは主人公・フライ・チャンピオン・宇宙人・ヤンキーも本物。ほかのキャラはまだ仮画像のまま。全員同じ大きさの画像なので、並べたときの縮尺は揃っている
  - りぼんの追加画像：`ribbon_chibi.png`（バトル画面用のちびキャラ）、`ribbon_staff_normal.png`（ゲーセン店員の服。服の切り替えの仕組みはまだ無いので、今は使わなくてよい）
- **表情差分を作るのは主要キャラだけ**（ヒロイン5人は9つ（通常と合わせて10パターン）、あき4つ、フライ・しゃる3つ、るい4つ）。主人公は全身の立ち絵がほぼ出ないので、通常・後ろ姿・ちびキャラだけ。ほかのキャラは通常の1枚だけ
- **会話で指定された表情の画像が無いときは、`<id>_normal.png` を出す**ように作っておく（脇役の `calm` や `cold` などはこれで済ませる）
- **背景**（2000×1116 前後）：`Assets/Art/Backgrounds/<id>.png`
  - 行き先と同じ名前：`denkigai`（昼）、`maid_cafe`、`street_square`、`touge`
  - 新しく増えた名前：`room`（主人公の部屋・日常画面）、`denkigai_night`（デンキ街の夜）、`denkigai_alley`（裏路地。ライブハウスの入口）
  - ほかの行き先はまだ仮画像
- 元の画像は `Art/Source/`、画面イメージ（タイトル・バトルの見た目の参考）は `Art/Concept/`。どちらも Unity の外に置いてある

### 7. 特殊能力（新しい仕組み）

- デッキに**1つだけ**、コストを払って装備するパッシブ能力。コストはウェポンと同じ上限から払う
  - データ：`abilities.json`（`AbilityDef`）。装備：`Deck.Ability`（`Deck.TotalCost` に含まれる）
  - 進行状況：持っているもの `GameProgress.OwnedAbilityIds`、装備中 `GameProgress.EquippedAbilityId`（セーブされる）
  - おまかせ編成：`DeckBuilder.BuildWithinCost(weapons, capacity, ownedAbilities)` で、入る中でいちばん強いものを付ける
- 手に入ったものは `VisitResult.UnlockedAbilities` / `BattleFinish.UnlockedAbilities` に入る。**UI で通知を出す**
- **デッキ編成画面に「特殊能力」の枠を1つ足す**。選んだら `EquippedAbilityId` に入れる
- バトル中の発動は `BattleEngine` がやる（ログに「〇〇の特殊能力「倍返し」！」と出る）。発動したターンは `TurnResult.PlayerAbilityActivated` などが立ち、バトル画面がカットインを出す
- 彼女の特典は「技」から特殊能力に変わった（`wp_pa_fullcombo` などの技は削除）

### 8. 曲（BGM）を鳴らす（新しい仕組み）

- 曲は `Assets/Audio/Music/<id>.mp3`。id はプロンプト集（`docs/art-direction.md` の「曲（BGM）」）の曲の id。今は6曲だけで、あとから増える
- 絵の `ArtLibrary` と同じやり方で、フォルダの曲を id で引ける一覧を自動で作る（曲を足すだけで使えるように）
- 曲が無い id を頼まれたら、エラーにせず今の曲をそのまま流す（無音にもしない）
- 同じ曲なら流し直さない。違う曲に変わるときは短くフェード。曲はまるごとループ
- 今ある曲の割り当て：
  - タイトル画面 `title`、メニュー画面 `menu`、名前入力 `name_entry`
  - 1日の始まり（部屋で行き先を選ぶ）`daily_morning`、1日の終わり（夜のふりかえり）`daily_night`
  - 決勝前の残り3日の日常 `summer_end`（`daily_morning` の代わり）
- 設定画面に音量があれば、BGM の音量につなぐ

### 9. プロローグの場面転換（新しい仕組み）

- 会話のノードに `background`（背景のID）が付いたら、**そのノードから背景を切り替える**。書いていなければ前の背景のまま。切り替えは短い暗転かクロスフェード
- `dlg_prologue` は、雨の場面（`prologue_rain`）→ デンキ街（`denkigai`）と切り替わる。雨の絵はイベントCGで、できたら `Art/Backgrounds/prologue_rain.png` に置く（それまでは仮画像）
- 元カノ（`ex_girlfriend`）は**立ち絵を出さない**。名前の欄だけ出して、文字を流す
- `ev_tutorial_yankee` と `dlg_tutorial_yankee` は消した。プロローグの会話の最後にヤンキーに絡まれて、`ev_prologue` のバトル（`en_yankee`）がそのまま始まる

### 10. アーツ・チャーム・ジャケッチ（言葉の置き換えと、付け替えの流れ）

詳しくは [decisions.md](decisions.md) の「アーツ・チャーム・ジャケッチ（2026-12-04）」と「ジャケッチでアーツをセットする流れ」、[game-design.md](game-design.md) の「アーツ（技）」。

**画面に出す言葉だけ変える。id・JSON・クラス名は今のまま**（`weapons.json` / `wp_*` / `abilities.json` / `ab_*` / `DeckBuilder` など）。

| 前の言葉 | 新しい言葉 |
|---|---|
| ウェポン | アーツ（枠ごとに **メインアーツ / サブアーツ / スペシャルアーツ**） |
| デッキ、デッキ編成 | **ジャケッチ**（正式名はジャンケンウォッチ。みんな略してジャケッチと呼ぶ） |
| 特殊能力 | **チャーム** |
| コスト | **メモリ**（「メモリ 46 / 48」。上限を超えたら「メモリ不足」） |

- お知らせの文
  - アーツを手に入れたとき：「〇〇 を覚えた！」。イベントでもらう分は「アーツチップをもらった！ → ジャケッチにかざした → 〇〇 を覚えた！」の形（チップは**その場で使う**。持ち物には残らない）
  - 特殊能力を手に入れたとき：「チャーム『〇〇』を手に入れた！」
- ジャケッチでアーツをセットする流れ（見本：`docs/mockups/jakecchi_flow.png`、時計の見た目：`docs/mockups/jakecchi.png`）
  1. 手を選ぶ（赤＝グー、黄＝チョキ、青＝パー）
  2. その手の3つの枠（メイン・サブ・スペシャル）が出る → 枠を選ぶ
  3. 覚えたアーツが縦スクロールの一覧で出る。選ぶとセットされる。各行の右に「詳細」ボタン
  4. 詳細では威力・メモリ・効果・覚え方を見せて、そこからもセットできる
  - メモリの上限を超えるアーツは暗くして「メモリ不足」。まだ覚えていないアーツは一覧に出さない
  - 操作：クリック・ホイール、キーなら ↑↓ で選ぶ、Enter でセット、→ で詳細、Esc で戻る
  - チャームは1つだけ付けられる。今の「特殊能力を選ぶ」がそのまま「チャームを付ける」になる
- 行き先メニューの「特殊能力を選ぶ」は「ジャケッチ」にまとめる（アーツの付け替えとチャームの付け替えを同じ画面から）
- **見た目は仮でいい**。1920x1080 の本番レイアウトは後で決める。今は流れと言葉が合っていれば OK
- Core 側の変更は今回なし。アーツチップ＝今のイベントでのウェポン入手、スペシャルチャーム＝今のヒロインの特殊能力、として扱う

## 物語で決まったこと（要約）

詳しくは [decisions.md](decisions.md) と [heroines.md](heroines.md)。

- **井上**：本音の場面で主人公の話を聞き、主人公に知られないままジャンブレに向き合うと決める。条件（好感度60以上、BADでない、他の子と付き合っていない）を満たすと、**決勝の相手が王者ではなく井上**になる。勝つと彼女
- **フライの「イベント流れ星」**：峠の2回目で「毎週土曜の夜に山が光る」と聞く → 土曜に行くと光から全力で逃げる → 次の土曜に山の上で UFO を見る。ここからワフワフさんの洗脳が始まる
- **ワフワフさん**：たぬきの着ぐるみが好きで、子ども好きなだけのおじさん。宇宙人に洗脳されて部品を盗み、逮捕される。UFO を見て、事情聴取で「調べる」を選び、郊外で手がかりを見つけた周だけ、59日目に**宇宙人（裏ボス）**が来る。勝つと、60日目の夜に釈放されたワフワフさんが子どもたちのところに戻る後日談
- **るん**：ライブで正体が明かされる → 電話に出なくなる → かけ続けると外で再会 → 引退ライブのあと恋人に（前回から変わらず）
- **バランス**：1日1行動に合わせて伸びを調整済み。ハイブリッドがいちばん強い（決勝の勝率は約62%）が、差は小さめ。[balance.md](balance.md)

## 見た目の方針（UI を作るとき）

- 主人公は**長い前髪で目が隠れている**（目は見せない）。立ち絵もある
- 絵柄は今どきのギャルゲー風。りぼんの立ち絵が全員の見本
- **日常画面**は主人公の部屋。朝に「今日は何をするか」を決める。行き先は道路の案内標識、日付は日めくり、カーソルはじゃんけんの手
- 夜は「1日の終わり（今日のふりかえり）」の画面
- **バトル**は格闘ゲーム風（大きな HP バー、ちびキャラ同士）。決勝はテレビのスポーツ中継風
- 画面イメージのプロンプト集：https://claude.ai/artifact/94nr9hyeGnWyTRoE9xJ8Rf （元データは `DevTools/ArtPrompts/`、生成物は [art-direction.md](art-direction.md)）
- Gemini で作った画面は**見た目の参考**。実際の UI は Unity で組む。パーツ（看板ボタン、日めくり、手のカーソル、HP バーの枠など）は別に用意する

## Unity 側の対応状況（2026-12-03、PC 側のセッション）

上のチェックリストは全部 Unity 側に入れた。画面がまだ無いものは、仮の1日進行（`Game/Flow/DayLoop.cs`）で通るようにしてある。詳しくは [decisions.md](decisions.md) の「仮の1日進行」。

1. 1日の進め方：`BeginDay` → `ChooseArea` / `Visit` → `EndDay` の順で回す仮の進行を作った。決勝など `SkipsAction` の日は行き先を選ばない
2. バトルのあとの会話：`BattleFinish.Dialogue` を、勝ち負けのお知らせのあとに流す
3. 昼・夜の表示：出していない。日付は「8/1（月）　あと59日」（`GameCalendar.DateLabel` を足した。1日目＝8/1）
4. 名前と id：Unity 側で `shopping_street` を直接書いていたところ（会話の試し用の起動役）は、仮の1日進行に置き換えて消した
5. 増えたデータ：新しいキャラ・行き先の絵を絵の一覧（`ArtLibrary`）に取り込んだ（立ち絵 67 枚、背景 20 枚）
6. 本物の絵：全身の立ち絵に合わせて、会話画面の立ち絵の位置と大きさ、主人公の顔アイコンの切り抜きを直した
7. 特殊能力：手に入れたらお知らせを出す。デッキ編成画面の代わりに、行き先メニューの「特殊能力を選ぶ」で付け替えられる。バトル画面に装備中の特殊能力と、発動のログを出す
8. 曲（BGM）：曲の一覧（`Assets/Audio/MusicLibrary.asset`）を自動で作り、`MusicPlayer` で流す。仮の1日進行で朝 `daily_morning`（決勝の3日前から `summer_end`）、夜 `daily_night` が鳴る。タイトル・メニュー・名前入力・設定の画面はまだ無いので、`title` `menu` `name_entry` と音量はつなぎ先待ち（`MusicPlayer.Volume` は用意済み）。詳しくは decisions.md の「曲（BGM）の鳴らし方」
9. バトル画面（2026-12-04）：マンガ・ステッカー風の見た目、選ぶと次が開くメニュー、効果の札（マウスを乗せると説明）、ステータス・バトルログ・逃げるを入れた。フォント（Dela Gothic One / M PLUS Rounded 1c）は `Assets/Fonts/` に同梱し、会話画面なども同じフォントにした。演出（手のぶつかり、ダメージの数字、特殊能力のカットイン、派手なスペシャルのカットイン、K.O.）も入れた。勝負は技を選んで Enter かダブルクリック。メニューの手のアイコンは落ち着いたもの（色の丸＋線画）。詳しくは decisions.md の「バトル画面の見た目と操作」「バトル画面の演出」。**効果音はまだ**

## まだ決めていないこと

- **体力**のような仕組みを入れるか（今はハイブリッドとトレーニング一筋がほぼ同じ強さ）

- **体力**のような仕組み（同じことばかりだと伸びが落ちる）を入れて、ハイブリッドの強さをはっきりさせるか
- 一周で彼女は1人だけのルールを、井上以外でどう守るか（本命の仕組み）
- 負けたときの「あきの反省会」とデスペナ
- RSPチャンピオンと宇宙人の見た目（プロンプトは仮）
- 「読み切り」の本来の効果（次の相手の手が分かる）を作るか
- めあ・なーちゃんのルートの続き、宣言じゃんけんなどの新しい戦い方

## 確かめるコマンド

```bash
dotnet test DevTools/CoreTests/CoreTests.csproj
```

```bash
dotnet run --project DevTools/Prototype
```

```bash
dotnet run --project DevTools/Prototype -- --playstyle all --summers 40
```

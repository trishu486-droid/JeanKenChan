# データの書き方

固定データは `Assets/StreamingAssets/Data/` に置く。すべて UTF-8。
読み込み時に書式と ID の相互参照を検証し、不備があれば**どのファイルのどの項目か**を示して止まる。

テストで検証されるので、書き換えたら次を実行する:

```bash
dotnet test DevTools/CoreTests/CoreTests.csproj
```

## weapons.json

```json
{
  "id": "wp_gu_jab",
  "hand": "gu",
  "slot": "main",
  "name": "ジャブ",
  "cost": 2,
  "power": 10,
  "cooldown": 0,
  "gaugeCost": 0,
  "effects": [],
  "obtain": { "type": "levelUp", "hand": "gu", "level": 1 }
}
```

| 項目 | 必須 | 内容 |
|---|---|---|
| `id` | ○ | 一意なID |
| `hand` | ○ | `gu` / `choki` / `pa` |
| `slot` | ○ | `main` / `sub` / `special` |
| `name` | ○ | 表示名 |
| `cost` | | デッキのコスト（0以上） |
| `power` | | 素の威力 |
| `cooldown` | sub は○ | 再使用までのターン数（sub は1以上） |
| `gaugeCost` | | special の消費ゲージ。0 なら上限（100）扱い |
| `effects` | | 下記 |
| `obtain` | | `type`: `initial`（最初から）/ `levelUp` / `event` / `none`、`hand`・`level`・`eventId`。**省くと `none`（入手しない）** |

### effects（勝ったときだけ発動）

```json
{ "type": "attackBuff", "amount": 5, "duration": 2 }
{ "type": "sealHand", "duration": 1, "targetHand": "choki" }
{ "type": "gaugeGain", "amount": 20 }
{ "type": "heal", "amount": 15 }
```

`sealHand` で `targetHand` を省くと、**相手がそのターンに出した手**を封じる。

## events.json

```json
{
  "id": "ev_heroine1_meet",
  "type": "romance",
  "heroine": "heroine1",
  "place": "convenience_store",
  "dayMin": 3,
  "dayMax": 20,
  "conditions": { "flagsRequired": [], "flagsForbidden": ["met_heroine1"], "affectionMin": null },
  "priority": 10,
  "dialogueId": "dlg_heroine1_meet",
  "battle": null,
  "repeatable": false,
  "effects": {
    "setFlags": ["met_heroine1"],
    "clearFlags": [],
    "unlockAffectionMeter": "heroine1",
    "affection": { "heroine1": 5 },
    "grantWeapons": []
  }
}
```

- `place` を省く（または `null`）と**どの場所でも**発生しうる（プロローグ・夏祭り・宇宙人などの固定イベント向け）
- `timing` は起きるタイミング。省くと行動の中（その場所を選んだとき）。`"before"` なら行動の前（朝）、`"after"` なら行動の後（夜）。行動の前後のイベントには `place` を書けない
- `timing` が `"date"` は**デートのイベント**（下の「dates.json」）。`heroine` が要る。`place` を省くと**誘ったとき**（電話の場面）に起き、書くと**その行き先でデートしたとき**に起きる。`place` はその子の `dates.json` の行き先に無いと読み込みでエラー
- `weekdays` は起きる曜日（`"mon"` 〜 `"sun"` の配列）。省くとどの曜日でも。1日目は月曜
- `everyDays` は何日おきに起きるか。省くと（1なら）毎日。`3` なら `dayMin` の日から数えて3日に1回（`dayMin`、`dayMin`+3、…の日）だけ起きる。同じ場所のくり返しイベント（野良試合）の合間に、ときどき別の会話をはさむのに使う（駅前広場のしゃる）
- `endsDay: true` は `"before"` のイベントだけに書ける。その日の行動を使い切り、行き先は選ばない（決勝など）
- `followUpBattle` は朝または行き先での会話に続く対戦イベントのID。会話を最後まで進めてから `GameSession.StartFollowUpBattle(result)` を呼び、選択後の条件に合う場合だけ、その場で返された対戦を行う。対戦は一度きりで、追加の行動や夜の枠を使わない。以前の記録で対戦だけ残っている場合は従来の timing でも拾う。
- `winFollowUpBattle`（2026-12-18）は、そのイベントのバトルに**勝ったら**、勝ったあとの会話に続けて起こす対戦イベントのID。`FinishBattle` の結果の `FollowUp` に、もう起こしたイベント（会話 → バトル → 勝ち負けの会話）が入る。日付・時間帯・場所は見ず、フラグの条件だけ見る。59日目の夜の峠（小山 → 宇宙人）で使う
- `timeSlot`（昼夜）は昼夜の2行動制の名残。1日1行動の標準では書かない
- `affectionMin` を使うときは `heroine` も必要
- `unlockAffectionMeter` は好感度画面にその子を出す。書かなくても、**好感度が上がったときにメーターは開く**（2026-12-07）。開くのは攻略対象の5人（`GameRules.HeroineIds`）だけ。好感度が上がる前から画面に出したいときだけ書く。**今は使わない**（2026-12-13、本人「好感度が初めて上がったときに追加されればいい」。「好感度に〇〇が追加されました」のお知らせも出さない）
- 好感度画面の名前は `characters.json` の名前、顔は `{id}_smile` の立ち絵。好感度が上がる子は `characters.json` にも入れる
- 同じ条件が重なったときは `priority` の大きい順、同値なら ID 順（＝結果が再現する）
- `byAffection: true`（`heroine` が要る）は、`priority` が同じ候補どうしを、その子の好感度が高い順に並べる。夏祭りのように「好感度がいちばん高い子と行く」場面に使う（2026-12-11）
- `repeatable` が `false`（既定）なら一度だけ。くり返し起こしたい恋愛イベントなどは `true`
- `battle` に `enemies.json` のIDを書くと、会話のあとにそのバトルが始まる
- `battles`（配列）は**連戦**。並んだ順に戦い、負けたらそこで終わる（大会）
- `battlePool`（配列）は、この中から**1人がランダムに**相手になる（野良試合）。`battle`/`battles` とは同時に使えない
- `dialoguePool`（配列）は、この中から**1つがランダムに**流れる会話（くり返す撮影の会話など）。`dialogueId` とは同時に使えない
- `battleMusic` はバトルの曲の id（`battle_cup`・`battle_finals`・`battle_inoue`・`battle_alien` など）。省くと野良試合の曲 `battle_normal`。バトルのあるイベントにだけ書ける
- `battleGuide`（配列）は**チュートリアルのバトルの案内**。1つが1ターン分（上から1ターン目・2ターン目…）。`enemyHand`（`gu`/`choki`/`pa`。そのターンに相手が出す手）、`text`（案内の一言。省くと「パーを出してみろ！」のように勧める手で出る）、`speaker`（言う人の `characters.json` の id。省くと `aki`）。勧める手は相手の手に勝つ手で、案内のターンはその手のメインアーツしか選べない。バトルのあるイベントにだけ書け、連戦では最初の試合だけ。例：`"battleGuide": [ { "enemyHand": "gu", "text": "パーで返せ！" }, { "enemyHand": "choki" } ]`
- `onWin` / `onLose` は、バトルに勝ったとき（連戦は全勝したとき）／負けたときの効果。中身は `effects` と同じ形
- `winDialogueId` / `loseDialogueId` は、バトルに勝ったあと／負けたあとに再生する会話。バトルのあるイベントにだけ書ける
- `effects` / `onWin` / `onLose` の `train` は、経験値・ステータスのごほうび。経験値が溜まればレベルも上がる
  - オブジェクト1つでも、その配列でもよい
  - `hand` を省くと**3つの手すべて**、`gu`/`choki`/`pa` ならその手、`top` なら**そのバトルでいちばん多く勝った手**（`onWin`/`onLose` だけで使える。1回も勝っていなければ入らない）

```json
"battlePool": ["en_street_kid", "en_street_salaryman", "en_street_obachan"],
"onWin": { "train": [ { "exp": 1, "haste": 1 }, { "hand": "top", "attack": 1, "exp": 2 } ] },
"onLose": { "train": [ { "hand": "top", "exp": 1 } ] }
```

```json
"effects": { "train": { "hand": "pa", "exp": 4, "attack": 2, "haste": 2 } }
```

## abilities.json（特殊能力）

```json
{ "id": "ab_kiai", "name": "気合い", "description": "あいこの次のターンに勝つと、威力 +40%。",
  "cost": 3, "trigger": "afterDraw", "percent": 40,
  "obtain": { "type": "event", "eventId": "ev_street_cup_4" } }
```

| `trigger` | 中身 | 使う数値 |
|---|---|---|
| `drawHeal` | あいこのとき HP 回復 | `amount` |
| `drawGauge` | あいこのときゲージ増加 | `amount` |
| `comeback` | 負けた次のターンに勝つと威力アップ | `percent` |
| `afterDraw` | あいこの次のターンに勝つと威力アップ（`amount: 1` でクリティカル確定） | `percent`, `amount` |
| `firstStrike` | 1ターン目に勝つと威力アップ | `percent` |
| `lowHpPower` | HP が `amount`% 以下のとき威力アップ | `amount`, `percent` |
| `streak` | 連勝するたびに威力アップ（最大 `max`%） | `percent`, `max` |
| `criticalUp` | クリティカル率アップ | `amount` |
| `winHeal` | 勝つと HP 回復（`amount` ＋ 与えたダメージの `percent`%） | `amount`, `percent` |
| `loseGuard` | 負けたときのダメージを減らす | `percent` |
| `startGauge` | ゲージが溜まった状態で始まる | `amount` |
| `lastStand` | 1バトルに1回、倒れずに HP 1 で耐え、最大 HP の `percent`% まで回復 | `percent` |
| `randomCharms` | バトルの最初に、ほかのチャームからランダムに `amount` 個（1〜5。効果の種類はかぶらない）が上乗せで発動する（決勝の井上「チャンピオン」。2026-12-19） | `amount` |

- `obtain` はウェポンと同じ（`initial` / `levelUp`（`hand` と `level`）/ `event` / `none`）
- `extraSpecialSlots`（任意、0〜2）：付けていると、スペシャルアーツをこの数だけ多くセットできる（ふつうは1つだけ。2026-12-07）。どの `trigger` のチャームにも付けられる。メモリはチャームの `cost` とスペシャルアーツの分を両方払う。今これを持つチャームはまだ無い
- `enemies.json` の `deck` のスペシャルアーツも1つまで（`ability` のチャームに `extraSpecialSlots` があればその分まで）。超えていると読み込みでエラー
- イベントの効果 `grantAbilities`（配列）で手に入る。`enemies.json` の `ability` で対戦相手にも付けられる
- `randomCharms` のチャームは、`GameDatabase.BuildEnemyFighter` で上乗せの分を選んで付ける（`Fighter.BonusCharms`。選び方は `RandomCharms.Pick`）。同じ種類の効果が2つ効くことはない。今は対戦相手（`en_inoue`）だけが持つ（`obtain` は `none`）
- `refillAfterSpecial`（任意、0〜100）：スペシャルアーツを撃ったあと、1バトルに1回だけ、ゲージがこの値まで戻る（ログ「〇〇の「…」でゲージが戻った！」。2026-12-11。今は「アンコール」だけ）
- **進化**：イベントや選択肢の効果 `evolveAbilities`（`{ "もと": "進化したあと" }`）で、もとのチャームが消えて進化したほうが手に入る。もとを付けていたら、進化したほうに付け替わる。もとを持っていなくても、進化したほうは手に入る。すでに進化したほうを持っていれば何もしない。結果は `EventOutcome.EvolvedAbilities`（もと → 進化。もとを持っていなかったときは もと が null）。id は読み込みで確かめる（2026-12-11）
- **付けているときだけ進化**：効果に `"evolveOnlyIfEquipped": true` を足すと、もとのチャームを付けているときだけ進化する（決勝の井上。2026-12-12）
- **会話のノードの条件（チャーム）**：`"charmEquipped": "<チャームの id>"` はそのチャームを付けているときだけ出す、`"charmNotEquipped"` は付けていたら飛ばす。イベントの効果は会話より先に入るので、進化したあとの id で書く（決勝の井上は `ab_mikiri`）

```json
"effects": { "evolveAbilities": { "ab_onpu": "ab_fullcombo" } }
```

## places.json

- `gain`：`exp`（鍛える手 `trainsHand` の経験値）・`sideExp`（ほかの手の経験値。`trainsHand` が無ければ3つの手全部。2026-12-07）・`handExp`（手ごとの経験値 `{ "gu": 12, "choki": 4 }`。書くと `trainsHand`・`exp`・`sideExp` より先に使う。いちばん多い手が結果の `Hand`、ほかは `SideResults`。2026-12-10）・`critical`（会心、全体）・`cost`（メモリの上限）。**ジムの行き先では `critical`・`cost` は使わない**（メモリ・会心はレベルアップで上がる。`LevelCurve.CostForLevelUp` など）

ぶらつき先は**エリア → 行き先の2段**。`parent` の無いものがエリア、あるものが行き先。

```json
{ "id": "denkigai", "name": "デンキ街" }
```

```json
{
  "id": "game_center",
  "name": "ゲーセン",
  "parent": "denkigai",
  "requiredFlags": ["met_ribbon"],
  "dayMax": 57,
  "gain": { "haste": 2 }
}
```

| 項目 | 内容 |
|---|---|
| `parent` | 属するエリアのID。省くとエリアになる（2段まで） |
| `timeSlots` | 昼夜の2行動制の名残。1日1行動の標準では書かない |
| `requiredFlags` | 行けるようになるのに必要なフラグ。出会いで行き先を増やすのに使う |
| `forbiddenFlags` | このフラグが1つでも立っていたら行けない（活動休止・閉店など） |
| `dayMin` / `dayMax` | 行ける期間（閉店など） |
| `dateOnly` | `true` なら**デートでしか行けない**場所。普段のお出かけの一覧に出ない |
| `trainsHand` | 鍛えられる手。省くと**3つの手すべて**に `attack` / `critical` / `haste` が入る（経験値は入らない） |
| `gain` | `exp` `attack` `critical` `haste` `cost` |

- イベントの `place` にエリアのIDを書くと、**エリアを選んだ時点**で起きる（出会いなど）
- 行き先のIDを書くと、その行き先を選んだときに起きる
- **誰も立てないフラグを `requiredFlags` に書くと、読み込み時にエラーになる**（永久に行けない行き先を防ぐ）

## dates.json（LIME でデート）

子ごとに1つ。日常画面の「LIME」で子を選ぶ → 電話 → **電話のまま**行き先を選ぶ → 相手のひと言を聞いて電話を切る → イベントか汎用のデート（2026-12-15）。

```json
{
  "heroine": "ribbon",
  "requiredFlags": ["lime_ribbon"],
  "forbiddenFlags": ["ribbon_bad"],
  "callDialogueId": "dlg_ribbon_date_call",
  "callEndDialogueId": "dlg_ribbon_date_call_end",
  "spots": [
    { "place": "game_center", "dialogueId": "dlg_ribbon_date_gc", "affection": 2, "exp": 6 },
    { "place": "riverbank" },
    { "place": "aquarium", "requiredFlags": ["ribbon_charm"], "dayMin": 20 }
  ]
}
```

| 項目 | 内容 |
|---|---|
| `heroine` | 相手の子のキャラID（characters.json）。1人に1つ |
| `requiredFlags` / `forbiddenFlags` | 誘える条件（LIME を交換した、など）／1つでも立っていたら誘えない（BAD のあと、など） |
| `callDialogueId` | 誘う電話の会話。最初のノードに `"call": "その子"` を書く（かける電話として流す）。省くと電話の会話なしで行き先選びへ |
| `callEndDialogueId` | 行き先を選んだあと、電話を切る前に流す会話（相手のひと言。「わかった。あとで。」など）。この会話が終わってから電話を切る。省くと行き先を選んだらすぐ切る |
| `spots` | 行き先の選択肢。並んだ順に出る。**デンキ街の中の店（ゲーセン・アニメショップ・メイドカフェ・ファミレス）は書かず、`denkigai` にまとめる**（2026-12-15。ゲーセンを選んで映画館の話になるのが変だったため） |
| `spots[].place` | places.json のID。**普段行けない場所（`dateOnly`・まだ解放されていない場所）も書ける**。場所の解放条件は見ない |
| `spots[].requiredFlags` / `dayMin` / `dayMax` | この行き先を選べる条件 |
| `spots[].forbiddenFlags` | 1つでも立っていたら選べない（2026-12-17。海のように1回だけの行き先は、行ったら立つフラグを書く） |
| `spots[].affectionMin` | 選ぶのに要る、その子の好感度（2026-12-17。海は60） |
| `spots[].dialogueId` | 汎用のデート（イベントが起きなかったとき）の会話。省くとゲームが決まった一言を出す |
| `spots[].affection` / `exp` | 汎用のデートの好感度と経験値の合計（省くと 2 と 6）。経験値はグー・チョキ・パーに毎回ランダムに分かれる |

- イベントは events.json に `"timing": "date"` で書く（上の events.json）。誘ったときのイベント（`place` なし）→ 行き先のイベント（`place` あり）→ **小さいイベント**（下）→ 汎用のデート、の順に見る
- **デートの小さいイベント**（2026-12-13）：`"type": "dateSub"`、`"timing": "date"`、`heroine` を書く。ルートの話が無い日のデートで、出せるものから1つが選ばれる（`priority` の高いもの → `place` のあるもの → 残りからランダム）。`place` を省くとどの行き先でも出る。DateSubs の台本では、最初の背景がデンキ街の中（ゲーセン・映画館・カラオケ・ファミレス など）なら `place: denkigai`、河原なら `riverbank`、駅前広場なら `street_square` を書く。病室・自分の部屋・図書館など、どこから行ってもおかしくない話は省く。`dayMin`・`dayMax`・`conditions` で時期を合わせる（ルートの山場のあとの話は、そのフラグを `flagsRequired` に書く）。イチャイチャ寄りの話は `conditions.affectionMin: 50`・`priority: 1`（DateSubs の台本では `affmin: 50`・`pri: 1`。2026-12-19 本人決定の3段：ふつう／ちょっとドキッ（好感度50から）／イチャイチャ（山場のあと＋好感度50から））
  - 同じ話は二度出ない。1週間（1〜7日目、8〜14日目…）に4回まで（`GameRules.DateSubPerWeek`）。その週に出しきれなかった分は、次の週へくりこす
  - その子とデートでき、出せる話が1つでもあった週だけ数える。電話に出ない・会えない週や、話の時期が合わない週はくりこさない（セーブの `dateSubWeeks`）
  - 回数が残っていないとき・出せる話が無いときは汎用のデート。小さいイベントでも、汎用のデートと同じ好感度・経験値・体力が入る（イベントの `effects` はその上に足す）
- 条件・`priority`・`repeatable` はほかのイベントと同じ。「たまに起きる」サブのデートイベントの出し方（確率など）は、サブのデートイベントを決めるときにいっしょに決める

## characters.json

会話の話し手（`speaker`）はここのIDで指す。表示名もここから引く。

```json
{ "id": "ribbon", "name": "りぼん", "fullName": "蝶野 結", "romanceable": true }
```

**ここに無い話し手を会話に書くと、読み込み時にエラーになる**（打ち間違い防止）。

主人公（`player`）だけ、バトル前の紹介の二つ名 `"battleTitle"` を持つ（2026-12-19）。キーは得意な手（`gu` / `choki` / `pa`。いちばんレベルが高い手）と、いちばんが2つ以上のときの `even`。

```json
"battleTitle": { "gu": "まっすぐなグー", "choki": "切れ味のチョキ", "pa": "包みこむパー", "even": "すきのない三拍子" }
```

## enemies.json

```json
{
  "id": "en_yankee",
  "name": "ヤンキー",
  "maxHp": 60,
  "hands": { "gu": { "level": 1, "attack": 2, "critical": 5, "haste": 0 } },
  "deck": ["wp_gu_jab", "wp_choki_cut", "wp_pa_push"],
  "strategy": "simple"
}
```

### バトル前の紹介の二つ名（`title`。2026-12-19）

バトルの前に、主人公 → 相手の順で1人ずつ、エフェクトといっしょにステータスを見せる（本人決定：いつもこの形、エンターで飛ばせる、実況の文は無し）。`"title"` は名前の上に小さく出す二つ名。短く（10字くらいまで）。

```json
"title": "駅前の暴れん坊"
```

### バトル中のひとこと（`barks`。2026-12-17）

じゃんけんの結果が出たときなどに、相手の顔とひとことが画面に出る。勝ち・負け・あいこは2回に1回くらい、はじめ・必殺・ピンチ・決着は必ず出る（本人決定）。

```json
"barkCharacter": "yankee",
"barkFaces": { "hurt": "angry", "all": "blank" },
"barks": {
  "start": ["来いよ。"],
  "hit": ["へっ、軽いな。", "どうした。"],
  "special": [{ "text": "これで寝てろ！", "face": "grin" }]
}
```

- `barks` の場面：`start`（はじめ）・`hit`（相手が当てた）・`hurt`（相手が当てられた）・`draw`（あいこ）・`special`（相手のスペシャルが当たった）・`pinch`（相手の HP が3分の1以下になった。1回だけ。書かなければ `hurt`）・`win`（相手が勝った＝主人公の負け）・`lose`（相手が負けた。両者ダウンも）。書いていない場面は何も出ない
- 1つの場面に2〜3個書いておくと、その中から選ぶ（続けて同じのは出ない）。文字列か、`{ "text", "face" }`（その行だけの表情）
- 表情は、行の `face` → `barkFaces` の場面 → `barkFaces` の `all` → 場面の決まり（`Core/Battle/BattleBarks.cs`。たとえば `hurt` は angry → surprised → sweat → troubled）→ `normal` の順に、絵があるものを使う
- `barkCharacter` は顔の絵のキャラ。書かなければ id から `en_` を取ったもの（`en_street_kid` → `street_kid`）。`en_yankee_rival` のように同じ人の別の相手は書く
- 短く（ひと息で言える長さ）。仕組みの言葉（HP、アーツ、経験値など）は使わない

`deck` には `weapons.json` にある ID を書く。3つの手それぞれにメインウェポンを入れる。

## dialogues/*.json

1ファイル1本。ファイル名は中身の `id` に合わせる。

```json
{
  "id": "dlg_heroine1_meet",
  "nodes": [
    { "id": "m1", "speaker": "heroine1", "expression": "normal", "text": "……" },
    { "id": "m2", "text": "どうする？", "choices": [
      { "text": "アイスを譲る", "next": "m3", "effects": { "affection": { "heroine1": 5 } } },
      { "text": "黙って食べる", "next": "m4", "effects": { "affection": { "heroine1": -3 } } }
    ] },
    { "id": "m3", "speaker": "heroine1", "expression": "smile", "text": "……ありがとう。" },
    { "id": "m4", "speaker": "heroine1", "expression": "sad", "text": "……そう。" }
  ]
}
```

- `next` を省くと**定義順で次のノード**へ進み、最後まで行くと会話が終わる
- **分岐して合流しない場合は、終わりのノードに `"end": true` を付ける**。
  付け忘れると次のノードに流れ込み、戻る `next` があると会話が終わらなくなる
  （読み込み時に検出して止めるようにしてある）
- `speaker` を省くとナレーション。**ただし、ナレーションは使わない**（2026-12-10 に決めた。場面の説明は、主人公の独り言やまわりの人のセリフでする）
- `"transition": "dash"`：`background` のあるノードに書くと、背景をちび主人公ダッシュで切り替える（会話の途中で別の場所へ移るとき。2026-12-10）。書かなければフェード
- `"movie": "alien_invasion"`：映像を流すだけのノード（2026-12-19）。会話の窓をしまって `StreamingAssets/Movies/<id>.mp4` を全画面で流し、終わったら（決定キーで飛ばしても）次のノードへ。映像に音は無いので、曲や環境音は止めない。`speaker`・`text`・`notice`・`choices`・`timePass`・`minigame` は書けない。元の映像は `Art/Source/movie/<id>/`、ゲームで使うものだけ `StreamingAssets/Movies/` にコピーする（テストでそろっているか見る）
- `"timePass": true` または `"timePass": "crash"`：その場で時間がたつだけの演出（2026-12-10。2026-12-11 にちびすず＋ロゴに変えた）。背景のまま白い縁の枠が出て、中でジャンブレのロゴにちびすずがからむ。文字列ならすずの動き（`yawn`・`crash`・`pull`・`tail`・`bite`。`TimePassMotions`）、`true` なら画面の方で適当に選ぶ。枠が出たところで `se_scene` が鳴る（`se` は書かなくてよい）。会話の欄は「・・・・」がのびるだけ（ジムと同じ）。`speaker`・`text`・`notice`・`choices` は書けない
- `"notice": true` は**ゲームからのお知らせ**（「りぼんと LIME を交換した」「ロボの顔のカバーを手に入れた」など、仕組みの上の出来事だけ）。かっこ書き・緑の字・ピンポーン（`se_notice`）で出す。`speaker` は書けない。文にかっこは書かない（ゲームが付ける）。チャーム・アーツ・経験値はイベントの効果からゲームが自動で出すので、`notice` には書かない
- 心の声（口に出すと困ること、「これはどうなんだ？」と思うこと）は、話す人のセリフを全角のかっこ「（ ）」でくくる。多用しない。できるだけ表情や「……」で伝える
- 名前の無い声は `speaker` に `kids`（子どもたち）・`crowd`（観客）・`regular`（常連）・`doctor`（医者）・`newscaster`（アナウンサー）・`clerk`（店員）を書く。話しても立ち絵は変わらない（`DialogueStage.IsVoice`）
- `expression` は立ち絵の表情差分ID（絵が決まるまでは好きな名前でよい）
- `"cast": ["aki", "shalu"]`：**立ち絵を2〜3人並べる**（2026-12-13）。左から並べる順に id を書く（最大3人。位置は人数で決まる。大きさは1人のときと同じで、かさなったら話している人が手前）。書いたノードから、その並びになる。書かないノードは直前の並びのまま。`cast` を書かない会話は今までどおり1人（話した人を真ん中）
  - `"mea:casual_smile"` のように「:」のあとに表情を書くと、話す前からその表情（服）で並ぶ
  - 並んでいる人が話すと、その人だけ明るく、ほかの人は少し暗い。主人公・心の声・お知らせ・名前の無い声・電話の相手のときは、全員ふつうの明るさ
  - 表情は、その人が最後に話したときのまま（まだ話していなければ `normal`）。話す人の表情はいつもどおり `expression` で変える
  - 立ち去る人は `cast` から外す（少しずつ薄くなって消え、残った人が新しい位置へ動く）。`"cast": []` で並びをやめて1人ずつに戻る
  - 背景が変わるノードと、電話がかかってきたノードで並びは消える（新しい場面で並べるなら、そのノードにもう一度書く）
  - 並んでいない人（立ち絵のある人）が話すのは書きもれ（テストで止まる）。主人公・名前の無い声・元カノは並べられない
- `jakecchiGuide` を書くと、**そのノードから進めたところでジャケッチが開き**、吹き出しで1つずつ操作してもらう（2026-12-07。チュートリアル用）。全部済んでジャケッチをとじたら、次のノードへ進む。選択肢のあるノードには書けない
  ```json
  { "id": "a7", "speaker": "aki", "text": "じゃあ、実際にジャケッチを開いてみろ。", "jakecchiGuide": [
    { "task": "charm", "id": "ab_okawari", "text": "まずはさっき渡したチャームを付けてみろ！" },
    { "task": "art", "id": "wp_gu_jab", "selectText": "ジャブを選んで、決定だ。", "doneText": "よし、これでOKだ！" },
    { "task": "close" }
  ] }
  ```
  - `task`（要る）：`charm` チャームを付ける／`art` アーツをセットする（`hand`：`gu`・`choki`・`pa`、省くと `gu`。`slot`：`main`・`sub`・`special`、省くと `main`。この2つは `art` にだけ書ける）／`close` とじる
  - `id`（2026-12-08）：選んでほしいチャーム・アーツの id。`art` なら手と枠はそのアーツから決まる（`hand`・`slot` は書かなくてよい。書いたら合っていないと読み込みでエラー）。省くと、その枠に入るものなら何でも済む。無い id は読み込みでエラー
  - 1歩は「手のタブ（ちがうときだけ）→ 枠 → 一覧で選んで決定 → これでOKだ！（決定キーかクリックで次へ）」と進み、そのときにやること以外は受けつけない（2026-12-08。くわしくは decisions.md の「ジャケッチの案内の見せ方」）
  - `text`：その歩の最初の一言（手のタブか枠を選んでもらうところ。`close` ならとじるところ）。`selectText`：一覧で選んでもらうところの一言。`doneText`：済んだところの一言。`close` には `text` と `speaker` しか書けない
  - 省いたときの一言：「上の『グー』のタブを選んでくれ。」「左の『チャーム』の枠を選んでくれ。」「一覧から『おかわり』を選んで、決定だ。」（`id` が無ければ「一覧からチャームを選んで、決定だ。」）「これでOKだ！」「左下の『もどる』で閉じてくれ。」。`speaker`：言う人（省くと `aki`。顔は `smile`）
  - もう付けているものを選び直しても済む。付けられるものを持っていない歩は飛ばす。全部済むまで、とじられない（`close` を最後に書くと「もどる」で閉じてもらえる）
- `background` を書くと、**そのノードから背景が切り替わる**（背景のID。`Art/Backgrounds` のファイル名）。書かなければ直前の背景のまま。プロローグのように会話の途中で場面が変わるときに使う
  - **イベントCG**（2026-12-19）：背景のIDが `cg_` で始まる絵（`Art/Backgrounds/cg_*.png`）は、人が描いてある一枚絵。その背景のあいだは**立ち絵も並び（`cast`）も出さず**、名前と文だけ出す（`DialogueStage.ShowingEventCg`）。CGの場面が終わったら、次の場面の背景（元の場所など）をもう一度 `background` に書く。DateSubs の台本では `@cg_ribbon_beach` → `@beach` のように書く
- 選択肢の `effects` は `events.json` の `effects` と同じ形
- 選択肢にも `flagsRequired`・`flagsForbidden` を書ける（2026-12-18）。条件を満たさない選択肢は出さない。全部出せなければ、そのノードごと飛ばして定義順で次へ進む（峠に連れて行く人のように、「候補がいなければ選ばせない」ときに使う）

## minigames.json（ミニゲーム。2026-12-11）

落としてくっつける、小さなミニゲーム。今は夏祭りの「たぬきゲーム」（`tanuki_game`）だけ。決まりごとと景品はここと Core（`Core/Minigame`）、落ちたり転がったりは画面（Unity の物理）で動かす。

| 項目 | 中身 |
|---|---|
| `id`・`name` | ミニゲームの id と名前 |
| `pieces` | 小さい順のちび。`character`（絵のキャラ）・`size`（いちばん小さいちびを 100 とした直径。だんだん大きく） |
| `dropCount` | 落とせるのは、小さいほうからこの数まで |
| `limitLine` | 箱の高さのこの割合（0〜100）より上にちびが止まったら終わり（省くと 85） |
| `ranks` | 景品のランク。`id`・`minPiece`（いちばん大きく作れたちびの番号。0 から。低い順）・`flag`（取ると立つ。ほかのランクのフラグは消える）・`effects`（景品。好感度の `"partner"` は一緒に来た子に入る） |

- 同じちびが2つふれると、1つ大きいちびになる（`MergeOf`）。いちばん大きいちびは、それ以上くっつかない
- 一度でも遊ぶと（`FinishMinigame` を呼ぶと）フラグ `played_<id>` が立つ。周回しても残すため、`Save/LastingRecord`（セーブとは別のファイル。`playedMinigames`）にも取りこむ（`Absorb`）。`GameSession.PlayableMinigames(record)` が、メニューから遊べるミニゲームを返す（メニューで遊ぶときは景品なし。`FinishMinigame` は呼ばない）
- 会話のノードに `"minigame": "tanuki_game"` と書くと、そのセリフのあとにミニゲームを遊ぶ。画面は `DialoguePlayer.IsWaitingForMinigame` を見てミニゲームを出し、終わったら `FinishMinigame(ミニゲーム, いちばん大きく作れたちびの番号, 一緒に来た子)` を呼ぶ（`Advance` は呼べない）。ランクのフラグで、次の一言を `flagsRequired` で分ける（`drop_s`〜`drop_c` のノードを順に並べ、`next` は書かない）

## セーブデータ

`Application.persistentDataPath/Saves/` に `save01.json` と `save02.json` を置く。旧セーブは1枠目でそのまま読める。ゲームオーバーなどの記録は `record.json` と `record02.json`。固定データは入れず、ID と数値だけを持つ。
形を変えるときは `SaveSerializer.CurrentVersion` を上げる（古いセーブの読み替えはそこに足す）。

- `memos`：カレンダーのメモ。`{ "日": "文" }`（例 `{ "3": "ジムでパーを鍛える" }`）。何も書いていない日は入れない。1日 120字まで（2026-12-07）

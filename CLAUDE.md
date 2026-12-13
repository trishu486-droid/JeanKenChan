# ジャンブレ！ の作業ルール

Steam で出す商用ゲーム「ジャンブレ！」（Unity 6.3 LTS）。じゃんけんバトル × 恋愛アドベンチャー。
全体の地図は [docs/overview.md](docs/overview.md)、仕様は [docs/game-design.md](docs/game-design.md)。

## 話し方

- 返事は**いつも日本語**。むずかしい言葉や横文字はなるべく使わず、やさしい言葉で書く
- 決めることがあるときは、勝手に進めずに止まって聞く

## 役割分担（2つのセッションで作っている）

- **クラウドのセッション**：データ（`Assets/StreamingAssets/Data/`）、セリフ、文書（`docs/`）、絵と音の取り込み、`Assets/Scripts/Core/` の C# とテスト
- **PC のセッション**：Unity の UI と `Assets/Scripts/Game/`（画面の動き）
- クラウド側は `Assets/Scripts/Game/` を直さない。PC 側にしてほしいことは [docs/handoff.md](docs/handoff.md) に番号を付けて書く
- PC 側は作業を始めるとき、まず docs/handoff.md を読む。終わったら対応状況と返事を同じファイルに書く
- 相手が push したら、pull してテストを流し、handoff の返事を読む

## 守ること

- 中身は**全部架空**にする。実在のゲーム・キャラ・ブランド・有名な技の名前をまねしない（名前やデザインを変えても同じ）
- 素材のライセンス（効果音ラボ・魔王魂）：素材ファイルをそのまま配らない、AI の学習に使わない、素材への直リンクをしない、Content ID に登録しない。**効果音ラボの mp3 は自分でダウンロードしない**（本人が入れる）
- 外のサービスに送るもの（検索・API・生成 AI へのプロンプトなど）に、本人のメールアドレスや個人の情報を入れない
- 頼まれていないのに PR を作らない
- コミットメッセージや文書にモデルの名前を書かない
- push は、そのセッションで決められた作業用のブランチだけにする
- 生成 AI の絵を使っていることは、Steam で申告する

## ゲームの中の文

- **AI っぽい文にしない。世の中にある市販のゲームの文に寄せる**
- 説明口調（ていねいで整った、アナウンスのような文）は、**システムのアナウンスやお知らせのところだけ**（チュートリアルの説明、獲得のお知らせ、設定の説明 など）
- それ以外（キャラのセリフ、主人公の心の声、ボタンや見出し、ちょっとした説明）は、**人が本当にしゃべっているような口語**にする。キャラごとの話し方に合わせる
- AI っぽくなりやすいもの（使わない）：「〜しましょう」「〜することができます」「〜となっています」のような案内の言い方をセリフに入れる、「！」や「…」の多用、「まるで〜のように」の比喩の連発、きれいにまとまりすぎた感想、だれでも言いそうな励まし、同じ形の文が続く
- **ナレーション（地の文）は使わない**：場面の説明は主人公の独り言やまわりの人のセリフでする。仕組みの上の出来事（LIME を交換した、〇〇を手に入れた）だけ `"notice": true` のお知らせにする。心の声は「（ ）」でくくるが、多用しない（表情や「……」で伝える）。**エンディングだけは**、最後に主人公の語り（「（ ）」の心の声）で、小説の終わりのように締めてよい
- **会話は掛け合いにする**：ひとりが話題を次々に変える独り言にしない（服 → 人が多い → 射的、のように勝手に切り替えない）。話題が変わるときは、相手のひと言や、その場で起きたこと（時間がたつ枠など）をはさむ。電話やデートの誘いで、聞かれる前に答えない。イベントを書いたら、前後の行がつながっているか読み直す
- **ゲームの仕組みの説明をセリフで言わない**（メタ発言）：「経験値が入る」「ぶらつくと誰かに会う」「LIME で誘える」のような、画面や仕組みを説明する言い方は、キャラも心の声も言わない。仕組みはやればわかる。言うなら、その世界の中の言い方にする（例：「ここが町でいちばん人が集まる場所だ」）
- **表記をそろえる**：町は「町」（星見町）。「街」は固有名詞（デンキ街）だけ。「全部」「一緒」「大丈夫」「明日」は漢字で書く。この世界に商店街はない
- **その場で時間がたつところ**（ゲーセンで何曲か遊ぶ、課題をやる、料理を作る など）は、地の文や「…………。」で済ませず、`"timePass": true` のノードをはさむ（白い枠にロゴとちびすず。`"timePass": "crash"` のように動きも選べる。docs/data-format.md）
- **改行は句読点のところで**：句読点が行の頭に来ない、句読点のあと1〜2字だけで改行されない。画面の文はぜんぶ `Core/Text/Kinsoku.Apply` を通す（禁則と、句読点のあとの3字をつなぐ）。文の中に手で改行を入れて合わせない

## よく使うコマンド

```bash
timeout 300 dotnet test DevTools/CoreTests/CoreTests.csproj   # Core のテスト。終わったら DevTools/CoreTests/TestResults を消す
python3 DevTools/ArtPipeline/import_art.py <manifest.json>    # 生成した絵をゲームの決まった場所に取り込む（書き方はファイルの先頭）
python3 DevTools/ArtPrompts/build.py                         # 絵のプロンプトのページ（prompts.html）と docs/art-direction.md を作り直す
python3 DevTools/ArtsBook/build.py                           # アーツ45の試案のページ（arts_book.html）を作り直す
python3 DevTools/ArtsStats/build.py                          # アーツの能力一覧のページ（arts_stats.html）を作り直す
python3 DevTools/EventBook/build.py                          # イベント台本のページ（events.html）を作り直す
python3 DevTools/DateBook/build.py                           # デートの候補えらびのページ（date_book.html）を作り直す
python3 DevTools/DateSubs/build.py                           # デートの小さいイベントを台本（DevTools/DateSubs/<子>.txt）から作り直す
```

- アーツを直すときは `DevTools/ArtsBook/arts.json` を直して、ArtsBook と ArtPrompts の両方の build.py を流す（画角と体の動きは45個とも別。重なると assert で止まる）
- アーツの能力一覧のページ：https://claude.ai/artifact/4ae3gm7Fkf181eSoN8xrCH 。威力・メモリ・休みの試案は `DevTools/ArtsStats/stats.json`、日本語名の案は `names_ja.json`、入手方法の案は `obtain.json`（weapons.json にある9個はそちらの値を使う）。チャーム一覧（暫定）も同じページにあり、案は `charms_plan.json`（今のデータは abilities.json から読む）。arts.json か stats.json を直したら build.py を流して出し直す。このページにも本人が書く**メモ**がある（ページのデータの `notes`。`art` はアーツの id か、全体へのメモなら `"_all"`）。「メモ見て」と言われたら、イベント台本と同じように直して `done: true` と `reply` を書く。名前はラジオボタンで選べて、選んだ名前はページのデータの `picks/<アーツの id>` に `{name}` で残る
- イベントを足したら、`DevTools/EventBook/titles.json` にタイトルを足して（ヒロインの無いイベントは `DevTools/EventBook/owners.json` にどのタブに出すかも足す。メインストーリー＝`main`、友だちのサイドの話＝そのキャラの id、だれもいない＝書かない（主人公））、イベント台本のページ（https://claude.ai/artifact/Q1nxfxMpKMhoLrST1LBUxE ）も出し直す。確認のチェックはページのデータに残るので、出し直しても消えない（中身が変わったイベントは「!」になる）
- デートの候補えらびのページ：https://claude.ai/artifact/K2QMoBpCjb5eXYFfGgQGLw 。候補は `docs/date-events.md` の表から作る（md を直したら build.py を流して出し直す）。ゲームから外した彼女イベント（`DevTools/OnHold/date_candidates/`）と、今のデート（dates.json）の会話も「会話あり」として並ぶ。本人が選んだものはページのデータの `picks/<id>`（`{state: "use"|"maybe"|"no"}`、id は `mea_01` のような形）、メモは `notes`（`item` は候補の id か `"_all"`）。「メモ見て」はほかのページと同じ
- デートの小さいイベント（`"type": "dateSub"`）は `DevTools/DateSubs/<子>.txt` に書いて build.py で作る（events.json・会話・titles.json を作り直す。書き方はファイルの先頭）。直したら EventBook の build.py も流して出し直す。まだ絵の無い背景は `[ ]` で書いておく（`bg_needed.md` に一覧が出る）
- 絵のプロンプトを直したら、プロンプトのページ（Artifact）も出し直す：https://claude.ai/artifact/94nr9hyeGnWyTRoE9xJ8Rf （元は `DevTools/ArtPrompts/prompts.html`）
- Artifact のコメントはセッションに届かないことがあるので、直してほしいことはチャットで聞く
- イベント台本のページには、本人が書く**メモ**がある（行ごと・イベントごと。ページのデータの `notes`）。「メモ見て」と言われたら、ArtifactData で `notes` を読み、`done: false` のものを直して、直したら `done: true` と `reply`（何をしたか一言）を書く
- ページの見た目の確認は、ローカルのサーバーを立てずに、Playwright で file:// を開いて行う
- イベント台本のページの、ゲームの窓の字は端末の丸い字で出す（ネットからフォントを読まない）。Google Fonts から読んだり、ページに埋めこんだりすると、スマホのアプリで窓の字が出たり出なかったりした。窓の大きさは container query の単位（cqw）を使わず、開いたときに JS で窓の幅をはかって決める（cqw だと iPhone で開いたあと字がしばらく出なかった）

## 主な資料

| ファイル | 中身 |
|---|---|
| [docs/handoff.md](docs/handoff.md) | クラウドと PC の引き継ぎ（お願いと対応状況） |
| [docs/decisions.md](docs/decisions.md) | 決まったこと |
| [docs/heroines.md](docs/heroines.md) | ヒロイン |
| [docs/arts-plan.md](docs/arts-plan.md) | アーツ（技）の計画と、アーツの絵の作り方 |
| [docs/art-direction.md](docs/art-direction.md) | 絵の方針と、生成プロンプトの一覧（build.py が作る） |
| [docs/balance.md](docs/balance.md) | バトルのバランス |
| [docs/data-format.md](docs/data-format.md) | データの書き方 |
| [docs/unity-setup.md](docs/unity-setup.md) | Unity の開き方 |

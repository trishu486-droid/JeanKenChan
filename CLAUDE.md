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

## よく使うコマンド

```bash
timeout 300 dotnet test DevTools/CoreTests/CoreTests.csproj   # Core のテスト。終わったら DevTools/CoreTests/TestResults を消す
python3 DevTools/ArtPipeline/import_art.py <manifest.json>    # 生成した絵をゲームの決まった場所に取り込む（書き方はファイルの先頭）
python3 DevTools/ArtPrompts/build.py                         # 絵のプロンプトのページ（prompts.html）と docs/art-direction.md を作り直す
python3 DevTools/ArtsBook/build.py                           # アーツ45の試案のページ（arts_book.html）を作り直す
python3 DevTools/EventBook/build.py                          # イベント台本のページ（events.html）を作り直す
```

- アーツを直すときは `DevTools/ArtsBook/arts.json` を直して、ArtsBook と ArtPrompts の両方の build.py を流す（画角と体の動きは45個とも別。重なると assert で止まる）
- 絵のプロンプトを直したら、プロンプトのページ（Artifact）も出し直す：https://claude.ai/artifact/94nr9hyeGnWyTRoE9xJ8Rf （元は `DevTools/ArtPrompts/prompts.html`）
- Artifact のコメントはセッションに届かないことがあるので、直してほしいことはチャットで聞く
- ページの見た目の確認は、ローカルのサーバーを立てずに、Playwright で file:// を開いて行う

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

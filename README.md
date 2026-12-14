# JeanKenChan（ジャンブレ！）

ジャンブレ（じゃんけんバトル）× 恋愛アドベンチャー。タイトルは「ジャンブレ！」。仕様は [docs/game-design.md](docs/game-design.md)。

> PC の Unity 側で作業を始めるときは、まず [docs/handoff.md](docs/handoff.md)（引き継ぎメモ）を読む。

[共通作業ルール](docs/共通作業ルール.md) ・ [開発体制](docs/開発体制.md) ・ [作業一覧](docs/作業一覧.md) ・ [品質管理](docs/品質管理.md) ・ [夜間作業](docs/夜間作業.md)

今の状態: **Unity プロジェクトを作成済み（Unity 6.3 LTS / Universal 2D）。ゲームロジックとデータはあり、画面は会話画面と、夏休みを通して遊べる仮の1日進行まで（見た目は仮）。**
このフォルダを Unity Hub で開けばそのまま動く。手順は [docs/unity-setup.md](docs/unity-setup.md)。

## 中身

| 場所 | 内容 |
|---|---|
| `Assets/Scripts/Core/` | Unity に依存しないゲームロジック（アセンブリ `JeanKenChan.Core`、`noEngineReferences`） |
| `Assets/Scripts/Game/` | Unity に依存する部分（画面の動き、絵の一覧、StreamingAssets 読み込み、セーブのファイル入出力） |
| `Assets/Scripts/Editor/` | エディタ拡張（シーンや設定をコードから作る、絵の一覧の自動更新、確認用ビルド）。メニュー「JeanKenChan」 |
| `Assets/UI/` | 画面の構造（UXML）と見た目（USS）。UI Toolkit |
| `Assets/Scenes/Main.unity` | ぶらつき・会話のシーン。再生すると仮の1日進行で夏休みを最初から遊べる（行き先選び・会話・バトル・ふりかえり） |
| `Assets/Tests/EditMode/` | EditMode テスト（NUnit）。Unity の Test Runner と `dotnet test` の両方で動く |
| `Assets/StreamingAssets/Data/` | 固定データ（ウェポン・イベント・会話・ぶらつき先・対戦相手）。仮の内容 |
| `Assets/Art/` | 立ち絵・背景の**仮画像**。本物ができたら同じファイル名で差し替える |
| `DevTools/Core/` | Core を Unity と同じ条件（.NET Standard 2.1 / C# 9 / 同じアセンブリ名）でビルドする csproj |
| `DevTools/CoreTests/` | Unity を起動せずにテストを走らせるための csproj。Unity と同じく Core とは別アセンブリ |
| `DevTools/Prototype/` | ターミナルで遊べる試作版（夏休み一周・バトル・自動対戦） |
| `DevTools/Placeholders/` | 仮画像を書き出すスクリプト |
| `DevTools/ArtPrompts/` | 絵の生成プロンプトの原本と、仕様書・スマホ用ページを作るスクリプト |
| `docs/` | 仕様書と各種メモ。画面イメージのプロンプトは [docs/art-direction.md](docs/art-direction.md) の「画面イメージ」 |

`Core` の構成:

```
Janken/    じゃんけんの勝敗判定
Progress/  日付（60日、1日1行動）、進行状況（セーブ対象の状態）
Training/  ステータス、レベル、ぶらつき先、トレーニング
Battle/    ウェポン、デッキ、ダメージ計算、バトル進行、相手AI
Events/    イベントの条件判定と効果の適用
Dialogue/  会話・選択肢の再生
Data/      JSON の読み込み・検証（自前の軽量 JSON パーサつき）
Save/      セーブデータの JSON 化
GameSession.cs  上記をつないで「ぶらつき1回」を進める
```

## 遊んでみる（Unity なしで）

```bash
dotnet run --project DevTools/Prototype
```

夏休み60日（1日1行動）を頭から通しで遊べる。ぶらつき先を選ぶ → イベント（会話・バトル）か
トレーニング → 次の行動、の繰り返し。プロローグ・チュートリアル戦・恋愛・夏祭り・裏ボス・決勝まで繋がっている。

バトルだけ試す / 数値をいじったあとの確認:

```bash
dotnet run --project DevTools/Prototype -- --battle
```

```bash
dotnet run --project DevTools/Prototype -- --sim 500 --train 40
```

遊び方ごとに夏休みを丸ごと自動で回して、強さを比べる（バランスを触ったら必ず確かめる）:

```bash
dotnet run --project DevTools/Prototype -- --playstyle all --summers 40
```

Unity 側では、空の GameObject に `BattleDebugScreen` を付けて再生すればバトルが試せる。
調整の記録は [docs/balance.md](docs/balance.md)。

## 仮画像

```bash
python3 DevTools/Placeholders/make_placeholders.py
```

会話データから「誰の、どの表情が必要か」を集めて `Assets/Art/` に書き出す。
本物の絵は上書きしない（仮画像には目印が入れてある）。

## テストの走らせ方

Unity なしで（この環境・CI 向け。.NET 8 SDK が必要）:

```bash
dotnet test DevTools/CoreTests/CoreTests.csproj
```

Unity 側では Window → General → Test Runner → EditMode から同じテストが走る。

## これから

1. Unity でプロジェクトを開いて動作を確かめる → [docs/unity-setup.md](docs/unity-setup.md)
2. 画面を作る（UI Toolkit）。会話画面（仮組み済み）→ ぶらつき画面（今は仮の1日進行）→ バトル画面 → タイトル・セーブの順。見た目の方向は [docs/art-direction.md](docs/art-direction.md) の画面イメージで決める
3. バトルを遊んで数値を詰める → [docs/balance.md](docs/balance.md)
4. 仮に決めた数値・仕様は [docs/decisions.md](docs/decisions.md) にまとめてある（要確認の項目つき）
5. データの書き方は [docs/data-format.md](docs/data-format.md)

## 注意

- 既存ゲームのコード・画像・音・キャラ・シナリオは使わず、すべてオリジナルで作る
- 画像・音声は Git LFS で管理する（`.gitattributes` に設定済み）

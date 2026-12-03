# Unity プロジェクトの開き方と確認手順

Unity プロジェクトは作成済み（2026-12-02）。このリポジトリのフォルダがそのまま Unity プロジェクトになっている。

| 項目 | 内容 |
|---|---|
| Unity のバージョン | **Unity 6.3 LTS（6000.3.29f1）**。`ProjectSettings/ProjectVersion.txt` で固定 |
| テンプレート | **Universal 2D**（URP の 2D。Unity 6.3 に同梱のテンプレート） |
| シーン | `Assets/Scenes/Main.unity`（ぶらつき・会話。コードから作る）。`SampleScene.unity` はテンプレートの残りで、消してよい |
| 画面 | UI Toolkit。構造は `Assets/UI/**/*.uxml`、見た目は `*.uss`、設定は `Assets/UI/PanelSettings.asset`（基準 1920x1080） |
| URP の設定 | `Assets/Settings/`（テンプレートのまま） |

バージョンを上げるときは相談のうえで行う。

## 1. Unity のインストール（別の PC で作業するとき）

1. Unity Hub をインストールする
2. Installs → Install Editor → Archive から **6000.3.29f1** を入れる（Windows Build Support は本体に含まれる）
   - コマンドで入れる場合（UAC の確認が出るので許可する）:
     ```
     "Unity Hub.exe" -- --headless install --version 6000.3.29f1 --changeset 96d2fe17529c
     ```

## 2. プロジェクトを開く

Unity Hub → Projects → Add（Add project from disk）→ このリポジトリのフォルダを選ぶ。
初回は `Library/` を作るので、開くまで数分かかる。

## 3. 設定（作成時に確認済み）

Edit → Project Settings:

- Editor → **Version Control → Mode: Visible Meta Files**（済）
- Editor → **Asset Serialization → Mode: Force Text**（済）
- Player → Product Name: `JeanKenChan`（済）
- Player → **Company Name: `DefaultCompany` のまま**（要確認。`Application.persistentDataPath` に使われるので、セーブデータを作り始める前に決める）

## 4. 動作確認

1. コンパイルエラーが出ないことを確認する
   - `Assets/Scripts/Core/JeanKenChan.Core.asmdef`（Unity 非依存）
   - `Assets/Scripts/Game/JeanKenChan.Game.asmdef`（Unity 依存）
2. Window → General → **Test Runner** → EditMode → Run All
   - コマンドで走らせる場合（Unity を閉じた状態で）:
     ```
     Unity.exe -batchmode -projectPath <このフォルダ> -runTests -testPlatform EditMode -testResults results.xml
     ```
3. **バトルを遊んでみる**（配置作業は要らない）
   1. 新しいシーンを作る
   2. 空の GameObject を作り、`Assets/Scripts/Game/Battle/BattleDebugScreen.cs` を付ける
   3. 再生ボタンを押す → そのまま戦える
   - インスペクタの `Enemy Id` を `en_alien` にすると裏ボス戦、`Train Actions` を増やすと
     鍛えた状態で試せる
   - `Player Portrait` / `Enemy Portrait` に `Assets/Art/Characters/` の仮画像を入れると絵が出る
     （未設定なら色付きの四角）
   - この画面は本番UIができたら消してよい（ロジックは Core 側にある）
4. **夏休みを通して遊ぶ（仮の1日進行）**
   1. `Assets/Scenes/Main.unity` を開いて再生する → 8/1（月）の朝、プロローグが流れる
   2. クリック / Space / Enter で次へ。選択肢・行き先はクリックか数字キー
   3. 1日の流れ：朝のイベント → 行き先（エリア → 行き先）を選ぶ → 会話・バトル・トレーニング → 夜のイベント → 今日のふりかえり → 翌日
   - 行き先のメニューの「ステータスを見る」で手のレベルやコスト、「特殊能力を選ぶ」でデッキに付ける特殊能力を変えられる
     （デッキ編成画面ができるまでの代わり。ウェポンはおまかせ編成）
   - バトルはバトル画面（`BattleScreen`。UI Toolkit）に切り替わる。左下で手 → 技を選び、右下の詳細を見て「これで勝負！」
     （選んでいる技をもう一度クリックでも出せる。キーボードは ↑↓ で選ぶ、←→ で手と技の列を行き来、Enter / Space で勝負）。決着して「つづける」で戻る
   - Hierarchy の `DayLoop` の `Seed` を 0 以外にすると、野良試合の相手やバトルの乱数が毎回同じになる
   - 見た目は `Assets/UI/Dialogue/DialogueScreen.uss`。UI Builder（ダブルクリックで開く）でも調整できる
   - この進行は仮。本番のぶらつき画面（主人公の部屋・案内標識・日めくり）ができたら、流れ（`Game/Flow/DayLoop.cs`）をそちらに移す

## 5. エディタ拡張（メニュー「JeanKenChan」）

| メニュー | すること |
|---|---|
| Main シーンを作り直す | Main シーンと UI の設定をコードから作り直す（シーンで手を加えた部分は消える） |
| 絵の一覧を作り直す | `Assets/Art/ArtLibrary.asset` を作り直す。画像を足すと自動で走るので、ふだんは不要 |
| 曲の一覧を作り直す | `Assets/Audio/MusicLibrary.asset` を作り直す。曲を足すと自動で走るので、ふだんは不要 |

- 絵は `Art/Characters/<キャラID>/<キャラID>_<表情>.png`、`Art/Backgrounds/<行き先ID>.png` の名前で置けば画面に出る。
  表情の絵が無ければ通常顔（`_normal`）で代わりに出す
- 曲は `Audio/Music/<曲ID>.mp3` の名前で置けば使える（曲ID は `Core/Progress/MusicIds.cs`）。まだ無い曲を頼まれたときは、今の曲がそのまま流れる

## 6. Git

- `.meta` ファイルは必ずコミットする（削除・作り直しをしない）
- `Library/` `Temp/` `Logs/` `UserSettings/` などは `.gitignore` で除外済み
- 画像・音は Git LFS で管理する（`.gitattributes` に設定済み。この PC では `git lfs install` 済み）

## 詰まったときのメモ

- Test Runner に EditMode のテストが出てこない → `Assets/Tests/EditMode/JeanKenChan.Tests.EditMode.asmdef` が
  読み込まれているか、Package Manager に **Test Framework** が入っているかを確認する
- `JeanKenChan.Core` が `UnityEngine` を参照できないのは意図どおり（テストしやすさのため切り離してある）
- 日本語が □ になる → 今は Windows のフォント（游ゴシック・メイリオ）を借りている（`Game/UI/JapaneseFont.cs`）。製品版ではフォントを同梱する
- コマンドでテストを走らせると「プロジェクトが別の Unity で開かれている」と言われる → エディタを閉じてからやる

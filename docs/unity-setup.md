# Unity プロジェクトの作り方（手元での作業手順）

この環境には Unity エディタが無いため、プロジェクト本体の作成は手元で行う。
**既にあるファイル（`Assets/` や `.gitignore` など）は消さずに、同じフォルダに Unity プロジェクトを作る。**

## 1. Unity のインストール

1. Unity Hub をインストールする
2. Installs → Install Editor → **最新の LTS** を入れる（Windows Build Support を含める）

## 2. プロジェクトを作る

このリポジトリのフォルダに直接作る場合、Unity Hub は「空でないフォルダ」を嫌うことがある。
その場合は次の手順が安全。

1. Unity Hub → New project → **2D (Built-in Render Pipeline)**（3D 表現は使わない想定）
2. 置き場所は一時フォルダ（例: `~/tmp/JeanKenChan`）、名前は `JeanKenChan`
3. 作成後、Unity を一度閉じる
4. できた一時フォルダから、次を**このリポジトリのルートにコピー**する
   - `ProjectSettings/`
   - `Packages/`
   - `Assets/` の中身（`Scenes/` など。既にある `Scripts/` `Tests/` `StreamingAssets/` は上書きしない）
5. このリポジトリのフォルダを Unity Hub の Open で開く

## 3. Unity 側の設定（コミット前に必ず）

Edit → Project Settings → Editor:

- **Version Control → Mode: Visible Meta Files**
- **Asset Serialization → Mode: Force Text**

Edit → Project Settings → Player:

- Company Name / Product Name を設定（`Application.persistentDataPath` に使われる）

## 4. Unity のバージョンを固定する

`ProjectSettings/ProjectVersion.txt` が作られるので、これをコミットする（バージョンの記録になる）。
上げるときは相談のうえで行う。

## 5. Git LFS

```bash
git lfs install
```

`.gitattributes` に LFS 対象（`*.png` `*.wav` など）は設定済み。
**画像や音を最初にコミットする前に** 上のコマンドを一度実行しておく。

## 6. 動作確認

1. Unity でプロジェクトを開き、コンパイルエラーが出ないことを確認する
   - `Assets/Scripts/Core/JeanKenChan.Core.asmdef`（Unity 非依存）
   - `Assets/Scripts/Game/JeanKenChan.Game.asmdef`（Unity 依存）
2. Window → General → **Test Runner** → EditMode → Run All
   - 現在 135 件のテストが通る状態
3. **バトルを遊んでみる**（配置作業は要らない）
   1. 新しいシーンを作る
   2. 空の GameObject を作り、`Assets/Scripts/Game/Battle/BattleDebugScreen.cs` を付ける
   3. 再生ボタンを押す → そのまま戦える
   - インスペクタの `Enemy Id` を `en_alien` にすると裏ボス戦、`Train Actions` を増やすと
     鍛えた状態で試せる
   - `Player Portrait` / `Enemy Portrait` に `Assets/Art/Characters/` の仮画像を入れると絵が出る
     （未設定なら色付きの四角）
   - この画面は本番UIができたら消してよい（ロジックは Core 側にある）

## 7. 最初のコミット

```bash
git add -A
git commit -m "Unity プロジェクトを作成（最新LTS、2D）"
```

`Library/` `Temp/` などは `.gitignore` で除外済み。`.meta` ファイルは必ずコミットする。

## 詰まったときのメモ

- Test Runner に EditMode のテストが出てこない → `Assets/Tests/EditMode/JeanKenChan.Tests.EditMode.asmdef` が
  読み込まれているか、Package Manager に **Test Framework** が入っているかを確認する
- `JeanKenChan.Core` が `UnityEngine` を参照できないのは意図どおり（テストしやすさのため切り離してある）

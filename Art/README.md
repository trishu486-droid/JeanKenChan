# 絵の元データ

Unity に読み込ませない絵の置き場。ゲームで使う絵は `Assets/Art/` にある。

- `Source/`：Gemini で作った**元の画像**（加工前）。作り直しや差分作りのときに使う
  - `characters/<id>.jpg`：通常立ち絵の元。灰色の背景つき
  - `backgrounds/<id>.jpg`：背景の元
- `Concept/`：画面イメージ（見た目の参考）。ゲームの中ではそのまま使わず、Unity で組み直す

取り込みは `DevTools/ArtPipeline/import_art.py`。キャラの灰色の背景を透明にして `Assets/Art/Characters/<id>/<id>_normal.png` に、
背景を `Assets/Art/Backgrounds/<id>.png` に置く。取り込んだ一覧は `DevTools/ArtPipeline/manifests/`。

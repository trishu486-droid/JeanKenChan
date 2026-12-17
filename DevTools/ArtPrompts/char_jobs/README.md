# 立ち絵の作り直し：一覧と順番

このファイルは `python3 DevTools/ArtPrompts/char_jobs.py` が作る。手で直さない。

- 絵柄の基準：りぼんの案E（`Art/Source/characters_v2/ribbon/ribbon_accent5_normal.png` を `Art/Source/characters_v2/ribbon/ribbon_normal.png` にコピーして使う）
- **進める順番（2026-12-17 本人「まとめてでいいよ」）**：まず全員の1番（通常の立ち絵）だけを、下の表の順に作る。全員そろったら、表情や服違い（2番から）をキャラごとにまとめて作る
- どちらも1枚ずつ。本人が見て OK なら次へ

**1番（通常の立ち絵）を順に作るときに送る文**

```
ブランチ claude/project-thread-o6zmas を pull して、git lfs pull もして。
DevTools/ArtPrompts/char_jobs/README.md の表を上から見て、1番の out の絵がまだ無いキャラの1番を1枚だけ作って止まって見せて。作り方はそのキャラの表の「Codex へのお願い」の通りに。
```

OK なら同じ文をもう一度貼る。やり直しは「やり直し。さっきの絵を、同じ prompt と refs でもう一度作って。気になる所：「ここに書く」」

**全員そろったあと（表情や服違い）**：各キャラの表の頭の「OK のときに送る文」を使う

- どこまでできたかは、PC で `python3 DevTools/ArtPrompts/char_jobs.py --status`（out の絵があるかを見る）
- Codex に「今どこまで？」と聞くときは「python3 DevTools/ArtPrompts/char_jobs.py --status を流して教えて」
- 1人ぶん終わったら、次のキャラの表の「最初に送る文」を貼る
- 町の人（野良の相手）や元カノ・刑事などは、まだこの表に入れていない

| 順 | キャラ | 枚数 | イメージカラー |
|---|---|---|---|
| 1 | [りぼん](ribbon.md) | 16 | シアン（差し色はやさしい紫） |
| 2 | [井上](inoue.md) | 17 | 紺 |
| 3 | [めあ](mea.md) | 21 | ピンク |
| 4 | [なーちゃん](nana.md) | 19 | 向日葵の黄色 |
| 5 | [るん](run.md) | 12 | パステルのミントグリーン |
| 6 | [るい](rui.md) | 5 | チャコールと水色 |
| 7 | [主人公](hero.md) | 5 | ネイビーと黒 |
| 8 | [あき](aki.md) | 8 | カーキ |
| 9 | [しゃる](shal.md) | 6 | オレンジ |
| 10 | [小山](koyama.md) | 5 | 濃紺と銀 |
| 11 | [RSPチャンピオン](champion.md) | 4 | 黒と金 |
| 12 | [ジャン王子](prince.md) | 4 | 白と金 |
| 13 | [数見](kazumi.md) | 5 | 白と青緑 |
| 14 | [フライ](fly.md) | 9 | 赤 |
| 15 | [ご主人様（富豪）](master.md) | 4 | 黒とワインレッド |
| 16 | [エドガー](edgar.md) | 5 | ネオングリーンとさび色 |
| 17 | [ヤンキー](yankee.md) | 4 | 赤紫 |
| 18 | [厄介オタ](otaku.md) | 4 | ミントグリーン（るんの色） |
| 19 | [店員](clerk.md) | 1 | オレンジ |
| 20 | [BONBORI](bonbori.md) | 2 | あたたかいオレンジ |
| 21 | [風船の女の子](balloongirl.md) | 3 | 赤（風船）と水色 |
| 22 | [ワフワフさん](wafuwafu.md) | 8 | くすんだ茶色 |
| 23 | [すず](suzu.md) | 1 | 灰色 |
| 24 | [宇宙人](alien.md) | 2 | 青白い光 |

ぜんぶで 170 枚

using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Dialogue;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Jakecchi;

namespace JeanKenChan.Game.Flow
{
    /// <summary>
    /// その場の状況から作る会話（LIME のあきのヒント、ゲームオーバーの反省会、ブチ切りのあとの煽り）。
    /// 決めごとは decisions.md の「1日の流れ・メニュー・負けたとき・トレーニング」。
    ///
    /// セリフは 2026-12-06 にスマホ側で本番の文にした。材料（弱い手・余っているメモリ・チャームなし・レベル不足・
    /// ゲームオーバーの回数・セーブの有無）の選び方は、PC 側で作ったまま。
    /// </summary>
    public static class Talks
    {
        private const string Aki = "aki";
        private const string Shal = "shal";
        private const string Yankee = "yankee";

        // ---- LIME：あきのヒント ----

        /// <summary>
        /// LIME であきに電話したときの会話。今どこかで起きるイベントがあれば、場所だけをうわさ程度に教える。
        /// 誰に会えるか、何をすればいいかの答えまでは言わない。
        /// </summary>
        public static DialogueDef LimeHint(GameSession session, IRandomSource random)
        {
            string[] greetings =
            {
                "おう、どうした？",
                "はいはい、あきさんですよ。",
                "……今ちょうどカップ麺にお湯入れたとこなんだけど。3分だけな。",
                "おう。ヒマか？　俺もだ。",
            };
            var nodes = new List<DialogueNode>
            {
                new DialogueNode { Text = "LIME で、あきに電話した。", Call = Aki },
                Line(Aki, Pick(greetings, random)),
                Line("player", "今日、どこか面白そうなとこあるか？"),
            };

            var hints = FindHints(session);
            if (hints.Count == 0)
            {
                string[][] quiet =
                {
                    new[] { "今日は特に何も聞いてないな。", "暇なら、ジムで鍛えるか、駅前広場で野良試合でもしてこいよ。" },
                    new[] { "うーん、今日は静かなもんだ。", "こういう日に地道に鍛えたやつが、最後に勝つんだよ。たぶん。" },
                    new[] { "なんも聞いてねえ。", "ネタが無い日は、ジムで汗かいとけ。サンドバッグは裏切らない。" },
                };
                var line = Pick(quiet, random);
                nodes.Add(Line(Aki, line[0]));
                nodes.Add(Line(Aki, line[1]));
            }
            else
            {
                var (place, def) = hints[random.NextInt(hints.Count)];
                var name = ShortName(place.Name);
                if (def.BattleEnemyIds != null && def.BattleEnemyIds.Count > 1)
                {
                    string[] cups =
                    {
                        name + "で、ジャンブレの大会をやってるらしいぞ。",
                        name + "で大会があるってよ。腕試しにはちょうどいいんじゃないか。",
                    };
                    nodes.Add(Line(Aki, Pick(cups, random)));
                }
                else
                {
                    string[] forms =
                    {
                        name + "に行ったら、何かイベントをやってるみたいだぞ。",
                        name + "で、何かあるらしいぞ。",
                        name + "のほうが、なんか騒がしいって聞いたな。",
                        "そういや、" + name + "の話をちらっと聞いたな。何かあるかもな。",
                        name + "、最近ちょっとにぎやかだって。俺の勘だけどな。",
                    };
                    nodes.Add(Line(Aki, Pick(forms, random)));
                }

                string[] closings =
                {
                    "まあ、行くかどうかはお前しだいだ。",
                    "うわさだからな。外れても文句言うなよ。",
                    "俺が言えるのはここまでだ。あとは自分の足で確かめろ。",
                };
                nodes.Add(Line(Aki, Pick(closings, random)));
            }

            return Make("talk_lime_aki", nodes);
        }

        /// <summary>今行けるエリア・行き先のうち、イベントが起きるところ（くり返し起きるものは除く）。</summary>
        private static List<(PlaceDef place, EventDef def)> FindHints(GameSession session)
        {
            var hints = new List<(PlaceDef, EventDef)>();
            foreach (var area in session.AvailablePlaces())
            {
                var def = session.PeekEvent(area.Id);
                if (def != null)
                {
                    if (!def.Repeatable)
                    {
                        hints.Add((area, def));
                    }

                    continue;
                }

                foreach (var spot in session.AvailableSpots(area.Id))
                {
                    var spotEvent = session.PeekEvent(spot.Id);
                    if (spotEvent != null && !spotEvent.Repeatable)
                    {
                        hints.Add((spot, spotEvent));
                    }
                }
            }

            return hints;
        }

        // ---- ゲームオーバーの反省会 ----

        /// <summary>
        /// ゲームオーバーのあと、再開する前の反省会。どうして負けたか・どうしたらいいかを、みんなで話す（メタ発言あり）。
        /// </summary>
        /// <param name="progress">負けたときの進み具合（やり直す前）。</param>
        /// <param name="gameOverCount">何回目のゲームオーバーか。</param>
        /// <param name="hasSave">戻れるセーブがあるか。無ければ最初から。</param>
        public static DialogueDef Review(GameDatabase database, GameProgress progress, string enemyName, int gameOverCount, bool hasSave)
        {
            var nodes = new List<DialogueNode>
            {
                Line(null, "……気づくと、白い部屋にいた。長机の向こうに、見覚えのある顔が並んでいる。"),
                Line(Shal, "はいどうも〜！　しゃるずキッチンあらため、ゲームオーバー反省会のお時間でーす！"),
                Line(Aki, enemyName + "に負けて、トーナメント敗退。……まあ、そういうこともある。"),
                Line(Yankee, "なんで俺まで呼ばれてんだよ。"),
                Line(Shal, "ゲストが足りなかったからでーす！"),
            };

            if (gameOverCount >= 5 && gameOverCount % 5 == 0)
            {
                nodes.Add(Line(Shal, gameOverCount + "回目！？　コメント欄が「またか」で埋まってるんだけど！"));
                nodes.Add(Line(Aki, "……プレイヤーさん、一回コントローラー置いて、水でも飲んでこい。"));
            }
            else if (gameOverCount >= 2)
            {
                nodes.Add(Line(Shal, "これで" + gameOverCount + "回目だね。プレイヤーさん、そろそろ本気出そ？"));
            }
            else
            {
                nodes.Add(Line(Shal, "初めての反省会！　記念すべき第1回だよ。……記念しちゃだめか。"));
            }

            nodes.Add(Line(Aki, "で、どうして負けたかだが……"));
            nodes.AddRange(Advice(database, progress));

            if (hasSave)
            {
                nodes.Add(Line(Shal, "ちなみに、ここから戻れるのは最後にセーブしたところまでね。こまめなセーブ、大事！"));
            }
            else
            {
                nodes.Add(Line(Shal, "……え、一回もセーブしてないの？　じゃあ最初からだね。メニューの「セーブ」、押してこ？"));
                nodes.Add(Line(Yankee, "セーブしねえやつに、明日はねえんだよ。"));
            }

            if (gameOverCount == 1)
            {
                nodes.Add(Line(Aki, "今回はおまけだ。でも、次からはペナルティがあるからな。"));
                nodes.Add(Line(Aki, "負けるたびに、鍛えた経験値を置いていってもらう。覚えとけよ。"));
            }
            else if (gameOverCount >= 5 && gameOverCount % 5 == 0)
            {
                nodes.Add(Line(Aki, "約束どおりペナルティだ。……しかも今回は重いぞ。"));
                nodes.Add(Line(Shal, "節目の回はね、いつもより多めに持っていかれるんだって。こわ〜。"));
            }
            else
            {
                nodes.Add(Line(Aki, "約束どおり、ペナルティだ。経験値はもらっていくぞ。"));
            }

            nodes.Add(Line(Shal, "それでは、反省会はここまで！　次こそ優勝、いってらっしゃ〜い！"));
            nodes.Add(Line(Aki, "じゃあ、やり直すぞ。今度は勝てよ。"));
            return Make("talk_gameover_review", nodes);
        }

        /// <summary>負けた理由の見当と、どうしたらいいか。いちばん当てはまるものから2つまで。</summary>
        private static IEnumerable<DialogueNode> Advice(GameDatabase database, GameProgress progress)
        {
            var advice = new List<DialogueNode>();
            var stats = progress.Stats;
            var hands = JankenRule.AllHands().ToList();
            var weakest = hands.OrderBy(h => stats[h].Level).First();
            var strongest = hands.OrderByDescending(h => stats[h].Level).First();
            if (stats[strongest].Level - stats[weakest].Level >= 3)
            {
                advice.Add(Line(Yankee, HandLabel(weakest) + "がレベル" + stats[weakest].Level + "のまんまじゃねえか。そこを読まれたら終わりだろ。"));
                advice.Add(Line(Aki, "ジムで" + HandLabel(weakest) + "も鍛えとけ。弱い手があると、そこを狙われる。" + GymMenu(weakest) + "だ。"));
            }

            var deck = PlayerLoadout.Build(database, progress);
            if (advice.Count < 4 && stats.CostCapacity - deck.TotalCost >= 3)
            {
                advice.Add(Line(Shal, "ジャケッチのメモリ、" + (stats.CostCapacity - deck.TotalCost) + "も余ってるよ！　もったいなーい！"));
                advice.Add(Line(Aki, "覚えたアーツは、ジャケッチでちゃんとセットしとけ。空いてる枠は、ただの空気だ。"));
            }

            if (advice.Count < 4 && deck.Ability == null)
            {
                advice.Add(Line(Shal, "てか、チャーム付けてなくない？　付けよ？　かわいいし、強いし！"));
            }

            var averageLevel = hands.Average(h => stats[h].Level);
            if (advice.Count < 4 && averageLevel < 8)
            {
                advice.Add(Line(Aki, "そもそもレベルが足りてない。HP が少ないと、何回か負けただけで終わる。"));
                advice.Add(Line(Yankee, "駅前広場で野良試合でもして、経験値を稼いでこいや。……相手してやらんこともねえ。"));
            }

            if (advice.Count == 0)
            {
                advice.Add(Line(Aki, "育て方は悪くない。あとは読みだな。相手の出す手のクセを見ろ。"));
                advice.Add(Line(Yankee, "あと、最初にグー出すクセ。まだ直ってねえだろ。"));
                advice.Add(Line(Shal, "運もあるしね！　もう一回やったら勝てるって！"));
            }

            return advice.Take(4);
        }

        // ---- ブチ切りのあと ----

        /// <summary>セーブせずにゲームを終わらせたあと、次に始めたときのあき。基本は煽り。</summary>
        public static DialogueDef QuitTaunt(bool continued, IRandomSource random)
        {
            string[][] taunts =
            {
                new[] { "おっ、戻ってきたか。", "セーブもしないで、いきなり消えたやつが。" },
                new[] { "……お前、前回セーブしないでやめただろ。", "ジャンブレも夏休みも、途中で投げ出すのがいちばんダサいぞ。" },
                new[] { "よう、逃亡者。", "電源ボタンは、じゃんけんの手じゃないからな？" },
                new[] { "あれ、生きてた？", "急に既読つかなくなるから、ジャケッチごと宇宙に連れてかれたのかと思ったわ。" },
                new[] { "負けそうになって、電源切ったろ。", "……いや、責めてないぞ。俺も小学生のころ、ファミコンでやった。" },
            };
            var taunt = taunts[random.NextInt(taunts.Length)];
            var nodes = new List<DialogueNode>
            {
                Line(Aki, taunt[0]),
                Line(Aki, taunt[1]),
                Line(Aki, continued
                    ? "セーブしてないところまでは、なかったことになってるからな。"
                    : "で、また最初からか。……お前らしいな。"),
            };
            return Make("talk_quit_taunt", nodes);
        }

        // ---- 部品 ----

        /// <summary>会話にする。定義順に進むように、ノードに番号の id を付ける（id が無いと次のノードが見つからない）。</summary>
        private static DialogueDef Make(string id, List<DialogueNode> nodes)
        {
            for (var i = 0; i < nodes.Count; i++)
            {
                nodes[i].Id = "n" + i;
            }

            return new DialogueDef(id, nodes);
        }

        private static T Pick<T>(T[] items, IRandomSource random)
        {
            return items[random.NextInt(items.Length)];
        }

        /// <summary>その手を鍛えるジムのメニュー。</summary>
        private static string GymMenu(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "ベンチプレス";
                case Hand.Choki:
                    return "サンドバッグ";
                default:
                    return "スパーリング";
            }
        }

        private static DialogueNode Line(string speaker, string text)
        {
            return new DialogueNode { Speaker = speaker, Text = text };
        }

        /// <summary>「駅前広場（野良試合）」→「駅前広場」。</summary>
        public static string ShortName(string name)
        {
            var index = name.IndexOf('（');
            return index > 0 ? name.Substring(0, index) : name;
        }

        private static string HandLabel(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "グー";
                case Hand.Choki:
                    return "チョキ";
                default:
                    return "パー";
            }
        }
    }
}

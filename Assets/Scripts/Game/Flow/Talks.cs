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
    /// **セリフは仮**。会話のデータ（dialogues/*.json）はスマホ側で作る約束なので、本番のセリフはそちらで書いてもらい、
    /// ここは「どの場面で、何を材料に話すか」の叩き台にする。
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
            var nodes = new List<DialogueNode>
            {
                Line(null, "LIME で、あきに電話した。"),
                Line(Aki, "おう、どうした？"),
            };

            var hints = FindHints(session);
            if (hints.Count == 0)
            {
                nodes.Add(Line(Aki, "今日は特に何も聞いてないな。"));
                nodes.Add(Line(Aki, "暇なら、ジムで鍛えるか、駅前広場で野良試合でもしてこいよ。"));
            }
            else
            {
                var (place, def) = hints[random.NextInt(hints.Count)];
                var name = ShortName(place.Name);
                if (def.BattleEnemyIds != null && def.BattleEnemyIds.Count > 1)
                {
                    nodes.Add(Line(Aki, name + "で、ジャンブレの大会をやってるらしいぞ。"));
                }
                else
                {
                    string[] forms =
                    {
                        name + "に行ったら、何かイベントをやってるみたいだぞ。",
                        name + "で、何かあるらしいぞ。",
                        name + "のほうが、なんか騒がしいって聞いたな。",
                    };
                    nodes.Add(Line(Aki, forms[random.NextInt(forms.Length)]));
                }

                nodes.Add(Line(Aki, "まあ、行くかどうかはお前しだいだ。"));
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
                Line(Shal, "はいどうも〜！　ゲームオーバー反省会のお時間でーす！"),
                Line(Aki, enemyName + "に負けて、トーナメント敗退。……まあ、そういうこともある。"),
            };

            if (gameOverCount >= 5 && gameOverCount % 5 == 0)
            {
                nodes.Add(Line(Shal, gameOverCount + "回目！？　コメント欄が「またか」で埋まってるんだけど！"));
            }
            else if (gameOverCount >= 2)
            {
                nodes.Add(Line(Shal, "これで" + gameOverCount + "回目だね。プレイヤーさん、そろそろ本気出そ？"));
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
            }

            if (gameOverCount == 1)
            {
                nodes.Add(Line(Aki, "今回はおまけだ。でも、次からはペナルティがあるからな。"));
            }
            else if (gameOverCount >= 5 && gameOverCount % 5 == 0)
            {
                nodes.Add(Line(Aki, "約束どおりペナルティだ。……しかも今回は重いぞ。"));
            }
            else
            {
                nodes.Add(Line(Aki, "約束どおり、ペナルティだ。経験値はもらっていくぞ。"));
            }

            nodes.Add(Line(Aki, "じゃあ、やり直すぞ。"));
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
                advice.Add(Line(Aki, "ジムで" + HandLabel(weakest) + "も鍛えとけ。弱い手があると、そこを狙われる。"));
            }

            var deck = PlayerLoadout.Build(database, progress);
            if (advice.Count < 4 && stats.CostCapacity - deck.TotalCost >= 3)
            {
                advice.Add(Line(Shal, "ジャケッチのメモリ、" + (stats.CostCapacity - deck.TotalCost) + "も余ってるよ！　もったいなーい！"));
                advice.Add(Line(Aki, "覚えたアーツは、ジャケッチでちゃんとセットしとけ。"));
            }

            if (advice.Count < 4 && deck.Ability == null)
            {
                advice.Add(Line(Shal, "てか、チャーム付けてなくない？　付けよ？"));
            }

            var averageLevel = hands.Average(h => stats[h].Level);
            if (advice.Count < 4 && averageLevel < 8)
            {
                advice.Add(Line(Aki, "そもそもレベルが足りてない。HP が少ないと、何回か負けただけで終わる。"));
                advice.Add(Line(Yankee, "駅前広場で野良試合でもして、経験値を稼いでこいや。"));
            }

            if (advice.Count == 0)
            {
                advice.Add(Line(Aki, "育て方は悪くない。あとは読みだな。相手の出す手のクセを見ろ。"));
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

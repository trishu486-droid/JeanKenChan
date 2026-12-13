using System.Collections.Generic;
using System.Text;
using JeanKenChan.Core.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 会話の欄の文の改行（2026-12-09・本人「区切りが変なところがある」「丸まで入れていいよ」）。
    /// 文の幅を測って、こちらで改行を入れる。
    ///   - 行の終わりではみ出す「。」「、」「」」「！」などは、次の行に送らずにその行にぶら下げる（少しはみ出してよい）
    ///   - ほかの行の頭に来てはいけない字（小さい字・ー・… など）は、前の字と一緒に次の行へ送る。「（」などは次の字と一緒に送る
    ///   - 英数字の続き（100 など）は途中で切らない
    ///   - カタカナの言葉（8 字まで）と、短いかっこ書き（「おかわり」など、10 字まで）は途中で切らず、まるごと次の行へ
    /// 幅がまだ決まっていない（画面に出る前）ときは、これまでどおり <see cref="Kinsoku"/> で Unity に折り返しを任せる。
    /// </summary>
    public sealed partial class DialogueScreen
    {
        /// <summary>行の終わりからはみ出してもよい字（ぶら下げ）。</summary>
        private const string HangingChars = "、。，．,.）)］]｝}」』】〕〉》〙〗’”！？!?‼⁇";

        /// <summary>途中で切らないカタカナの言葉の長さ（これより長いものは切ってよい）。</summary>
        private const int KatakanaWordMax = 8;

        /// <summary>途中で切らないかっこ書きの長さ（かっこを入れた字数）。</summary>
        private const int QuoteMax = 10;

        private const string QuoteOpen = "「『（(";
        private const string QuoteClose = "」』）)";

        private string _rawMessage = string.Empty;
        private float _wrappedWidth = -1f;
        private bool _wrapHooked;

        /// <summary>会話の欄の文を出す（改行はこちらで決める）。リッチテキストのタグはそのまま残す。</summary>
        private void SetMessage(string text)
        {
            if (!_wrapHooked)
            {
                _wrapHooked = true;
                // 顔アイコンの出し入れなどで文の幅が変わったら、改行を入れ直す（描く前に入れ直されるのでちらつかない）
                _message.RegisterCallback<GeometryChangedEvent>(_ =>
                {
                    if (!Mathf.Approximately(_message.contentRect.width, _wrappedWidth))
                    {
                        WrapMessage();
                    }
                });
            }

            _rawMessage = text ?? string.Empty;
            WrapMessage();
        }

        private void WrapMessage()
        {
            var width = _message.contentRect.width;
            if (float.IsNaN(width) || width <= 1f || _message.panel == null)
            {
                _wrappedWidth = -1f;
                _message.style.whiteSpace = WhiteSpace.Normal;
                _message.text = _rawMessage.IndexOf('<') >= 0 ? _rawMessage : Kinsoku.Apply(_rawMessage);
                return;
            }

            _wrappedWidth = width;
            _message.style.whiteSpace = WhiteSpace.NoWrap;
            _message.text = Wrap(_rawMessage, width);
        }

        /// <summary>text（タグ入りでもよい）に、幅 maxWidth で改行を入れた文を返す。</summary>
        private string Wrap(string text, float maxWidth)
        {
            text = text.Replace("<nobr>", string.Empty).Replace("</nobr>", string.Empty);

            // 見える字と、元の文での位置（タグは幅 0 として飛ばす）
            var visible = new StringBuilder(text.Length);
            var rawIndex = new List<int>(text.Length);
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] == '<')
                {
                    var close = text.IndexOf('>', i);
                    if (close > i)
                    {
                        i = close;
                        continue;
                    }
                }

                visible.Append(text[i]);
                rawIndex.Add(i);
            }

            var vis = visible.ToString();
            var breaks = new HashSet<int>(PreferPunctuation(vis, maxWidth));
            if (breaks.Count == 0)
            {
                return text;
            }

            var result = new StringBuilder(text.Length + breaks.Count);
            var v = 0;
            for (var i = 0; i < text.Length; i++)
            {
                if (v < rawIndex.Count && rawIndex[v] == i)
                {
                    if (breaks.Contains(v))
                    {
                        result.Append('\n');
                    }

                    v++;
                }

                result.Append(text[i]);
            }

            return result.ToString();
        }

        /// <summary>
        /// 行数が変わらないなら、句読点のところで改行する（handoff 34。2026-12-10・本人「行数変わらず見やすくなるんなら句読点で区切って欲しい」）。
        /// 上の行から順に、いつもの折り返しの位置より前にある句読点（文の終わりは3点・読点などは1点）のうち、
        /// そこで切っても全体の行数が増えないものの中で点がいちばん高いもの（同じなら後ろ）を選ぶ。
        /// 戻り値は改行を入れる位置（見える字の番号。その字から次の行）。
        /// </summary>
        private List<int> PreferPunctuation(string vis, float maxWidth)
        {
            var greedy = Greedy(vis, maxWidth, 0);
            var total = greedy.Count;
            var chosen = new List<int>();
            var start = 0;
            while (chosen.Count < total)
            {
                var rest = Greedy(vis, maxWidth, start);
                if (rest.Count == 0)
                {
                    break;
                }

                var end = rest[0];
                var lineStart = start;
                var hard = vis.LastIndexOf('\n', end - 1, end - start);
                if (hard >= 0)
                {
                    lineStart = hard + 1;
                }

                var best = end;
                var bestScore = BreakScore(vis, end);
                for (var p = end - 1; p >= lineStart + 2; p--)
                {
                    var score = BreakScore(vis, p);
                    if (score <= bestScore || Kinsoku.NotAtLineStart.IndexOf(vis[p]) >= 0 || HangingChars.IndexOf(vis[p]) >= 0)
                    {
                        continue;
                    }

                    if (chosen.Count + 1 + Greedy(vis, maxWidth, p).Count == total)
                    {
                        best = p;
                        bestScore = score;
                    }
                }

                chosen.Add(best);
                start = best;
            }

            return chosen;
        }

        /// <summary>at の字の前で改行したときの点（前の字が文の終わりなら3、読点・閉じかっこなどなら1、ほかは0）。</summary>
        private static int BreakScore(string vis, int at)
        {
            if (at <= 0 || at >= vis.Length)
            {
                return 0;
            }

            var before = vis[at - 1];
            return Kinsoku.SentenceEnd.IndexOf(before) >= 0 ? 3 : Kinsoku.BreakAfter.IndexOf(before) >= 0 ? 1 : 0;
        }

        /// <summary>from の字から始めて、いつもの決まり（ぶら下げ・追い出し）で折り返したときの改行の位置。</summary>
        private List<int> Greedy(string vis, float maxWidth, int from)
        {
            var breaks = new List<int>();
            var lineStart = from;
            for (var i = from; i < vis.Length; i++)
            {
                var c = vis[i];
                if (c == '\n')
                {
                    lineStart = i + 1;
                    continue;
                }

                if (char.IsLowSurrogate(c) || Measure(vis.Substring(lineStart, i - lineStart + 1)) <= maxWidth)
                {
                    continue;
                }

                // ぶら下げ：はみ出した字が「。」などなら、続く「。」「」」ごとその行に残して、そのあとで改行
                if (HangingChars.IndexOf(c) >= 0)
                {
                    var next = i + 1;
                    while (next < vis.Length && HangingChars.IndexOf(vis[next]) >= 0)
                    {
                        next++;
                    }

                    if (next < vis.Length && vis[next] != '\n')
                    {
                        breaks.Add(next);
                        lineStart = next;
                    }

                    i = next - 1;
                    continue;
                }

                // 追い出し：行の頭に来てはいけない字は前の字と、「（」などは次の字と一緒に次の行へ
                var at = i;
                while (at - 1 > lineStart && (Kinsoku.NotAtLineStart.IndexOf(vis[at]) >= 0 ||
                                              Kinsoku.NotAtLineEnd.IndexOf(vis[at - 1]) >= 0 ||
                                              char.IsLowSurrogate(vis[at]) ||
                                              IsWordChar(vis[at - 1]) && IsWordChar(vis[at])))
                {
                    at--;
                }

                if (at <= lineStart)
                {
                    at = i;
                }

                at = KeepWordsTogether(vis, lineStart, at);
                if (at <= lineStart)
                {
                    continue; // 1字でも入らない幅。そのまま
                }

                breaks.Add(at);
                lineStart = at;
                i = at; // この字から次の行。次の字から測り直す（この字だけで入らないことは無い）
            }

            return breaks;
        }

        /// <summary>
        /// 改行する位置 at が、カタカナの言葉や短いかっこ書きの途中なら、その頭まで戻す
        /// （戻すと行の頭から1字も残らないときは戻さない）。
        /// </summary>
        private static int KeepWordsTogether(string vis, int lineStart, int at)
        {
            // かっこ書きの途中：前に開きかっこがあって、閉じかっこがすぐ先にある
            for (var k = at - 1; k > lineStart && at - k < QuoteMax; k--)
            {
                if (QuoteClose.IndexOf(vis[k]) >= 0)
                {
                    break;
                }

                if (QuoteOpen.IndexOf(vis[k]) >= 0)
                {
                    var close = vis.IndexOfAny(QuoteClose.ToCharArray(), at);
                    if (close >= 0 && close - k < QuoteMax)
                    {
                        return k;
                    }

                    break;
                }
            }

            // カタカナの言葉の途中
            if (at < vis.Length && IsKatakana(vis[at]) && IsKatakana(vis[at - 1]))
            {
                var start = at - 1;
                while (start - 1 >= lineStart && IsKatakana(vis[start - 1]))
                {
                    start--;
                }

                var end = at;
                while (end + 1 < vis.Length && IsKatakana(vis[end + 1]))
                {
                    end++;
                }

                if (end - start + 1 <= KatakanaWordMax && start > lineStart)
                {
                    // 言葉の前が「（」などなら、それも一緒に送る
                    return start - 1 > lineStart && Kinsoku.NotAtLineEnd.IndexOf(vis[start - 1]) >= 0 ? start - 1 : start;
                }
            }

            return at;
        }

        /// <summary>カタカナ（ー を入れる。・ は区切りなので入れない）。</summary>
        private static bool IsKatakana(char c)
        {
            return c >= '\u30A1' && c <= '\u30FA' || c == 'ー' || c >= '\u31F0' && c <= '\u31FF';
        }

        private float Measure(string text)
        {
            return _message.MeasureTextSize(text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
        }

        private static bool IsWordChar(char c)
        {
            return c < 128 && char.IsLetterOrDigit(c) || c >= '０' && c <= '９' || c >= 'Ａ' && c <= 'ｚ';
        }
    }
}

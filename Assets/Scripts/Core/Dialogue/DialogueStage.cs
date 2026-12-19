using System;
using System.Collections.Generic;

namespace JeanKenChan.Core.Dialogue
{
    /// <summary>
    /// 会話画面に「今だれの、どの表情を出すか」を決める。描画はしないので、そのままテストできる。
    ///
    /// 決まり:
    /// - 主人公以外が話すと、その人の立ち絵に切り替わる
    /// - 主人公が話しても、ナレーションでも、立ち絵はそのまま（主人公は顔アイコンで出す）
    /// - 表情の指定が無いセリフは、その人の直前の表情を引き継ぐ（初登場なら通常顔）
    /// - 背景が変わるノード（場面転換）では、前の場面の立ち絵を消す
    /// - 立ち絵を出さない人（<see cref="HasNoPortrait"/>。元カノ）が話すときは、立ち絵を消して名前と文だけ出す
    /// - LIME の電話（ノードの <see cref="DialogueNode.Call"/>）：かかってきたら立ち絵を消し、電話の相手が話しても立ち絵は出さない。
    ///   相手の表情はスマホのアイコン（<see cref="CallerExpression"/>）に出す。"end" のノードで切れる
    /// - 並び（ノードの <see cref="DialogueNode.Cast"/>。2026-12-13）：書いたノードから、左から最大3人を並べる（<see cref="Cast"/>）。
    ///   並んでいる人が話すと、その人だけ明るく、ほかの人は少し暗く（<see cref="CastMember.IsDimmed"/>）。
    ///   主人公・心の声・お知らせ・名前の無い声・電話の相手のときは、全員ふつうの明るさ。
    ///   並びから外された人は <see cref="CastLeaving"/> に入る（薄くなって消える）。場面転換と電話で並びは消える。
    ///   並んでいない人が話したら、並びをやめて今までどおりその人1人を出す（台本の書きもれ。テストで見つける）
    /// - イベントCG（背景のIDが "cg_" で始まる。2026-12-19）：その背景のあいだは立ち絵も並びも出さない（絵に人が描いてあるので）。
    ///   名前と文だけ出す。表情は覚えておく。次に背景が変わったら元どおり
    /// </summary>
    /// <summary>並んでいる1人。</summary>
    public sealed class CastMember
    {
        public CastMember(string id, string expression, bool isDimmed)
        {
            Id = id;
            Expression = expression;
            IsDimmed = isDimmed;
        }

        public string Id { get; }

        public string Expression { get; }

        /// <summary>しゃべっていないので少し暗くする。</summary>
        public bool IsDimmed { get; }
    }

    public sealed class DialogueStage
    {
        public const string PlayerId = "player";
        public const string DefaultExpression = "normal";

        /// <summary>立ち絵を出さない人。元カノは顔を見せない（プロローグの雨の場面。2026-12-06）。</summary>
        private static readonly HashSet<string> NoPortraitIds = new HashSet<string>(StringComparer.Ordinal) { "ex_girlfriend" };

        /// <summary>
        /// 名前の無い声（子どもたち・観客・常連・医者・アナウンサー・店員など。2026-12-10）。
        /// 話しても立ち絵は変えない（今出ている人の立ち絵をそのまま残す）。名前と文だけ出す。
        /// </summary>
        private static readonly HashSet<string> VoiceIds = new HashSet<string>(StringComparer.Ordinal)
        {
            "kids", "crowd", "regular", "doctor", "newscaster", "clerk",
        };

        /// <summary>立ち絵を変えない、名前の無い声か。</summary>
        public static bool IsVoice(string characterId) => characterId != null && VoiceIds.Contains(characterId);

        /// <summary>イベントCG（人が描いてある一枚絵）の背景か。CGのあいだは立ち絵を出さない。</summary>
        public static bool IsEventCg(string backgroundId) =>
            backgroundId != null && backgroundId.StartsWith(EventCgPrefix, StringComparison.Ordinal);

        public const string EventCgPrefix = "cg_";

        /// <summary>今の背景がイベントCGで、立ち絵を出していない。</summary>
        public bool ShowingEventCg { get; private set; }

        /// <summary>立ち絵を出さない人か。</summary>
        public static bool HasNoPortrait(string characterId) => characterId != null && NoPortraitIds.Contains(characterId);

        private readonly Dictionary<string, string> _lastExpressions =
            new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>立ち絵を出している登場キャラ。まだ誰も出ていなければ null。</summary>
        public string PortraitCharacterId { get; private set; }

        /// <summary>並び（左から）。並べていないときは空（立ち絵は <see cref="PortraitCharacterId"/> の1人）。</summary>
        public IReadOnlyList<CastMember> Cast => _cast;

        public bool HasCast => _cast.Count > 0;

        /// <summary>このノードで並びから外された人（薄くなって消える）。</summary>
        public IReadOnlyList<string> CastLeaving { get; private set; } = Array.Empty<string>();

        /// <summary>並んでいない人が話したので、並びをやめた（台本の書きもれ）。</summary>
        public bool CastBroken { get; private set; }

        private List<CastMember> _cast = new List<CastMember>();

        /// <summary>立ち絵の表情。</summary>
        public string PortraitExpression { get; private set; }

        /// <summary>今のセリフの話し手。ナレーションなら null。</summary>
        public string SpeakerId { get; private set; }

        /// <summary>今のセリフが主人公のものなら、その表情（顔アイコン用）。それ以外は null。</summary>
        public string PlayerFaceExpression { get; private set; }

        public bool IsNarration => SpeakerId == null;

        /// <summary>電話の相手。通話中でなければ null。</summary>
        public string CallerId { get; private set; }

        public bool InCall => CallerId != null;

        /// <summary>電話の相手の表情（スマホのアイコン用）。通話中でなければ null。</summary>
        public string CallerExpression { get; private set; }

        /// <summary>このノードで電話がかかってきた（スマホの枠を出して呼び出し音。出たら通話中）。</summary>
        public bool CallStarted { get; private set; }

        /// <summary>このノードを出す前に電話が切れた（切れた音と「通話終了」、スマホの枠をしまう）。</summary>
        public bool CallEnded { get; private set; }

        public void Show(DialogueNode node)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            SpeakerId = string.IsNullOrEmpty(node.Speaker) ? null : node.Speaker;
            PlayerFaceExpression = null;
            CallStarted = false;
            CallEnded = false;
            CastLeaving = Array.Empty<string>();
            CastBroken = false;

            if (node.Call == DialogueNode.CallEnd)
            {
                HangUp();
            }
            else if (!string.IsNullOrEmpty(node.Call))
            {
                CallerId = node.Call;
                CallerExpression = ResolveExpression(CallerId, null);
                CallStarted = true;
                ClearPortrait();
            }

            if (!string.IsNullOrEmpty(node.Background))
            {
                ClearPortrait();
                ShowingEventCg = IsEventCg(node.Background);
            }

            if (ShowingEventCg)
            {
                ShowOverEventCg(node);
                return;
            }

            if (node.Cast != null)
            {
                SetCast(node.Cast);
            }

            if (SpeakerId == null)
            {
                LightAll();
                return;
            }

            var expression = ResolveExpression(SpeakerId, node.Expression);
            if (HasCast && !HasNoPortrait(SpeakerId))
            {
                if (SpeakerId == PlayerId || SpeakerId == CallerId || IsVoice(SpeakerId))
                {
                    LightAll();
                }
                else if (IndexInCast(SpeakerId) >= 0)
                {
                    LightOnly(SpeakerId);
                    return;
                }
                else
                {
                    CastBroken = true;
                    _cast = new List<CastMember>();
                }
            }

            if (SpeakerId == PlayerId)
            {
                PlayerFaceExpression = expression;
                return;
            }

            if (SpeakerId == CallerId)
            {
                CallerExpression = expression;
                return;
            }

            if (IsVoice(SpeakerId))
            {
                return;
            }

            if (HasNoPortrait(SpeakerId))
            {
                ClearPortrait();
                return;
            }

            PortraitCharacterId = SpeakerId;
            PortraitExpression = expression;
        }

        /// <summary>イベントCGのあいだ：立ち絵は出さず、主人公の顔アイコンと電話の相手の表情だけ変える。</summary>
        private void ShowOverEventCg(DialogueNode node)
        {
            if (node.Cast != null)
            {
                foreach (var entry in node.Cast)
                {
                    var expression = DialogueNode.CastExpression(entry);
                    if (expression != null)
                    {
                        _lastExpressions[DialogueNode.CastId(entry)] = expression;
                    }
                }
            }

            if (SpeakerId == null)
            {
                return;
            }

            var resolved = ResolveExpression(SpeakerId, node.Expression);
            if (SpeakerId == PlayerId)
            {
                PlayerFaceExpression = resolved;
            }
            else if (SpeakerId == CallerId)
            {
                CallerExpression = resolved;
            }
        }

        /// <summary>電話を切る（"end" のノードのほか、通話中のまま会話が終わったときにも呼ぶ）。通話中でなければ何もしない。</summary>
        public void HangUp()
        {
            if (CallerId == null)
            {
                return;
            }

            CallerId = null;
            CallerExpression = null;
            CallEnded = true;
        }

        /// <summary>立ち絵を消す（場面転換など）。並びも消す。表情の記憶は残す。</summary>
        public void ClearPortrait()
        {
            PortraitCharacterId = null;
            PortraitExpression = null;
            _cast = new List<CastMember>();
        }

        private void SetCast(IReadOnlyList<string> entries)
        {
            var ids = new List<string>();
            foreach (var entry in entries)
            {
                var id = DialogueNode.CastId(entry);
                ids.Add(id);
                var expression = DialogueNode.CastExpression(entry);
                if (expression != null)
                {
                    _lastExpressions[id] = expression;
                }
            }

            var leaving = new List<string>();
            foreach (var member in _cast)
            {
                if (!Contains(ids, member.Id))
                {
                    leaving.Add(member.Id);
                }
            }

            if (_cast.Count == 0 && PortraitCharacterId != null && !Contains(ids, PortraitCharacterId))
            {
                leaving.Add(PortraitCharacterId);
            }

            CastLeaving = leaving;
            _cast = new List<CastMember>();
            foreach (var id in ids)
            {
                _cast.Add(new CastMember(id, ResolveExpression(id, null), false));
            }

            if (_cast.Count > 0)
            {
                PortraitCharacterId = null;
                PortraitExpression = null;
            }
        }

        private void LightAll()
        {
            for (var i = 0; i < _cast.Count; i++)
            {
                _cast[i] = new CastMember(_cast[i].Id, _cast[i].Expression, false);
            }
        }

        private void LightOnly(string speakerId)
        {
            for (var i = 0; i < _cast.Count; i++)
            {
                var id = _cast[i].Id;
                var expression = id == speakerId ? ResolveExpression(id, null) : _cast[i].Expression;
                _cast[i] = new CastMember(id, expression, id != speakerId);
            }
        }

        private int IndexInCast(string id)
        {
            for (var i = 0; i < _cast.Count; i++)
            {
                if (_cast[i].Id == id)
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool Contains(IReadOnlyList<string> ids, string id)
        {
            foreach (var item in ids)
            {
                if (item == id)
                {
                    return true;
                }
            }

            return false;
        }

        private string ResolveExpression(string characterId, string requested)
        {
            if (!string.IsNullOrEmpty(requested))
            {
                _lastExpressions[characterId] = requested;
                return requested;
            }

            return _lastExpressions.TryGetValue(characterId, out var last) ? last : DefaultExpression;
        }
    }
}

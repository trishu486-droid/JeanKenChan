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
    /// </summary>
    public sealed class DialogueStage
    {
        public const string PlayerId = "player";
        public const string DefaultExpression = "normal";

        /// <summary>立ち絵を出さない人。元カノは顔を見せない（プロローグの雨の場面。2026-12-06）。</summary>
        private static readonly HashSet<string> NoPortraitIds = new HashSet<string>(StringComparer.Ordinal) { "ex_girlfriend" };

        /// <summary>立ち絵を出さない人か。</summary>
        public static bool HasNoPortrait(string characterId) => characterId != null && NoPortraitIds.Contains(characterId);

        private readonly Dictionary<string, string> _lastExpressions =
            new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>立ち絵を出している登場キャラ。まだ誰も出ていなければ null。</summary>
        public string PortraitCharacterId { get; private set; }

        /// <summary>立ち絵の表情。</summary>
        public string PortraitExpression { get; private set; }

        /// <summary>今のセリフの話し手。ナレーションなら null。</summary>
        public string SpeakerId { get; private set; }

        /// <summary>今のセリフが主人公のものなら、その表情（顔アイコン用）。それ以外は null。</summary>
        public string PlayerFaceExpression { get; private set; }

        public bool IsNarration => SpeakerId == null;

        public void Show(DialogueNode node)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            SpeakerId = string.IsNullOrEmpty(node.Speaker) ? null : node.Speaker;
            PlayerFaceExpression = null;

            if (!string.IsNullOrEmpty(node.Background))
            {
                ClearPortrait();
            }

            if (SpeakerId == null)
            {
                return;
            }

            var expression = ResolveExpression(SpeakerId, node.Expression);
            if (SpeakerId == PlayerId)
            {
                PlayerFaceExpression = expression;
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

        /// <summary>立ち絵を消す（場面転換など）。表情の記憶は残す。</summary>
        public void ClearPortrait()
        {
            PortraitCharacterId = null;
            PortraitExpression = null;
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

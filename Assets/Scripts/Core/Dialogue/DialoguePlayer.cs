using System;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Dialogue
{
    /// <summary>
    /// 会話の再生位置を進める状態機械。描画はしないので、そのままテストできる。
    /// 選択肢のあるノードでは <see cref="Choose"/> を、それ以外では <see cref="Advance"/> を呼ぶ。
    /// </summary>
    public sealed class DialoguePlayer
    {
        private readonly DialogueDef _def;
        private readonly GameProgress _progress;

        public DialoguePlayer(DialogueDef def, GameProgress progress)
        {
            _def = def ?? throw new ArgumentNullException(nameof(def));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            Current = SkipHidden(def.StartNode);
        }

        /// <summary>選択肢の効果などを書き込む進行状況。</summary>
        public GameProgress Progress => _progress;

        /// <summary>今表示すべきノード。会話が終わると null。</summary>
        public DialogueNode Current { get; private set; }

        public bool IsFinished => Current == null;

        /// <summary>選択肢を待っている状態か。</summary>
        public bool IsWaitingForChoice => Current != null && Current.HasChoices;

        /// <summary>次のノードへ進む。選択肢待ちのときは例外。</summary>
        public void Advance()
        {
            if (Current == null)
            {
                return;
            }

            if (Current.HasChoices)
            {
                throw new InvalidOperationException("選択肢のあるノードでは Choose を呼んでください。");
            }

            Current = SkipHidden(NextOf(Current, Current.Next));
        }

        /// <summary>選択肢を選び、その効果を進行状況に反映して次へ進む。</summary>
        public EventOutcome Choose(int index)
        {
            if (Current == null || !Current.HasChoices)
            {
                throw new InvalidOperationException("選択肢がありません。");
            }

            if (index < 0 || index >= Current.Choices.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "選択肢の番号が範囲外です。");
            }

            var choice = Current.Choices[index];
            var outcome = new EventOutcome { EventId = _def.Id, DialogueId = _def.Id };
            EffectsApplier.Apply(choice.Effects, _progress, outcome);
            Current = SkipHidden(NextOf(Current, choice.Next));
            return outcome;
        }

        /// <summary>
        /// フラグの条件を満たさないノードを飛ばす。飛ばしたノードの next・end はそのまま使う
        /// （end のノードを飛ばしたら会話は終わる）。
        /// </summary>
        private DialogueNode SkipHidden(DialogueNode node)
        {
            var guard = 0;
            while (node != null && !IsVisible(node))
            {
                if (++guard > _def.Nodes.Count)
                {
                    throw new InvalidOperationException("会話 " + _def.Id + " で、条件つきのノードが循環しています。");
                }

                node = NextOf(node, node.Next);
            }

            return node;
        }

        private bool IsVisible(DialogueNode node)
        {
            if (node.FlagsRequired != null)
            {
                foreach (var flag in node.FlagsRequired)
                {
                    if (!_progress.Flags.Contains(flag))
                    {
                        return false;
                    }
                }
            }

            if (node.FlagsForbidden != null)
            {
                foreach (var flag in node.FlagsForbidden)
                {
                    if (_progress.Flags.Contains(flag))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private DialogueNode NextOf(DialogueNode from, string explicitNext)
        {
            if (from != null && from.IsEnd && string.IsNullOrEmpty(explicitNext))
            {
                return null;
            }

            if (!string.IsNullOrEmpty(explicitNext))
            {
                var node = _def.Find(explicitNext);
                if (node == null)
                {
                    throw new InvalidOperationException(
                        "会話 " + _def.Id + " にノード " + explicitNext + " がありません。");
                }

                return node;
            }

            // 明示的な遷移先が無ければ定義順で次へ。最後まで来たら終了。
            var index = _def.IndexOf(from);
            if (index < 0 || index + 1 >= _def.Nodes.Count)
            {
                return null;
            }

            return _def.Nodes[index + 1];
        }
    }
}

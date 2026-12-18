using System;
using System.Collections.Generic;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Minigame;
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

            if (Current.HasMinigame)
            {
                throw new InvalidOperationException("ミニゲームのあるノードでは FinishMinigame を呼んでください。");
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

        /// <summary>ミニゲームの結果を待っている状態か（セリフを出したあと、ミニゲームを遊ぶ）。</summary>
        public bool IsWaitingForMinigame => Current != null && Current.HasMinigame;

        /// <summary>
        /// ミニゲームが終わったら呼ぶ。いちばん大きく作れたちびの番号（0 から）でランクを決め、ランクのフラグ（ほかのランクのフラグは消す）と景品を入れて、次のノードへ進む。
        /// 景品の好感度の "partner" は <paramref name="partnerHeroine"/> に入る（null ならその分は入らない）。
        /// </summary>
        public MinigameResult FinishMinigame(MinigameDef minigame, int reachedPiece, string partnerHeroine)
        {
            if (!IsWaitingForMinigame)
            {
                throw new InvalidOperationException("ミニゲームのノードではありません。");
            }

            if (minigame == null || minigame.Id != Current.Minigame)
            {
                throw new ArgumentException("このノードのミニゲームは " + Current.Minigame + " です。", nameof(minigame));
            }

            foreach (var other in minigame.Ranks)
            {
                if (!string.IsNullOrEmpty(other.Flag))
                {
                    _progress.Flags.Remove(other.Flag);
                }
            }

            reachedPiece = Math.Max(0, Math.Min(reachedPiece, minigame.Pieces.Count - 1));
            _progress.Flags.Add(minigame.PlayedFlag);
            var rank = minigame.RankFor(reachedPiece);
            var outcome = new EventOutcome { EventId = _def.Id, DialogueId = _def.Id };
            if (rank != null)
            {
                if (!string.IsNullOrEmpty(rank.Flag))
                {
                    _progress.Flags.Add(rank.Flag);
                }

                EffectsApplier.Apply(ForPartner(rank.Effects, partnerHeroine), _progress, outcome);
            }

            Current = SkipHidden(NextOf(Current, Current.Next));
            return new MinigameResult(reachedPiece, rank, outcome);
        }

        private static EventEffects ForPartner(EventEffects effects, string partnerHeroine)
        {
            if (effects?.Affection == null || !effects.Affection.ContainsKey(MinigameDef.PartnerHeroine))
            {
                return effects;
            }

            var affection = new Dictionary<string, int>();
            foreach (var pair in effects.Affection)
            {
                var heroine = pair.Key == MinigameDef.PartnerHeroine ? partnerHeroine : pair.Key;
                if (!string.IsNullOrEmpty(heroine))
                {
                    affection[heroine] = (affection.TryGetValue(heroine, out var sum) ? sum : 0) + pair.Value;
                }
            }

            return new EventEffects
            {
                SetFlags = effects.SetFlags,
                ClearFlags = effects.ClearFlags,
                UnlockAffectionMeter = effects.UnlockAffectionMeter,
                Affection = affection,
                GrantWeaponIds = effects.GrantWeaponIds,
                GrantAbilityIds = effects.GrantAbilityIds,
                EvolveAbilityIds = effects.EvolveAbilityIds,
                EvolveOnlyIfEquipped = effects.EvolveOnlyIfEquipped,
                Trains = effects.Trains,
                Stamina = effects.Stamina,
            };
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

            return node == null ? null : WithVisibleChoices(node);
        }

        /// <summary>
        /// 条件つきの選択肢（2026-12-18）のうち、今出せるものだけを残した写しを返す。
        /// 条件つきの選択肢が無ければ、そのままのノードを返す。
        /// </summary>
        private DialogueNode WithVisibleChoices(DialogueNode node)
        {
            if (!node.HasChoices)
            {
                return node;
            }

            var any = false;
            foreach (var choice in node.Choices)
            {
                any |= choice.HasConditions;
            }

            if (!any)
            {
                return node;
            }

            var visible = new List<DialogueChoice>();
            foreach (var choice in node.Choices)
            {
                if (IsVisible(choice.FlagsRequired, choice.FlagsForbidden))
                {
                    visible.Add(choice);
                }
            }

            return node.WithChoices(visible);
        }

        private bool IsVisible(IReadOnlyList<string> required, IReadOnlyList<string> forbidden)
        {
            if (required != null)
            {
                foreach (var flag in required)
                {
                    if (!_progress.Flags.Contains(flag))
                    {
                        return false;
                    }
                }
            }

            if (forbidden != null)
            {
                foreach (var flag in forbidden)
                {
                    if (_progress.Flags.Contains(flag))
                    {
                        return false;
                    }
                }
            }

            return true;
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

            if (node.CharmEquipped != null && _progress.EquippedAbilityId != node.CharmEquipped)
            {
                return false;
            }

            if (node.CharmNotEquipped != null && _progress.EquippedAbilityId == node.CharmNotEquipped)
            {
                return false;
            }

            // 選択肢が条件で全部消えるノードは、出さずに飛ばす（2026-12-18）
            if (node.HasChoices && WithVisibleChoices(node).Choices.Count == 0)
            {
                return false;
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

using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Training
{
    /// <summary>
    /// 1つの手のレベルアップ（演出の札「グー Lv 4 → 5」の1枚）。
    /// 同じ行動で同じ手に何回か経験値が入っても、1つにまとめる（decisions.md「レベルアップの演出」）。
    /// </summary>
    public sealed class HandLevelUp
    {
        public Hand Hand { get; internal set; }

        /// <summary>上がる前のレベル。</summary>
        public int FromLevel { get; internal set; }

        /// <summary>上がったあとのレベル。</summary>
        public int ToLevel { get; internal set; }

        /// <summary>上がったレベルの数。</summary>
        public int Levels => ToLevel - FromLevel;

        /// <summary>このレベルアップで増えた攻撃力。</summary>
        public int AttackGained => Levels * LevelCurve.AttackPerLevel;

        /// <summary>このレベルアップで増えた最大HP。</summary>
        public int MaxHpGained => Levels * LevelCurve.MaxHpPerLevel;
    }

    /// <summary>ひとつの行動で上がった手を、手ごとにまとめる。</summary>
    public static class LevelUpSummary
    {
        /// <summary>
        /// トレーニング・ごほうびの結果から、レベルが上がった手を集める（ジムのほかの手の分も含む）。
        /// 同じ手は1つにまとめ、グー・チョキ・パーの順に返す。上がっていなければ空。
        /// </summary>
        public static List<HandLevelUp> Collect(IEnumerable<TrainingResult> results)
        {
            var levelUps = new List<HandLevelUp>();
            if (results == null)
            {
                return levelUps;
            }

            foreach (var result in results)
            {
                if (result == null)
                {
                    continue;
                }

                foreach (var hand in result.HandResults())
                {
                    if (hand.LeveledUp && hand.Hand.HasValue)
                    {
                        levelUps.Add(new HandLevelUp
                        {
                            Hand = hand.Hand.Value,
                            FromLevel = hand.OldLevel,
                            ToLevel = hand.NewLevel,
                        });
                    }
                }
            }

            return Merge(levelUps);
        }

        /// <summary>
        /// 何回かに分けて集めたレベルアップ（行動の結果とバトルの結果など）を、手ごとに1つにまとめる。
        /// 上がる前はいちばん低いレベル、上がったあとはいちばん高いレベル。グー・チョキ・パーの順。
        /// </summary>
        public static List<HandLevelUp> Merge(params IEnumerable<HandLevelUp>[] groups)
        {
            var byHand = new Dictionary<Hand, HandLevelUp>();
            foreach (var group in groups ?? Array.Empty<IEnumerable<HandLevelUp>>())
            {
                if (group == null)
                {
                    continue;
                }

                foreach (var up in group)
                {
                    if (up == null || up.Levels <= 0)
                    {
                        continue;
                    }

                    if (byHand.TryGetValue(up.Hand, out var merged))
                    {
                        merged.FromLevel = Math.Min(merged.FromLevel, up.FromLevel);
                        merged.ToLevel = Math.Max(merged.ToLevel, up.ToLevel);
                    }
                    else
                    {
                        byHand[up.Hand] = new HandLevelUp { Hand = up.Hand, FromLevel = up.FromLevel, ToLevel = up.ToLevel };
                    }
                }
            }

            var list = new List<HandLevelUp>();
            foreach (var hand in JankenRule.AllHands())
            {
                if (byHand.TryGetValue(hand, out var up))
                {
                    list.Add(up);
                }
            }

            return list;
        }
    }
}

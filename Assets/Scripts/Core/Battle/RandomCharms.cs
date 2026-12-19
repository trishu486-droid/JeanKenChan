using System;
using System.Collections.Generic;
using System.Linq;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// 「ランダムにいくつものチャームが発動する」チャーム（<see cref="AbilityTrigger.RandomCharms"/>）で、上乗せするチャームを選ぶ。
    /// 2026-12-19 本人決定：決勝の井上のチャーム。バトル前の紹介で、読み込んだあとに3つが続けて発動する。
    /// </summary>
    public static class RandomCharms
    {
        /// <summary>
        /// <paramref name="pool"/> から <paramref name="count"/> 個を選ぶ。効果の種類（Trigger）はかぶらない。
        /// 同じ「ランダムに発動」のチャームは選ばない。足りなければあるだけ返す。
        /// </summary>
        public static IReadOnlyList<AbilityDef> Pick(IEnumerable<AbilityDef> pool, int count, IRandomSource random)
        {
            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            var candidates = (pool ?? Enumerable.Empty<AbilityDef>())
                .Where(ability => ability != null && ability.Trigger != AbilityTrigger.RandomCharms)
                .OrderBy(ability => ability.Id, StringComparer.Ordinal)
                .ToList();

            var picked = new List<AbilityDef>();
            while (picked.Count < count && candidates.Count > 0)
            {
                var choice = candidates[random.NextInt(candidates.Count)];
                picked.Add(choice);
                candidates.RemoveAll(ability => ability.Trigger == choice.Trigger);
            }

            return picked;
        }

        /// <summary>
        /// その Fighter が「ランダムに発動」のチャームを付けていれば、上乗せのチャームを選んで付ける。
        /// 付けたものを返す（付けていなければ空）。
        /// </summary>
        public static IReadOnlyList<AbilityDef> Apply(Fighter fighter, IEnumerable<AbilityDef> pool, IRandomSource random)
        {
            var source = fighter?.Ability;
            if (source == null || source.Trigger != AbilityTrigger.RandomCharms)
            {
                return Array.Empty<AbilityDef>();
            }

            var picked = Pick(pool, source.Amount, random);
            fighter.EquipBonusCharms(picked);
            return picked;
        }
    }
}

using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Training
{
    /// <summary>
    /// 特殊能力（チャーム）の入手判定（最初から持っているもの）。
    /// チャームはレベルアップでは手に入らない（2026-12-08 本人）。イベント（大会の賞品、登場人物から教わる、彼女の特典）での入手は
    /// <see cref="Events.EffectsApplier"/> 側で行う。
    /// </summary>
    public static class AbilityUnlockService
    {
        public static List<AbilityDef> GrantInitial(IEnumerable<AbilityDef> catalog, GameProgress progress)
        {
            return Grant(catalog, progress, WeaponUnlockService.ObtainInitial);
        }

        /// <summary>
        /// 手のレベルで覚えるチャーム。今のデータには無い（読み込みでエラーにしている）ので、いつも空。
        /// Unity 側のバトルのデバッグ画面が呼んでいるので残してある。
        /// </summary>
        public static List<AbilityDef> GrantByLevel(IEnumerable<AbilityDef> catalog, GameProgress progress)
        {
            return Grant(catalog, progress, WeaponUnlockService.ObtainLevelUp);
        }

        private static List<AbilityDef> Grant(IEnumerable<AbilityDef> catalog, GameProgress progress, string obtainType)
        {
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var granted = new List<AbilityDef>();
            foreach (var ability in catalog)
            {
                var obtain = ability.Obtain;
                if (obtain == null || obtain.Type != obtainType)
                {
                    continue;
                }

                if (obtainType == WeaponUnlockService.ObtainLevelUp &&
                    (!obtain.Hand.HasValue || progress.Stats[obtain.Hand.Value].Level < obtain.Level))
                {
                    continue;
                }

                if (progress.OwnedAbilityIds.Add(ability.Id))
                {
                    granted.Add(ability);
                }
            }

            return granted;
        }
    }
}

using System;
using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Training
{
    /// <summary>
    /// ウェポンの入手判定。
    /// 「ジムなどで鍛えてメインのレベルを上げると、新しいウェポンを入手できることがある」の部分。
    /// イベントによる入手は <see cref="Events.EventRunner"/> 側で行う。
    /// </summary>
    public static class WeaponUnlockService
    {
        public const string ObtainInitial = "initial";
        public const string ObtainLevelUp = "levelUp";

        /// <summary>最初から持っているウェポンを配る。新しく手に入った分を返す。</summary>
        public static List<WeaponDef> GrantInitial(IEnumerable<WeaponDef> catalog, GameProgress progress)
        {
            return Grant(catalog, progress, ObtainInitial);
        }

        /// <summary>今のレベルで入手できるウェポンを配る。新しく手に入った分を返す。</summary>
        public static List<WeaponDef> GrantByLevel(IEnumerable<WeaponDef> catalog, GameProgress progress)
        {
            return Grant(catalog, progress, ObtainLevelUp);
        }

        private static List<WeaponDef> Grant(IEnumerable<WeaponDef> catalog, GameProgress progress, string obtainType)
        {
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var granted = new List<WeaponDef>();
            foreach (var weapon in catalog)
            {
                var obtain = weapon.Obtain;
                if (obtain == null || obtain.Type != obtainType)
                {
                    continue;
                }

                if (obtainType == ObtainLevelUp)
                {
                    if (!obtain.Hand.HasValue || progress.Stats[obtain.Hand.Value].Level < obtain.Level)
                    {
                        continue;
                    }
                }

                if (progress.OwnedWeaponIds.Add(weapon.Id))
                {
                    granted.Add(weapon);
                }
            }

            return granted;
        }
    }
}

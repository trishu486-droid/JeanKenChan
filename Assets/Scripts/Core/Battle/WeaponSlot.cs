using System;

namespace JeanKenChan.Core.Battle
{
    /// <summary>ウェポンの種類。</summary>
    public enum WeaponSlot
    {
        /// <summary>何回でも使える基本攻撃。</summary>
        Main = 0,

        /// <summary>使うとクールダウンが入る。高威力・封じ・バフなど。</summary>
        Sub = 1,

        /// <summary>スペシャルゲージを消費して使う。勝てば大ダメージ、負ければ不発。</summary>
        Special = 2,
    }

    public static class WeaponSlotId
    {
        public const string Main = "main";
        public const string Sub = "sub";
        public const string Special = "special";

        public static string ToId(WeaponSlot slot)
        {
            switch (slot)
            {
                case WeaponSlot.Main:
                    return Main;
                case WeaponSlot.Sub:
                    return Sub;
                case WeaponSlot.Special:
                    return Special;
                default:
                    throw new ArgumentOutOfRangeException(nameof(slot), slot, "未知のスロットです。");
            }
        }

        public static bool TryParse(string id, out WeaponSlot slot)
        {
            switch (id)
            {
                case Main:
                    slot = WeaponSlot.Main;
                    return true;
                case Sub:
                    slot = WeaponSlot.Sub;
                    return true;
                case Special:
                    slot = WeaponSlot.Special;
                    return true;
                default:
                    slot = WeaponSlot.Main;
                    return false;
            }
        }
    }
}

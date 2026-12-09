using System;

namespace JeanKenChan.Core.Training
{
    /// <summary>レベルアップに必要な経験値。バランス調整の入口としてここだけを触る。</summary>
    public static class LevelCurve
    {
        public const int MaxLevel = 20;

        /// <summary>
        /// レベルが1つ上がるごとに増える最大HP。
        /// これが 0 だと、鍛えて攻撃力だけが上がり、試合が短くなって運の比重が増す
        /// （＝育てた手応えが出ない）ので、HP も一緒に伸ばしている。仮の値。
        /// </summary>
        public const int MaxHpPerLevel = 10;

        /// <summary>レベルが <paramref name="newLevel"/> に上がったときに増えるメモリ（2026-12-10。奇数レベルは1、偶数レベルは2）。</summary>
        public static int CostForLevelUp(int newLevel) => newLevel % 2 == 1 ? 1 : 2;

        /// <summary>レベルが <paramref name="newLevel"/> に上がったときに増える会心（2026-12-10。奇数レベルは2、偶数レベルは1）。</summary>
        public static int CriticalForLevelUp(int newLevel) => newLevel % 2 == 1 ? 2 : 1;

        /// <summary>手のレベル1つあたりの攻撃力。ダメージ ＝ アーツの威力 ＋ レベル × これ（2026-12-06）。</summary>
        public const int AttackPerLevel = 3;

        /// <summary><paramref name="level"/> から次のレベルに上がるのに必要な経験値。</summary>
        public static int ExpToNext(int level)
        {
            if (level < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level, "レベルは1以上です。");
            }

            return 10 + (level - 1) * 5;
        }
    }
}

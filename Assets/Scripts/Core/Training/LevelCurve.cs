using System;

namespace JeanKenChan.Core.Training
{
    /// <summary>レベルアップに必要な経験値。バランス調整の入口としてここだけを触る。</summary>
    public static class LevelCurve
    {
        public const int MaxLevel = 20;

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

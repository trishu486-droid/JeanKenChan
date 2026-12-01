using System;
using System.Collections.Generic;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// あらかじめ決めた値を順番に返す乱数。テスト専用。
    /// 値を使い切ったあとは <see cref="Fallback"/> を返し続ける。
    /// </summary>
    public sealed class QueuedRandom : IRandomSource
    {
        private readonly Queue<int> _values;

        public QueuedRandom(params int[] values)
        {
            _values = new Queue<int>(values ?? Array.Empty<int>());
        }

        public int Fallback { get; set; }

        public int NextInt(int maxExclusive)
        {
            var value = _values.Count > 0 ? _values.Dequeue() : Fallback;
            return value % maxExclusive;
        }
    }
}

using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Training
{
    /// <summary>トレーニングで得られる上昇値。</summary>
    public sealed class TrainingGain
    {
        public int Exp { get; set; }

        public int Attack { get; set; }

        public int Critical { get; set; }

        public int Haste { get; set; }

        /// <summary>メインステータス「コスト」の上昇値。</summary>
        public int Cost { get; set; }
    }

    /// <summary>ぶらつき先1件の固定データ。places.json の1要素に対応する。</summary>
    public sealed class PlaceDef
    {
        public string Id { get; set; }

        public string Name { get; set; }

        /// <summary>鍛えられる手。コスト専用の施設（ジムなど）では null。</summary>
        public Hand? TrainsHand { get; set; }

        /// <summary>行ける行動枠。空ならいつでも行ける。</summary>
        public IReadOnlyList<TimeSlot> TimeSlots { get; set; } = Array.Empty<TimeSlot>();

        public TrainingGain Gain { get; set; } = new TrainingGain();

        public bool IsOpenAt(TimeSlot slot)
        {
            if (TimeSlots == null || TimeSlots.Count == 0)
            {
                return true;
            }

            foreach (var allowed in TimeSlots)
            {
                if (allowed == slot)
                {
                    return true;
                }
            }

            return false;
        }

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}

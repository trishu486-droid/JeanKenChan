using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Training
{
    /// <summary>
    /// トレーニングで得られる上昇値。手の経験値・会心（全体）・コスト（メモリの上限）だけ。
    /// データに残っている古い attack / haste は読まない（2026-12-06 に無くした）。
    /// </summary>
    public sealed class TrainingGain
    {
        public int Exp { get; set; }

        /// <summary>
        /// 鍛える手（<see cref="PlaceDef.TrainsHand"/>）以外の手に入る経験値（2026-12-07。places.json の "sideExp"）。
        /// 鍛える手が無い場所（ジムのランニングなど）では、グー・チョキ・パー全部に入る。
        /// </summary>
        public int SideExp { get; set; }

        /// <summary>
        /// 手ごとの経験値（2026-12-10。places.json の "handExp": { "gu": 9, "choki": 3 }）。書いてあるときは <see cref="PlaceDef.TrainsHand"/>・
        /// <see cref="Exp"/>・<see cref="SideExp"/> より先に使う。いちばん多く入る手（同じなら グー→チョキ→パー の順）が結果の <c>Hand</c>、ほかは <c>SideResults</c> に入る。
        /// </summary>
        public System.Collections.Generic.IReadOnlyDictionary<string, int> HandExp { get; set; } =
            new System.Collections.Generic.Dictionary<string, int>();

        /// <summary>会心率の上昇値。手ごとではなく全体に入る。</summary>
        public int Critical { get; set; }

        /// <summary>メインステータス「コスト」の上昇値。</summary>
        public int Cost { get; set; }
    }

    /// <summary>
    /// ぶらつき先1件の固定データ。places.json の1要素に対応する。
    ///
    /// ぶらつき先は2段になっている。
    ///   エリア（デンキ街・郊外など）: <see cref="Parent"/> が null。最初に選ぶ
    ///   行き先（ゲーセン・メイドカフェなど）: <see cref="Parent"/> にエリアのIDを持つ。エリアを選んだあとに選ぶ
    /// </summary>
    public sealed class PlaceDef
    {
        public string Id { get; set; }

        public string Name { get; set; }

        /// <summary>属するエリアのID。エリアそのものなら null。</summary>
        public string Parent { get; set; }

        /// <summary>行けるようになるのに必要なフラグ（すべて）。出会いで行き先を増やすのに使う。</summary>
        public IReadOnlyList<string> RequiredFlags { get; set; } = Array.Empty<string>();

        /// <summary>このフラグが1つでも立っていたら行けない（閉店・活動休止など）。</summary>
        public IReadOnlyList<string> ForbiddenFlags { get; set; } = Array.Empty<string>();

        /// <summary>行ける最初の日。</summary>
        public int DayMin { get; set; } = 1;

        /// <summary>行ける最後の日（閉店など）。</summary>
        public int DayMax { get; set; } = int.MaxValue;

        public bool IsArea => string.IsNullOrEmpty(Parent);

        /// <summary>デートでしか行けない場所（2026-12-06）。普段のお出かけの一覧には出ない。</summary>
        public bool DateOnly { get; set; }

        /// <summary>
        /// ここで過ごすのに払う体力（2026-12-08。ジム）。足りなければ行き先の一覧に出ず、行けない。
        /// 払うのはトレーニングをしたときだけ（イベントが起きたら、イベントの "stamina" に従う）。
        /// </summary>
        public int StaminaCost { get; set; }

        /// <summary>体力が足りているか。</summary>
        public bool HasStaminaFor(GameProgress progress)
        {
            return StaminaCost <= 0 || (progress != null && progress.Stamina >= StaminaCost);
        }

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

        /// <summary>今の進行状況で行けるか（昼夜・日付・解放条件）。</summary>
        public bool IsAvailable(GameProgress progress)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var calendar = progress.Calendar;
            if (!IsOpenAt(calendar.Slot) || calendar.Day < DayMin || calendar.Day > DayMax)
            {
                return false;
            }

            if (RequiredFlags != null)
            {
                foreach (var flag in RequiredFlags)
                {
                    if (!progress.Flags.Contains(flag))
                    {
                        return false;
                    }
                }
            }

            if (ForbiddenFlags != null)
            {
                foreach (var flag in ForbiddenFlags)
                {
                    if (progress.Flags.Contains(flag))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}

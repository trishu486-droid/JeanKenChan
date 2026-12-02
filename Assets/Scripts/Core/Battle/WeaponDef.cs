using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>ウェポンの入手条件（固定データ）。</summary>
    public sealed class WeaponObtain
    {
        /// <summary>"initial"（最初から）/ "levelUp" / "event" / "none"（入手しない。対戦相手だけが使う技など）。</summary>
        public string Type { get; set; } = "none";

        /// <summary>levelUp のとき、どの手のレベルで入手するか。</summary>
        public Hand? Hand { get; set; }

        /// <summary>levelUp のときの必要レベル。</summary>
        public int Level { get; set; }

        /// <summary>event のときのイベントID。</summary>
        public string EventId { get; set; }
    }

    /// <summary>ウェポン1件の固定データ。weapons.json の1要素に対応する。</summary>
    public sealed class WeaponDef
    {
        public string Id { get; set; }

        public Hand Hand { get; set; }

        public WeaponSlot Slot { get; set; }

        public string Name { get; set; }

        /// <summary>デッキ構築で消費するコスト。</summary>
        public int Cost { get; set; }

        /// <summary>素の威力。ダメージは威力＋攻撃力で決まる。</summary>
        public int Power { get; set; }

        /// <summary>サブウェポンの再使用までのターン数。</summary>
        public int Cooldown { get; set; }

        /// <summary>スペシャルウェポンの消費ゲージ。0 のときは <see cref="BattleRules.GaugeMax"/> を使う。</summary>
        public int GaugeCost { get; set; }

        public IReadOnlyList<WeaponEffect> Effects { get; set; } = Array.Empty<WeaponEffect>();

        public WeaponObtain Obtain { get; set; }

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}

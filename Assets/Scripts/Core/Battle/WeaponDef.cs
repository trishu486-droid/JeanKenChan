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

        /// <summary>素手のアーツの ID の頭。</summary>
        public const string BareHandIdPrefix = "bare_";

        private static readonly Dictionary<Hand, WeaponDef> BareHands = new Dictionary<Hand, WeaponDef>();

        /// <summary>この ID が素手のアーツか。</summary>
        public bool IsBareHand => Id != null && Id.StartsWith(BareHandIdPrefix, StringComparison.Ordinal);

        /// <summary>
        /// 素手。メインアーツの枠が空の手で戦うときに使う（2026-12-06）。威力0・メモリ0なので、ダメージは攻撃力（レベル × 3）だけ。
        /// weapons.json には無く、覚えるものでもない。
        /// </summary>
        public static WeaponDef BareHand(Hand hand)
        {
            lock (BareHands)
            {
                if (!BareHands.TryGetValue(hand, out var weapon))
                {
                    weapon = new WeaponDef
                    {
                        Id = BareHandIdPrefix + HandId.ToId(hand),
                        Hand = hand,
                        Slot = WeaponSlot.Main,
                        Name = "素手",
                        Cost = 0,
                        Power = 0,
                    };
                    BareHands[hand] = weapon;
                }

                return weapon;
            }
        }

        public override string ToString()
        {
            return Name + "(" + Id + ")";
        }
    }
}

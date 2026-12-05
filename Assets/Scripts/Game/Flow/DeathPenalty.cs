using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using JeanKenChan.Game.Jakecchi;

namespace JeanKenChan.Game.Flow
{
    /// <summary>
    /// ゲームオーバーのペナルティ（デスペナ）。decisions.md の「1日の流れ・メニュー・負けたとき・トレーニング」。
    /// - 1回目は無し
    /// - 2回目から、グー・チョキ・パーの経験値を没収する。足りなくなったらレベルも下がる（最大 HP も下がる）
    /// - レベルが下がって条件を満たさなくなった、レベルアップで覚えたアーツは没収（ジャケッチにセットしていたら外れる）
    /// - 5回目・10回目…（5の倍数）は重く
    /// 没収する量は仮：ふつうの回は手1つにつき1レベル分、5の倍数の回は2レベル分の経験値。
    /// </summary>
    public static class DeathPenalty
    {
        /// <summary>ふつうの回に、手1つから没収するレベルの数（の経験値）。仮の値。</summary>
        public const int LevelsPerPenalty = 1;

        /// <summary>5の倍数の回に、手1つから没収するレベルの数（の経験値）。仮の値。</summary>
        public const int LevelsPerHeavyPenalty = 2;

        public static bool HasPenalty(int gameOverCount) => gameOverCount >= 2;

        public static bool IsHeavy(int gameOverCount) => gameOverCount >= 5 && gameOverCount % 5 == 0;

        /// <summary>ペナルティをかけて、起きたことの文を返す。ペナルティが無い回なら空。</summary>
        public static List<string> Apply(GameDatabase database, GameProgress progress, int gameOverCount)
        {
            var lines = new List<string>();
            if (!HasPenalty(gameOverCount))
            {
                return lines;
            }

            var levels = IsHeavy(gameOverCount) ? LevelsPerHeavyPenalty : LevelsPerPenalty;
            foreach (var hand in JankenRule.AllHands())
            {
                var stats = progress.Stats[hand];
                var before = stats.Level;
                var lost = ExpForLevels(stats.Level, levels);
                var total = System.Math.Max(0, TotalExp(stats) - lost);
                SetTotalExp(stats, total);
                var down = before - stats.Level;
                progress.Stats.MaxHp = System.Math.Max(1, progress.Stats.MaxHp - down * LevelCurve.MaxHpPerLevel);
                var line = HandLabel(hand) + "の経験値 -" + lost;
                if (down > 0)
                {
                    line += "（レベル " + before + " → " + stats.Level + "、最大HP -" + down * LevelCurve.MaxHpPerLevel + "）";
                }

                lines.Add(line);
            }

            lines.AddRange(RevokeArts(database, progress));
            return lines;
        }

        /// <summary>今のレベルから、levels 分下がるのに要る経験値（今のレベルで貯めた分も含む）。</summary>
        private static int ExpForLevels(int level, int levels)
        {
            var amount = 0;
            for (var i = 1; i <= levels; i++)
            {
                var below = level - i;
                amount += below >= 1 ? LevelCurve.ExpToNext(below) : 0;
            }

            // レベル1からは下がらないので、最低でも次のレベルまでの1回分は没収する
            return amount > 0 ? amount : LevelCurve.ExpToNext(1);
        }

        private static int TotalExp(HandStats stats)
        {
            var total = stats.Exp;
            for (var level = 1; level < stats.Level; level++)
            {
                total += LevelCurve.ExpToNext(level);
            }

            return total;
        }

        private static void SetTotalExp(HandStats stats, int total)
        {
            var level = 1;
            while (level < LevelCurve.MaxLevel && total >= LevelCurve.ExpToNext(level))
            {
                total -= LevelCurve.ExpToNext(level);
                level++;
            }

            // 経験値は減らすだけなので、元のレベルより上がることは無い
            stats.Level = System.Math.Min(level, stats.Level);
            stats.Exp = total;
        }

        /// <summary>レベルアップで覚えたアーツのうち、今のレベルでは条件を満たさないものを没収する。</summary>
        private static List<string> RevokeArts(GameDatabase database, GameProgress progress)
        {
            var lines = new List<string>();
            var revoked = new List<WeaponDef>();
            foreach (var weapon in database.WeaponList)
            {
                var obtain = weapon.Obtain;
                if (obtain == null || obtain.Type != WeaponUnlockService.ObtainLevelUp || !obtain.Hand.HasValue)
                {
                    continue;
                }

                if (progress.Stats[obtain.Hand.Value].Level < obtain.Level && progress.OwnedWeaponIds.Remove(weapon.Id))
                {
                    revoked.Add(weapon);
                    lines.Add(weapon.Name + " を忘れてしまった……");
                }
            }

            if (revoked.Count == 0 || !PlayerLoadout.IsManual(progress))
            {
                return lines;
            }

            // 自分で選んだ組み合わせから外す。没収でメインアーツが空いた手には、覚えているメインアーツを入れる
            progress.DeckWeaponIds.RemoveAll(id => revoked.Any(w => w.Id == id));
            foreach (var hand in JankenRule.AllHands())
            {
                var deck = PlayerLoadout.Build(database, progress);
                if (deck.Get(hand, WeaponSlot.Main) == null && revoked.Any(w => w.Hand == hand && w.Slot == WeaponSlot.Main))
                {
                    var main = PlayerLoadout.LearnedArts(database, progress, hand, WeaponSlot.Main).FirstOrDefault();
                    if (main != null)
                    {
                        progress.DeckWeaponIds.Add(main.Id);
                    }
                }
            }

            return lines;
        }

        private static string HandLabel(Hand hand)
        {
            switch (hand)
            {
                case Hand.Gu:
                    return "グー";
                case Hand.Choki:
                    return "チョキ";
                default:
                    return "パー";
            }
        }
    }
}

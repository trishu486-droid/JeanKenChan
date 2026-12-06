using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// 相手がこのターンに出す手を、選ぶ前に知らせてもらえる AI。
    /// 画面側は、主人公の行動が決まったら <see cref="SeeOpponentAction"/> を呼んでから Choose を呼ぶ。
    /// </summary>
    public interface IReadsOpponent
    {
        void SeeOpponentAction(BattleAction action);
    }

    /// <summary>
    /// 宇宙人（裏ボス）の AI。ジャケッチにカバーが付いていないと、ジャケッチを通して手を全部読まれる。
    /// 読んだ手に勝つ手を、その手で使える一番強い技で出す（だから必ず負ける）。
    /// その手が出せないとき（封じられているなど）と、まだ手を知らされていないときは、元の AI に任せる。
    /// 手を必ず当てるのは宇宙人だけ（洗脳されている小山やたぬきは読まない。2026-12-06）。
    /// </summary>
    public sealed class MindReadingStrategy : IBattleStrategy, IReadsOpponent
    {
        private readonly IBattleStrategy _fallback;
        private BattleAction? _seen;

        public MindReadingStrategy(IBattleStrategy fallback)
        {
            _fallback = fallback;
        }

        public void SeeOpponentAction(BattleAction action)
        {
            _seen = action;
        }

        public BattleAction Choose(BattleEngine engine, BattleState state, Fighter self, Fighter opponent)
        {
            var seen = _seen;
            _seen = null;
            if (seen.HasValue)
            {
                var action = SimpleStrategy.BestActionWith(engine, self, JankenRule.WinnerAgainst(seen.Value.Hand));
                if (action.HasValue)
                {
                    return action.Value;
                }
            }

            return _fallback.Choose(engine, state, self, opponent);
        }
    }

    /// <summary>宇宙人とジャケッチのカバーの決まり（decisions.md の「宇宙人とジャケッチの真相」）。</summary>
    public static class AlienRules
    {
        /// <summary>宇宙人の敵 id。</summary>
        public const string EnemyId = "en_alien";

        /// <summary>エドガーがジャケッチにカバーを付けてくれたフラグ。これが無いと手を読まれる。</summary>
        public const string CoverFlag = "jakecchi_cover";

        /// <summary>この敵に、この進行状況で手を読まれるか。</summary>
        public static bool ReadsHands(string enemyId, IReadOnlyCollection<string> flags)
        {
            if (enemyId != EnemyId)
            {
                return false;
            }

            if (flags == null)
            {
                return true;
            }

            foreach (var flag in flags)
            {
                if (flag == CoverFlag)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>データの AI に、手を読むかどうかを重ねた AI を作る。</summary>
        public static IBattleStrategy CreateStrategy(EnemyDef enemy, IReadOnlyCollection<string> flags, IRandomSource random)
        {
            var strategy = BattleStrategies.Create(enemy.Strategy, random);
            return ReadsHands(enemy.Id, flags) ? new MindReadingStrategy(strategy) : strategy;
        }
    }
}

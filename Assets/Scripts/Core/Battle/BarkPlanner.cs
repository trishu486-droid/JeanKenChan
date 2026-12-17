using System;
using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>
    /// 1回のバトルで、相手がいつ何を言うかを決める。
    /// バトルの画面はバトルの始めに <see cref="Begin"/>、ターンの結果が出るたびに <see cref="AfterTurn(TurnResult)"/> を呼び、
    /// null でなければ相手の顔とひとことを出す。
    /// 同じ場面で同じひとことは続けて出さない。ピンチは1回のバトルで1回だけ。
    /// </summary>
    public sealed class BarkPlanner
    {
        private readonly EnemyBarks _barks;
        private readonly string _characterId;
        private readonly int _enemyMaxHp;
        private readonly BarkFrequency _frequency;
        private readonly IRandomSource _random;
        private readonly Dictionary<BarkSituation, int> _lastIndex = new Dictionary<BarkSituation, int>();
        private bool _pinchShown;

        // ときどき出すときの、勝ち・負け・あいこで続けて出した回数（+）／出さなかった回数（-）
        private int _streak;

        public BarkPlanner(EnemyDef enemy, IRandomSource random, BarkFrequency frequency = BarkFrequency.Sometimes)
            : this(enemy?.Barks, BattleBarks.CharacterIdOf(enemy), enemy?.MaxHp ?? 0, random, frequency)
        {
        }

        public BarkPlanner(EnemyBarks barks, string characterId, int enemyMaxHp, IRandomSource random, BarkFrequency frequency = BarkFrequency.Sometimes)
        {
            _barks = barks ?? EnemyBarks.Empty;
            _characterId = characterId;
            _enemyMaxHp = enemyMaxHp;
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _frequency = frequency;
        }

        /// <summary>ひとことが1つも無い相手（町の人の操作キャラ・主人公など）。</summary>
        public bool IsEmpty => _barks.IsEmpty;

        /// <summary>バトルの始めのひとこと。</summary>
        public BarkShow Begin()
        {
            return Show(BarkSituation.Start);
        }

        public BarkShow AfterTurn(TurnResult result)
        {
            if (result == null)
            {
                return null;
            }

            return AfterTurn(result.Outcome, result.EnemyUsedSpecial, result.EnemyHp, result.Status);
        }

        /// <param name="outcome">主人公から見たじゃんけんの結果。</param>
        /// <param name="enemyUsedSpecial">相手がスペシャルを出したか。</param>
        /// <param name="enemyHp">ターンのあとの相手の HP。</param>
        /// <param name="status">ターンのあとの決着。</param>
        public BarkShow AfterTurn(JankenOutcome outcome, bool enemyUsedSpecial, int enemyHp, BattleStatus status)
        {
            var situation = SituationOf(outcome, enemyUsedSpecial, enemyHp, status);
            if (situation == BarkSituation.Pinch)
            {
                _pinchShown = true;
            }

            if (!BattleBarks.IsKeyMoment(situation))
            {
                if (_frequency == BarkFrequency.KeyMoments)
                {
                    return null;
                }

                if (_frequency == BarkFrequency.Sometimes && !SometimesShows())
                {
                    return null;
                }
            }

            return Show(situation);
        }

        /// <summary>半分くらいの確率で出す。ただし2回続けて出さなかったら次は出し、2回続けて出したら次は休む。</summary>
        private bool SometimesShows()
        {
            var show = _streak <= -2 || (_streak < 2 && _random.NextInt(2) == 0);
            _streak = show ? Math.Max(_streak, 0) + 1 : Math.Min(_streak, 0) - 1;
            return show;
        }

        private BarkSituation SituationOf(JankenOutcome outcome, bool enemyUsedSpecial, int enemyHp, BattleStatus status)
        {
            switch (status)
            {
                case BattleStatus.EnemyWin:
                    return BarkSituation.Win;
                case BattleStatus.PlayerWin:
                case BattleStatus.DoubleKnockOut:
                    return BarkSituation.Lose;
            }

            switch (outcome)
            {
                case JankenOutcome.Lose:
                    return enemyUsedSpecial ? BarkSituation.Special : BarkSituation.Hit;
                case JankenOutcome.Win:
                    if (!_pinchShown && _enemyMaxHp > 0 && enemyHp * 3 <= _enemyMaxHp && _barks.For(BarkSituation.Pinch).Count > 0)
                    {
                        return BarkSituation.Pinch;
                    }

                    return BarkSituation.Hurt;
                default:
                    return BarkSituation.Draw;
            }
        }

        private BarkShow Show(BarkSituation situation)
        {
            var lines = _barks.For(situation);
            if (lines.Count == 0)
            {
                return null;
            }

            var index = _random.NextInt(lines.Count);
            if (lines.Count > 1 && _lastIndex.TryGetValue(situation, out var last) && last == index)
            {
                // 続けて同じひとことにならないように、1つずらす
                index = (index + 1 + _random.NextInt(lines.Count - 1)) % lines.Count;
            }

            _lastIndex[situation] = index;
            var line = lines[index];
            return new BarkShow
            {
                Situation = situation,
                Text = line.Text,
                CharacterId = _characterId,
                FaceCandidates = BattleBarks.FaceCandidates(situation, line, _barks),
            };
        }
    }
}

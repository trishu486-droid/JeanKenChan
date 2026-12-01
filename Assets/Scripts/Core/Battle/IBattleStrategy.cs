using System.Collections.Generic;
using JeanKenChan.Core.Janken;

namespace JeanKenChan.Core.Battle
{
    /// <summary>対戦相手の行動選択。チュートリアルのヤンキーから裏ボスまで差し替えて使う。</summary>
    public interface IBattleStrategy
    {
        BattleAction Choose(BattleEngine engine, BattleState state, Fighter self, Fighter opponent);
    }

    /// <summary>
    /// 使える選択の中からランダムに選ぶだけの相手。
    /// スペシャルが撃てるなら優先、次にサブ、無ければメイン。
    /// </summary>
    public sealed class SimpleStrategy : IBattleStrategy
    {
        private readonly IRandomSource _random;

        public SimpleStrategy(IRandomSource random)
        {
            _random = random;
        }

        public BattleAction Choose(BattleEngine engine, BattleState state, Fighter self, Fighter opponent)
        {
            var candidates = new List<BattleAction>();
            foreach (var slot in new[] { WeaponSlot.Special, WeaponSlot.Sub, WeaponSlot.Main })
            {
                foreach (var hand in JankenRule.AllHands())
                {
                    var action = new BattleAction(hand, slot);
                    if (engine.CanAct(self, action).IsAvailable)
                    {
                        candidates.Add(action);
                    }
                }

                if (candidates.Count > 0)
                {
                    break;
                }
            }

            if (candidates.Count == 0)
            {
                // 全ての手が封じられているなど、何も選べない状態。呼び出し側で握る。
                throw new NoAvailableActionException(self.Name + " が選べる行動がありません。");
            }

            return candidates[_random.NextInt(candidates.Count)];
        }
    }

    /// <summary>選べる行動が1つも無い場合。</summary>
    public sealed class NoAvailableActionException : System.Exception
    {
        public NoAvailableActionException(string message) : base(message)
        {
        }
    }
}

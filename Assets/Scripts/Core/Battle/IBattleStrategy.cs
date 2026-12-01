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
    /// 相手の簡易AI。チュートリアルのヤンキーから裏ボスまで、まずはこれで戦う。
    ///
    /// 「まず手をランダムに決め、その手で使える一番強いウェポンを出す」順にしている。
    /// 先にウェポンの種類を決めてしまうと、スペシャルが撃てる状態で持っている手が1つだけのとき、
    /// 毎ターン同じ手しか出さなくなり、相手も同じ手を出し続けるとあいこで永久に終わらなくなる。
    /// じゃんけんの読み合いとしても、手が固定された相手は戦いとして成立しない。
    /// </summary>
    public sealed class SimpleStrategy : IBattleStrategy
    {
        private static readonly WeaponSlot[] SlotPreference =
        {
            WeaponSlot.Special, WeaponSlot.Sub, WeaponSlot.Main,
        };

        private readonly IRandomSource _random;

        public SimpleStrategy(IRandomSource random)
        {
            _random = random;
        }

        public BattleAction Choose(BattleEngine engine, BattleState state, Fighter self, Fighter opponent)
        {
            var hands = new List<Hand>();
            foreach (var hand in JankenRule.AllHands())
            {
                foreach (var slot in SlotPreference)
                {
                    if (engine.CanAct(self, new BattleAction(hand, slot)).IsAvailable)
                    {
                        hands.Add(hand);
                        break;
                    }
                }
            }

            if (hands.Count == 0)
            {
                // 全ての手が封じられているなど、何も選べない状態。呼び出し側で握る。
                throw new NoAvailableActionException(self.Name + " が選べる行動がありません。");
            }

            var chosen = hands[_random.NextInt(hands.Count)];
            foreach (var slot in SlotPreference)
            {
                var action = new BattleAction(chosen, slot);
                if (engine.CanAct(self, action).IsAvailable)
                {
                    return action;
                }
            }

            throw new NoAvailableActionException(self.Name + " が選べる行動がありません。");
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

using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class JankenRuleTests
    {
        [TestCase(Hand.Gu, Hand.Choki, JankenOutcome.Win)]
        [TestCase(Hand.Gu, Hand.Pa, JankenOutcome.Lose)]
        [TestCase(Hand.Gu, Hand.Gu, JankenOutcome.Draw)]
        [TestCase(Hand.Choki, Hand.Pa, JankenOutcome.Win)]
        [TestCase(Hand.Choki, Hand.Gu, JankenOutcome.Lose)]
        [TestCase(Hand.Choki, Hand.Choki, JankenOutcome.Draw)]
        [TestCase(Hand.Pa, Hand.Gu, JankenOutcome.Win)]
        [TestCase(Hand.Pa, Hand.Choki, JankenOutcome.Lose)]
        [TestCase(Hand.Pa, Hand.Pa, JankenOutcome.Draw)]
        public void 全ての組み合わせの勝敗(Hand self, Hand opponent, JankenOutcome expected)
        {
            Assert.That(JankenRule.Resolve(self, opponent), Is.EqualTo(expected));
        }

        [Test]
        public void 勝てる手を返す()
        {
            Assert.That(JankenRule.WinnerAgainst(Hand.Gu), Is.EqualTo(Hand.Pa));
            Assert.That(JankenRule.WinnerAgainst(Hand.Choki), Is.EqualTo(Hand.Gu));
            Assert.That(JankenRule.WinnerAgainst(Hand.Pa), Is.EqualTo(Hand.Choki));
        }

        [Test]
        public void 文字列IDと相互変換できる()
        {
            foreach (var hand in JankenRule.AllHands())
            {
                Assert.That(HandId.TryParse(HandId.ToId(hand), out var parsed), Is.True);
                Assert.That(parsed, Is.EqualTo(hand));
            }

            Assert.That(HandId.TryParse("rock", out _), Is.False);
        }
    }
}

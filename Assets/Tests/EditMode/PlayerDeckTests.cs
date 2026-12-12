using System.Linq;
using JeanKenChan.Core;
using JeanKenChan.Core.Data;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>進行状況から主人公のデッキを組む（GameDatabase.BuildPlayerDeck）。実データで確かめる。</summary>
    public class PlayerDeckTests
    {
        [Test]
        public void 最初はチャームなしで戦う()
        {
            var database = GameDataFilesTests.Load();
            var session = new GameSession(database);

            Assert.That(session.Progress.OwnedAbilityIds, Is.Empty);
            var fighter = database.BuildPlayerFighter(session.Progress);
            Assert.That(fighter.Deck.Ability, Is.Null);
            Assert.That(fighter.Deck.Validate(session.Progress.Stats.CostCapacity).IsValid, Is.True);
        }

        [Test]
        public void 装備を選んでいなければ持っている特殊能力から自動で付く()
        {
            var database = GameDataFilesTests.Load();
            var session = new GameSession(database);
            session.Progress.OwnedAbilityIds.Add("ab_okawari");

            var deck = database.BuildPlayerDeck(session.Progress);

            Assert.That(deck.Ability?.Id, Is.EqualTo("ab_okawari"));
            Assert.That(deck.Validate(session.Progress.Stats.CostCapacity).IsValid, Is.True);
        }

        [Test]
        public void 装備を選んでいればその特殊能力が付く()
        {
            var database = GameDataFilesTests.Load();
            var session = new GameSession(database);
            session.Progress.OwnedAbilityIds.Add("ab_okawari");
            session.Progress.OwnedAbilityIds.Add("ab_chousei");
            session.Progress.EquippedAbilityId = "ab_chousei";

            var fighter = database.BuildPlayerFighter(session.Progress);

            Assert.That(fighter.Deck.Ability.Id, Is.EqualTo("ab_chousei"));
            Assert.That(fighter.Deck.Validate(session.Progress.Stats.CostCapacity).IsValid, Is.True);
        }
    }
}

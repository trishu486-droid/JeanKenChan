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
        public void 装備を選んでいなければ持っている特殊能力から自動で付く()
        {
            var database = GameDataFilesTests.Load();
            var session = new GameSession(database);

            var deck = database.BuildPlayerDeck(session.Progress);

            Assert.That(session.Progress.OwnedAbilityIds, Is.Not.Empty);
            Assert.That(deck.Ability, Is.Not.Null);
            Assert.That(session.Progress.OwnedAbilityIds, Does.Contain(deck.Ability.Id));
            Assert.That(deck.Validate(session.Progress.Stats.CostCapacity).IsValid, Is.True);
        }

        [Test]
        public void 装備を選んでいればその特殊能力が付く()
        {
            var database = GameDataFilesTests.Load();
            var session = new GameSession(database);
            var cheapest = session.Progress.OwnedAbilityIds
                .Select(database.Ability)
                .OrderBy(a => a.Cost)
                .ThenBy(a => a.Id, System.StringComparer.Ordinal)
                .First();
            session.Progress.EquippedAbilityId = cheapest.Id;

            var fighter = database.BuildPlayerFighter(session.Progress);

            Assert.That(fighter.Deck.Ability.Id, Is.EqualTo(cheapest.Id));
            Assert.That(fighter.Deck.Validate(session.Progress.Stats.CostCapacity).IsValid, Is.True);
        }
    }
}

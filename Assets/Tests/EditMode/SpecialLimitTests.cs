using System.Collections.Generic;
using JeanKenChan.Core.Battle;
using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>スペシャルアーツはふつう1つだけ。チャームによっては多くセットできる（2026-12-07）。</summary>
    public class SpecialLimitTests
    {
        private static readonly WeaponDef GuSpecial = TestFactory.Weapon("sp_gu", Hand.Gu, WeaponSlot.Special, power: 60, cost: 8);
        private static readonly WeaponDef ChokiSpecial = TestFactory.Weapon("sp_choki", Hand.Choki, WeaponSlot.Special, power: 50, cost: 8);
        private static readonly WeaponDef PaSpecial = TestFactory.Weapon("sp_pa", Hand.Pa, WeaponSlot.Special, power: 55, cost: 8);

        private static AbilityDef TwoSpecialsCharm(int cost = 4)
        {
            return new AbilityDef { Id = "ab_two", Name = "ふたつ", Cost = cost, Trigger = AbilityTrigger.CriticalUp, ExtraSpecialSlots = 1 };
        }

        [Test]
        public void ふつうはスペシャルアーツを1つだけセットできる()
        {
            var deck = TestFactory.MainOnlyDeck("wp");
            Assert.That(deck.SpecialLimit, Is.EqualTo(1));

            deck.Set(GuSpecial);
            Assert.That(deck.Validate(100).IsValid, Is.True);

            deck.Set(PaSpecial);
            var validation = deck.Validate(100);
            Assert.That(validation.IsValid, Is.False);
            Assert.That(validation.Errors[0], Does.Contain("スペシャルアーツは 1 つまで"));
        }

        [Test]
        public void ジャケッチで別の手のスペシャルをセットすると前のものと入れ替わる()
        {
            var deck = TestFactory.MainOnlyDeck("wp");
            deck.SetKeepingSpecialLimit(GuSpecial);

            var removed = deck.SetKeepingSpecialLimit(PaSpecial);

            Assert.That(removed, Is.EqualTo(new List<WeaponDef> { GuSpecial }));
            Assert.That(deck.Get(Hand.Gu, WeaponSlot.Special), Is.Null);
            Assert.That(deck.Get(Hand.Pa, WeaponSlot.Special), Is.SameAs(PaSpecial));
            Assert.That(deck.SetKeepingSpecialLimit(TestFactory.Weapon("wp_gu_sub", Hand.Gu, WeaponSlot.Sub)), Is.Empty, "サブは関係ない");
        }

        [Test]
        public void チャームで2つまでセットできメモリはチャームの分も払う()
        {
            var deck = TestFactory.MainOnlyDeck("wp"); // メイン 2 × 3 = 6
            deck.Ability = TwoSpecialsCharm(cost: 4);
            Assert.That(deck.SpecialLimit, Is.EqualTo(2));

            Assert.That(deck.SetKeepingSpecialLimit(GuSpecial), Is.Empty);
            Assert.That(deck.SetKeepingSpecialLimit(PaSpecial), Is.Empty);
            Assert.That(deck.SpecialCount, Is.EqualTo(2));
            Assert.That(deck.TotalCost, Is.EqualTo(6 + 4 + 8 + 8));
            Assert.That(deck.Validate(26).IsValid, Is.True);
            Assert.That(deck.Validate(25).IsValid, Is.False, "メモリは食う");

            var removed = deck.SetKeepingSpecialLimit(ChokiSpecial);
            Assert.That(removed, Is.EqualTo(new List<WeaponDef> { PaSpecial }), "3つ目は、威力の低い方と入れ替わる");
        }

        [Test]
        public void チャームを外すと多い分のスペシャルを威力の低い方から外せる()
        {
            var deck = TestFactory.MainOnlyDeck("wp");
            deck.Ability = TwoSpecialsCharm();
            deck.Set(GuSpecial);
            deck.Set(ChokiSpecial);

            deck.Ability = null;
            Assert.That(deck.Validate(100).IsValid, Is.False);
            var removed = deck.TrimSpecials();

            Assert.That(removed, Is.EqualTo(new List<WeaponDef> { ChokiSpecial }));
            Assert.That(deck.Specials(), Is.EqualTo(new List<WeaponDef> { GuSpecial }));
            Assert.That(deck.Validate(100).IsValid, Is.True);
        }

        [Test]
        public void おまかせ編成はいちばん強いスペシャルを1つだけ入れる()
        {
            var owned = new List<WeaponDef>
            {
                TestFactory.Weapon("wp_gu", Hand.Gu), TestFactory.Weapon("wp_choki", Hand.Choki), TestFactory.Weapon("wp_pa", Hand.Pa),
                GuSpecial, ChokiSpecial, PaSpecial,
            };

            var deck = DeckBuilder.BuildWithinCost(owned, 100);
            Assert.That(deck.Specials(), Is.EqualTo(new List<WeaponDef> { GuSpecial }));

            var withCharm = DeckBuilder.BuildWithinCost(owned, 100, new[] { TwoSpecialsCharm() });
            Assert.That(withCharm.Specials(), Is.EqualTo(new List<WeaponDef> { GuSpecial, PaSpecial }), "チャームがあれば2つ");

            var equipped = DeckBuilder.BuildWithinCost(owned, 100, null, TwoSpecialsCharm());
            Assert.That(equipped.Ability.Id, Is.EqualTo("ab_two"));
            Assert.That(equipped.SpecialCount, Is.EqualTo(2), "付けるチャームを決めたときも");
        }

        [Test]
        public void 対戦相手のスペシャルアーツが多すぎると読み込みで分かる()
        {
            var source = new MemoryDataSource()
                .Add("weapons.json", @"[
                  { ""id"": ""wp_gu_jab"", ""hand"": ""gu"", ""slot"": ""main"", ""name"": ""ジャブ"", ""power"": 10 },
                  { ""id"": ""sp_gu"", ""hand"": ""gu"", ""slot"": ""special"", ""name"": ""グーの大技"", ""power"": 60 },
                  { ""id"": ""sp_pa"", ""hand"": ""pa"", ""slot"": ""special"", ""name"": ""パーの大技"", ""power"": 60 }
                ]")
                .Add("abilities.json", @"[
                  { ""id"": ""ab_two"", ""name"": ""ふたつ"", ""trigger"": ""criticalUp"", ""amount"": 0, ""extraSpecialSlots"": 1 }
                ]")
                .Add("enemies.json", @"[
                  { ""id"": ""en_two"", ""name"": ""ふたつ持ち"", ""deck"": [""wp_gu_jab"", ""sp_gu"", ""sp_pa""] },
                  { ""id"": ""en_charm"", ""name"": ""チャーム持ち"", ""ability"": ""ab_two"", ""deck"": [""wp_gu_jab"", ""sp_gu"", ""sp_pa""] }
                ]");

            var error = Assert.Throws<DataLoadException>(() => GameDatabaseLoader.Load(source));
            Assert.That(error.Message, Does.Contain("en_two"));
            Assert.That(error.Message, Does.Not.Contain("en_charm"), "チャームがあれば2つまで");
        }
    }
}

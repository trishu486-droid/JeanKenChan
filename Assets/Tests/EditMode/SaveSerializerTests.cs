using JeanKenChan.Core.Data;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Save;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class SaveSerializerTests
    {
        private static GameProgress Sample()
        {
            var progress = new GameProgress();
            progress.SetCalendar(new GameCalendar(null, 12, TimeSlot.Night));
            progress.Stats.CostCapacity = 18;
            progress.Stats.MaxHp = 120;
            progress.Stats[Hand.Gu].Level = 4;
            progress.Stats[Hand.Gu].Exp = 7;
            progress.Stats[Hand.Gu].Attack = 11;
            progress.Stats[Hand.Pa].Haste = 20;
            progress.Flags.Add("tutorial_done");
            progress.FiredEventIds.Add("ev_tutorial_yankee");
            progress.AddAffection("heroine1", 25);
            progress.AffectionUnlocked.Add("heroine1");
            progress.OwnedWeaponIds.Add("wp_gu_jab");
            progress.OwnedWeaponIds.Add("wp_gu_straight");
            progress.DeckWeaponIds.Add("wp_gu_jab");
            progress.ZukanWeaponIds.Add("wp_gu_jab");
            return progress;
        }

        [Test]
        public void 保存して読み直すと同じ状態になる()
        {
            var json = SaveSerializer.ToJson(Sample());

            var loaded = SaveSerializer.FromJson(json);

            Assert.That(loaded.Calendar.Day, Is.EqualTo(12));
            Assert.That(loaded.Calendar.Slot, Is.EqualTo(TimeSlot.Night));
            Assert.That(loaded.Stats.CostCapacity, Is.EqualTo(18));
            Assert.That(loaded.Stats.MaxHp, Is.EqualTo(120));
            Assert.That(loaded.Stats[Hand.Gu].Level, Is.EqualTo(4));
            Assert.That(loaded.Stats[Hand.Gu].Exp, Is.EqualTo(7));
            Assert.That(loaded.Stats[Hand.Gu].Attack, Is.EqualTo(11));
            Assert.That(loaded.Stats[Hand.Pa].Haste, Is.EqualTo(20));
            Assert.That(loaded.Flags, Is.EquivalentTo(new[] { "tutorial_done" }));
            Assert.That(loaded.FiredEventIds, Is.EquivalentTo(new[] { "ev_tutorial_yankee" }));
            Assert.That(loaded.AffectionOf("heroine1"), Is.EqualTo(25));
            Assert.That(loaded.AffectionUnlocked, Is.EquivalentTo(new[] { "heroine1" }));
            Assert.That(loaded.OwnedWeaponIds, Is.EquivalentTo(new[] { "wp_gu_jab", "wp_gu_straight" }));
            Assert.That(loaded.DeckWeaponIds, Is.EquivalentTo(new[] { "wp_gu_jab" }));
            Assert.That(loaded.ZukanWeaponIds, Is.EquivalentTo(new[] { "wp_gu_jab" }));
        }

        [Test]
        public void 同じ内容なら同じ文字列になる()
        {
            Assert.That(SaveSerializer.ToJson(Sample()), Is.EqualTo(SaveSerializer.ToJson(Sample())));
        }

        [Test]
        public void 新しいバージョンのセーブは読まずに例外にする()
        {
            var json = "{\"version\": 999, \"day\": 1}";

            Assert.That(() => SaveSerializer.FromJson(json), Throws.InstanceOf<DataLoadException>());
        }

        [Test]
        public void 空のオブジェクトからでも初期状態として読める()
        {
            var loaded = SaveSerializer.FromJson("{}");

            Assert.That(loaded.Calendar.Day, Is.EqualTo(1));
            Assert.That(loaded.Calendar.Slot, Is.EqualTo(TimeSlot.Day));
            Assert.That(loaded.Flags.Count, Is.EqualTo(0));
        }
    }
}

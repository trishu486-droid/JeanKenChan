using System.Collections.Generic;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Progress;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class EventRunnerTests
    {
        [Test]
        public void 効果が進行状況に反映される()
        {
            var def = new EventDef
            {
                Id = "ev_heroine1_meet",
                Heroine = "heroine1",
                DialogueId = "dlg_heroine1_meet",
                Effects = new EventEffects
                {
                    SetFlags = new[] { "met_heroine1" },
                    UnlockAffectionMeter = "heroine1",
                    Affection = new Dictionary<string, int> { { "heroine1", 5 } },
                    GrantWeaponIds = new[] { "wp_gu_jab" },
                },
            };
            var progress = new GameProgress();

            var outcome = EventRunner.Apply(def, progress);

            Assert.That(progress.Flags.Contains("met_heroine1"), Is.True);
            Assert.That(progress.FiredEventIds.Contains("ev_heroine1_meet"), Is.True);
            Assert.That(progress.AffectionUnlocked.Contains("heroine1"), Is.True);
            Assert.That(progress.AffectionOf("heroine1"), Is.EqualTo(5));
            Assert.That(progress.OwnedWeaponIds.Contains("wp_gu_jab"), Is.True);
            Assert.That(outcome.DialogueId, Is.EqualTo("dlg_heroine1_meet"));
            Assert.That(outcome.GrantedWeaponIds, Is.EquivalentTo(new[] { "wp_gu_jab" }));
            Assert.That(outcome.UnlockedAffectionHeroine, Is.EqualTo("heroine1"));
        }

        [Test]
        public void すでに持っているウェポンは入手通知に入らない()
        {
            var def = new EventDef
            {
                Id = "ev_a",
                Effects = new EventEffects { GrantWeaponIds = new[] { "wp_gu_jab" } },
            };
            var progress = new GameProgress();
            progress.OwnedWeaponIds.Add("wp_gu_jab");

            var outcome = EventRunner.Apply(def, progress);

            Assert.That(outcome.GrantedWeaponIds.Count, Is.EqualTo(0));
        }

        [Test]
        public void 好感度は0とメーター上限の間に収まる()
        {
            var progress = new GameProgress();
            var max = progress.Calendar.Rules.AffectionMax;

            progress.AddAffection("heroine1", max + 50);
            Assert.That(progress.AffectionOf("heroine1"), Is.EqualTo(max), "メーターより上には行かない");

            progress.AddAffection("heroine1", -(max + 50));
            Assert.That(progress.AffectionOf("heroine1"), Is.EqualTo(0), "0 より下には行かない");
        }

        [Test]
        public void 好感度が上がるとメーターが開き下がっただけでは開かない()
        {
            var progress = new GameProgress();

            progress.AddAffection("mea", -5);
            Assert.That(progress.AffectionUnlocked.Contains("mea"), Is.False, "下がっただけでは開かない");

            progress.AddAffection("ribbon", 3);
            Assert.That(progress.AffectionUnlocked.Contains("ribbon"), Is.True);

            progress.AddAffection("shal", 3);
            Assert.That(progress.AffectionUnlocked.Contains("shal"), Is.False, "攻略対象でない子は開かない");
        }

        [Test]
        public void メーターの開いていない古いセーブでも好感度のある子は開く()
        {
            var loaded = Core.Save.SaveSerializer.FromJson(@"{ ""version"": 1, ""day"": 4, ""affection"": { ""ribbon"": 12, ""mea"": 0, ""shal"": 5 } }");

            Assert.That(loaded.AffectionUnlocked, Is.EquivalentTo(new[] { "ribbon" }));
        }

        [Test]
        public void 好感度画面に出るのはメーターの開いた攻略対象だけ()
        {
            var progress = new GameProgress();
            progress.AffectionUnlocked.Add("run");
            progress.AffectionUnlocked.Add("shal");

            Assert.That(progress.KnownHeroines(), Is.EquivalentTo(new[] { "run" }));
        }

        [Test]
        public void フラグを消す効果も効く()
        {
            var progress = new GameProgress();
            progress.Flags.Add("tutorial");
            var def = new EventDef { Id = "ev_a", Effects = new EventEffects { ClearFlags = new[] { "tutorial" } } };

            EventRunner.Apply(def, progress);

            Assert.That(progress.Flags.Contains("tutorial"), Is.False);
        }
    }
}

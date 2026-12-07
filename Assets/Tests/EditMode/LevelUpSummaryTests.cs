using System.Collections.Generic;
using System.Linq;
using JeanKenChan.Core.Events;
using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    /// <summary>レベルアップの演出は、ひとつの行動で上がった手を1回にまとめて出す（2026-12-07）。</summary>
    public class LevelUpSummaryTests
    {
        private static readonly PlaceDef Bench = new PlaceDef
        {
            Id = "gym_bench", Name = "ベンチプレス", TrainsHand = Hand.Gu,
            Gain = new TrainingGain { Exp = 9, SideExp = 2 },
        };

        /// <summary>その手を、あと exp だけでレベルが上がるところにしておく。</summary>
        private static void AlmostLevelUp(GameProgress progress, Hand hand, int level, int exp = 1)
        {
            progress.Stats[hand].Level = level;
            progress.Stats[hand].Exp = LevelCurve.ExpToNext(level) - exp;
        }

        private static string Describe(IEnumerable<HandLevelUp> levelUps)
        {
            return string.Join(" / ", levelUps.Select(u => u.Hand + " " + u.FromLevel + "→" + u.ToLevel));
        }

        [Test]
        public void ジムで鍛えた手とほかの手が同時に上がるとグーチョキパーの順にまとめて返す()
        {
            var progress = new GameProgress();
            AlmostLevelUp(progress, Hand.Gu, 4);
            AlmostLevelUp(progress, Hand.Pa, 3, exp: 2);

            var result = TrainingService.Train(progress, Bench);

            Assert.That(Describe(result.LevelUps()), Is.EqualTo("Gu 4→5 / Pa 3→4"), "チョキは上がっていない");
        }

        [Test]
        public void 上がっていなければ空()
        {
            var result = TrainingService.Train(new GameProgress(), new PlaceDef { Id = "gym_running", Name = "ランニング", Gain = new TrainingGain { Cost = 2, SideExp = 2 } });

            Assert.That(result.LevelUps(), Is.Empty);
        }

        [Test]
        public void ひとつのごほうびで同じ手に2回入っても1枚にまとめる()
        {
            var progress = new GameProgress();
            AlmostLevelUp(progress, Hand.Choki, 4);
            var outcome = new EventOutcome();

            // 全部の手に経験値（4→5）＋ いちばん勝った手にもう一度（5→6）。バトルのごほうびと同じ形
            outcome.TrainingResultsList.AddRange(TrainingService.ApplyToAllHands(progress, new TrainingGain { Exp = 1 }));
            progress.Stats[Hand.Choki].Exp = LevelCurve.ExpToNext(5) - 1;
            outcome.TrainingResultsList.Add(TrainingService.ApplyToHand(progress, Hand.Choki, new TrainingGain { Exp = 1 }));

            var levelUps = outcome.LevelUps();
            Assert.That(Describe(levelUps), Is.EqualTo("Choki 4→6"));
            Assert.That(levelUps[0].Levels, Is.EqualTo(2));
            Assert.That(levelUps[0].AttackGained, Is.EqualTo(2 * LevelCurve.AttackPerLevel));
        }

        [Test]
        public void 行動とバトルの分を合わせて1回の演出にできる()
        {
            var visit = new List<HandLevelUp> { new HandLevelUp { Hand = Hand.Pa, FromLevel = 3, ToLevel = 4 } };
            var battle = new List<HandLevelUp>
            {
                new HandLevelUp { Hand = Hand.Pa, FromLevel = 4, ToLevel = 5 },
                new HandLevelUp { Hand = Hand.Gu, FromLevel = 6, ToLevel = 7 },
            };

            Assert.That(Describe(LevelUpSummary.Merge(visit, null, battle)), Is.EqualTo("Gu 6→7 / Pa 3→5"));
        }
    }
}

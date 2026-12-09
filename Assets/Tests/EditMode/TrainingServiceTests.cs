using JeanKenChan.Core.Janken;
using JeanKenChan.Core.Progress;
using JeanKenChan.Core.Training;
using NUnit.Framework;

namespace JeanKenChan.Tests
{
    public class TrainingServiceTests
    {
        private static PlaceDef Boxing(int exp = 6)
        {
            return new PlaceDef
            {
                Id = "boxing_gym",
                Name = "ボクシングジム",
                TrainsHand = Hand.Gu,
                Gain = new TrainingGain { Exp = exp, Critical = 1 },
            };
        }

        [Test]
        public void 鍛えた手に経験値が入り会心は全体に入る()
        {
            var progress = new GameProgress();

            var result = TrainingService.Train(progress, Boxing());

            Assert.That(progress.Stats[Hand.Gu].Exp, Is.EqualTo(6));
            Assert.That(progress.Stats[Hand.Choki].Exp, Is.EqualTo(0), "鍛えた手だけが伸びる");
            Assert.That(progress.Stats.Critical, Is.EqualTo(1));
            Assert.That(result.CriticalGained, Is.EqualTo(1));
            Assert.That(result.LeveledUp, Is.False);
        }

        [Test]
        public void ジムで鍛えるとほかの手にも少し経験値が入る()
        {
            var progress = new GameProgress();
            var bench = new PlaceDef
            {
                Id = "gym_bench", Name = "ベンチプレス", TrainsHand = Hand.Gu,
                Gain = new TrainingGain { Exp = 9, SideExp = 2 },
            };

            var result = TrainingService.Train(progress, bench);

            Assert.That(progress.Stats[Hand.Gu].Exp, Is.EqualTo(9));
            Assert.That(progress.Stats[Hand.Choki].Exp, Is.EqualTo(2));
            Assert.That(progress.Stats[Hand.Pa].Exp, Is.EqualTo(2));
            Assert.That(result.Hand, Is.EqualTo(Hand.Gu));
            Assert.That(result.SideResults.ConvertAll(r => r.Hand), Is.EqualTo(new Hand?[] { Hand.Choki, Hand.Pa }));
            Assert.That(result.HandResults().Count, Is.EqualTo(3), "鍛えた手が先");
        }

        [Test]
        public void 手ごとの経験値が書いてあればその通りに入る()
        {
            var progress = new GameProgress();
            var sparring = new PlaceDef
            {
                Id = "gym_sparring", Name = "スパーリング", TrainsHand = Hand.Gu,
                Gain = new TrainingGain { HandExp = new System.Collections.Generic.Dictionary<string, int> { { "gu", 12 }, { "choki", 4 } } },
            };

            var result = TrainingService.Train(progress, sparring);

            Assert.That(progress.Stats[Hand.Gu].Exp, Is.EqualTo(2), "12 のうち10でレベル2");
            Assert.That(progress.Stats[Hand.Gu].Level, Is.EqualTo(2));
            Assert.That(progress.Stats[Hand.Choki].Exp, Is.EqualTo(4));
            Assert.That(progress.Stats[Hand.Pa].Exp, Is.EqualTo(0));
            Assert.That(result.Hand, Is.EqualTo(Hand.Gu), "いちばん多い手");
            Assert.That(result.SideResults.ConvertAll(r => r.Hand), Is.EqualTo(new Hand?[] { Hand.Choki }));
        }

        [Test]
        public void ジムでは経験値だけでレベルアップでメモリと会心と最大HPが上がる()
        {
            var progress = new GameProgress();
            var capacity = progress.Stats.CostCapacity;
            var maxHp = progress.Stats.MaxHp;
            var gym = new PlaceDef
            {
                Id = "gym_bench", Name = "ベンチ", TrainsHand = Hand.Choki,
                Gain = new TrainingGain { HandExp = new System.Collections.Generic.Dictionary<string, int> { { "choki", 6 }, { "pa", 6 } } },
            };

            var result = TrainingService.Train(progress, gym);
            Assert.That(progress.Stats.CostCapacity, Is.EqualTo(capacity), "経験値が足りないうちは上がらない");
            Assert.That(progress.Stats.Critical, Is.EqualTo(0));

            TrainingService.Train(progress, gym); // 12 → 両方レベル2（偶数：メモリ2・会心1）
            Assert.That(progress.Stats.CostCapacity, Is.EqualTo(capacity + 2 + 2));
            Assert.That(progress.Stats.Critical, Is.EqualTo(1 + 1));
            Assert.That(progress.Stats.MaxHp, Is.EqualTo(maxHp + 20));
            Assert.That(LevelCurve.CostForLevelUp(3), Is.EqualTo(1), "奇数レベル：メモリ1");
            Assert.That(LevelCurve.CriticalForLevelUp(3), Is.EqualTo(2), "奇数レベル：会心2");
        }

        [Test]
        public void ランニングはメモリと3つの手に少しずつ入る()
        {
            var progress = new GameProgress();
            var capacity = progress.Stats.CostCapacity;
            var running = new PlaceDef { Id = "gym_running", Name = "ランニング", Gain = new TrainingGain { Cost = 2, SideExp = 2 } };

            var result = TrainingService.Train(progress, running);

            Assert.That(progress.Stats.CostCapacity, Is.EqualTo(capacity + 2));
            foreach (var hand in JankenRule.AllHands())
            {
                Assert.That(progress.Stats[hand].Exp, Is.EqualTo(2));
            }

            Assert.That(result.ExpGained, Is.EqualTo(0));
            Assert.That(result.SideResults.Count, Is.EqualTo(3));
            Assert.That(result.HandResults().Count, Is.EqualTo(3), "ランニングそのものには手が無いので入らない");
        }

        [Test]
        public void ほかの手に入った分でもレベルが上がる()
        {
            var progress = new GameProgress();
            progress.Stats[Hand.Pa].Exp = LevelCurve.ExpToNext(1) - 1;
            var bench = new PlaceDef { Id = "gym_bench", Name = "ベンチプレス", TrainsHand = Hand.Gu, Gain = new TrainingGain { Exp = 1, SideExp = 2 } };

            var result = TrainingService.Train(progress, bench);

            Assert.That(result.LeveledUp, Is.False, "鍛えた手（グー）は上がっていない");
            Assert.That(result.AnyLeveledUp, Is.True);
            Assert.That(result.SideResults.Find(r => r.Hand == Hand.Pa).NewLevel, Is.EqualTo(2));
        }

        [Test]
        public void レベルが上がると攻撃力も上がる()
        {
            var progress = new GameProgress();
            Assert.That(progress.Stats[Hand.Gu].Attack, Is.EqualTo(3));

            TrainingService.Train(progress, Boxing());
            TrainingService.Train(progress, Boxing());

            Assert.That(progress.Stats[Hand.Gu].Level, Is.EqualTo(2));
            Assert.That(progress.Stats[Hand.Gu].Attack, Is.EqualTo(6));
        }

        [Test]
        public void 経験値が溜まるとレベルが上がる()
        {
            var progress = new GameProgress();

            TrainingService.Train(progress, Boxing());
            var result = TrainingService.Train(progress, Boxing());

            Assert.That(result.LeveledUp, Is.True);
            Assert.That(result.NewLevel, Is.EqualTo(2));
            Assert.That(progress.Stats[Hand.Gu].Exp, Is.EqualTo(2), "余った経験値は次に繰り越す");
        }

        [Test]
        public void レベルが上がると最大HPも増える()
        {
            var progress = new GameProgress();
            var before = progress.Stats.MaxHp;

            TrainingService.Train(progress, Boxing());
            Assert.That(progress.Stats.MaxHp, Is.EqualTo(before), "レベルが上がるまでは増えない");

            var result = TrainingService.Train(progress, Boxing());

            Assert.That(result.MaxHpGained, Is.EqualTo(LevelCurve.MaxHpPerLevel));
            Assert.That(progress.Stats.MaxHp, Is.EqualTo(before + LevelCurve.MaxHpPerLevel));
        }

        [Test]
        public void 一度に複数レベル上がることもある()
        {
            var progress = new GameProgress();

            var result = TrainingService.Train(progress, Boxing(exp: 100));

            Assert.That(result.LevelsGained, Is.GreaterThan(1));
        }

        [Test]
        public void ジムではコスト上限が上がる()
        {
            var progress = new GameProgress();
            var gym = new PlaceDef { Id = "gym", Name = "ジム", Gain = new TrainingGain { Cost = 1 } };
            var before = progress.Stats.CostCapacity;

            var result = TrainingService.Train(progress, gym);

            Assert.That(progress.Stats.CostCapacity, Is.EqualTo(before + 1));
            Assert.That(result.CostGained, Is.EqualTo(1));
            Assert.That(result.Hand, Is.Null);
        }

        [Test]
        public void 手を問わない練習では経験値は入らない()
        {
            var progress = new GameProgress();
            var arcade = new PlaceDef { Id = "game_center", Name = "ゲーセン", Gain = new TrainingGain { Exp = 5, Critical = 2 } };

            TrainingService.Train(progress, arcade);

            Assert.That(progress.Stats.Critical, Is.EqualTo(2));
            Assert.That(progress.Stats[Hand.Gu].Exp, Is.EqualTo(0));
            Assert.That(progress.Stats[Hand.Choki].Exp, Is.EqualTo(0));
            Assert.That(progress.Stats[Hand.Pa].Exp, Is.EqualTo(0));
        }

        [Test]
        public void 行ける行動枠を判定できる()
        {
            var place = new PlaceDef { Id = "p", Name = "p", TimeSlots = new[] { TimeSlot.Day } };

            Assert.That(place.IsOpenAt(TimeSlot.Day), Is.True);
            Assert.That(place.IsOpenAt(TimeSlot.Night), Is.False);
            Assert.That(new PlaceDef { Id = "q", Name = "q" }.IsOpenAt(TimeSlot.Night), Is.True, "未指定ならいつでも");
        }
    }
}

using System;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Events
{
    /// <summary>
    /// <see cref="EventEffects"/> を進行状況に適用する。
    /// イベント本体と会話の選択肢の両方から使う。
    /// </summary>
    public static class EffectsApplier
    {
        public static void Apply(EventEffects effects, GameProgress progress, EventOutcome outcome)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            if (effects == null)
            {
                return;
            }

            if (effects.SetFlags != null)
            {
                foreach (var flag in effects.SetFlags)
                {
                    if (!string.IsNullOrEmpty(flag))
                    {
                        progress.Flags.Add(flag);
                    }
                }
            }

            if (effects.ClearFlags != null)
            {
                foreach (var flag in effects.ClearFlags)
                {
                    progress.Flags.Remove(flag);
                }
            }

            if (!string.IsNullOrEmpty(effects.UnlockAffectionMeter))
            {
                progress.AffectionUnlocked.Add(effects.UnlockAffectionMeter);
                if (outcome != null)
                {
                    outcome.UnlockedAffectionHeroine = effects.UnlockAffectionMeter;
                }
            }

            if (effects.Affection != null)
            {
                foreach (var pair in effects.Affection)
                {
                    progress.AddAffection(pair.Key, pair.Value);
                    if (outcome != null)
                    {
                        outcome.AffectionChangesMap.TryGetValue(pair.Key, out var current);
                        outcome.AffectionChangesMap[pair.Key] = current + pair.Value;
                    }
                }
            }

            if (effects.Train != null)
            {
                var results = Training.TrainingService.ApplyToAllHands(progress, effects.Train);
                outcome?.TrainingResultsList.AddRange(results);
            }

            if (effects.GrantWeaponIds != null)
            {
                foreach (var weaponId in effects.GrantWeaponIds)
                {
                    if (!string.IsNullOrEmpty(weaponId) && progress.OwnedWeaponIds.Add(weaponId))
                    {
                        outcome?.GrantedWeaponIdsList.Add(weaponId);
                    }
                }
            }
        }
    }
}

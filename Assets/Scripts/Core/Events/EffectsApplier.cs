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
            Apply(effects, progress, outcome, null);
        }

        /// <param name="topHand">
        /// バトルでいちばん多く勝った手。"top" 指定のごほうびはこの手に入る。分からない（1回も勝っていない）なら null で、
        /// その場合 "top" 指定のごほうびは入らない。
        /// </param>
        public static void Apply(EventEffects effects, GameProgress progress, EventOutcome outcome, Janken.Hand? topHand)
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

            if (effects.Trains != null)
            {
                foreach (var train in effects.Trains)
                {
                    if (train?.Gain == null)
                    {
                        continue;
                    }

                    if (train.Hand == TrainEffect.AllHands)
                    {
                        outcome?.TrainingResultsList.AddRange(Training.TrainingService.ApplyToAllHands(progress, train.Gain));
                        continue;
                    }

                    Janken.Hand target;
                    if (train.Hand == TrainEffect.TopHand)
                    {
                        if (!topHand.HasValue)
                        {
                            continue;
                        }

                        target = topHand.Value;
                    }
                    else if (!Janken.HandId.TryParse(train.Hand, out target))
                    {
                        continue;
                    }

                    var result = Training.TrainingService.ApplyToHand(progress, target, train.Gain);
                    outcome?.TrainingResultsList.Add(result);
                }
            }

            if (effects.Stamina != 0)
            {
                var changed = progress.AddStamina(effects.Stamina);
                if (outcome != null)
                {
                    outcome.StaminaChange += changed;
                }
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

            if (effects.GrantAbilityIds != null)
            {
                foreach (var abilityId in effects.GrantAbilityIds)
                {
                    if (!string.IsNullOrEmpty(abilityId) && progress.OwnedAbilityIds.Add(abilityId))
                    {
                        outcome?.GrantedAbilityIdsList.Add(abilityId);
                    }
                }
            }

            if (effects.EvolveAbilityIds != null)
            {
                foreach (var pair in effects.EvolveAbilityIds)
                {
                    if (string.IsNullOrEmpty(pair.Value) || progress.OwnedAbilityIds.Contains(pair.Value))
                    {
                        continue;
                    }

                    if (effects.EvolveOnlyIfEquipped && progress.EquippedAbilityId != pair.Key)
                    {
                        continue;
                    }

                    var hadBase = progress.OwnedAbilityIds.Remove(pair.Key);
                    progress.OwnedAbilityIds.Add(pair.Value);
                    if (progress.EquippedAbilityId == pair.Key)
                    {
                        progress.EquippedAbilityId = pair.Value;
                    }

                    outcome?.EvolvedAbilitiesList.Add(new System.Collections.Generic.KeyValuePair<string, string>(hadBase ? pair.Key : null, pair.Value));
                }
            }
        }
    }
}

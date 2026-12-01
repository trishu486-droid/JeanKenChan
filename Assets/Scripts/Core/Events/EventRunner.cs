using System;
using JeanKenChan.Core.Progress;

namespace JeanKenChan.Core.Events
{
    /// <summary>イベントを発生させ、その効果を進行状況に適用する。</summary>
    public static class EventRunner
    {
        public static EventOutcome Apply(EventDef def, GameProgress progress)
        {
            if (def == null)
            {
                throw new ArgumentNullException(nameof(def));
            }

            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            var outcome = new EventOutcome { EventId = def.Id, DialogueId = def.DialogueId };
            progress.FiredEventIds.Add(def.Id);
            EffectsApplier.Apply(def.Effects, progress, outcome);
            return outcome;
        }
    }
}

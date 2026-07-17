using System;
using System.Collections.Generic;
using RefForSale.Data;

namespace RefForSale.Systems
{
    /// <summary>
    /// Fires absurd match events (VAR "breaks", confetti storms, winking
    /// coaches) at random minutes to keep the chaos flowing.
    /// </summary>
    public class RandomEvents
    {
        private const float EventChancePerMinute = 0.08f;
        private const int MinMinutesBetweenEvents = 8;

        private readonly IReadOnlyList<EventDefinition> pool;
        private int lastEventMinute = -MinMinutesBetweenEvents;

        public event Action<EventDefinition> EventTriggered;

        public RandomEvents(IReadOnlyList<EventDefinition> pool) => this.pool = pool;

        public void MaybeTrigger(int minute, CorruptionMeter corruption)
        {
            if (pool.Count == 0) return;
            if (minute - lastEventMinute < MinMinutesBetweenEvents) return;
            if (UnityEngine.Random.value > EventChancePerMinute) return;

            var def = pool[UnityEngine.Random.Range(0, pool.Count)];
            lastEventMinute = minute;
            ApplyEffect(def, corruption);
            EventTriggered?.Invoke(def);
        }

        private static void ApplyEffect(EventDefinition def, CorruptionMeter corruption)
        {
            switch (def.effect)
            {
                // Broken VAR: nobody can double-check you for a while.
                case EventEffect.CorruptionRelief:
                    corruption.Add(-def.amount);
                    break;
                // All eyes on you.
                case EventEffect.CorruptionSpike:
                    corruption.Add(def.amount);
                    break;
                case EventEffect.None:
                default:
                    break;
            }
        }
    }
}

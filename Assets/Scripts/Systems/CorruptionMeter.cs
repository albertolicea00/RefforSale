using System;
using System.Collections.Generic;
using RefForSale.Core;
using UnityEngine;

namespace RefForSale.Systems
{
    /// <summary>
    /// Tracks how obvious your corruption is. Fills with every shady call,
    /// cools down slowly while you behave. Hitting the threshold means the
    /// crowd figures you out and the run is over.
    /// </summary>
    public class CorruptionMeter
    {
        public const float BustThreshold = 100f;
        private const float CoolDownPerMinute = 1.5f;
        private const float NoTargetMultiplier = 1.5f;

        /// <summary>How suspicious each decision looks to the crowd.</summary>
        private static readonly Dictionary<DecisionType, float> Suspicion = new()
        {
            { DecisionType.YellowCard, 8f },
            { DecisionType.RedCard, 18f },
            { DecisionType.PhantomPenalty, 25f },
            { DecisionType.SelfTrip, 12f },
            { DecisionType.IgnoredFoul, 10f }
        };

        public float Value { get; private set; }
        public bool Busted { get; private set; }

        public event Action<float> Changed;
        public event Action BustedOut;

        public void OnDecision(Decision decision)
        {
            float amount = Suspicion.GetValueOrDefault(decision.Type, 5f);

            // Calls with no plausible target look extra suspicious.
            if (decision.Target == null) amount *= NoTargetMultiplier;

            Add(amount);
        }

        public void Add(float amount)
        {
            if (Busted) return;

            Value = Mathf.Clamp(Value + amount, 0f, BustThreshold);
            Changed?.Invoke(Value);

            if (Value >= BustThreshold)
            {
                Busted = true;
                BustedOut?.Invoke();
            }
        }

        public void CoolDown()
        {
            if (Busted || Value <= 0f) return;

            Value = Mathf.Max(0f, Value - CoolDownPerMinute);
            Changed?.Invoke(Value);
        }
    }
}

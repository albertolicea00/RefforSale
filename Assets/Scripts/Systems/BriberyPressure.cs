using System;
using RefForSale.Core;
using UnityEngine;

namespace RefForSale.Systems
{
    /// <summary>
    /// The team that bought you keeps the pressure on. Go too long without
    /// a corrupt call and they send angry messages and shave your payout.
    /// </summary>
    public class BriberyPressure
    {
        private const int NagIntervalMinutes = 12;
        private const int PayoutDecay = 50;

        private static readonly string[] NagMessages =
        {
            "DO SOMETHING!",
            "We are not paying you to be fair!!",
            "That yellow card better be coming...",
            "My grandma whistles more penalties than you.",
            "Remember who bought your vacation house.",
            "The briefcase can be un-delivered, you know."
        };

        private static readonly string[] PraiseMessages =
        {
            "Beautiful call. Disgusting. We love it.",
            "That's our referee!",
            "The boss is smiling. The boss never smiles."
        };

        public int PayoutPenalty { get; private set; }

        public event Action<string> MessageSent;
        public event Action<int> PayoutPenaltyChanged;

        private int minutesSinceLastFavor;

        public void OnMinute()
        {
            minutesSinceLastFavor++;

            if (minutesSinceLastFavor % NagIntervalMinutes == 0)
            {
                MessageSent?.Invoke(NagMessages[UnityEngine.Random.Range(0, NagMessages.Length)]);
                PayoutPenalty += PayoutDecay;
                PayoutPenaltyChanged?.Invoke(PayoutPenalty);
            }
        }

        public void OnDecision(Decision decision)
        {
            // Any corrupt action calms the sponsors down.
            minutesSinceLastFavor = 0;

            if (decision.Type == DecisionType.PhantomPenalty || decision.Type == DecisionType.RedCard)
            {
                MessageSent?.Invoke(PraiseMessages[UnityEngine.Random.Range(0, PraiseMessages.Length)]);
            }
        }
    }
}

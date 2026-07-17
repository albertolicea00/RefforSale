using RefForSale.Core;
using UnityEngine;

namespace RefForSale.Data
{
    /// <summary>
    /// Corrupt Referee Kit upgrade, bought with dirty money between matches.
    /// Modifiers are consumed by the systems that own each stat.
    /// (Not wired into the systems yet — see ARCHITECTURE.md roadmap.)
    /// </summary>
    [CreateAssetMenu(fileName = "Upgrade", menuName = "Ref for Sale/Upgrade")]
    public class UpgradeDefinition : ScriptableObject
    {
        public string displayName;

        [TextArea]
        public string description;

        [Min(0)]
        public int cost = 500;

        [Header("Modifiers (1 = no change)")]
        [Tooltip("Decision type whose suspicion is affected by suspicionMultiplier.")]
        public DecisionType affectedDecision;

        [Tooltip("Multiplies the suspicion of affectedDecision. E.g. 0.7 = 30% less suspicion.")]
        public float suspicionMultiplier = 1f;

        [Tooltip("Multiplies corruption meter cooldown speed.")]
        public float coolDownMultiplier = 1f;

        [Tooltip("Added to the chance of VAR-breakdown style relief events.")]
        public float varBreakChanceBonus;

        [Tooltip("Multiplies the sponsor payout penalty. E.g. 0.5 = half the penalty.")]
        public float payoutPenaltyMultiplier = 1f;
    }
}

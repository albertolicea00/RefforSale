using RefForSale.Core;
using UnityEngine;

namespace RefForSale.Data
{
    public enum MissionKind
    {
        /// <summary>Needs `count` decisions of `decisionType`, optionally before `deadline`.</summary>
        Decision,

        /// <summary>Completes by SURVIVING until `deadline` without conceding.</summary>
        DenyGoals
    }

    [CreateAssetMenu(fileName = "Mission", menuName = "Ref for Sale/Mission")]
    public class MissionDefinition : ScriptableObject
    {
        [TextArea]
        public string description;

        public MissionKind kind = MissionKind.Decision;

        [Tooltip("Only used when kind is Decision.")]
        public DecisionType decisionType;

        [Min(1)]
        [Tooltip("How many matching decisions are needed. Only used when kind is Decision.")]
        public int count = 1;

        [Tooltip("Match minute limit. 0 = no deadline.")]
        public int deadline;

        [Min(0)]
        [Tooltip("Dirty money on completion.")]
        public int reward = 300;
    }
}

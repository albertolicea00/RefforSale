using UnityEngine;

namespace RefForSale.Data
{
    public enum EventEffect
    {
        /// <summary>Pure flavor chaos.</summary>
        None,

        /// <summary>Lowers the corruption meter by `amount`.</summary>
        CorruptionRelief,

        /// <summary>Raises the corruption meter by `amount`.</summary>
        CorruptionSpike
    }

    [CreateAssetMenu(fileName = "Event", menuName = "Ref for Sale/Random Event")]
    public class EventDefinition : ScriptableObject
    {
        [Tooltip("Banner text shown to the player, e.g. \"VAR MYSTERIOUSLY BROKEN!\"")]
        public string headline;

        public EventEffect effect = EventEffect.None;

        [Min(0f)]
        [Tooltip("Corruption meter delta. Ignored when effect is None.")]
        public float amount;
    }
}

using RefForSale.Players;

namespace RefForSale.Core
{
    public enum DecisionType
    {
        YellowCard,
        RedCard,
        PhantomPenalty,
        SelfTrip,
        IgnoredFoul
    }

    /// <summary>
    /// A single refereeing call. Built exclusively by MatchManager.CallDecision
    /// and fanned out to every system.
    /// </summary>
    public readonly struct Decision
    {
        public readonly DecisionType Type;
        public readonly int Minute;

        /// <summary>Nearest away player, or null if nobody plausible was close.
        /// Targetless calls look extra suspicious.</summary>
        public readonly PlayerAgent Target;

        public Decision(DecisionType type, int minute, PlayerAgent target)
        {
            Type = type;
            Minute = minute;
            Target = target;
        }
    }

    public readonly struct MatchResult
    {
        public readonly int Earnings;
        public readonly bool Busted;

        public MatchResult(int earnings, bool busted)
        {
            Earnings = earnings;
            Busted = busted;
        }
    }
}

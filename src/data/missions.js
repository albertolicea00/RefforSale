/**
 * Secret mission pool. Each match draws a random subset.
 *
 * decisionType — the referee action that advances the mission
 * count        — how many times it must happen (default 1)
 * deadline     — match minute limit; 'deny-goals' missions complete
 *                by SURVIVING until the deadline instead
 * reward       — dirty money on completion
 */
export const MISSIONS = [
  {
    id: 'deny-early-goal',
    type: 'deny-goals',
    description: "Make sure the away team doesn't score in the first 20 minutes.",
    deadline: 20,
    reward: 300
  },
  {
    id: 'eject-striker',
    type: 'decision',
    decisionType: 'red-card',
    description: 'Get the rival striker sent off.',
    count: 1,
    reward: 500
  },
  {
    id: 'phantom-penalty-60',
    type: 'decision',
    decisionType: 'phantom-penalty',
    description: 'Award a ghost penalty before minute 60.',
    deadline: 60,
    count: 1,
    reward: 450
  },
  {
    id: 'yellow-rain',
    type: 'decision',
    decisionType: 'yellow-card',
    description: 'Hand out 3 unjustified yellow cards to the away team.',
    count: 3,
    reward: 350
  },
  {
    id: 'clumsy-hero',
    type: 'decision',
    decisionType: 'self-trip',
    description: '"Accidentally" trip yourself twice to break up dangerous plays.',
    count: 2,
    reward: 250
  }
];

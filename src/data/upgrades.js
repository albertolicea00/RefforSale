/**
 * Corrupt Referee Kit upgrades, bought with dirty money between matches.
 * `modifier` keys are consumed by the systems that own each stat.
 */
export const UPGRADES = [
  {
    id: 'silent-whistle',
    name: 'Silent Whistle',
    description: 'Phantom penalties raise 30% less suspicion.',
    cost: 800,
    modifier: { suspicionMultiplier: { 'phantom-penalty': 0.7 } }
  },
  {
    id: 'oscar-trip',
    name: 'Oscar-Worthy Trip',
    description: 'Your "accidental" trips look completely believable.',
    cost: 600,
    modifier: { suspicionMultiplier: { 'self-trip': 0.5 } }
  },
  {
    id: 'guilt-proof-shades',
    name: 'Guilt-Proof Sunglasses',
    description: 'Corruption meter cools down 50% faster.',
    cost: 1000,
    modifier: { coolDownMultiplier: 1.5 }
  },
  {
    id: 'var-remote',
    name: 'VAR Sabotage Remote',
    description: 'The VAR "breaks down" far more often.',
    cost: 1500,
    modifier: { varBreakChanceBonus: 0.1 }
  },
  {
    id: 'burner-phone',
    name: 'Burner Phone',
    description: 'Sponsor nagging costs you half the payout penalty.',
    cost: 700,
    modifier: { payoutPenaltyMultiplier: 0.5 }
  }
];

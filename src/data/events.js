/**
 * Random match events. Effects:
 * 'corruption-relief' — lowers the corruption meter by `amount`
 * 'corruption-spike'  — raises the corruption meter by `amount`
 * 'none'              — pure flavor chaos
 */
export const RANDOM_EVENTS = [
  {
    id: 'var-broken',
    headline: '📺 VAR MYSTERIOUSLY BROKEN!',
    effect: 'corruption-relief',
    amount: 15
  },
  {
    id: 'confetti-storm',
    headline: '🎊 THE CROWD BURIES YOU IN CONFETTI!',
    effect: 'corruption-spike',
    amount: 10
  },
  {
    id: 'coach-wink',
    headline: '😉 THE COACH WINKS AT YOU. EVERYONE SAW IT.',
    effect: 'corruption-spike',
    amount: 8
  },
  {
    id: 'mass-dive',
    headline: '🤸 FIVE PLAYERS DIVE AT ONCE. OSCAR-WORTHY.',
    effect: 'none'
  },
  {
    id: 'streaker-mascot',
    headline: '🐔 THE MASCOT INVADES THE PITCH!',
    effect: 'corruption-relief',
    amount: 8
  }
];

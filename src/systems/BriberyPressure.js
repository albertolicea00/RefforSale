import Phaser from 'phaser';

const NAG_INTERVAL_MINUTES = 12;
const PAYOUT_DECAY = 50;

const NAG_MESSAGES = [
  'DO SOMETHING!',
  'We are not paying you to be fair!!',
  'That yellow card better be coming...',
  'My grandma whistles more penalties than you.',
  'Remember who bought your vacation house.',
  'The briefcase can be un-delivered, you know.'
];

const PRAISE_MESSAGES = [
  'Beautiful call. Disgusting. We love it.',
  "That's our referee! 💰",
  'The boss is smiling. The boss never smiles.'
];

/**
 * The team that bought you keeps the pressure on. Go too long without
 * a corrupt call and they send angry messages and shave your payout.
 */
export default class BriberyPressure extends Phaser.Events.EventEmitter {
  constructor(scene) {
    super();
    this.scene = scene;
    this.minutesSinceLastFavor = 0;
    this.payoutPenalty = 0;
  }

  onMinute() {
    this.minutesSinceLastFavor++;

    if (this.minutesSinceLastFavor > 0 && this.minutesSinceLastFavor % NAG_INTERVAL_MINUTES === 0) {
      this.emit('message', Phaser.Utils.Array.GetRandom(NAG_MESSAGES));
      this.payoutPenalty += PAYOUT_DECAY;
      this.emit('payout-penalty', this.payoutPenalty);
    }
  }

  onDecision(decision) {
    // Any corrupt action calms the sponsors down.
    this.minutesSinceLastFavor = 0;

    if (decision.type === 'phantom-penalty' || decision.type === 'red-card') {
      this.emit('message', Phaser.Utils.Array.GetRandom(PRAISE_MESSAGES));
    }
  }

  getPayoutPenalty() {
    return this.payoutPenalty;
  }
}

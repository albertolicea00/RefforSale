import Phaser from 'phaser';

const BUST_THRESHOLD = 100;
const COOL_DOWN_PER_MINUTE = 1.5;

/** How suspicious each decision looks to the crowd. */
const SUSPICION = {
  'yellow-card': 8,
  'red-card': 18,
  'phantom-penalty': 25,
  'self-trip': 12,
  'ignored-foul': 10
};

/**
 * Tracks how obvious your corruption is. Fills with every shady call,
 * cools down slowly while you behave. Hitting the threshold means the
 * crowd figures you out and the run is over.
 */
export default class CorruptionMeter extends Phaser.Events.EventEmitter {
  constructor(scene) {
    super();
    this.scene = scene;
    this.value = 0;
    this.busted = false;

    scene.events.on('minute', () => this.coolDown());
  }

  onDecision(decision) {
    const suspicion = SUSPICION[decision.type] ?? 5;
    // Calls with no plausible target look extra suspicious.
    const noTargetPenalty = decision.target ? 0 : suspicion * 0.5;
    this.add(suspicion + noTargetPenalty);
  }

  add(amount) {
    if (this.busted) return;
    this.value = Phaser.Math.Clamp(this.value + amount, 0, BUST_THRESHOLD);
    this.emit('changed', this.value);

    if (this.value >= BUST_THRESHOLD) {
      this.busted = true;
      this.emit('busted');
    }
  }

  coolDown() {
    if (this.busted || this.value === 0) return;
    this.value = Math.max(0, this.value - COOL_DOWN_PER_MINUTE);
    this.emit('changed', this.value);
  }

  isBusted() {
    return this.busted;
  }
}

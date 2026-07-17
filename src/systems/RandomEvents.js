import Phaser from 'phaser';
import { RANDOM_EVENTS } from '../data/events.js';

const EVENT_CHANCE_PER_MINUTE = 0.08;
const MIN_MINUTES_BETWEEN_EVENTS = 8;

/**
 * Fires absurd match events (VAR "breaks", confetti storms, winking
 * coaches) at random minutes to keep the chaos flowing.
 */
export default class RandomEvents extends Phaser.Events.EventEmitter {
  constructor(scene) {
    super();
    this.scene = scene;
    this.lastEventMinute = -MIN_MINUTES_BETWEEN_EVENTS;
  }

  maybeTrigger(minute) {
    if (minute - this.lastEventMinute < MIN_MINUTES_BETWEEN_EVENTS) return;
    if (Math.random() > EVENT_CHANCE_PER_MINUTE) return;

    const event = Phaser.Utils.Array.GetRandom(RANDOM_EVENTS);
    this.lastEventMinute = minute;
    this.applyEffect(event);
    this.emit('event', event);
  }

  applyEffect(event) {
    switch (event.effect) {
      case 'corruption-relief':
        // Broken VAR: nobody can double-check you for a while.
        this.scene.corruption.add(-event.amount);
        break;
      case 'corruption-spike':
        // All eyes on you.
        this.scene.corruption.add(event.amount);
        break;
      case 'none':
      default:
        break;
    }
  }
}

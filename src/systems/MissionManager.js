import Phaser from 'phaser';

const MISSIONS_PER_MATCH = 3;

/**
 * Picks secret missions for the match, tracks their progress from
 * referee decisions and match time, and settles the dirty money at
 * full time.
 */
export default class MissionManager extends Phaser.Events.EventEmitter {
  constructor(scene, missionPool) {
    super();
    this.scene = scene;
    this.pool = missionPool;
    this.active = [];
  }

  startMatch() {
    this.active = Phaser.Utils.Array.Shuffle([...this.pool])
      .slice(0, MISSIONS_PER_MATCH)
      .map((def) => ({ ...def, completed: false, failed: false, progress: 0 }));
    this.emit('missions-updated', this.active);
  }

  onMinute(minute) {
    for (const mission of this.active) {
      if (mission.completed || mission.failed) continue;

      if (mission.deadline && minute > mission.deadline) {
        if (mission.type === 'deny-goals') {
          // Surviving until the deadline without conceding completes it.
          mission.completed = true;
        } else {
          mission.failed = true;
        }
      }
    }
    this.emit('missions-updated', this.active);
  }

  onDecision(decision) {
    for (const mission of this.active) {
      if (mission.completed || mission.failed) continue;

      const matchesType = mission.decisionType === decision.type;
      const beforeDeadline = !mission.deadline || decision.minute <= mission.deadline;

      if (matchesType && beforeDeadline) {
        mission.progress++;
        if (mission.progress >= (mission.count ?? 1)) {
          mission.completed = true;
        }
      }
    }
    this.emit('missions-updated', this.active);
  }

  settleMatch() {
    const earned = this.active
      .filter((m) => m.completed)
      .reduce((sum, m) => sum + m.reward, 0);
    const penalty = this.scene.bribery.getPayoutPenalty();
    const earnings = Math.max(0, earned - penalty);

    return { earnings, missions: this.active };
  }
}

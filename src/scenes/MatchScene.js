import Phaser from 'phaser';
import CorruptionMeter from '../systems/CorruptionMeter.js';
import BriberyPressure from '../systems/BriberyPressure.js';
import MissionManager from '../systems/MissionManager.js';
import RandomEvents from '../systems/RandomEvents.js';
import { MISSIONS } from '../data/missions.js';

const MATCH_LENGTH_MINUTES = 90;
const REAL_SECONDS_PER_MATCH_MINUTE = 1.5;

export default class MatchScene extends Phaser.Scene {
  constructor() {
    super({ key: 'MatchScene' });
  }

  create() {
    this.matchMinute = 0;
    this.score = { home: 0, away: 0 };

    this.corruption = new CorruptionMeter(this);
    this.bribery = new BriberyPressure(this);
    this.missions = new MissionManager(this, MISSIONS);
    this.randomEvents = new RandomEvents(this);

    this.drawPitch();
    this.spawnActors();

    this.cursors = this.input.keyboard.createCursorKeys();
    this.actionKeys = this.input.keyboard.addKeys({
      yellowCard: Phaser.Input.Keyboard.KeyCodes.Y,
      redCard: Phaser.Input.Keyboard.KeyCodes.R,
      whistle: Phaser.Input.Keyboard.KeyCodes.SPACE,
      trip: Phaser.Input.Keyboard.KeyCodes.T
    });

    this.matchClock = this.time.addEvent({
      delay: REAL_SECONDS_PER_MATCH_MINUTE * 1000,
      loop: true,
      callback: () => this.tickMinute()
    });

    this.scene.launch('UIScene', { match: this });
    this.missions.startMatch();
  }

  update() {
    this.moveReferee();
    this.handleActions();
  }

  tickMinute() {
    this.matchMinute++;
    this.events.emit('minute', this.matchMinute);
    this.bribery.onMinute(this.matchMinute);
    this.missions.onMinute(this.matchMinute);
    this.randomEvents.maybeTrigger(this.matchMinute);

    if (this.matchMinute >= MATCH_LENGTH_MINUTES) {
      this.endMatch();
    }
  }

  moveReferee() {
    const speed = 220;
    const body = this.referee.body;
    body.setVelocity(0);

    if (this.cursors.left.isDown) body.setVelocityX(-speed);
    else if (this.cursors.right.isDown) body.setVelocityX(speed);
    if (this.cursors.up.isDown) body.setVelocityY(-speed);
    else if (this.cursors.down.isDown) body.setVelocityY(speed);

    body.velocity.normalize().scale(speed);
  }

  handleActions() {
    const { yellowCard, redCard, whistle, trip } = this.actionKeys;

    if (Phaser.Input.Keyboard.JustDown(yellowCard)) {
      this.callDecision('yellow-card');
    }
    if (Phaser.Input.Keyboard.JustDown(redCard)) {
      this.callDecision('red-card');
    }
    if (Phaser.Input.Keyboard.JustDown(whistle)) {
      this.callDecision('phantom-penalty');
    }
    if (Phaser.Input.Keyboard.JustDown(trip)) {
      this.callDecision('self-trip');
    }
  }

  /**
   * Central entry point for every refereeing decision. Nearby away players
   * make the call "targeted"; the systems decide how corrupt it looked.
   */
  callDecision(type) {
    const target = this.findNearestPlayer(this.awayPlayers);
    const decision = { type, minute: this.matchMinute, target };

    this.corruption.onDecision(decision);
    this.missions.onDecision(decision);
    this.bribery.onDecision(decision);
    this.events.emit('decision', decision);
  }

  findNearestPlayer(group) {
    let nearest = null;
    let best = Number.MAX_VALUE;
    for (const player of group.getChildren()) {
      const d = Phaser.Math.Distance.Between(
        this.referee.x,
        this.referee.y,
        player.x,
        player.y
      );
      if (d < best) {
        best = d;
        nearest = player;
      }
    }
    return best < 120 ? nearest : null;
  }

  drawPitch() {
    const { width, height } = this.scale;
    const gfx = this.add.graphics();
    gfx.lineStyle(4, 0xffffff, 0.8);
    gfx.strokeRect(40, 40, width - 80, height - 80);
    gfx.strokeCircle(width / 2, height / 2, 80);
    gfx.lineBetween(width / 2, 40, width / 2, height - 40);
    // Penalty boxes
    gfx.strokeRect(40, height / 2 - 130, 140, 260);
    gfx.strokeRect(width - 180, height / 2 - 130, 140, 260);
  }

  spawnActors() {
    const { width, height } = this.scale;

    this.referee = this.physics.add
      .sprite(width / 2, height / 2 + 100, 'referee')
      .setCollideWorldBounds(true);

    this.homePlayers = this.physics.add.group();
    this.awayPlayers = this.physics.add.group();

    for (let i = 0; i < 5; i++) {
      this.homePlayers.create(
        Phaser.Math.Between(100, width / 2 - 60),
        Phaser.Math.Between(100, height - 100),
        'player-home'
      );
      this.awayPlayers.create(
        Phaser.Math.Between(width / 2 + 60, width - 100),
        Phaser.Math.Between(100, height - 100),
        'player-away'
      );
    }

    this.ball = this.physics.add
      .sprite(width / 2, height / 2, 'ball')
      .setBounce(1, 1)
      .setCollideWorldBounds(true)
      .setVelocity(Phaser.Math.Between(-150, 150), Phaser.Math.Between(-150, 150));
  }

  endMatch() {
    this.matchClock.remove();
    const results = this.missions.settleMatch();
    this.events.emit('match-over', {
      score: this.score,
      earnings: results.earnings,
      caught: this.corruption.isBusted()
    });
    this.scene.pause();
  }
}

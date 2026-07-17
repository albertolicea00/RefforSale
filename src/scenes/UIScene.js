import Phaser from 'phaser';

export default class UIScene extends Phaser.Scene {
  constructor() {
    super({ key: 'UIScene' });
  }

  init(data) {
    this.match = data.match;
  }

  create() {
    const { width } = this.scale;

    this.clockText = this.add
      .text(width / 2, 16, "0'", { fontSize: '28px', fontStyle: 'bold', color: '#ffffff' })
      .setOrigin(0.5, 0);

    this.corruptionLabel = this.add.text(24, 16, 'CORRUPTION', {
      fontSize: '14px',
      color: '#ffffff'
    });
    this.corruptionBarBg = this.add.rectangle(24, 40, 200, 18, 0x000000, 0.5).setOrigin(0);
    this.corruptionBar = this.add.rectangle(26, 42, 0, 14, 0xd00000).setOrigin(0);

    this.missionText = this.add.text(24, 72, '', {
      fontSize: '14px',
      color: '#ffd60a',
      wordWrap: { width: 320 }
    });

    this.bribeText = this.add
      .text(width - 24, 16, '', {
        fontSize: '16px',
        fontStyle: 'italic',
        color: '#ff8fa3',
        align: 'right',
        wordWrap: { width: 360 }
      })
      .setOrigin(1, 0);

    this.wireMatchEvents();
  }

  wireMatchEvents() {
    const m = this.match;

    m.events.on('minute', (minute) => {
      this.clockText.setText(`${minute}'`);
    });

    m.corruption.on('changed', (value) => {
      this.corruptionBar.width = 196 * (value / 100);
      this.corruptionBar.fillColor = value > 70 ? 0xd00000 : value > 40 ? 0xf77f00 : 0x70e000;
    });

    m.missions.on('missions-updated', (missions) => {
      const lines = missions.map(
        (mi) => `${mi.completed ? '✅' : mi.failed ? '❌' : '⬜'} ${mi.description}`
      );
      this.missionText.setText(lines.join('\n'));
    });

    m.bribery.on('message', (msg) => {
      this.bribeText.setText(`📱 ${msg}`);
      this.time.delayedCall(4000, () => this.bribeText.setText(''));
    });

    m.randomEvents.on('event', (event) => {
      this.flashBanner(event.headline);
    });

    m.events.on('match-over', (result) => {
      this.showFullTime(result);
    });
  }

  flashBanner(text) {
    const { width, height } = this.scale;
    const banner = this.add
      .text(width / 2, height / 2 - 200, text, {
        fontSize: '32px',
        fontStyle: 'bold',
        color: '#ffffff',
        backgroundColor: '#7209b7',
        padding: { x: 16, y: 8 }
      })
      .setOrigin(0.5)
      .setAlpha(0);

    this.tweens.add({
      targets: banner,
      alpha: 1,
      y: '+=30',
      duration: 300,
      yoyo: true,
      hold: 2200,
      onComplete: () => banner.destroy()
    });
  }

  showFullTime(result) {
    const { width, height } = this.scale;
    const verdict = result.caught
      ? '🚨 THE CROWD FOUND OUT. SCANDAL! 🚨'
      : `💰 Dirty money earned: $${result.earnings}`;

    this.add
      .text(width / 2, height / 2, `FULL TIME\n${verdict}`, {
        fontSize: '40px',
        fontStyle: 'bold',
        color: '#ffffff',
        backgroundColor: '#000000',
        align: 'center',
        padding: { x: 24, y: 16 }
      })
      .setOrigin(0.5);
  }
}

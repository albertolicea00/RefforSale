import Phaser from 'phaser';

export default class BootScene extends Phaser.Scene {
  constructor() {
    super({ key: 'BootScene' });
  }

  preload() {
    // Placeholder textures generated at runtime until real art lands.
    this.createPlaceholderTextures();
  }

  create() {
    this.scene.start('MatchScene');
  }

  createPlaceholderTextures() {
    const gfx = this.make.graphics({ x: 0, y: 0 }, false);

    // Referee: black shirt, tiny and suspicious
    gfx.fillStyle(0x111111).fillRect(0, 0, 32, 48);
    gfx.generateTexture('referee', 32, 48);
    gfx.clear();

    // Home player (the team that paid you)
    gfx.fillStyle(0xd62828).fillRect(0, 0, 32, 48);
    gfx.generateTexture('player-home', 32, 48);
    gfx.clear();

    // Away player (the team you must sabotage)
    gfx.fillStyle(0x0077b6).fillRect(0, 0, 32, 48);
    gfx.generateTexture('player-away', 32, 48);
    gfx.clear();

    // Ball
    gfx.fillStyle(0xffffff).fillCircle(8, 8, 8);
    gfx.generateTexture('ball', 16, 16);
    gfx.clear();

    // Cards
    gfx.fillStyle(0xffd60a).fillRect(0, 0, 20, 28);
    gfx.generateTexture('card-yellow', 20, 28);
    gfx.clear();
    gfx.fillStyle(0xd00000).fillRect(0, 0, 20, 28);
    gfx.generateTexture('card-red', 20, 28);

    gfx.destroy();
  }
}

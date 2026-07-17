import Phaser from 'phaser';
import BootScene from './scenes/BootScene.js';
import MatchScene from './scenes/MatchScene.js';
import UIScene from './scenes/UIScene.js';

const config = {
  type: Phaser.AUTO,
  parent: 'game-container',
  width: 1280,
  height: 720,
  backgroundColor: '#2d8a3e',
  physics: {
    default: 'arcade',
    arcade: {
      debug: false
    }
  },
  scale: {
    mode: Phaser.Scale.FIT,
    autoCenter: Phaser.Scale.CENTER_BOTH
  },
  scene: [BootScene, MatchScene, UIScene]
};

export default new Phaser.Game(config);

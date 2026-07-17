This file provides guidance to AI coding agents when working with code in this repository.

## Project Overview

**Ref for Sale** is a comedy game where the player is a bought referee completing secret corrupt objectives each match (unjustified cards, phantom penalties, ignoring fouls, "accidental" trips). Tone is absurd, cartoonish and harmless — Goat Simulator / Untitled Goose Game style. No real teams, leagues, referees or violence.

## Tech Stack

- **Engine:** Phaser 3 (arcade physics)
- **Bundler:** Vite
- **Language:** JavaScript, ES modules only — no TypeScript, no CommonJS

## Commands

```bash
npm run dev      # dev server on port 3000
npm run build    # production build (must pass before any PR)
npm run preview  # serve the production build locally
```

No test runner or linter is configured yet.

## Architecture

Everything flows through `MatchScene.callDecision(type)` — the single entry point for every refereeing decision. It builds a `decision` object (`{ type, minute, target }`) and fans it out to each system. Never bypass it when adding a new corrupt action.

```
src/main.js                 Phaser config, registers scenes
src/scenes/
  BootScene.js              generates placeholder textures at runtime (no asset files yet)
  MatchScene.js             match loop: clock, referee input, callDecision() hub
  UIScene.js                HUD overlay; listens to system events, renders meter/missions/messages
src/systems/                one class per file, all extend Phaser.Events.EventEmitter
  CorruptionMeter.js        suspicion per decision, cools down per minute, busts run at 100
  BriberyPressure.js        sponsor nag messages + payout penalties when playing too clean
  MissionManager.js         draws 3 missions per match from pool, settles earnings at full time
  RandomEvents.js           chance-per-minute absurd events (VAR breakdown, confetti, winks)
src/data/                   pure data modules, no logic
  missions.js               mission pool (decisionType, count, deadline, reward)
  events.js                 random event pool (effect: corruption-relief | corruption-spike | none)
  upgrades.js               Corrupt Referee Kit upgrades (modifier keys consumed by systems)
```

### Event flow

- Scenes and systems communicate through events, never direct method calls from UI into systems.
- `MatchScene.events` emits: `minute`, `decision`, `match-over`.
- Each system emits its own events (`changed`, `busted`, `message`, `missions-updated`, `event`); `UIScene.wireMatchEvents()` subscribes to all of them.

### Decision types

Current set: `yellow-card`, `red-card`, `phantom-penalty`, `self-trip`, `ignored-foul`. Adding a new one requires: a suspicion value in `CorruptionMeter.SUSPICION`, a key binding + `callDecision` call in `MatchScene`, and (optionally) missions in `src/data/missions.js`.

## Conventions

- **All code, comments, commits and docs in English.**
- **Conventional Commits** (`feat:`, `fix:`, `docs:`, `chore:`...) — see CONTRIBUTING.md. No AI attribution or co-author trailers in commit messages.
- Gameplay numbers (rewards, deadlines, suspicion values, event chances) live in `src/data/` or as named constants at the top of the owning system — never inline magic numbers in scene code.
- One system per file; systems take `scene` in the constructor and self-subscribe to the events they need.
- Keep humor absurd and harmless; keep content fictional.

## Known Gaps

- No goal/ball simulation yet — `deny-goals` missions auto-complete at their deadline.
- Player sprites are placeholder rectangles generated in `BootScene`; no AI movement.
- Upgrades in `src/data/upgrades.js` are defined but not yet consumed by any system.
- No persistence (money/upgrades between matches) and no menu/shop scenes.

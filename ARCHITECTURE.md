# Architecture

Technical overview of **Ref for Sale**. For contribution rules see [CONTRIBUTING.md](CONTRIBUTING.md); for the game pitch see [README.md](README.md).

## High-Level Design

The game is a single Phaser 3 application composed of three layers:

```
┌──────────────────────────────────────────────────────┐
│                      Scenes                          │
│  BootScene ──▶ MatchScene ◀──── UIScene (overlay)    │
│                    │                                 │
│              callDecision()                          │
│                    │ fan-out                         │
├────────────────────┼─────────────────────────────────┤
│                  Systems (event emitters)            │
│  CorruptionMeter  BriberyPressure                    │
│  MissionManager   RandomEvents                       │
├──────────────────────────────────────────────────────┤
│                    Data (pure modules)               │
│  missions.js      events.js      upgrades.js         │
└──────────────────────────────────────────────────────┘
```

1. **Scenes** own rendering, input and the match clock.
2. **Systems** own gameplay state and rules. Each is a plain class extending `Phaser.Events.EventEmitter`, instantiated by `MatchScene` and communicating exclusively through events.
3. **Data** modules are logic-free definition pools consumed by systems.

Dependencies point downward only: scenes know systems, systems know data, data knows nothing.

## The Decision Pipeline

Every refereeing action funnels through one hub, `MatchScene.callDecision(type)`:

```
player input (Y / R / Space / T)
        │
        ▼
MatchScene.callDecision(type)
        │  builds { type, minute, target }
        │  target = nearest away player within 120px (or null)
        ├──▶ CorruptionMeter.onDecision()   raises suspicion
        ├──▶ MissionManager.onDecision()    advances matching missions
        ├──▶ BriberyPressure.onDecision()   resets sponsor patience
        └──▶ events.emit('decision')        anything else may listen
```

**Invariant:** new corrupt actions must go through `callDecision`. Never let a scene or system mutate another system's state directly.

### Decision object

```js
{
  type: 'yellow-card' | 'red-card' | 'phantom-penalty' | 'self-trip' | 'ignored-foul',
  minute: number,        // match minute the call was made
  target: Sprite | null  // nearest away player, null if nobody was close
}
```

A `null` target makes the call look extra suspicious (see `CorruptionMeter`).

## The Match Clock

`MatchScene` runs a repeating timer (`REAL_SECONDS_PER_MATCH_MINUTE`, currently 1.5s = 1 match minute, 90 minutes total). Each tick:

1. Increments `matchMinute` and emits `minute`.
2. `BriberyPressure.onMinute()` — nag/payout-decay checks.
3. `MissionManager.onMinute()` — deadline checks.
4. `RandomEvents.maybeTrigger()` — chance roll for an absurd event.
5. At minute 90: `endMatch()` → mission settlement → `match-over` event → scene pause.

All time-based logic keys off match minutes, never real time, so match speed can be tuned in one constant.

## Systems

### CorruptionMeter

- State: `value` (0–100), `busted`.
- Each decision type has a suspicion cost (`SUSPICION` table); targetless calls cost +50%.
- Cools down `COOL_DOWN_PER_MINUTE` every match minute.
- At 100 emits `busted` — the crowd caught you, run over.
- Events out: `changed(value)`, `busted`.

### BriberyPressure

- Tracks `minutesSinceLastFavor`; every `NAG_INTERVAL_MINUTES` without a corrupt call sends a nag message and adds `PAYOUT_DECAY` to the payout penalty.
- Any decision resets the counter; spicy calls (red card, phantom penalty) trigger praise messages.
- Events out: `message(text)`, `payout-penalty(total)`.

### MissionManager

- On match start shuffles the pool and draws `MISSIONS_PER_MATCH` (3).
- Two mission shapes:
  - **decision missions** — need `count` decisions of `decisionType`, optionally before `deadline`.
  - **deny-goals missions** — complete by *surviving* until `deadline` (goal simulation pending, see Roadmap).
- `settleMatch()` = sum of completed rewards − bribery payout penalty, floored at 0.
- Events out: `missions-updated(active[])`.

### RandomEvents

- Per-minute chance roll (`EVENT_CHANCE_PER_MINUTE`) with a minimum gap (`MIN_MINUTES_BETWEEN_EVENTS`).
- Effects mutate the corruption meter (`corruption-relief` / `corruption-spike`) or are pure flavor (`none`).
- Events out: `event(def)` — UIScene renders the headline banner.

## UI Layer

`UIScene` runs in parallel with `MatchScene` (launched, not started) and is strictly read-only: it subscribes in `wireMatchEvents()` and renders. It never calls system methods that mutate state. UI elements:

- match clock, corruption bar (green → orange → red), mission checklist, sponsor message toast, event banner, full-time screen.

## Data Contracts

| File | Shape | Consumed by |
| --- | --- | --- |
| `data/missions.js` | `{ id, type, decisionType?, description, count?, deadline?, reward }` | MissionManager |
| `data/events.js` | `{ id, headline, effect, amount? }` | RandomEvents |
| `data/upgrades.js` | `{ id, name, description, cost, modifier }` | *(not wired yet)* |

Gameplay tuning lives in these files or in named constants at the top of the owning system — never inline in scene code.

## Adding Content — Checklists

**New corrupt action:**
1. Add suspicion value to `SUSPICION` in `CorruptionMeter.js`.
2. Add key binding in `MatchScene.create()` and a `callDecision('<type>')` call in `handleActions()`.
3. Optionally add missions using the new `decisionType` to `data/missions.js`.

**New mission:** append to `data/missions.js` — no code changes needed if it uses an existing `decisionType`.

**New random event:** append to `data/events.js`; if it needs a new `effect`, handle it in `RandomEvents.applyEffect()`.

## Roadmap / Known Gaps

- **Ball & goal simulation** — biggest gap; `deny-goals` missions currently auto-complete at their deadline because goals cannot happen yet.
- **Player AI** — players are static rectangles; need wandering, diving, arguing and swarming behaviors.
- **Upgrade system** — `data/upgrades.js` modifiers (`suspicionMultiplier`, `coolDownMultiplier`, `varBreakChanceBonus`, `payoutPenaltyMultiplier`) defined but not consumed; needs a shop scene and persistence.
- **Meta loop** — money persistence between matches, match select, career progression.
- **Real art & audio** — `BootScene` generates placeholder textures at runtime; replace with sprite sheets and add whistle/crowd SFX.

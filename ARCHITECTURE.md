# Architecture

Technical overview of **Ref for Sale** (Unity 6, 3D). For contribution rules see [CONTRIBUTING.md](CONTRIBUTING.md); for the game pitch see [README.md](README.md). The retired 2D prototype lives on the `phaser-prototype` branch.

## High-Level Design

The game is a Unity project composed of three layers:

```
┌──────────────────────────────────────────────────────┐
│              Scene layer (MonoBehaviours)            │
│  MatchManager ◀── RefereeController                  │
│       │       ◀── MatchHUD (read-only)               │
│  CallDecision()   PlayerAgent (wander AI)            │
│       │ fan-out                                      │
├───────┼──────────────────────────────────────────────┤
│       ▼      Systems (plain C# classes)              │
│  CorruptionMeter  BriberyPressure                    │
│  MissionManager   RandomEvents                       │
├──────────────────────────────────────────────────────┤
│           Data (ScriptableObjects, no logic)         │
│  MissionDefinition  EventDefinition  UpgradeDefinition│
└──────────────────────────────────────────────────────┘
```

1. **Scene layer** owns rendering, input, physics and the match clock. Only these classes are MonoBehaviours.
2. **Systems** own gameplay state and rules. Plain C# classes constructed in `MatchManager.Awake()`, communicating outward exclusively through `System.Action` events.
3. **Data** is ScriptableObject definition pools (created via `Assets → Create → Ref for Sale/...`) serialized onto the MatchManager inspector.

Dependencies point downward only: scene layer knows systems, systems know data, data knows nothing.

## The Decision Pipeline

Every refereeing action funnels through one hub, `MatchManager.CallDecision(DecisionType)`:

```
player input (Y / R / Space / T in RefereeController)
        │
        ▼
MatchManager.CallDecision(type)
        │  builds Decision { Type, Minute, Target }
        │  Target = nearest Away PlayerAgent within decisionTargetRadius (else null)
        ├──▶ CorruptionMeter.OnDecision()   raises suspicion
        ├──▶ MissionManager.OnDecision()    advances matching missions
        ├──▶ BriberyPressure.OnDecision()   resets sponsor patience
        └──▶ DecisionCalled event           anything else may listen
```

**Invariant:** new corrupt actions must go through `CallDecision`. Never let a component mutate another system's state directly.

### Decision struct

```csharp
public readonly struct Decision
{
    public readonly DecisionType Type;   // YellowCard | RedCard | PhantomPenalty | SelfTrip | IgnoredFoul
    public readonly int Minute;          // match minute the call was made
    public readonly PlayerAgent Target;  // nearest away player, null if nobody was close
}
```

A `null` target makes the call 50% more suspicious (see `CorruptionMeter`).

## The Match Clock

`MatchManager` runs a coroutine (`realSecondsPerMatchMinute`, default 1.5s = 1 match minute, 90 minutes total). Each tick:

1. Increments `MatchMinute` and raises `MinuteTicked`.
2. `CorruptionMeter.CoolDown()` — meter decay.
3. `BriberyPressure.OnMinute()` — nag/payout-decay checks.
4. `MissionManager.OnMinute()` — deadline checks.
5. `RandomEvents.MaybeTrigger()` — chance roll for an absurd event.
6. Busted meter or minute 90 → `EndMatch()` → mission settlement → `MatchEnded` event.

All time-based logic keys off match minutes, never real time, so match speed is tunable in one inspector field.

## Systems

### CorruptionMeter

- State: `Value` (0–100), `Busted`.
- Each decision type has a suspicion cost (`Suspicion` table); targetless calls cost +50%.
- Cools down `CoolDownPerMinute` every match minute.
- At 100 raises `BustedOut` — the crowd caught you; MatchManager ends the run.
- Events out: `Changed(float)`, `BustedOut`.

### BriberyPressure

- Tracks minutes since the last corrupt call; every `NagIntervalMinutes` without one sends a nag message and adds `PayoutDecay` to `PayoutPenalty`.
- Any decision resets the counter; spicy calls (red card, phantom penalty) trigger praise messages.
- Events out: `MessageSent(string)`, `PayoutPenaltyChanged(int)`.

### MissionManager

- On match start shuffles the pool and draws `MissionsPerMatch` (3) into `MissionState` wrappers (`Progress`, `Completed`, `Failed`).
- Two mission kinds (`MissionKind`):
  - **Decision** — needs `count` decisions of `decisionType`, optionally before `deadline`.
  - **DenyGoals** — completes by *surviving* until `deadline` (goal simulation pending, see Roadmap).
- `SettleMatch(payoutPenalty)` = sum of completed rewards − bribery payout penalty, floored at 0.
- Events out: `MissionsUpdated(IReadOnlyList<MissionState>)`.

### RandomEvents

- Per-minute chance roll (`EventChancePerMinute`) with a minimum gap (`MinMinutesBetweenEvents`).
- Effects mutate the corruption meter (`CorruptionRelief` / `CorruptionSpike`) or are pure flavor (`None`).
- Events out: `EventTriggered(EventDefinition)` — MatchHUD renders the headline banner.

## UI Layer

`MatchHUD` is strictly read-only: it subscribes in `Start()` and renders. It never calls system methods that mutate state. Widgets:

- match clock, corruption fill bar (green → orange → red), mission checklist, sponsor message toast, event banner, full-time panel.

## Data Contracts

| ScriptableObject | Fields | Consumed by |
| --- | --- | --- |
| `MissionDefinition` | `description, kind, decisionType, count, deadline (0 = none), reward` | MissionManager |
| `EventDefinition` | `headline, effect, amount` | RandomEvents |
| `UpgradeDefinition` | `displayName, description, cost, modifier fields` | *(not wired yet)* |

Gameplay tuning lives in these assets or in named constants at the top of the owning class — never inline in scene code.

## Scene Setup Checklist

No scene is committed yet. To build the match scene:

1. Ground plane (~70×45) + directional light + camera (top-down/angled follow).
2. Empty GameObject **MatchManager** with the `MatchManager` component; assign the referee transform and populate the mission/event pools with ScriptableObject assets (`Assets → Create → Ref for Sale/...`).
3. Capsule **Referee** with `CharacterController` + `RefereeController` (assign MatchManager).
4. ~5 capsules per team with `PlayerAgent` (set `Team` — Home = red = paid you, Away = blue = sabotage them).
5. Canvas **HUD** with `MatchHUD`: TMP texts (clock, missions, sponsor, banner, full time), filled Image for the corruption bar, full-time panel (inactive).

## Adding Content — Checklists

**New corrupt action:**
1. Add the value to the `DecisionType` enum and a suspicion cost to `CorruptionMeter.Suspicion`.
2. Add a key binding + `CallDecision` call in `RefereeController.HandleActions()`.
3. Optionally create mission assets using the new type.

**New mission:** create a `MissionDefinition` asset and add it to the MatchManager pool — no code changes if it uses an existing decision type.

**New random event:** create an `EventDefinition` asset; if it needs a new effect, extend `EventEffect` and handle it in `RandomEvents.ApplyEffect()`.

## Roadmap / Known Gaps

- **Ball & goal simulation** — biggest gap; `DenyGoals` missions currently auto-complete at their deadline because goals cannot happen yet.
- **Player AI** — `PlayerAgent` only wanders; needs ball-chasing, diving, arguing and referee-swarming behaviors.
- **Upgrade system** — `UpgradeDefinition` modifiers (`suspicionMultiplier`, `coolDownMultiplier`, `varBreakChanceBonus`, `payoutPenaltyMultiplier`) defined but not consumed; needs a shop scene and persistence.
- **Meta loop** — money persistence between matches, match select, career progression.
- **Scene & art** — commit the match scene, prefabs and ScriptableObject content packs; replace capsules with character models; add whistle/crowd SFX.

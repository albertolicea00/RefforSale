This file provides guidance to AI coding agents when working with code in this repository.

## Project Overview

**Ref for Sale** is a 3D comedy game where the player is a bought referee completing secret corrupt objectives each match (unjustified cards, phantom penalties, ignoring fouls, "accidental" trips). Tone is absurd, cartoonish and harmless — Goat Simulator / Untitled Goose Game style. No real teams, leagues, referees or violence.

The 2D web prototype (Phaser 3 + Vite) is preserved on the `phaser-prototype` branch. `main` is the Unity project — do not port Phaser code back here.

## Tech Stack

- **Engine:** Unity 6 (6000.0 LTS), 3D, built-in render pipeline
- **Language:** C#
- **Input:** legacy Input Manager (`Input.GetAxisRaw` / `GetKeyDown`) — no Input System package
- **UI:** uGUI + TextMeshPro

## Workflow

- No CLI build — open the project in the Unity editor and press Play to test.
- No test runner or linter configured yet.
- Always commit `.meta` files alongside new assets; never commit `Library/`, `Temp/`, `obj/` (gitignored).
- If Unity prompts about the editor version, `ProjectSettings/ProjectVersion.txt` may need adjusting to the installed 6000.0.x version.

## Architecture

Everything flows through `MatchManager.CallDecision(DecisionType)` — the single entry point for every refereeing decision. It builds a `Decision` struct (`Type`, `Minute`, `Target`) and fans it out to each system. Never bypass it when adding a new corrupt action. See ARCHITECTURE.md for the full design.

```
Assets/Scripts/
  Core/
    MatchManager.cs         MonoBehaviour: match clock coroutine + CallDecision() hub
    Decision.cs             DecisionType enum, Decision + MatchResult structs
  Systems/                  plain C# classes (NOT MonoBehaviours), events via System.Action
    CorruptionMeter.cs      suspicion per decision, cools down per minute, busts run at 100
    BriberyPressure.cs      sponsor nag messages + payout penalties when playing too clean
    MissionManager.cs       draws 3 missions per match from pool, settles earnings at full time
    RandomEvents.cs         chance-per-minute absurd events (VAR breakdown, confetti, winks)
  Data/                     ScriptableObjects, no logic (CreateAssetMenu under "Ref for Sale/")
    MissionDefinition.cs    kind (Decision | DenyGoals), decisionType, count, deadline, reward
    EventDefinition.cs      headline + effect (None | CorruptionRelief | CorruptionSpike)
    UpgradeDefinition.cs    Corrupt Referee Kit modifiers (defined, not wired yet)
  Players/
    RefereeController.cs    CharacterController movement + corrupt action keys (Y/R/Space/T)
    PlayerAgent.cs          Team enum (Home = paid you, Away = sabotage them), wander AI stub
  UI/
    MatchHUD.cs             read-only overlay; subscribes to events, never mutates state
```

### Event flow

- UI and gameplay communicate through C# events only — `MatchHUD` never calls mutating system methods.
- `MatchManager` exposes: `MinuteTicked`, `DecisionCalled`, `MatchEnded`.
- Systems expose their own events (`Changed`, `BustedOut`, `MessageSent`, `PayoutPenaltyChanged`, `MissionsUpdated`, `EventTriggered`).
- Systems are constructed in `MatchManager.Awake()` and receive their content pools (mission/event ScriptableObject lists serialized on the MatchManager inspector).

### Decision types

Current set: `YellowCard`, `RedCard`, `PhantomPenalty`, `SelfTrip`, `IgnoredFoul`. Adding a new one requires: a suspicion value in `CorruptionMeter.Suspicion`, a key binding + `CallDecision` call in `RefereeController.HandleActions()`, and (optionally) mission assets using the new type.

## Conventions

- **All code, comments, commits and docs in English.**
- **Conventional Commits** (`feat:`, `fix:`, `docs:`, `chore:`...) — see CONTRIBUTING.md. No AI attribution or co-author trailers in commit messages.
- Gameplay numbers (rewards, deadlines, suspicion values, event chances) live in ScriptableObjects or as named constants at the top of the owning class — never inline magic numbers.
- Gameplay systems stay plain C# classes; only scene-facing components (manager, controllers, HUD) are MonoBehaviours.
- Keep humor absurd and harmless; keep content fictional.

## Known Gaps

- No ball/goal simulation yet — `DenyGoals` missions auto-complete at their deadline.
- No scene, prefabs or ScriptableObject assets committed yet — see the scene setup checklist in ARCHITECTURE.md.
- `PlayerAgent` is a wander stub; diving, arguing and swarming behaviors pending.
- `UpgradeDefinition` modifiers are defined but not consumed by any system.
- No persistence (money/upgrades between matches) and no menu/shop scenes.

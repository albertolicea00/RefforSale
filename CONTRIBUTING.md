# Contributing to Ref for Sale

First off, thanks for taking the time to contribute! 🟨🟥

The following is a set of guidelines for contributing to **Ref for Sale**. These are mostly guidelines, not rules — use your best judgment, and feel free to propose changes to this document in a pull request.

## 📋 Table of Contents

- [Code of Conduct](#code-of-conduct)
- [How Can I Contribute?](#how-can-i-contribute)
- [Development Setup](#development-setup)
- [Branching Strategy](#branching-strategy)
- [Commit Messages](#commit-messages)
- [Pull Request Process](#pull-request-process)
- [Style Guidelines](#style-guidelines)

## Code of Conduct

This project and everyone participating in it is governed by the [Code of Conduct](CODE_OF_CONDUCT.md). By participating, you are expected to uphold this code.

## How Can I Contribute?

### 🐛 Reporting Bugs

- Check the [issue tracker](../../issues) to see if the bug has already been reported.
- If not, open a new issue using the **Bug Report** template.
- Include steps to reproduce, expected vs. actual behavior, and screenshots or recordings if possible.

### 💡 Suggesting Features

- Open a new issue using the **Feature Request** template.
- Explain the problem your idea solves and how it fits the game's absurd, comedic tone.
- Missions, random events and corrupt-referee upgrades are always welcome — the weirder, the better.

### 🔧 Submitting Code

- Look for issues labeled `good first issue` or `help wanted`.
- Comment on the issue before starting work so we can avoid duplicated effort.

## Development Setup

1. Fork and clone the repository:
   ```bash
   git clone https://github.com/<your-username>/RefforSale.git
   ```
2. Open the project folder with **Unity Hub** (Unity 6000.0 LTS or newer).
3. Open the match scene and press **Play** to verify everything runs before you start.

## Branching Strategy

- `main` — stable, always deployable.
- Feature branches: `feat/<short-description>` (e.g. `feat/var-sabotage-event`)
- Bug fixes: `fix/<short-description>` (e.g. `fix/corruption-meter-overflow`)
- Documentation: `docs/<short-description>`

## Commit Messages

This project follows the [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) specification:

```
<type>(<optional scope>): <description>

[optional body]
```

### Types

| Type | Purpose |
| --- | --- |
| `feat` | A new feature |
| `fix` | A bug fix |
| `docs` | Documentation only changes |
| `style` | Formatting, missing semicolons, etc. (no code change) |
| `refactor` | Code change that neither fixes a bug nor adds a feature |
| `perf` | Performance improvement |
| `test` | Adding or correcting tests |
| `chore` | Build process, tooling, dependencies |

### Examples

```
feat(missions): add phantom penalty mission type
fix(corruption): clamp meter value between 0 and 100
docs: update project structure in README
```

## Pull Request Process

1. Create your branch from `main`.
2. Make your changes, keeping commits small and focused.
3. Ensure the project compiles with no console errors and plays in the editor.
4. Fill in the pull request template completely.
5. Link the related issue (e.g. `Closes #42`).
6. Wait for review — at least one approval is required before merging.

## Style Guidelines

- **Language:** all code, comments, commit messages and documentation must be written in **English**.
- One class per file; gameplay systems are plain C# classes — only scene-facing components are MonoBehaviours.
- Keep gameplay values (mission timers, meter thresholds, payouts) in ScriptableObjects under `Assets/Scripts/Data/` or as named constants — never inline magic numbers in scene code.
- Always commit `.meta` files alongside new assets.
- Keep the humor absurd and harmless: no real-world violence, no real teams, leagues or referees.

Thanks for helping make the most corrupt referee in gaming history! 🏆

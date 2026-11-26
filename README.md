# CatsDice

A one-tap dice roguelike for Android about Sir Pounce, a pampered house cat who is certain he is a knight. Unity 6, URP 2D, UI Toolkit, pixel art drawn by code. A portfolio project, in development, not for sale.

<p>
  <img src="docs/images/title.png" width="300" alt="The title screen: Sir Pounce, the Baron asleep on his armchair, the menu and the House strip">
  <img src="docs/images/run.png" width="300" alt="The run screen at the start of quest 1: HUD, ledger, the living room, the dice, the Roll button and the Deed tray">
</p>

## The game

Sir Pounce borrows Treats from the Baron, pledges them to Deeds and rolls two dice. A 7 or 11 on the opening roll wins, a 2, 3 or 12 loses, anything else sets the Mark that the next rolls hunt. Every decision is one tap: a Deed, an Art, a Quick Plan, the dice. A run walks through a House of five rooms, each with its own twist and a boss quest; a won boss quest unlocks that room's Whisker Sense upgrade for every later run. Lose all five lives and the run is over, but the House remembers.

The rules descend from *Oops, I Died!*, a solo dice game that this project re-themes and extends. The theme, text, art and code here are original; the original's rulebook and art are not included.

## What is in the repo

| Path | What |
|---|---|
| `CatsDice/` | The Unity project (6000.3.28f1). Sources under `Assets/_Project/`, one assembly per folder. |
| `docs/CODING_STANDARDS.md` | The mandatory code rules. |
| `docs/ART_GUIDE.md` | How the pixel art is generated and how final art replaces it without touching code. |
| `tools/gate.sh` | The local quality gate: sweep, compile, EditMode tests; `FULL=1` adds PlayMode tests and an Android build. |
| `tools/sweep.sh` | The secrets-and-privacy sweep over the tree and the recent history. Runs in the gate and in CI. |
| `.github/workflows/ci.yml` | CI: the sweep on every push; Unity tests and the Android build once the license secrets exist. |
| `localization/*.csv` | The English text as spreadsheets; a new language is a filled column. |
| `CLAUDE.md` | The delivery rules the AI agent follows in this repo. |

## Architecture

| Assembly | Role |
|---|---|
| `CatsDice.Core` | Pure C#, no Unity references. The deterministic rules engine: Deeds, Arts, rooms, hazards, Whisker Sense, a replayable action log, and a balance simulator with scripted strategies. |
| `CatsDice.Data` | Content as ScriptableObjects generated from Core, Unity Localization tables (`ui`, `game`, `barks`, `store`, `codex`), CSV export and import. |
| `CatsDice.Meta` | The profile outside a run: Treats and Yarn ledgers, the House, the Quest of the Day, versioned saves with migrations. |
| `CatsDice.Services` | The seams the game plays against (saves, ads, purchases, leaderboard, identity, remote values, analytics) and local implementations that run the whole game offline. |
| `CatsDice.Presentation` | VContainer composition (root, meta and run scopes), UI Toolkit screens, a presenter and a presentation queue between the engine's events and the screen. |
| `CatsDice.Tools` | The pixel-art generator (sprites as data on one palette), the localization round trip, the scene builder. Scenes and settings assets are generated, never hand-edited. |
| `CatsDice.Tests.EditMode`, `CatsDice.Tests.PlayMode` | 458 EditMode tests on the engine, rules, saves, balance, sprites and theme; 26 PlayMode tests on the screens against the real engine. |

Every run is seeded and replayable: a saved run is restored by replaying its action log through the engine, golden seeds pin the rules in tests, and the balance simulator plays thousands of runs with scripted strategies and writes a Markdown report.

## Engineering practices

- **Standards.** Nullable reference types on, warnings as errors, types of at most 300 lines, one type per file, constructor injection only, no banned APIs (`System.Random`, `DateTime.Now`, `Resources.Load`, `FindObjectOfType`), every user-facing string a localization key. See `docs/CODING_STANDARDS.md`.
- **Delivery.** Feature branches into `develop` by pull request with the template in `.github/`, conventional commits, the local gate before every push, CI with actions pinned by commit SHA and a read-only token, a changelog kept per PR.
- **Privacy by construction.** The sweep in the gate and in CI fails on credentials, e-mail addresses, machine paths and an untracked local denylist, in the tree and in every line added since an audited baseline.
- **Built with an AI agent.** The code is written in Claude Code sessions. The owner sets the goals, makes the design decisions, playtests in the Editor, reviews and merges; the agent plans, implements, tests and documents under the rules in `CLAUDE.md`. Design debates and decisions live in the owner's vault outside the repo.

## Run it

1. Unity 6000.3.28f1 with Android Build Support, and Git LFS for the sprites and the font.
2. Open `CatsDice/` in the Editor, open `Assets/_Project/Scenes/Boot.unity` and press Play. The game runs offline against the local services.
3. Tests: Window > General > Test Runner, EditMode and PlayMode.
4. Optional, with the Unity CLI (`unity`) on the PATH: `tools/gate.sh` runs the sweep, the compile and the EditMode tests exactly as CI does.

## Status

In development on `develop`; `main` carries tagged versions only. Done: the rules engine, content and localization, the profile and the House, the services and their local fakes, the playable run with pixel art. Next: the title first on boot, a run-screen layout pass, a scripted tutorial, CI with a Unity license, release builds.

## Rights

Copyright 2026 roee3x. All rights reserved. The source is published for reading and evaluation; no license is granted to copy, modify, distribute or use it in other projects. Third-party components keep their own licenses: Silkscreen font (SIL Open Font License 1.1, `CatsDice/Assets/_Project/Content/Art/Fonts/Silkscreen-OFL.txt`), VContainer (MIT), Unity packages under the Unity terms.

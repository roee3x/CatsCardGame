# CatsDice: rules for every Claude session

This file is loaded automatically. It holds the delivery rules that are enforced by discipline rather than by GitHub (the repo is private on GitHub Free, so there is no branch protection). Code rules live in `docs/CODING_STANDARDS.md` and are mandatory. Design and decisions live in the owner's Obsidian vault under `Cats Dice Game`; every decision, debate and progress note goes there.

## Layout
- Repo root: this folder. Unity project: `CatsDice/` (Unity 6000.3.28f1, URP 2D, Android first). Always pass `--project-path CatsDice` (or set `UNITY_PROJECT_PATH`) to `unity` commands.
- Unity ignore rules live in `CatsDice/.gitignore` (managed block by `unity vcs doctor --fix`, custom rules below it). The root `.gitignore` holds repo-level rules only. Never put Unity rules in the root file.
- Original rulebook PDFs are private and never enter the repo.

## Branch model (owner's decision, 2026-11-10)
- `main` = production, full tagged versions only. `develop` = the version in development. `feature/<area>-<topic>` and `bug/<topic>` branch off `develop` and merge back into `develop` by pull request. `hotfix/<topic>` off `main`.
- Merging `develop` into `main` requires the owner's explicit written OK, every time. Approval never carries over.
- Direct pushes to `main` or `develop`: never. Everything arrives by PR with a merge commit (`gh pr merge --merge`).

## The gate before every push
```
tools/gate.sh          # compile + EditMode tests; FULL=1 adds PlayMode + Android build
```
Push only when it prints `GATE GREEN`. The gate is uncached and matches CI.

## After every push
- Watch CI on that exact commit: `gh run watch $(gh run list --commit "$(git rev-parse HEAD)" --workflow CI --limit 1 --json databaseId --jq '.[0].databaseId') --exit-status`.
- **Red CI stops new work** until it is fixed on the same branch. A rerun that passes is a flake to fix, not a pass.

## Before merging into develop
1. CI green on the exact head commit.
2. `git fetch origin && git merge-tree --write-tree origin/develop HEAD` exits 0.
3. Review pass with the code review skill; blockers and majors fixed, minors listed as follow-ups.
4. PR body follows `.github/PULL_REQUEST_TEMPLATE.md`.

## Commits
Conventional commits with the assembly as scope (`feat(core): ...`, `fix(ui): ...`, `chore(engine): ...`). End every commit with `Co-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>`. End every PR body with `🤖 Generated with [Claude Code](https://claude.com/claude-code)`.

## Working with the Editor
- Drive the open Editor through the Pipeline package (`unity command ...`), never by hand-editing scenes or prefabs. The CLI cannot launch the Editor from this environment; ask the owner to open it.
- `unity status --until-ready` before the first command of a session. Safe Mode means compile errors: read them from `unity status`, fix, do not work around.

## Vault
Every meaningful decision, debate and progress update goes to `C:\Users\Roee\Documents\Obsidian\Work Vault\Obsidian Vault\Cats Dice Game\` (Context, Debates, Memory, Solutions). Touch no other vault folder.

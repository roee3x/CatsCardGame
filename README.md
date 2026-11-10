# CatsDice

A mobile dice roguelike about Sir Pounce, a pampered house cat who is certain he is a knight. Unity 6.3 LTS, URP 2D, Android first.

## Layout
- `CatsDice/` — the Unity project (open this folder in Unity 6000.3.28f1).
- `docs/CODING_STANDARDS.md` — mandatory code rules.
- `tools/gate.sh` — the local quality gate to run before every push.
- `.github/workflows/ci.yml` — CI: tests on every push, Android build on `develop`, `main` and version tags.
- `CLAUDE.md` — delivery rules for AI sessions working in this repo.

## Branches
`main` holds production versions only. `develop` is the version in development. Tasks live on `feature/*` and `bug/*` branches off `develop` and return to it by pull request.

## Requirements
- Unity 6000.3.28f1 with Android Build Support (SDK, NDK, OpenJDK).
- Git with Git LFS.
- The Unity CLI (`unity`) for the gate, tests and builds.

## Build and test
```
tools/gate.sh                       # compile + EditMode tests
FULL=1 tools/gate.sh                # + PlayMode tests + Android build
unity test --mode EditMode CatsDice
unity build --target Android --output-path Builds/ --project-path CatsDice
```

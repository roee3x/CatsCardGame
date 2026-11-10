## What changed

<!-- One concern per PR. Describe the change in two or three sentences. -->

## Why

<!-- The problem or goal. Link the vault note or decision when there is one. -->

## How it was verified

<!-- Commands run, tests added, device checked (model + Android version), screenshots or video for anything visual. -->

- [ ] Local gate green on this exact commit (`unity recompile` clean, `unity test --mode EditMode` green)
- [ ] CI green on this exact commit
- [ ] `git merge-tree --write-tree origin/develop HEAD` is clean

## Reviewer checklist (docs/CODING_STANDARDS.md)

- [ ] Assembly graph respected; no new cross-assembly reference without a reason in this PR
- [ ] No rules logic in MonoBehaviours; Core decides, Presentation shows
- [ ] No `switch` or `if` chain on game logic that data or a strategy could replace
- [ ] No duplication (third copy extracted; no repeated literals)
- [ ] Constructor injection; no singletons, finders or static service access
- [ ] Naming table honoured; regions present and in order
- [ ] XML docs on every type and non-private member
- [ ] Tests added or updated; a bug fix includes the test that would have caught it
- [ ] No banned API (`System.Random`, `DateTime.Now`, `Resources.Load`, `FindObjectOfType`, coroutines in new code)
- [ ] Every user-facing string is a localization key

## Follow-ups

<!-- Anything noticed but deliberately left out of this PR. -->

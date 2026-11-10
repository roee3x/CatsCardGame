# Changelog

All notable changes to CatsDice. Versions follow semantic versioning; `main` carries only tagged versions.

## [Unreleased]
- Fresh Unity 6000.3.28f1 project (URP 2D template, Android target) replacing the 6.6 baseline.
- Repository rules: coding standards, editorconfig, PR template, local gate, CI workflow, delivery rules.
- `CatsDice.Core`: the deterministic rules engine (Deeds, Arts, ranks, hazards, cats, Quick Plans, replayable action log, balance simulator) with 88 EditMode tests.
- `CatsDice.Data` and `CatsDice.Tools`: content as ScriptableObjects generated from Core, Unity Localization 1.5.14 with English tables (`ui`, `game`, `barks`, `store`, `codex`), a pseudo-locale, and the CSV export/import that adds a language by filling a spreadsheet column. Assets reference text by entry id, so keys can be renamed in the CSV; the table names and content keys live in `CatsDice.Data.Localization` for runtime and Editor alike; the validator reports every problem in one list and checks every locale; an import skips files equal to a fresh export.

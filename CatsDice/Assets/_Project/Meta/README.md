# CatsDice.Meta

Everything the player owns and progresses outside a run, as pure C# (`noEngineReferences`, nullable on, warnings as
errors, XML docs required). References `CatsDice.Core` only; `CatsDice.Services` and `CatsDice.Presentation` depend on
it. Scope fixed in the vault note "Meta Models - MVP Scope".

| Folder | Holds |
|---|---|
| root | `RunContent` (rules, version, roster, plans) and `MetaContent` (run content plus reward, Court and Store catalogs): the data Meta is handed, built from the content catalog by the composition root; `Standard` mirrors the code-defined content for tests |
| `Yarn/` | `YarnLedger` (every grant and spend with a reason; never negative), `RewardPolicy` (Yarn for a finished run) |
| `Court/` | `CourtCatalog` (starter cat and prices), `CourtModel` (unlocked and selected cat) |
| `Codex/` | `CodexProgress` (hazards met, in order of first meeting) |
| `Daily/` | `DailyCalendar` (the day's seed and cat), `DailyProgress` (one ranked attempt per UTC day, streak, best) |
| `Store/` | `StoreCatalog` (products and what they grant), `StoreModel` (entitlements, receipts seen) |
| `Profile/` | `ProfileModel` (the aggregate and the only entry point for mutations that touch several parts), `ProfileSettings`, `LifetimeStats`, `TutorialProgress` |
| `Save/` | `ProfileSave` and `RunSave` DTOs (plain classes, public fields, arrays only, so Unity's JSON utility can write them), `ProfileSaves` and `RunSaves` (capture and restore), `ProfileMigrations` |

Rules of the house:
- Models change only through named methods that return a result (`UnlockOutcome`, `PurchaseResult`, `RunCompletion`);
  no public setters. The DTOs in `Save/` are the one exception: they are pure data for the serializer and nothing reads
  them but `ProfileSaves` and `RunSaves`.
- Time comes in as a `DateTime` argument (the caller reads `IClock` from Core); nothing here calls `DateTime.Now`.
- A saved run is its setup plus the encoded action log; restoring replays it through the engine, so a save can never
  disagree with the rules.

Tests: `CatsDice.Tests.EditMode/Meta`, including a JSON round trip of both DTOs through `JsonUtility`.

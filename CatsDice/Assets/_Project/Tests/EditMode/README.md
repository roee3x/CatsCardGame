# CatsDice.Tests.EditMode

EditMode (Editor-only) NUnit tests for the pure assemblies: `CatsDice.Core`, `CatsDice.Meta`, `CatsDice.Services`,
`CatsDice.Tools` and the plain-C# half of `CatsDice.Presentation`. No scene, no Play Mode; the screens are tested in
`CatsDice.Tests.PlayMode`.

## Layout
- `Support/`: `ScriptedRandomSource` (the test decides every die) and `EngineTestKit` (standard-rules engines, `Accept`/`Reject`/`Single<T>` assertions, the "rich quest 2" opener that gives 31 Treats to work with); `MetaTestKit` and `ServicesTestKit` for the profile and the scratch save folders; `RecordingRunView`, `InstantDelay`, `FixedClock` and `PresenterHarness` (a `RunPresenter` over the real engine, repositories and scripted ads under a scratch folder) for the presentation tests.
- `Presentation/`: `RunPresenter` against the real engine and the recording view (taps, pad choice, Borrow a Life with a rewarded ad, booking, abandon, the cause on the summary, the Baron's barks), `PresentationQueue`, `RunViewModel` (incl. the ledger), `BorrowLifePolicy`, `BarkSelector` (both speakers, "no placeholders in barks"), and `UiKeysTests` (every `UiKeys` constant exists in the `ui` table).
- `Rules/`, `Random/`, `Engine/`, `Plans/`, `Replay/`, `Simulation/`: one folder per Core namespace. Test names follow `Method_Scenario_Expected`. `Engine/QuestLedgerTests` pins what a quest is worth as pledged (tribute, collect, kept or short, Curiosity and Zoomies, Sir Chonk's extra tribute); `Engine/PadChoiceTests` pins which pad is cheapest to give up.
- `Simulation/GoldenSeedTests.cs` freezes whole runs on fixed seeds. If it fails, saved runs and the shared daily quest changed behaviour; update it only with a vault decision.
- `Simulation/BalanceSimulatorTests.cs` checks the engine's odds against the Monte Carlo baseline in the vault. `Simulation/StandardStrategiesTests.cs` plays every scripted strategy for 300 runs: whole runs, deterministic, the steady player never buys an Art and loses about half the quests. The full report (10,000 runs per strategy) is `CatsDice > Balance > Log Report` in the Editor; its numbers live in the vault note "Balance - Simulator Results".

## Running
`unity command test run --mode editor --filter-type assembly --filter CatsDice.Tests.EditMode` against the open Editor,
or `tools/gate.sh` / `unity test --mode EditMode` headless. Unity ships NUnit 3.5: `Has.Count`/`Has.Exactly` are not
available, use `.Count()` with `Is.EqualTo`.

# CatsDice.Tests.EditMode

EditMode (Editor-only) NUnit tests for the pure assemblies: `CatsDice.Core`, `CatsDice.Meta`, `CatsDice.Services`,
`CatsDice.Tools` and the plain-C# half of `CatsDice.Presentation`. No scene, no Play Mode; the screens are tested in
`CatsDice.Tests.PlayMode`.

## Layout
- `Support/`: `ScriptedRandomSource` (the test decides every die) and `EngineTestKit` (standard-rules engines, `Accept`/`Reject`/`Single<T>` assertions, the "rich quest 2" opener that gives 32 Treats to work with: a loan of 3 plus 29 carried), `RulesDump` (a rule set as text, rooms included, for parity messages); `MetaTestKit` and `ServicesTestKit` for the profile and the scratch save folders; `RecordingRunView`, `InstantDelay`, `FixedClock` and `PresenterHarness` (a `RunPresenter` over the real engine, repositories and scripted ads under a scratch folder) for the presentation tests.
- `Presentation/`: `RunPresenter` against the real engine and the recording view (taps, pad choice, Borrow a Life with a rewarded ad, booking, abandon, the cause on the summary, the Baron's barks), `PresentationQueue`, `RunViewModel` (incl. the ledger), `BorrowLifePolicy`, `BarkSelector` (both speakers, "no placeholders in barks"), the boss flow (boss banner, conquest, the next room), and `UiKeysTests` (every `UiKeys` constant exists in the `ui` table).
- `Rules/`, `Random/`, `Engine/`, `Plans/`, `Replay/`, `Simulation/`: one folder per Core namespace. Test names follow `Method_Scenario_Expected`. `Engine/QuestLedgerTests` pins what a quest is worth as pledged (tribute, collect, kept or short, Curiosity and Zoomies, Sir Chonk's extra tribute); `Engine/PadChoiceTests` pins which pad is cheapest to give up. `Rules/RoomsTests` pins the House on paper (the room table and the Garden repeating, rooms validation, each room's twist on top of the cat, the Baron's terms per room and boss quest); `Engine/HouseTests` plays it (entering rooms, doubles in the Living Room and outside it, the boss quest's doubled terms, conquering a room, the boss taking the pad, the Hallway's 4, the Garden's rounds, the summary).
- `Simulation/GoldenSeedTests.cs` freezes whole runs on fixed seeds. If it fails, saved runs and the shared daily quest changed behaviour; update it only with a vault decision.
- `Simulation/BalanceSimulatorTests.cs` pins the `steady` player's numbers under rules version 2 (mean, median, P90, reach 15) within a band of the vault report. `Simulation/StandardStrategiesTests.cs` plays every scripted strategy for 300 runs: whole runs, deterministic, the steady player never buys an Art and loses about half the quests, the surplus player buys Arts from carried Treats and never loses a life on a won quest. The full report (10,000 runs per strategy) is `CatsDice > Balance > Log Report` in the Editor; its numbers live in the vault note "Balance - Simulator Results".

## Running
`unity command test run --mode editor --filter-type assembly --filter CatsDice.Tests.EditMode` against the open Editor,
or `tools/gate.sh` / `unity test --mode EditMode` headless. Unity ships NUnit 3.5: `Has.Count`/`Has.Exactly` are not
available, use `.Count()` with `Is.EqualTo`.

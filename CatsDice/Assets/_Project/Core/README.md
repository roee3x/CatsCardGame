# CatsDice.Core

The rules engine. Pure C#, no Unity dependency (`noEngineReferences`), nullable enabled, warnings are errors.

## Responsibility
- Definitions of the rules (Deeds, Arts, ranks, cats and traits, quick plans) and the reference ruleset `StandardRules`.
- `RunEngine`: a deterministic state machine. It accepts `IRunAction`s, mutates `RunState`, appends to the action log and returns `IRunEvent`s. Randomness comes only from the seeded `IRandomSource`.
- Replay (`RunReplayer`, `RunActionCodec`), quick-plan compilation (`PlanCompiler`), trait application (`EffectiveRules`), and the headless `BalanceSimulator`.

## Depends on
Nothing but the base class library. `IsExternalInit.cs` is the compile-time polyfill records and `init` need on .NET Standard 2.1; keep it, Core sees no engine assembly that could supply it.

## Compiler switches
`csc.rsp`: `-nullable:enable`, `-warnaserror+`, `-doc:Temp/CatsDice.Core.xml`. The last one makes the compiler check every XML comment, so a missing or wrong doc comment on a public member is a build error.

## Depended on by
`CatsDice.Meta`, `CatsDice.Data`, `CatsDice.Services`, `CatsDice.Presentation`, `CatsDice.Tools`, the test assemblies.

## How to test
EditMode tests in `Assets/_Project/Tests/EditMode` (`CatsDice.Tests.EditMode`): rules, engine flow, every Art, lives, plans, replay, golden seeds and the Monte Carlo baseline. Run `tools/gate.sh`, or `unity command test run --mode editor --filter-type assembly --filter CatsDice.Tests.EditMode` against the open Editor.

## Layout
`Rules` (definitions and the standard content), `Random`, `State`, `Actions`, `Events`, `Engine` (+ `Engine/Handlers`, one per action), `Traits`, `Plans`, `Replay`, `Simulation`. Folder equals namespace.

# CatsDice coding standards

These rules are mandatory for every line of C# in this repository. A pull request that breaks one is not merged. Where a rule can be checked by a tool, the tool is configured to fail the build (see "Enforcement" at the end). Where it cannot, the reviewer checks it against the checklist in `.github/PULL_REQUEST_TEMPLATE.md`.

## 1. Architecture rules

1. **Assembly graph is law.** `Core` and `Meta` are pure C# with `noEngineReferences`. `Data`, `Services`, `Presentation` depend downward only. Nothing depends on `Presentation`. Assembly definition references are the only allowed cross-assembly dependency; if a reference is missing, the design is wrong, not the asmdef.
2. **Rules are data.** Numbers, names, costs, multipliers and tables live in ScriptableObjects mapped to plain definitions. A new Deed, Art, cat trait or hazard is added by data and a strategy object, never by editing a `switch`.
3. **Core decides, Presentation shows.** The engine mutates state only through `IRunAction` and reports only through `IRunEvent`. MonoBehaviours never contain rules logic. If a view needs to know something, the engine emits an event for it.
4. **Determinism.** No `System.Random`, `UnityEngine.Random`, `DateTime.Now` or `Guid.NewGuid()` inside `Core` or `Meta`. Randomness comes from the injected `IRandomSource`; time comes from the injected `IClock`.
5. **Offline first.** Every service interface has a working local implementation. A feature that cannot be played with the fakes is not finished.

## 2. SOLID, applied

- **Single responsibility.** One reason to change per type. Soft limits: a type is at most 300 lines, a method at most 30 lines and 4 parameters. Over the limit, split or introduce a parameter object. Partial classes are not a way around this.
- **Open for extension.** Behaviour varies through strategy objects and data, not through `switch` or `if` chains on an enum or a type. A `switch` over an enum is allowed only for mapping to presentation (icons, strings) and must have a `default` that throws.
- **Liskov.** No `is`, `as` or `GetType()` checks on subtypes to change behaviour. An implementation honours the whole interface; `NotImplementedException` is banned outside stubs that are deleted before merge.
- **Interface segregation.** Role interfaces, small and named for what the consumer needs (`ISaveStore`, `ICloudSave`, `IClock`), never one fat `IGameServices`.
- **Dependency inversion.** Depend on interfaces declared in the lowest assembly that needs them. `Core` declares `IRandomSource`, `IClock`, `IRunLogger`; `Services` declares the live-service interfaces; `Presentation` consumes them.

## 3. Dependency injection

- **Container:** VContainer. One `LifetimeScope` per scene: `RootLifetimeScope` (Boot: services, data, profile), `RunLifetimeScope` (engine, presenters), `MetaLifetimeScope` (Court, Codex, Store, Daily). Child scopes resolve from the root.
- **Constructor injection** is the only injection for plain C# types. MonoBehaviours that the container builds use `[Inject]` on a single `Construct(...)` method; nothing else is injected into MonoBehaviours.
- **Register interfaces, not concretes.** `builder.Register<IAdsService, LevelPlayAdsService>(Lifetime.Singleton)`. The choice of fake or live implementation is a `ServicesProfile` asset selected per build configuration, never an `#if` in game code.
- **Banned:** singletons, static service locators, `FindObjectOfType`, `FindAnyObjectByType`, `GameObject.Find`, `GetComponent` used to obtain a service, static events, `DontDestroyOnLoad` managers. Static classes are allowed only for pure, stateless helpers (math, formatting).
- **Data injection.** Definitions are injected as read-only collections or a catalog interface (`IDeedCatalog`), never fetched through `Resources.Load` or a static registry.

## 4. No duplication

- **Rule of three.** The third copy of any logic, constant or mapping is extracted before merge. Two copies are a review warning; five or more duplicated lines are a review blocker.
- Shared code lives in the lowest assembly that needs it, not in a `Utils` grab bag. A helper used by one assembly stays in that assembly.
- Colors, spacings, durations and font sizes are USS variables or a `Theme` asset. Game numbers are data. Strings are localization keys. No literal appears twice.

## 5. No coupling

- Communication across assemblies goes through interfaces, actions and events only. `Presentation` → `Core` through `IRunAction`; `Core` → `Presentation` through `IRunEvent`.
- Features inside `Presentation` do not reference each other's types. They talk through the `AppFlow` screen state machine and shared view models.
- MonoBehaviours are thin adapters: they bind input to intents and events to visuals. A MonoBehaviour that has an `if` about game rules is a defect.
- Scenes reference prefabs; they never reference objects in other scenes. No `UnityEvent` wiring to code across prefabs; wiring is done in the `LifetimeScope`.
- `internal` is the default visibility for anything another assembly does not need. Tests get access through `[assembly: InternalsVisibleTo("CatsDice.Tests.EditMode")]`.

## 6. Naming

| Element | Convention | Example |
|---|---|---|
| Namespace | `CatsDice.<Assembly>.<Folder>` | `CatsDice.Core.Engine` |
| Type, method, property, event, const | PascalCase | `RunEngine`, `Apply`, `TreatsReceived` |
| Interface | `I` + PascalCase | `IRandomSource` |
| Private instance field | `_camelCase` | `_pledges` |
| Private static field | `s_camelCase` | `s_defaultRules` |
| Serialized private field | `[SerializeField] private T _name;` | `_diceView` |
| Local variable, parameter | camelCase | `questNumber` |
| Generic parameter | `T` + PascalCase | `TEvent` |
| Boolean | reads as a predicate | `IsReady`, `HasMark`, `CanPledge` |
| Async method | `Async` suffix, takes a `CancellationToken` | `LoadProfileAsync(ct)` |
| Event | past tense, no `On` prefix | `LifeLost` |
| Event handler method | `Handle` + event | `HandleLifeLost` |
| Enum | singular; `[Flags]` plural | `QuestPhase`, `ArtFlags` |
| Unit test | `Method_Scenario_ExpectedResult` | `Apply_RollWithNoTreats_Rejected` |
| Asset file | PascalCase, type suffix | `PawSwat.art.asset`, `RunScreen.uxml` |

One type per file, file name equals type name, folder equals namespace. No abbreviations except `Id`, `Ui`, `Ugs`, `Iap`. No Hungarian notation. No public fields outside pure data structs.

## 7. Regions

Regions are mandatory inside every type longer than one screen, in this exact order, each present only if non-empty, never nested, never used to hide code:

```
#region Constants
#region Serialized Fields        (MonoBehaviours and ScriptableObjects)
#region Fields
#region Properties
#region Events
#region Constructors             (or: #region Unity Lifecycle for MonoBehaviours)
#region Public Methods
#region Internal Methods
#region Private Methods
#region Nested Types
```

A type that needs a region not in this list is doing too much.

## 8. Documentation

- **XML documentation** (`/// <summary>`) on every type and every non-private member, and on private members whose name does not fully explain them. Summaries state what the member does and why it exists, in one or two sentences. `<param>`, `<returns>` and `<exception>` are filled in; `<remarks>` records invariants and ordering guarantees.
- **Comments explain intent and decisions,** never restate the code. A comment that says what the next line does is deleted; a comment that says why a value is 2 and where the decision is recorded is kept.
- **Every assembly has a `README.md`** at its root: responsibility, what it depends on, what depends on it, and how to test it.
- **Decisions live in the vault** (Obsidian, `Cats Dice Game`), with the decision log entry referenced from the code comment when a rule looks arbitrary: `// Tribute is 2x by rule; see vault Decisions Log 2026-11-09.`
- **Public API documentation** is generated from the XML docs in CI (DocFX) once `Core` stabilises; missing documentation on a public member is a build warning promoted to error in `Core` and `Meta`.

## 9. Error handling and logging

- Validate at boundaries (actions entering the engine, data entering from assets, responses from services). Inside the engine, invalid state is a programmer error and throws.
- Expected failures return a result type (`ActionResult.Rejected(reason)`), never an exception and never a silent `return`.
- Exceptions are never swallowed. `catch` either handles and logs, or wraps and rethrows with context.
- Logging goes through `IRunLogger` and `ILogger<T>` abstractions with categories; `Debug.Log` is allowed only inside the logger implementation. Core and Meta cannot see `Debug` at all.

## 10. Unity specifics

- `Awaitable` for asynchronous work, always with a `CancellationToken`. No coroutines in new code.
- No `Update()` polling for something an event can deliver. No `string` tags or layer names; constants are generated into `CatsDice.Presentation.Generated`.
- No allocation in per-frame paths: no LINQ, boxing, closures or string concatenation inside `Update` or event presenters that run every frame. `readonly struct` for small value types; `sealed` on every class not designed for inheritance.
- Serialized fields are private with `[SerializeField]`; exposed through read-only properties when another type needs them.
- Prefabs over scene objects; one scene per area (Boot, Run, Meta); nested prefabs for variants.
- Assets have `Addressables` or direct references. `Resources/` is banned.

## 11. Tests

- Every public member of `Core` and `Meta` has tests. Target coverage: `Core` 95%, `Meta` 90%.
- Pattern: Arrange, Act, Assert, separated by blank lines. One behaviour per test. No shared mutable state between tests; fixed seeds for anything random.
- Golden tests record the full event sequence for a seed and fail on any change, so a rules change is always a visible, deliberate diff.
- A bug fix lands with the test that would have caught it.

## 12. Git and review

- Conventional commits with the assembly as scope: `feat(core): resolve the opening roll`. One concern per PR. PR body: what changed, why, how it was verified.
- Reviewer checklist (in the PR template): assembly graph respected, no new `switch` on game logic, no duplication, regions in order, XML docs present, naming table honoured, tests added, no banned API used.

## Enforcement

| Rule | Enforced by |
|---|---|
| Assembly dependencies | asmdef references; compile fails otherwise |
| Naming | `.editorconfig` naming rules at error severity (IDE1006), checked in the IDE and by the analyzers in CI |
| Banned APIs | `BannedSymbols.txt` with the `Microsoft.CodeAnalysis.BannedApiAnalyzers`; `Microsoft.Unity.Analyzers` for Unity misuse |
| Warnings | `csc.rsp` with `-warnaserror+` in `Core` and `Meta`; `-nullable:enable` everywhere |
| XML docs | `-doc` enabled; CS1591 (missing documentation) is an error in `Core` and `Meta`, a warning elsewhere |
| Regions, duplication, coupling | reviewer checklist; the review skill runs on every PR |
| Tests and coverage | `unity test` in CI with coverage report; thresholds fail the job |

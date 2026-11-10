# CatsDice.Services

The interfaces the game plays against and the local implementations it ships with, so the whole game runs offline, in
the Editor and in tests. References `CatsDice.Core` and `CatsDice.Meta`; may use the engine (`Awaitable`, `JsonUtility`,
paths) but holds no scene objects. Same compiler switches as Core and Meta (nullable, warnings as errors, XML docs).
Scope and decisions in the vault note "Services - MVP Scope".

| Folder | Holds |
|---|---|
| `Abstractions/` | The interfaces and their result types: `ISaveSlot<T>`, `IProfileRepository`, `IRunRepository`, `IAdsService`, `IPurchaseService`, `ILeaderboardService`, `IAuthService`, `IRemoteConfigService`, `IAnalyticsService`, `IShareService` |
| `Save/` | `JsonSlotStore<T>` (two checksummed files per slot, temp-and-rename writes), `ProfileRepository`, `RunRepository` |
| `Local/` | The fakes: `ScriptedAdsService`, `LocalPurchaseService`, `LocalLeaderboardService` (bot field per day), `LocalAuthService`, `LocalRemoteConfigService`, `RecordingAnalyticsService`, `RecordingShareService` |
| `Time/` | `SystemClock`, the one place that reads the device clock |
| `Async/` | `Awaitables`: already-completed awaitables for answers that are known at once |

Rules of the house:
- Policy stays in the caller. Whether an ad is offered, whether a purchase grants, who gets a free Lucky Charm: that
  reads the profile and lives in presenters or small policy classes, so a fake and a live service are interchangeable.
- Local saves are synchronous; the network services are `Awaitable` with a `CancellationToken`. The fakes answer at once
  through `Awaitables`, so tests await them without a player loop.
- A save from a newer build is never overwritten (`ProfileLoadSource.BlockedByNewerSave`). A run that will not replay
  is discarded with its reason. Damaged files are kept once as `<slot>.corrupt.json` (current) or `<slot>.last.corrupt.json` (backup);
  a damaged current file never becomes the backup, and the first write seeds the backup so every slot has two copies.
- Live implementations (`Services.Ugs`, `Services.Ads`, `Services.Iap`) are Phase 4 assemblies behind the same interfaces.

Tests: `CatsDice.Tests.EditMode/Services`, with a scratch directory per test for the slot store.

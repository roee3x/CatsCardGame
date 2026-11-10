# CatsDice.Tools

Editor-only tooling. Nothing here ships in a build.

| Menu | Does |
|---|---|
| `CatsDice > Content > Generate Standard Content` | `ContentBootstrap.Run()`: creates or updates the Localization settings, the `en` locale, the pseudo-locale, the five string table collections (`ui`, `game`, `barks`, `store`, `codex`) with the English text from `StandardText`, and every content asset under `Assets/_Project/Content` from `StandardRules`, `StandardCats` and `StandardPlans`. Idempotent: existing text is kept, only missing or empty entries are filled. |
| `CatsDice > Content > Validate` | `ContentValidator`: the rules build, ids are unique, every `LocalizedString` on every asset resolves to a key with English text, keys follow `area.screen.element`, and every key has a value in every locale. |
| `CatsDice > Localization > Export CSV` | One `<table>.csv` per collection in `<repo>/localization/`, columns `Key, Id, Shared Comments, en, ...`. Open in Excel, add a column named with the new locale code (`fr`, `pt-BR`), fill it, save as CSV. |
| `CatsDice > Localization > Import CSV` | Reads the same files back. A new locale column creates the locale and its tables; no code changes. |

Every menu entry is a thin wrapper over a static method, so the same work runs from the Pipeline:
`unity command script eval 'return CatsDice.Tools.Content.ContentBootstrap.Run();'`.

Compiler switches (`csc.rsp`): nullable on, warnings as errors, XML documentation required. No records or `init` setters here:
Unity's profile lacks `IsExternalInit` and the Core polyfill is internal.

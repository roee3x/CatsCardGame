# CatsDice.Tools

Editor-only tooling. Nothing here ships in a build.

| Menu | Does |
|---|---|
| `CatsDice > Content > Generate Standard Content` | `ContentBootstrap.Run()`: creates or updates the Localization settings, the `en` locale, the pseudo-locale, the five string table collections (`ui`, `game`, `barks`, `store`, `codex`) with the English text from `StandardText`, and every content asset under `Assets/_Project/Content` from `StandardRules`, `StandardCats` and `StandardPlans`. Idempotent: existing text is kept, only missing or empty entries are filled. |
| `CatsDice > Content > Validate` | `ContentValidator`: every list slot is filled, the rules build, every cat and every plan compiles against them, ids are unique, every `LocalizedString` on every asset resolves to an entry with English text, keys follow `table.screen.element`, every registered locale has every table with text for every key, the Smart String flag matches the text, and the pseudo-locale exists. Problems are reported in one list, never thrown. |
| `CatsDice > Localization > Export CSV` | One `<table>.csv` per collection in `<repo>/localization/`, columns `Key, Id, Shared Comments, en, ...`. Open in Excel, add a column named with the new locale code (`fr`, `pt-BR`), fill it, save as CSV. |
| `CatsDice > Localization > Import CSV` | Reads the same files back. Fixed column names match ignoring case; any other column must be a locale code the runtime knows as a culture, or the file is refused. A file equal to a fresh export is skipped, so an unchanged import writes nothing. A new locale column creates the locale and its tables; no code changes. |
| `CatsDice > Art > Generate Pixel Art` | `ArtBootstrap.Run()`: paints every sprite in `Art/Sprites` (dice, frames, tiles, icons, props, the two cats) from its definition to `Assets/_Project/Content/Art/Sprites/<name>.png` and sets pixel-art import settings (point filter, no compression, no mipmaps, no platform override, 9-slice border) on every PNG in the folder. A defined sprite is always rewritten from its definition (a test keeps the committed PNGs equal to the code); a PNG without a definition is final art and keeps its pixels and border. Style guide: `docs/ART_GUIDE.md`. |

Every menu entry is a thin wrapper over a static method, so the same work runs from the Pipeline:
`unity command script eval 'return CatsDice.Tools.Content.ContentBootstrap.Run();'`.

Compiler switches (`csc.rsp`): nullable on, warnings as errors, XML documentation required. No records or `init` setters here:
Unity's profile lacks `IsExternalInit` and the Core polyfill is internal.

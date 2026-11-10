# CatsDice.Data

ScriptableObjects that carry the game's content and map it onto the plain definitions in `CatsDice.Core`. Numbers
live here; logic never does.

- One asset type per content kind: `DeedAsset`, `ArtAsset`, `RankAsset`, `HazardAsset`, `CatAsset`, `QuickPlanAsset`.
  Each derives from `ContentAsset` (rules id, localized name and description) and has a `ToDefinition()`.
- `RulesAsset` gathers the Deeds, Arts, ranks and hazards plus the dice knobs and builds the validated `RulesDefinition`.
  Its `Version` is written into every save.
- `ContentCatalog` is the single asset the game loads, exposed as `IContentCatalog` with id-to-asset lookups.
- Every piece of text is a `LocalizedString` into the string tables under `Assets/_Project/Content/Localization`,
  referenced by table name and entry id (never by key text, so a key rename in the CSV keeps every reference attached).
  No literal text in any asset.
- `Localization/` holds what runtime and Editor code both need to know about the tables: `TextTables` (the table names
  and the rule that a key's first segment is its table), `ContentKeys` (the keys that name content by kind and id) and
  `SmartText` (when a value is a Smart String). The English text itself lives in `CatsDice.Tools`, Editor only.

The standard content is generated, not hand-authored: `CatsDice > Content > Generate Standard Content` (in
`CatsDice.Tools`) writes the assets from `StandardRules`, `StandardCats` and `StandardPlans`, and the EditMode tests
check that the assets and the code agree. Hand edits to the generated assets are allowed for balancing, but the parity
test then needs the matching change in Core or a vault decision that the data diverges on purpose.

Compiler switches (`csc.rsp`): nullable on, warnings as errors, XML documentation required.

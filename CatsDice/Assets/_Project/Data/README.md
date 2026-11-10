# CatsDice.Data

ScriptableObjects that carry the game's content and map it onto the plain definitions in `CatsDice.Core`. Numbers
live here; logic never does.

- One asset type per content kind: `DeedAsset`, `ArtAsset`, `RankAsset`, `HazardAsset`, `CatAsset`, `QuickPlanAsset`.
  Each derives from `ContentAsset` (rules id, localized name and description) and has a `ToDefinition()`.
- `RulesAsset` gathers the Deeds, Arts, ranks and hazards plus the dice knobs and builds the validated `RulesDefinition`.
  Its `Version` is written into every save.
- `ContentCatalog` is the single asset the game loads, exposed as `IContentCatalog` with id-to-asset lookups.
- Every piece of text is a `LocalizedString` into the string tables under `Assets/_Project/Content/Localization`.
  No literal text in any asset.

The standard content is generated, not hand-authored: `CatsDice > Content > Generate Standard Content` (in
`CatsDice.Tools`) writes the assets from `StandardRules`, `StandardCats` and `StandardPlans`, and the EditMode tests
check that the assets and the code agree. Hand edits to the generated assets are allowed for balancing, but the parity
test then needs the matching change in Core or a vault decision that the data diverges on purpose.

Compiler switches (`csc.rsp`): nullable on, warnings as errors, XML documentation required.

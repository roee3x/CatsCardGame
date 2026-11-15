# CatsDice art guide

How the game is drawn, so that final art can replace the placeholders without touching code, scenes or prefabs.

## Direction

Colorful pixel art, warm and family friendly. One living room seen from a fixed angle in portrait: wallpaper above a wooden baseboard, a red carpet below as the play mat, the Baron asleep on his purple armchair at the right of the table, Sir Pounce (orange tabby, red bandana, self-awarded knighthood) at the left, his cardboard castle behind him. The UI sits on cream panels with wooden frames. The same room shows in every House room (owner's decision by coin, 2026-11-15).

## Resolution and scale

- The UI panel is 360 logical pixels wide (`PanelSettings`, reference 360x640, scaled by width). On the common Android panels (720, 1080 and 1440 wide) every logical pixel is 2x2, 3x3 or 4x4 device pixels, so sprites and the font stay whole pixels. Other widths (1200-wide tablets, 1170-wide iPhones) get a fractional scale and soften; a startup snap to an integer scale is a follow-up. Never set a fractional size or position in USS.
- Sprites are drawn at 1x and shown at their pixel size, except the title hero (Sir Pounce at 2x, 96 px).
- Textures import with point filtering, no compression, no mipmaps, `Clamp` wrap and no Android or iPhone override; the generator sets this on every PNG under `Assets/_Project/Content/Art/Sprites`, final art included, and sets it again whenever it runs.

## Palette

One palette for every sprite, defined once in `CatsDice/Assets/_Project/Tools/Art/Palette.cs` (about thirty colors, each a letter). Final art may use more colors, but keep the outline color (`#3A2A2A`) and the carpet, wall and wood tones so the UI frames and the room still match.

## Sprite catalog

All files live in `Assets/_Project/Content/Art/Sprites/<name>.png` and the theme (`Assets/_Project/Presentation/UI/Theme.uss`) references them by that path. Replace a file with one of the same name and size and nothing else moves.

| Name | Size | Use | 9-slice border |
|---|---|---|---|
| `die_blank`, `die_1` to `die_6` | 32x32 | the two dice, one face each; the blank before the first roll | none |
| `pad`, `pad_lost` | 12x12 | the five lives on the HUD | none |
| `notch_empty`, `notch_filled`, `notch_full` | 12x12 | the Whisker Sense meter; `full` is every notch once the meter is ready | none |
| `treat` | 12x12 | the Treat fish next to the HUD count | none |
| `panel` | 24x24 | HUD, ledger, tray, overlays, the House strip | 8 |
| `card` | 24x24 | Deed and Art cards, House room chips (tinted per state) | 8 |
| `button_primary` | 24x24 | primary buttons, banners, the toast | 8 |
| `button_secondary` | 24x24 | secondary buttons, Quick Plans | 8 |
| `bubble` | 24x24 | speech bubbles; the Baron's is tinted slate | 8 |
| `wallpaper`, `floor` | 16x16 | repeating tiles for the wall and the carpet | none |
| `baseboard` | 16x8 | repeating strip between wall and floor | none |
| `window` | 48x56 | the window above the table | none |
| `armchair` | 64x56 | the Baron's armchair | none |
| `castle` | 40x32 | Sir Pounce's cardboard castle | none |
| `pounce_idle`, `pounce_happy`, `pounce_grumpy`, `pounce_proud` | 48x48 | Sir Pounce; the pose follows the bark mood (good rolls and wins: happy; bad rolls and losses: grumpy; rank-up and run end: proud) | none |
| `baron_asleep`, `baron_awake` | 56x32 | the Baron on the cushion; awake while he speaks | none |
| `room_<room id>` | 16x16 | one per room on the House strip | none |
| `hazard_<hazard id>` | 24x24 | one per hazard, beside the boss banner | none |

Tinting: the theme tints `card` and the dice through `-unity-background-image-tint-color` (owned, refundable, hit, miss, pickable, nudgeable), so those sprites should stay light and neutral where the tint lands.

## How the placeholders are made

Every sprite is data in `CatsDice/Assets/_Project/Tools/Art/Sprites/`: rows of palette letters, or shapes drawn on a `PixelCanvas` (rectangles, ellipses, triangles, strokes) so a pose is a parameter instead of a second drawing. `CatsDice > Art > Generate Pixel Art` (`ArtBootstrap.Run()`, or from the Pipeline `unity command script eval --timeout 300 "return CatsDice.Tools.Art.ArtBootstrap.Run();"`) paints them to PNG and sets the import settings. A defined sprite is always written from its definition, and the EditMode test `StandardSpritesTests.CommittedPngs_MatchTheirDefinitions` fails when a committed PNG and its definition differ, so after changing a definition: run the menu, commit the PNG. Final art replaces a placeholder by keeping the new PNG under the sprite's name and deleting the sprite's definition from its `*Sprites` class: the generator and the test then leave the file alone (its import settings are still enforced), and `Theme_ReferencesOnlySpritesThatExist` checks the file on disk.

Adding a sprite: define it in one of the `*Sprites` classes (the `PixelSprite` constructor refuses ragged rows, unknown letters and borders that leave nothing to stretch), reference it from `Theme.uss`, run the generator. The EditMode test `StandardSpritesTests.Theme_ReferencesOnlySpritesThatExist` fails on a reference no sprite provides.

## Font

Silkscreen Regular by Jason Kottke, SIL Open Font License 1.1, from Google Fonts; the license is `Assets/_Project/Content/Art/Fonts/Silkscreen-OFL.txt`. Designed at 8 px: the theme uses 8 px for text, 16 px for headings and 24 px for the game title, nothing in between. A replacement font goes in the same folder and is referenced in two places in `Theme.uss` (`.screen` and `.screen .unity-text-element`); keep its license next to it.

## Hand-off checklist for final art

1. Same file name, same pixel size, PNG with alpha; the sprite's definition removed from its `*Sprites` class so the generator stops owning the name.
2. Point filtering, no compression, no mipmaps, no platform override (the generator enforces these on every PNG in the folder; run it once after dropping files in).
3. 9-slice frames keep an 8 pixel border that never stretches; the middle 8x8 stretches.
4. Run the EditMode tests: the theme reference check and the size checks in `StandardSpritesTests` pass when the catalog still matches.
5. PNG and TTF files go through Git LFS (the repo's attributes); keep source files (ASE, PSD) out of the repo.

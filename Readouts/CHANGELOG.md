# Changelog

## 1.5.12 — 2026-12-02

- Fixed: Clicks on inspect tabs and other panels shown over the readout no longer go to the readout.

## 1.5.11 — 2026-11-29

- Added: Items held in Storage Network storage units are now counted.

## 1.5.10 — 2026-11-16

- Fixed: The threshold Clear button is no longer cut off when the editor window is at its narrowest.

## 1.5.9 — 2026-11-15

- Fixed: Books on bookcases and apparel on outfit stands are now counted instead of showing 0.

## 1.5.8 — 2026-11-12

- Fixed: Removed the rendering workaround for Camera+ which caused problems with SimpleCameraSetting; use Camera+ 3.4.9.0 or later.

## 1.5.7 — 2026-11-11

- Fixed: Camera+ no longer corrupts hostile outlines when Readouts is enabled on RimWorld 1.7.

## 1.5.6 — 2026-11-11

- Fixed: Empty tiers no longer block expansion to stocked items in later tiers.

## 1.5.5 — 2026-11-03

- Added: Help pages for mods to show compatibility verdicts and other relevant information.

## 1.5.4 — 2026-10-31

- Fixed: Importing a setup could fail when another mod bundled an older Multiplayer API.

## 1.5.3 — 2026-10-30

- Fixed: Materials already used in unfinished items are no longer deducted twice from available resources.
- Fixed: "Make any stone blocks" target bills now reserve the correct number of chunks when restricted to one stone type.
- Fixed: Strata's combined resource counts remain correct when the same resource is stored on multiple floors.
- Fixed: Deselecting a pool category now removes its resources even if they were selected through a parent or subcategory.
- Fixed: Searching for a default pool's translated name now highlights the matching pool.
- Fixed: Editing personal defaults with DLC disabled no longer unexpectedly merges existing tiers or loses resources when the DLC returns.
- Fixed: Reusing pool or group names hidden by disabled DLC no longer overwrites their saved contents or applies their warning thresholds to unrelated resources.

## 1.5.2 — 2026-10-30

- Changed: Clarified some help texts and tooltips.

## 1.5.1 — 2026-10-28

- Changed: Changed font size option from override to picker, so users can set it explicitly.

## 1.5.0 — 2026-10-28

- Added: Tiny/Small counter font-size picker, defaulting to Tiny and independent of RimWorld's tiny-text setting.
- Added: Ability to save the current setup as the default for new colonies.
- Changed: Fine-grained import/export controls and better coverage (file format now includes options and player settings as well).
- Changed: Access all options from the gear or RimWorld's Mod Options, including panel position, size and counter font.

## 1.4.2 — 2026-10-26

- Added: Built-in translations. Available languages: English, French, German, Italian, Japanese, Korean, Brazilian Portuguese, Spanish (European and Latin American), Simplified Chinese, Traditional Chinese, Turkish, Ukrainian, and Vietnamese.
- Added: Welcome warnings for conflicting resource readout mods.

## 1.4.1 — 2026-10-19

- Fixed: Font rendering in 1.7 could misalign counters at some UI interface scales. Counters are now pixel-aligned for a more crisp readout.

## 1.4.0 — 2026-10-13

- Changed: Removed obsolete render health checks and other internal bookkeeping.

## 1.3.9 — 2026-10-12

- Changed: RimWorld 1.7 support.

## 1.3.8 — 2026-10-04

- Changed: Extracted common logic to shared library for easier maintenance.
- Fixed: Welcome dialogs now wait for any opening dialog to be closed before showing.
- Fixed: Unreachable Quality Jobs targets no longer make counts overflow (capped at 1000 runs).

## 1.3.7 — 2026-10-03

- Changed: Suppress welcome dialog when dev mode is enabled.

## 1.3.6 — 2026-09-27

- Fixed: Group names are now trimmed and must be unique.
- Fixed: Export did not add .xml to the name, so the file would not appear in the Import list.
- Fixed: Typing (WASD) in the config dialog inputs would still move the camera.
- Fixed: Lots of tiny little fixes for various edge cases.

## 1.3.5 — 2026-09-20

- Fixed: Possible fix for readout vanishing after minimize/restore on Linux (GPU depth test).

## 1.3.4 — 2026-09-14

- Added: Periodic rendering health checks and automatic buffer recovery to address disappearing readouts.

## 1.3.3 — 2026-09-13

- Fixed: Hidden developer windows could block readout hover expansion, tooltips, and controls after developer mode was disabled.

## 1.3.2 — 2026-09-09

- Fixed: Render output could disappear after waking computer from sleep.

## 1.3.1 — 2026-09-06

- Fixed: A bug introduced in 1.2.6 could cause non-haulable modded items to not be counted correctly.

## 1.3.0 — 2026-09-04

- Added: Integrated Help and a welcome dialog.
- Added: Options tab with new display options (expand direction and a toggle for the toolbar button behavior).
- Added: Logic to fall back to non-buffered rendering or vanilla readout on failures. Debug option to force non-buffered rendering, at a performance cost.

## 1.2.7 — 2026-09-03

- Added: Search filter now also matches category labels (and implicitly all nested items).

## 1.2.6 — 2026-08-31

- Changed: Another round of performance improvements.

## 1.2.5 — 2026-08-27

- Changed: Performance improvements.

## 1.2.4 — 2026-08-26

- Changed: Metadata updates.

## 1.2.3 — 2026-08-24

- Added: Options to override the global counter settings, so you can e.g. include map items but turn it off for some items/pools selectively.
- Fixed: Minor UX fixes and a bit of UI polish.

## 1.2.2 — 2026-08-22

- Added: Hide the command bar button to toggle readout categorization (it has no effect with this mod installed).
- Fixed: Search input is no longer tab-navigable.

## 1.2.1 — 2026-08-21

- Added: Support for mods that combine item definitions (e.g. meat types).
- Fixed: Use the capitalized name for items in the resource/item browser.

## 1.2.0 — 2026-08-20

- Added: Support for adding non-resource storage items to groups or pools.
- Added: Ability to filter resources by source (All, Vanilla/DLC, mods).
- Changed: Redesigned settings so that the pool list/editor gets more space.
- Changed: Pools are now part of the resource tree so that assignment works just like for other items.
- Fixed: Improved import/export (better validation and collision detection).

## 1.1.1 — 2026-08-18

- Added: Help texts to better explain how the settings UI works.
- Changed: Tier-triangles now render vertically stacked so they take up less space.

## 1.1.0 — 2026-08-18

- Fixed: Removed debug logging.

## 1.0.9 — 2026-08-18

- Fixed: Reworked rendering to greatly improve performance.

## 1.0.8 — 2026-08-16

- Added: Options to deduct resources needed to fulfill queued work, including support for EPrime's Quality Jobs.
- Fixed: Resource tooltips now show material debt attributed to the bill or buildable responsible.
- Fixed: Performance improvements.

## 1.0.7 — 2026-08-08

- Fixed: Resource/pool tooltips were being clipped.
- Fixed: Resource counts are now properly right-aligned in pool tooltips.

## 1.0.6 — 2026-08-05

- Added: Ability to select resources to highlight them on the map. Shift-click to add/remove from current selection.
- Added: Option to allow hovering to expand (to show all tiers). 
- Added: Another option that collapses display to render no tiers unless hovered (and hover only expanded to configured tier, so expand becomes user configurable).
- Changed: Options affecting item counts (include forbidden, include map items) now also apply to the resource counters (not just search results).
- Fixed: Stable color assignment to groups so that an empty group (no visible items) doesn't cause the color band of other groups to shift.

## 1.0.5 — 2026-08-03

- Changed: Search results are now configurable in settings, and don't display unavailable items by default.
- Fixed: Search input no longer triggers game shortcuts while typing.
- Fixed: Swapped order of buttons so Import/Export matches WorkRoles order. Consistency matters, after all.

## 1.0.4 — 2026-08-03

- Added: MultiFloors support (readouts show combined resource counts across all floors). Other multi-floor mods (Strata, 'As above, so below I/II') do not need special support to work.

## 1.0.3 — 2026-08-02

- Fixed: Icon rendering was blurry. Aligned preview image with my other mods.

## 1.0.2 — 2026-08-01

- Fixed: Detect when tiny font is disabled and scale appropriately to fit larger text.

## 1.0.1 — 2026-07-31

- Fixed: Group references to DLC resources are now conditional on the DLC being available.

## 1.0.0 — 2026-07-31

- Fixed: Improved performance of tooltip rendering.
- Fixed: Search input now correctly gives up focus when it should.

## 0.2.1 — 2026-07-30

- Fixed: Fixed render bug.

## 0.2.0 — 2026-07-30

- Changed: Reworked the options dialog.
- Added: Import/export functionality.
- Fixed: Performance and rendering improvements.

## 0.1.0 — 2026-07-22

- Initial release.

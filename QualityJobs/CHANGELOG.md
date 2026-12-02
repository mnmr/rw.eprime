# Changelog

## 1.2.12 — 2026-11-29

- Fixed: Performance analyzers no longer blame Quality Jobs for the drawing of every window.

## 1.2.11 — 2026-11-23

- Fixed: Copying a build with quality settings could make the interface vanish when NANAME Floors was also present.

## 1.2.10 — 2026-11-16

- Fixed: Long option captions on a bill's quality panel wrap instead of being cut off.

## 1.2.9 — 2026-11-03

- Added: Help pages for mods to show compatibility verdicts and other relevant information.

## 1.2.8 — 2026-11-02

- Added: Endless Growth support: finisher skill up to 100; odds and finisher choice follow its curve.
- Fixed: Mechs in modded work modes (Smart Work Mode, WVC - Work Modes) are accepted as finishers.

## 1.2.7 — 2026-11-01

- Fixed: The toolbar button is now drawn through the game's standard button widget, so toolbar-restyling mods no longer hide it.

## 1.2.6 — 2026-11-01

- Fixed: Multiplayer desyncs when a player joined a game with unfinished items waiting for a finisher or with robot recharge stations.
- Fixed: Placing a copied construction in multiplayer could be skipped for players viewing a different map.

## 1.2.5 — 2026-10-31

- Fixed: Buildings, floors and furniture could not be placed when another mod bundled an older Multiplayer API.
- Fixed: Fixed label that was wrapping in the construction pop-out.

## 1.2.4 — 2026-10-30

- Fixed: Some allocations were not disposed on exit to main menu.
- Fixed: Build copy now preserves the original blueprint's Quality Jobs settings.
- Fixed: Construction no longer gets stuck waiting for a finisher below the building's required skill.
- Fixed: Manual construction finishing now skips workers whose allowed area excludes the building.
- Fixed: Copying and pasting bills now preserves their Quality Jobs settings.
- Fixed: Changing a bill's allowed materials no longer leaves it blocked by incompatible unfinished work.
- Fixed: Cancelling unfinished work now removes its temporary finishing bill, preventing unwanted replacement work.
- Fixed: Fixed-count bills no longer prepare more items than requested, committing only the needed ingredient batches when preparation starts.
- Fixed: Saving with an uninstalled workbench now preserves its bills' Quality Jobs settings.
- Fixed: Installing Quality Jobs no longer accidentally enables management for existing bills in uninstalled workbenches.
- Fixed: Disabling Quality Jobs while unfinished work is being carried no longer leaves it impossible to finish.
- Fixed: Bill and Options windows now fit smaller supported screens and resize correctly when UI scale changes.
- Fixed: Newly opened bill panels now show when no eligible finishers are available.
- Fixed: Finishing shared work now preserves styles selected through Craft with Color.
- Fixed: Pasting a bill copied while Quality Jobs was disabled, or before disabling and re-enabling it, no longer fails.
- Fixed: Construction status and quality estimates now respect building skill requirements, and eligible-finisher counts reflect who can reach the job.
- Fixed: Build-copy settings no longer affect unrelated placements or automatic rebuilding.
- Fixed: Craft with Color's Basic style now stays unstyled, even when the finisher's ideology supplies a style.
- Fixed: Craft with Color's Random style now chooses a style when each item finishes instead of repeating a saved choice.

## 1.2.3 — 2026-10-30

- Changed: Clarified some help texts and tooltips.
- Fixed: A charging mech could block others from working on a bill.

## 1.2.2 — 2026-10-29

- Added: Option to allow mechs and robots (Misc Robots mods) to work on Quality Jobs, despite them not earning XP.
- Changed: Automatic finisher selection now includes capable colony mechs and robot workers, ranked by expected quality alongside colonists.

## 1.2.1 — 2026-10-28

- Added: Built-in help.

## 1.2.0 — 2026-10-26

- Added: Built-in translations. Available languages: English, French, German, Italian, Japanese, Korean, Brazilian Portuguese, Spanish (European and Latin American), Simplified Chinese, Traditional Chinese, Turkish, Ukrainian, and Vietnamese.
- Added: Welcome warnings for potential conflicts with QualityBuilder, No Job Authors, and Finish it! when enabled.
- Changed: Bill settings preserve windows and controls provided by other mods.
- Fixed: Construction plans and rebuild settings are preserved when another mod cancels or replaces a construction action.

## 1.1.9 — 2026-10-19

- Added: Already completed buildings can now be enlisted as a quality job. Rebuilding preserves paint and bed settings.

## 1.1.8 — 2026-10-12

- Changed: RimWorld 1.7 support.

## 1.1.7 — 2026-10-04

- Changed: Extracted common logic to shared library for easier maintenance.
- Fixed: Welcome dialogs now wait for any opening dialog to be closed before showing.

## 1.1.6 — 2026-10-03

- Changed: Suppress welcome dialog when dev mode is enabled.

## 1.1.5 — 2026-09-28

- Fixed: Mod load order could break support for Quality Bionics Remastered and EPOE (fixed so load order doesn't matter).

## 1.1.4 — 2026-09-27

- Added: Support for Craft with Color (dye matters) and Vanilla Genetics Expanded (genoframe recipes are left alone).
- Added: API v2 adds ManageBill/UnmanageBill (to allow Implanner or other mods to create quality jobs).
- Fixed: Unmanaging a bill now releases unfinished items so they can be completed.
- Fixed: Bills were not blocked while an unfinished item was being carried to storage, which could cause another item to get started for the same bill.

## 1.1.3 — 2026-09-20

- Fixed: Turning off QJ for an existing item did not always revert to vanilla behavior.

## 1.1.2 — 2026-09-14

- Fixed: Allow finisher jobs to be moved to another work type (for better mod interop). Note: high-priority finishing still bypasses job priorities and runs before any normal work.

## 1.1.1 — 2026-09-10

- Added: Support for Vanilla Skills Expanded (quality expertise) for finisher selection for construction, crafting, and art.

## 1.1.0 — 2026-09-04

- Added: Global option to control finisher job priority. The default is now to finish the job ahead of most other work.

## 1.0.9 — 2026-09-04

- Fixed: Dispatched finishers could drop the unfinished item mid-haul: the revert sweep treated an item carried by the finisher as lost, deleted the finish bill, and restarted the loop.

## 1.0.8 — 2026-08-24

- Changed: Improved API surface and some internal optimizations.

## 1.0.7 — 2026-08-18

- Fixed: Added two more log guards so that all logging sites are guarded.

## 1.0.6 — 2026-08-18

- Fixed: Delayed init so mod load order isn't important and added a log error guard so the same error isn't logged repeatedly.

## 1.0.5 — 2026-08-16

- Added: API methods allowing other mods to interact with Quality Jobs. EPrime's Readouts uses this to estimate resource material needs, and EPrime's Pawn Planner uses this to schedule new quality work bills.
- Fixed: Performance improvements.
 
## 1.0.4 — 2026-08-10

- Added: Status panel showing item stats (unfinished, waiting, finishing) and eligible finishers for a selected bill or buildable.

## 1.0.3 — 2026-08-08

- Added: Migration dialog to allow users to enable Quality Jobs on existing bills.
- Fixed: Added tooltips for settings that didn't have one already.

## 1.0.2 — 2026-08-06

- Fixed: Source bill was not properly decremented when items were finished (because the mod creates a separate finisher bill for each item to complete).

## 1.0.1 — 2026-08-06

- Added: Option to automatically allow the best available colonist to finish jobs (this overrides the skill requirement and makes it follow the best available colonist).
- Added: Toolbar icon for quick access to settings. Can be disabled.
- Added: Option to specify target quality also for fixed-amount bills; if the produced quality was below the desired amount, bump count on the bill so one more is queued.
- Fixed: Buildables waiting for a finisher would sometimes render an overflowing "work square".

## 1.0.0 — 2026-08-03

- Initial release.

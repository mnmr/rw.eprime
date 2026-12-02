# Changelog

## 1.9.2 — 2026-11-29

- Added: Colonists selected in the game are selected in the Colonists tab, and the other way round.
- Added: With several colonists selected, one click assigns a role recommended for all of them.
- Changed: Colony minimum now counts only colonists given the role itself, not training roles.
- Fixed: Specialist roles such as Fabricator no longer land below a broader role that overrides them.
- Fixed: Conditional roles can be turned on or off per colonist while their rules keep them off.

## 1.9.1 — 2026-11-16

- Changed: Progression: Education proficiencies no longer fill the selected colonist's Traits box.
- Fixed: Long text in skill tooltips now wraps instead of running past the tooltip's edge.

## 1.9.0 — 2026-11-16

- Added: Display options to reduce the visual noise on the Colonists tab.
- Added: Live preview of display option changes.
- Added: Recommendations can be turned off for players who prefer to assign roles by hand.
- Changed: Redesigned the selected colonist panel to be more compact, leaving more room for the colonist table.
- Fixed: Role tooltips no longer show an outdated state after clicking a role chip.
- Fixed: Lines and borders are sharp at every UI scale.

## 1.8.4 — 2026-11-14

- Added: Option to hide roles from the role palette on the Colonist tab. Hidden roles can still be added with the + icon.

## 1.8.3 — 2026-11-08

- Fixed: Permanently destroyed corpses no longer retain unused role data in memory.
- Fixed: Minor robot recommendation fixes.
- Fixed: Minor performance improvements.

## 1.8.2 — 2026-11-05

- Fixed: Mechs and colonists keep their roles when they die and get them back when resurrected.
- Fixed: A repaired Misc. Robots robot gets the roles of the robot it replaces.

## 1.8.1 — 2026-11-05

- Fixed: Misc. Robots++ Crafter and Omni bots can now hold the Researcher role without WorkTab support.
- Changed: Any robot that can beat out flames can now hold the Firefighter role.

## 1.8.0 — 2026-11-03

- Added: Help pages for mods to show compatibility verdicts and other relevant information.
- Added: Milira Race's Milian mechs can hold roles and are managed like Biotech mechs.
- Fixed: Crafter and Omni bots under MiscRobots WorkTab support can now hold the Researcher role.
- Fixed: Every robot model under MiscRobots WorkTab support can now hold the Firefighter role.

## 1.7.9 — 2026-11-02

- Changed: Renamed to EPrime's WorkRoles so it sorts beside the other EPrime mods.
- Fixed: Mechs in modded work modes (Smart Work Mode, WVC - Work Modes) now count as workers.

## 1.7.8 — 2026-11-02

- Added: Hunter placement option: poor shots first, best shots first with a champion, or normal role.
- Changed: Custom roles that include hunting are now recommended by their colony minimum and coverage.
- Fixed: A Hunter role rebuilt by hand from the Hunt job was never recommended.

## 1.7.7 — 2026-11-01

- Fixed: Multiplayer desyncs when a player joined while colonists were working.
- Fixed: Colonists kept doing a job after losing the ability to do it (for example from a new trait or ideology role).

## 1.7.6 — 2026-10-31

- Fixed: Importing roles could fail when another mod bundled an older Multiplayer API.

## 1.7.5 — 2026-10-30

- Changed: Mech and robot recommendations now prefer the closest fit, so single-duty bots get Hauler or Cleaner instead of Grunt.
- Changed: Low-tier bots keep their native work such as construction, cooking and surgery instead of getting training roles.
- Changed: No roles are excluded from recommendations by default any more (this does not affect recommendations).
- Fixed: Suitability stars for mechs and robots are now skill-based like for colonists.
- Fixed: Robot work tooltips distinguish assigned firefighting jobs from automatically extinguishing nearby fires.
- Fixed: Minor mech edge-case bug and two performance regressions.
- Fixed: Robot skills used only by bench recipes, such as Intellectual at the drug lab, were missing from skill displays and recommendations.
- Fixed: Adding Complex Jobs mod to an existing save could leave the Cook role unselectable as bill filter.
- Fixed: Recommendations could combine roles in ways that disabled wanted jobs or re-enabled jobs you had turned off.
- Fixed: Recommendations could remove combined roles with shift rules or blocked jobs.
- Fixed: Pinned Hunter roles could move behind roles with rules when applying recommendations.
- Fixed: Time-limited roles could leave colonies without enough workers for the rest of the day.
- Fixed: Importing swapped palette colors could give different roles the same color.
- Fixed: Copied roles could lose their training paths.
- Fixed: Restoring a deleted role could require a second restore to recover its training path.
- Fixed: Restoring default jobs could leave a role doing the jobs of its former combined roles instead.
- Fixed: Restoring default jobs on a role that blocks work could unexpectedly assign extra work.
- Fixed: Fix My Colony could keep excluded, unpinned shift and blocker roles on mechs and robots.
- Fixed: Colonists could finish a job after its role was turned off if another role still allowed related work.
- Fixed: Colonists could continue fishing after fishing was turned off.
- Fixed: Colonists hidden by an updated filter could still receive assignments from the current selection.
- Fixed: Ideology groups could stay out of date after a colonist converted.
- Fixed: Skill displays and recommendations could stay out of date after inhumanization or mechlink changes.
- Fixed: Skill displays and recommendations now update when colonists gain or lose a skill level.
- Fixed: Hunting recommendations could stay out of date after equipping or losing a ranged weapon.
- Fixed: Role age warnings and recommendations could stay out of date after birthdays.
- Fixed: Importing renamed default roles could replace the wrong role and change assigned colonists' work.
- Fixed: Colonists could continue revoked tasks after importing changed roles.
- Fixed: Restoring default jobs could lose work that another available role could still provide.
- Fixed: Moving a role between colonists could lose its pin.
- Fixed: Combined roles could prevent colonists from using bills restricted to their member roles.
- Fixed: Location rules could stay out of date for colonists in attached caves after settling the parent map.
- Fixed: Resetting recommendation settings could leave some values below their defaults.
- Fixed: Training paths could assign roles that had become blockers or gained rules. Turning a training role into a blocker now asks for confirmation.
- Fixed: Ghoul conversion and reversal could leave the colonist list out of date until reopening it.
- Fixed: Long role names could overflow the Fix My Colony preview; their full names remain available on hover.
- Removed: Lead-distribution settings that had no effect on recommendations.

## 1.7.4 — 2026-10-30 

- Added: Button to set defaults for new games, carrying over your current settings.
- Fixed: Improved import/export data coverage for things added after the feature was built, along with some bug fixes.
- Fixed: Various bugs and omissions in the mech/robots support.

## 1.7.3 — 2026-10-29

- Added: Support for role assignments for mechs and robots (Misc Robots and Misc Robots++).

## 1.7.2 — 2026-10-26

- Added: Built-in translations. Available languages: English, French, German, Italian, Japanese, Korean, Brazilian Portuguese, Spanish (European and Latin American), Simplified Chinese, Traditional Chinese, Turkish, Ukrainian, and Vietnamese.
- Added: Welcome warnings for conflicting Work tab and priority-management mods.
- Fixed: Refined Japanese wording and corrected the priority-grid help.
- Fixed: Improved CJK help wrapping, Turkish searches, accented names, and crowded assignment labels.

## 1.7.1 — 2026-10-19

- Added: Support for Humanoid Alien Races work restrictions. Vivi gathering recommendations account for gathering tools.
- Changed: Recommendations consider work colonists dislike because of their ideology.

## 1.7.0 — 2026-10-19

- Added: Optional profiles for additional modded work and skills.
- Changed: Removed the top panel on the Recommendations tab in favor of an "Excluded roles" panel. Role options below now automatically lists all non-excluded roles.
- Changed: The skills panel now shows additional skills added by mods.

## 1.6.9 — 2026-10-13

- Changed: Performance improvements.
- Changed: Removed 1.6 marker from preview image.
- Fixed: Drag indicator was showing on click rather than waiting for drag in Available Jobs.

## 1.6.8 — 2026-10-12

- Changed: RimWorld 1.7 support.

## 1.6.7 — 2026-10-12

- Fixed: Reduced role-toggle latency by narrowing cache invalidation and sharing cached data.

## 1.6.6 — 2026-10-11

- Changed: Jobs whose bills span many skills (e.g. writing books) now use the job's own skill when recommending colonists.

## 1.6.5 — 2026-10-04

- Changed: Extracted common logic to shared library for easier maintenance.
- Fixed: Welcome dialogs now wait for any opening dialog to be closed before showing.

## 1.6.4 — 2026-10-03

- Changed: Suppress welcome dialog when dev mode is enabled.

## 1.6.3 — 2026-09-28

- Added: Auto-assigned roles are now gated by the role age brackets.
- Added: WorkRoles now checks colonist birthdays, so it can auto-assign age-gated roles.
  
## 1.6.2 — 2026-09-27

- Added: New recommendation role option to allow roles to be recommended to colonists who can do only some jobs.
- Added: Welcome dialog (shown once per save).
- Fixed: Text clipping under role options when running at very low resolution.

## 1.6.1 — 2026-09-20

- Added: Button on surgery bills to allow setting a role filter.

## 1.6.0 — 2026-09-19

- Added: Multi-select in colonist table (with support for shift/ctrl-click modifiers and Ctrl-A to select all).
- Changed: When multiple colonists are selected, hide the bottom panel (skills and recommendations) and palette indicators.
- Changed: Added Mechanitor role to the default role set.
- Changed: Default display mode for new installs is now Grid Medium.
- Fixed: Performance improvements (per-pawn invalidation).
- Fixed: Window layout issues at very low resolutions.

## 1.5.7 — 2026-09-08

- Fixed: Changed when auto-assigned roles are assigned to new pawns to prevent a mod conflict.

## 1.5.6 — 2026-09-05

- Added: An option to control how WorkRoles populates the emergency list (jobs that can interrupt sleep, meals and other jobs).
- Fixed: Improved compatibility with MultiFloors' prioritized work scanner.

## 1.5.5 — 2026-09-04

- Changed: Improved the logic WorkRoles uses to detect jobs that bypass the role system.

## 1.5.4 — 2026-09-02

- Changed: Moved grid/stack chip layout to be a toggle separate from the chip display mode.
- Fixed: Help topics now wrap CJK text between characters (with kinsoku rules and gapless soft line joins) instead of only at spaces.

## 1.5.3 — 2026-08-31

- Added: Detection and warning logic when pawns are doing jobs they are not assigned to. This can help players identify when incompatible mods are installed.
- Fixed: MultiFloors was not using the vanilla job lists, causing it to issue jobs to pawns that they were not assigned to. WorkRoles now overwrites the MultiFloor behavior to prevent this.

## 1.5.2 — 2026-08-30

- Added: Help tab with background and usage information.

## 1.5.1 — 2026-08-24

- Fixed: Gracefully handle when tracked pawns become unavailable (e.g. optimized away). Narrowed tracking to only alive player-owned pawns.

## 1.5.0 — 2026-08-24

- Added: Option to turn on colony automation. When enabled, WorkRoles applies "Fix My Colony" across all player colonies once per game hour (2500 ticks).
- Added: Icon assignments for the default role set as well as extra icons for use with custom roles or as replacements. Some icons are courtesy of SoggyDorito65 (from their Priority Overhaul mod).
- Added: Icon display mode for role chips, along with fixed-width versions for both initials and icons.
- Added: Icon display and picker in the role editor.
- Changed: Framed the role palette panel and moved the grouping display picker to the Options panel.

## 1.4.2 — 2026-08-16

- Added: Support for detecting whether age limits are relevant for a pawn (avoids warnings on age-restricted role assignments and allows recommendations to ignore configured age-bands).
- Changed: Improved classification of jobs and work types, to provide better role gates and more informative displays in role options.
- Changed: Removed optional skills from role options. Required skills can be set to provide user-defined eligibility gates (to supplement the game-data derived gates).
- Fixed: Minor performance improvements.

## 1.4.1 — 2026-08-14

- Added: Option to disable skill captions underneath colonist names.
- Fixed: At UI scale 1.00 the skill caption wasn't displaying correctly.
- Fixed: Performance improvements.

## 1.4.0 — 2026-08-13

- Added: Role verdicts on role chips (colored stars that indicate role suitability). Display can be customized in Options.
- Added: You can now compose roles from other roles to create composite roles. The composite role automatically stays in sync with the definition of the references roles.
- Added: Consolidated all recommendations tuning options in its own tab and added editors for a lot of the internal scoring mechanisms.
- Added: Added skill verdicts to the colonist stats panel and "best colonist stats" as caption in the colonist table.
- Changed: Optimized and fine-tuned recommendations.
- Changed: Improved tooltips on the colonist tab.
- Fixed: Surplus candidates are no longer filtered, so colonists should get extra role recommendations.
- Fixed: Skill tooltip was only being displayed for skills with a signal (trait, passion, etc). Tooltip now shows for all skills.
- Fixed: Auto-roles tied to a Gravship lost their location assignment when the ship travelled.

## 1.3.5 — 2026-08-06

- Changed: Recommendations logic has been revamped once more, with many improvements under the hood.
- Fixed: When the mod was added to a save using AllowTool migration could fail to map the Basics role with Haul+ to colonists, causing a warning dialog about them losing this job assignment.

## 1.3.4 — 2026-08-02

- Added: Support for Strata (already worked, but extended multi-floors to allow for up to 32 levels since Strata is unbounded).
- Changed: You can now drag-copy values in role recommendations tuning. Left-click drag to copy. Right-click drag to ramp up/down as you drag across.
- Fixed: Color selection did not invalidate render cache, so it looked like it wasn't working. Also fixed right-click not working over color slots.
- Fixed: Pawn role assignment is now a tri-state (Enabled, Disabled or ForcedOn), so it's possible override a globally disabled role. ForcedOn chips also get a flag decorator.

## 1.3.3 — 2026-08-01
 
- Changed: Global and colonist role toggles are now independent. Globally disabled roles render with double strike-through, pawn disabled roles with single strike-through.

## 1.3.2 — 2026-08-01
 
- Fixed: Added workaround for when another mod (loaded before WorkRoles) included an older version of the MultiPlayer shim. Fixes Work tab not opening for some people.

## 1.3.1 — 2026-07-31
 
- Fixed: Improved performance of drag operations and tooltip rendering.
- Fixed: Fixed an edge case for work invalidation when gravship travel crossed time zones.

## 1.3.0 — 2026-07-30

- Added: Support for Keyz' Allow Utilities mod (recommended replacement for AllowTool).
- Added: Colonist view now has a dedicated job filter button and the search filter also matches job names.
- Changed: Recommendations tuning in the role editor now allows you to set values across colony sizes, making scaling and training substitutions explicit choices. Use the presets or define your own scales.
- Changed: Allow multi-level nesting of roles in the role tree (and allow blocker roles to nest).
- Changed: Removed right-click menu options (include/exclude/delete) in favor of click-and-drag to multi-select in Available Jobs (to quick-select jobs within a work type).
- Fixed: Priority grid header was rendered inside scroll area (visual glitch for larger colonies).
- Fixed: Current work was not interrupted for colonists when priorities changed (player-set forced work is still not interrupted).

## 1.2.5 — 2026-07-28

- Added: MultiFloors and "As above, so below" mod support (floors on same tile are now treated as a single location).
- Fixed: Colonists in a caravan are now considered part of the tile they left from, so that traveling doesn't mess with recommendations. You can still create auto-roles that only apply to pawns while caravaning.

## 1.2.4 — 2026-07-28

- Added: Show current activity for colonists while tab is open. Shown as role in skills panel and as highlighted role in the assignment list. Job details in tooltip.
- Changed: An Awful recommendation signal now only disqualifies a role when it hits the role's primary skill; on secondary skills it just lowers the verdict one step, and the warning marker shows yellow instead of red.
- Changed: Role skill profiles now weight sustained XP-training jobs 4x and ignore skills below half the role's weighted jobs, so one-off jobs (e.g. AllowTool's Finish Off) no longer classify Basics or Hunter as melee roles.
- Fixed: Restore Defaults now does what the name implies (and overwrites user edits to any of the default roles when restoring).
- Fixed: Minor UI tweaks and polish.

## 1.2.3 — 2026-07-22

- Added: More Than Capable integration. Hated work is treated as an Awful recommendation signal and assigned roles containing hated work now show a red warning marker.
- Changed: Added a red/yellow lightning icon decoration on role assignments containing jobs that a colonist will never do. Red when colonist will do none of the jobs, yellow otherwise.
- Fixed: Reorganized code to make project more maintainable and testable. There's now more than 500 unit tests for this mod!
- Fixed: All rendering is now snapshot data driven, so that nothing is recomputed per render pass. Max performance with window open or not.

## 1.2.0 — 2026-07-20

- Added: Recommendation Tuning (under Options and per-role). Specify the default recommendation order for roles, customize training paths (role progression definitions) and set assignment counts.
- Added: Import/export extended to include role groups and recommendation tuning options.
- Changed: Restore Roles is now Restore Defaults and supports roles, groups, colors and recommendation tuning options.
- Changed: Recommendation engine has been fully rewritten to use training paths and configurable per-role assignment ranges, so it can provide suggestions that reflect how you want them to be.
- Changed: Tooltips on colonist skills and role recommendations now show recommendation signals/verdict and assignment reasoning.
- Changed: Lots of UI polish, with improved tooltips and help messages.
- Changed: Split Basics role (added new Core role, kept Basics for the rest), so Doctor/Medic/Nurse can slot in before less important tasks.
- Fixed: Recommendation signals from Vanilla Skills Expanded and Alpha Skills were incomplete. Coverage should be much improved now.
- Fixed: Additional performance fixes and internal housekeeping.

## 1.1.4 — 2026-07-16

- Fixed: Performance fixes.

## 1.1.3 — 2026-07-15

- Added: Configurable training goals, skill gates and promotion targets. Flag roles as "Training role" to adjust options.
- Added: Customizable template to set the default order of assignments that the recommendation engine uses.
- Changed: Reworked how the recommendation engine finds training roles, so it can provide better suggestions and work with player-made roles.
- Changed: Improved the seeded/default roles, so they include training roles with sensible defaults.
- Fixed: Role editor fixes and UI polish, as well as support for training roles.
- Fixed: Fixed an issue where all pawn priorities were reset when no roles were assigned, which could have affected mechs. Loading should now self-heal this.

## 1.1.2 — 2026-07-14

- Added: An Options tab to control how priorities are provided to other mods that don't know about WorkRoles (e.g. Numbers and RimHUD).
- Added: You can now open a priority grid viewer to see what priorities WorkRoles generates from the role assignments, so you can verify that everything works as expected.

## 1.1.1 — 2026-07-13

- Changed: Changed job assignment to treat work types and jobs independently. When all sub-jobs for a work type are selected, the UI no longer collapses to the work type. To also make the role cover any future jobs appearing under the work type (from mods), you must have the work type in the role as well.
  
## 1.1.0 — 2026-07-12

### Added
  - Colonist table: allows for flat or grouped rendering; location filters; role chip display options; ability to add skill columns; sort order changed to tab order (A-Z also available).
  - Role groups: organize roles into player-defined groups; show roles by skill or group in the role palette.
  - Import/Export: roles, groups and palette colors as human-editable XML. Export to clipboard or file; import with a preview that merges (pick individual items) or overwrites wholesale.
  - Keyboard/mouse: navigate the table (cursor, home/end, pgup/down), copy/paste role sets (ctrl-c/v), focus search (ctrl+f). Shift-click adds role from palette; mouse wheel scrolls the colonist table.
  - Priority watchdog: when another mod tries to set work priorities on role-managed colonists, a dialog explains which mod, what it touched, and the role-based way to get the same effect. Once per mod per save.
  - Set-up summary: after seeding, a dialog shows what was created and migrated, plus any failures (a new game only reports failures).
  - Odd Jobs can be deleted (with an explanation of what it does) if none of your mods add hidden jobs; Restore Roles brings it back, jobs and assignments included.

  ### Changed
  - Recommendations: every passion, expertise and aptitude now produces a suggestion, overlapping specialists spread by their own skill, and redundant single-job roles are dropped. Tooltips provide reasoning.
  - Role list editing: dragging now organizes only (reorder roles and groups, move between groups). Right-click roles to modify parent-child relationships. 
  - Auto Roles: full support for named settlements; better icons (custom clock and location pin to show what rules apply); organized into a separate Auto Roles group (hidden when empty).
  - Shipped roles reference named palette colors (PaletteDef, Tailwind names) instead of inline RGB — retheme every role using a color by patching one def.
  - Restore Roles can also recover vanilla jobs that mods moved to other work types, and its preview lets you pick individual items.
  
  ### Fixed
  - Roles built on a work type (e.g. Doctor) silently lost jobs when a mod (e.g. Complex Jobs) moved those jobs to a different work type. Roles now remember the jobs seen under their work types and keep them.
  - Priority migration could drop whole work types (player fixable, but annoying).
  - Colonists present at seeding never received the Odd Jobs role, so invisible modded work (e.g. Allow Tool's Finish Off) silently stopped working. Restore Roles restores the role and assignments for existing saves.

## 1.0.3 — 2026-07-09

- Fixed: Some UI elements didn't scale properly, so would render oddly depending on the interface UI scale setting.
- Changed: Made the Odd Jobs role visible (a container for invisible modded jobs that can come and go, depending on the mod).
- Added: Blocker roles, as a mechanism to explicitly exclude pawns from doing the jobs it lists. Configure via the "Blocker role" checkbox in the role editor. Seed now includes a "No Firefighting" blocker role that recommendations place it above Basics for pawns genetically terrified of fire.
- Added: Render slave names using vanilla color and add a filter option for colonist type (colonists and slaves, colonists only, slaves only).
- Added: Vanilla Skills Expanded / Alpha Skills integration (in the colonist stats panel and recommendation engine, where expertise now outranks burning passion).

## 1.0.2 — 2026-07-09

- Fixed: Role seeding could fail due to bad mod interactions, causing the save to be marked as seeded without actually creating any roles.
- Fixed: One corrupt pawn could abort the priorities-to-roles migration for all remaining pawns.
- Added: A "Restore Roles" button on the Roles tab (top-right corner) that re-creates missing pre-made roles (with preview).

## 1.0.1 — 2026-07-09

- Fixed: The main window didn't enforce a min width, so when colonists only had few roles assigned, the roles tab ended up with not enough space.

## 1.0.0 — 2026-07-08

- Initial release.

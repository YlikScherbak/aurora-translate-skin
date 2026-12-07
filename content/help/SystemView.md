---
window: SystemView
title: System Generation and Display (System View)
opened_from: "Toolbar of the main window, icon 15 (planet in orbit); hotkey F9"
level: core
related: [TacticalMap, Economics, GalacticMap]
---

## Summary
A table of every star, planet, moon, asteroid and comet in a system, with their environment, minerals and jump points. It is the best place to compare bodies and to create colonies.

## When you need it
When survey results come in and you want to know which bodies are worth a colony or a mine. Later, when you explore a new system and look for habitable worlds.

## Layout
- **System selector** (top, [[SystemView/cboSystems]]): the system to show.
- **Stars** ([[SystemView/lstvStars]]): each star with its type, mass, luminosity and the number of its planets, moons, asteroids and comets.
- **Bodies** (large table, [[SystemView/lstvSB]]): one row per body with type, size, gravity, temperature, atmosphere, colony cost and owner. [[SystemView/label31]] (Sort By) changes the order.
- **Selected body** (lower part): its environment against your species ([[SystemView/label38]] Overall Colony Cost and the factor fields), its atmosphere ([[SystemView/lstvAtmosphere]]) and its minerals ([[SystemView/lstvMinerals]]). "No Survey" means the body has not had a {{Geological Survey}} yet.
- **Jump points** ([[SystemView/lstvJP]]): number, distance, bearing and destination of each known {{Jump Point}}.
- **Survey status:** [[SystemView/label13]] (SB Survey) and [[SystemView/label12]] (JP Survey) show how much of the geological and gravitational survey is done.
- **Filters and buttons:** described below.

### Filters for the bodies table
- Asteroids, moons and comets each have three options: show all, show only those with minerals, or hide them ([[SystemView/rdoAllAsteroids]], [[SystemView/rdoMineralAsteroids]], [[SystemView/rdoHideAsteroids]] and the same for moons and comets).
- [[SystemView/chkMinDep]] adds mineral deposits to the table. [[SystemView/chkMineralsPresent]] shows only bodies with minerals. [[SystemView/chkUnsurveyed]] includes bodies without a survey.
- [[SystemView/chkBelowMaxCC]], [[SystemView/chkAcceptableGravity]], [[SystemView/chkBreathableGasPresent]], [[SystemView/chkWaterPresent]] find bodies where your species could live.
- [[SystemView/chkExcludeGasGiants]] hides gas giants. [[SystemView/chkOrbital]] shows bodies small enough for an {{Orbital Mining Module}}. [[SystemView/chkTeamSurvey]] shows bodies with {{Ground Survey}} potential.
- [[SystemView/chkMaxCC]] shows the worst colony cost and temperature over the whole orbit.

## Key actions
1. **Create a colony:** select the body and press [[SystemView/cmdAddColony]]. The colony then appears in [[Economics]].
2. **Find mining sites:** tick [[SystemView/chkMinDep]] and [[SystemView/chkMineralsPresent]], set asteroids and moons to "With Minerals", and compare amounts and accessibility.
3. **Find places to live:** tick [[SystemView/chkBelowMaxCC]] and [[SystemView/chkAcceptableGravity]].
4. **Compare all systems at once:** [[SystemView/cmdPotentialColonies]] (All System View).
5. **Copy minerals as text:** [[SystemView/cmdMinText]]; with [[SystemView/chkMinTextMarkdown]] the text is a table.
6. **Rename:** [[SystemView/cmdRenameBody]], [[SystemView/cmdRenameSystem]].

## Beginner tips
- Double-click a body to centre the main map on it.
- For mining, accessibility matters as much as amount. At accessibility 0.1 each mine produces one tenth of what it produces at 1.0, however large the deposit is. See {{Accessibility}}.
- A colony cost of 0 is rare and valuable. A colony cost below 2 is usually a good target for people.
- Gravity outside the limits of your species makes a body unusable for people, whatever the colony cost says. Use [[SystemView/chkAcceptableGravity]].
- [[SystemView/cmdBanBody]] tells your ships to ignore a body, for example in survey orders.
- [[SystemView/cmdRestrictJP]] marks a jump point as military only, so civilian ships do not use it.

## Common mistakes
- Judging a body before it is surveyed. Without a survey, the minerals table is empty, not zero.
- Colonising a body only because it is close. A colony needs a purpose: minerals, a low colony cost, or a place on a route.
- Forgetting that a body on an eccentric orbit changes temperature during its year. Check [[SystemView/label32]] and [[SystemView/label33]].

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (eccentric orbits, Min Text as Markdown).
- [Aurora v3.1.0 Patch Notes](https://aurora4x.com/t/aurora-v3-1-0-patch-notes-november-3rd-2026/1268) (Create Colony fix).
- [Aurora v2.7.0 Patch Notes](https://aurora4x.com/t/aurora-v2-7-0-patch-notes-october-30th-2025/48) (double-click centres the map).
- [Aurora wiki: Colonization for Beginners](https://www.aurora4x.net/wiki/index.php/Colonization_for_Beginners)

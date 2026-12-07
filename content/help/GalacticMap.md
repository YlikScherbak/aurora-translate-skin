---
window: GalacticMap
title: Galactic Map
opened_from: "Toolbar of the main window, icon 16 (connected stars); hotkey F11"
level: intermediate
related: [TacticalMap, SystemView, FleetWindow]
---

## Summary
A map of all star systems you know and the jump points that connect them. Use it to plan exploration and routes, and to see your empire as a whole.

## When you need it
From the moment your ships leave the home system. Before that, the map shows a single system.

## Layout
- **Map** (centre): each known system is a circle, each known jump connection is a line. Click a system to select it; right-click it to open it on the main map or to see its fleets and colonies. Drag systems to arrange them, and zoom with the mouse wheel.
- **Side panel tabs** (left): display options, contacts, labels and overview, described below.
- **Buttons:** [[GalacticMap/cmdSystemSearch]] finds a system by name, [[GalacticMap/cmdScreenshot]] and [[GalacticMap/cmdScreenshotNoUI]] save a picture of the map.

## Tabs

### [[GalacticMap/tabOverview]] Overview
Information about the selected system ([[GalacticMap/lstvSystemInfo]]): its jump points with distance and bearing, survey progress, and how many bodies of each kind it has, including low and medium colony cost worlds.

The fields below set who controls the system, its sector, its protection status and its name theme ([[GalacticMap/label1]], [[GalacticMap/label3]], [[GalacticMap/label5]], [[GalacticMap/label2]]).

### [[GalacticMap/tabDisplay]] Display
What the map shows. Useful options:
- [[GalacticMap/chkJPSurveyStatus]] and [[GalacticMap/chkUnexJP]]: which systems are surveyed and which jump points nobody has passed yet.
- [[GalacticMap/chkPopulatedSystem]], [[GalacticMap/chkShipyardComplexes]], [[GalacticMap/chkNavalHeadquarters]], [[GalacticMap/chkML]]: where your colonies, shipyards, headquarters and maintenance locations are.
- [[GalacticMap/chkLowCCNormalG]], [[GalacticMap/chkMediumCCNormalG]] and the low gravity variants: systems with worlds your people could live on.
- [[GalacticMap/chkWarshipLocation]], [[GalacticMap/chkAllFleetLocations]]: where your fleets are.
- [[GalacticMap/chkKnownAlienForces]], [[GalacticMap/chkAlienControlledSystems]]: where you have seen other races.
- [[GalacticMap/chkDistanceFromSelected]]: distances from the selected system.

### [[GalacticMap/tabContacts]] Contacts
Contacts in all known systems, with filters by relation ([[GalacticMap/chkHostile]], [[GalacticMap/chkNeutral]], [[GalacticMap/chkFriendly]], [[GalacticMap/chkAllied]]) and by age ([[GalacticMap/rdoCurrent]], [[GalacticMap/rdoDay]], [[GalacticMap/rdoWeek]], [[GalacticMap/rdoMonth]]).

### [[GalacticMap/tabNaval]] Naval Forces
Your fleets by system [UNVERIFIED: exact content].

### [[GalacticMap/tabLabels]] Map Labels
Text notes on the map. [[GalacticMap/cmdNewLabel]] creates one, [[GalacticMap/cmdUpdateText]] changes it, [[GalacticMap/cmdDeleteLabel]] removes it. Use labels to mark regions, dangers and plans.

### [[GalacticMap/tabPage1]] Survey Sites
Systems with {{Ground Survey}} sites [UNVERIFIED].

### [[GalacticMap/tabMissiles]] Missiles
Missile salvos in flight ([[GalacticMap/lstvMissiles]]).

### [[GalacticMap/tabPage3]] Icon Display
Choice of icons for admin commands and ship classes on the map ([[GalacticMap/chkAdminIcon]], [[GalacticMap/chkClassIcon]]).

### [[GalacticMap/tabPage2]] Miscellaneous
Display settings, for example [[GalacticMap/chkAntiAlias]] and [[GalacticMap/label9]] (minimum font size).

## Key actions
1. **Find a system:** [[GalacticMap/cmdSystemSearch]] or Ctrl+F. Part of the name is enough.
2. **Move systems:** drag a system with the left mouse button. Ctrl+click selects several systems.
3. **See which jump points are still unexplored:** tick [[GalacticMap/chkUnexJP]].
4. **Find habitable worlds in known space:** tick the low colony cost options on [[GalacticMap/tabDisplay]].
5. **Stop fleets from routing through a system:** select it and tick [[GalacticMap/chkNoAutoRoute]]. Use this for dangerous systems.
6. **Mark a note on the map:** [[GalacticMap/tabLabels]], [[GalacticMap/cmdNewLabel]].
7. **Limit a mineral search to some systems:** tick [[GalacticMap/chkMineralSearchFlag]] for each of them; [[GalacticMap/chkDisplayMineralSearch]] shows which systems are flagged.

## Beginner tips
- A stabilised jump point is shown in orange with "(S)" since version 2.6. Old guides call it a jump gate. See {{Jump Point Stabilisation}}.
- Arrange systems on the map so that your core is in the centre and the frontier is at the edges. It makes routes much easier to read.
- When a fleet gets a move order to another system, the game finds the route through known jump points by itself. Blocking a system on this map changes those routes.

## Common mistakes
- Forgetting that a system can be known but not surveyed. Check the survey status before you plan colonies there.
- Leaving a dangerous system open for automatic routes. Civilian and military ships may route through it.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- [Aurora v2.6.0 Patch Notes](https://aurora4x.com/t/aurora-v2-6-0-patch-notes-september-6th-2025/23) (mouse-wheel zoom, system search, screenshot, Icon Display tab, "(S)" marker).

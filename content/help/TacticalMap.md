---
window: TacticalMap
title: Main window (system map)
opened_from: "Opens when you start a game. It is the main window; closing it ends the game session."
level: core
related: [Economics, FleetWindow, SystemView, GalacticMap, Events]
---

## Summary
The main window of the game. It shows a map of one star system, advances game time, and opens all other windows from its toolbar.

## When you need it
All the time. You return here to advance time, to look at where your fleets and contacts are, and to read quick information about bodies.

## Layout
- **Title bar:** your empire, the current date and time, your {{Wealth}}, and the date of the last save.
- **Toolbar** (top row of 27 icons, [[TacticalMap/cmdToolbarColony]] and the others): each icon opens a window or does one action. See "Toolbar icons" below. Hold the mouse over an icon to see its name.
- **Time buttons** (two rows below the toolbar): the row starting with "Select Increment" and the row starting with "Select Sub-Pulse", each with lengths from 5 Seconds to 30 Days. See "Moving time" below.
- **Map buttons** (left of the time buttons): zoom out, zoom in, and four arrows that move the map.

### Toolbar icons
From left to right, as the icon files of the game name them:

| # | Icon | Opens or does |
|---|---|---|
| 1 | Buildings | [[Economics/tabSummary]] |
| 2 | Factory | [[Economics/tabIndustry]] |
| 3 | Mine cart | [[Economics/tabMining]] |
| 4 | Flask | [[Economics/tabResearch]] |
| 5 | Stacks of coins | [[Economics/tabWealth]] |
| 6 | Ship in a circle | [[ClassDesign]] |
| 7 | Pencil and ruler | [[CreateProject]] |
| 8 | Anchor | [[FleetWindow]] |
| 9 | Rocket on a launcher | [[MissileDesign]] |
| 10 | Turret | [[TurretDesign]] |
| 11 | Tank | [[GroundUnitDesign]] |
| 12 | Rank badge | [[CommandersWindow]] |
| 13 | Medal | [[frmMedals]] |
| 14 | Flag | [[RaceWindow]] |
| 15 | Planet in orbit | [[SystemView]] |
| 16 | Connected stars | [[GalacticMap]] |
| 17 | Scales | [[RaceComparison]] |
| 18 | Alien head | [[Diplomacy]] |
| 19 | Atom | [[TechnologyView]] |
| 20 | Crystals | Mineral search ([[Minerals]]) |
| 21 | Columned building | [[frmSectors]] |
| 22 | Calendar | [[Events]] |
| 23 | Circular arrows | Redraw the map |
| 24 | Floppy disk | Save the game |
| 25 | Gear | [[GameDetails]] |
| 26 | Eye in a pyramid | {{SpaceMaster Mode}} on or off |
| 27 | Power symbol | Automatic turns on or off; the icon turns green while they run |

The names come from the icon files in the game folder (`Icons\ColonySummary.svg`, `Icons\Save.svg` and so on), and their order was checked on video of version 3.3. Which tab of [[Economics]] icons 1–5 open is inferred from their names.
- **Race and system selectors** (left, above the tabs: [[TacticalMap/cboRaces]], [[TacticalMap/cboSystems]]): choose which star system the map shows.
- **Side panel tabs** (left): information and display settings, described below.
- **Map** (right): the selected system. Drag to move, use the mouse wheel to zoom, click a body or a fleet to select it. The number at the top right is the width of the visible area.

### Moving time
The game is paused until you press a time button. Each press advances the game by the chosen length, unless an {{Interrupt}} stops it earlier.

The row next to [[TacticalMap/cmdIncrement]] advances time. The row next to [[TacticalMap/cmdIncrementSubPulse]] sets the {{Sub-Pulse}} length [UNVERIFIED: exact behaviour of these two buttons]. Leave the sub-pulse on automatic: the game then splits a long step into shorter ones, for example 30-minute sub-pulses in a 1-day step and 15-minute sub-pulses in steps of three to eight hours.

Two consequences are worth knowing. If your fleet is about to come within 500,000 km of a hostile contact, the game shortens a long step so that you can react. But an unknown alien fleet that crosses your detection range inside one sub-pulse can appear right next to your ships, so use short steps when danger is near.

Use 5 days for normal play and 30 days when nothing needs your attention. Use seconds or minutes only when ships are about to meet something.

### Automatic turns
Automatic turns keep pressing the chosen time button for you until an {{Interrupt}} stops the clock. The power symbol at the right end of the toolbar switches them on and off ([[TacticalMap/cmdToolbarAuto]]); the hotkey is F12. Which events stop automatic turns is set per event type in [[Events]]. Many players choose 5 days, start automatic turns and react to each interrupt.

### Right-click menu on the map
Right-clicking the map lists what is near the click. A fleet opens [[FleetWindow]], a colony opens [[Economics]], a jump point switches the map to the system behind it.

Right-click a body without a colony to create one (since version 3.0), or right-click an empty point to create a {{Waypoint}} (since version 3.1).

Hold Shift and drag with the left mouse button to measure a distance.

### Hotkeys
These keys were added by the game's author in version 1.10 and have not been changed since; guides for version 3.x still use them. Hold Shift as well to open a second copy of the window. Alt+F11 and Alt+F12 step back and forth through the places the map was centred on.

| Key | Window | Key | Window |
|---|---|---|---|
| F2 | [[Economics]] | Ctrl+F2 | [[Events]] |
| F3 | [[CommandersWindow]] | Ctrl+F3 | [[frmMedals]] |
| F4 | [[FleetWindow]] | Ctrl+F4 | [[Economics/tabIndustry]] |
| F5 | [[ClassDesign]] | Ctrl+F5 | [[Economics/tabResearch]] |
| F6 | [[Diplomacy]] | Ctrl+F6 | [[Economics/tabMining]] |
| F7 | [[RaceWindow]] | Ctrl+F7 | [[Economics/tabWealth]] |
| F8 | [[GroundUnitDesign]] | Ctrl+F8 | [[TechnologyView]] |
| F9 | [[SystemView]] | Ctrl+F9 | [[frmSectors]] |
| F10 | [[CreateProject]] | Ctrl+F10 | [[MissileDesign]] |
| F11 | [[GalacticMap]] | Ctrl+F11 | [[TurretDesign]] |
| F12 | Automatic turns on or off | Ctrl+F12 | {{SpaceMaster Mode}} |

### Saving
Save with the floppy disk icon on the toolbar. The game never saves by itself. If you close it without saving, you return to your last save. The game keeps the two previous saves as backup files next to the database.

## Tabs

### [[TacticalMap/tabBodyInfo]] Body Info
Details of the body you clicked on the map: type, size, gravity, temperature, atmosphere, colony cost and owner. Use it for a quick look before you open [[SystemView]].

### [[TacticalMap/tabAllBodies]] All Bodies
A list of the bodies in the system. Clicking a row selects the body on the map.

### [[TacticalMap/tabMinerals]] Minerals
The mineral deposits of the selected body, with amount and {{Accessibility}}. It is empty until the body has a {{Geological Survey}}.

### [[TacticalMap/tabMineralText]] Min Text
The minerals of all surveyed bodies of the system as text, sorted for comparison. Good for finding the best mining sites.

### [[TacticalMap/tabGroundSurvey]] Survey Sites
Bodies where a {{Ground Survey}} could find more minerals.

### [[TacticalMap/tabMilitary]] Military
Your fleets and ground forces in the system [UNVERIFIED: exact content].

### [[TacticalMap/tabContacts]] Contacts
Everything your sensors detect now: ships, colonies, missiles, wrecks. Filters choose which races to show: [[TacticalMap/chkHostile]], [[TacticalMap/chkNeutral]], [[TacticalMap/chkFriendly]], [[TacticalMap/chkAllied]], [[TacticalMap/chkCivilian]]. [[TacticalMap/chkSystemOnly]] limits the list to the current system.

An empty list does not mean that nobody is there. It means your sensors do not see anyone. See {{Passive Sensor}} and {{Active Sensor}}.

### [[TacticalMap/tabWaypoints]] Waypoints
Create and manage map points that fleets can use as destinations. Choose a type ([[TacticalMap/cmdNormalWP]], [[TacticalMap/cmdPOIWP]], [[TacticalMap/cmdUrgentPOIWP]], [[TacticalMap/cmdRendezvousWP]], [[TacticalMap/cmdTempWaypoint]]) and click the map. [[TacticalMap/cmdDeleteWP]] and [[TacticalMap/cmdDeleteAll]] remove them.

[[TacticalMap/cmdCreateFleetWaypoint]] and [[TacticalMap/cmdSetFleetWaypoint]] work with the single waypoint that each fleet can own.

### [[TacticalMap/tabJump]] Artifacts
Known ruins, ancient constructs and wrecks ([[TacticalMap/label2]], [[TacticalMap/label3]], [[TacticalMap/label4]]). Empty in a new game.

### [[TacticalMap/tabDisplay]] Display
What the map draws. The defaults are fine; these are the ones worth changing:
- [[TacticalMap/chkAstNames]], [[TacticalMap/chkCometNames]]: turn off to make a crowded map readable.
- [[TacticalMap/chkWP]]: shows {{Jump Point}}s.
- [[TacticalMap/chkSL]] and [[TacticalMap/chkHideSL]]: show {{Survey Location}}s and hide the ones already surveyed.
- [[TacticalMap/chkSBSurvey]]: marks bodies already surveyed.
- [[TacticalMap/chkMinerals]]: shows mineral concentrations.
- [[TacticalMap/chkShowBodyColours]]: colours bodies by colony cost. With it, good colony targets are easy to see.
- [[TacticalMap/chkEvents]]: shows events on the map.
- [[TacticalMap/chkOrder]] and [[TacticalMap/chkTAD]]: show the next order of each fleet, with time and distance.
- [[TacticalMap/chkFiringRanges]], [[TacticalMap/chkActiveSensors]], [[TacticalMap/chkHostileSensors]]: show weapon and sensor ranges.

### [[TacticalMap/tabMisc]] Miscellaneous
Settings that are rarely needed, and one important button. [[TacticalMap/cmdCeaseFireAll]] orders every ship to stop firing; use it when time advances only in seconds after a fight.

[[TacticalMap/cmdResetWindows]] returns all windows to their default positions, which helps if a window opened off screen. [[TacticalMap/chkAutoShortOnly]] runs automatic turns only for shortened increments. [[TacticalMap/lblVersion]] shows the game version.

## Key actions
1. **Advance time:** press a length on the time row. Read [[Events]] afterwards.
2. **Find a body:** use [[TacticalMap/tabAllBodies]], or click it on the map and read [[TacticalMap/tabBodyInfo]].
3. **See minerals of a body:** select it and open [[TacticalMap/tabMinerals]].
4. **Create a colony:** right-click the body on the map.
5. **Restore a lost window:** [[TacticalMap/tabMisc]], [[TacticalMap/cmdResetWindows]].

## Beginner tips
- Save often. There is no automatic save; the title bar shows when you last saved.
- If the map is too crowded, turn off names of asteroids and comets on [[TacticalMap/tabDisplay]].
- Colour bodies by colony cost to find places where your people can live.
- The economy only updates about every five days, so 5 days is the natural step for building up.

## Common mistakes
- Time advances only by a few seconds at a time and you do not know why. Usually one of your own fire controls is still set to fire; the event names the ship. Press [[TacticalMap/cmdCeaseFireAll]].
- Using 30-day steps while an unknown contact is in your system. A month passes before you can react.
- Thinking that an empty Contacts tab means you are safe.
- Forgetting to save before a risky step, such as the first jump into a new system.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`) and a screenshot of the main window.
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (create colony from the map, colour by colony cost, automatic turns option).
- [Aurora v3.1.0 Patch Notes](https://aurora4x.com/t/aurora-v3-1-0-patch-notes-november-3rd-2026/1268) (create waypoint from the map).
- [Aurora v3.2.0 Patch Notes](https://aurora4x.com/t/aurora-v3-2-0-patch-notes-november-5th-2026/1302) ("Game Saved" event).
- [Aurora 4x Documentation Archive: User Interface](https://aurora4x-docs.vercel.app/current/user-interface.md) and [Fleet Movement](https://aurora4x-docs.vercel.app/current/fleet-movement.md) (the game author's posts by topic): hotkeys, automatic turns, sub-pulses, shortened steps near hostile contacts.
- [Aurora v1.0 Launch Documentation and v1.11 Patch Notes](https://aurora4x.com/c/patch-notes/6) (saving and backups, hotkeys, waypoints).
- Forum answers by the game's author on short increments caused by active fire controls: [aurora4x.com/t/188](https://aurora4x.com/t/188), [aurora4x.com/t/1091](https://aurora4x.com/t/1091) (version 2.7.1).
- [7w1 tutorial, part 1](https://7w1.github.io/posts/tutorial1/) (time controls, automatic turns; older version).

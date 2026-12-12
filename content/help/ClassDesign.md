---
window: ClassDesign
title: Class Design
opened_from: "Toolbar of the main window, icon 6 (ship in a circle); hotkey F5"
level: core
related: [CreateProject, Economics, FleetWindow, TechnologyView, MissileDesign]
---

## Summary
Here you design ship classes by putting components together, and read the full summary of a design: size, speed, range, cost, maintenance and warnings. Every ship in the game belongs to a class designed here.

## When you need it
On the first day, to design survey ships, freighters and colony ships. Later, whenever new technology allows a better ship, and when you want to check or refit existing classes.

## Layout
- **Class list** (left, [[ClassDesign/tvClassList]]): your classes. The checkboxes below it show obsolete classes ([[ClassDesign/chkShowObsoleteClasses]]), civilian classes ([[ClassDesign/chkShowCivilian]]) and group the list by hull category ([[ClassDesign/chkHullCategory]]).
- **Component tree** (left of centre): components grouped by type, for example Essential Systems, Propulsion, Sensor Systems, Transport and Logistics. [[ClassDesign/rdoRace]] shows the components you can add; [[ClassDesign/rdoClass]] shows the components already in the class. Below the tree: [[ClassDesign/chkObsoleteComp]] shows obsolete components, [[ClassDesign/chkPrototypes]] shows prototypes, and the numbers 1, 5, 20, 100 choose how many you add or remove with one double-click.
- **Top bar of the design:** the hull type drop-down ([[ClassDesign/cboHullDescription]]), [[ClassDesign/label4]] (Armour Rating), [[ClassDesign/label6]] (Deployment Time), [[ClassDesign/label25]] (Build Time), [[ClassDesign/label26]] (Load Time) and [[ClassDesign/label5]] (Exact Size).
- **Class summary** (centre, [[ClassDesign/txtSummary]]): the full text description of the design. It updates after every change. See "Reading the class summary" below.
- **Selected component** (below the summary): details of the component you clicked.
- **Role flags** (right): [[ClassDesign/chkCollier]], [[ClassDesign/chkSupplyShip]], [[ClassDesign/chkTanker]], [[ClassDesign/chkSeniorCO]], [[ClassDesign/chkConscript]], [[ClassDesign/chkNoArmour]], [[ClassDesign/chkObsolete]], [[ClassDesign/chkNoOfficers]].
- **Buttons** (bottom): described in "Key actions".

Press [[ClassDesign/cmdSuperWide]] (Wide View) on a large screen. It shows the component list, the class components and the summary side by side.

## Tabs

### [[ClassDesign/ClassDesignTab]] Class Design
The main tab, described in "Layout" above. You design here.

### [[ClassDesign/ShipsInClass]] Ships in Class
Every ship of the selected class ([[ClassDesign/lstvShips]]): fleet, system, fuel, supplies, ammunition, maintenance clock and crew clock. Sort buttons above the list change the order. Use it to find ships that need an overhaul or fuel.

### [[ClassDesign/ComponentsTab]] Components
A table of the components of the class ([[ClassDesign/lstvComponents]]) with amount, size, cost, crew, hits to kill and the minerals of the whole design. Use it to see which minerals a class needs before you order many of them.

### [[ClassDesign/OrdnanceFightres]] Ordnance & Fighters
What the class carries when it is built or reloaded: missiles in its magazines ([[ClassDesign/lstvOrdnance]]), small craft in its hangars ([[ClassDesign/lstvFighters]]), and ground formation templates for its troop bays ([[ClassDesign/lstvTemplate]]). Remaining capacity is shown in [[ClassDesign/lblOrdnanceCapacity]], [[ClassDesign/lblHangarCapacity]] and [[ClassDesign/lblTroopCapacity]].

For carriers: the small craft that a class carries in its hangars are its parasites. [[ClassDesign/chkLargerParasites]] also lists larger classes that still fit in the hangar. With [[ClassDesign/chkIncludeParasites]] and [[ClassDesign/chkIncludeGround]] ticked, an instant build also creates the assigned parasites in a squadron and loads the assigned ground formations.

### [[ClassDesign/tabSeries]] Ordnance Series
Groups of missiles that replace each other, so that ships load the newest missile of a series automatically.

### [[ClassDesign/tabPage4]] Priorities / Misc
Settings of the class and the instant build function.
- Priorities for maintenance, resupply, refuelling and commanders ([[ClassDesign/label1]], [[ClassDesign/label8]], [[ClassDesign/label15]], [[ClassDesign/label16]]). Priority 1 is the highest.
- Minimum fuel and minimum supplies ([[ClassDesign/label17]], [[ClassDesign/label7]]) used by tankers and supply ships.
- **Instant build:** set [[ClassDesign/label3]] (Number of Ships to Build), choose the destination with [[ClassDesign/rdoFleetIB]] or [[ClassDesign/rdoIBAdmin]], and press [[ClassDesign/cmdInstantBuild]]. It uses {{Instant Build Points}} ([[ClassDesign/label2]]).
- Naming: [[ClassDesign/label11]] (theme), [[ClassDesign/lblPrefix]] and [[ClassDesign/label12]] (suffix), [[ClassDesign/chkRandomName]].

### [[ClassDesign/tabPage1]] Class Templates
Saved designs that you can reuse. [[ClassDesign/cmdExportClass]] (Create Template) saves the current class as a template; [[ClassDesign/cmdDeleteTemplate]] and [[ClassDesign/cmdRenameTemplate]] manage them.

Pick a template in [[ClassDesign/tvTemplateList]] to see its summary ([[ClassDesign/txtClassTemplate]]), its components ([[ClassDesign/lstvTemplateComponents]]) and the technology it needs ([[ClassDesign/lstvTemplateTech]]). [[ClassDesign/cmdCreateClass]] makes a class from it: the game researches the missing technology with your instant research points ([[ClassDesign/lblStartingTechPoints]]) and designs the components. With [[ClassDesign/rdoAvailableTech]] it uses the technology you already have instead, taking a lower level where needed. Templates are shared by every game in the same installation.

### [[ClassDesign/tabPage2]] Glossary
Explains the abbreviations in the class summary. Open it whenever a number in the summary is unclear.

## Key actions
1. **Create a class:** press [[ClassDesign/cmdNew]]. Rename it with [[ClassDesign/cmdRename]] or [[ClassDesign/cmdSelectName]]. Choose a hull type in the drop-down at the top (it only sets the name prefix).
2. **Add components:** keep [[ClassDesign/rdoRace]] selected, open a group in the tree and double-click a component. Choose 5 or 20 below the tree to add several at once.
3. **Remove components:** select [[ClassDesign/rdoClass]] and double-click the component.
4. **Set deployment time:** enter months in [[ClassDesign/label6]]. The game adds crew quarters for it.
5. **Copy a class to make a new version:** [[ClassDesign/cmdCopy]].
6. **Design a missing component:** [[ClassDesign/cmdDesignTech]] opens [[CreateProject]]. After you research it, press [[ClassDesign/cmdRefreshTech]] to see it in the tree.
7. **Lock the design:** [[ClassDesign/cmdLock]]. A class is also locked automatically when the first ship is built. See {{Locked Design}}.
8. **Build the first ships at once:** use the instant build on [[ClassDesign/tabPage4]].

### Designing with prototypes
1. In [[CreateProject]], press [[CreateProject/cmdPrototype]] instead of Create. The component appears in this window at once.
2. Tick [[ClassDesign/chkPrototypes]] to see prototypes. They are shown in cyan.
3. Build the class with them and adjust until the summary is right.
4. Turn each prototype into a research project ([[ClassDesign/cmdResearch]]) and research them all.
5. A shipyard can be tooled for the class only after every prototype is researched.

### Reading the class summary
- **First line:** size in tons, crew, cost in {{Build Points}}, cross-section, {{Thermal Signature}} and {{EM Signature}}.
- **Speed, armour and shields:** speed in km/s, armour depth and width, hits to kill.
- **Maintenance line** (military ships): "Maint Life" is the {{Maintenance Life}} in years; "MSP" is the supplies on board; "1YR" and "5YR" are the supplies expected to be used; "Max Repair" is the cost of the most expensive single repair.
- **Fuel and range:** fuel capacity and range at full speed.
- **Deployment and crew:** intended {{Deployment Time}} and the crew quarters efficiency.
- **Components:** one line per component with its performance.
- **Last lines:** whether the class counts as military or commercial for maintenance, and warnings about missing parts.

## Beginner tips
- Read the warnings at the end of the summary before you build. The game tells you about a missing bridge, crew quarters, fuel or cargo shuttles.
- On military ships keep "Maint Life" longer than the deployment time, and "MSP" larger than "Max Repair" and larger than "5YR". Add {{Engineering Spaces}} or maintenance storage bays if not.
- A ship is commercial only if every component on it is commercial. One survey sensor, weapon or military engine makes the whole ship military.
- A freighter or colony ship needs a {{Cargo Shuttle Bay}} to load and unload at colonies without a spaceport or cargo shuttle station.
- Check the size against your shipyards. A shipyard cannot build a class larger than its capacity.
- Tankers need the [[ClassDesign/chkTanker]] flag and at least one refuelling system. The role flags ([[ClassDesign/chkTanker]], [[ClassDesign/chkCollier]], [[ClassDesign/chkSupplyShip]]) decide which transfer orders the ships get; if an order is missing in [[FleetWindow]], check the flags first.
- Use [[ClassDesign/chkNoArmour]] for stations that never fight.
- A few cargo shuttle bays shorten loading a lot; after one or two more, each extra bay helps less.
- A 3.3 warship tutorial uses these starting points for a 5,000 ton patrol ship: about one third of the tonnage for engines, three months of deployment for a ship based at home, and maintenance supplies of about twice "Max Repair".
- Read the hit chance of each weapon in the summary, not only the maximum range. A weapon rarely hits at the edge of its range.
- The tab [[ClassDesign/tabPage2]] explains every abbreviation of the summary.

## Common mistakes
- Changing a class after ships were built. It is locked; copy it and refit instead.
- A military ship with no maintenance supplies. It fails quickly and some automatic orders loop forever.
- A survey ship designed as if it were commercial, then ordered in a commercial shipyard.
- A warship with only one engine or one fire control. One hit disables it.
- A fire control with a shorter range than its weapons.
- Forgetting to refresh after researching a new component ([[ClassDesign/cmdRefreshTech]]).

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`) and a screenshot of the Class Design window.
- Game database of version 3.3.1 (component sizes, military flags).
- [Babby's First Warship](https://aurora4x.com/t/babbys-first-warship-a-walkthrough-of-military-ship-design-for-new-players/1310) (version 3.x).
- [Aurora v1.0 Launch Documentation](https://aurora4x.com/c/patch-notes/6) (prototypes, component summary).
- [Aurora v2.6.0 Patch Notes](https://aurora4x.com/t/aurora-v2-6-0-patch-notes-september-6th-2025/23) (component groups, hull categories, crew quarters design).
- [Aurora v2.7.0 Patch Notes](https://aurora4x.com/t/aurora-v2-7-0-patch-notes-october-30th-2025/48) (warning for missing cargo shuttles).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (cyan prototypes, Narrow Text, summary image, Ordnance Series, class main function).
- [7w1 tutorial, part 4](https://7w1.github.io/posts/tutorial4/) (first survey ship; older version).
- Defran Strategy, ["Getting to Grips with the Interface"](https://www.youtube.com/watch?v=nZrAUxSk_NE) and ["How to Design a Basic Warship"](https://www.youtube.com/watch?v=tw-fmDf4cCQ) (version 3.3; notes from subtitles).

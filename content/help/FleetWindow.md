---
window: FleetWindow
title: Naval Organization
opened_from: "Toolbar of the main window, icon 8 (anchor); hotkey F4; also from the right-click menu of a fleet on the map"
level: core
related: [TacticalMap, ClassDesign, Economics, CommandersWindow]
---

## Summary
Here you organise your ships into fleets and admin commands and give them orders: where to go, what to do there, what to do automatically, and how to fight. Every ship is controlled from this window.

## When you need it
As soon as you have ships. Every new ship arrives without orders, and survey ships, freighters and tankers all get their work here.

## Layout
- **Tree** (left): your top {{Naval Admin Command}}, the admin commands under it, their {{Fleet}}s, {{Sub-Fleet}}s and ships. Shipping lines of civilians are shown too when [[FleetWindow/chkIncludeCivilians]] is ticked.
- **Tree options** (below the tree): [[FleetWindow/chkSelectOnMap]] selects the fleet on the main map, [[FleetWindow/chkShowJD]] marks jump-capable fleets, [[FleetWindow/chkOverhauls]] marks fleets in overhaul, [[FleetWindow/chkOrders]] marks fleets with orders, [[FleetWindow/chkFleetSystemBody]] shows the body where the fleet is.
- **Buttons** (bottom row): they change with the selection. With a fleet selected: [[FleetWindow/cmdCreateSubFleet]], [[FleetWindow/cmdSetSpeed]], [[FleetWindow/cmdAutoFleetFC]], [[FleetWindow/cmdRename]], [[FleetWindow/cmdDetach]], [[FleetWindow/cmdActive2]] (active sensors), [[FleetWindow/cmdFleetShields]] (raise or lower shields), [[FleetWindow/cmdDetachEscorts]], [[FleetWindow/cmdRecallEscorts]], [[FleetWindow/cmdAwardMedal]], [[FleetWindow/cmdNavalOOB]], [[FleetWindow/cmdRefresh]], [[FleetWindow/cmdDelete]], [[FleetWindow/cmdCollapseAll]]. With an admin command selected: [[FleetWindow/cmdCreateFleet]], [[FleetWindow/cmdRename]], [[FleetWindow/cmdAwardMedal]], [[FleetWindow/cmdNavalOOB]], [[FleetWindow/cmdRefresh]], [[FleetWindow/cmdDelete]], [[FleetWindow/cmdCollapseAll]], [[FleetWindow/cmdCopyAdmin]].
- **Tabs** (right): they change with what you select in the tree. A fleet shows the fleet tabs, a ship shows the ship tabs, an admin command shows the admin command tab.

Drag a ship from one fleet to another to move it. Both fleets must be at the same place. Hold Shift when you drop a fleet on another fleet to make it a sub-fleet.

## Tabs

### [[FleetWindow/tabFleet]] Fleet
The selected fleet: location ([[FleetWindow/lblLocation]]), commander ([[FleetWindow/lblCommander]]), speed and range ([[FleetWindow/lblFleetData]]), cargo and troop capacity ([[FleetWindow/lblCapacity]]) and a summary of its classes ([[FleetWindow/lblClassSummary]]). The sub-tabs below are the main working area of the window.

### [[FleetWindow/tabShipList]] Ship List
The ships of the fleet with their status. Select several ships to see a summary line for them. Double-click a ship to select it in the tree.

### [[FleetWindow/tabOrders]] Movement Orders
The order list of the fleet. Orders run from top to bottom; the fleet starts the next one when the current one is complete.

**To add an order:**
1. Choose how destinations are listed: [[FleetWindow/rdoSL]] (places in the current system), [[FleetWindow/rdoARSystem]] (other systems; the game adds all jumps by itself) or [[FleetWindow/rdoOrderTemplates]] (saved order lists).
2. Filter the destination list with the checkboxes for planets, moons, asteroids, comets, survey locations, waypoints, fleets and so on, for example [[FleetWindow/chkPlanet]], [[FleetWindow/chkMoon]], [[FleetWindow/chkAst]], [[FleetWindow/chkLocation]]. [[FleetWindow/chkExcSurveyed]] hides bodies already surveyed.
3. Select the destination.
4. Select the action in the middle list ([[FleetWindow/lstvActions]]), for example "Move to Location", "Load Installation", "Unload Colonists", "Geological Survey" or "Refuel from Colony". The list shows only actions possible at that destination.
5. If the action needs an item, select it in the right list, for example the installation type to load. Set the quantity if needed ([[FleetWindow/lblMaxItems]], [[FleetWindow/lblMinAvailable]]).
6. Press [[FleetWindow/cmdAddMove]] below the lists.

The total time and distance of the orders are shown in the fleet summary at the top.

Details worth knowing:
- In a load order, the number shown next to an installation type is the number of standard cargo holds that one installation needs, not how many are available.
- Use [[FleetWindow/lblMaxItems]] to limit each item type when you carry a mixed load; otherwise the first type fills the whole hold.
- [[FleetWindow/lblOrderDelay]] is entered in seconds. A tanker or collection route can wait at the pickup point this way, for example a year of fuel production before it returns.
- If the destination list lacks what you need, tick the matching filter, for example [[FleetWindow/chkFleets]] to target another fleet.
- A refuel order inside a cycling list repeats every cycle, even when the tanks are full.
- Before you set up a long regular route, send one fleet on a trial run and note how long the round trip takes.

The buttons below the lists: [[FleetWindow/cmdRemoveLastOrder]] and [[FleetWindow/cmdRemoveAll]] delete orders; [[FleetWindow/cmdRepeat]] copies the whole list the number of times in the box next to it; [[FleetWindow/cmdSaveTemplate]] and [[FleetWindow/cmdDeleteTemplate]] save or delete the order list as a template; [[FleetWindow/cmdCreateFleetWaypoint]] places a fleet waypoint. With [[FleetWindow/chkDefaultActions]] ticked, a double-click on a destination adds its usual action at once.

**Options for the order list:**
- [[FleetWindow/chkCycle]] repeats the whole list forever. See {{Cycle Moves}}.
- [[FleetWindow/chkLoadSubUnits]] loads all parts of a ground formation.
- [[FleetWindow/lblOrderDelay]] waits before starting an order; [[FleetWindow/lblMinDistance]] and [[FleetWindow/lblOrbDistance]] keep a distance from the target.
- [[FleetWindow/chkAssumeJumpCapable]] plans routes as if the fleet can jump through any jump point. Use it only if the fleet really has a jump drive.
- [[FleetWindow/chkDanger]] and [[FleetWindow/chkExcludeAlien]] avoid dangerous systems and systems controlled by other races.
- [[FleetWindow/rdoNoLagrange]], [[FleetWindow/rdoPlottedLP]] and [[FleetWindow/rdoDynamicLP]] decide whether the route may use {{Lagrange Point}}s. "Plotted LP" is a good default.

### [[FleetWindow/tabStandingOrders]] Standing Orders
Automatic behaviour. {{Standing Orders}} run when the order list is empty; {{Conditional Orders}} run when a condition becomes true.

The tab has four areas: the **order tree** on the left ([[FleetWindow/tvStandingOrders]]), grouped into Survey, Logistics, MoveTo and Load and Unload; the **condition list** in the middle, for example "Fuel: 50% or Less", "MSP: 30% or Less" or "Deployment Exceeded"; the **template list** below the conditions ([[FleetWindow/lstvStandingOrderTemplates]]); and the fleet's **current orders** on the right ([[FleetWindow/lstvStandingOrdersList]]), standing orders above conditional orders.

**To add a standing order:** select it in the order tree and press **Add Standing**. New orders go to the bottom of the list; the top order has the highest priority.

**To add a conditional order:** select an order in the tree and a condition in the middle list, and press **Add Conditional**.

**To change the list:** select an order on the right and use **Move Up**, **Move Down**, **Delete Order** or **Delete All**. **Create Template** saves all orders of the fleet under a name; select a template and press **Load Template** to give the same orders to another fleet; **Delete Template** removes it. (These buttons are not in the windows inventory.)

A setup used for survey ships in a 3.3 tutorial: standing orders "SV: Five System Bodies", then "SV: Survey Location"; conditional order "LG: Replenish at Colony" when "Fuel: 50% or Less".

Order names start with a group code: SV for survey, MV for movement, LD and UL for load and unload, LG for logistics. An "(S)" after the name limits the order to the current system. "Replenish" means fuel, maintenance supplies and missiles together. For survey ships, use for example "SV: Five System Bodies" for geological survey and "SV: Three Locations" or "MV: Gravsurvey System" for gravitational survey.

Useful options:
- [[FleetWindow/chkSetFWP]] places a fleet waypoint where the condition triggered, so that the fleet can come back to that point after refuelling. Combine it with the standing order "MV: Fleet Waypoint" at the top of the list.
- [[FleetWindow/chkIgnoreSO]] and [[FleetWindow/chkIgnoreCO]] switch the automatic orders off for a while without deleting them.
- [[FleetWindow/chkDetachedStanding]] and [[FleetWindow/chkDetachedConditional]] copy the orders to ships that you detach from the fleet.
- [[FleetWindow/label11]] limits how far geological survey orders may send the fleet.

The game checks these orders on every time step longer than one minute.

### [[FleetWindow/tabFormation]] Formation Orders
Positions of fleets that escort another fleet. You need this only with escorts.

### [[FleetWindow/tabCargo]] Transported Items
What the fleet carries: installations, minerals, colonists, components, ground units.

### [[FleetWindow/tabFleetHistory]] History
A log of what the fleet did.

### [[FleetWindow/tabFleetMisc]] Miscellaneous
Other fleet settings, for example [[FleetWindow/chkMaxSpeed]] and [[FleetWindow/chkSensorDisplay]] / [[FleetWindow/chkWeaponDisplay]] to draw the fleet's ranges on the main map.

### [[FleetWindow/tabShipDisplay]] Ship Overview
The selected ship: class, commander, fuel, supplies, crew, maintenance clock. Its sub-tabs are listed below.

### [[FleetWindow/tabPage1]] Ship Design Display
The class summary of the ship, as in [[ClassDesign]].

### [[FleetWindow/tabPage2]] Class Design Display
The class summary of the ship's class [UNVERIFIED: difference from the previous tab].

### [[FleetWindow/tabArmour]] Armour Status
Which armour boxes of the ship are damaged.

### [[FleetWindow/tabPage6]] Damage Control
Damaged components and the repair queue. [[FleetWindow/chkAutoDC]] lets the crew choose the order of repairs.

### [[FleetWindow/tabShipCargo]] Transported Items
What this ship carries.

### [[FleetWindow/tabPage8]] History
A log of what this ship did.

### [[FleetWindow/tabMiscellaneous]] Miscellaneous
Other ship settings, for example [[FleetWindow/label1]] (maximum active sensor resolution) and [[FleetWindow/ckhTarget]].

### [[FleetWindow/tabCombat]] Ship Combat
Weapons and fire controls. A weapon shoots only if it is assigned to a {{Fire Control}} and the fire control has a target.

1. Assign weapons to fire controls: [[FleetWindow/cmdAutoAssign]], or drag weapons onto a fire control. [[FleetWindow/chkDragAll]] and [[FleetWindow/chkDragNum]] drag several at once.
2. Give the fire control a target: drag a contact onto it, or use [[FleetWindow/cmdAutoTargetBFC]] and [[FleetWindow/cmdAutoTargetMFC]].
3. Open fire: [[FleetWindow/cmdOpenFire]] for one fire control, [[FleetWindow/cmOpenFireFleet]] for the whole fleet.
4. Stop: [[FleetWindow/cmdCeaseFireFleet]].

[[FleetWindow/cmdFleetFireAtWill]] lets the fleet choose hostile targets by itself.

For anti-missile missiles, set how many missiles fire at each incoming missile on this tab; the game fires another if the first misses. Set up the ship once, then copy the setup to the fleet or the class.

**Checklist before a fight** (from the Aurora wiki, valid for all versions):
- At least one active sensor with resolution 50–150 to find ships, and one with resolution 1 to find missiles.
- Active sensors switched on (**Active On** at the bottom of the window). They start switched off. All active sensors of a ship switch together.
- A fire control of the right type on each ship: direct fire for guns, missile for launchers.
- Reactors for direct fire weapons (Gauss cannons need none), magazines for launchers.
- Shields raised in time: they start empty, charge slowly, and make the ship easier to see.
- Short time steps, under one minute, while missiles may be in flight.

### [[FleetWindow/tabSalvos]] Missile Salvos
Missiles that the fleet has fired and are still flying ([[FleetWindow/lstvSalvos]]).

### [[FleetWindow/tabOrdnanceTemplate]] OrdnanceTemplate
The missiles this ship should carry [UNVERIFIED].

### [[FleetWindow/tabAdminCommand]] Admin Command
The selected admin command: type, commander and bonuses. The table [[FleetWindow/lstvNACTypes]] lists the types (Naval, Survey, Patrol, Logistics, Training, Industrial, General) and the bonuses each gives.

The tab shows the systems within the command's range (its home colony and the number of {{Naval Headquarters}} there decide the range), the colonies where it can be based, and the bonus settings for its commander ([[FleetWindow/label39]], [[FleetWindow/label36]], [[FleetWindow/label40]], [[FleetWindow/label9]]).

To create one: select the parent command in the tree, choose the type in [[FleetWindow/lstvNACTypes]] and the host colony, and press [[FleetWindow/cmdCreateAdmin]]. Then drag fleets into it. [[FleetWindow/cmdUpdateAdmin]] changes the type or colony of an existing command.

To create an empty fleet: select an admin command in the tree and press [[FleetWindow/cmdCreateFleet]].

[[FleetWindow/cmdSelectGovernor]] assigns a commander by hand; [[FleetWindow/chkAutoAssign]] lets the game assign one. A command needs a {{Naval Headquarters}} at its colony, and its bonuses reach only fleets within its range.

### [[FleetWindow/tabLogistics]] Logistics Report
Fuel, supplies, ammunition and deployment of every ship in the selected command or fleet ([[FleetWindow/lstvLogisticsReport]]). Check it before a long trip and once a year.

### [[FleetWindow/tabFuel]] Detailed Fuel Report
Fuel, capacity, efficiency and range of each ship ([[FleetWindow/lstvFuel]]).

### [[FleetWindow/tabPage5]] Repair / Crew Report
Damage, repair cost and crew of each ship ([[FleetWindow/lstvRepair]]).

### [[FleetWindow/tabShippingLine]] Shipping Line
The selected civilian {{Shipping Line}}: its ships and money.

### [[FleetWindow/tabOOB]] OOB by System
Your ships listed by star system.

### [[FleetWindow/tabPage3]] Combat Ratings
Experience of each ship: service time, kills, distance travelled ([[FleetWindow/lstvCombatRating]]).

## Key actions
1. **Send a fleet somewhere:** [[FleetWindow/tabOrders]], select destination and action, add the order.
2. **Set up a survey ship:** [[FleetWindow/tabStandingOrders]], add a survey order and a conditional refuel order.
3. **Make a transport route:** add load and unload orders, then tick [[FleetWindow/chkCycle]].
4. **Split a fleet:** select a ship and press [[FleetWindow/cmdDetach]]; the ship becomes a fleet of its own. Or drag the ship into another fleet at the same place.
5. **Create an empty fleet:** select an admin command and press [[FleetWindow/cmdCreateFleet]], then drag ships into it.
6. **Create an admin command:** [[FleetWindow/tabAdminCommand]], choose the type, [[FleetWindow/cmdCreateAdmin]].
7. **Get ready to fight:** [[FleetWindow/tabCombat]], [[FleetWindow/cmdAutoAssign]].
8. **Run a fuel route:** for a tanker, add "Refuel from Stationary Tankers" at the harvester fleet with an order delay, then "Transfer Fuel to Colony" at the destination, and tick [[FleetWindow/chkCycle]]. A separate supply ship route is needed for maintenance supplies; fuel deliveries do not bring them.

## Beginner tips
- New ships arrive in the fleet chosen in the shipyard task, without orders. Check this window after every "ship construction" event.
- Put each survey ship in its own fleet. Two ships in one fleet survey the same targets.
- A good survey setup: standing order "MV: Fleet Waypoint" first, then the survey order, then a conditional refuel order with [[FleetWindow/chkSetFWP]]. The ship refuels and returns to work by itself.
- Clear survey orders when a system is finished. Otherwise the fleet reports "orders not possible" on every time step.
- Read the tooltips of the actions; the list of possible actions depends on the destination and on what the ships carry.

## Common mistakes
- Moving a ship to a fleet that is in another place. Ships can only join fleets at the same location.
- Ordering a freighter to unload at a colony without a spaceport or cargo shuttle station when the freighter has no cargo shuttle bay.
- Assuming that a fleet can jump. Without a jump drive or a stabilised jump point, the move order fails.
- Leaving fire controls set to fire after a fight. Time then advances only in tiny steps. Use [[TacticalMap/cmdCeaseFireAll]] on the main window.
- A military ship with no maintenance supplies and a conditional order to resupply: the order repeats forever.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`) and a screenshot of the Naval Organization window.
- Game database of version 3.3.1 (names of movement actions, standing orders and admin command types).
- [Aurora v1.0 Launch Documentation](https://aurora4x.com/c/patch-notes/6) (tree, drag and drop, order templates, autoroute).
- [Aurora v2.6.0 Patch Notes](https://aurora4x.com/t/aurora-v2-6-0-patch-notes-september-6th-2025/23) (new standing and conditional orders, fleet waypoints, sub-fleets).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (Lagrange point modes, ship selection summary).
- [Aurora v3.3.1 Patch Notes](https://aurora4x.com/t/aurora-v3-3-1-patch-notes-november-14th-2026/1386) (standing orders respect "Assume Jump-Capable").
- Forum questions on standing orders and combat: [aurora4x.com/t/976](https://aurora4x.com/t/976), [aurora4x.com/t/1218](https://aurora4x.com/t/1218), [aurora4x.com/t/1091](https://aurora4x.com/t/1091) (version 2.7.1).
- [7w1 tutorial, part 5](https://7w1.github.io/posts/tutorial5/) (movement orders; older version).
- [Aurora wiki: Combat Overview](https://www.aurora4x.net/wiki/index.php/Combat_Overview) (checklist before a fight; C# and VB6).
- Defran Strategy, ["Naval Organisation Overview"](https://www.youtube.com/watch?v=XWQpyi6WZ9k) (version 3.3): fleets, orders, templates; the Admin Command tab and the Create Fleet button read from a full-resolution frame at 02:48.
- Defran Strategy, ["How to Do Logistics"](https://www.youtube.com/watch?v=9USnvc88DKg) (version 3.3): load orders, order delay, tanker routes.
- Defran Strategy, "Aurora 4x Uncut: New Game" [episode 2](https://www.youtube.com/watch?v=ZNEp4RMH_Hw) (22:10, Movement Orders tab) and [episode 5](https://www.youtube.com/watch?v=qOgxTYrY6Nw) (17:55, Standing Orders tab), version 3.2–3.3: button labels read from full-resolution frames.

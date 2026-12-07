---
window: Economics
title: Economics
opened_from: "Toolbar of the main window, icons 1-5 (Summary, Industry, Mining, Research, Wealth); hotkey F2, and Ctrl+F4 to Ctrl+F7 for Industry, Research, Mining and Wealth"
level: core
related: [ClassDesign, CreateProject, FleetWindow, SystemView, CommandersWindow, GroundUnitDesign]
---

## Summary
This is where you run your colonies. Research, construction, mining, shipyards, ground force training, money, governors and terraforming are all controlled from the tabs of this window.

## When you need it
Every session, many times. Open it after every event about research, construction or shipyards, because each such event usually means that something is now idle.

## Layout
- **Race selector** (top left): your empire. Leave it as it is.
- **Colony list** (left, [[Economics/tvPopList]]): your colonies grouped by star system, with their population in millions. Most tabs show the colony that is selected here.
- **List filters** (below the colony list): [[Economics/chkShowSystemBody]] shows the body type, [[Economics/chkShowStars]] shows the star, [[Economics/chkHideCMC]] hides {{Civilian Mining Colony}} entries, [[Economics/chkByFunction]] groups colonies by their role, [[Economics/chkLogistics]] shows logistics colonies.
- **Tabs** (top right): one tab for each part of the colony, plus tabs for the whole empire. They are described below in the order a new player needs them.

The title bar shows the current date and your {{Wealth}}.

## Tabs

### [[Economics/tabSummary]] Summary
A full report on the selected colony: people, workers, environment, installations and stockpiles.

The left table ([[Economics/lstvPopSummary]]) shows the {{Colony Cost}}, population, capacity, growth rate and how the {{Workers}} are split between jobs. Check "Available Workers": if it is negative, some installations work slower.

The middle table ([[Economics/lstvPopSummary2]]) lists every {{Installation}} with its amount and capacity. The right table ([[Economics/lstvPopSummary3]]) shows stockpiles of minerals, fuel and {{Maintenance Supply Points}}, and what services the colony can give to ships: refuelling, cargo handling, ordnance transfer.

[[Economics/cmdPopAsText]] and [[Economics/cmdAllPopAsText]] copy the report as text, for notes or for asking other players.

### [[Economics/tabIndustry]] Industry
Your {{Construction Factory}} output is spent here. The construction capacity at the top shows how many {{Build Points}} the colony produces per year.

To build something:
1. Choose the kind of project in the drop-down list above the item list ([[Economics/cboConstructionType]]). "Construction" builds installations.
2. Select an item in the list ([[Economics/lstPI]]).
3. Check the minerals in [[Economics/lstvMinerals]] below the list. "Required" is for one item, "Available" is in the colony stockpile.
4. Enter the number in [[Economics/label3]] and the share of factory capacity in [[Economics/label5]].
5. Press [[Economics/cmdCreate]].

Running projects appear in [[Economics/lstvConstruction]] with their completion date. [[Economics/cmdModify]] changes amount or percentage, [[Economics/cmdCancel]] removes a project, [[Economics/cmdPause]] pauses it. [[Economics/cmdUpQueue]] and [[Economics/cmdDownQueue]] change the order.

Projects with a percentage run at the same time. If the percentages add up to less than 100, part of your industry does nothing.

The panels at the bottom control three continuous activities.

Fuel refineries turn {{Sorium}} into fuel ([[Economics/cmdRefinery]] stops or starts them). Maintenance facilities make supplies ([[Economics/cmdMaintenance]]). Genetic modification centres change species ([[Economics/cmdGMC]]).

Other project types in the drop-down build ship components, missiles, ships of 1,000 tons or less, and space stations. Since version 3.0 you can also develop one designed component here without research facilities (an engineering project), and since 3.1 one ground unit class (a ground unit project). [[Economics/chkUseComponentsIndustry]] uses components from the stockpile instead of building them again.

### [[Economics/tabMining]] Mining
What the colony mines, what it has in stock and what it uses.

The top table ([[Economics/lstvMining]]) has one row per mineral:
- **Quantity**: how much is left in the ground.
- **Accessibility**: how easy it is to mine, from 0.1 to 1.0. See {{Accessibility}}.
- **Production**: tons per year from all mines here.
- **Depletion (yrs)**: years until this deposit is empty at the current rate.
- **Stockpile**: tons in store at this colony.
- **SP + Production** and **Projected Usage**: what you will have and what you will use in the next year.
- **Reserve**: an amount that freighters will not take away. With [[Economics/chkReserve]] ticked, double-click a row to set it.

The middle table ([[Economics/lstvUsage]]) shows what used each mineral last year: construction, ordnance, light naval, shipyard tasks, shipyard changes, refineries, ground training, maintenance.

The bottom table ([[Economics/lstvMines]]) shows the number of {{Mine}} and {{Automated Mine}} installations and every modifier of their output.

[[Economics/label17]] (Mass Driver Destination) sends this colony's minerals to another colony in the same system with a {{Mass Driver}}. The destination needs a mass driver too.

In a new game, look at Depletion first. On Earth several minerals run out in about ten years. Plan other sources early.

### [[Economics/tabResearch]] Research
All research of your empire is started here. Each project needs a {{Scientist}} and a number of {{Research Facility}} installations at the selected colony.

To start a project:
1. Choose the research field in the drop-down list above the technologies ([[Economics/cboResearchFields]]), next to [[Economics/chkMatchOnly]]. The list of available technologies ([[Economics/lstvTechnology]]) shows name, cost and progress; the box below the lists describes the selected technology.
2. Select a technology.
3. Select a scientist in [[Economics/lstvScientists]]. With [[Economics/chkMatchOnly]] ticked, only scientists of the matching field are shown.
4. Enter the number of facilities in [[Economics/label18]]. The scientist's "Max Labs" is the upper limit.
5. Press [[Economics/cmdCreateResearch]].

Running projects are in [[Economics/lstvResearchProjects]] with the annual research points and completion date. [[Economics/label15]] shows how many facilities are still free.

To queue a technology behind a running project, select the project and the technology, and press [[Economics/cmdAddToQueue]]. When the project finishes, the scientist and facilities move to the next technology.

[[Economics/cmdInstant]] buys the selected technology at once with {{Instant Research Points}}. [[Economics/lblInstant]] shows how many are left.

A project marked "[N]" receives research facilities that become free elsewhere ([[Economics/cmdAssignNew]]). Mark one long project this way, so that free facilities never stand idle.

[[Economics/cmdDeleteTech]] removes a component design that you no longer want to research.

[[Economics/rdoPopProjects]] and [[Economics/rdoAllProjects]] switch between projects of this colony and of the whole empire. In the empire view, projects of other colonies are shown with "(E)" and cannot be changed here. [[Economics/rdoProjectOnlyView]] shows only the list of projects over the whole tab; [[Economics/rdoNormalView]] returns to the normal view.

If no scientist appears for a technology, you have no scientist of that field. Untick [[Economics/chkMatchOnly]] to use another scientist, or change a scientist's field in [[CommandersWindow]]. [[Economics/optProjectSelectAvail]] and [[Economics/optProjectSelectCompleted]] switch between technologies you can research and technologies you already have.

### [[Economics/tabShipyards]] Shipyards
Your {{Shipyard}} complexes at this colony and what they are doing.

The table ([[Economics/lstvShipyards]]) shows for each shipyard: type, number of slipways (SW), capacity in tons, the class it is tooled for, and its current activity. Types are N (naval), C (commercial), L (light naval, for ships of 1,000 tons or less, no retooling needed) and R (repair yard, repairs and scrapping only).

**Change a shipyard.** Select it, choose an activity ([[Economics/cboShipyardUpgrade]]) and press [[Economics/cmdSetActivity]]. The activities are:
- **Retool** for a class (choose the class next to the activity). A shipyard that has never been tooled is retooled at once and for free.
- **Add Slipway**: one more ship at a time.
- **Add capacity** in steps, or **Continual Capacity Upgrade** until the target in [[Economics/lblCT]] is reached.

The cost and completion date of the activity appear in [[Economics/txtShipyardUpgradeCost]] and [[Economics/txtShipyardUpgradeDate]]. [[Economics/cmdPauseActivity]] and [[Economics/cmdDeleteActivity]] pause or cancel it.

**Build a ship.** Select a shipyard that is tooled for a class. Choose the task type in [[Economics/lblTaskType]], the class in [[Economics/lblEligible]], and the fleet that receives the ship in [[Economics/lblFleet]].

Enter a name in [[Economics/label11]] or press [[Economics/cmdSelectNameTaskShip]]. Press [[Economics/cmdAddShipyardTask]]. The build cost and completion date are shown in [[Economics/label16]] and [[Economics/label14]].

Task types are Construction, Refit, Repair, Scrap and Auto-Refit. Each slipway works on one ship; press Create Task once for each free slipway, or enter a number in the small box next to the button to repeat the task (since version 3.0). New tasks are listed on [[Economics/tabSYTasks]], not here.

With [[Economics/chkAdminCommand]] ticked, the new ship goes to a naval admin command instead of a fleet. [[Economics/cmdDefaultFleet]] chooses the fleet that new ships of this shipyard join. [[Economics/chkUseComponents]] uses components from the stockpile.

[[Economics/cmdRefitDetails]] shows the cost of refitting from another class ([[Economics/lblRefitFrom]]).

A shipyard can build only the class it is tooled for, and classes that are very similar. It cannot build while it is changing. A class with unresearched prototypes cannot be tooled.

Naval shipyards need many more workers than commercial ones for the same capacity, so grow large shipyards as commercial ones and keep naval shipyards for warships.

### [[Economics/tabSYTasks]] SY Tasks
All running shipyard tasks: ship name, shipyard, progress, build rate and completion date ([[Economics/lstvShipyardTasks]]).

[[Economics/cmdPauseTask]] and [[Economics/cmdDeleteTask]] pause or cancel a task. [[Economics/rdoTaskDate]] and [[Economics/rdoTaskSize]] change the sort order.

A task stops if a mineral it needs is missing. If a task does not move, check the minerals of the colony.

### [[Economics/tabGovernor]] Governor / Misc
Who governs the colony, and colony settings.

[[Economics/label1]] shows the {{Governor}}. [[Economics/cmdSelectGovernor]] assigns one by hand.

[[Economics/rdoYes]] lets the game assign governors automatically, [[Economics/rdoNo]] keeps your choice, [[Economics/rdoNone]] marks the colony as not needing one. [[Economics/cmdAssignGovernors]] fills all empty governor posts at once.

[[Economics/lstvGovernor]] also lists the academy commandant, who improves the officers of the {{Military Academy}} here.

Useful settings on this tab:
- [[Economics/label47]] and [[Economics/label48]]: warning levels for fuel and maintenance supplies. You get an event when the stock falls below them.
- [[Economics/chkAutoRefuel]]: ships with automatic refuel orders may come here. Untick it for colonies with little fuel.
- [[Economics/chkRestricted]]: civilian ships may not visit this colony.
- [[Economics/cmdCapital]], [[Economics/cmdRenamePop]], [[Economics/cmdDeletePopulation]]: make the colony the capital, rename it, delete it.
- [[Economics/cmdToggleEmpty]]: keeps an empty colony instead of deleting it automatically.

### [[Economics/tabEnvironment]] Environment
The conditions on the body and how they compare with what your species needs. This is also where terraforming is set.

The fields on the left show gravity, temperature, atmosphere, pressure and water, each against the limits of your species. [[Economics/label38]] shows the resulting {{Colony Cost}}. Bodies on eccentric orbits show a cost for the nearest and farthest point of the orbit ([[Economics/label41]], [[Economics/label42]]).

The table [[Economics/lstvAtmosphere]] lists the gases of the atmosphere and the temperature factors.

**Terraforming.** Choose a gas ([[Economics/cboGas]]), tick [[Economics/chkAddGas]] to add it (or leave it clear to remove it), and set the maximum in [[Economics/label10]]. Terraforming installations or ships at this body then change the atmosphere slowly. See {{Terraforming}}.

How to choose the gas:
- The colony cost is set by the worst factor. Find it first; when you fix it, the next factor becomes the limit.
- Too cold: add Aestusium. Too hot: add Frigusium.
- No breathable air: for humans, oxygen must be between 0.1 and 0.3 atm and at most 30 percent of the atmosphere. Add nitrogen to lower the oxygen share.
- Too little water: humans need about 20 percent hydrosphere. Adding water vapour creates it; in a 3.3 tutorial 0.5 atm of water vapour gave 20 percent.
- Small bodies change much faster than large ones with the same terraforming capacity: the rate grows with Earth's surface area divided by the body's (Mars about 3.5 times, Luna about 14 times faster than Earth).
- A body with gravity below 0.1 g cannot hold an atmosphere and cannot be terraformed.
- Carbon dioxide is a dangerous gas for humans; remove it rather than adding to it.
- A thick atmosphere and oceans also soften the temperature swings of an eccentric orbit (since version 3.0).
- Terraforming installations need 125,000 workers each. On a colony with few people, use a station or ship with terraforming modules in orbit instead.

### [[Economics/tabInfrastructure]] Infrastructure
For every colony: population, the {{Infrastructure}} it needs, what it has, what is missing and what is extra ([[Economics/lstvInfrastructure]]).

Check this before you send colonists. A colony with missing infrastructure cannot grow, and on a hostile world people die.

### [[Economics/tabCivilian]] Civilian
How the colony works with civilian companies.

**Colonists.** [[Economics/rdoDestination]] asks civilian colony ships to bring people here. [[Economics/rdoSource]] lets them take people from here. [[Economics/rdoStable]] means neither, and becomes available when the colony has about ten million people. Civilian freight still comes to a stable colony; [[Economics/chkRestricted]] on [[Economics/tabGovernor]] keeps all civilian ships away.

**Contracts.** To have civilians move installations, add a supply at the colony that has them ([[Economics/cmdSupply]]) and a demand at the colony that needs them ([[Economics/cmdDemand]]). The lists [[Economics/lstvSupply]] and [[Economics/lstvDemand]] show what is open. See {{Civilian Contract}}.

**Civilian mining.** For a {{Civilian Mining Colony}}, choose [[Economics/rdoPurchase]] to buy its minerals or [[Economics/rdoTaxMinerals]] to tax it.

[[Economics/lstvTradeGoods]] shows the {{Trade Goods}} the colony makes and needs.

### [[Economics/tabWealth]] Wealth
Your income and spending ([[Economics/lstvIncome]], [[Economics/lstvExpenditure]]) and the balance over time ([[Economics/lstvWealthHistory]]).

[[Economics/label8]] is your annual wealth. If spending is larger than income for a long time, build Financial Centres or spend less. With negative wealth your whole economy slows down.

[[Economics/cmdEditTax]] changes the tax on shipping lines ([[Economics/label49]]).

### [[Economics/tabGUTraining]] Training
Training of ground formations by your Ground Force Construction Complexes.

Select a {{Formation Template}} in [[Economics/lstvTemplate]], enter a name, and press [[Economics/cmdAddGUTask]]. Running tasks are in [[Economics/lstvGroundUnitTraining]]. [[Economics/cmdUpQueueGround]] and [[Economics/cmdDownQueueGround]] change their order.

[[Economics/chkBuildReplacements]] lets the colony train replacement units for formations that lost soldiers.

Templates are made in [[GroundUnitDesign/tabTemplates]].

### [[Economics/tabStockpile]] GU / Stockpiles
What is stored at the colony apart from minerals: ship components, installations waiting to be loaded, and ground forces present.

[[Economics/cmdScrapInstallation]] and [[Economics/cmdScrapAll]] scrap stored items for part of their minerals.

### [[Economics/tabPOW]] POWs
Prisoners of war held by your empire, per colony ([[Economics/rdoPOWPop]]) or for the whole empire ([[Economics/rdoPOWEmpire]]). You will not need this tab until you fight.

### [[Economics/tabEmpireData]] Empire Data
Tabs that show your whole empire at once instead of one colony [UNVERIFIED: whether the tabs below are inside this tab].

### [[Economics/tabEmpireMining]] Empire Mining
Production and stockpiles of every mineral for every colony together ([[Economics/lstvEmpireMiningProduction]], [[Economics/lstvEmpireStockpiles]]). The "Change" column shows whether a stockpile grows or shrinks. Check this once a year.

### [[Economics/tabEmpireMineralData]] Mineral Data
How each mineral moved over the last month, three months, six months or year ([[Economics/rdoMinMonth]], [[Economics/rdoMin3Months]], [[Economics/rdoMin6Months]], [[Economics/rdoMinYear]]). "Net Inflow" below zero means you use more than you get.

### [[Economics/tabEmpireLogistics]] Empire Logistics
Fuel and maintenance for each colony ([[Economics/lstvEmpireLogistics]]). The radio buttons choose the value to show, for example [[Economics/rdoFMLT]] for fuel stock, [[Economics/rdoMCAP]] for maintenance capacity and [[Economics/rdoMTONS]] for the tonnage of ships being maintained. Use it to find colonies where a fleet can refuel and get supplies.

A colony can refuel ships only if it has a Refuelling Station (or a spaceport) and fuel in stock; a new station arrives empty. Ships are maintained only if the colony has enough Maintenance Facilities for the tonnage in orbit and a stock of maintenance supplies.

Colours warn you: an orange tonnage means more ships are in orbit than the maintenance facilities support; a red production value means production is switched off; an orange supply production means the colony makes fewer supplies than its ships use.

### [[Economics/tabEmpireCMC]] CMC Potential
For each system: how many civilian mining colonies are possible, active or blocked ([[Economics/lstvCMC]]), the largest population there, and what you earn from tax or pay for minerals. Civilians open these colonies themselves.

A body qualifies when it has at least 10,000 tons of Duranium at accessibility 0.7 or more, lies within 80 AU of its star, and its system has a colony of at least ten million people. The game checks for a new site now and then; the chance grows with your annual wealth. Use this tab to see where a large colony would make civilians start mining.

### [[Economics/tabEmpireConstruct]] Constructs
Special alien objects that your empire has found, and the research bonus they give when you study them ([[Economics/lstvConstructs]]). Empty in a new game.

## Key actions
1. **Keep factories busy:** [[Economics/tabIndustry]], select an item, set amount and percentage, [[Economics/cmdCreate]]. Make the percentages add up to 100.
2. **Keep research facilities busy:** [[Economics/tabResearch]], select technology and scientist, set facilities, [[Economics/cmdCreateResearch]], then queue the next one with [[Economics/cmdAddToQueue]].
3. **Build a ship:** [[Economics/tabShipyards]], select a tooled shipyard, choose task type, class and fleet, [[Economics/cmdAddShipyardTask]].
4. **Retool a shipyard:** [[Economics/tabShipyards]], select the shipyard, choose the retool activity and the class, [[Economics/cmdSetActivity]].
5. **Find a mineral problem early:** [[Economics/tabMining]], read Depletion and Projected Usage.
6. **Give a colony a governor:** [[Economics/tabGovernor]], [[Economics/cmdSelectGovernor]], or tick automatic assignment with [[Economics/rdoYes]].

## Beginner tips
- Most tabs show only the colony selected in the list on the left. If a tab looks empty, check which colony is selected.
- The economy updates about every five days ({{Construction Cycle}}). Short time steps will not show progress.
- A finished research or construction project leaves capacity idle until you act. Queue ahead.
- Maintenance facilities produce supplies all the time and use Duranium, Uridium and Gallicite for it. If you have a large stock of supplies and no fleet, you can stop them on [[Economics/tabIndustry]] to save minerals.
- Two hundred fuel refineries use about 4,000 tons of Sorium per year in the Example Game. Keep an eye on Sorium if you build more.

## Common mistakes
- Project percentages that add up to less than 100. Part of your industry is idle.
- Research facilities that are free but not assigned. Check [[Economics/label15]].
- Queueing many installations without checking minerals. The project stops when a mineral runs out.
- Building more research facilities than people can staff. Each one needs one million workers.
- Sending colonists to a colony that does not have enough infrastructure.
- Setting a mass driver destination where there is no mass driver to receive the packets.

## Sources
- Game database of version 3.3.1 (installation costs, workers, start-of-game state).
- Interface strings of version 3.3.1 (`lang\aurora.pot`) and screenshots of the Industry and Mining tabs.
- [Aurora v2.6.0 Patch Notes](https://aurora4x.com/t/aurora-v2-6-0-patch-notes-september-6th-2025/23) (mineral tracking, fuel and supply warnings, tax on shipping lines).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (Empire Logistics and CMC tabs, engineering projects, Environment tab).
- [Aurora v3.1.0 Patch Notes](https://aurora4x.com/t/aurora-v3-1-0-patch-notes-november-3rd-2026/1268) (ground unit projects).
- [Aurora v1.0 Launch Documentation](https://aurora4x.com/c/patch-notes/6) (shipyard activities, task types, workers).
- Forum questions on the Governor / Misc and Civilian tabs: [aurora4x.com/t/976](https://aurora4x.com/t/976), [aurora4x.com/t/1555](https://aurora4x.com/t/1555).
- [7w1 tutorial, part 2](https://7w1.github.io/posts/tutorial2/) (research and shipyard procedures; older version).
- [Aurora wiki: Minerals](https://www.aurora4x.net/wiki/index.php/Minerals)
- [Aurora 4x Documentation Archive: Terraforming](https://aurora4x-docs.vercel.app/current/terraforming.md) (the game author's rules: rates, water, low gravity, dampening).
- [Aurora 4x Documentation Archive](https://aurora4x-docs.vercel.app/current/civilians.md) (the game author's design posts grouped by topic): civilian mining colony rules; [maintenance rules](https://aurora4x-docs.vercel.app/current/maintenance.md).
- Defran Strategy, ["How to Terraform"](https://www.youtube.com/watch?v=JZeW73SlPhg) and ["How to Do Logistics"](https://www.youtube.com/watch?v=9USnvc88DKg) (version 3.3; notes from subtitles): terraforming gases and limits, colonist settings, refuelling and maintenance at colonies.

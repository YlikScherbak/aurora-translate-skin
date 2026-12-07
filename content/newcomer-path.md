# Your first fifty years: a path for new players

Game version: Aurora C# 3.3.1. This path assumes the default {{Trans-Newtonian}} start on Earth in the year 2050, as in the "Example Game" that comes with the game.

It is not the only way to play. It is one safe order of steps that shows you every important part of the game without leaving your empire stuck.

## How to use this path

Read one phase, do it in the game, then come back. Each phase ends with a short list called "You are ready for the next phase when".

The years are a guide, not a deadline. If you are five years late, nothing bad happens. Aurora rewards careful players, not fast ones.

Names in double square brackets are windows, tabs and buttons, for example [[Economics/tabResearch]]. Names in double curly brackets are terms from the glossary, for example {{Colony Cost}}.

A step marked [UNVERIFIED] comes from a guide for an older version and was not confirmed for 3.3.1. A control marked [NOT IN INVENTORY] exists in the game but has no known identifier yet.

## Six ideas to understand before you click

**The game is paused until you advance time.** Nothing happens while you look at windows and think. You can spend an hour on the first day and no time passes.

**You advance time with the time buttons at the top of the main window.** The row that starts with "Select Increment" has buttons from 5 Seconds to 30 Days; one click moves the game forward by that amount (for example [[TacticalMap/cmdIncrement5D]]). The power symbol at the right end of the toolbar starts automatic turns, which keep advancing time until something happens. The game stops earlier if something important happens: this is an {{Interrupt}}.

**Nothing works unless you give it a job.** Research facilities without a project do nothing. Factories without a queue do nothing. Shipyards without a task do nothing. Ships without orders wait in orbit.

**The economy updates about every five days.** This is the {{Construction Cycle}}. If you advance one hour at a time, you will not see minerals, research or construction move.

**There is no automatic save.** Save with the floppy disk icon on the toolbar of the main window ([[TacticalMap/cmdToolbarSave]]) before every risky step and at the end of every session. The game writes a "Game Saved" event when it is done.

**Read the events.** After each time step, open [[Events]] and read what happened. Most problems announce themselves there long before they hurt.

## Which windows matter, and when

| Priority | Window | What you do there | First needed |
|---|---|---|---|
| 1 | [[TacticalMap]] | See the current star system, advance time, find bodies and fleets | Day 0 |
| 1 | [[Economics]] | Run colonies: research, construction, mining, shipyards, governors | Day 0 |
| 1 | [[Events]] | Read what happened | Day 0 |
| 1 | [[ClassDesign]] | Design ship classes | Day 0 |
| 1 | [[CreateProject]] | Design components such as engines and sensors | Day 0 |
| 1 | [[FleetWindow]] | Give orders to fleets, organise ships | Day 0 |
| 2 | [[SystemView]] | Read a table of all bodies in a system, create colonies | Year 1 |
| 2 | [[CommandersWindow]] | See and assign commanders | Year 1 |
| 2 | [[GalacticMap]] | See how star systems connect | Year 5 |
| 2 | [[TechnologyView]] | Look up what you have researched and designed | Year 5 |
| 3 | [[GroundUnitDesign]] | Design and organise ground forces | Year 10 |
| 3 | [[MissileDesign]] | Design missiles | Year 10 |
| 3 | [[TurretDesign]] | Design turrets for point defence | Year 15 |
| 3 | [[Diplomacy]] | Read what you know about other races, set relations | When you meet someone |
| 4 | [[RaceWindow]], [[frmSectors]], [[frmMedals]], [[GameDetails]], [[RaceComparison]] | Empire details, sectors, medals, game settings | Later, or never |

## Phase 0. Day zero: before time moves

Everything in this phase happens on 1 January 2050. Do not advance time until the end of the phase.

### 0.1 Look around

The main window is the [[TacticalMap]]. It shows the Sol system. Drag the map with the mouse and zoom with the mouse wheel.

On the left side, the tab [[TacticalMap/tabDisplay]] controls what the map draws. Turn off asteroid names ([[TacticalMap/chkAstNames]]) if the map is too crowded.

Open [[Economics]] from the first icon of the toolbar. The list on the left shows your colonies. You have one: Earth. The tabs on the right are the different parts of the colony.

Look at [[Economics/tabSummary]] first. It shows your people, your workers and every {{Installation}} you own. Do not try to understand every line now.

### 0.2 What you start with

In the Example Game, Earth has 1,000 million people, 40 research facilities, 800 construction factories, 800 mines and 160 automated mines.

You also have eight shipyards, a stockpile of every mineral, 24 million litres of fuel and about 30,000 {{Wealth}}.

You have no ships, no ship designs, no research projects and no construction projects. The game gives you tools and expects you to decide everything.

You have two one-time gifts: 160,000 {{Instant Research Points}} and 86,100 {{Instant Build Points}}. They replace the years of work that an existing empire would already have done.

### 0.3 Check commanders and governors

Open [[CommandersWindow]] and make sure [[CommandersWindow/chkAutoAssign]] is ticked. With {{Automated Assignment}} the game puts officers on ships and commands for you.

In [[Economics]], open [[Economics/tabGovernor]]. Choose the automated option [[Economics/rdoYes]], or pick a governor yourself with [[Economics/cmdSelectGovernor]]. A {{Governor}} with production, mining or wealth bonuses makes Earth noticeably stronger.

### 0.4 Spend instant research points on the basics

Open [[Economics/tabResearch]]. The list [[Economics/lstvTechnology]] shows technologies you can research now. Choose a research field in the drop-down list above it to see other technologies ([[Economics/cboResearchFields]]).

Select a technology and press [[Economics/cmdInstant]]. You get it immediately and the counter [[Economics/lblInstant]] goes down.

Buy the technologies that let you leave Earth and grow. A safe first list, with costs in research points, is below.

| Goal | Technology | Cost |
|---|---|---|
| Find minerals | Geological Survey Sensors | 1,000 |
| Find jump points | Gravitational Survey Sensors | 2,000 |
| Leave Sol later | Jump Point Theory | 5,000 |
| Faster ships | Nuclear Thermal Engine, then Nuclear Pulse Engine | 2,000 + 4,000 |
| Less fuel use | Fuel Consumption 0.9 and 0.8 | 1,000 + 2,000 |
| Good freighter engines | Maximum Engine Size 40, Minimum Engine Power Modifier x0.4 | 2,000 + 1,000 |
| Faster research | Research Rate 240 RP | 5,000 |
| Faster building | Construction Rate 12 BP | 3,000 |
| More minerals | Mining Production 12 tons | 3,000 |
| More fuel | Fuel Production 48,000 Litres | 3,000 |
| Faster shipyards | Shipbuilding Rate 560 BP | 5,000 |
| More money | Wealth Generation 120 | 3,000 |
| Faster cargo loading | Trans-Newtonian Cargo Shuttles | 5,000 |
| Fuel from gas giants | Sorium Harvester | 5,000 |

This list costs about 50,000 points. Keep at least 30,000 points for the component designs in step 0.5, because designs also cost research points.

Spend the rest on the next level of the same lines, on Terraforming Module, Orbital Mining Module and Jump Point Stabilisation Module, and on a few weapon and sensor basics. Do not look for a perfect choice. Your research facilities will research everything else.

Unspent points stay in the pool after time advances: the game keeps them as a running total, and salvaged alien wrecks can add more later. Still, research bought on day zero starts paying off at once, so spend most of them now.

### 0.5 Design your first components

Some parts of a ship exist as soon as you know the technology: fuel tanks, cargo holds, survey sensors. Others you must design yourself. The most important are engines.

Open [[CreateProject]] from the toolbar, or press [[ClassDesign/cmdDesignTech]] in the Class Design window. Choose the type of component in the second drop-down list on the left ([[CreateProject/cboRC]]), set the options below it, and read the result on the right.

Design two engines first.

1. A **commercial engine** for freighters and colony ships: your best engine technology, the largest size you have, and the lowest power modifier. Every commercial engine in the game is size 25 or more with a power modifier of 0.5 or less. It is slow and uses very little fuel.
2. A **military engine** for survey ships: your best engine technology, a medium size such as 10 to 15, and power modifier 1.0.

Press [[CreateProject/cmdCreate]] to turn the design into a research project. Then go to [[Economics/tabResearch]], find the project and press [[Economics/cmdInstant]] to finish it with instant points.

You can also press [[CreateProject/cmdPrototype]] to make a {{Prototype}}. A prototype lets you test a ship design before you pay for the component.

Fuel use is fixed when you design the engine. If you research better Fuel Consumption later, you must design a new engine to use it.

### 0.6 Design your first ship classes

Open [[ClassDesign]] and press [[ClassDesign/cmdNew]]. The left side lists the components you can add. Double-click a component to add one. The right side shows the class summary: size, speed, range and warnings.

Design these classes. Keep them simple.

**Geological survey ship (military).** Two Geological Survey Sensors, your military engines, fuel for a long range, and several {{Engineering Spaces}}. Set [[ClassDesign/label6]] (Deployment Time) to 36 months or more. Make sure the {{Maintenance Life}} in the summary is longer than the deployment time.

**Gravitational survey ship (military).** The same ship with Gravitational Survey Sensors. Use [[ClassDesign/cmdCopy]] to copy the first class and swap the sensors.

**Freighter (commercial).** One or more standard cargo holds, at least one {{Cargo Shuttle Bay}}, commercial engines and fuel. One standard cargo hold carries exactly one factory or one mine.

**Colony ship (commercial).** {{Cryogenic Transport}} modules, at least one cargo shuttle bay, commercial engines and fuel. One Cryogenic Transport module carries 10,000 colonists.

**Fuel harvester (commercial), if you bought the technology.** Several {{Sorium Harvester}} modules, large fuel tanks, a Refuelling System, commercial engines. Tick [[ClassDesign/chkTanker]].

Survey sensors are military components. A ship that carries them needs a {{Naval Shipyard}} and maintenance. Freighters, colony ships and harvesters stay commercial if every component on them is commercial.

Read the warnings in the class summary before you continue. The game tells you about a missing bridge, missing crew quarters, missing fuel or missing cargo shuttles.

### 0.7 Build your first ships with instant build points

In [[ClassDesign]], select a class and find [[ClassDesign/cmdInstantBuild]]. Set the number of ships in the field next to [[ClassDesign/label3]], choose the fleet that receives them, and press the button.

A reasonable first set is two geological survey ships, two gravitational survey ships, four or five freighters, two colony ships and one or two fuel harvesters.

Once a ship of a class exists, the class becomes a {{Locked Design}}. To change it later, copy the class and edit the copy.

If points remain, keep them for a first warship class in a later session, or build more freighters. The remaining total stays available after time advances.

### 0.8 Put every research facility to work

Open [[Economics/tabResearch]]. The table [[Economics/lstvScientists]] shows your scientists with their bonus, their field and the maximum number of research facilities they can lead.

Keep [[Economics/chkMatchOnly]] ticked. Then the list shows only scientists whose field matches the selected technology. A {{Scientist}} working in the right field gets a much larger bonus.

Select a technology, select a scientist, type the number of research facilities, and press [[Economics/cmdCreateResearch]]. Repeat until [[Economics/label15]] shows no free facilities.

Use [[Economics/cmdAddToQueue]] to queue the next technology behind a running project. Then the facilities never stand idle.

Good first projects: the next levels of Research Rate, Construction Rate and Mining Production, then engines and Fuel Consumption. Economy first, weapons later.

### 0.9 Start construction

Open [[Economics/tabIndustry]]. Select an installation in [[Economics/lstPI]], type an amount and a percentage of your factory capacity, and press [[Economics/cmdCreate]].

A safe first queue: Mines, Construction Factories, a few Research Facilities, some Infrastructure for your first colony, and two Mass Drivers. The percentages of all active projects should add up to 100.

Before you queue many of one thing, check its minerals in [[Economics/lstvMinerals]] on the same tab. Mines and automated mines use {{Corundium}}. Research facilities use {{Duranium}} and {{Mercassium}}. Factories use {{Duranium}} and {{Neutronium}}.

### 0.10 Give the shipyards a job

Open [[Economics/tabShipyards]]. Each row of [[Economics/lstvShipyards]] is one {{Shipyard}}. None has a class yet.

Select a commercial shipyard, choose the retool activity and your freighter class, and press [[Economics/cmdSetActivity]]. Do the same for a naval shipyard and your geological survey class. A {{Retool}} takes time, but the first one for an empty shipyard is cheap.

A shipyard must be large enough for the class. The {{Shipyard Capacity}} column must be at least the size of the ship in tons.

### 0.11 Send the survey ships

Open [[FleetWindow]]. The tree on the left shows your fleets under the admin command. Select the fleet with your geological survey ships.

Open [[FleetWindow/tabStandingOrders]] and add a geological survey order such as "SV: Five System Bodies". Do the same for the gravitational survey fleet with "SV: Survey Location" or "MV: Gravsurvey System". A ship with both kinds of sensors can take "SV: Five System Bodies" first and "SV: Survey Location" second, as in a 3.3 video tutorial.

Add a conditional order to refuel at a colony when fuel is below 30 to 40 percent. Then a survey ship comes home by itself before its tanks are empty.

{{Standing Orders}} make survey ships work for years without your attention. Put each survey ship in its own fleet so that they spread out.

### 0.12 Save, then advance time

Save the game. Then press the 5 Days time button once and read [[Events]].

Advance in steps of 5 days until you are confident. Use 30 days when nothing needs your attention.

### You are ready for the next phase when

- No research facility is idle and at least one project is queued behind each running project.
- The construction queue uses 100 percent of your factories.
- At least two survey ships are flying with standing orders.
- Your shipyards are retooling or building.
- You saved the game.

## Phase 1. The first year (2050)

**Goal: learn the rhythm of the game and fix what the events tell you.**

### The rhythm

Advance time. Read [[Events]]. Fix what stopped. Repeat. This loop is most of the game.

Typical events in the first year: a research project finished, a construction project finished, a shipyard finished retooling, a survey ship has no more targets. Each one means something is now idle.

If an event type stops time too often and you do not need it, select it in [[Events]] and press [[Events/cmdInterrupt]]. You can restore the defaults with [[Events/cmdResetDefault]].

### Build ships the normal way

When a shipyard finishes retooling, open [[Economics/tabShipyards]], select the shipyard, choose the class and the fleet for the new ship, and press [[Economics/cmdAddShipyardTask]]. Running tasks are listed on [[Economics/tabSYTasks]].

A shipyard with two {{Slipway}}s builds two ships at once. Since version 3.0 you can enter a number next to the Create Task button to repeat the task.

Use spare shipyard time to grow. In [[Economics/tabShipyards]] choose an activity that adds capacity or a slipway and press [[Economics/cmdSetActivity]]. A shipyard cannot build ships while it is being changed.

### Read the Mining tab

Open [[Economics/tabMining]]. The table [[Economics/lstvMining]] shows, for each mineral, the deposit on this body, its {{Accessibility}}, the yearly production, the {{Stockpile}} and how many years the deposit will last.

In the Example Game, Earth's deposits of {{Corundium}}, {{Tritanium}} and {{Vendarite}} are small. At the starting mining rate they last roughly ten years. This is normal: Earth alone cannot carry your empire.

This is why you survey. You need other bodies in Sol with large deposits and high accessibility, long before Earth runs dry.

### Watch the survey results

When a body is surveyed, its minerals appear on [[TacticalMap/tabMinerals]] and in [[SystemView]]. Open [[SystemView]] and tick [[SystemView/chkMinDep]] to see deposits in the table of bodies.

Look for bodies where several minerals have accessibility 0.7 or more. Write down the best three or four. They are your future mining colonies.

When the gravitational survey finishes, the system's jump points appear on the map ([[TacticalMap/chkWP]]). Sol in the Example Game has four.

### Check your money and fuel

Open [[Economics/tabWealth]] once a year. If the balance is falling, build Financial Centres or slow down expensive projects.

Fuel production and the fuel reserve are shown at the bottom of [[Economics/tabIndustry]]. Your refineries turn {{Sorium}} into fuel all the time unless you stop them with [[Economics/cmdRefinery]]. In the Example Game they use about 4,000 tons of Sorium per year, which you see on [[Economics/tabMining]].

### You are ready for the next phase when

- You have built at least one ship in a shipyard, not with instant points.
- You know which minerals Earth will run out of first.
- The geological survey of the inner planets and their moons is finished.
- You have three or more freighters and at least one colony ship.

## Phase 2. Years 1–5: Sol becomes your workshop

**Goal: first colonies, first off-world mines, Sol fully surveyed.**

### Create your first colony

Open [[SystemView]], select a body and press [[SystemView/cmdAddColony]]. You can also right-click a body on the [[TacticalMap]] and create the colony there. The new colony appears in the list in [[Economics]].

A colony is at first only a name on a body. It gets people when colony ships bring them, and installations when freighters bring them.

Luna and Mars are the usual first colonies. Both have gravity that humans accept. Both have a {{Colony Cost}} above zero, so people there need {{Infrastructure}}.

### Move infrastructure, then people

Check the colony cost on [[Economics/tabEnvironment]] of the new colony. The infrastructure needed per million people is the colony cost multiplied by 100. A {{Low Gravity}} body, below 0.1 g for humans, needs twice as much.

Send freighters first. In [[FleetWindow]], select the cargo fleet and open [[FleetWindow/tabOrders]]. Add an order to load Infrastructure at Earth, then an order to unload it at the colony. For each order select the destination, the action and the item, and press [[FleetWindow/cmdAddMove]].

Before you send people, check the supported population of the colony on [[Economics/tabSummary]]: it must be larger than the number of colonists you bring. Then send the colony ship the same way: load colonists at Earth, unload colonists at the colony.

Bring people in several small trips rather than one large wave, and check after each trip that the infrastructure still keeps up. Installations such as financial centres need workers, so move them only when the colony has the people to staff them.

Tick [[FleetWindow/chkCycle]] to make the fleet repeat the orders. A cycling freighter fleet is your first transport line.

### Let civilians help

After you have two colonies with people, civilian {{Shipping Line}}s start to build their own ships. They move colonists and trade goods without orders and pay you tax.

On [[Economics/tabCivilian]] you can mark a colony as [[Economics/rdoDestination]] or [[Economics/rdoSource]] of colonists. Earth is the natural source. From about ten million people a colony can also be [[Economics/rdoStable]]: it neither receives nor sends colonists, but civilian freight still comes.

You can also ask civilians to move installations. On [[Economics/tabCivilian]], press [[Economics/cmdSupply]] at Earth and [[Economics/cmdDemand]] at the colony for the same installation type. This {{Civilian Contract}} costs wealth but frees your freighters.

Do not ask for too much at once. Civilian ships fill up with your contract and other transport slows down.

### Start mining outside Earth

Pick the best body from your survey notes. Create a colony on it. If nobody can live there, use {{Automated Mine}}s, which need no workers.

Build automated mines on Earth, then carry them to the mining colony with freighters. Also carry one {{Mass Driver}} to the mining colony. A mass driver needs a whole standard cargo hold and sends about 5,000 tons of minerals per year; if the colony mines more, send a second one.

On the mining colony, open [[Economics/tabMining]] and set the mass driver destination ([[Economics/label17]]) to Earth. The mass driver throws the minerals home. Earth already has a mass driver to catch them.

Never remove the mass driver from the receiving colony while packets are flying. A {{Mineral Packet}} with no mass driver to catch it hits the surface.

Check [[Economics/tabEmpireCMC]] and [[Economics/tabEmpireMining]] from time to time. Civilians may open a {{Civilian Mining Colony}} in Sol: once you have a second colony with people or infrastructure, they look for bodies with at least 10,000 tons of Duranium at accessibility 0.7 or more in systems with a colony of ten million people. On [[Economics/tabCivilian]] you choose between buying its minerals ([[Economics/rdoPurchase]]) and taxing it ([[Economics/rdoTaxMinerals]]).

### Send fuel harvesters to a gas giant

If the survey finds {{Sorium}} on a gas giant, send your fuel harvesters there. Give them the standing order "MV: Sorium Gas Giant" or a direct move order.

The harvesters fill their tanks slowly. Bring the fuel home with the conditional order "LG: Transfer Fuel and Return" or with a tanker.

A common alternative is a harvester station: a class with no engines, many Sorium Harvester modules, large fuel tanks and a refuelling system, marked as a tanker. Construction factories build it and a tug with a tractor beam tows it to the gas giant. A tanker then cycles between the station and Earth: "Refuel from Stationary Tankers" with an order delay, then "Transfer Fuel to Colony".

### Finish the survey of Sol

Sol has hundreds of asteroids and they take years to survey. Let the standing orders run.

When a survey fleet reports that it has no more targets, the system is done for that type of survey. Remove the standing order or the fleet will interrupt you every turn.

### Keep growing Earth

Every time a research project ends, start the next one. Every time the construction queue empties, fill it.

A simple rule for these years: about half of your factory capacity on mines and factories, the rest on research facilities, infrastructure and automated mines for your colonies.

Research the stabilisation and jump technologies now, so that they are ready for the next phase: Jump Point Stabilisation Module, and jump drive efficiency after Jump Point Theory.

### You are ready for the next phase when

- You have at least two colonies with people and one mining colony sending minerals to Earth.
- The gravitational survey of Sol is complete and you see its jump points.
- Your fuel stockpile is stable or growing.
- No mineral on Earth is close to zero in the stockpile.

## Phase 3. Years 5–10: leaving Sol

**Goal: explore the neighbouring systems and build a safe road to them.**

### How jump travel works

Star systems connect only through {{Jump Point}}s. A ship can pass a jump point in two ways.

1. The ship, or another ship in the same fleet, has a {{Jump Drive}} large enough for it.
2. The jump point is stabilised. Then any ship can pass, including civilian ships. See {{Jump Point Stabilisation}}.

A jump drive is designed for a ship size in tons. It can take ships up to that size through. A military jump drive can take both military and commercial ships. A commercial jump drive takes only ships with commercial engines.

### Build a jump-capable survey ship

Design a jump drive in [[CreateProject]] for the size of your survey ship. Research it.

Copy your gravitational survey class with [[ClassDesign/cmdCopy]], add the jump drive and more fuel, and check the size again. If the ship became larger than the drive allows, design a larger drive.

Many players put both geological and gravitational sensors on one jump-capable explorer. It is larger, but one ship can open a new system alone.

### The first jump

Save the game first.

In [[FleetWindow/tabOrders]], give the explorer an order to move to a jump point and transit it. The order "Standard Transit" takes the fleet through.

A new system appears. Open [[GalacticMap]] to see how it connects to Sol. The explorer suffers {{Jump Shock}} for a few minutes after the jump: its sensors do not work.

Look at the new system before you go further. Then give the explorer its survey standing orders again.

**Be careful.** You are not alone in the galaxy, and not everything you meet is friendly. If your explorer reports an unknown contact, stop, save, and think before you send more ships. An unarmed survey ship that disappears is a warning, not bad luck.

Never send your only survey ship through an unexplored jump point. Keep a second one at home.

### Read new systems

Use [[SystemView]] for a new system. Tick [[SystemView/chkBelowMaxCC]] and related filters to find bodies your species could live on.

A body with colony cost 0 is a treasure. A body with colony cost below 2 and good minerals is a strong candidate for a real colony.

On the [[GalacticMap]] you can place notes and see which systems are surveyed. This becomes your strategic map.

### Stabilise the jump points you will use

The Jump Point Stabilisation Module is very large, about 50,000 tons. There are two common ways to use it: a large commercial ship with engines, or a station without engines that construction factories build and a tug tows. The small module is half the size and takes twice as long.

Move the ship (or the tug with the station in tow) to the jump point and give the order "Stabilise Jump Point". The standard module needs about 180 days; a commander with good bonuses makes it faster. Then stabilise the other side too: civilian ships use a route only when both ends are stabilised.

A stabilised jump point is marked "(S)". From then on freighters, colony ships and civilian ships can use the route without jump drives.

Stabilise only the routes you want to use. A stabilised jump point is also open for visitors.

### Organise the navy

Open [[FleetWindow/tabAdminCommand]] and create a {{Naval Admin Command}} for survey ships with [[FleetWindow/cmdCreateAdmin]]. Choose the Survey type. Drag the survey fleets under it.

Fleets under a command of the right type get a bonus while they are inside its range. Create a Logistics or Industrial command for freighters and harvesters in the same way.

### Start to think about defence

So far you have no warships. This is acceptable while you are alone in Sol, and dangerous once you explore.

Start now with the cheap parts. Research one weapon line, fire control and armour. Read the phase below before you design the first warship.

### You are ready for the next phase when

- You have surveyed at least two systems next to Sol.
- At least one jump point out of Sol is stabilised on both sides.
- You have a list of bodies outside Sol that are worth a colony or a mine.
- Your survey fleets are under a Survey admin command.

## Phase 4. Years 10–20: a real empire

**Goal: secure fuel and minerals for decades, build a first defence force, settle a second system.**

### Solve minerals for the long term

Open [[Economics/tabEmpireMining]] and [[Economics/tabEmpireMineralData]]. They show production and stockpiles for the whole empire and how they change.

Earth's weak minerals are now running low. Your target: for every mineral, at least one source outside Earth with accessibility 0.7 or more.

{{Gallicite}} is the usual crisis in these years, because every engine needs it. {{Duranium}} is the second, because everything needs it.

Use [[SystemView]] with the mineral filters, or the mineral search of the [[GalacticMap]], to find deposits in the systems you have surveyed.

For small bodies, consider ships with an {{Orbital Mining Module}}. They mine asteroids and comets from orbit and need no installations on the ground.

### Solve fuel for the long term

A growing fleet drinks fuel. Refineries on Earth use up Earth's {{Sorium}}.

Build more fuel harvesters and keep them at a gas giant with Sorium. Build one or two tankers to carry the fuel to where your ships are.

Put a Refuelling Station and a fuel reserve at your main colonies outside Sol. A new refuelling station arrives empty, so a tanker must also bring fuel. A fleet that cannot refuel is stranded.

Check [[Economics/tabEmpireLogistics]] for fuel and maintenance at each colony. You can set warning levels for fuel and supplies on [[Economics/tabGovernor]].

### Understand maintenance before you build warships

A {{Military Ship}} is different from a commercial ship in three ways.

1. It needs {{Maintenance Facility}} capacity at the colony where it waits. If the tonnage in orbit is more than the facilities support, ships start to fail.
2. It has a {{Maintenance Clock}}. Away from maintenance facilities the clock grows, failures become frequent, and each failure uses {{Maintenance Supply Points}}. An {{Overhaul}} winds the clock back.
3. Its crew has a {{Deployment Time}}. If the ship stays out longer, morale and performance fall. Crews rest when the ship is in orbit of a colony of at least 50,000 people, or at a station with a {{Recreational Module}}. Every day of rest recovers ten days of deployment, so a short stop is enough. A ship that lost crew must first take replacement crew at a colony of at least one million people, or the rest barely helps.

A colony maintains ships only if it has enough facilities for all the tonnage in orbit and a stock of maintenance supplies. If the ships weigh more than the facilities support, every ship is only partly maintained. A maintained ship uses supplies worth a quarter of its class cost per year; a ship in overhaul uses its full class cost. Supplies do not travel with fuel: a forward base needs its own supply ship route.

Earth starts with 300 maintenance facilities. Each supports 1,000 tons, so Earth can keep 300,000 tons of warships healthy.

### Design a first warship

Read the walkthrough "Babby's First Warship" on the official forum before you start. It is written for this version.

A reasonable first warship is 5,000 to 6,000 tons with {{Direct Fire Weapon}}s. Direct fire weapons need no ammunition, so the logistics stay simple.

Rules of thumb from that walkthrough: about 30 percent of the ship for engines; fuel about one third of the engine tonnage; a small active sensor; a fire control with range longer than the weapon; several layers of armour. A 3.3 video tutorial gives similar numbers: about one third for engines, three months of deployment for a ship that stays near home, and maintenance supplies of about twice the most expensive repair.

Every weapon needs a {{Fire Control}}, and a direct fire weapon also needs a reactor for power. After the ship is built, assign weapons to the fire control on [[FleetWindow/tabCombat]], or press [[FleetWindow/cmdAutoAssign]].

Never give a warship only one engine or only one fire control. One lucky hit should not disable the ship.

Build a small squadron of the same class instead of one large ship. Keep them at Earth, where the maintenance facilities are.

### Learn sensors

{{Passive Sensor}}s detect heat and electromagnetic signals and do not reveal you. An {{Active Sensor}} gives the exact {{Contact}} that weapons need, and everyone sees it from far away.

Your colonies have {{Deep Space Tracking Station}}s. They are large passive sensors and your early warning. Earth starts with seven.

On [[TacticalMap/tabContacts]] you see what your sensors detect now. If the list is empty, it does not mean nobody is there.

### Build a first ground force

Open [[GroundUnitDesign/tabUnitClassDesign]]. Design an infantry unit with personal weapons, and a headquarters unit. Each unit class is a small research project, or a Ground Unit Project on [[Economics/tabIndustry]].

On [[GroundUnitDesign/tabTemplates]], create a {{Formation Template}}: for example several hundred infantry and one headquarters large enough for the formation.

Train the formation on [[Economics/tabGUTraining]] with [[Economics/cmdAddGUTask]]. Your eight ground force construction complexes share the work.

A garrison keeps a large colony calm and makes it harder to invade. A {{Surface-to-Orbit Weapon}} unit lets a colony shoot at ships near it.

Start early: a colony near ten million people begins to demand protection, and training and transport take years. Give garrisons a defensive {{Field Position}} so they dig in; construction units on the same world let them dig in deeper. See {{Fortification}}.

### Settle a second system

Choose the best body outside Sol: low colony cost, good minerals, on a stabilised route.

Send infrastructure first, then colonists, then installations. With a stabilised route, mark the colony as a destination on [[Economics/tabCivilian]] and civilians will help.

For a colony that will also serve your fleet, send a support package before the first settlers: in the video campaign, the first colony outside Sol received 240 infrastructure, 10 tracking stations and 10 maintenance facilities before any colonists. Use [[FleetWindow/lblMaxItems]] to limit each installation type in a mixed load.

Give the colony a governor. Add a tracking station, a mass driver if it mines for a neighbour body, and later maintenance facilities and fuel.

### Start terraforming

Terraforming lowers the {{Colony Cost}} of a body over many years. Mars is the classic first project.

Build Terraforming Installations on Earth and ship them, or build ships with Terraforming Modules. On [[Economics/tabEnvironment]] of the colony, choose a gas, tick [[Economics/chkAddGas]] to add it, and set the maximum amount.

For a cold body, add the safe {{Greenhouse Gas}} first to raise the temperature. Then add oxygen and a neutral gas such as nitrogen until the air is breathable: for humans 0.1 to 0.3 atm of oxygen, and at most 30 percent of the atmosphere. If the body is dry, add water vapour for {{Hydrosphere}}; humans need about 20 percent.

Terraforming installations need workers. A colony with few people terraforms better with a station or ship with terraforming modules in orbit. Small bodies change much faster than large ones, but a body below 0.1 g cannot be terraformed at all.

Read the table [[Economics/lstvAtmosphere]] on the same tab. It tells you which factor is the worst for your species right now. Fix the worst factor first, because the colony cost is set by the worst one.

### You are ready for the next phase when

- Every mineral has a healthy source outside Earth.
- Fuel production is larger than fuel use.
- You have a squadron of warships and enough maintenance facilities for them.
- You have a colony with people in a second system.
- At least one terraforming project is running.

## Phase 5. Years 20–35: depth

**Goal: make the empire run with less attention, and be able to fight.**

### Sectors and administration

Research Improved Command and Control and build a Sector Command. In [[frmSectors]] you assign systems to the sector. A sector governor gives bonuses to all colonies in its range.

Headquarters ranges grow by doubling: one Naval Headquarters gives a range of one jump, two give two, four give three, eight give four. Spread headquarters over your territory rather than stacking many in one place.

Build a second {{Naval Headquarters}} where your fleet is based. Create admin commands under the main one: one for the battle fleet, one for survey, one for logistics.

### Missiles and point defence

Missiles hit from very long range. If someone uses them against you, direct fire warships alone will not survive.

Open [[MissileDesign]] and design one anti-ship missile and one small {{Anti-Missile Missile}}. Build them with Ordnance Factories on [[Economics/tabIndustry]]. Earth starts with 200.

A missile ship needs launchers, magazines, a missile fire control and an active sensor that can see the target. Load missiles with the class ordnance settings in [[ClassDesign]] and with load orders at a colony.

For {{Point Defence}}, use fast-firing direct fire weapons with a fast fire control, in turrets designed in [[TurretDesign]], or anti-missile missiles. Since version 2.2 some missiles always get through, so add shields and, on important ships, a CIWS.

Standardise early: one anti-ship missile size and one anti-missile size. Each new size needs its own launchers, stock and colliers, and missile stocks soon become a large mineral cost, especially of {{Gallicite}}.

### Logistics for a fleet away from home

A fleet in another system needs three things nearby: fuel, maintenance supplies and a place for the crew to rest.

Build a forward base on a colony close to where the fleet works: maintenance facilities, a refuelling station, fuel and supplies. Or build a {{Space Station}} with maintenance modules, a recreational module, fuel and supplies, and tow it there. Or build support ships: a tanker, a supply ship and a collier for missiles, all at least as fast as the fleet.

A new tanker leaves the shipyard with only its minimum fuel; fill it before you send it out.

Use [[FleetWindow/tabLogistics]] and [[FleetWindow/tabFuel]] to check a fleet before it leaves.

### Refit instead of replace

When your technology improves, copy a class, replace the old components, and {{Refit}} the existing ships in a shipyard. A refit to a similar design is much cheaper than a new ship.

Mark old classes and components as obsolete in [[ClassDesign]] and [[TechnologyView]] to keep the lists short.

### Ruins and wrecks

Surveys sometimes find {{Ruins}} or a {{Wreck}}. Both can give technology and materials for little cost.

Wrecks need a ship with a salvage module. Ruins need ground units with xenoarchaeology equipment, and then construction units to recover what is found.

Be careful with both. Send an escort, and save the game first.

### Meeting other races

When you meet a {{Non-Player Race}}, the [[Diplomacy]] window shows what you know about it. Communication takes time before any agreement is possible.

Keep your warships away from their home while you talk. Many races dislike armed visitors. Communication needs both sides to see each other, so a ship with its active sensor on, ideally one with a Diplomacy Module, must stay in a shared system. Never fire first: one hit turns relations hostile.

### You are ready for the next phase when

- You can supply a fleet for a year in a system that is not Sol.
- You have both direct fire and missile ships, and some point defence.
- You have refitted at least one class.
- Sol is no longer your only source of anything important.

## Phase 6. Years 35–50: your own game

By now you know every main system of the game. From here there is no single path. Choose goals that interest you.

- **Expand.** Push the stabilised network outward and settle the best worlds. Give each colony one job: mining, research, shipbuilding, fleet base.
- **Specialise.** Move research facilities and shipyards away from Earth so that one attack cannot stop your empire.
- **Carriers and light craft.** Build ships of 1,000 tons or less in Light Naval Factories and carry them in hangars.
- **Heavy ground forces.** Vehicles, artillery, anti-air, supply units, and transport ships for an invasion or a defence.
- **Genetics and species.** Change your species to live on worlds that Earth humans cannot.
- **Diplomacy or war.** Trade and treaties with neighbours, or a campaign against one of them.

Check four numbers every few years: wealth, fuel, the weakest mineral, and maintenance capacity against fleet tonnage. Almost every late disaster starts with one of these four.

Other lessons that experienced players repeat:

- **Find the bottleneck.** Sooner or later growth is limited by one thing: construction capacity, shipyards, a mineral or officers. Fix that one first.
- **Protect large colonies.** From ten million people a colony demands protection from armed ships or planetary weapons in its system; without it, unrest cuts production. A small, cheap armed station or a few light craft are enough for a young colony.
- **Send workers before jobs.** Ship installations to a colony only when it has free workers for them; a spaceport makes sense from about five to ten million people.
- **Give lone ships passive sensors.** A small thermal and EM sensor on survey and transport ships tells you at least who attacked them.

## Key decisions and how to think about them

**Economy or research first?** Both. In the first ten years, spend most factory time on mines and factories and add research facilities steadily. Each research facility needs one million workers, so do not build more than your people can staff.

**Manned mines or automated mines?** A normal mine is cheaper but needs people. Use them where people live. Use automated mines everywhere else.

**Mass drivers or freighters?** Inside one system, mass drivers move minerals for free. Between systems you need freighters or civilians.

**Own freighters or civilians?** Both. Your own freighters do what you say, now. Civilians cost nothing to build but choose their own work.

**Jump drives or stabilised jump points?** Jump drives for explorers and warships. Stabilised jump points for every route that freighters use.

**Direct fire weapons or missiles?** Start with direct fire weapons, because they need no ammunition and no factories. Add missiles when you understand sensors and fire control.

**One big ship or several small ones?** Several. They can be in two places, a single failure does not stop them all, and small shipyards can build them.

**When to colonise?** When a body gives you something: minerals, a low colony cost for population growth, or a position on a route. A colony with no purpose only costs infrastructure.

## Common mistakes

1. **Idle research facilities.** A finished project frees its facilities and they do nothing until you assign them. Queue the next project in advance with [[Economics/cmdAddToQueue]].
2. **Empty construction queue.** The same problem for factories. Keep a long queue.
3. **Not saving.** There is no automatic save.
4. **No cargo shuttle bay.** A freighter or colony ship without one cannot unload at a new colony that has no spaceport or cargo shuttle station.
5. **Survey ship designed as if it were commercial.** Survey sensors make the ship military. It needs a naval shipyard and enough engineering spaces.
6. **Maintenance life shorter than deployment time.** The ship breaks down before the crew is tired. Add engineering spaces.
7. **Colonists before infrastructure.** On a body with colony cost above zero, people without infrastructure die.
8. **Mass driver without a receiver.** Packets damage the colony they hit.
9. **Standing orders left on a finished system.** The fleet reports "no target" every turn and stops time.
10. **Long time steps when something is near.** With 30-day steps, a fleet can sit without orders for a month, and an enemy gets a month too. Use short steps when anything unknown is in your systems.
11. **A shipyard that is too small or has the wrong class.** Check capacity and tooling before you plan a build.
12. **Tankers without the Tanker box.** Other ships will not take fuel from them.
13. **Fire control with shorter range than the weapon.** The weapon cannot shoot further than its fire control sees.
14. **Shields or active sensors left on.** They make you visible from far away.
15. **Sending the only explorer through an unknown jump point.** If it is lost, you also lose the knowledge of what is there.
16. **A refuelling station with no fuel.** The station only transfers fuel; the colony needs a fuel stock too.
17. **Expecting a tanker to bring maintenance supplies.** Fuel and supplies travel on different ships and routes.
18. **Colonists faster than infrastructure.** Check the supported population before every colonist trip.
19. **Following very old guides.** If a guide talks about F-key windows, task groups, teams, PDCs or jump gates as buildings, it is for the old version of the game. Its ideas may help, but its screens and rules are different.

## Two checklists

### After every time step

- Read [[Events]].
- Any idle research facility, empty queue or idle shipyard? Fix it.
- Any fleet without orders that should have them?
- Any new contact? If yes, switch to short time steps.

### Once a game year

- [[Economics/tabWealth]]: is the balance positive?
- [[Economics/tabMining]] on Earth and [[Economics/tabEmpireMining]]: which mineral is weakest?
- Fuel: is the stockpile growing?
- [[Economics/tabSummary]]: are there enough workers for your installations?
- Colonies: does each have a governor and enough infrastructure?
- Shipyards: is each one building or growing?
- Save the game under a new name if your installation allows it, or copy the database file while the game is closed.

## Sources

- Game database of version 3.3.1 (start-of-game state, costs, technology and order names).
- [Aurora patch notes, versions 2.6.0 to 3.3.1](https://aurora4x.com/c/patch-notes/6)
- [Babby's First Warship](https://aurora4x.com/t/babbys-first-warship-a-walkthrough-of-military-ship-design-for-new-players/1310)
- [Tutorial: Sensors](https://aurora4x.com/t/tutorial-sensors/1575)
- [The Trial: Lessons Learned](https://aurora4x.com/t/the-trial-lessons-learned/1038)
- Defran Strategy video tutorials for version 3.2–3.3: [New Game series](https://www.youtube.com/watch?v=bFsqj-18R8U), [How to Do Logistics](https://www.youtube.com/watch?v=9USnvc88DKg), [How to Terraform](https://www.youtube.com/watch?v=JZeW73SlPhg), [Naval Organisation Overview](https://www.youtube.com/watch?v=XWQpyi6WZ9k), [How to Design a Basic Warship](https://www.youtube.com/watch?v=tw-fmDf4cCQ), [Designing Planetary Defence Forces](https://www.youtube.com/watch?v=FGwGCN9x16I) (notes from subtitles; key screens checked on video).
- [Naval Gazing Aurora Tutorial](https://www.navalgazing.net/Aurora-Tutorial-Part-1) (version 1.9–1.11; ideas only)
- [7w1 tutorial](https://7w1.github.io/posts/tutorial0/) (version 1.13–2.1.1; ideas only)
- [Aurora wiki: Minerals](https://www.aurora4x.net/wiki/index.php/Minerals), [Colonization for Beginners](https://www.aurora4x.net/wiki/index.php/Colonization_for_Beginners)
- [Aurora 4X Manual by Erik Evenson](https://erikevenson.github.io/aurora-manual) (version 2.7.1; used for structure only, see `sources.md`)

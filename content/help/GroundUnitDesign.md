---
window: GroundUnitDesign
title: Ground Forces
opened_from: "Toolbar of the main window, icon 11 (tank); hotkey F8; also the GU Design button in Create Component Project"
level: intermediate
related: [Economics, FleetWindow, CreateProject, CommandersWindow]
---

## Summary
Everything about your armies: designing ground unit classes, combining them into formation templates, organising the formations you have, and choosing targets for planetary guns.

## When you need it
Not in the first years. Open it when you want garrisons for your colonies, planetary defence against ships, troops for boarding or invasion, or ground units for surveys and ruins.

## Layout
- **Racial values** (top): [[GroundUnitDesign/label8]] (armour strength), [[GroundUnitDesign/label9]] (weapon strength), [[GroundUnitDesign/label1]] (fire control range) and [[GroundUnitDesign/label4]] (tracking speed). They come from your research.
- **Tabs:** design, templates, existing formations, organisations, targeting. The order below is the order you use them in.

### How a ground force is made
1. Design a {{Ground Unit}} class on [[GroundUnitDesign/tabUnitClassDesign]].
2. Research it, or develop it as a ground unit project on [[Economics/tabIndustry]].
3. Put units into a {{Formation Template}} on [[GroundUnitDesign/tabTemplates]].
4. Train formations from the template on [[Economics/tabGUTraining]].
5. Manage the trained {{Formation}}s on [[GroundUnitDesign/tabFormations]].

## Tabs

### [[GroundUnitDesign/tabUnitClassDesign]] Unit Class Design
Design one kind of soldier, vehicle or static weapon.

1. Choose a base type in [[GroundUnitDesign/lstvBaseType]]: infantry, light, medium, heavy, super-heavy or ultra-heavy vehicle, or static. Larger types carry more components and more armour, and cost more.
2. Choose the armour type.
3. Choose the main component, for example personal weapons, an anti-vehicle weapon, a headquarters, construction equipment or a {{Surface-to-Orbit Weapon}}. Vehicles have extra slots ([[GroundUnitDesign/lblSecondary]]).
4. Add capabilities if you have them, for example boarding combat. Each one raises the cost.
5. Read the summary: size, cost, minerals and research cost. Name the class and create it ([[GroundUnitDesign/cmdCreate]]).

For a surface-to-orbit unit, choose the ship weapon and tick [[GroundUnitDesign/chkPointDefence]] if it should shoot at missiles. [[GroundUnitDesign/chkECCM]] adds counter-jamming.

### [[GroundUnitDesign/tabUnitSeries]] Unit Series
Groups of unit classes that replace each other, so that replacements use the newest class of a series.

### [[GroundUnitDesign/tabTemplates]] Formation Templates
A template is a recipe: which unit classes and how many of each make one formation.

Create a template ([[GroundUnitDesign/cmdNewFormation]]), select a unit class on the left, enter an amount and add it. A formation needs a headquarters unit with [[GroundUnitDesign/lblHQ]] (Headquarter Capacity) at least as large as the formation.

[[GroundUnitDesign/chkShowObsoleteTemplates]] shows old templates. [[GroundUnitDesign/chkNonCombatUnit]] marks a template that should avoid combat, for example supply or construction units.

### [[GroundUnitDesign/tabFormations]] Order of Battle
All your trained formations, by location, in a tree you can rearrange by dragging. Drag a formation onto another to make it support that formation.

- [[GroundUnitDesign/chkElements]] shows the units inside each formation; you can drag units between formations. With [[GroundUnitDesign/chkPartial]] the game asks how many to move.
- [[GroundUnitDesign/cmdFieldPosition]] sets front line, support or rear position.
- [[GroundUnitDesign/chkUseForReplacements]] and [[GroundUnitDesign/label3]] (replacement template) control automatic replacements.
- [[GroundUnitDesign/cmdRenameFormation]], [[GroundUnitDesign/cmdDelete]], [[GroundUnitDesign/cmdScrapFormation]] manage single formations; [[GroundUnitDesign/cmdDeleteHierarchy]] and [[GroundUnitDesign/cmdScrapHierarchy]] act on a whole branch.
- [[GroundUnitDesign/cmdOOBChart]] draws a chart; [[GroundUnitDesign/cmdTotalForceText]] copies a text summary.

### [[GroundUnitDesign/tabPage2]] Organizations
Larger structures made of templates, for example a division with several brigades. You build a structure by dragging templates into it, then train it as a whole. As the hint says ([[GroundUnitDesign/label6]]), dragging a node with no parent copies it, dragging one with a parent moves it.

### [[GroundUnitDesign/tabPage1]] STO Targeting
For each surface-to-orbit unit: what kind of target to shoot at (for example the largest ship, the fastest ship, or missiles) and how many weapons to use.

## Key actions
1. **Make a garrison:** design an infantry class and a headquarters class, put several hundred infantry and one headquarters in a template, train it on [[Economics/tabGUTraining]].
2. **Defend a colony against ships:** design a surface-to-orbit unit with your best weapon, make a template of them, train it at the colony, set targets on [[GroundUnitDesign/tabPage1]].
3. **Move a formation to another colony:** use a ship with troop transport bays and the "Load Ground Unit" and "Unload Ground Unit" orders in [[FleetWindow/tabOrders]].

### How ground combat works (the game author's rules)
- A combat round happens every eight hours. Each unit carries supply for ten rounds; after that, only a quarter of an unsupplied element fires. Units with logistics modules resupply the formations around them.
- Four field positions: front line attack, front line defence, support and rear echelon. Only formations with all elements supplied can attack, and attacking formations lose their fortification. Support and rear formations are attacked much less often and fire only with bombardment weapons.
- Fortification divides the enemy's chance to hit. Units dig in by themselves up to their self-fortification limit; construction units or construction factories on the world raise it to the full limit. The terrain changes how much fortification helps.
- A formation needs a headquarters unit to receive a commander. A second headquarters unit in the same formation is a spare in case the first is destroyed.

### Example: an invasion force (forum tutorial, version 3.x)
- **Combat unit:** a vehicle with as many shots as possible and decent penetration, for example a medium vehicle with a light autocannon and a crew-served anti-personnel weapon. Capabilities for hard environments (temperature, pressure, gravity, desert) let it fight almost anywhere, but each one raises the cost.
- **Headquarters unit:** no weapons, headquarters capacity 5,000 tons; forward fire direction and construction equipment help a little. Mark it to avoid combat.
- **Supply unit:** a light vehicle with a logistics module, marked to avoid combat.
- **Formations:** one headquarters plus about 5,000 tons of combat units; and separate formations of supply units only, about one supply formation per ten combat formations. Bring more supply than you think you need.

### Example: boarding (forum tutorial, version 3.x)
- Research powered infantry armour, then the boarding combat capability, a genetic enhancement level and the boarding troop bay.
- Marines: infantry with heavy powered armour, a crew-served anti-personnel weapon, one level of genetic enhancement (levels do not stack) and the boarding capability. Make them as tough as possible, because boarding space is small.
- The transport's class summary must show "Boarding Capable" next to its troop capacity, or it cannot board.
- The transport must be faster than the target. Below five times the target's speed you lose part of the marines on the way in (ten times for troops without the boarding capability).
- Boarding is all or nothing: either the crew or your marines are wiped out.

## Beginner tips
- A garrison keeps a large colony calm and makes it hard to invade.
- Formations are trained by your Ground Force Construction Complexes. The Example Game starts with eight.
- Keep surface-to-orbit units in formations of their own. Trained units cannot be upgraded; you replace them with a new formation.
- Supply units and headquarters do not fight well. Put them in the rear echelon, and tick [[GroundUnitDesign/chkNonCombatUnit]] for pure support templates. See {{Field Position}}.
- Defenders dig in over time. Units fortify themselves up to a limit; construction units on the same world raise that limit (in a 3.3 tutorial from 3 to 6), and can then move on to the next colony. See {{Fortification}}.
- A formation in front line attack gives up its fortification. Garrisons should defend.
- Large colonies become unhappy without protection; in the video campaign the author starts garrisons when a colony approaches ten million people. Training takes years, so start early.
- To build a large organisation quickly, make one complete regiment on [[GroundUnitDesign/tabPage2]] first, then copy it.
- [[GroundUnitDesign/tabUnitSeries]] lets replacements use the newest class of a series and fall back to an older one.
- Ground units use Vendarite. Check the stock before a large programme.
- Ground units have their own research field, Ground Combat. New weapons and armour there improve new unit classes only.

## Common mistakes
- A formation without a headquarters, or with a headquarters that is too small.
- Training formations on a colony where they are not needed. Moving them needs troop transport ships.
- Expecting cargo holds to carry troops. Troops need troop transport bays.
- Sending troops to board a ship without the boarding capability and boarding bays.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- Game database of version 3.3.1 (base types, components, start-of-game ground facilities).
- [Aurora 4x Documentation Archive: Ground Combat](https://aurora4x-docs.vercel.app/current/ground-combat.md) and [Ground Forces](https://aurora4x-docs.vercel.app/current/ground-forces.md) (the game author's rules posts): field positions, supply, fortification, headquarters.
- [Tutorial: Make An Army (plus boarding)](https://aurora4x.com/t/tutorial-make-an-army-plus-boarding/1567) (version 3.3; all posts and screenshots read): invasion and boarding examples, speed rule for boarding.
- Defran Strategy, ["Basic Fundamentals"](https://www.youtube.com/watch?v=zVov5bTgzvY) and ["Designing Planetary Defence Forces"](https://www.youtube.com/watch?v=FGwGCN9x16I) (version 3.3; notes from subtitles).
- [Aurora v1.0 Launch Documentation](https://aurora4x.com/c/patch-notes/6) (unit class design, templates, order of battle, STO targeting).
- [Aurora v2.2.0 Patch Notes](https://aurora4x.com/t/aurora-v2-2-0-patch-notes-november-26th-2023/27) (organizations, ground construction per colony).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (hierarchy actions, OOB chart, STO copy buttons).
- [Aurora v3.1.0 Patch Notes](https://aurora4x.com/t/aurora-v3-1-0-patch-notes-november-3rd-2026/1268) (ground unit projects).

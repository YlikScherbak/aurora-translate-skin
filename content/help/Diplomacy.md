---
window: Diplomacy
title: Intelligence and Foreign Relations
opened_from: "Toolbar of the main window, icon 18 (alien head); hotkey F6; also the right-click menu on an alien contact"
level: intermediate
related: [TacticalMap, GalacticMap, Events]
---

## Summary
Everything your empire knows about other races: their species, ship classes, colonies, sensors and systems, and your relations with them. Here you also try to communicate and set treaties.

## When you need it
Only after you meet another race. Until then the window is empty.

## Layout
- **Race list** ([[Diplomacy/cboAlienRaces]]): the alien races you know.
- **Relations:** [[Diplomacy/rdoHostile]], [[Diplomacy/rdoNeutral]], [[Diplomacy/rdoFriendly]], [[Diplomacy/rdoAllied]]. Your ships treat the race according to this setting.
- **Communication and treaties:** [[Diplomacy/cmdCommunicate]] starts the attempt to talk. When relations are good enough, treaties become possible: [[Diplomacy/chkTrade]], [[Diplomacy/chkGeo]], [[Diplomacy/chkGrav]], [[Diplomacy/chkResearch]].

### How diplomacy works
1. **Communication first.** Both races must be trying to communicate, and both must detect each other in the same system: populations by their heat or EM signature, ships by active sensors. So you must show yourself and stay.
2. **A diplomatic ship helps a lot.** Any ship with a Diplomacy Module (a starting technology; 1,500 tons, 50 crew) is a diplomatic ship. Its commander's communication bonus speeds up communication; without such a ship, progress is halved or slower.
3. **Diplomatic points.** After full communication, a diplomatic ship in a shared system earns diplomatic points every year. Points above or below thresholds change the relation between hostile, neutral, friendly and allied, and bring treaties. Treaties in turn add points every year. Races with high xenophobia warm up slowly.
4. **Combat ruins it.** Even one point of damage drops relations to hostile; a short clash followed by peace may slowly return to neutral. Attacking a diplomatic ship is treated far more seriously.
5. **Territory.** If your ships or colonies are in a system that another race values, it sends warnings (shown as events, unintelligible before communication). Staying there costs diplomatic points every year. You can claim your own systems in the same way: set a protection status for a system on [[Diplomacy/tabKnownSystems]] or on [[GalacticMap/tabOverview]] ([[GalacticMap/label5]]).
- **Intelligence points:** [[Diplomacy/label2]] shows what your intelligence work has gathered on this race.
- **Names:** [[Diplomacy/cmdRename]], [[Diplomacy/cmdRaceColour]], and theme settings for the names you give their ships ([[Diplomacy/label1]], [[Diplomacy/cmdAutoName]], [[Diplomacy/chkReal]]).
- **Tabs:** what you know, by subject.

## Tabs

### [[Diplomacy/tabSpecies]] Known Species
The species of the race and their environment, as far as you know it.

### [[Diplomacy/tabClass]] Known Class
Ship classes you have seen. For each class: observed size and speed ([[Diplomacy/label7]]), weapons ([[Diplomacy/label9]]), sensors ([[Diplomacy/lblExtras]]), technology ([[Diplomacy/label10]]) and where its ships were last seen ([[Diplomacy/label5]]). Give classes your own names with [[Diplomacy/cmdRenameClass]] or [[Diplomacy/cmdHull]].

### [[Diplomacy/tabPopulation]] Known Population
Colonies of the race that your sensors or ships have found.

### [[Diplomacy/tabSensor]] Known Sensor
Sensors of the race that you have detected.

### [[Diplomacy/tabKnownSystems]] Known System
Systems where you have met the race. [[Diplomacy/chkNoHostileInterrupts]] stops new contact interrupts from this race in a system, for example where you watch their traffic every day.

### [[Diplomacy/tabGroundUnits]] Ground Unit Classes
Ground unit classes of the race that you have observed.

## Key actions
1. **Try to make contact:** select the race and press [[Diplomacy/cmdCommunicate]]. Keep a ship with its active sensor on, ideally a diplomatic ship with a good communication bonus, in a system where the race can see it. Communication takes years and may fail.
2. **Avoid an accidental war:** keep the race on [[Diplomacy/rdoNeutral]] until you know more, never fire first, and leave systems where they warn you off.
3. **Share survey data with a partner:** when relations allow, tick [[Diplomacy/chkGeo]] and [[Diplomacy/chkGrav]].

## Beginner tips
- Be careful with every new race. Not every race wants to talk, and some are dangerous.
- Many races react badly to armed ships near their worlds. Show them what you want them to see.
- If a ship of yours disappears in a system with an unknown contact, treat that system as dangerous.
- [[Diplomacy/cmdDestroyShip]] marks a known alien ship as destroyed when you are sure it is gone.

## Common mistakes
- Setting a race to hostile by mistake. Your ships may then open fire on them.
- Turning off contact interrupts for a race you do not trust.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (communication rolls, contact interrupts per system).
- [Aurora 4x Documentation Archive: Diplomacy](https://aurora4x-docs.vercel.app/current/diplomacy.md) (the game author's design posts from version 1.0 to 3.0, grouped by topic): communication, diplomacy module, diplomatic points, protection status.
- [Aurora C# unofficial manual v0.1.4](https://dokk.org/library/aurora_csharp_unofficial_manual_v0.1.4) (diplomacy design notes; version 1.x, ideas only).

---
window: RaceWindow
title: Race Information
opened_from: "Toolbar of the main window, icon 14 (flag); hotkey F7"
level: intermediate
related: [Economics, CommandersWindow, ClassDesign]
---

## Summary
Your empire as a whole: totals of population, installations, ships and supplies, the traits of your species, the naming themes, and the settings of your military academies.

## When you need it
Now and then, for a quick overview of the whole empire. Open it when you want to change naming themes or the quality of new officers.

## Layout
- **Race details** (top): name, title, short name, flag and pictures ([[RaceWindow/label20]], [[RaceWindow/label22]], [[RaceWindow/label24]], [[RaceWindow/cmdRaceFlag]], [[RaceWindow/cmdHull]], [[RaceWindow/cmdStation]]).
- **Empire totals** ([[RaceWindow/lstvPopSummary]]): population, number of colonies, every installation type, shipyard capacity, naval and commercial tonnage, ground force size.
- **Supplies** ([[RaceWindow/lstvSupplies]]): fuel, maintenance supplies and ordnance on ships and at colonies, and how much your fleet can carry.
- **Tabs:** species, name themes, academies.

## Tabs

### [[RaceWindow/tabPage1]] Species
Your species and what it needs to live: ideal temperature, gravity and oxygen, and how far it can go from them ([[RaceWindow/label26]], [[RaceWindow/label23]], [[RaceWindow/lblBreathablePressure]], [[RaceWindow/label30]], [[RaceWindow/label29]], [[RaceWindow/lblGasDeviation]], [[RaceWindow/label28]]). These limits decide the {{Colony Cost}} of every body. Modifiers for growth, research and production are shown too ([[RaceWindow/label10]], [[RaceWindow/label11]], [[RaceWindow/label12]]).

### [[RaceWindow/tabPage2]] Race Name Themes
The themes used to name new ships, classes, systems and commanders ([[RaceWindow/label19]], [[RaceWindow/label18]], [[RaceWindow/label21]]). Choose themes you like; it makes the empire easier to follow.

### [[RaceWindow/tabPage3]] Academies
How your military academies train officers. [[RaceWindow/label4]] (Training Level) chooses between many average graduates and fewer better ones. [[RaceWindow/label5]] sets the graduation age.

## Key actions
1. **See the whole empire at once:** read the empire totals.
2. **Check fuel and supplies for the whole fleet:** read [[RaceWindow/lstvSupplies]].
3. **Change naming themes:** [[RaceWindow/tabPage2]].
4. **Get better officers:** raise the training level on [[RaceWindow/tabPage3]].

## Beginner tips
- The species limits on [[RaceWindow/tabPage1]] explain why a body is easy or hard to colonise.
- [[RaceWindow/cmdTotalForceText]] copies a text list of all your ships, useful for notes.

## Common mistakes
- Pressing [[RaceWindow/cmdDeleteRace]]. It deletes your race. Do not use it in a game you want to keep.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- [7w1 tutorial, part 2](https://7w1.github.io/posts/tutorial2/) (academy training level; older version).
- [Aurora v2.6.0 Patch Notes](https://aurora4x.com/t/aurora-v2-6-0-patch-notes-september-6th-2025/23) (graduation age).

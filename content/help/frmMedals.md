---
window: frmMedals
title: Medal Management
opened_from: "Toolbar of the main window, icon 13 (medal); hotkey Ctrl+F3; also the Manage Medals button in Commanders"
level: advanced
related: [CommandersWindow, FleetWindow, GroundUnitDesign]
---

## Summary
Here you create the medals of your empire and the conditions under which the game awards them automatically.

## When you need it
Whenever you want to. Medals are optional: they raise a commander's promotion score and add character to your officers.

## Layout
- **Medal details:** name, abbreviation ([[frmMedals/label2]]), picture ([[frmMedals/cmdSelectMedalImage]]), the promotion score it adds ([[frmMedals/label1]]) and whether it can be awarded more than once ([[frmMedals/chkMultipleAwards]]).
- **Buttons:** [[frmMedals/cmdSaveMedal]] saves changes, [[frmMedals/cmdSaveAsNew]] saves a new medal, [[frmMedals/cmdDelete]] deletes one. [[frmMedals/cmdExportMedals]] and [[frmMedals/cmdImportMedals]] share medal sets between games.

## Tabs

### [[frmMedals/tabCurrent]] Current Medals
Your medals. Select one to see or change its details.

### [[frmMedals/tabPage2]] Medal Conditions
Events that award the selected medal automatically, for example years of service or ships destroyed. [[frmMedals/cmdAddCondition]] adds one, [[frmMedals/cmdDeleteCondition]] removes it.

## Key actions
1. **Create a medal:** enter a name and abbreviation, choose a picture, set the promotion score, press [[frmMedals/cmdSaveAsNew]].
2. **Award it automatically:** select the medal, open [[frmMedals/tabPage2]] and add a condition.
3. **Award it by hand:** use [[CommandersWindow/cmdAwardMedal]] in [[CommandersWindow]].

## Beginner tips
- A high promotion score makes the game promote a commander sooner. Keep medal scores small, or medals decide your promotions.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- [Aurora v1.0 Launch Documentation](https://aurora4x.com/c/patch-notes/6) (medals and conditions).

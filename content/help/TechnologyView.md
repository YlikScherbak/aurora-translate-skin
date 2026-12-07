---
window: TechnologyView
title: View Technology
opened_from: "Toolbar of the main window, icon 19 (atom); hotkey Ctrl+F8; also the View Tech button in Class Design"
level: intermediate
related: [ClassDesign, CreateProject, Economics]
---

## Summary
A reference list of all components and technologies your empire has: engines, sensors, weapons, armour and so on, with their size, cost, crew and performance. Here you also mark old designs as obsolete.

## When you need it
When you design a ship and want to compare components, and when your lists become long and you want to hide old designs.

## Layout
- **Category selector** ([[TechnologyView/cboCategory]]): the type of component to show.
- **Component table** ([[TechnologyView/lstvDisplayTech]]): one row per component with its values. Columns depend on the type, for example range and resolution for sensors, cost, crew, hits to kill (HTK) and emissions.
- **Options:** [[TechnologyView/chkObsolete]] shows obsolete items too, [[TechnologyView/chkShowCivilian]] adds civilian technology, [[TechnologyView/chkTons]] shows sizes in tons instead of {{Hull Space}}.
- **Buttons:** [[TechnologyView/cmdObsolete]] marks the selected item as obsolete (or back), [[TechnologyView/cmdRename]] renames it.

## Key actions
1. **Compare engines or sensors:** choose the category and read the table.
2. **Hide an old design:** select it and press [[TechnologyView/cmdObsolete]]. It disappears from design lists unless you choose to show obsolete items.
3. **Rename a component:** [[TechnologyView/cmdRename]]. Clear names help a lot when you have twenty engines.

## Beginner tips
- Marking a component obsolete does not remove it from existing ships or classes. It only hides it from lists.
- Tick [[TechnologyView/chkTons]] if you think in tons. One Hull Space is 50 tons.

## Common mistakes
- Designing a new ship with an old engine because the list is long. Mark old engines obsolete.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).

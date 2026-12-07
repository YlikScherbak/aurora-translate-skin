---
window: frmSectors
title: Sector Management
opened_from: "Toolbar of the main window, icon 21 (columned building); hotkey Ctrl+F9"
level: advanced
related: [Economics, GalacticMap, CommandersWindow]
---

## Summary
Sectors group several star systems under one sector command. A sector governor gives bonuses to every colony in the sector.

## When you need it
When your empire has colonies in several systems, usually after twenty or more game years. You need the Improved Command and Control technology and a Sector Command installation first.

## Layout
- **Sector list** ([[frmSectors/tvSectors]]): your sectors and their systems. [[frmSectors/cmdRename]] renames the selected sector.
- Most other controls of this window are not in the windows inventory yet.

## Key actions
1. **Create a sector:** research Improved Command and Control and build a Sector Command (1,200 BP, no workers) at a colony on [[Economics/tabIndustry]]. The game creates the sector at that colony by itself; it appears in this window, where you can rename it. If you move the Sector Command to another colony by freighter, the sector is created again there.
2. **Add systems:** choose the sector of a system on [[GalacticMap/tabOverview]] ([[GalacticMap/label3]]).
3. **Give it a governor:** assign an administrator as sector governor on [[Economics/tabGovernor]] ([[Economics/label4]]).

## Beginner tips
- Sectors are a tool for large empires. A young empire does not need them.
- A Sector Command has a range in jumps, like a Naval Headquarters: every doubling of its level adds one jump (level 1 gives range 1, level 2 range 2, level 4 range 3). Only colonies within the range receive the sector governor's bonuses.
- A sector governor is protected from automatic reassignment to a single colony.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- Game database of version 3.3.1 (Sector Command installation, its cost and required technology; a sector record belongs to the colony with the Sector Command).
- [Aurora 4x Documentation Archive](https://aurora4x-docs.vercel.app/current/star-system-design.md) (fix in 1.10: the sector is generated again when a Sector Command is moved by freighter).
- [Aurora 4x Documentation Archive](https://aurora4x-docs.vercel.app/current/naval-organization.md) (the game author's posts: Naval Headquarters work like Sector Commands, range by doubling of levels; sector governor fixes in 1.13).

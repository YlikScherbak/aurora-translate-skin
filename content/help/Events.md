---
window: Events
title: Events
opened_from: "Toolbar of the main window, icon 22 (calendar); hotkey Ctrl+F2"
level: core
related: [TacticalMap, Economics]
---

## Summary
The log of everything that happened in your empire: finished research, finished ships, survey results, contacts, combat. It also controls which events stop the passage of time.

## When you need it
After every time step. Most problems in Aurora are announced here first: an idle research facility, a mineral shortage, a fleet with no orders, a new contact.

## Layout
- **Event list** ([[Events/lstvEvents]]): date, race, event type and text. Newest events are at the top [UNVERIFIED].
- **Filters:** [[Events/chkShowAll]] shows all events instead of only recent ones, [[Events/chkShowAllRaces]] includes other races (only useful in SpaceMaster mode), [[Events/chkShowInterrupts]] marks which event types are interrupts.
- **Limits:** [[Events/label6]] (Event Days) and [[Events/label1]] (Max Events) set how far back the list goes.
- **Buttons:** colours, hiding and interrupts, described below.

## Key actions
1. **Read new events:** open the window after each time step. [[Events/cmdRefresh]] reloads the list if it is already open.
2. **Stop an event type from interrupting time:** select an event of that type and press [[Events/cmdInterrupt]]. Press it again to turn the interrupt back on.
3. **Return to the default interrupts:** [[Events/cmdResetDefault]].
4. **Hide an event type you never want to see:** select it and press [[Events/cmdHideEvent]].
5. **Colour an event type:** select it and press [[Events/cmdTextColour]] or [[Events/cmdBackColour]]. Colours can be shared with [[Events/cmdExportColours]] and [[Events/cmdImportColours]].
6. **Make the window taller:** [[Events/cmdHeight]].

Click an event to centre the main map on the place where it happened.

## Beginner tips
- Changes to interrupts and colours are saved at once in the game database and apply to all your games.
- Colour each event type the first time you see it. After a few game years the log becomes easy to scan.
- The log keeps 90 days of events or 10,000 events, whichever is more.
- Treat every event as a question: "Is something idle now?" A finished research project means free research facilities. A finished ship means a ship without orders.
- Give important event types a bright colour, for example new contacts, mineral shortages and inactive research facilities.
- An {{Interrupt}} stops time early so you can react. Turn off interrupts only for events that you really do not need, such as routine messages from civilian ships.
- Since version 3.2 the game writes a "Game Saved" event when a save is finished.

## Common mistakes
- Advancing time many times without reading events. Problems pile up unseen.
- Turning off the interrupt for new contacts or hostile ships. You may lose ships before you notice anything.
- Hiding an event type and forgetting it. Hidden events are not shown at all.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- Game database of version 3.3.1 (list of event types and which of them interrupt by default).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (interrupts chosen per event type).
- [Event colour tip, aurora4x.com/t/1507](https://aurora4x.com/t/1507) (version 3.x).
- [Aurora v3.2.0 Patch Notes](https://aurora4x.com/t/aurora-v3-2-0-patch-notes-november-5th-2026/1302) ("Game Saved" event).

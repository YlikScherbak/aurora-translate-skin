---
window: CreateProject
title: Create Component Project (Create Research Project)
opened_from: "Toolbar of the main window, icon 7 (pencil and ruler); hotkey F10; also the Design Tech button in Class Design"
level: core
related: [ClassDesign, Economics, TechnologyView, MissileDesign, TurretDesign]
---

## Summary
Here you design your own ship components: engines, reactors, sensors, fire controls, weapons, jump drives and more. Each design becomes a research project that you must complete before ships can use it.

## When you need it
On the first day, to design engines for your first ships. Later, every time you research a better technology: a new engine technology does nothing until you design a new engine with it.

## Layout
- **Component type** (left, second drop-down list under your empire's name, [[CreateProject/cboRC]]): what you design, for example Engines, Active Sensors, Jump Drives or Lasers.
- **Design options** (left, below the type, [[CreateProject/cboTech0]] to [[CreateProject/cboTech7]]): drop-down lists, one per technology line that affects this component. Each list offers the levels you have researched. For an engine these are the engine technology, "Engine Power" (the power modifier), "Fuel Consumption", "Thermal Reduction" and "Engine Size".
- **Rules box** (bottom left, [[CreateProject/lblNotes]]): the game's own rules for this component type. For engines it states the fuel rule and the commercial engine rule.
- **Names** (top right, [[CreateProject/txtCompanyName]] and [[CreateProject/txtProjectName]]): the manufacturer name and the name of the design. You can type your own name.
- **Result** (right, [[CreateProject/txtDetails]]): size, cost, crew, minerals, whether it is a military component, and the development cost in {{Research Points}}. It updates every time you change an option.
- **Buttons:** [[CreateProject/cmdCreate]] turns the design into a research project, [[CreateProject/cmdPrototype]] makes a {{Prototype}}, [[CreateProject/cmdCompanyName]] picks a new manufacturer name.
- **Other designers:** [[CreateProject/cmdMissileDesign]], [[CreateProject/cmdTurretDesign]] and [[CreateProject/cmdGU]] open the designers for missiles, turrets and ground units.
- **Options:** [[CreateProject/chkNextTech]] also offers the next, not yet researched, level of each technology, so you can see what it would give. [[CreateProject/chkNoNameUpdate]] keeps the name you typed when you change options.

## Key actions
1. **Design a component:** choose the type, set each option, read the result, press [[CreateProject/cmdCreate]].
2. **Research it:** go to [[Economics/tabResearch]], find the new project in the list, and start it with a scientist, or finish it at once with [[Economics/cmdInstant]] if you still have instant points.
3. **Test a design before paying for it:** press [[CreateProject/cmdPrototype]] instead, then use the prototype in [[ClassDesign]]. Research the real component when the ship design is right.
4. **Design a jump drive:** choose Jump Drives and set the jump capability: the size in tons of the largest ship the drive must carry through. [[CreateProject/lblRadioInfo]] (Target Tons Multiplier) only sets the step of that list, for example multiples of 100 or of 1,000 tons. A commercial jump drive is as small and cheap as a military drive for one fifth of its capability, but it carries only ships with commercial engines. Larger drives are relatively more efficient.

### Engines: the two settings that matter most
**Power modifier.** A higher modifier gives more speed from the same engine, but fuel use grows very fast: twice the power uses about 5.7 times the fuel. A lower modifier is slow and economical.

**Size.** A larger engine uses less fuel per unit of power.

The game itself states the rule for a {{Commercial Engine}}: size 25 {{Hull Space}} or more, and power modifier 50% or lower. Such an engine does not make a ship military. Use it for freighters, colony ships, tankers and harvesters.

For survey ships and warships, use a military engine: a smaller size and a power modifier of 1.0 or more.

## Beginner tips
- Fuel efficiency is fixed when the engine is designed. After you research better Fuel Consumption, design new engines to use it.
- A good research path is: research a technology, design a component with it, research the component. Plan both steps.
- Give components clear names, for example "Freighter Engine 40HS". You will have many of them.
- In the Example Game you start with only the Nuclear Radioisotope engine technology. Research better engine technology before you design engines for long-lived ships.
- Since version 3.0 you can develop a designed component without research facilities, as an engineering project on [[Economics/tabIndustry]]. It costs twice the research cost in build points.

## Common mistakes
- Designing a freighter engine with size 24 or a power modifier above 50%. The engine is military, and so is every ship that uses it.
- Using a high power modifier on a long-range ship. The ship runs out of fuel early.
- Creating a project and forgetting to research it. A design is not usable until it is researched.
- Expecting a new engine technology to improve old ships. Old engines stay as they were designed.

## Sources
- Game database of version 3.3.1: component categories that the player designs, and the game's own notes on engines (commercial rule, fuel rule), sensors and fire controls.
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- [Aurora v1.13.0 Patch Notes](https://aurora4x.com/t/aurora-v1-13-0-patch-notes-april-21st-2021/30) (research cost of components).
- [Aurora v2.4.0 Patch Notes](https://aurora4x.com/c/patch-notes/6) (jump drives designed by jump capability).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (engineering projects, cyan prototypes).
- [Babby's First Warship](https://aurora4x.com/t/babbys-first-warship-a-walkthrough-of-military-ship-design-for-new-players/1310)
- [Aurora 4x Documentation Archive: Ship Components](https://aurora4x-docs.vercel.app/current/ship-components.md) (the game author's posts by topic): jump drive design since version 2.4.
- Defran Strategy, ["Aurora 4x Uncut: New Game" episode 1](https://www.youtube.com/watch?v=bFsqj-18R8U) (17:15, version 3.2): layout of this window read from a full-resolution frame.

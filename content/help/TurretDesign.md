---
window: TurretDesign
title: Turret Design
opened_from: "Toolbar of the main window, icon 10 (turret); hotkey Ctrl+F11; also the Turret Design button in Create Component Project"
level: advanced
related: [CreateProject, ClassDesign, MissileDesign]
---

## Summary
Here you put one to four direct fire weapons into a turret. A turret turns fast enough to track quick targets such as missiles and small craft, so it is the usual way to build {{Point Defence}}.

## When you need it
When you need defence against missiles or fast ships, usually after your first warships.

## Layout
- **Weapon** ([[TurretDesign/cboBeamType]]): the direct fire weapon to mount. Only weapons you have researched are offered.
- **Number of weapons:** [[TurretDesign/rboSingle]], [[TurretDesign/rdoTwin]], [[TurretDesign/rdoTriple]], [[TurretDesign/rdoQuad]].
- **Tracking:** [[TurretDesign/label5]] (Desired Tracking Speed). The turret gets a rotation gear ([[TurretDesign/label11]], [[TurretDesign/label12]]) that grows with the speed you ask for.
- **Armour:** [[TurretDesign/label6]] (Turret Armour Strength) protects the turret; it adds size and cost ([[TurretDesign/label2]], [[TurretDesign/label1]]).
- **Totals:** weapon size and cost ([[TurretDesign/label7]], [[TurretDesign/label8]], [[TurretDesign/label9]], [[TurretDesign/label10]]).
- **Buttons:** [[TurretDesign/cmdCreate]] makes a research project, [[TurretDesign/cmdPrototype]] makes a {{Prototype}}, [[TurretDesign/cmdCompanyName]] picks a manufacturer name.

## Key actions
1. **Design a point defence turret:** choose a small fast-firing weapon, choose twin or quad, and set a desired tracking speed high enough for missiles. Press [[TurretDesign/cmdCreate]] and research it.
2. **Use it:** add the turret to a class in [[ClassDesign]] together with a fast direct fire control.

## Beginner tips
- A weapon can only hit as fast a target as the lower of its own {{Tracking Speed}} and that of its fire control. A fast turret needs a fast fire control too.
- More tracking speed means a heavier gear. Ask only for the speed you need.
- Turrets are researched like other components, so each design costs research points.

### How point defence works (since version 2.2)
- Point defence fire is planned before the shots: for each incoming missile the game assigns a number of shots from your point defence fire controls. You set which fire controls shoot first and how many shots each puts on a missile.
- Shots can miss or fail, so plan a little overkill. In a 2024 example, with a one-in-three chance per shot, three shots per missile let a missile through in more than half of the salvos, five shots in about one in fifteen.
- Prefer a few accurate shots to many inaccurate ones: full-size weapons in turrets with a fast fire control beat many small, inaccurate weapons of the same total size.
- Missiles with decoys need more shots per missile.
- Point defence fires at short range, about 10,000 km, but the range of the fire control still matters: a fire control with half the range hits much less often.
- Some missiles will get through. Shields and a CIWS on important ships (one or two) catch the last ones.

## Common mistakes
- Using your main anti-ship weapons as point defence. They are expensive to repair and waste shots.
- Many small, inaccurate point defence weapons instead of fewer accurate ones.
- A fast turret with a slow fire control. The fire control limits the tracking.
- A turret with a large, slow-firing weapon for point defence. Against missiles, many small shots are better.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- [Babby's First Warship](https://aurora4x.com/t/babbys-first-warship-a-walkthrough-of-military-ship-design-for-new-players/1310) (tracking speed of weapons and fire controls; version 3.x).
- [Naval Gazing: Aurora Beam PD Allocation](https://www.navalgazing.net/Aurora-Beam-PD-Allocation) and [Aurora 2.2+ Missile Warfare](https://www.navalgazing.net/Aurora-22-Missile-Warfare) (version 2.2–2.5, 2024): point defence allocation, accuracy and overkill.
- [Naval Gazing Aurora Tutorial, part 7](https://www.navalgazing.net/Aurora-Tutorial-Part-7) (version 1.x, 2020; tracking and CIWS; ideas only).
- [Aurora wiki: C-Basic Beam Warship Tutorial](https://www.aurora4x.net/wiki/index.php/C-Basic_Beam_Warship_Tutorial) (turrets and tracking; older C# version).

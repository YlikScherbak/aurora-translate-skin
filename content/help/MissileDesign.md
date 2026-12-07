---
window: MissileDesign
title: Missile Design
opened_from: "Toolbar of the main window, icon 9 (rocket on a launcher); hotkey Ctrl+F10; also the Missile Design button in Create Component Project"
level: advanced
related: [CreateProject, ClassDesign, FleetWindow, Economics]
---

## Summary
Here you design missiles: anti-ship missiles, anti-missile missiles, decoys and special missiles. You divide the missile's size between warhead, engine, fuel and sensors, and the window shows speed, range, cost and hit chance.

## When you need it
Not in the first years. Open it when you want missile warships, missile defence, or buoys and sensor drones. Your empire also needs Ordnance Factories to build the missiles and magazines on ships to carry them.

## Layout
- **Missile parts** (left): one row per part with its size in {{Missile Size Points}} (MSP) and the resulting value. The most important are [[MissileDesign/lblWarheadStrength]], [[MissileDesign/label6]] (Fuel Capacity) and the sensors ([[MissileDesign/label9]], [[MissileDesign/label10]], [[MissileDesign/label11]], [[MissileDesign/lblGeo]]). Tick boxes add special abilities, for example [[MissileDesign/label7]] (Terminal Guidance) or [[MissileDesign/label12]] (Retarget Capability).
- **Engine** (top middle): the engine power drop-down ([[MissileDesign/cboEnginePower]]) and the engine size drop-down ([[MissileDesign/cboEngineSize]]). Below them: [[MissileDesign/label28]], [[MissileDesign/label4]], [[MissileDesign/label13]] and [[MissileDesign/label31]].
- **Second stage** (middle, [[MissileDesign/cboSecond]]): a smaller missile that this missile releases near the target, with [[MissileDesign/label35]] and [[MissileDesign/label36]].
- **Your missile technology** (right, [[MissileDesign/lstvMissileTech]]): warhead strength per MSP, engine power per MSP, sensor strength per MSP and other values from research. They decide how good a missile of a given size can be.
- **Load Previous** (top, [[MissileDesign/label3]]): start from an existing design.
- **Name and result** (bottom middle, [[MissileDesign/txtMissileName]] and [[MissileDesign/txtMissileSummary]]): the missile's name, size, speed, range, flight time, cost, chance to hit against targets of different speed, and the minerals it needs.
- **Buttons:** [[MissileDesign/cmdCreate]] creates the design as a research project; [[MissileDesign/cmdCompanyName]] picks a new manufacturer name; [[MissileDesign/chkFreezeName]] keeps the name you typed.

## Key actions
1. **Design an anti-ship missile** (method of "Babby's First ASM", version 3.x):
   - Choose the warhead size that gives a warhead strength of 9 (or 16 or 25).
   - Make the missile about three times the warhead size, rounded up to a launcher size you can build, then one size larger.
   - Choose the highest engine power. Give the engine all the remaining space except a little fuel, and check the range; aim for at least 2 million km.
   - If the range is short, make the engine a little smaller and move the space to fuel. When the fuel reaches one third of the engine, lower the engine power instead.
   - Press [[MissileDesign/cmdCreate]], then research the missile on [[Economics/tabResearch]].
2. **Design an anti-missile missile** (method of "Babby's First AMM"):
   - Wait until you have researched better warheads than the starting one.
   - Warhead strength 0.5. A small warhead still destroys a missile up to twenty times its strength.
   - Highest engine power, fuel 0.01, the largest engine that keeps the total at 1.00 MSP.
   - Move fuel from the engine in steps of 0.01 until the flight time is at least 75 seconds.
   - Fire it from size 1 launchers with a missile fire control and an active sensor of resolution 1.
3. **Build missiles:** on [[Economics/tabIndustry]], choose the ordnance project type and the missile. Ordnance Factories build them.
4. **Load missiles on ships:** set the load in [[ClassDesign/OrdnanceFightres]], then give the ships a load order at a colony with missiles.

## Beginner tips
- The missile size must match the size of the ship's launchers. Decide one size and design launchers and missiles together.
- Read "Babby's First ASM" and "Babby's First AMM" on the official forum: they walk through a first design step by step for this version.
- Missiles need an {{Active Sensor}} contact and a missile {{Fire Control}} to be launched at a target.
- Missile engines use Gallicite and Boronide, warheads use Tritanium. A large missile stock is a large mineral cost.
- Every missile design is a research project. Designing many small variations wastes research points.
- Design the launcher and the missile fire control at the same time as the missile, in [[CreateProject]]. A box launcher is small but cannot reload from the magazine during a battle.
- With early technology, anti-missile missiles are weak. A 3.3 tutorial advises waiting for better warhead and engine technology before relying on them.
- Missiles of 6 MSP or smaller are all detected as if they were size 6. Size your anti-missile sensors for that.

### Optional parts (since version 2.2)
- **Decoys** (0.5 MSP each) look like the real missile to enemy point defence, so the defender needs more hits per missile. Very strong unless the enemy has better electronic warfare.
- **Terminal guidance** (0.25 MSP) raises the chance to hit; good on large anti-ship missiles.
- **Multiple warheads** (0.1 MSP each extra) roll to hit separately; good on anti-missile missiles, usually bad on anti-ship missiles.
- **Retarget capability** (0.5 MSP) lets a missile that missed attack again; best on anti-missile missiles with spare range.
- **ECCM** (0.25 MSP) protects against enemy missile jammers; almost always worth it on anti-ship missiles.
- **Laser warhead** (0.25 MSP) explodes at a distance and does laser-type damage; weak with early technology.

The sizes above come from a 2024 guide for version 2.2–2.5 [OLD VERSION?]; check the values in the window.

### Launchers, magazines and fire controls
- A launcher fires missiles up to its own size. Reduced-size launchers are smaller but reload slower; a box launcher reloads only in a hangar or at a colony, never in battle.
- A launcher holds one missile. Without magazines it fires once. Carry enough for several salvos per launcher.
- One fire control can direct many launchers. Experienced players use one fire control per 4 to 8 launchers and several fire controls per ship, so one hit does not silence the ship.
- A missile is launched only when the target is inside the range of both the missile and its fire control, and an active sensor sees it.
- Ships reload at a colony with a spaceport or an Ordnance Transfer Station, or from a collier (a ship with an ordnance transfer system and magazines). Colliers carry only the missile types you load.

## Common mistakes
- A missile that is too big for your launchers.
- A missile with too little fuel. Check the range against the range of your fire control and sensors.
- Building missile ships without Ordnance Factories or a missile stock at the colony where they reload.
- Many missile sizes in one fleet. Standardise on one anti-ship size and one anti-missile size; every new size needs its own launchers and stock.
- An anti-missile warhead of 0.1. It fails against larger missiles; use 0.5.
- Too few magazines. Empty magazines in the middle of a battle are fatal.
- Forgetting {{Point Defence}}. Enemy missiles need an answer too.
- If you opened [[CreateProject]], [[TurretDesign]] or [[GroundUnitDesign]] after this window, older versions could create the wrong design. If a created missile looks wrong, close all design windows and open a fresh Missile Design window [UNVERIFIED: may be fixed in 3.x].

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`) and a screenshot of the Missile Design window.
- [Babby's First ASM](https://aurora4x.com/t/babbys-first-asm-a-walkthrough-of-missile-design-basics-for-new-players/1305) (version 3.x).
- [Babby's First AMM](https://aurora4x.com/t/babbys-first-amm-a-walkthrough-of-anti-missile-missile-design-basics-for-new-players/1484) (version 3.x).
- [Aurora v2.2.0 Patch Notes](https://aurora4x.com/t/aurora-v2-2-0-patch-notes-november-26th-2023/27) (missile design overhaul: decoys, multiple warheads, terminal guidance).
- [Naval Gazing: Aurora 2.2+ Missile Warfare](https://www.navalgazing.net/Aurora-22-Missile-Warfare) (version 2.2–2.5, 2024): optional parts and their sizes.
- [Naval Gazing Aurora Tutorial, parts 8, 9 and 12](https://www.navalgazing.net/Aurora-Tutorial-Part-8) (version 1.x, 2020; launchers, magazines, colliers; ideas only).
- [Aurora wiki: Active Sensor Design](https://www.aurora4x.net/wiki/index.php/Active_Sensor_Design) (missiles below size 6 detected as size 6).
- [Aurora v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (Lurker Mode and other options).
- Game database of version 3.3.1 (mineral costs of missile components).
- Defran Strategy, ["Creating Your First Missiles"](https://www.youtube.com/watch?v=MQbTeWlqc64) (version 3.3; notes from subtitles).

# Sources and their value for Aurora C# 3.3.1

Checked on 2026-12-06. Target game version: **3.3.1** (released 14 November 2026; the game title shows "3.31").

## How to read this file

- **Relevance** says how far a source can be trusted for 3.3.1: **high** (written for 3.x or still exact), **medium** (C# but older: ideas hold, screens and some rules changed), **low** (VB6 or unreliable: do not use for interface or numbers).
- **Read** says how the source was read: *full* (pages fetched), *partial*, or *listed* (title only, not opened).
- Pages were read through a summarising fetch tool, not as raw HTML. Any number taken from the web must be checked in the game or in the database before it goes into help text.
- The strongest source for numbers is the game database itself (source 1). Where the database and a guide disagree, the database wins.

## Access problems

- **Old official forum `aurora2.pentarch.org` is gone** (HTTP 525). The author states it is unlikely to return. All old patch notes were reposted on the new forum.
- **New official forum: `https://aurora4x.com`** (opened in early 2026). This is now the main source.
- **Reddit (`r/aurora`, `r/aurora4x`) could not be read at all** from the tools: fetches are blocked and searches returned nothing usable. Nothing in the content comes from Reddit. See "For the user to open by hand" below.
- **YouTube videos were not watched** and no transcripts were read. Only titles and episode order are known.

## A. Primary sources

| # | Source | Version | Relevance | Read | Notes |
|---|---|---|---|---|---|
| 1 | Game database, copy of `_backup\AuroraDB.db.orig` (`content\_work\AuroraDB.copy.db`) | 3.3.1 | **High** | full (SQL) | Exact costs, worker needs, mineral needs, technology names and costs, order names, start-of-game state. Does not explain rules or the interface. |
| 2 | Interface strings `lang\aurora.pot` and `docs\content-tz\windows-inventory.md` | 3.3.1 | **High** | full | Exact window, tab and button names as they are in this version. Only what was on screen when collected. |
| 3 | [Patch Notes category](https://aurora4x.com/c/patch-notes/6), Steve Walmsley | 1.0 to 3.3.1 | **High** | partial | The author's own change lists. The only reliable record of what changed after 2.5. |
| 4 | [v2.6.0 Patch Notes](https://aurora4x.com/t/aurora-v2-6-0-patch-notes-september-6th-2025/23) | 2.6.0 | **High** | full | Largest change after 2.5: standing orders, refuelling, colonists, low-gravity rules, Class Design layout. |
| 5 | [v2.7.0 Patch Notes](https://aurora4x.com/t/aurora-v2-7-0-patch-notes-october-30th-2025/48) | 2.7.0 / 2.7.1 | **High** | full | Research field renames, cargo shuttle warning, civilian mining on by default. |
| 6 | [v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) | 3.0.0 | **High** | full | New look, Light Naval, Light Naval Shipyard, repeat shipyard tasks, Engineering Projects, new Economics tabs, configurable interrupts, Lagrange point modes. |
| 7 | [v3.1.0 Patch Notes](https://aurora4x.com/t/aurora-v3-1-0-patch-notes-november-3rd-2026/1268) | 3.1.0 | **High** | full | Ground Unit Projects, OOB Chart, Create Colony fix. |
| 8 | [v3.2.0 Patch Notes](https://aurora4x.com/t/aurora-v3-2-0-patch-notes-november-5th-2026/1302) | 3.2.0 | **High** | full | "Game Saved" event, rename clean-up. |
| 9 | [v3.3.0 Patch Notes](https://aurora4x.com/t/aurora-v3-3-0-patch-notes-november-10th-2026/1335) | 3.3.0 | **High** | full | 64-bit, body graphics, commander automated assignment on by default. |
| 10 | [v3.3.1 Patch Notes](https://aurora4x.com/t/aurora-v3-3-1-patch-notes-november-14th-2026/1386) | 3.3.1 | **High** | full | Fixes; terraforming terrain re-roll; standing orders respect "Assume Jump-Capable". |
| 11 | Older patch notes on the same forum: [1.13](https://aurora4x.com/t/aurora-v1-13-0-patch-notes-april-21st-2021/30), [2.0](https://aurora4x.com/t/aurora-v2-0-0-patch-notes-august-6th-2022/28), [2.1](https://aurora4x.com/t/aurora-v2-1-0-patch-notes-august-15th-2022/26), [2.2](https://aurora4x.com/t/aurora-v2-2-0-patch-notes-november-26th-2023/27) | 1.13 to 2.5.1 | **High** (as history) | partial | Needed to judge which parts of old guides are stale. |

## B. Tutorials written or recorded for 3.x

| # | Source | Version | Relevance | Read | Notes |
|---|---|---|---|---|---|
| 12 | [Tutorial Playthrough Series](https://aurora4x.com/t/tutorial-playthrough-series-defran-strategy/1366), Defran Strategy (video, "New Game #1–5") | 3.2 to 3.3 | **High** | listed | The only current video series. Episode order: starting the game, first colonies, mining Sol, preparing to leave Sol, exploring the galaxy. Videos not watched. |
| 13 | [General Tutorials](https://aurora4x.com/t/general-tutorials-defranstrategy/1396) and [Ship Design Tutorials](https://aurora4x.com/t/ship-design-tutorials-defranstrategy/1417), Defran Strategy (video) | 3.3 | **High** | listed | Not watched. |
| 14 | [Babby's First Warship](https://aurora4x.com/t/babbys-first-warship-a-walkthrough-of-military-ship-design-for-new-players/1310), skoormit | 3.x | **High** | full | Step-by-step first warship with rules of thumb. |
| 15 | [Babby's First ASM](https://aurora4x.com/t/babbys-first-asm-a-walkthrough-of-missile-design-basics-for-new-players/1305) and [First AMM](https://aurora4x.com/t/babbys-first-amm-a-walkthrough-of-anti-missile-missile-design-basics-for-new-players/1484), skoormit | 3.x | **High** | listed | To read in stage B/D for Missile Design help. |
| 16 | [Tutorial: Sensors](https://aurora4x.com/t/tutorial-sensors/1575), nakorkren | 3.x | **High** | full | Sensor range formulas and practice. |
| 17 | [Tutorial: Make An Army (plus boarding)](https://aurora4x.com/t/tutorial-make-an-army-plus-boarding/1567), Garfunkel | 3.x | **High** | listed | To read in stage B for Ground Forces help. |

## C. Community material for earlier C# versions

| # | Source | Version | Relevance | Read | Notes |
|---|---|---|---|---|---|
| 18 | [Naval Gazing Aurora Tutorial, parts 1–14](https://www.navalgazing.net/Aurora-Tutorial-Part-1), bean | C# 1.9–1.11 (2020) | **Medium** | partial (parts 1–6, 9, 10, 12) | Best written early-game route. Stale: standing orders screen, refuelling hubs, fighter rules, missile design, jump drive design, all screenshots. |
| 19 | [7w1 tutorial, parts 0–5](https://7w1.github.io/posts/tutorial0/) | C# 1.13 / 2.1.1 (2023) | **Medium** | partial | Good click-by-click first hours. Stale: standing orders screen, refuelling orders. |
| 20 | [The Trial: Lessons Learned](https://aurora4x.com/t/the-trial-lessons-learned/1038), pappy_reen | about 2.7.1 | **Medium–high** | full | Freighter, mining and survey economics from a careful test game. |
| 21 | Forum threads: [best way to learn](https://aurora4x.com/t/what-is-the-best-way-to-learn-to-play-aurora-4x/1102), [written tutorials](https://aurora4x.com/t/good-written-tutorials-for-beginners/746), [guide recommendations](https://aurora4x.com/t/guide-recommendations/382) | 2.7.1 | **Medium** | full | Players rate the other sources and give rules of thumb. The third thread contains spoilers about hidden factions; do not copy those parts. |
| 22 | [Aurora 4x Documentation Archive](https://aurora4x-docs.vercel.app/) ([thread](https://aurora4x.com/t/aurora-4x-documentation-archive/124)), Zion | change lists to 3.0 | **High** (as reference) | not readable | The site needs a browser with scripts. Change lists sorted by topic. |
| 23 | [Aurora wiki](https://www.aurora4x.net/wiki/index.php/Main_Page): [Tutorials index](https://www.aurora4x.net/wiki/index.php/Tutorials), [Minerals](https://www.aurora4x.net/wiki/index.php/Minerals), [Colonization for Beginners](https://www.aurora4x.net/wiki/index.php/Colonization_for_Beginners) | mixed | **Medium** | partial | The Tutorials index marks each page as C#, VB6 or version-independent. Minerals page is C# and current. |
| 24 | Wiki pages marked VB6: Quickstart for Beginners, Tips for beginners, FAQ, Glossary, One Newbie's Guide to a Conventional Start, New Game | VB6 | **Low** | partial | Do not use for the interface. Signs of a VB6 guide: F-key windows, "task groups", "teams", "PDC", "warp points", `Stevefire.mdb`. |
| 25 | [Aurora C# unofficial manual v0.1.4](https://dokk.org/library/aurora_csharp_unofficial_manual_v0.1.4) ([PDF releases](https://github.com/Pawel82S/Aurora-C-Sharp-manual/releases)) | C# 1.11–1.12 (2020) | **Low** | partial | A compilation of the author's 2018–2020 design posts. Not a beginner guide; its tips sections are empty. |
| 26 | MO Chad, ["Complete Beginner's Guide" playlist](https://www.youtube.com/playlist?list=PLLhsp-kPC2hgcTc_jY00zUI5lCGyi1IbS) (video) | 2.7.1 | **Medium** | listed | Not watched. |
| 27 | Other video authors named in old lists (SerBeardian, Quill18, Enter Elysium and others) | unknown, mostly old | **Low** [UNVERIFIED] | listed | Version not confirmed. Treat as outdated. |

## C2. Added in stage B

| # | Source | Version | Relevance | Read | Notes |
|---|---|---|---|---|---|
| 29 | [Aurora v1.0 Launch Documentation](https://aurora4x.com/c/patch-notes/6) (raw text: `aurora4x.com/raw/40`) and [v1.11 notes](https://aurora4x.com/c/patch-notes/6) (`raw/36`) | 1.0 / 1.11 | **Medium–high** | full | The author's description of every C# window when the game was released. Most layouts still hold; checked against 3.3.1 interface strings before use. Source of the hotkey list (marked unverified for 3.3.1). |
| 30 | Forum "Player Questions" threads, for example [976](https://aurora4x.com/t/976), [1218](https://aurora4x.com/t/1218), [1091](https://aurora4x.com/t/1091), [445](https://aurora4x.com/t/445), [1283](https://aurora4x.com/t/1283), [1507](https://aurora4x.com/t/1507), [1555](https://aurora4x.com/t/1555) | 2.7.1 – 3.3 | **Medium–high** | full | Answers by the author and experienced players on standing orders, combat, events, governors. |
| 31 | `aurora4x-reference.vercel.app` | — | **Do not use** | not read | The forum warns that it is unchecked AI output (thread 1242). Not the same as source 22. |

The forum search does not work for anonymous visitors (rate limit), so threads were found through category listings.

## C3. Video notes (prepared by another AI from English subtitles)

| # | Source | Version | Relevance | Read | Notes |
|---|---|---|---|---|---|
| 32 | Defran Strategy, "Aurora 4x Uncut: New Game", episodes 1–15 (episode 1: [bFsqj-18R8U](https://www.youtube.com/watch?v=bFsqj-18R8U); all links in `_work\video-notes\00-index.md`) | 3.2 (ep. 1–2), 3.3 (ep. 3–15) | **High** for procedures, **low** for exact labels | notes only | A full campaign from a conventional start with custom settings (research and terraforming at 20%), so its numbers are not a baseline. Episodes 9–15 involve combat with hostile factions; only generic warnings were taken from them. Episodes 16–18 had no subtitles. |
| 33 | Defran Strategy, "Aurora 4x: Tutorials": [How to Start Outside of Sol](https://www.youtube.com/watch?v=sRNxVh3InPk), [How to Terraform](https://www.youtube.com/watch?v=JZeW73SlPhg), [Naval Organisation Overview](https://www.youtube.com/watch?v=XWQpyi6WZ9k), [How to Do Logistics](https://www.youtube.com/watch?v=9USnvc88DKg) | 3.3 | **High** | notes only; frame of the third checked in Chrome | Tutorials 5–6 had no subtitles. |
| 34 | Defran Strategy, "Aurora 4x: Ship Design Tutorials": [Getting to Grips with the Interface](https://www.youtube.com/watch?v=nZrAUxSk_NE), [How to Design a Basic Warship](https://www.youtube.com/watch?v=tw-fmDf4cCQ), [Creating Your First Missiles](https://www.youtube.com/watch?v=MQbTeWlqc64) | 3.3 | **High** | notes only | |
| 35 | Defran Strategy, "Aurora 4x: Ground Force Tutorials": [Basic Fundamentals](https://www.youtube.com/watch?v=zVov5bTgzvY), [Designing Planetary Defence Forces](https://www.youtube.com/watch?v=FGwGCN9x16I) | 3.3 | **High** | notes only | |

All notes were prepared by another AI from English auto-subtitles (24 videos, `_work\video-notes\`). Interface names in them are "heard"; exact labels were checked on video frames where they matter (see below).

New facts from the full set, each confirmed by a second source:
- Low gravity means gravity below the species minimum, 0.1 g for humans (T02 07:39; species data in the database: human gravity 1 ± 0.9). Such a colony needs double infrastructure (N07 44:58; v2.6 patch notes).
- Jump point stabilisation: a ship or a towed station with the module, order "Stabilise", about 180 days for the standard module, commander bonuses shorten it, both ends must be stabilised for civilian traffic (N06 17:35–19:02; database: module values 180 and 360; patch notes 2.6).
- Spaceport = refuelling + ordnance transfer + cargo shuttle station (database flags); a refuelling station arrives without fuel (N07 15:00; T04 25:10).
- Maintenance needs facilities for all tonnage in orbit and an MSP stock; a station with maintenance modules and a recreational module serves as a forward base with shore leave (T04 26:00, N15 26:00–27:25; database component list).
- Colonist settings: Stable from about ten million people; Military Restricted bars all civilians (T04 13:00–13:45; forum thread 849).
- Terraforming for humans: oxygen 0.1–0.3 atm and at most 30 percent; about 20 percent hydrosphere; water vapour adds hydrosphere (T02 06:00, 12:00, 19:00; database species data: oxygen 0.2 ± 0.1).
- Create Fleet button when an admin command is selected (T03 02:46; Chrome frame).

Facts confirmed by these notes together with another source:
- A mass driver moves 5,000 tons of minerals per year (episodes 3 and 4; Aurora wiki). Closes open question 4.
- The commercial engine rule: 25 HS or more and power 50% or less (episode 2; game database).
- Matching a scientist to the field multiplies the bonus by four (episode 1; Naval Gazing).
- Civilian mining complexes start to appear once you have population or infrastructure on another body; one complex equals ten automated mines; you buy or tax its minerals (episode 3; game database installation list).
- First colony order shown: create the colony, ship infrastructure, check supported population, then ship colonists (episode 2; Naval Gazing).
Frames checked directly in Chrome at full resolution (1080p), 2026-12-06:
- Main window toolbar, episode 1 at 14:05: 27 icons. Their meaning comes from the icon files in the game folder `Icons\*.svg` (ColonySummary, Industry, Mining, Research, Wealth, Class, Project, Fleet, MissileDesign, Turret, GroundForces, Commanders, Medals, Race, System, Galactic, Comparison, Intelligence, Technology, Survey, Sector, Events, RefreshTactical, Save, Game, SM, Auto), rendered with the game's own `Svg.dll` and matched one to one with the frame.
- Naval Organization, Movement Orders, episode 2 at 22:10: Add Move, Remove Last, Remove All, Repeat Orders, Create Template, Delete Template, Create Fleet WP; bottom row Create Sub Fleet, Set Speed, Auto Fleet FC, Rename, Detach, Active On, Detach Escorts, Recall Escorts, Award Medal, OOB Chart, Refresh, Delete, Collapse All.
- Naval Organization, Standing Orders, episode 5 at 17:55: order tree (Survey, Logistics, MoveTo, Load and Unload), condition list, template list, current orders; Add Standing, Add Conditional, Set FWP, Create Template, Load Template, Delete Template, Move Up, Move Down, Delete Order, Delete All.
- Economics, Research tab, episode 1 at 11:40: field drop-down next to "Matching Scientists Only"; buttons Create Project and Add to Queue.
- Create Component Project, episode 1 at 17:15: race and component type drop-downs, option drop-downs, rules box, name fields, result text; buttons Create, Prototype, Company Name, Missile Design, Turret Design, GU Design.

- Labels heard in the videos that are missing from the inventory: "Research Proto" (Class Design), "Create Template" (Standing Orders), "Create Admin Command", "Retool", "Load Installation", "Create Org", continuous time advance (automatic turns).

## C4. Added after stage D (2026-12-06)

| # | Source | Version | Relevance | Read | Notes |
|---|---|---|---|---|---|
| 36 | [Aurora 4x Documentation Archive](https://aurora4x-docs.vercel.app/) — raw topics at `https://aurora4x-docs.vercel.app/current/<topic>.md` | the game author's own posts 1.0–3.x, grouped by topic, marked by version | **High** | partial, in Chrome: maintenance, logistics, civilians, diplomacy, naval-organization, new-game-setup, user-interface, fleet-movement, ship-components, ground-combat, ground-forces | Approved by the author on the forum (thread 124). Not the same as `aurora4x-reference.vercel.app` (source 31, do not use). Topic slugs found so far: logistics, colonies, civilians, wealth-and-mining, planetary-installations, shipyards, naval-organization, missiles-and-launchers, sensors-and-contacts, terraforming, diplomacy, intelligence-gathering, new-game-setup, automatic-research, ground-forces, ground-combat, maintenance, engines, ship-components, medals-and-achievements, direct-fire-weapons, text-summaries, nomenclature, star-system-design, alien-races, user-interface, ruins, aether-rifts, space-stations, fleet-movement. |
| 37 | [Naval Gazing: Aurora 2.2+ Missile Warfare](https://www.navalgazing.net/Aurora-22-Missile-Warfare) and [Beam PD Allocation](https://www.navalgazing.net/Aurora-Beam-PD-Allocation) | 2.2–2.5 (2024) | **Medium–high** | full | Missile parts since 2.2, point defence allocation. ECM numbers predate 2.6. |
| 38 | Naval Gazing tutorial parts 7–14 and "Advanced Missile Warfare" | 1.9–1.12 (2020) | **Medium** (ideas) | full | Logistics in the field, carriers, ground forces, late game. The author calls parts 7–8 and the advanced article outdated by 2.2. |
| 39 | Forum guides 1305, 1484, 1567 (all posts, screenshots of 1567) | 3.x | **High** | full | Missile and anti-missile procedures; invasion and boarding examples. |
| 40 | Aurora wiki: [C-Basic Beam Warship Tutorial](https://www.aurora4x.net/wiki/index.php/C-Basic_Beam_Warship_Tutorial), [Combat Overview](https://www.aurora4x.net/wiki/index.php/Combat_Overview), [Active Sensor Design](https://www.aurora4x.net/wiki/index.php/Active_Sensor_Design), [Armour and Shields](https://www.aurora4x.net/wiki/index.php/Armour_and_Shields) | C# 1.x / version-independent | **Medium** | partial | Checklist before a fight; sensor rules; shields and armour. Interface names are old ("Beam Fire Control", "Energy Weapons"). |

Facts closed with these sources (each with a second source):
- **Civilian mining colonies** (author, civilians 1.0): need two colonies with population or infrastructure; site = at least 10,000 t Duranium at accessibility ≥ 0.7, a system with a colony of ten million, within 80 AU of the star; chance per construction phase grows with annual wealth. Second source: video N03 and the 3.0 CMC tab.
- **Maintenance** (author, maintenance 1.0): capacity of all facilities and modules at one location is added up; excess tonnage gives partial maintenance; MSP per year = class cost / 4, in overhaul = class cost; overhaul also at deep-space maintenance locations; abandoning overhaul gives penalties for 30 days; MSP minerals Duranium 0.1, Uridium 0.05, Gallicite 0.1 per MSP. Second source: the start-of-game Mining tab (2,400 / 1,200 / 2,400 t for 24,000 MSP).
- **Naval Headquarters range** (author, naval-organization 1.0): each doubling of levels adds one jump. Second source: Naval Gazing part 11.
- **Starting build points** = two years of wealth, usable for ships and ground formations (author, new-game-setup 1.0).
- **Hotkeys** F2–F12, Ctrl+F2–F12, Alt+F11/F12 (author, user-interface 1.10; never replaced in the archive). Second source: Babby's First Warship (3.x) uses F5.
- **Jump drives** (author, ship-components 2.4): designed by jump capability; the "Target Tons Multiplier" only sets the step; a commercial drive is sized like a military one at 20% capability.
- **Diplomacy basics** (author, diplomacy 1.0–3.0): communication needs mutual detection and both sides trying; diplomacy module (database: 30 HS, 300 BP, 50 crew); diplomatic points, treaties, protection status.
- **Ground combat** (author, ground-combat 1.0): four field positions, supply for ten rounds, fortification divides hit chance, attacking loses fortification. Second source: videos G01–G02.

Closed by a web search on 2026-12-06 (the archive is also readable with plain `curl`, no browser needed):
- **Shore leave** (author, [v2.6.0 patch notes](https://aurora4x.com/t/aurora-v2-6-0-patch-notes-september-6th-2025/23), raw `aurora4x.com/raw/23`): a colony of 50,000 people or a recreational facility; shore leave reduces deployment time at 10 × elapsed time, multiplied by current crew / class crew; replacement crew only at a colony of one million. Second source: archive colonies (deep space populations give shore leave "if a sufficient population is available"), user-interface (fix for shore leave on under-crewed ships).
- **Instant points persist** (author, archive new-game-setup): the "no research" game option says all technology can still be researched with the Instant button and Starting Tech Points, and salvaged wrecks may add instant research points — so the pool is a running total during the game. Second source: the database stores it as a race field (`FCT_Race.StartTechPoints`), not a one-time setup value. Not tested by advancing time.
- **Sector creation** (author, archive star-system-design 1.10 fix: "Sector will be generated at new location if Sector Command moved by freighter"): the sector is created automatically at the colony with a Sector Command. Second source: database table `FCT_SectorCommand` keyed by `PopulationID`; installation 1,200 BP, no workers.
- **Light Naval Shipyard and squadrons** (author, [v3.0.0 patch notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) and [v2.0.0 notes](https://aurora4x.com/t/aurora-v2-0-0-patch-notes-august-6th-2022/28)): L yard, same cost as naval, 1,000 t per slipway fixed, only Add Slipway, no retooling for any ship ≤ 1,000 t; ships ≤ 1,000 t get full commander bonuses; a squadron is an administrative split of one mothership's hangar ("Create Squadron", "Land on Specified Mothership as Squadron").

## D. The erikevenson manual — use with care

| # | Source | Version | Relevance | Read | Notes |
|---|---|---|---|---|---|
| 28 | [Aurora 4X Manual](https://erikevenson.github.io/aurora-manual) ([repository](https://github.com/erikevenson/aurora-manual)) | 2.7.1, with some "2.8.0" notes (features that shipped as 3.0.0) | **Low–medium** | partial (about half of the chapters) | See below. |

- The manual states that it is written by an AI and that many claims are not verified. Its README quotes the game's author warning players about its accuracy. Forum regulars call it unreliable.
- It was last really updated in February–March 2026, so it knows nothing about 3.0–3.3.1 as released.
- Its numbers that come from the database (installation costs, technology costs) match our database copy and are fine.
- Its interface labels, order names and behaviour rules are weak, and pages contradict each other. Examples found: it says the game both does and does not auto-save; it gives two different rules for research facilities per project; it still mentions Refuelling Hubs and low-gravity infrastructure, both removed in 2.6.
- **Rule for our content:** never use this manual as the only source for a fact. Use it for structure and ideas, then confirm in the database, the patch notes or the game.

## What changed after 2.5 that makes older guides wrong

Use this list to filter anything taken from sources 18–28.

| Area | Now (3.3.1) | Old guides say | Since |
|---|---|---|---|
| Standing and conditional orders | Any number of orders per fleet in priority lists; checked on every increment longer than one minute | Two fixed slots ("primary" and "secondary") | 2.6 |
| Refuelling | No Refuelling Hubs; Refuelling System is a 2,000 ton component; orders "LG: Replenish at Colony", "LG: Refuel from Tanker", "Transfer Fuel and Return" | "Refuel from Colony or Hub", 500 ton system, 100,000 ton hub | 2.6 |
| Low gravity | No low-gravity infrastructure; low-gravity bodies need double normal infrastructure | "LG Infrastructure" as a separate installation | 2.6 |
| Civilian colonists | "Colonisation Pressure" decides how many colonists civilians move; shipping line tax on the Wealth tab | Fixed rules by population size; shipping dividends | 2.6 / 2.7 |
| Small ships | One group, "Light Naval", 1,000 tons or less; built by Light Naval Factories or a Light Naval Shipyard | Fighters (500 tons or less) and FAC; Fighter Factories | 3.0 |
| Shipyards | Four types: Naval, Commercial, Light Naval, Repair Yard; a count box repeats a build task | Two types; one task at a time | 1.13 / 3.0 |
| Research fields | "Direct Fire Weapons", "Missiles"; "Direct Fire Control" | "Energy Weapons", "Missiles / Kinetic Weapons", "Beam Fire Control" | 2.7 |
| Engine names | Nuclear Radioisotope, Nuclear Thermal, Nuclear Pulse, Nuclear Gas-Core, Ion… | "Improved Nuclear Thermal" and other shifted names | 2.0 |
| Jump drives | Designed by jump capability in tons | Designed by size and efficiency | 2.4 |
| Missiles | No agility; decoys, multiple warheads, terminal guidance; jammers split into three types | Agility; ECM on missiles | 2.2 |
| Stabilised jump points | Shown with "(S)" | "Jump gate", "(JG)" | 2.6 |
| Lagrange points | Three modes on the orders tab: Manual LP, Plotted LP, Dynamic LP | One checkbox | 3.0 |
| Commanders | Automated assignment on by default; promotions on demand | Manual assignment; fixed promotion ratios | 2.0 / 3.3 |
| Interrupts | Chosen per event type in the Events window | Fixed | 3.0 |
| Industry tab | Engineering Projects and Ground Unit Projects let factories develop one design without research facilities | Research facilities only | 3.0 / 3.1 |
| Economics tabs | Empire Logistics, CMC Potential, Mineral Data, POWs exist | Not mentioned | 2.6 / 3.0 |
| Class Design | Components in eight groups, hull categories, crew quarters design efficiency (CDE), cyan prototypes | Flat component list | 2.6 / 3.0 |
| Look of the game | Dark theme, single-colour icons, colours from `AuroraConfig.xml` | Blue-grey Windows look with coloured icons | 3.0 |
| Research costs | Very expensive technologies grow about 60% per level | Cost doubles every level | 3.0 |
| Combat timing | Weapons recharge before movement | — | 3.0 |
| Decimal numbers | Always typed with a period | Depends on Windows settings | 2.7 |

Version 3.4.0 is in development and not released. Its features (new map graphics, Survey Report window and others) must not appear in the content.

## Facts confirmed in the database copy (3.3.1)

These can be used without the [UNVERIFIED] mark.

- Start of the "Example Game": Earth with 1,000 million people; 40 research facilities; 800 construction factories; 800 mines and 160 automated mines; 200 fuel refineries; 200 ordnance factories; 80 light naval factories; 300 maintenance facilities; 400 financial centres; 8 ground force construction complexes; 2 military academies; 7 deep space tracking stations; 1 each of mass driver, naval headquarters, spaceport, refuelling station, ordnance transfer station, cargo shuttle station; 200 infrastructure.
- Eight shipyards with no class assigned: four naval (5,000 / 9,000 with two slipways / 12,000 / 13,000 tons) and four commercial (56,000 / 64,000 with two slipways / 80,000 / 104,000 tons).
- No ships, no ship classes, no ground units, no research projects, no construction projects. Five empty fleets (Battle, Survey, Cargo, Colony, Shipyard) under one admin command.
- 160,000 instant research points and 86,100 instant build points to spend. 30,820 wealth. 24 million litres of fuel and 60,000 maintenance supplies.
- 400 commanders (261 naval, 110 ground, 16 administrators, 13 scientists), none assigned.
- Known technology is the Trans-Newtonian baseline: Nuclear Radioisotope Engine, no jump technology, only conventional geological survey sensors.
- Sol: only Earth is surveyed; 4 jump points exist and none is found yet; about 480 asteroids, 100 moons and 27 comets.
- Base rates: research 200 RP per facility per year; construction 10 BP per factory per year; mining 10 tons per mine per year (before accessibility); fuel 40,000 litres per refinery per year; shipbuilding 400 BP per slipway per year; maintenance facility supports 1,000 tons and makes 20 MSP per year; ground force construction 250 BP per complex per year.
- Workers per installation: 50,000 for factories, mines, refineries, maintenance facilities and financial centres; 1 million for a research facility or a ground force construction complex; 125,000 for a terraforming installation; none for automated mines, mass drivers, tracking stations, academies, spaceports.
- Build cost and minerals of every installation; cost and prerequisites of every technology; names of all movement orders and standing orders; names of interrupt events; commander bonus types; ground unit base types.
- A military flag exists per component; all weapons, reactors, shields, magazines and fire controls are military; engines and sensors can be either.
- Geological and Gravitational Survey Sensors are military components (250 tons each). Cargo holds, cargo shuttle bays, cryogenic transport, fuel tanks, refuelling systems, sorium harvesters, terraforming modules, orbital mining modules, jump point stabilisation modules and troop transport bays are not military.
- Commercial engine rule, stated by the game itself (note of the Engines research category, `DIM_ResearchCategories`): "Engines of 25 HS or greater with Power -50% or lower are classed as commercial". The same note gives the fuel rule: fuel use grows with the power modifier to the power 2.5 (twice the power means about 5.66 times the fuel). All engines in the database agree with this.
- Fuel refineries: on the Mining tab of the start game, 200 refineries use 4,000 tons of Sorium per year and the Industry tab shows 8 million litres per year, so one ton of Sorium gives 2,000 litres. Maintenance facilities use Duranium, Uridium and Gallicite (2,400 / 1,200 / 2,400 tons per year for 24,000 MSP at the start).
- Component types that the player designs in Create Component Project (categories with `PlayerDefined` = 1): Engines, Power Plants, Jump Drives, Active Sensors, Thermal Sensors, EM Detection Sensors, Direct Fire Control, Missile Fire Control, Lasers, Particle Beam, Meson Cannon, Railgun, Plasma Carronade, High Power Microwave, Gauss Cannon, CIWS, Missile Launchers, Decoy Launcher, Magazine, Shield Generators, Cloaking Device, Miscellaneous Components, New Species.
- Component sizes and capacities: standard cargo hold 25,000 tons of cargo (one factory or mine); Cryogenic Transport 10,000 colonists in 2,500 tons; Cargo Shuttle Bay 500 tons; Refuelling System 2,000 tons; Sorium Harvester 2,500 tons; Terraforming Module 25,000 tons; Orbital Mining Module 5,000 tons; Jump Point Stabilisation Module 50,000 tons and 180 days (the small module: 25,000 tons and 360 days).

## Open questions (not confirmed by two sources)

These are marked [UNVERIFIED] where they appear in the content.

1. ~~Exact conditions for an overhaul and for crew rest~~ — closed (C4).
2. ~~Exact rules for where civilian mining colonies appear~~ — closed (C4).
3. Exact click paths in several windows (creating a fleet, adding a movement order, the toolbar and time buttons of the main window): these controls are not in the windows inventory, so the wording comes from older guides.
5. ~~Whether unspent instant points stay available after time advances~~ — closed from the author's notes (C4); not tested in the game.
6. ~~What exactly counts as a low-gravity body~~ — closed (C4).
7. Anything that only Reddit or videos explain.

## For the user to open by hand (optional)

These would improve stages B–D. None is required for stage A.

1. Defran Strategy "New Game #1–5" videos (3.2/3.3) for exact click paths: `https://www.youtube.com/@DefranStrategy/playlists`.
2. `https://aurora4x-docs.vercel.app/` — change lists by topic (needs a normal browser).
3. Reddit `r/aurora`: new-player threads and the thread where the game's author comments on the erikevenson manual.
4. The "System Body Visuals" post linked from the 3.3.0 patch notes.

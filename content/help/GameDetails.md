---
window: GameDetails
title: Game Information
opened_from: "Toolbar of the main window, icon 25 (gear); also when the game starts"
level: core
related: [TacticalMap]
---

## Summary
The list of games in your database and the settings of each game. Here you start a new game, choose a game to play, and change game-wide options.

## When you need it
At the start, to create or choose a game. Later only to check or change a game option.

## Layout
- **Game list** ([[GameDetails/cboGame]]): the games stored in the database.
- **Game buttons:** [[GameDetails/cmdNew]] starts a new game, [[GameDetails/cmdSelect]] plays the selected game, [[GameDetails/cmdRename]] renames it, [[GameDetails/cmdDelete]] deletes it, [[GameDetails/cmdSave]] saves changed settings.
- **Basic settings:** [[GameDetails/label7]] (Game Name), [[GameDetails/label16]] (Starting Year), [[GameDetails/label3]] (Maximum Number of Systems), [[GameDetails/label19]] and [[GameDetails/label20]] (number of player and computer races), [[GameDetails/label8]] (Construction Cycle Time).
- **Economy and civilians:** [[GameDetails/chkCivilianShippingLinesActive]], [[GameDetails/chkAllowCMC]], [[GameDetails/chkAllowCivilianHarvesters]].
- **Rules:** for example [[GameDetails/chkNoOverhauls]] (no maintenance), [[GameDetails/chkRealisticPromotions]], [[GameDetails/chkPoliticalAdmirals]], [[GameDetails/chkInexpFleets]], [[GameDetails/chkOrb]] (orbital motion), [[GameDetails/chkAutoJumpGates]] (every jump point is already stable).
- **Galaxy:** [[GameDetails/chkUseKnownStars]] (real nearby stars), [[GameDetails/label5]] and [[GameDetails/label6]] (how close new systems are), and the chances of computer races and ruins.
- **Optional dangers:** several options create optional hostile factions and change how strong they are. This help does not describe them; leave the defaults for a first game.
- **SpaceMaster:** [[GameDetails/label14]] and [[GameDetails/label15]] set a password for {{SpaceMaster Mode}}.

## Key actions
1. **Start a first game:** press [[GameDetails/cmdNew]], keep the default settings, choose a {{Trans-Newtonian}} start, and create your race.
2. **Play a saved game:** select it and press [[GameDetails/cmdSelect]].
3. **Make the game easier to learn:** before you start, consider fewer computer races and fewer optional dangers. Players disagree on research speed; the default is a safe choice.

## Beginner tips
- A Trans-Newtonian start is easier than a conventional one: your industry is ready on day one.
- [[GameDetails/chkAutoJumpGates]] makes every jump point usable without stabilisation. It simplifies logistics a lot, but changes the game.
- [[GameDetails/chkNoOverhauls]] removes maintenance. It makes learning easier, but you will not learn an important part of the game.
- Changing settings in a running game is possible for some options. Save first.
- To start somewhere other than Sol, players use {{SpaceMaster Mode}} in a new game: create a habitable system in [[SystemView]], create the race there, then delete the temporary first race. This is for experienced players; a first game in Sol is easier to follow.

## Common mistakes
- Pressing [[GameDetails/cmdDelete]] on the wrong game. Deleting removes it from the database.
- Following an old guide for the new game screen. Many options were added after version 2.0.

## Sources
- Interface strings of version 3.3.1 (`lang\aurora.pot`).
- Game database of version 3.3.1 (settings of the Example Game).
- [Aurora v2.6.0 Patch Notes](https://aurora4x.com/t/aurora-v2-6-0-patch-notes-september-6th-2025/23) and [v3.0.0 Patch Notes](https://aurora4x.com/t/aurora-v3-0-0-patch-notes-november-1st-2026/49) (new game options).
- [What is the best way to learn Aurora?](https://aurora4x.com/t/what-is-the-best-way-to-learn-to-play-aurora-4x/1102) (settings for a first game; version 2.7.1).
- [7w1 tutorial, part 1](https://7w1.github.io/posts/tutorial1/) (new game settings; older version).
- Defran Strategy, ["How to Start Outside of Sol"](https://www.youtube.com/watch?v=sRNxVh3InPk) and ["Starting the Game"](https://www.youtube.com/watch?v=bFsqj-18R8U) (version 3.2–3.3; notes from subtitles).

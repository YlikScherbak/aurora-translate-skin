---
window: CommandersWindow
title: Commanders
opened_from: "Toolbar of the main window, icon 12 (rank badge); hotkey F3; double-click an officer in Naval Organization"
level: core
related: [Economics, FleetWindow, GroundUnitDesign]
---

## Summary
All the named people of your empire: naval officers, ground officers, administrators and scientists. Here you see their skills, assign them to posts and turn automatic assignment on or off.

## When you need it
On the first day, to make sure automatic assignment is on. Later, when you want a specific person in a specific post: the best scientist on an important project, a governor with mining skill on a mining colony, a good captain on your flagship.

## Layout
- **Name field and [[CommandersWindow/chkAutoAssign]]** (top): the selected commander's name, and the switch for {{Automated Assignment}} of the whole empire.
- **Commander tree** (left, [[CommandersWindow/tvCommanderList]]): everyone, grouped by type: officers by rank, scientists by research field, administrators by admin rating. The number in brackets is the size of a group, and retired and dead commanders are at the bottom.
- **Details** (upper middle and right: [[CommandersWindow/lstvCmdrSummary]], [[CommandersWindow/lstvBonus]], [[CommandersWindow/lstvHistory]]): the selected commander's bonuses, current post, career history and medals. [[CommandersWindow/chkStory]] marks a story character, [[CommandersWindow/chkDoNotPromote]] stops promotions.
- **Posts** (lower left, [[CommandersWindow/lstvAssign]], filtered by [[CommandersWindow/cboAssign]]): posts that the selected commander could take, for example ships, colonies or research projects. [[CommandersWindow/chkEligible]] shows only posts the commander qualifies for, [[CommandersWindow/chkAvailable]] shows only posts that are free.
- **Search** (lower right, results in [[CommandersWindow/lstvSearch]]): find commanders by type, rank range ([[CommandersWindow/label1]], [[CommandersWindow/label2]]) and up to four bonuses.
- **Buttons** (bottom): [[CommandersWindow/cmdAssign]], [[CommandersWindow/cmdUnassign]], [[CommandersWindow/cmdRetire]], [[CommandersWindow/cmdReassignNaval]], medals and naming.

### The four types of commander
- **Naval officers** command ships and {{Naval Admin Command}}s. Important bonuses: Survey for survey ships, Crew Training and Tactical for warships, Logistics for supply ships.
- **Ground officers** command ground {{Formation}}s. Their bonuses improve offence, defence, training and other parts of ground combat.
- **Administrators** govern colonies and sectors. Production, Mining, Wealth Creation, Population Growth and Terraforming make a colony better. The admin rating limits how important a post they can hold.
- **Scientists** lead research projects. Each has a research bonus, a field of specialization and a "Max Labs" value. See {{Scientist}}.

New commanders graduate every year from your {{Military Academy}} installations.

## Key actions
1. **Let the game handle posts:** tick [[CommandersWindow/chkAutoAssign]]. This is the default since version 3.3, but check it in older saves.
2. **Put a specific person in a post:** select the commander in the tree, tick [[CommandersWindow/chkEligible]], select the post in the list and press [[CommandersWindow/cmdAssign]] [UNVERIFIED: exact steps].
3. **Free a post:** select the commander and press [[CommandersWindow/cmdUnassign]].
4. **Find the best person for a job:** set the type and the bonus you need in the search area, then sort.
5. **Change a scientist's field:** select a spare scientist and use the change-field button ([[CommandersWindow/cmdChangeField]]), then choose the new field. The scientist loses 75 percent of the bonus, so use someone with a low bonus.
6. **Award a medal:** [[CommandersWindow/cmdAwardMedal]]. Medals are created with [[CommandersWindow/cmdCreateMedal]].

## Beginner tips
- Leave automatic assignment on while you learn. You can still place important people by hand.
- For research, the field of specialization matters much more than the bonus number. A scientist in the right field gets a much higher bonus.
- Governors are assigned in [[Economics/tabGovernor]] too, which is often quicker.
- Promotions happen when a higher post needs someone. You do not have to promote people by hand.
- Administrators gain experience by governing. Give your administrators colonies, even small ones.
- A class with the "No Officers" flag in [[ClassDesign]] gets no commanders. Use it for small or unimportant ships.

## Common mistakes
- Turning off automatic assignment and forgetting to assign people. Ships, colonies and projects without commanders lose their bonuses.
- Putting a scientist on a project outside their field because their bonus number looks high.
- Retiring officers who look weak. Experience in a post improves many of them over time.

## Sources
- Game database of version 3.3.1 (commander types, ranks, bonus types, start-of-game numbers).
- Interface strings of version 3.3.1 (`lang\aurora.pot`) and a screenshot of the Commanders window.
- [Aurora v2.0.0 Patch Notes](https://aurora4x.com/t/aurora-v2-0-0-patch-notes-august-6th-2022/28) (promotions on demand, automated admin command assignment).
- [Aurora v3.3.0 Patch Notes](https://aurora4x.com/t/aurora-v3-3-0-patch-notes-november-10th-2026/1335) (automated assignment on by default).
- [7w1 tutorial, part 2](https://7w1.github.io/posts/tutorial2/) (changing a scientist's field; older version).
- [Administrator experience, aurora4x.com/t/1283](https://aurora4x.com/t/1283) (version 3.0).
- [Aurora 4X Manual, 16.3 Assignments](https://erikevenson.github.io/aurora-manual/16-commanders/16.3-assignments.html) (order of automatic ship assignment; version 2.7.1, used with care).

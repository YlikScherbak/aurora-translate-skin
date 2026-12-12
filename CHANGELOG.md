# Changelog

## 1.0.7

Back to what was agreed with Aurora's author: colours, fonts and the high-DPI fix, translation,
static help and the newcomer goals, and two layout fixes only (tab rows wrap, windows are moved
back onto the screen). Removed:

- **Ship class templates** (starter set, import and export in the launcher): the skin no longer
  writes the game's template tables. Templates already installed stay in your database as the
  game's own; manage them in Class Design (Class Templates tab).
- **Events on the tactical map** drawn by the skin: the game draws them itself again (in English,
  in its own colours). `--no-map-events` is gone.
- **Help that opened windows**: the help no longer opens a game window, switches a tab or brings a
  window to the front. A blue name outlines the control if its window is open; for a control on
  another tab it outlines that tab and says which one. "Open window" is gone from the help bar.
- **Layout changes beyond the two agreed**: a window is no longer made taller for extra tab rows
  (shorter translation variants are used, else the log names the tabs); a label no longer widens
  for the Segoe UI font (the game's font stays where Segoe UI does not fit); a message box is no
  longer resized (a translation that does not fit the box leaves the English text).

Fixed:

- **The original database copy**: switching the database language and `db-translate.ps1` use
  `_backup\AuroraDB.db.orig`, which was never made. The launcher now makes it before its first
  change, with the texts put back to English first (also for a database translated by an older
  version); `db-translate.ps1 -Restore` makes it too.
## 1.0.6

- **The newcomer path is in the help**: "Newcomer path" is the first page of the help window (`content\newcomer-path.md`, the first fifty years step by step). F1 in a window that has no help of its own opens it.
- **Links between help pages**: a link to a control of another window opens that window and its help at the right tab; Back returns to where you were.
- Russian and Portuguese (Brazil): the newcomer path is translated (370 paragraphs).
- **Fixed: event translation no longer changes names**: "Imperium of Man" stayed "Imperium от Man" and "Conventional Engine" became "Conventional Двигатель", because one-word pieces (" of ", " Engine") were translated anywhere. Such bare one-word pieces are not used any more, and the race and system columns of the event log are no longer translated as messages.
- **Fixed: tables lost their colours under the mouse**: moving the mouse over the event log (and other tables) left rows without their category colour and stripes, with light column lines. Row backgrounds are now drawn the same way as the text.
- **Ship class templates: starter set, import and export** (launcher settings > Ship templates). The game saves class templates in its database but cannot share them; players asked for it. **Export…** writes the ticked class templates with their components to a `.shiptemplates` file, **Import…** adds such a file (new numbers, nothing collides; a name already there is skipped). The **starter set** (`templates\ships\starter.shiptemplates`): 24 classes built in the game in three tech levels: T0 (the ships a new game starts with), T1 (day zero: survey ships, freighters, colony ship, tanker, Sorium harvester) and T2 (about year 10: better survey ships and freighters, troop transport, terraformer, orbital miner, stabilisation ship, salvager, laser frigate, missile destroyer, point defence escort; missiles are not part of a template); Install / Reinstall / Remove touch only them. Before writing: the file must fit this version of the game (columns, hulls, components, techs) and the database is copied to `_backup`; the game must be closed.
- **Events on the tactical map are translated and coloured**: the skin draws the events of the last time increment on the map instead of the game (same places; clicking an event still works): messages, date and "N/A" translated, the type cell in a translucent category colour, so the map shows through (how much: `[Map] Opacity` in `themes\events\default.ini`, 30% by default) (the player's own colours from the game still win), long type names cut with "…". Off in the launcher settings (`--no-map-events`): the game draws them again. Built for Aurora 3.3.1; with another build of the game the skin leaves the map events to the game.
- **Muted CSV…** in the launcher settings: the same quieter colours as the map, for the game's own Import Colours button.
- **Class, component and ship descriptions are translated** (the class summary and component details in Class Design, the details in Create Component Project, the ship and class summaries in Naval Organization), line by line with templates; abbreviations (TCS, MSP, PPV…) and names stay as they are. Players copy these to the forum, so a launcher setting (`--no-descriptions`) keeps them English.
- **Design errors in Class Design are translated** ("Jump engine is too small for this design", "Ship has troop capacity but no cargo shuttles"… 18 messages), always, also with descriptions left English.
- **Message boxes of the game are translated and dark** (the prototype message and others: `interface.po`, recorded by `--collect`).
- **Dates**: "01 January 2050" shows the month translated (`msgctxt "date"` entries), in tables, titles, labels and events.
- **Text built in code in tables, lists, drop-downs and window titles** is translated group by group like labels: commander and governor details, ship overview, shipyard tasks, engine options, the Economics title.
- Russian: the commander, governor and ship tables, shipyard tasks, engine options, "Normal View", "CDR Командир", "Броня" in the fleet window, a shorter "Админ. исследований"; ground force ranks "Lord Commander Militant" / "Lord General Militant" no longer share a name with "Lord Commander" / "Lord General"; a shorter colony importance label that fits next to its field; shorter fuel and MSP warning labels, so the governor tab keeps its layout; "Unassigned" in commander events is translated.

## 1.0.5

- **Trees are translated** (commanders, fleets, colonies, class design and the other tree lists of the game): node texts are translated when drawn, so the game itself still sees its own English text. A trailing count `(12)` is kept, and numbers in a node may be written as `{0}` in the msgid (`Admin Rating {0}`). Names given by the player, systems and rank names of existing games stay as they are. `--collect` records tree group nodes into `interface.pot`.
- **Labels the game builds in code are translated group by group** (groups separated by runs of spaces): the fleet panel ("Sol System     Orbiting Earth     No Orders", speed, fuel, ranges, cargo, crew, cost…) is translated now. A group is translated as a whole, with its numbers as `{0}`, or by a template whose `{0}` stands for any text (`Orbiting {0}`); a template may be limited to one window with `msgctxt`. `--collect` records such groups that have numbers.
- Russian: the tree texts and the fleet panel are translated; "Commander" is "Командир" (as in Vityara3000's translation), so the ship list column and the event category read right.
- Portuguese (Brazil) draft: the same new strings translated.

## 1.0.4

- **Event log colours by category**: the event type cell of the event log is coloured by what the event is about: science blue, war red, construction green, exploration teal, colonies amber, personnel purple, aliens orange, problems yellow. Edit colours and categories in `themes\events\default.ini` ("Edit…" in the launcher); colours you set in the game itself still win. "Game CSV…" saves the same colours for the game's own Import Colours button. Switch off in the launcher.
- **Russian: more of the game translated**, with texts from Vityara3000's Russian translation (used with permission): 114 event message pieces, fleet types, rank names and rank themes (seen in new games), name theme titles and design notes. English abbreviations (BP, RP, MSP…) and proper names stay as they were. New database columns in `lang\templates\database.pot` for every language.
- **Portuguese (Brazil)** draft: the new database columns (rank names, rank and name themes), fleet types and more event message pieces translated (machine translation, 92%).
- The launcher got a **settings window** (gear button next to Quit): help, achievements, database translation, event colours and "start the game directly" moved there; the main window keeps only language and theme.
- `lang-tool.ps1 -Update` keeps translator comments (`# …`) and the translator's own header (the "DRAFT" mark), and repairs `.po` headers that older versions wrote on one line.
- Two more themes by Andromeda, included with permission: **Augur** (phosphor green screen with brass text) and **Rubrika** (warm iron and vellum with ivory text).

## 1.0.3

- **Colour themes**: `themes\<id>.ini` sets both the skin colours and the game's own colours (map, text, buttons). Seven themes: **Graphite** (default, the former dark skin), **Classic** (the original Aurora colours, translation and help included), **Aurora Forum** (deep teal of the forum), **Deep Blue** (after the 2.x Cristo / Deep Blue mods), **Classic Navy** (the look before 3.0), **Black and White** (after the T2D mod) and **Aqua** (by Droll12, with permission). Pick one in the launcher; the game colours in `AuroraConfig.xml` are written before the game starts and the originals are kept in `_backup\AuroraConfig.xml.orig` ("Original game" puts them back exactly). Format for your own themes: `themes\README.md`.
- **Import and export of themes** in the launcher: import any `AuroraConfig.xml` shared on the forum as a theme (the skin colours are derived from it), export a theme as `AuroraConfig.xml` that works in the game without the launcher and imports back exactly.
- The launcher got the look of the Aurora forum (banner, colours, version and links).
- `AuroraSkin.exe` has its own icon and shows its version and product name in the file properties.

## 1.0.2

- **Launcher window** when `AuroraSkin.exe` starts without options: language (with completeness), theme (dark skin or original game), help and achievements on/off, database translation done automatically before the game starts (with backups, switching between languages). Shift at start shows the window again.
- `--no-achievements`; `--no-help` now switches off only the help.
- **Brazilian Portuguese (pt-br): a draft machine translation** of all four files, waiting for a native speaker's review. Start with `--lang=pt-br`.
- `db-translate.ps1` switches the database between languages directly: texts of other languages are put back to English first, no `-Restore` needed.
- Each language is a folder: `lang\<code>\interface.po`, `database.po`, `events.po`, `help.po`; templates in `lang\templates\`. Files of version 1.0.1 (`lang\ru.po`, `db.ru.po`…) are still read.
- Empty folders ready for translators: pt-br, es, de, fr, it, pl, uk, cs, tr, zh-cn, ja, ko. A language with any of its files can be selected.
- `AuroraSkin\lang-tool.ps1`: create a language folder (`-New xx`) or bring it up to date after a new version (`-Update xx`, translations kept).
- Full translator guide in `lang\README.md`; the templates are now included in the download.
- Russian: the three columns of the map's Contacts filters fit again.

## 1.0.1

- Captions with numbers are translated: time buttons (5 Seconds … 30 Days), "Passive vs Signature 10", "Lost Contacts 1 Day", game option captions such as "Research Speed (100 = Normal)".
- Tooltips are translated in all windows (toolbar icons, check boxes, diplomacy, fleet, galactic map, economics…).
- Game Information window: option descriptions shown on hover are translated, including the New Game settings.
- Drop-down list items are translated (event categories, ship roles, refuel and resupply modes, ranks…), also while a list is open.
- Table rows highlight under the mouse again, without flicker; the help window no longer flickers.
- Translations keep the game's indentation in summary tables.

## 1.0.0

- First release: dark theme, high-DPI fix, Russian interface, event log and database texts, in-game help, glossary and newcomer achievements.

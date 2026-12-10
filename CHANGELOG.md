# Changelog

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

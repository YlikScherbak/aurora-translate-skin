# Changelog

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

# Aurora Translate Skin

A cosmetic launcher for **Aurora 4X C# 3.3.1**: a dark theme, sharp text on high-DPI screens, the
interface in other languages, and in-game help for new players.

Shared with the permission of Aurora's author, Steve Walmsley, on the official forum
(aurora4x.com). **This is an unofficial tool, not supported by the author of Aurora.**

> **Bug reports.** Every window shows "(Aurora Translate Skin)" in its title while the skin runs.
> Report a bug to the Aurora forum only if it also happens when you start plain `Aurora.exe`.
> Report everything else here, in this project's issues.

## What it does

- **Dark theme** for all windows, with readable colours for the game's own highlights.
- **High-DPI fix**: text stays sharp at 125–200% Windows scaling (the plain game is stretched and blurry).
- **Interface language**: window titles, tabs, buttons, labels, tables, lists and drop-downs; the
  event log; database texts (technologies, orders, installations, hull types…). Russian is included.
- **Help for every window**: a "?" button on the title bar (or F1) opens help for the window,
  at the tab you are on. Blue names point at the control in the game; yellow words explain a term.
- **Achievements for newcomers** (Shift+F1, or right-click "?"): goals from the first day to
  confident play, with "how" and "show me". Interface steps are noticed at once; steps about your
  empire are checked after you save the game (the database is only read).

What it does **not** do: it does not modify `Aurora.exe`, does not change any game rule,
calculation or save, and has no network features.

## Install

Requirements: Aurora C# 3.3.1, Windows 10 1809 or newer, .NET Framework 4.8 (part of Windows).

1. Unpack the zip into your Aurora folder (next to `Aurora.exe`). You get `AuroraSkin.exe`,
   `AuroraSkin\`, `lang\` and `content\`.
2. Start the game with `AuroraSkin.exe` instead of `Aurora.exe`.
3. Language: start `AuroraSkin.exe --lang=ru`, or create `AuroraSkin.ini` next to it with the line
   `Language=ru`. Without a setting the interface stays English (help and theme still work).

Tip: make a desktop shortcut to `AuroraSkin.exe` and add `--lang=ru` to its target.

### Translate the database texts (optional)

Technology names, orders and similar texts live in `AuroraDB.db`. A script writes their
translation into the database (only text columns; numbers and rules are not touched):

1. Close the game.
2. In the Aurora folder run (PowerShell):
   `powershell -ExecutionPolicy Bypass -File AuroraSkin\db-translate.ps1 -Lang ru`
3. To go back to English: the same with `-Restore`.

The script copies the database to `_backup\AuroraDB.<date>.db` first. After an Aurora update
(new database) run it again.

## Options

| Option | Effect |
|---|---|
| `--lang=xx` | interface language (`lang\xx.po`); `en` = original English |
| `--no-help` | no "?" buttons, help or achievements |
| `--no-font` | keep the game's original fonts |
| `--no-tabs` | keep native tab drawing |
| `--no-tables` | keep native table drawing |
| `--no-dpi-fix` | no high-DPI fix |
| `--no-skin` | start the plain game (nothing loaded) |
| `--collect` | record shown English strings into `lang\aurora.pot` (for translators) |

## Translating into your language

A language is only text files in standard gettext format (edit them with Poedit or any text editor):

| File | What |
|---|---|
| `lang\xx.po` | the interface (template `aurora.pot`) |
| `lang\db.xx.po` | database texts (template `db.pot`) |
| `lang\events.xx.po` | event log messages (template `events.pot`) |
| `lang\content.xx.po` | help, glossary and achievements (template `content.pot`), optional |

See `lang\README.md` for details (shorter variants for tight space, collecting strings).
Pull requests with new languages are welcome.

## Uninstall

Delete `AuroraSkin.exe`, `AuroraSkin\`, `lang\`, `content\` and `AuroraSkin.*` files. If you
translated the database, run the script with `-Restore` first (or restore a backup).

## How it works (for the curious)

`AuroraSkin.exe` starts the real `Aurora.exe` and asks .NET to load the skin's assembly into the
game process through the standard AppDomainManager mechanism. The skin then restyles and repaints
the standard Windows Forms controls and shows translated text on screen; the game's own data
(list items, values) is never changed. No Harmony, no patching of game methods.

Build from source: `AuroraSkin\build.ps1` (uses the .NET Framework compiler that comes with
Windows; references `System.Data.SQLite.dll` from the Aurora folder). Tests:
`AuroraSkin\tests\run-tests.ps1`.

## Credits and license

The newcomer content is written for this project; its sources are listed in `content\sources.md`.
Code and texts: MIT license (see `LICENSE`). Aurora 4X is © Steve Walmsley; this project contains
no game files.

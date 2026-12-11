# Aurora Translate Skin

A cosmetic launcher for **Aurora 4X C# 3.3.1**: colour themes, sharp text on high-DPI screens, the
interface in other languages, and in-game help for new players. Languages: Russian, and Brazilian Portuguese (draft machine translation, review welcome).

Shared with the permission of Aurora's author, Steve Walmsley, on the official forum
(aurora4x.com). **This is an unofficial tool, not supported by the author of Aurora.**

> **Bug reports.** Every window shows "(Aurora Translate Skin)" in its title while the skin runs.
> Report a bug to the Aurora forum only if it also happens when you start plain `Aurora.exe`.
> Report everything else here, in this project's issues.

## What it does

- **Colour themes** for all windows and the game's own colours (map, text, buttons): nine included,
  import and export of `AuroraConfig.xml` themes shared on the forum.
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
   `AuroraSkin\`, `lang\`, `content\` and `themes\`.
2. Start `AuroraSkin.exe` (make a desktop shortcut to it). A small window opens:
   - **Language**: English or any installed translation (with how complete it is);
   - **Theme**: one of the colour themes (see below), or the original game without any change;
   - the **gear button** (next to Quit) opens the settings:
   - **"?" buttons and help**, **Achievements**: on or off;
   - **Event log colours by category**: on or off, with "Edit…", "Game CSV…" and "Muted CSV…" (the quieter colours of the map, for the game's own Import Colours);
    - **Events on the tactical map: translated, coloured by category**: the skin draws the events of the last increment on the map itself (off: the game draws them, in English);
    - **Translate class, component and ship descriptions**: off keeps them English, for copying a design to the forum;
    - **Ship templates**: install or remove the starter set, import and export class templates (see below);
   - **Translate database texts**: technology names, orders, installations, hull types. The
     launcher writes them into `AuroraDB.db` before the game starts (only text columns; numbers and
     rules are not touched), keeps the last five backups in `_backup\`, and switches between
     languages by itself. After an Aurora update (new database) it is done again.
   - **Start the game directly**: start straight away next time; hold **Shift** while starting to
     see the window again.
3. Press **Play**. Settings are saved in `AuroraSkin.ini`.

Starting `AuroraSkin.exe` with options (for example `--lang=ru`) skips the window. The database
script `AuroraSkin\db-translate.ps1 -Lang xx` (`-Restore` for English) still works for that case.

## Themes

| Theme | Look |
|---|---|
| Graphite (default) | neutral dark grey with a blue accent |
| Classic | the original Aurora colours: black, navy buttons, cyan highlights |
| Aurora Forum | deep teal, the colours of the Aurora forum |
| Deep Blue | dark navy with pale yellow text, after the 2.x Cristo / Deep Blue mods |
| Classic Navy | the bright navy look of Aurora before 3.0 |
| Black and White | pure black and white, after the 2.x T2D mod |
| Aqua | slate blue-grey windows with aqua highlights, by Droll12 |
| Augur | phosphor green screen with brass text and crimson alerts, by Andromeda |
| Rubrika | warm iron and vellum with ivory text and brass icons, by Andromeda |

A theme sets the colours of the skin and the game's own colours in `AuroraConfig.xml`. The
launcher writes them before the game starts; the original file is kept in
`_backup\AuroraConfig.xml.orig`, and choosing "Original game" puts it back exactly.

- **Import…** (next to the theme list) turns any `AuroraConfig.xml` shared on the forum into a
  theme; the skin colours are derived from it.
- **Export…** saves a theme as a complete `AuroraConfig.xml`: it works in the game without the
  launcher, and imports back with the same skin colours.
- **Event log colours by category**: the event type cell is coloured by what the event is about
  (science blue, war red, construction green, exploration teal, colonies amber, personnel purple,
  aliens orange, problems yellow). "Edit…" opens `themes\events\default.ini` (colours and which
  event type goes where); colours you set in the game itself win. "Game CSV…" saves the same
  colours for the game's own Import Colours button.

Themes are small text files in `themes\`; the format is described in `themes\README.md`.

## Ship templates

The game can save a ship class as a template (Class Design: **Create Template**) and build it again in any game, for any race (Class Templates tab: **Create Class**, which also researches the missing tech with the starting tech points). The templates live in `AuroraDB.db`; the game has no way to share them. The launcher settings add it:

- **Starter set**: 24 class templates (`templates\ships\starter.shiptemplates`) built in the game, in three tech levels: **T0** the ships a new game starts with, **T1** day-zero tech (Nuclear Pulse engines: survey ships, freighters, colony ship, tanker, Sorium harvester), **T2** about year 10 (gas-core engines: better survey ships and freighters, troop transport, terraformer, orbital miner, stabilisation ship, salvager, laser frigate, missile destroyer, point defence escort). Missiles are not part of a template: design them and load them in Class Design (Ordnance & Fighters). **Install** adds them, **Reinstall** updates them, **Remove** takes only them away; your own templates stay.
- **Export…** saves the class templates you tick, with the components they use, to a `.shiptemplates` file to share.
- **Import…** adds the templates of such a file. A template whose name is already there is skipped.

Every row gets a new number, so nothing collides with your own templates. Before writing, the launcher checks that the file fits this version of the game (the same table columns, and every hull, ready-made component and tech it refers to exists) and copies the database to `_backup`. Close the game first: it would overwrite the templates when it saves.
## Options

| Option | Effect |
|---|---|
| `--lang=xx` | interface language (`lang\xx\`); `en` = original English |
| `--theme=id` | colour theme (`themes\id.ini`) |
| `--no-event-colours` | no category colours in the event log |
| `--no-descriptions` | class, component and ship descriptions stay English |
| `--no-map-events` | the game draws the events on the tactical map itself |
| `--no-help` | no "?" buttons or help |
| `--no-achievements` | no achievements |
| `--no-font` | keep the game's original fonts |
| `--no-tabs` | keep native tab drawing |
| `--no-tables` | keep native table drawing |
| `--no-dpi-fix` | no high-DPI fix |
| `--no-skin` | start the plain game (nothing loaded) |
| `--collect` | record shown English strings into `lang\templates\interface.pot` (for translators) |

## Translating into your language

A language is a folder of plain text files in standard gettext format (edit them with Poedit or
any text editor): `lang\xx\interface.po`, `database.po`, `events.po` and `help.po`, made from the
templates in `lang\templates\`. The download already contains empty folders for pt-br, es, de, fr,
it, pl, uk, cs, tr, zh-cn, ja and ko; `AuroraSkin\lang-tool.ps1 -New xx` creates one for any other
language. Start the game with `--lang=xx` to see your work.

See `lang\README.md` for the full guide (shorter variants for tight space, event pieces, help
markup, updating after a new version). Pull requests with new languages are welcome.

## Uninstall

First start the launcher, choose **Original game** and press **Play** once: the game's colours
and database texts go back to the original. Then delete `AuroraSkin.exe`, `AuroraSkin\`, `lang\`,
`content\`, `themes\` and `AuroraSkin.*` files. (By hand: copy `_backup\AuroraConfig.xml.orig` over
`AuroraConfig.xml` and run `AuroraSkin\db-translate.ps1 -Restore`.)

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
Theme palettes: Deep Blue after CountCristo's Cristotheme (based on simast's SolarisTheme and
Jorgen_CAB's DeepBlueTheme), Black and White after twice2double's T2DTheme.
Russian translation: part of the event messages, ranks and theme titles come from Vityara3000's
Russian translation (github.com/Vityara3000/RU-Translate-Aurora-4x), used with permission; these
entries are marked "# Vityara3000" in `lang\ru\*.po`. The Aqua theme is
Droll12's, Augur and Rubrika are Andromeda's, included with permission (forum thread "Aurora 3.X.X
Visual Themes").
Code and texts: MIT license (see `LICENSE`). Aurora 4X is © Steve Walmsley; this project contains
no game files.

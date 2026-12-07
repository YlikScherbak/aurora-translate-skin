# Translating Aurora 4X (AuroraSkin)

AuroraSkin can show the Aurora 4X interface in other languages. `Aurora.exe` itself is not
modified: the skin replaces English text with translations while the game runs. Translations are
standard **gettext** files, so you can use any `.po` editor —
[Poedit](https://poedit.net) (free, recommended), Weblate, Crowdin, or a plain text editor.

## Files

```
lang/
  aurora.pot   template: every English string the skin has seen (generated, do not translate here)
  ru.po        Russian translation
  xx.po        your language (xx = language code: fr, de, pl, ...)
  README.md    this file
```

## Quick start: a new language

1. Create the translation from the template:
   - **Poedit:** *File → New from POT/PO file…* → choose `aurora.pot` → pick your language →
     save as `lang/xx.po`.
   - **By hand:** copy `aurora.pot` to `xx.po` and set `"Language: xx\n"` in the header.
2. Translate. Leave an entry empty to keep the English text.
3. Run the game in your language:
   - once: `AuroraSkin.exe --lang=xx`
   - permanently: create `AuroraSkin.ini` next to `AuroraSkin.exe` with the line `Language=xx`.
   - `--lang=en` (or no setting) shows the original English.
4. Edit, restart the game, check. No rebuilding is needed.

## Collecting strings

The template grows as you play with collection switched on:

```
AuroraSkin.exe --collect
```

Every English string the game shows (window titles, tabs, buttons, labels, check boxes, table
cells, list items) is added to `lang/aurora.pot`, together with where it appeared and how much
space it has. Each session adds to the file; nothing collected earlier is lost. Open the windows
and tabs you want covered — only what has been on screen is collected.

To bring new template strings into an existing translation:
**Poedit:** *Catalog → Update from POT file…* · **command line:** `msgmerge -U xx.po aurora.pot`.

## Space limits

Aurora's layout is tight and most languages are longer than English. Each template entry shows the
narrowest space the string has anywhere in the game:

```
#. max-width: 96px (~14 chars)
#: Economics/cmdRenameShipyard
msgid "Rename SY"
```

The character count is an estimate (letters differ in width), so give long texts a **shorter
variant**. Write variants longest first, separated by `|`; the skin shows the first one that fits:

```
msgid "Rename SY"
msgstr "Переименовать верфь|Переим. верфь"
```

- A literal `|` is written as `||`.
- If no variant fits, the shortest one is shown and `AuroraSkin.log` gets a line like
  `translation does not fit: [Economics] "Mining" -> "..."` — a list of what still needs shortening.
- Window titles have no limit; the first (full) variant is used.

**Tabs:** Windows sizes tabs from the English text, so a tab translation must fit the English
width — use short variants for tabs.

## Same English, different meaning

By default one translation is used everywhere. If an English string needs a different translation
in one window, add a second entry with that window's name as context (the part before `/` in the
`#:` line):

```
msgctxt "Economics"
msgid "Mine"
msgstr "..."
```

The context entry wins in that window; the entry without context is used everywhere else.

## What not to translate

- **Proper names** collected along with the interface: race, ship, shipyard, company and
  commander names. Leave them empty.
- Project conventions for the Russian translation: mineral names (Duranium, Sorium, ...), proper
  names and ship class names stay in English. Other languages may decide differently.

## Good to know

- Files are UTF-8. Entries marked *fuzzy* ("needs work" in Poedit) are ignored until confirmed.
- Spaces the game pads some strings with are ignored: translate `"Enter Ship Names"` once.
- Not covered yet: strings containing numbers ("Annual Production 8m"), combo box items, tree
  views, event log and pop-up messages, and names stored in the game database (technologies,
  components). They stay in English for now.
- Keep terms consistent: a short glossary as translator comments (`# ...`) at the top of your `.po`
  file helps everyone who works on it later.

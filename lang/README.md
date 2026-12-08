# Translating Aurora 4X (Aurora Translate Skin)

A language is a folder of plain text files in the standard **gettext** format. No code changes
are needed. Edit the files with [Poedit](https://poedit.net) (free) or any text editor that
saves UTF-8.

```
lang\
  templates\          English templates (.pot) - do not translate here
  ru\                 Russian (complete)
  pt-br\ de\ es\ ...  empty folders ready for translators
  README.md           this file
```

Each language folder has four files. Translate in any order; whatever is empty stays English.

| File | What it translates | Template |
|---|---|---|
| `interface.po` | windows, tabs, buttons, labels, tables, lists, tooltips | `interface.pot` |
| `database.po` | technologies, orders, installations, hull types, event types... | `database.pot` |
| `events.po` | the event log | `events.pot` |
| `help.po` | the "?" help, glossary and achievements (optional) | `help.pot` |

## Start

1. Open the folder of your language (for example `lang\pt-br\`). If it is not there, create it:
   `powershell -ExecutionPolicy Bypass -File AuroraSkin\lang-tool.ps1 -New xx`
   (`xx` = your language code; it becomes the folder name and the `--lang` value).
2. Translate. Start with `interface.po`: it changes the most on screen.
3. Run the game in your language: choose it in the launcher window (`AuroraSkin.exe`), or start
   `AuroraSkin.exe --lang=xx`. A language appears in the launcher as soon as one of its files has a
   translation. Restart the game after editing `interface.po` or `events.po`; `help.po` is re-read
   when the help opens.
4. `database.po` is written into the game database by the launcher before the game starts (when
   "Translate database texts" is on), and again whenever you have changed the file. Without the
   launcher use the script (close the game first):
   `powershell -ExecutionPolicy Bypass -File AuroraSkin\db-translate.ps1 -Lang xx` (`-Restore` = English).

## interface.po

**Space is tight.** Each entry shows the narrowest space the text has in the game:

```
#. max-width: 96px (~14 chars)
#: Economics/cmdRenameShipyard
msgid "Rename SY"
msgstr "Renomear estaleiro|Renomear est."
```

Give long texts **shorter variants**, longest first, separated by `|`. The skin shows the first one
that fits. A literal `|` is written `||`. The character count is an estimate; check on screen. The
skin log (`AuroraSkin.log`) lists texts that did not fit even in their shortest variant.

**One window only.** `#:` shows where a text appears (`Window/control`). To translate a text
differently in one window, add an entry with that window as context:

```
msgctxt "Events"
msgid "Commander"
msgstr "Comandantes"
```

Leading spaces of the game's text (indented rows) are kept automatically.

## database.po

One text per entry: `|` variants are not used here (the database holds one text). Keep numbers,
units and abbreviations exactly ("Laser Warhead Damage Efficiency 20%"). Mineral names and proper
names usually stay English.

## events.po

The game builds event messages in code from pieces:
`"Survey Ship " + name + " has completed an orbital survey of " + body`.

- `msgctxt "fragment"` entries are such pieces. **Keep their leading and trailing spaces.** The
  pieces are glued in the game's order, so prefer neutral wording (a colon or a dash) when your
  language would order the sentence differently. Leave generic pieces (" of ", " in ") empty.
- `msgctxt "template"` entries are whole messages with `{0}`, `{1}` for the variable parts; you may
  reorder them: `Research into {0} completed` -> `Pesquisa de {0} concluida`.
- You may add your own templates for messages that read badly (same format).

## help.po

Markdown text. Keep `**bold**`, `` `code` ``, `[[Window/control]]` links and `{{Term}}` glossary terms.
A link shows the control's own caption; to show other words write `[[Window/control|your words]]`.
A term may be shown in your words: `{{Wealth|riqueza}}` (the target stays English).

## When a new version of the skin comes out

The templates may get new strings. Bring your files up to date (your translations are kept):
`powershell -ExecutionPolicy Bypass -File AuroraSkin\lang-tool.ps1 -Update xx`

## Collecting strings

Some texts appear only in certain situations. `AuroraSkin.exe --collect` records every English text
the game shows into `templates\interface.pot`; then run `lang-tool.ps1 -Update xx`.

## Sharing your translation

Send your folder as a pull request on GitHub, or post it in the forum thread. It will be included
in the next release, with credit.

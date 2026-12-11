# Colour themes (Aurora Translate Skin)

A theme is one text file in this folder: `themes\<id>.ini` (`<id>` = file name, lower case, no
spaces, e.g. `graphite.ini`). The launcher lists every theme it finds here, plus "Original game".
A theme sets two groups of colours:

- `[Skin]`: the colours the skin paints itself (window backgrounds, buttons, tabs, tables, lists,
  check boxes, the help and achievement windows).
- `[Game]` (optional): colours the game reads from its own `AuroraConfig.xml` (map, text colours,
  status colours). Before the game starts, the launcher puts the game's original colours back and
  then writes the colours of this section. Colours a theme does not list keep the game's original.

Colours are written `#RRGGBB`, or `#AARRGGBB` with transparency (AA: 00 = invisible, FF = solid).

```ini
; comment
[Theme]
Name=Graphite
Description=Neutral dark grey with a blue accent (the default).

[Skin]
Background=#1E1F22
...

[Game]
Background=#1E1F22
StandardTextColour=#DFE1E5
...
```

## [Theme]

| Key | Meaning |
|---|---|
| `Name` | shown in the launcher |
| `Description` | one line, shown under the theme list |

## [Skin]

Every key is optional; a missing key keeps the default (Graphite) value.

| Key | Where it is used | Graphite |
|---|---|---|
| `Background` | window and page backgrounds, table background, text boxes | `#1E1F22` |
| `Panel` | buttons, drop-downs, panels, tab strip, title bars of the windows | `#2B2D30` |
| `Hover` | a button or tab under the mouse | `#393B40` |
| `Border` | borders of buttons, boxes, tables, separators | `#43454A` |
| `Text` | normal text | `#DFE1E5` |
| `Muted` | secondary text, zero values in tables, disabled controls | `#868A91` |
| `Accent` | selected tab underline, focused border, checked boxes, links in the help window | `#3574F0` |
| `Pressed` | a pressed button | `#244FA8` |
| `RowAlt` | every second table row (stripes) | `#26282B` |
| `RowSel` | selected row in tables and lists | `#2E436E` |
| `RowHover` | table row under the mouse | `#32353B` |
| `Link` | blue names in the help window | `#7AA7FF` |
| `Term` | glossary words in the help window | `#E8C36A` |
| `Flash` | the frame that blinks around a control shown from the help | `#FFB020` |

Rules of thumb: keep `Text` on `Background`, `Panel` and `RowSel` at a contrast of at least 7:1,
`Muted` at least 4.5:1; keep `RowAlt` close to `Background` (a stripe, not a band); `Accent` must
be visible on `Panel`.

## [Game]

Keys are the element names of `<Colours>` in `AuroraConfig.xml`. The game's original values are
listed below (they are what "Original game" shows). The skin's tables adapt the game's own row
colours to the dark background, so very dark or very saturated text colours are lightened.

**General Colours**
- `Background` = #0C0C0C
- `ButtonColour` = #0C0C0C
- `StandardTextColour` = #DCDCDC
- `TextEditColour` = #5AC85A
- `PositiveColour` = #5AC85A
- `TextHighlightColour` = #00E6E6
- `IconColour` = #DCDCDC
- `ToolbarButtonColour` = #171A27

**Tactical Map Bodies**
- `TacMapSystemBodyColour` = #808080
- `TacMapBodyNameColour` = #509650
- `GasGiantColour` = #B464C8
- `CometColour` = #C8D2EB
- `TacMapOrbitColour` = #80808080
- `ColonyCostLessThanTwoColour` = #3C5AFF
- `ColonyCostLessThanThreeColour` = #00C8FF
- `ColonyCostLessThanFiveColour` = #AA5519
- `TacMapCometOutlineColour` = #64B4B4

**Tactical Map Other Astronomical**
- `JumpPointColour` = #EB8C00
- `TacMapLagrangePointColour` = #E18200
- `TacMapSurveyLocationColour` = #F5DEB3
- `TacMapAetherGateColour` = #DC143C
- `TacMapRiftOutlineColour` = #4B0082
- `TacMapRiftCentreColour` = #000000

**Tactical Map Artifical Objects**
- `TacMapDeepSpacePopColour` = #FFFF00
- `TacMapFleetColour` = #C8C896
- `TacMapSalvoColour` = #A4C8E1
- `TacMapCivilianColour` = #64B4B4
- `WreckColour` = #E18200
- `TacMapWaypointColour` = #EE82EE
- `TacMapMDPacketColour` = #DCDCDC
- `TacMapLifepodColour` = #FFD700

**Tactical Map Range Circles**
- `TacMapActiveSensorColour` = #B0E2FF
- `TacMapThermalSensorColour` = #F08080
- `TacMapEMSensorColour` = #D8BFD8
- `TacMapELINTSensorColour` = #F0F8FF
- `TacMapFireControlColour` = #EEDC82
- `TacMapWeaponRangeColour` = #FFB90F
- `TacMapAlienSensorColour` = #FF0000

**Tactical Map Body Circles and Lines**
- `TacMapSurveyedColour` = #B4B4B4
- `TacMapMineralsColour` = #FFFF00
- `TacMapColonyColour` = #509650
- `TacMapDistanceLineColour` = #008000
- `TacticalScaleColour` = #509650

**Galactic Map System Icons**
- `GalMapSystemIconColour` = #006400
- `GalMapSystemOutlineColour` = #00C800
- `GalMapSystemSelectedColour` = #00C800
- `GalMapSupernovaColour` = #DCDCDC
- `GalMapBlackHoleColour` = #800080
- `GalMapCometsColour` = #C8D2EB

**Galactic Map Circles**
- `GalMapNavalHQColour` = #DCDC00
- `GalMapSurveyIncompleteColour` = #C80000
- `GalMapMaintenanceLocationColour` = #00BFFF
- `GalMapRestrictedColour` = #C800B4
- `GalMapGroundSurveyColour` = #B0C4DE
- `GalMapMineralSearchColour` = #8FBC8F
- `GalMapDormantJPColour` = #DCDC00

**Galactic Map Lines**
- `GalMapJumpPointConnectionsColour` = #6000B400
- `GalMapStabilisedConnectionsColour` = #D27800
- `GalMapMultiSystemSelectColour` = #C80000

**Non-Hostile Relations**
- `NeutralColour` = #90EE90
- `FriendlyColour` = #98FB98
- `AlliedColour` = #228B22

**original red (255, 0, 0)**
- `HostileColour` = #DC0000
- `CriticalColour` = #DC0000
- `ArmourDamagedColour` = #DC0000
- `AlienComponentColour` = #DC0000
- `JumpPointAlienColour` = #DC0000

**original orange or close (255, 165, 0)**
- `WarningColour` = #EB8C00
- `ObsoleteColour` = #EB8C00
- `MatchingComponentColour` = #EB8C00
- `NoResearchColour` = #EB8C00
- `SupportedFormationColour` = #EB8C00

**original light green (128, 255, 128)**
- `NavalAdminCommandColour` = #5AC85A
- `ComponentTechDataColour` = #5AC85A
- `GroundForcesOrganisationColour` = #5AC85A
- `CivilianShippingLineColour` = #5AC85A
- `OrdnanceSeriesColour` = #5AC85A

**original lime green (50, 205, 50)**
- `PopulatedColonyColour` = #64DC64

**original cyan (0, 255, 255)**
- `NavalSubFleetColour` = #00DCDC
- `NavalSquadronColour` = #00DCDC
- `NavalFleetBoxColour` = #00FFFF
- `NavalSubFleetBoxColour` = #50A0C8
- `OtherColonyColour` = #00DCDC
- `CMCPurchaseColonyColour` = #00DCDC
- `ComponentResearchColour` = #00DCDC
- `PrototypeComponentColour` = #00DCDC

**original magenta (255, 0, 255)**
- `PrisonerColour` = #DC00DC

**original white or close (255, 255, 255)**
- `ArmourColour` = #F5F5F5
- `MiningColonyColour` = #3CB371
- `Map3DSystemIconColour` = #DCDCFF
- `SupportingFormationColour` = #87CEFA

**Order of Battle Chart**
- `OrgChartInfantryColour` = #46A046
- `OrgChartMechanisedColour` = #3C875F
- `OrgChartArmourColour` = #F0DC00
- `OrgChartReconnaissanceColour` = #3CA0AA
- `OrgChartArtilleryColour` = #D21E1E
- `OrgChartAirDefenceColour` = #D25A1E
- `OrgChartOrbitalColour` = #5A78C8
- `OrgChartEngineerColour` = #787878
- `OrgChartSpecialistColour` = #8C64BE
- `OrgChartSupportColour` = #C8C8C8
- `OrgChartSupplyColour` = #965A1E
- `OrgChartGenericColour` = #B4B4B4
- `OrgChartIconColour` = #000000

## Testing a theme

Put the file into `themes\`, start `AuroraSkin.exe`, choose the theme, press Play. Check the main
map, Economics (Summary, Industry, Research), Naval Organization, Class Design, the event log and a
help window ("?" or F1). Hold Shift when starting to get back to the launcher.

## Import and export (AuroraConfig.xml)

Themes on the Aurora forum are shared as `AuroraConfig.xml` files. The launcher reads and writes them:

- **Import…** (next to the theme list): choose an `AuroraConfig.xml` (any name, e.g. `Augur.xml`).
  A new `themes\<name>.ini` is made: `[Game]` gets the colours that differ from the game's
  original ones, `[Skin]` is derived from the file's background, text, button and highlight
  colours with the contrast rules above. Other settings of the file (button style, map font) are
  noted in a comment. A light background gets a warning: the skin is made for dark themes.
- **Export…**: saves the chosen theme as a complete `AuroraConfig.xml` (the game's original file
  with the theme's colours). It works in the game without the launcher: copy it over
  `AuroraConfig.xml`. The skin colours ride along in an XML comment the game ignores, so importing
  the file back gives exactly the same theme.

Imported themes are ordinary theme files: edit them like any other.

## Event log colours (themes\events\default.ini)

Not a theme: one file for all themes. `[Categories]` gives each category a colour
(`id = #RRGGBB ; description`), `[Types]` puts each of the game's event types into a category
(`event type id = category id ; the game's name`; empty = no colour). The skin colours only the
event type cell of the event lists; the text turns black or white, whichever reads better.
Event types the player coloured in the game itself (Events window: Back Colour / Import Colours)
keep the game's colours. "Game CSV…" in the launcher writes the same colours in the game's
`EventTypeID,AlertColour,TextColour` format (background and text as ARGB ints).

`[Map] Opacity` (in %, default 30) is how much of the category colour fills the event type cell on the
tactical map (MapEvents.cs): 0 = no fill, only the type name in a light tint of the colour; 100 = solid.
The map shows through the rest. The type name switches to black or white when the tint would not read.
Read when the game starts.

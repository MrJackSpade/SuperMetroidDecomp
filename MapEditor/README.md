# The map editor

A program of its own, `SuperMetroidRebirthMapEditor.exe`, beside the Windows game: it makes and changes rooms, their doors and their
tiles, and saves them as a mod's zip, which the MODS page's IMPORT installs. It is started on its own and the game never starts it. It
reads the assets the game made beside it, so the game is started once first.

## What goes here

| Folder | What it holds |
| --- | --- |
| `mod/` | The mod being made (`ModProject`): what it changes, as one value that is never changed in place (`ModState`), so that undoing is going back to the one before; its tiles and layouts; its files as they are read from a zip and written to one; and rooms taken from one mod to another (`RoomExchange`). |
| `rooms/` | What is done to rooms: doors (`Doors`), new rooms (`NewRoom`) and areas (`NewArea`), an area's map (`AreaMap`), and what each thing may be told and looks like (`ThingSettings`, `UsualSettings`). |
| `things/` | The items and enemies the mod makes of the game's (`MadeThings`). |
| `tiles/` | The tiles there are to paint with (`TileSets`), their pictures, and the patterns saved (`Patterns`). |
| `ui/` | The window (`EditorWindow`), its four screens and its dialogs, and what a room looks like, on the screen and in a picture saved of it (`RoomPicture`). Its words are in `words.json`. |
| `play/` | Playing the open room: the program started again, as the game, with the mod laid over it. |

## How it is made

- **It is a Godot project of its own**, which compiles the shared engine and the game, as the diagnostic does. So a tile, an enemy and a door
  look as the game draws them, what a thing may be told is what its class says, and nothing of the game is written twice. The game holds none
  of the editor's code.
- **It edits the files, not a scene.** A room is its JSON and its layout, changed as values. The rooms Godot's own editor opens are scenes
  (`addons/rooms`), which an exported program cannot rely on; both write the same files.
- **A mod says only what it changes.** What is saved is the difference from the game's own file, key by key. A room the game has not is
  written whole.
- **What the game would refuse is refused before it is saved.** The mod is laid over the game's files, the rooms joined into one world
  (`WorldIndex`) and each of the mod's rooms built, by the game's own code; what it says is wrong is shown.

## What it does that is not plain

- A door stands at the middle of a side of a screen, as every door of the game's does. Making one cuts its gap in the wall and puts its frame
  about it; moving or deleting it walls the gap up. Deleting one leaves every door that led to it leading nowhere.
- A new enemy or object is told what the game's own rooms most often tell one of its kind, those of the same graphics first, and an item or a
  save station is given a name of its own to be remembered by.
- A block of several tiles is said in a layout by its top left tile alone, its others being open with a picture. The editor has each of them a
  block of one tile (`BlockPart`), chosen and changed as any other. One left whole is written as it was, and breaks as one; once a tile of
  it is changed, those left are written as blocks of one tile of the same kind.
- A slope turned on its side is given the friction the game gives a slope of its new shape. One that would be neither floor nor ceiling
  cannot be turned so, and the editor says so.
- A room whose rock glows needs pictures of the glow beside its layout (`GlowPictures`). They are put together from how the same tiles glow in the
  game's rooms; a tile the mod draws does not glow with the heat.
- A tile the mod draws is a PNG for each of its pictures under `tiles/<mod>/`, a file beside them that says how it behaves, by which it is opened
  again, and its name in `pictures.json`, by which the game turns it.

- A room is drawn in one of its states as the game shows it as it is entered (`RoomSight`), the canvas and a picture saved of it alike:
  at the game's depths, back to front, so that the parts of the pictures behind it and of its tiles that lie in front of the things
  standing in it are drawn over them, as Ceres Ridley's room is drawn of its backdrop's front and the shutters of Pink Brinstar Hoppers
  lie under its floor. A thing whose condition asks about what a state is chosen by, or about the way in, is there in the states it says;
  one that asks about nothing of that is there in all of them. On the canvas one not there in the state shown is a faint line where it
  stands. A thing shown while a patch is laid is there where the state or a thing lays it as the room is entered, as Mother Brain's tank.
  A state's own patches are laid over its tiles, with those its things lay. A screen a state walls off with one tile all over shows
  faintly what another state has there, as the main shaft's way down to the Etecoons.
- A thing whose look the game puts together as it enters its room says what it shows then (`Game.Rooms.IShownAtRest`): a refill station
  with its arms, a Metroid's shell over its brain, a gate with its switch. One the game does not show yet as the room is entered shows what
  it is seen as once it appears, as Kraid risen, Phantoon and the Torizos sitting; one that stands in several places in turn shows each,
  as the Zebetites; one never seen shows what it makes, seen through, as a Rinka source. Any other shows the first step of its
  definition's first timeline, of the way it faces where its timelines are named by the ways, read as the game reads a timeline. One
  its room's file has unseen shows nothing.
- The palette shows each thing the open room's graphics do not draw as the first set of graphics that does shows it.
- A room's versions are called its states, as they are what the room is in as it is entered. A state added is a copy of the one
  shown, asked before the others (`RoomStates`); the last one a room has is kept.
- The scroll triggers, triggers that open and close a screen the camera goes by, are a layer of their own, each in the colour of what
  it does, with a line to its screen.
- Animate shows the room moving as the game does: a tile that goes round its pictures, and a thing round the steps of its first
  timeline, sixty updates a second. What says what it shows (`IShownAtRest`) stands still.
- The tools work on the layer chosen over the room (`Editing`): L1 its tiles, L2 the picture behind it, L3 the effects laid over it.
  The second is painted a tile at a time, the brush's tiles' pictures laid into the backdrop's picture where it lies (`Backdrops.Painted`),
  marked out, copied and cleared; a picture of the game's becomes one of the mod's own the first time it is painted. On the third a
  press chooses one of the effects, and the room's panel lists them, and adds one of any kind.
- Code of the mod's is read and changed in one pane (`CodePane`), on the Things tab and in the room's panel, and in a window of its own
  beside the editor's. A thing placed in a room that may have code of its own is given it there, for that one alone (`PlacedCode`): it
  begins as its definition's code, or as code that does what it does already.
- A room's rules, its events, are made and changed in its panel (`RoomRules`): each follows a moment, by whom, if a condition holds,
  and does what it gives, its code among it.
- Ctrl+click follows a door or an elevator, and Go to the other door too (`Editor.Follow`): the room it leads to opens as near as the
  view was, the screen of the way in in the middle.
- Every door in a wall is shown and linked, Ceres's among them; only the standard door is made, moved and capped. A turning floor, as
  Ceres's elevator shaft, is the room's rock, drawn where it lies level with the tiles.
- A backdrop's picture is an image of its own, named by its path whatever the room is drawn with (`Backdrops`): the rooms the asset
  extractor makes name each one's PNG, one for each graphics their versions are drawn in, shown in those versions. The Backdrop's panel
  chooses any of the game's backdrop pictures, or a PNG made the mod's own (`backdrops/<mod>/<name>.png`, named in `pictures.json`). One that
  is not there is shown as wrong over the room, listed among the room's problems, and refused before the mod is played or saved.
- Of the backdrops shown only in some of a room's versions, those of the version shown are drawn. Of the others shown only when something
  is so, the first is drawn where a room has several: they are the same place before and after. A sky's
  bands stand where they start. A picture saved of a room has no liquid in it, whose colour here is only a sign of it.
- An item or enemy of the mod's own is a data file made from one of the game's (`made_from`), and says only what it has otherwise. What is
  made is laid over the files the editor reads (`ModProject.LayMade`), so that it is placed and seen as the game's are.
- An enemy's code either goes on from what it is made from, or is all of what it does. The second is not offered for the few whose colliders
  have names of their own kind, which a file made from theirs cannot take away.
- The HUD has a file of its own for each area's map, which is written with the area's (`AreaMap.ForHud`).
- A door of a room taken to another mod without the room it leads to leads nowhere there until that room is taken too: where it led is kept in
  `map_editor/ways.json`.
- Patterns are kept in the editor's own folder (`user://map_editor/patterns`), each with the tiles in it that a mod drew.
- `JsonObject.Add` changes the object it is given. What is in the mod's state is changed with `JsonEdit`'s alone, or undoing finds the change made.

## Running it

From the repository's root, once the assets are made (`Game/assets.ps1`):

```
pwsh -File Tools/build-godot.ps1 -Project MapEditor
pwsh -File Tools/import-godot.ps1 -Project MapEditor
```

and then the project `MapEditor` with the editor `Engine/Tools/godot-editor.ps1` names. Its checks are in `Tests/MapEditor`
([the checks' page](../Tests/README.md)).

# The map editor

A program of its own, `SuperMetroidRebirthMapEditor.exe`, beside the Windows game: it makes and changes rooms, their doors and their
tiles, and saves them as a mod's zip, which the MODS page's IMPORT installs. It is started on its own and the game never starts it. It
reads the assets the game made beside it, so the game is started once first.

## What goes here

| Folder | What it holds |
| --- | --- |
| `mod/` | The mod being made (`ModProject`): what it changes, as one value that is never changed in place (`ModState`), so that undoing is going back to the one before; its tiles and layouts; and its files as they are read from a zip and written to one. |
| `rooms/` | What is done to rooms: doors (`Doors`), new rooms (`NewRoom`), an area's map (`AreaMap`), and what each thing may be told and looks like (`ThingSettings`, `UsualSettings`). |
| `tiles/` | The tiles there are to paint with (`TileSets`), and their pictures. |
| `ui/` | The window (`EditorWindow`), its three screens and its dialogs. Its words are in `words.json`. |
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
- A slope turned on its side is given the friction the game gives a slope of its new shape. One that would be neither floor nor ceiling
  cannot be turned so, and the editor says so.
- A room whose rock glows needs pictures of the glow beside its layout (`GlowPictures`). They are put together from how the same tiles glow in the
  game's rooms; a tile the mod draws does not glow with the heat.
- A tile the mod draws is a PNG for each of its pictures under `tiles/<mod>/`, a file beside them that says how it behaves, by which it is opened
  again, and its name in `pictures.json`, by which the game turns it.

## Running it

From the repository's root, once the assets are made (`Game/assets.ps1`):

```
pwsh -File Tools/build-godot.ps1 -Project MapEditor
pwsh -File Tools/import-godot.ps1 -Project MapEditor
```

and then the project `MapEditor` with the editor `Engine/Tools/godot-editor.ps1` names. Its checks are in `Tests/MapEditor`
([the checks' page](../Tests/README.md)).

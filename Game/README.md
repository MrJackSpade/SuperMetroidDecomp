# Super Metroid Rebirth: the Godot project

This folder is Rebirth, the game written new in Godot. This README is where its developer documentation is kept. To
play the game rather than work on it, see [Setting up](https://github.com/MrJackSpade/SuperMetroidDecomp/wiki/Setting-up).

## What goes here

This folder is the Godot project: what the Godot editor opens and what every build of the game is exported from. It
holds the game's own code and content, and what the project needs to build and export it.

| Folder or file | What it holds |
| --- | --- |
| `project.godot`, `export_presets.cfg` | The project's settings, and how it is exported for Windows, Linux, macOS and Android. |
| `Engine.csproj`, `Engine.sln`, `NuGet.config` | The game's C#, which compiles into one library with the shared engine (`../Engine`) and the projects of `../Shared`. |
| `game/` | The game itself: its code, its scenes, its world (`game/world`), its fonts and icons, and the definition the project starts from. |
| `assets/` | The game's pictures, sounds and data, made from the player's own ROM by the asset extractor. Nothing in it is kept in Git. |
| `addons/rooms/` | The editor plugin that opens and saves the game's rooms, each a JSON file, as scenes. |
| `packages/` | Our own build of Godot's C# library, which the game is compiled against. |
| `android/` | Godot's Android build template, installed by the editor, which the Android game is built from. |
| `mods/` | Mods installed for the game run from the editor. |
| `assets.ps1` | Makes the game's assets. The game is built with `Tools/build-godot.ps1 -Project Game`. |
| `CREDITS.md`, `recomplauncher.json` | Shipped with every release: the credits, and how RecompLauncher starts the game. |

## Why it is its own folder

Godot treats the folder holding `project.godot` as the whole of a project: everything a scene can name is in it. Keeping
the project in a folder of its own keeps what the game is made of apart from the tools, checks and programs beside it,
none of which is exported with the game.

## Setting up from a fresh clone

The repository holds no part of the game's own pictures, sounds or data. You make them once, from your own ROM, into
`Game/assets`, and the project reads them from there. These steps are for Windows, in PowerShell.

### What you need

- git
- the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- the project's own build of Godot's .NET editor, of the version `Engine/Godot/GodotProject.props` names (`GodotSdkVersion`),
  from [its releases](https://github.com/MrJackSpade/godot/releases). Unpack it into a folder of its own under `tools\godot`
  in your user folder, where `Engine/Tools/godot-editor.ps1` finds it. Stock Godot cannot build the project.
- a **Super Metroid Japan/USA NTSC v1.0 ROM** (`.smc` or `.sfc`), unheadered or with a 512-byte copier header. PAL
  images, other revisions and patched ROMs are not supported. The game itself takes a ZIP holding the ROM; the extractor
  run by hand, as here, does not.

### Steps

```powershell
# 1. Get the code, and the engine it mounts as a submodule. The history is not needed.
git clone --depth 1 --recurse-submodules --shallow-submodules https://github.com/MrJackSpade/SuperMetroidDecomp.git
cd SuperMetroidDecomp

# 2. Build the asset extractor.
dotnet build Extractor/Assets -c Release

# 3. Make the assets from your ROM into Game/assets.
.\Extractor\Assets\bin\Release\net10.0\SuperMetroidRebirthAssets.exe "C:\path\to\Super Metroid.smc" Game\assets

# 4. Build the project's C#.
pwsh -File Tools/build-godot.ps1 -Project Game
```

Then open the project in the Godot editor: import `Game/project.godot` from the Project Manager, or run
`& (pwsh -NoProfile -File Engine/Tools/godot-editor.ps1) --path Game -e`. Press F5 to run the game.

Step 3 prints a line of JSON for each step of its progress and ends with exit code 0. Afterwards, `Game/assets` holds
folders such as `rooms`, `samus` and `tiles`, about 15,000 files in all. Exit code 4 means the file is not the
supported ROM.

### What to expect in the editor

- **The FileSystem panel does not list `assets`.** The extractor writes a `.gdignore` into the folder, which has Godot
  leave it alone. The game reads its assets as plain files from `res://assets`, never as imported resources, so Godot
  has no need to import them.
- **Rooms and actors draw in the editor only once the C# is built** (step 4, or the editor's Build button). A room
  scene draws its terrain, and an actor its picture, through the project's own C# code, which the editor runs only
  once it is built. Before that the scenes open empty.
- **The extractor stops if its input is closed.** It ends with exit code 3 when its standard input closes, because
  that is how it knows the game that started it has gone. Run it in an ordinary terminal, with nothing redirected
  into it.

### Running with another assets folder

To try assets kept elsewhere (made from another ROM, or with edited pictures) without copying them over
`Game/assets`, start the game with `--assets=` and the folder:

```powershell
& (pwsh -NoProfile -File Engine/Tools/godot-editor.ps1) --path Game -- --assets="C:\path\to\other\assets"
```

From the editor, put `--assets="C:\path\to\other\assets"` in Project Settings, Editor, Run, Main Run Args. An exported
game takes it as it is: `SuperMetroidRebirth.exe --assets="C:\path\to\other\assets"`, and makes nothing into that
folder. The capture scene of the checks' project (`Tests/Game/fx_shots.tscn`) reads the same folder when given it. A folder that is not there
stops the game at start with an error naming it.

### Running with a mod that is not installed

To try a mod where it lies, with nothing installed, start the game with `--mod=` and the mod's folder, the one its `mod.json`
is in:

```powershell
& (pwsh -NoProfile -File Engine/Tools/godot-editor.ps1) --path Game -- --mod="C:\path\to\my-mod"
```

An exported game takes it as it is: `SuperMetroidRebirth.exe --mod="C:\path\to\my-mod"`. It is on for that run alone, in place of
an installed mod of the same id, and the game never changes its folder. A folder that is not there, or has no `mod.json`, stops the
game at start with an error naming it.

### Making the assets again

The assets are made by the extractor as the checkout has it. After pulling a change to the extractor (anything
under `Extractor` or `Shared`, or under the engine's `Shared`, which it is built with), run steps 2 and 3 again.

`Game/assets.ps1` does steps 2 and 3 in one command, from the ROM beside the main checkout (`Super Metroid.smc`),
and stops at once without one. With `-IfStale` it makes them only when the extractor's sources have changed since.

## Where to go next

Start with [the manifesto](../Docs/manifesto.md), then
[the architecture guide](../Docs/godot-architecture.md) and [the type system](../Docs/godot-types.md).

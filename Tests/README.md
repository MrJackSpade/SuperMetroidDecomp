# Tests

Everything that checks the game and its tools, and everything those checks read. It is kept apart from the code that
ships, so that no build of the game carries a check, a recording or a fixture, and so that what judges the game is
in one place. A mod's own checks are kept with the mod, in `../Mods/<id>/Tests` ([the rule](../Mods/README.md)), and
built and run with these. No check here names a mod of the project's (`ModChecksApartChecks`).

The game is judged by the recorded movies: each is played through the game, and the game must match the cartridge
frame by frame from the same inputs. The checks below confirm a change; the movies confirm that play still matches.

## What goes here

| Folder or file | What it holds |
| --- | --- |
| `Windows/` | The checks' Godot project on a computer: the engine, the game and the checks are folders of its `res://` (`res://engine_tests`, `res://game_tests`). The checks, the movies, the capture scenes and the recorder run in it. |
| `Android/` | The checks' Godot project on an Android device: the movie played on the device's own GPU and runtime (`android-movie.ps1`), compiling of the checks only what the movie needs. |
| `Engine/` | Checks of the shared engine (`../Engine`), and the runner that finds and runs every check (`TestRunner.cs`, `test_runner.tscn`). The checks are Godot C# classes, run in the editor's build of the checks' project. |
| `Game/` | Checks of the game itself (`../Game/game`), the movies' player (`movies/`), the recorder (`tools/recorder`), the maker of the mods' clips (`tools/clips`), and the scenes that take screenshots of the game for a visual change (`fx_shots.tscn`, `shot_sheet.tscn`, `blast_sheet.tscn`). |
| `Diagnostic/` | Checks of the diagnostic (`../Diagnostic`): its frame summary and what its launcher says to it. |
| `MapEditor/` | Checks of the map editor (`../MapEditor`): what it does to a room, and that the game takes the mod it saves. |
| `Tools/` | Programs that make, convert and check test data, and the checks that read the project's sources as text. Each has its own notes. |
| `TestFixtures/` | What the checks read: the recorded movies that judge the game (`replay-traces/`, one folder each), captures of the cartridge, the movies they came from, and an example mod. |
| `GlitchDemos/` | Recorded movies of glitch techniques, the sources of some of the movies in `TestFixtures`. |
| `NativeCaptures/` | What the native capture tools recorded of the cartridge running a movie, before it was converted into a movie's trace. |
| `InputRecordings/`, `DebugStates/`, `Saves/` | Recorded inputs, saved states and save slots used while testing. |
| `TestTemp/`, `Out/` | The output of checks, probes and local builds. Neither is kept in Git. |
| `check.ps1` | Builds the checks' project, has Godot import it where that is due, and runs the checks. |
| `temporary-folder.ps1` | Gives a run of the checks, a movie or a recording a temporary folder of its own, deleted with it. |
| `movie.ps1`, `android-movie.ps1` | Play a recorded movie through the game, on the computer or on an Android device. |
| `clips.ps1` | Makes the clips the Mods page shows of the project's mods ([Clips](../Mods/clips/README.md)). |
| `record.ps1` | Renders the attract sequence, or a movie, as a video through the recorder. |
| `check-editor-types.ps1` | Checks the types the editor's scenes name. |

## Checking a mod

A mod's checks are C# classes in `../Mods/<id>/Tests/Game/`, built into the checks' project with no list to add them to.
They play the game with what is in `Game/harness/`, which is kept for every mod's checks and the game's own:

| Type | What it is for |
| --- | --- |
| `GlitchPlay` | Play begun straight in a room: one of the game's, or one the check draws itself (`GlitchRoom`). TAS SYNC is on with the game alone, and off with mods unless the check says. |
| `ModPlaying` | Play begun in any mode, as a player begins it: a new game, a page of a mod's. |
| `ProjectMod` | Which of the project's mods is played, with which of its options on. None given, none is. |
| `MadeMod`, `MadeHud` | A mod written in the check, for what the game offers any mod: a check of the game's own uses these and never a mod of the project's. `MadeHud` is a style of the HUD. |
| `PlayedGame` | What either play does. Controls (`Run`, `RunInputs`, `Press`, `Until`, `Pause`), the world (`Enter`, `Give`, `Fill`, `Set`, `PlaceEnemy`, `ShowMessage`) and what is shown (`Frames`, `Look`, `Bits`, `Hud`, `OnScreen`, `ShowIn3D`, `ShownWith`). |
| `ShownLook`, `LookReading` | A look's pens and passes: the values its code gave the shaders, what it drew, the lights it asked for. `LookReading.Read` reads what has no reading of its own. |
| `BeamShooting` | Samus's beams fired, and what is drawn of them. |
| `KilledEnemy` | An enemy killed, and what is left and drawn of it. |
| `LiquidRuns`, `GlassTubeRuns` | Samus in water, lava and acid, and in Maridia's glass tube as it bursts. |
| `BoostRuns`, `EyeDoorRuns` | Runs to full boost, and eye doors made to spit and destroyed. |
| `ItemMessageRuns` | Items' messages shown and closed. |
| `HudStyleRuns`, `GameOverWithHud`, `SavedThenMap` | Play in a style of the HUD, and the game over page and a saved game's map come to in one. |
| `ProjectDefinition` | The game's own definition, read with no play begun. |

```csharp
using Engine.Tests;

namespace Game.Tests.Mods.MyMod;

public sealed class MyModChecks
{
    [Check]
    public void TheMistIsShown()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("my_mod", "an_option"));
        play.UntilInPlay();
        play.Frames(10);
        Expect.True((float)play.Look("looks/mist/look.json").Pen("mist").Given("thickness") > 0, "the mist is there");
    }
}
```

An error in the mod's code or files fails the check on the update or frame it stops play, saying the file and the line. A
check of the failure itself asks for it: `play.FailureOf(() => play.Run(30))` gives what the player is told.

What a check needs that the harness has not is added to the harness, for every mod, when it is of the game or of what the
game offers mods, and kept in the mod's own `Tests/` when it is of that mod. A mod's checks use
nothing else of these but what every check is written with (`Expect`, `RepositoryFolder`, the engine's stand-ins), which
`ModChecksApartChecks` holds them to. The harness names no mod but the example.
`PlayedGameChecks` checks the harness itself.

`check.ps1 --mod=Mods/<id>` runs that mod's checks alone. A mod gives the same as its own `Tests/check.ps1`:

```powershell
# Runs the checks kept with this mod, and no others; names given are parts of a class's or method's name.
# Called in this process: pwsh -File cuts an argument at its first colon, which a drive's is.
& (Join-Path $PSScriptRoot '../../../Tests/check.ps1') "--mod=$(Split-Path $PSScriptRoot)" @args
exit $LASTEXITCODE
```

## Why it is its own folder

A check is never part of the game. Keeping every check, recording and fixture here means the game's own folders hold
only what is played, a build of the game cannot pick one up by accident, and anyone looking for how a part of the game
is confirmed finds it in one place.

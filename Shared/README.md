# Shared

The game's own code that it shares with the programs beside it that are not Godot projects: the asset extractor
(`../Extractor`) and the tools that check the project. What the engine shares with them is the engine's own, in its
repository (`../Engine/Shared`): the exact numbers, the classes of the engine's data files and how they are read and
written, the source generators, and Luau.

## What goes here

| Folder | What it holds |
| --- | --- |
| `Game/Values/` | The classes of the game's own data files (`Rebirth.Values.Game`), read and written as the engine's are. |

`Directory.Build.props` gives every project here the same settings: the latest C#, nullable references, documentation
comments, and warnings treated as errors.

## Why it is its own folder

The game, the extractor and the tools must agree on every number and every file. Keeping what they share in projects
of its own, free of Godot, is what lets all of them use one copy of it rather than each keeping their own.

A project's folder is its namespace with its parts in reverse order, without the product's name or the engine's
(`Engine.Json.Generator` is `Generators/Json`), and every generator is in `Generators/`.

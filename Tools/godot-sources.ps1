# The folders of the game's own code that its Godot projects are built from, beside the engine's (Engine), which the
# engine's own scripts know. Read by Tools/build-godot.ps1 and Tests/check.ps1.
$repository = Split-Path -Parent $PSScriptRoot
@('Game\game', 'Game\addons', 'Diagnostic\Shared', 'Diagnostic\Windows', 'Diagnostic\Android', 'MapEditor', 'Tests\Game', 'Tests\Diagnostic', 'Tests\MapEditor', 'Mods\*\Tests\Game', 'Shared') |
    ForEach-Object { Join-Path $repository $_ } | Where-Object { Test-Path $_ } | Resolve-Path | ForEach-Object { $_.Path }

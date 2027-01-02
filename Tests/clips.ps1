# Makes the clips of the project's mods, Mods/clips/<id>.clip, which the MODS page shows of a mod before the player has it.
# Mods/clips/README.md says what one is. Each mod's scene (Mods/<id>/Release/preview.json) is played, what it reads of the mod
# is packed, and the clip is written only where it then shows what the whole mod did (Tests/Game/tools/clips/ClipMaker.cs).
# Run it for a mod whose files or scene have changed, and commit the clip with them.
# Usage: pwsh -File Tests/clips.ps1 [<mod id> ...]      every mod with a scene where none is named
# It is drawn on a desktop that is never shown (Agents/Tools/on-hidden-desktop.cs). It ends with 0 once the clips are written.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'temporary-folder.ps1')
. (Join-Path $PSScriptRoot '..\Engine\Tools\one-godot.ps1')

try {
    Assert-NoGodotRuns 'as the clips begin' -Beside 'Super Metroid Rebirth'
    $repository = Split-Path -Parent $PSScriptRoot
    $windows = Join-Path $PSScriptRoot 'Windows'
    & (Join-Path $repository 'Tools\build-godot.ps1') -Project 'Tests\Windows'
    if ($LASTEXITCODE -ne 0) { exit 1 }
    & (Join-Path $repository 'Tools\import-godot.ps1') -Project 'Tests\Windows'
    if ($LASTEXITCODE -ne 0) { exit 1 }
    $godot = & (Join-Path $repository 'Engine\Tools\godot-editor.ps1')
    Assert-NoGodotRuns 'as the clips would start' -Beside 'Super Metroid Rebirth'
    $temporary = Enter-TemporaryFolder
    try {
        & dotnet run (Join-Path $repository 'Agents\Tools\on-hidden-desktop.cs') -- $godot --path $windows --fixed-fps 60 --disable-vsync `
            'res://game_tests/tools/clips/clip_maker.tscn' --windowed --resolution 640x360 -- @args
    }
    finally { Exit-TemporaryFolder $temporary }
    exit $LASTEXITCODE
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}

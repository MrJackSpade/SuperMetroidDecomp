# Builds the checks' Godot project, Tests/Windows (only where its C# has changed), then runs its checks headless through
# the one test-runner scene, in one Godot process and never beside another Godot instance. The one way checks are run.
# Usage: pwsh -File Tests/check.ps1 [--engine-only] [--mod=<folder>] [name ...]
#   With --engine-only first, the checks are the engine's alone, built and run in the engine's own project, which holds
#   nothing of any game (Engine/Tests/EngineOnly): that they pass there is what shows the engine stands without the game.
#   With --mod= and a mod's folder (--mod=Mods/<id>), the checks are those the mod keeps with it. Each lays the mod itself,
#   with the options it is about, so nothing is laid over the others. Give the folder without its drive: pwsh -File cuts
#   an argument at its first colon.
#   With no names, every check runs, the mods' among them. With names, only checks whose class or method name contains one of them run.
#
# The engine's own script does the work (Engine/Tests/check.ps1), which says why the checks run in one process and never
# beside another Godot instance, and where each run's logs are kept: this one gives it the game's checks' project, the
# folders of the game's own code, the game's exported build as an instance of Godot too (--beside), and a temporary folder
# of the run's own (temporary-folder.ps1), so that no run leaves anything behind.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'temporary-folder.ps1')

try {
    $repository = Split-Path -Parent $PSScriptRoot
    $engine = Join-Path $repository 'Engine\Tests\check.ps1'
    if (-not (Test-Path $engine)) { throw "The engine is not here: $engine. It is a submodule: git submodule update --init" }
    $names = @($args)
    if ($names.Count -gt 0 -and $names[0] -eq '--engine-only') {
        $names = @($names | Select-Object -Skip 1)
        & (Join-Path $repository 'Engine\Tools\build-godot.ps1') -Project (Join-Path $repository 'Engine\Tests\EngineOnly')
        if ($LASTEXITCODE -ne 0) { exit 1 }
        $temporary = Enter-TemporaryFolder
        try { & $engine --beside 'Super Metroid Rebirth' @names }
        finally { Exit-TemporaryFolder $temporary }
        exit $LASTEXITCODE
    }
    & (Join-Path $repository 'Tools\build-godot.ps1') -Project 'Tests\Windows'
    if ($LASTEXITCODE -ne 0) { exit 1 }
    $sources = @(& (Join-Path $repository 'Tools\godot-sources.ps1'))
    $temporary = Enter-TemporaryFolder
    try { & $engine --project (Join-Path $PSScriptRoot 'Windows') --sources ($sources -join ';') --beside 'Super Metroid Rebirth' @names }
    finally { Exit-TemporaryFolder $temporary }
    exit $LASTEXITCODE
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}

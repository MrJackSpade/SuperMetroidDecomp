# Builds the C# assembly of one of the repository's Godot projects: the game (Game), the checks (Tests/Windows) or the
# diagnostic (Diagnostic/Windows). The one way a Godot project is built from the command line.
# Usage: pwsh -File Tools/build-godot.ps1 -Project <the project's folder, from the repository's root> [-Optimized]
#
# The engine's own script does the work (Engine/Tools/build-godot.ps1): this one names the project by its whole path and
# gives it the folders of the game's own code, so that a change in any of them is built.
param(
    [Parameter(Mandatory)][string]$Project,
    [switch]$Optimized
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    $repository = Split-Path -Parent $PSScriptRoot
    $engine = Join-Path $repository 'Engine\Tools\build-godot.ps1'
    if (-not (Test-Path $engine)) { throw "The engine is not here: $engine. It is a submodule: git submodule update --init" }
    $sources = @(& (Join-Path $PSScriptRoot 'godot-sources.ps1'))
    & $engine -Project (Join-Path $repository $Project) -Sources $sources -Optimized:$Optimized
    exit $LASTEXITCODE
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}

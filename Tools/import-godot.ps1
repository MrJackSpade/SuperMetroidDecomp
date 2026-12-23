# Has Godot import what one of the repository's Godot projects holds (its pictures, fonts and sounds), as the editor does
# when the project is opened: a project run from the command line, as the checks' is, is never opened in the editor.
# Usage: pwsh -File Tools/import-godot.ps1 -Project <the project's folder, from the repository's root>
#
# The engine's own script does the work (Engine/Tools/import-godot.ps1): this one names the project by its whole path.
param([Parameter(Mandatory)][string]$Project)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    $repository = Split-Path -Parent $PSScriptRoot
    $engine = Join-Path $repository 'Engine\Tools\import-godot.ps1'
    if (-not (Test-Path $engine)) { throw "The engine is not here: $engine. It is a submodule: git submodule update --init" }
    & $engine -Project (Join-Path $repository $Project)
    exit $LASTEXITCODE
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}

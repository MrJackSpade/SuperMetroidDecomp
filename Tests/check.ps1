# Builds the checks' Godot project, Tests/Windows (only where its C# has changed), then runs its checks headless through
# the one test-runner scene, in processes side by side. The one way checks are run.
# Usage: pwsh -File Tests/check.ps1 [--engine-only] [name ...]
#   With --engine-only first, the checks are the engine's alone, built and run in the engine's own project, which holds
#   nothing of any game (Engine/Tests/EngineOnly): that they pass there is what shows the engine stands without the game.
#   With no names, every check runs. With names, only checks whose class or method name contains one of them run.
#
# The engine's own script does the work (Engine/Tests/check.ps1), which says how the checks are shared among processes and
# where each run's logs are kept: this one gives it the game's checks' project and the folders of the game's own code.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    $repository = Split-Path -Parent $PSScriptRoot
    $engine = Join-Path $repository 'Engine\Tests\check.ps1'
    if (-not (Test-Path $engine)) { throw "The engine is not here: $engine. It is a submodule: git submodule update --init" }
    $names = @($args)
    if ($names.Count -gt 0 -and $names[0] -eq '--engine-only') {
        $names = @($names | Select-Object -Skip 1)
        & $engine @names
        exit $LASTEXITCODE
    }
    $sources = @(& (Join-Path $repository 'Tools\godot-sources.ps1'))
    & $engine --project (Join-Path $PSScriptRoot 'Windows') --sources ($sources -join ';') @names
    exit $LASTEXITCODE
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}

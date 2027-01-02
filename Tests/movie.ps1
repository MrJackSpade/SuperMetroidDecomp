# Makes the assets again where the extractor's sources are no longer what they were made from
# (Game/assets.ps1 -IfStale), builds the checks' Godot project (Tests/Windows), then plays one recorded movie through the
# game headless and
# checks the game against the cartridge on every update. The one way a movie is played.
# Usage: pwsh -File Tests/movie.ps1 <movie> [-Until N] [-NoBuild]
#   <movie> is a folder under Tests/TestFixtures/replay-traces (low-13-percent, lowc, full-100-percent, ...), or a path.
#   -Until N stops, as agreeing, once the movie's update N has been played and found to agree.
#   -NoBuild plays the project as it was last built: for a second movie when no code has changed since the first.
# It ends with 0 when the movie agrees as far as it was played, 1 at the first update that differs, 2 on an error,
# and 3 when every update agrees to the movie's end but kinds of enemy it met are not compared yet; stopped by -Until,
# it names those kinds and ends with 0.
param(
    [Parameter(Mandatory)][string]$Movie,
    [int]$Until = 0,
    [switch]$NoBuild
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'temporary-folder.ps1')
. (Join-Path $PSScriptRoot '..\Engine\Tools\one-godot.ps1')

try {
    Assert-NoGodotRuns 'as the movie begins' -Beside 'Super Metroid Rebirth'
    if (-not $NoBuild) {
        & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot '..\Game\assets.ps1') -IfStale
        if ($LASTEXITCODE -ne 0) { exit 2 }

        & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot '..\Tools\build-godot.ps1') -Project 'Tests\Windows'
        if ($LASTEXITCODE -ne 0) { exit 2 }
        & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot '..\Tools\import-godot.ps1') -Project 'Tests\Windows'
        if ($LASTEXITCODE -ne 0) { exit 2 }
    }

    $godot = & (Join-Path $PSScriptRoot '..\Engine\Tools\godot-editor.ps1')

    $trace = $Movie
    if (-not (Test-Path $trace)) { $trace = Join-Path $PSScriptRoot "TestFixtures\replay-traces\$Movie" }
    if (-not (Test-Path $trace)) { throw "No movie trace at $Movie or under Tests/TestFixtures/replay-traces." }
    $trace = (Resolve-Path $trace).Path

    # Each movie has logs of its own, which a later run of another does not write over.
    $name = Split-Path $trace -Leaf
    $project = Join-Path $PSScriptRoot 'Windows'
    $out = Join-Path $project ".godot\movie.$name.out.log"
    $err = Join-Path $project ".godot\movie.$name.err.log"
    $arguments = @('--headless', '--path', "`"$project`"", 'res://game_tests/movies/movie_runner.tscn', '--', "`"$trace`"")
    if ($Until -gt 0) { $arguments += @('--until', "$Until") }
    # Godot runs at the lowest priority, so that a movie takes nothing from whatever else the machine is doing.
    Assert-NoGodotRuns 'as the movie would start' -Beside 'Super Metroid Rebirth'
    $temporary = Enter-TemporaryFolder
    try {
        $process = Start-Process -FilePath $godot -ArgumentList $arguments -NoNewWindow -PassThru `
            -RedirectStandardOutput $out -RedirectStandardError $err
        $null = $process.Handle
        $process.PriorityClass = [System.Diagnostics.ProcessPriorityClass]::Idle
        $process.WaitForExit()
    }
    finally { Exit-TemporaryFolder $temporary }

    Get-Content $out | Write-Output
    $errors = Get-Content $err
    if ($errors) { $errors | ForEach-Object { [Console]::Error.WriteLine($_) } }
    exit $process.ExitCode
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 2
}

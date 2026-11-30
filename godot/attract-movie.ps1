# Renders the attract sequence as a video (#4071): the title's opening, then every set of the title's demos straight
# through, one after another with no return to the title between them, stopping at the end of the last demo. It is
# recorded at 1920x1080 with the game's sound as heard in game, by Godot's movie maker (every frame, sixty a second),
# and made an MP4 (H.264 and AAC) with ffmpeg. The movie maker records the window at the size the project gives it,
# which for a movie (the "movie" feature, project.godot's window overrides marked .movie) is 1920x1080.
# Usage: pwsh -File godot/attract-movie.ps1 [-Out <file.mp4>] [-Demos N] [-NoBuild]
#   -Out is where the video is written; attract.mp4 in the current folder unless given.
#   -Demos N stops after the first N demos (a short one).
#   -NoBuild renders the project as it was last built.
# It ends with 0 when the video is written, and 2 on an error.
param(
    [string]$Out = (Join-Path (Get-Location) 'attract.mp4'),
    [int]$Demos = 0,
    [switch]$NoBuild
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    if (-not $NoBuild) {
        & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot 'build.ps1')
        if ($LASTEXITCODE -ne 0) { exit 2 }
    }

    $godot = $env:GODOT4_BIN
    if (-not $godot) { $godot = [Environment]::GetEnvironmentVariable('GODOT4_BIN', 'User') }
    if (-not $godot) { throw 'GODOT4_BIN is not set. Set it, at user scope, to the Godot .NET executable.' }
    if (-not (Test-Path $godot)) { throw "GODOT4_BIN names a file that does not exist: $godot" }
    $ffmpeg = (Get-Command ffmpeg -ErrorAction Stop).Source

    $Out = [IO.Path]::GetFullPath($Out)
    $folder = Split-Path $Out -Parent
    New-Item -ItemType Directory -Force $folder | Out-Null
    # The movie maker's own recording, made an MP4 once it is whole.
    $recording = [IO.Path]::ChangeExtension($Out, '.avi')
    $log = [IO.Path]::ChangeExtension($Out, '.log')
    $errors = [IO.Path]::ChangeExtension($Out, '.err.log')

    $arguments = @('--path', "`"$PSScriptRoot`"", 'res://game/tools/attract_movie/attract_movie.tscn',
        '--write-movie', "`"$recording`"", '--fixed-fps', '60')
    if ($Demos -gt 0) { $arguments += @('--', '--demos', "$Demos") }
    $process = Start-Process -FilePath $godot -ArgumentList $arguments -Wait -PassThru `
        -RedirectStandardOutput $log -RedirectStandardError $errors
    if ($process.ExitCode -ne 0) {
        Get-Content $errors | ForEach-Object { [Console]::Error.WriteLine($_) }
        throw "The renderer ended with $($process.ExitCode); its output is in $log and $errors."
    }
    if (-not (Test-Path $recording)) { throw "The renderer wrote no recording at $recording." }

    & $ffmpeg -hide_banner -loglevel error -y -i $recording -c:v libx264 -preset slow -crf 16 -pix_fmt yuv420p -c:a aac -b:a 256k -movflags +faststart $Out
    if ($LASTEXITCODE -ne 0) { throw "ffmpeg ended with $LASTEXITCODE making $Out from $recording." }
    Remove-Item $recording
    Write-Output "Written $Out"
    exit 0
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 2
}

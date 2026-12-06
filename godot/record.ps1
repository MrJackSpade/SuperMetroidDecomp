# Renders the game as a video: the attract sequence (#4071), the title's opening, then every set of the title's demos
# straight through, one after another with no return to the title between them, stopping at the end of the last demo;
# or a recorded movie played through the game as godot/movie.ps1 plays it, checked against the cartridge as it goes.
# The game records itself (game/tools/recorder, Recording): every frame at 1920x1080, as fast as the machine draws them,
# encoded by ffmpeg on the graphics card's own HEVC encoder as it goes, and its sound mixed an update at a time. The two are then put
# together as an MP4 (HEVC and AAC).
# Usage: pwsh -File godot/record.ps1 [-Movie <movie> [-Until N] | -Demos N | -Ending] [-NoLights] [-No3D] [-Out <file.mp4>] [-Clean] [-NoBuild]
#   -Movie records that movie, a folder under csharp/test-fixtures/replay-traces (full-100-percent, ...) or a path, in
#   place of the attract sequence; -Until N stops after its update N.
#   -Out is where the video is written; <movie>.mp4, or attract.mp4, in the current folder unless given. Beside it the
#   index of its rooms is written (<out>.rooms.json): each stretch of frames spent in one room, in order, with its
#   frames and seconds, to find and cut out a room's part of the video by.
#   -Demos N stops the attract sequence after its first N demos (a short one).
#   -Ending records the ending by itself, the game cleared in an hour with every item, in place of the attract
#   sequence; ending.mp4 unless -Out is given.
#   -NoLights draws the attract sequence or the ending with the lights off (ENABLE LIGHTS), -No3D with the 3D effects
#   off (3D EFFECTS); a movie is recorded without them.
#   -Clean leaves out the line over the picture that gives each frame's number, the game's update, the movie's update
#   and the room in play,
#   and the timeline written beside the video (<out>.timeline.csv) of how long the frames took and the lights drawn.
#   -RenderingDriver names the driver Godot draws with (opengl3, opengl3_angle), in place of the one it picks itself.
#   -NoBuild renders the project as it was last built.
# It ends with 0 when the video is written, Godot failing as it shuts down after the recording is whole told of and
# the video written all the same, and 2 on an error.
param(
    [string]$Movie = '',
    [int]$Until = 0,
    [string]$Out = '',
    [int]$Demos = 0,
    [switch]$Ending,
    [switch]$NoLights,
    [switch]$No3D,
    [switch]$Clean,
    [string]$RenderingDriver = '',
    [switch]$NoBuild
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    if ($Until -gt 0 -and -not $Movie) { throw '-Until is a movie''s update; give it with -Movie.' }
    if ($Demos -gt 0 -and $Movie) { throw '-Demos is the attract sequence''s; a movie is recorded without it.' }
    if ($Ending -and ($Movie -or $Demos -gt 0)) { throw '-Ending records the ending by itself; give it without -Movie and -Demos.' }
    $trace = ''
    if ($Movie) {
        $trace = $Movie
        if (-not (Test-Path $trace)) { $trace = Join-Path $PSScriptRoot "..\csharp\test-fixtures\replay-traces\$Movie" }
        if (-not (Test-Path $trace)) { throw "No movie trace at $Movie or under csharp/test-fixtures/replay-traces." }
        $trace = (Resolve-Path $trace).Path
    }
    if (-not $Out) { $Out = Join-Path (Get-Location) ($(if ($trace) { (Split-Path $trace -Leaf) } elseif ($Ending) { 'ending' } else { 'attract' }) + '.mp4') }

    # The assets as the extractor makes them now, made again only where its sources changed since they were made.
    & pwsh -NoProfile -NonInteractive -File (Join-Path $PSScriptRoot 'assets.ps1') -IfStale
    if ($LASTEXITCODE -ne 0) { exit 2 }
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
    # The game's own recording, its pictures and its sound apart, put together once both are whole.
    $video = [IO.Path]::ChangeExtension($Out, '.video.mp4')
    $sound = [IO.Path]::ChangeExtension($Out, '.sound.wav')
    $log = [IO.Path]::ChangeExtension($Out, '.log')
    $errors = [IO.Path]::ChangeExtension($Out, '.err.log')
    $timeline = [IO.Path]::ChangeExtension($Out, '.timeline.csv')
    $index = [IO.Path]::ChangeExtension($Out, '.rooms.json')

    # A fixed sixtieth of a second a frame, however long each takes to draw: the game runs one update a frame, and the
    # recording keeps its pictures and sound in step. The window is the recording's size.
    $arguments = @('--path', "`"$PSScriptRoot`"", '--resolution', '1920x1080', '--fixed-fps', '60', '--disable-vsync',
        'res://game/tools/recorder/recorder.tscn')
    if ($RenderingDriver) { $arguments += @('--rendering-driver', $RenderingDriver) }
    $arguments += @('--', '--ffmpeg', "`"$ffmpeg`"", '--video', "`"$video`"", '--sound', "`"$sound`"", '--index', "`"$index`"", '--overlay', "$(-not $Clean)".ToLowerInvariant())
    if ($trace) { $arguments += @('--movie', "`"$trace`"") }
    if ($Until -gt 0) { $arguments += @('--until', "$Until") }
    if ($Demos -gt 0) { $arguments += @('--demos', "$Demos") }
    if ($Ending) { $arguments += @('--ending', 'true') }
    if ($NoLights) { $arguments += @('--lights', 'false') }
    if ($No3D) { $arguments += @('--effects-3d', 'false') }
    if (-not $Clean) { $arguments += @('--timeline', "`"$timeline`"") }
    $process = Start-Process -FilePath $godot -ArgumentList $arguments -Wait -PassThru `
        -RedirectStandardOutput $log -RedirectStandardError $errors
    # The recording is whole once the game has said what it recorded, which it says only after the encoder has taken
    # every frame and the sound's header is written, and has written the index after it. Godot can still fail after
    # that, as it shuts down (a long recording has crashed it there): the recording is put together all the same, and
    # the failure told of. Any failure before that is the recording's own.
    $finished = (Test-Path $index) -and [bool](Get-Content $log | Where-Object { $_ -like 'Recorded *' })
    if ($process.ExitCode -ne 0 -and -not $finished) {
        Get-Content $errors | ForEach-Object { [Console]::Error.WriteLine($_) }
        throw "The recording ended with $($process.ExitCode) before it was whole; its output is in $log and $errors."
    }
    if ($process.ExitCode -ne 0) {
        [Console]::Error.WriteLine("Godot ended with $($process.ExitCode) after the recording was whole, as it shut down; its errors are in $errors.")
    }
    if (-not (Test-Path $video)) { throw "The recording wrote no video at $video." }
    if (-not (Test-Path $sound)) { throw "The recording wrote no sound at $sound." }
    if (-not (Test-Path $index)) { throw "The recording wrote no index of its rooms at $index." }
    Get-Content $log | Where-Object { $_ -like 'Recorded *' -or $_ -like 'The movie *' } | ForEach-Object { Write-Output $_ }

    & $ffmpeg -hide_banner -loglevel error -y -i $video -i $sound -map 0:v -map 1:a -c:v copy -c:a aac -b:a 256k -movflags +faststart $Out
    if ($LASTEXITCODE -ne 0) { throw "ffmpeg ended with $LASTEXITCODE putting $video and $sound together as $Out." }
    Remove-Item $video, $sound
    Write-Output "Written $Out, its rooms indexed in $index"
    exit 0
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 2
}

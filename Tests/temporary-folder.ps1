# The temporary folder of one run of the checks, a movie or a recording: everything they write to the system's temporary
# folder is written in one of the run's own, which goes with the run. A check deletes what it made as it ends, but one
# that is killed, or whose process fails, does not. Dot-source this file, and:
#   $temporary = Enter-TemporaryFolder
#   try { ... } finally { Exit-TemporaryFolder $temporary }
# A run killed before its own end leaves its folder, and the next run of any of them deletes it.
# Build before entering: the compiler's server stays running after a build, and goes on using the folder it began with.

# Deletes a folder and all in it. A link to a folder, as a glitch room's assets are made of, is taken away by itself first,
# and what it leads to, the project's own assets, is left alone: .NET deletes such a link with the rest, but calls it an error.
function Remove-TemporaryFolder([string] $folder) {
    $within = [Collections.Generic.Stack[IO.DirectoryInfo]]::new()
    $within.Push([IO.DirectoryInfo]::new($folder))
    while ($within.Count -gt 0) {
        foreach ($each in $within.Pop().GetDirectories()) {
            if ($each.Attributes -band [IO.FileAttributes]::ReparsePoint) { [IO.Directory]::Delete($each.FullName, $false) }
            else { $within.Push($each) }
        }
    }
    [IO.Directory]::Delete($folder, $true)
}

# Whether anything a run began, whose process was $id and whose folder is $folder, runs still. Windows keeps the number of
# the process that began each one; Linux gives a process whose parent ended to another, so there it is known by the
# temporary folder it was given, which every process the run began has in its environment.
function Test-RunGoesOn([string] $id, [string] $folder) {
    if ($IsWindows) { return [bool](Get-CimInstance Win32_Process -Filter "ParentProcessId = $id") }
    # A folder an earlier clean-up moved aside is named as the run gave it, with -over after.
    $given = "TMPDIR=$($folder -replace '-over$', '')"
    foreach ($process in [IO.Directory]::GetDirectories('/proc')) {
        if ((Split-Path $process -Leaf) -notmatch '^\d+$') { continue }
        # Another user's process, which no run of this user's began, cannot be read; one may end while the others are read.
        try { $variables = [IO.File]::ReadAllText("$process/environ").Split([char]0) }
        catch [UnauthorizedAccessException] { continue }
        catch [IO.FileNotFoundException] { continue }
        catch [IO.DirectoryNotFoundException] { continue }
        if ($variables -contains $given) { return $true }
    }
    return $false
}

# Deletes the folders of runs that are over, then makes this process's and has it and every process it begins use it.
# Returns what Exit-TemporaryFolder is given.
function Enter-TemporaryFolder {
    $runs = Join-Path ([IO.Path]::GetTempPath()) 'metroid-tests'
    New-Item -ItemType Directory -Force -Path $runs | Out-Null
    foreach ($left in [IO.Directory]::GetDirectories($runs)) {
        # A folder is named for the process whose run it is, and when that began, as another may have its number since.
        $id, $began = (Split-Path $left -Leaf).Split('-')
        $owner = Get-Process -Id $id -ErrorAction Ignore
        if ($owner -and "$($owner.StartTime.Ticks)" -eq $began) { continue }
        # What a killed run began may be running still.
        if (Test-RunGoesOn $id $left) { continue }
        # Windows moves no folder a file is open in: one that will not move is in use, and is the next run's to delete.
        $over = "$left-over"
        if (-not $left.EndsWith('-over')) {
            try { [IO.Directory]::Move($left, $over) }
            catch [IO.IOException] { continue }
        }
        else { $over = $left }
        Remove-TemporaryFolder $over
    }

    $folder = Join-Path $runs "$PID-$((Get-Process -Id $PID).StartTime.Ticks)"
    New-Item -ItemType Directory -Path $folder | Out-Null
    # Windows' programs read TEMP and TMP; .NET on Linux reads TMPDIR.
    $entered = [pscustomobject]@{ Folder = $folder; Temp = $env:TEMP; Tmp = $env:TMP; TmpDir = $env:TMPDIR }
    $env:TEMP = $env:TMP = $env:TMPDIR = $folder
    return $entered
}

# Puts the system's temporary folder back, and deletes the run's.
function Exit-TemporaryFolder($entered) {
    $env:TEMP = $entered.Temp
    $env:TMP = $entered.Tmp
    $env:TMPDIR = $entered.TmpDir
    Remove-TemporaryFolder $entered.Folder
}

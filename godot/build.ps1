# Builds the Godot project's C# assembly. The one way the project is built from the command line.
# Usage: pwsh -File godot/build.ps1 [-Optimized]
# Nothing is built when the assembly is newer than the project file and every C# source under engine/ and game/, and
# those sources are the ones it was last built from, built the same way: a check or a movie run on unchanged code starts
# at once.
# -Optimized builds the same assembly with its code optimised, as an exported game's is: for timing what the game costs a
# player's machine (#4439). The next build without it builds it again as usual.
param([switch]$Optimized)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

try {
    $project = Join-Path $PSScriptRoot 'Engine.csproj'
    $log = Join-Path $PSScriptRoot '.godot\build.log'
    New-Item -ItemType Directory -Force -Path (Split-Path $log) | Out-Null

    $assembly = Join-Path $PSScriptRoot '.godot\mono\temp\bin\Debug\Engine.dll'
    $builtFrom = Join-Path $PSScriptRoot '.godot\build.sources'
    $sources = @(Get-Item $project) + @(Get-ChildItem -Recurse -File -Filter '*.cs' -Path (Join-Path $PSScriptRoot 'engine'), (Join-Path $PSScriptRoot 'game'))
    $sourceList = ($sources | ForEach-Object { $_.FullName } | Sort-Object) -join "`n"
    if ($Optimized) { $sourceList += "`n(optimized)" }
    if ((Test-Path $assembly) -and (Test-Path $builtFrom) -and (Get-Content -Raw $builtFrom) -eq $sourceList) {
        $builtAt = (Get-Item $assembly).LastWriteTimeUtc
        $changed = @($sources | Where-Object { $_.LastWriteTimeUtc -gt $builtAt })
        if ($changed.Count -eq 0) {
            Write-Output "Build up to date: no C# source has changed since $($builtAt.ToLocalTime())."
            exit 0
        }
    }

    # Whether the code is optimised is no input MSBuild weighs in building again: going from one to the other, all of it is.
    $wasOptimized = (Test-Path $builtFrom) -and (Get-Content -Raw $builtFrom).EndsWith('(optimized)')
    $whole = if ($wasOptimized -ne $Optimized.IsPresent) { '--no-incremental' } else { '--nologo' }
    & dotnet build $project --configuration Debug "/p:Optimize=$($Optimized.IsPresent)" $whole --nologo -consoleloggerparameters:NoSummary *> $log
    $exit = $LASTEXITCODE

    $problems = Select-String -Path $log -Pattern ': (error|warning) ' | ForEach-Object { $_.Line.Trim() } | Sort-Object -Unique
    if ($problems) { $problems | ForEach-Object { Write-Output $_ } }
    if ($exit -ne 0) {
        if (-not $problems) { Get-Content $log | Write-Output }
        [Console]::Error.WriteLine("Build failed (exit $exit). Full output: $log")
        exit 1
    }
    # What compiles can still fail in the editor: a class made there ([Tool]) that holds a script type that is not is
    # handed a placeholder it cannot take. The sources are checked for that, and the build fails on it.
    & pwsh -NoProfile -File (Join-Path $PSScriptRoot 'check-editor-types.ps1')
    if ($LASTEXITCODE -ne 0) {
        [Console]::Error.WriteLine("Build failed: the editor could not load what is listed above.")
        exit 1
    }

    Set-Content -Path $builtFrom -Value $sourceList -NoNewline
    Write-Output "Build succeeded."
    exit 0
}
catch {
    [Console]::Error.WriteLine("$($_.Exception.ToString())`n$($_.ScriptStackTrace)")
    exit 1
}

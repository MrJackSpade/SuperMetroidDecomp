# Runs the checks kept with this mod, and no others.
# Usage: pwsh -File Mods/better_shinespark/Tests/check.ps1 [name ...]
#   With names, only its checks whose class or method name contains one of them run.
# Called in this process: pwsh -File cuts an argument at its first colon, which a drive's is.
& (Join-Path $PSScriptRoot '../../../Tests/check.ps1') "--mod=$(Split-Path $PSScriptRoot)" @args
exit $LASTEXITCODE

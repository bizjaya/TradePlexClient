param([switch]$DryRun, [switch]$Run)
if ($DryRun -and $Run) { throw 'Choose -DryRun or -Run.' }
$runner = Join-Path $PSScriptRoot 'finquest-fxs-e2e.py'
if ($Run) { & py -3 $runner --run } else { & py -3 $runner --dry-run }
exit $LASTEXITCODE

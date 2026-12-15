param([switch]$DryRun)
if (-not $DryRun) { throw 'This TP640 harness is intentionally dry-run only; it prints the FinQuest member route checklist and sends no HTTP requests.' }
$map = Get-Content (Join-Path $PSScriptRoot 'finquest-route-map.json') -Raw | ConvertFrom-Json
foreach ($entry in $map) {
    $cases = if ($entry.clientMethods.Count) { $entry.clientMethods -join ', ' } else { 'Indirect/local FXS route; verify route contract and captured upstream client call in FinQuest' }
    "{0} {1} -> {2} [{3}]" -f $entry.verb, $entry.route, $entry.controller, $cases
}

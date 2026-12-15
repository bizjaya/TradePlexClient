param([switch]$DryRun)
if (-not $DryRun) { throw 'This plan runner is dry-run only in TP640-p4; no FinQuest server/API calls are permitted in this session.' }
Get-Content (Join-Path $PSScriptRoot 'docs-finquest-fxs-e2e.md') | Where-Object { $_ -match '^\|' }

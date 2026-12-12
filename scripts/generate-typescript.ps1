param([string]$Spec = 'spec/tradeplex-v1.json')
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$inputSpec = (Resolve-Path $Spec).Path
node (Join-Path $PSScriptRoot 'generate-typescript.mjs') $inputSpec
if ($LASTEXITCODE -ne 0) { throw 'TypeScript type generation failed.' }

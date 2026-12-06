param([string]$Spec = 'spec/tradeplex-v1.json')
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$inputSpec = (Resolve-Path $Spec).Path
Push-Location (Join-Path $root 'typescript')
try { npx --no-install openapi-typescript $inputSpec --output src/generated/schema.d.ts
    if ($LASTEXITCODE -ne 0) { throw 'TypeScript type generation failed.' }
} finally { Pop-Location }

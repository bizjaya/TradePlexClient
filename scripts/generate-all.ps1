param([string]$Spec = 'spec/tradeplex-v1.json')
$ErrorActionPreference = 'Stop'
& "$PSScriptRoot/generate-dotnet.ps1" -Spec $Spec
& "$PSScriptRoot/generate-typescript.ps1" -Spec $Spec
$python = if (Get-Command python -ErrorAction SilentlyContinue) { 'python' } else { 'py' }
& $python "$PSScriptRoot/generate_python.py" $Spec
if ($LASTEXITCODE -ne 0) { throw 'Python generation failed.' }

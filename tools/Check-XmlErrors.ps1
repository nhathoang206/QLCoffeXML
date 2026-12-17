[CmdletBinding()]
param([switch]$NoRestore)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'Verification/Verification.csproj'
$dotnetArgs = @('run', '--project', $project, '-c', 'Release')
if ($NoRestore) { $dotnetArgs += '--no-restore' }
& dotnet @dotnetArgs -- --errors
exit $LASTEXITCODE

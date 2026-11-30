param([string]$GameDir='C:\Program Files (x86)\Steam\steamapps\common\Monsterpatch')
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
dotnet build EnemyScaling.csproj -c Release --nologo "-p:GameDir=$GameDir" -p:NuGetAudit=false
if($LASTEXITCODE){throw 'Runtime build failed'}
dotnet build patcher/Patcher.csproj -c Release --nologo -p:NuGetAudit=false
if($LASTEXITCODE){throw 'Patcher build failed'}
$d='release\BepInEx\plugins\MonsterpatchEnemyScaling'
$q='release\BepInEx\patchers'
New-Item -ItemType Directory -Force $d,$q | Out-Null
Remove-Item "$d\Monsterpatch_EnemyScaling.dll" -ErrorAction SilentlyContinue
Copy-Item 'bin\Release\netstandard2.1\Monsterpatch_EnemyScaling_Runtime.dll' $d -Force
Copy-Item 'patcher\bin\Release\net472\Monsterpatch_EnemyScaling_Patcher.dll' $q -Force
Write-Host 'Built release\BepInEx'

param([switch]$Rebuild)
$ErrorActionPreference="Stop"
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$version=((Get-Content "$root/ProjectSettings/ProjectVersion.txt" -First 1) -split ' ')[1]
$exe="$env:ProgramFiles/Unity/Hub/Editor/$version/Editor/Unity.exe"
if(Test-Path "$root/Temp/UnityLockfile"){throw 'Feche o editor do Cinza antes do teste em lote.'}
if(!(Test-Path $exe)){throw $exe}
if($Rebuild){
    & "$PSScriptRoot/Field.ps1" -Generate
    $method='FieldSetup.Verify'
}else{$method='FieldCheck.Run'}
$log="$root/Logs/Field-$(Get-Date -Format yyyyMMdd-HHmmss).log"
& $exe -batchmode -projectPath $root -executeMethod $method -logFile $log | Out-Null
if($LASTEXITCODE -or !(Select-String -Path $log -SimpleMatch 'FIELD END True')){throw "Falha no teste. Consulte $log"}
Select-String -Path $log -Pattern 'FIELD SAMPLE|FIELD END|SOLE '


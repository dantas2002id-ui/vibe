param([switch]$Rebuild)
$ErrorActionPreference="Stop"
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$version=((Get-Content "$root/ProjectSettings/ProjectVersion.txt" -First 1) -split ' ')[1]
$exe="$env:ProgramFiles/Unity/Hub/Editor/$version/Editor/Unity.exe"
if(Test-Path "$root/Temp/UnityLockfile"){throw 'Feche o editor do Cinza antes do teste em lote.'}
if(!(Test-Path $exe)){throw $exe}
if($Rebuild){
    & "$PSScriptRoot/Blender.ps1" -Generate
    $method='LabSetup.Verify'
}else{$method='LabCheck.Run'}
$log="$root/Logs/Lab-$(Get-Date -Format yyyyMMdd-HHmmss).log"
& $exe -batchmode -projectPath $root -executeMethod $method -logFile $log | Out-Null
if($LASTEXITCODE -or !(Select-String -Path $log -SimpleMatch 'LAB RESULT True')){throw "Falha no teste. Consulte $log"}
Select-String -Path $log -Pattern 'LAB RESULT|LAB CHECK'

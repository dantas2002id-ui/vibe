$ErrorActionPreference='Stop'
$root=Resolve-Path "$PSScriptRoot/../.."
if(!(Select-String 'RESEARCH PASS' "$root/Logs/ResearchPrecision.log" -Quiet)){throw 'Check Unity run'}
& "$PSScriptRoot/AnalyzeArc.ps1" | Out-Null
foreach($tool in 'FitArc','Crossings','ClockAudit','FlurryAudit','ExternalAudit','QueueAudit','CancelAudit','RollAudit'){
 & node "$PSScriptRoot/$tool.cjs" | Out-Null
 if($LASTEXITCODE){throw $tool}
}
& "$PSScriptRoot/VerifyContact.ps1"
'ARENA PASS'

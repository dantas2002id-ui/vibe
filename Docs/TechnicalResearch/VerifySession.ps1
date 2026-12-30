$ErrorActionPreference='Stop'
$dir="$PSScriptRoot/ComparativeResults"
$root=Resolve-Path "$PSScriptRoot/../.."
& "$PSScriptRoot/VerifyArena.ps1"
foreach($tool in 'CompareSlip','CompareDuel','JointAudit','StrideAudit','TurnAudit'){
 & node "$PSScriptRoot/$tool.cjs"|Out-Null
 if($LASTEXITCODE){throw $tool}
}
foreach($name in 'FieldLow','FieldOnline','FieldHigh','FieldControl','FieldDuel','FieldBalance','FieldBalanceLow','FieldBalanceHigh','FieldSlip','FieldPlan','SurfaceStudy','SurfaceReverse'){
 if(!(Select-String 'SLIP PASS|SURFACE PASS' "$root/Logs/$name.log" -Quiet)){throw $name}
}
$main=Import-Csv "$dir/Surface.csv"
$reverse=Import-Csv "$dir/SurfaceReverse.csv"
if($main.Count -ne 288 -or $reverse.Count -ne 288){throw 'count'}
$summary=foreach($i in 0..11){
 $m=$i%6
 $sun=[int][math]::Floor($i/6)
 $x=@($main|Where-Object {$_.mode -eq $m -and $_.reverse -eq $sun}|ForEach-Object {[double]$_.cpuRenderMs}|Sort-Object)
 $y=@($reverse|Where-Object {$_.mode -eq $m -and $_.reverse -eq $sun}|ForEach-Object {[double]$_.cpuRenderMs}|Sort-Object)
 if($x.Count -ne 24 -or $y.Count -ne 24){throw 'mode'}
 $a=(Get-FileHash "$root/Logs/Material$i.png").Hash
 $b=(Get-FileHash "$root/Logs/ReverseMaterial$i.png").Hash
 [pscustomobject]@{id=$i;equal=$a -eq $b;normal=[math]::Round(($x[11]+$x[12])/2,3);reverse=[math]::Round(($y[11]+$y[12])/2,3)}
}
$summary|Export-Csv "$dir/SurfaceOrder.csv"
if(@($summary|Where-Object {!$_.equal}).Count){throw 'Image drift'}
if(@($reverse|Where-Object {[double]$_.driftMm -gt .01}).Count){throw 'Reverse pose drift'}
$stride=Import-Csv "$dir/StrideComparison.csv"|Where-Object {$_.phase -eq 'all' -and $_.variant -eq 'BalanceOnline'}
if(@($stride).Count -ne 3){throw 'Stride coverage'}
foreach($r in $stride){
 if([int]$r.ankleBelow12cm -ne 0 -or [double]$r.peakSpeed -gt 14.51 -or [double]$r.maxSlipMm -gt 10){throw 'Stride regression'}
}
foreach($r in Import-Csv "$dir/Turns.csv"){
 if([double]$r.angleMax -gt 42.01 -or [double]$r.rootErrorMm -gt .01){throw 'Heading or root drift'}
}
foreach($r in Import-Csv "$dir/Support.csv"){
 if($r.trial -ne 'base' -and [int]$r.penetrations -gt 0){throw 'Terrain regression'}
}
$summary|Format-Table
'SESSION PASS'


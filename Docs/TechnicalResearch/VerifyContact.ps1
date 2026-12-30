$ErrorActionPreference='Stop'
$dir="$PSScriptRoot/ComparativeResults"
function Check-Result($condition,$label){if(!$condition){throw "Mismatch $label"}}
$cases=@{Crossings=1500;CrossingSummary=180;GuardHistory=336;Precision=7;Judgments=78;Weapons=1111;BladeArc=4332;ArcSummary=108;ArcValidation=108}
foreach($file in $cases.Keys){
 $rows=Import-Csv "$dir/$file.csv"
 Check-Result ($rows.Count -eq $cases[$file]) $file
}
$tests=Import-Csv "$dir/Crossings.csv"
Check-Result (($tests|Group-Object attack,hz,z,x,speed).Count -eq 1500) 'duplicate'
foreach($r in $tests){
 $contact=[double]$r.reference -ge 0
 Check-Result ($contact -eq ([double]$r.angular -ge 0)) 'angular'
 Check-Result ($contact -eq ([double]$r.trueGap -le .39)) 'distance'
 if($contact){
 $delay=[double]$r.angular-[double]$r.reference
 Check-Result ($delay -ge (-1/240-.00002) -and $delay -le (1/[int]$r.hz+.00002)) 'latency'
 }
}
foreach($r in Import-Csv "$dir/Precision.csv"){
 Check-Result (([bool]::Parse($r.explicitFloat)) -eq ([int]$r.offset -ge 0)) 'float'
}
foreach($r in Import-Csv "$dir/GuardHistory.csv"){
 if($r.angle -eq 0 -and $r.held -eq 'True' -and $r.tap -eq 'True'){
 $last=if($r.previous -eq 'miss'){12}else{16}
 Check-Result ([bool]::Parse($r.perfect) -eq ([int]$r.delayTicks -le $last)) 'history'
 }
}
$isshin=Import-Csv "$dir/Judgments.csv"|Where-Object Animation -eq 100003040
Check-Result ($isshin.Count -eq 4 -and ($isshin|Where-Object Judge -eq 733).Ref -eq 54000733) 'judgment'
Write-Output 'CONTACT PASS'


$ErrorActionPreference='Stop'
& "$PSScriptRoot/VerifySession.ps1"
$dir="$PSScriptRoot/ComparativeResults"
$root=Resolve-Path "$PSScriptRoot/../.."
foreach($tool in 'EffectAudit','AbilityAudit','CrossingAudit','DialogueContract','FlexAudit','MirrorAudit','AimAudit','HipAudit','LateralAudit','TerrainAudit','FreeAudit','ParryAudit','ProtectionAudit','GuardAudit','PursuitAudit','HoldoutAudit','EncounterAudit','RangeAudit','MemoryAudit','RushAudit','MatchedAudit','DescentAudit','SupportAudit','BoundaryAudit','ReadinessAudit','TurnStudy','FootTravel','SeriesAudit','ReachAudit','CadenceAudit','StrikeClockAudit','FringeAudit','OnsetAudit','MovingAudit','BoundsAudit','MicroAudit','VariableAudit','DeadlineAudit','RepeatAudit','SwitchAudit','TurnRateAudit','SwitchComparison','PairClockAudit','RetreatAudit','MeshCheckAudit','BootReport'){
 & node "$PSScriptRoot/$tool.cjs" | Out-Null
 if($LASTEXITCODE){throw $tool}
}
$labels=@{Ability='ABILITY PASS 34';Crossing='CROSSING PASS';Effects='EFFECT PASS'}
foreach($log in $labels.Keys){
 if(!(Select-String $labels[$log] "$root/Logs/$log.log" -Quiet)){throw $log}
}
if(@(Import-Csv "$dir/DialogueTests.csv").Count -ne 9){throw 'Dialogue'}
$flex=Import-Csv "$dir/Flex.csv"|Where-Object phase -eq all
foreach($hz in 30,60,120){
 $r=@($flex|Where-Object {([int]$_.hz -eq $hz) -and $_.version -eq 'current'})
 $b=@($flex|Where-Object {([int]$_.hz -eq $hz) -and $_.version -eq 'KneeBaseline'})
 $gap=Import-Csv "$dir/Clearance$hz.csv"
 if($r.Count -ne 1 -or $b.Count -ne 1 -or $gap.Count -lt 11.9*$hz -or $r.samples -ne $b.samples){throw "Coverage $hz"}
 foreach($k in 'peakKnee','p95Knee','lockedMs','handRelative'){
  if([double]$r[0].$k -ge [double]$b[0].$k){throw "$k $hz"}
 }
 if(@($gap|Where-Object {[double]$_.gapMm -le 0 -or [double]$_.fullMm -le 0 -or [double]$_.sweptMm -le 0}).Count){throw "Separation $hz"}
}
$mirrors=@(Import-Csv "$dir/Mirror.csv"|Where-Object phase -eq all)
if($mirrors.Count -ne 3){throw 'Mirror coverage'}
foreach($m in $mirrors){
 if([double]$m.rootMm -gt .01 -or [double]$m.yawError -gt .01 -or [double]$m.peakSlipMm -gt 10 -or [double]$m.sweptMm -le 0 -or [double]$m.fullMm -le 0){throw 'Mirror regression'}
}
$reach=@(Import-Csv "$dir/Reach.csv"|Where-Object phase -eq all)
if($reach.Count -ne 3){throw 'Reach coverage'}
foreach($m in $reach){
 if([int]$m.unreachable -or [int]$m.mirrorUnreachable -or [double]$m.peakResidualMm -gt .1 -or [double]$m.mirrorResidualMm -gt .1){throw 'Unreachable ankle'}
}
foreach($v in 0,1,2){
 $log=@('FieldCheckBase','FieldCheck','FieldCheckSlow')[$v]
 if(!(Select-String "REVIEW PASS v$v " "$root/Logs/$log.log" -Quiet)){throw $log}
}
foreach($f in 'Effect','EffectBack','EffectBlock','EffectFront','EffectLeft','EffectRoot'){
 $rows=Import-Csv "$dir/${f}Summary.csv"
 if($rows.Count -ne 8 -or ($rows.mask -join ',') -ne '0,1,2,3,4,5,6,7'){throw $f}
}
$cross=Get-Content "$dir/CrossingMetrics.json" -Raw|ConvertFrom-Json
if($cross.db -gt -8 -or $cross.peakSignal -ge 1){throw 'Crossing signal'}
if(@(Import-Csv "$dir/DialogueTests.csv"|Where-Object result -ne ok).Count){throw 'Dialogue failure'}
foreach($log in 'FieldTerrainLow','FieldTerrain','FieldTerrainHigh','FieldFreeLow','FieldFree','FieldFreeHigh','FieldCheckFree'){
 if(!(Select-String '^(SLIP|FREE) PASS' "$root/Logs/$log.log" -Quiet)){throw $log}
}
foreach($hz in 30,60,120){
 $free=@(Import-Csv "$dir/Free.csv"|Where-Object {$_.zone -eq 'all' -and $_.hz -eq $hz})
 $terrain=@(Import-Csv "$dir/Terrain.csv"|Where-Object {$_.variant -eq 'Terrain' -and $_.phase -eq 'all' -and $_.hz -eq $hz})
 if($free.Count -ne 1 -or $terrain.Count -ne 1){throw 'Terrain coverage'}
 $a=$free[0]
 $b=$terrain[0]
 if([double]$a.peakSlipMm -gt 5 -or [double]$a.minHeightMm -lt -1 -or [int]$a.airFrames -or [int]$a.unclearFrames -or [double]$a.maxReachErrorMm -gt .1){throw "Free $hz"}
 if([double]$b.peakSlideMm -gt 5 -or [double]$b.lowMm -lt -1 -or [int]$b.air -or [int]$b.unresolved -or [double]$b.maxErrorMm -gt .1){throw "Terrain $hz"}
}
if(!(Select-String '^TIMING PASS 24' "$root/Logs/FieldTiming.log" -Quiet)){throw 'Timing replay'}
if(!(Select-String '^PROTECTION PASS 8928 1440' "$root/Logs/FieldProtection.log" -Quiet)){throw 'Protection'}
if(!(Select-String '^PARRY PASS 14160' "$root/Logs/FieldParry.log" -Quiet)){throw 'Parry'}
if(!(Select-String '^CONTROLS PASS 108' "$root/Logs/FieldProtection.log" -Quiet)){throw 'Heavy control parity'}
if(!(Select-String '^PARRY PASS 14160 True' "$root/Logs/FieldParry.log" -Quiet)){throw 'Ordered timing'}
if(!(Select-String '^PURSUIT PASS 8 x 30720' "$root/Logs/FieldPursuit.log" -Quiet)){throw 'Approach'}
if(!(Select-String '^HOLDOUT PASS 2 x 10240' "$root/Logs/FieldHoldout.log" -Quiet)){throw 'Holdout'}
foreach($entry in 'ENCOUNTER PASS 384','PATHS PASS 512','MEMORY PASS 960','RUSH PASS 11680','OBSERVED PASS 768','RESEARCH PASS'){
 if(!(Select-String "^$entry$" "$root/Logs/FieldEncounters.log" -Quiet)){throw $entry}
}
if(!(Select-String '^MATCHED PASS 1536$' "$root/Logs/FieldMatched.log" -Quiet)){throw 'Matched'}
if(!(Select-String '^BOUNDARY PASS 2 x 320' "$root/Logs/FieldBoundary.log" -Quiet)){throw 'Decision events'}
foreach($suffix in 'Low','','High'){
 foreach($variant in 'Descent','Settle','ArcFree','ArcTerrain','EdgeFree','EdgeTerrain','AltBase','AltEdge','AltLane','AltPivot','AltGuide','AltSweep','AltCurve','AltMargin','RevBase','RevMargin'){
  if(!(Select-String '^SLIP PASS ' "$root/Logs/Field$variant$suffix.log" -Quiet)){throw "Missing $variant$suffix"}
 }
}
$all=@(Import-Csv "$dir/SupportSummary.csv"|Where-Object phase -eq 'all')
if($all.Count -ne 54){throw 'Support set'}
foreach($row in $all|Where-Object {$_.variant -eq 'Edge' -and $_.path -ne 'Alternate'}){
 $control=@($all|Where-Object {$_.path -eq $row.path -and $_.hz -eq $row.hz -and $_.variant -eq 'base'})
 if($control.Count -ne 1 -or [int]$row.air -or [double]$row.lowMm -lt -.1 -or [double]$row.gapMm -le 0 -or [double]$row.errorMm -gt .1 -or [double]$row.totalMm -ge [double]$control[0].totalMm){throw "Support $($row.hz) $($row.path)"}
}
foreach($v in 'AltBlend','AltLanding','AltWindow','AltToe','AltPlant','AltRamp','RevToe'){
 foreach($hz in 'Low','','High'){
  if(!(Select-String '^SLIP PASS ' "$root/Logs/Field$v$hz.log" -Quiet)){throw "$v$hz"}
 }
}
foreach($v in 'Reference','Landing','Coast','Reserve'){
 if(!(Select-String '^LANDING PASS ' "$root/Logs/FieldPreview$v.log" -Quiet)){throw $v}
}
foreach($i in 6304,6305,6306,6307,6504,6505,6506,6507,6309,6310,6509,6510){
 if((Get-Item "$root/Logs/Support$i.png").Length -lt 1000){throw "Frame $i"}
}
foreach($key in 'Series','Validation','ReachStudy','Refine','TimingStudy'){
 $n=if($key -in 'Series','Validation','ReachStudy'){12}else{18}
 if(!(Select-String "^SERIES PASS $n$" "$root/Logs/Field$key.log" -Quiet)){throw $key}
}
$results=Import-Csv "$dir/TurnStudy.csv"
if($results.Count -ne 78 -or @(Import-Csv "$dir/FootTravel.csv").Count -ne 78){throw 'Foot coverage'}
if(!(Select-String '^CADENCE PASS 21216$' "$root/Logs/FieldCadence.log" -Quiet)){throw 'Cadence'}
$reach=@(Import-Csv "$dir/ReachSummary.csv"|Where-Object {$_.variant -in 'Reserve','Project'})
if($reach.Count -ne 12){throw 'Reach set'}
foreach($r in $reach){
 if([int]$r.failedReach -or [int]$r.air -or [int]$r.unresolved -or [double]$r.minHeightMm -lt -.1){throw "Reach $($r.variant) $($r.path) $($r.hz)"}
}
$combatRuns=@{StrikeClock='STRIKECLOCK PASS 27000';Fringe='FRINGE PASS 10692';Onset='ONSET PASS 6188';MovingContact='MOVING PASS 5120';Bounds='BOUNDS PASS 22528';RampContact='RAMPTEST PASS 27648';Micro='MICRO PASS 630';Variable='VARIABLE PASS 10560';Deadline='DEADLINE PASS 2496';Repeat='REPEAT PASS 3960';Switchback='SERIES PASS 12';TurnRate='SERIES PASS 12';Corridor='SERIES PASS 12';Footprint='SERIES PASS 12';PairClock='PAIRCLOCK PASS 13104';PairFine='PAIRFINE PASS 17712';Retreat='RETREAT PASS 1024';Rim='RIM PASS 1024';Space='SPACE PASS 1024';EdgeOnly='EDGEONLY PASS 4608';MeshCheck='SERIES PASS 6';BootAxis='SERIES PASS 12';ActualBoot='SERIES PASS 12';Zigzag='SERIES PASS 12';FlexBoot='SERIES PASS 12';Exchange='SERIES PASS 12';TravelBudget='SERIES PASS 12';BudgetBack='SERIES PASS 6';PassBoot='SERIES PASS 12'}
foreach($key in $combatRuns.Keys){
 if(!(Select-String ("^"+$combatRuns[$key]+"$") "$root/Logs/Field$key.log" -Quiet)){throw $key}
}
foreach($v in 'Zigzag','Budget'){
 if(!(Select-String '^LANDING PASS ' "$root/Logs/Preview$v.log" -Quiet)){throw $v}
}
$budget=@(Import-Csv "$dir/MeshCheck/BootReport.csv" | Where-Object {$_.variant -eq 'Budget'})
if($budget.Count -ne 2){throw 'Budget coverage'}
foreach($r in $budget){
 if([int]$r.pose -or [int]$r.between -or [int]$r.uncertain -or [int]$r.reachFailures -or [int]$r.aboveLimit -or [double]$r.minGap -le 0){throw "Budget $($r.route)"}
}
'CURRENT PASS'

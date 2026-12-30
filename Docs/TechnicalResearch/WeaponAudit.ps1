$ErrorActionPreference='Stop'
. "$PSScriptRoot/ReadEditor.ps1" DS3
. "$PSScriptRoot/EditorMetrics.ps1"
$tab=$bank.Params
$files=@{}
foreach($f in Read-Group c0000){$files[$f.Key]=$f}
$lookup=@{}
foreach($b in $tab['BehaviorParam_PC'].Rows){
 $k="$($b['variationId'].Value)/$($b['behaviorJudgeId'].Value)"
 $lookup[$k]+=@($b)
}
$cache=@{}
$rows=foreach($w in $tab['EquipParamWeapon'].Rows){
 if($w.ID -lt 1000000 -or $w.ID%10000){continue}
 $variation=$w['behaviorVariationId'].Value
 $normal=$w['wepmotionCategory'].Value
 $special=$w['spAtkCategory'].Value
 foreach($id in 30000,30010,34000){
 $hits=@()
 foreach($cat in $special,$normal){
 if(!$cat){continue}
 $key='a{0:D2}' -f [int]$cat
 if(!$files[$key]){continue}
 if(!$cache[$key]){
 $cache[$key]=@{}
 foreach($a in (Read-Timeline $files[$key]).Animations){
 if($a.ID -in 30000,30010,34000){$cache[$key][[string]$a.ID]=@(Read-Events $a)}
 }
 }
 $events=$cache[$key][[string]$id]
 $hits=@($events|Where-Object Type -eq 1|Sort-Object Start)
 if($hits.Count){break}
 }
 $common=[ordered]@{weapon=$w.ID;variation=$variation;normal=$normal;special=$special;animation=$id}
 if(!$hits.Count){[pscustomobject]($common+@{status='noTimelineHit'});continue}
 foreach($h in $hits){
 $matchesForHit=$lookup["$variation/$($h.Key)"]
 $b=if($matchesForHit.Count -eq 1){$matchesForHit[0]}
 $at=if($b -and $b['refType'].Value -eq 0){$tab['AtkParam_Pc'][[int]$b['refId'].Value]}
 $direct=$tab['BehaviorParam_PC'][[int](100000000+1000*$variation+$h.Key)]
 $status=if(!$matchesForHit -and $direct){'idOnly'}elseif(!$matchesForHit){'noBehavior'}elseif(!$b){'ambiguous'}elseif($b['refType'].Value -ne 0){'otherRef'}elseif(!$at){'noAttack'}else{'linked'}
 $shapes=if($at){foreach($i in 0..15){
 $cell=$at["Hit${i}_Radius"]
 if($cell -and $cell.Value -gt 0){Values-For $at "Hit${i}_Radius Hit${i}_DmyPoly1 Hit${i}_DmyPoly2 Hit${i}_hitType"}
 }}
 [pscustomobject]($common+[ordered]@{status=$status;candidate=$direct.ID;timeline=$key;judge=$h.Key;start=$h.Start;end=$h.Stop;nextR1=First-Frame $events 4;roll=First-Frame $events 26;move=First-Frame $events 11;guard=First-Frame $events 22;behavior=$b.ID;attack=$at.ID;stamina=if($b){$b['stamina'].Value};stopTime=if($at){$at['HitStopTime'].Value};shapes=$shapes -join '/'})
 }
 }
}
if(!($rows|Where-Object {$_.weapon -eq 2010000 -and $_.attack -eq 2300000})){throw 'Long Sword control failed'}
$rows|Select-Object weapon,variation,normal,special,animation,status,candidate,timeline,judge,start,end,nextR1,roll,move,guard,behavior,attack,stamina,stopTime,shapes|Export-Csv "$PSScriptRoot/ComparativeResults/Weapons.csv"
$rows|Group-Object status|Select-Object Name,Count


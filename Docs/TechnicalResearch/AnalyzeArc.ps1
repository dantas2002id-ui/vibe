$ErrorActionPreference='Stop'
$dir=Join-Path $PSScriptRoot ComparativeResults
$data=Import-Csv "$dir/BladeArc.csv"
if($data.Count -ne 4332){throw 'Incomplete scan'}
$summary=foreach($group in ($data | Group-Object hz,attack)){
 foreach($zone in 'all','front','side'){
 $samples=@($group.Group | Where-Object {$zone -eq 'all' -or (([Math]::Abs([int]$_.deg) -le 30) -eq ($zone -eq 'front'))})
 foreach($radius in .31,.39,.47){
 $both=$logic=$visual=$late=0
 $times=@($(foreach($r in $samples){
 $l=[double]$r.firstLogicMs -ge 0
 $v=if($radius -eq .39){[double]$r.firstVisualMs -ge 0}else{[double]$r.nearestActive -le $radius}
 if($l -and $v){$both++;if($radius -eq .39){[double]$r.firstVisualMs-[double]$r.firstLogicMs}}
 elseif($l){$logic++;if([double]$r.nearestAll -le $radius){$late++}}
 elseif($v){$visual++}
 }) | Sort-Object)
 $median=if($times.Count){[math]::Round(($times[[math]::Floor(($times.Count-1)/2)]+$times[[math]::Floor($times.Count/2)])/2,2)}
 [pscustomobject]@{hz=$samples[0].hz;attack=$samples[0].attack;zone=$zone;radius=$radius;n=$samples.Count;both=$both;logicOnly=$logic;outsideWindow=$late;visualOnly=$visual;medianMs=$median}
 }
 }
}
$summary | Export-Csv "$dir/ArcSummary.csv"
$summary | Where-Object {$_.hz -eq 120 -and $_.radius -eq .39} | Format-Table



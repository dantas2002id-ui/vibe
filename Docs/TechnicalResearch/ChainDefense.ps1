$ErrorActionPreference='Stop'
. "$PSScriptRoot/ReadEditor.ps1" SDT
. "$PSScriptRoot/EditorMetrics.ps1"
[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',($d.DataPath+'\'))
try{
 $tab=$bank.Params
 $all=@($tab['BehaviorParam'].Rows|Where-Object {$_['refType'].Value -eq 0})
 $results=foreach($variation in 50600,50601,51000,54000,71000,71100){
  $alias='c'+[math]::Floor($variation/10)
  $map=@{}
  foreach($row in $all|Where-Object {$_['variationId'].Value -eq $variation}){
   $judge=[int]$row['behaviorJudgeId'].Value
   $map[$judge]=@($map[$judge])+@([int]$row['refId'].Value)|Where-Object {$_ -ne $null}|Sort-Object -Unique
  }
  foreach($entry in Read-Group $alias){
   foreach($an in (Read-Timeline $entry).Animations|Where-Object {$_.Events.Type -contains 1}){
    $hits=@(Read-Events $an|Where-Object Type -eq 1|Sort-Object Start)
    $times=@($hits.Start|Sort-Object -Unique)
    if($times.Count -lt 2){continue}
    $gaps=for($i=1;$i -lt $times.Count;$i++){$times[$i]-$times[$i-1]}
    $missing=0;$change=0;$longer=0;$restrict=0;$endChange=0
    foreach($h in $hits){
     $ids=@($map[[int]$h.Key])
     if($ids.Count -ne 1 -or $null -eq $ids[0]){$missing++;continue}
     $atk=$tab['AtkParam_Npc'][[int]$ids[0]]
     if(!$atk){$missing++;continue}
     if($atk['justDeflectedAction'].Value -ne $atk['deflectedAction'].Value){$change++;if($h.Start -eq $times[-1]){$endChange++}}
     if($atk['knockbackDist_JustGuard'].Value -gt $atk['knockbackDist_Guard'].Value){$longer++}
     if($atk['disableJustGuard_vsGuardAttribute0'].Value){$restrict++}
    }
    [pscustomobject]@{Variant=$variation;TAE=$entry.Key;ID=$an.ID;Events=$hits.Count;Starts=$times.Count;Min60=($gaps|Measure-Object -Minimum).Minimum;Last60=@($gaps)[-1];Span60=$times[-1]-$times[0];Unknown=$missing;Different=$change;DifferentLast=$endChange;ExtraPush=$longer;Flag0=$restrict}
   }
  }
 }
 if(!$results){throw 'No chains'}
 $results|Export-Csv "$PSScriptRoot/ComparativeResults/Chains.csv"
 Write-Host "Sequences $($results.Count)"
}finally{[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',"$app\")}

$ErrorActionPreference='Stop'
. "$PSScriptRoot/ReadEditor.ps1" SDT
. "$PSScriptRoot/EditorMetrics.ps1"
[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',($d.DataPath+'\'))
try{
 $dir="$PSScriptRoot/ComparativeResults"
 $cases=Import-Csv "$dir/Chains.csv"|Where-Object {$_.Unknown -ne 0 -or $_.Variant -eq 54000}
 $tab=$bank.Params
 $rows=foreach($group in $cases|Group-Object Variant){
  $variation=[int]$group.Name
  $alias='c'+[math]::Floor($variation/10)
  $behaviors=@($tab['BehaviorParam'].Rows|Where-Object {$_['variationId'].Value -eq $variation})
  foreach($entry in Read-Group $alias){
   $ids=@($group.Group|Where-Object TAE -eq $entry.Key|ForEach-Object {[long]$_.ID})
   if(!$ids.Count){continue}
   foreach($an in (Read-Timeline $entry).Animations|Where-Object ID -in $ids){
    foreach($hit in Read-Events $an|Where-Object Type -eq 1|Sort-Object Start){
     $matchesForHit=@($behaviors|Where-Object {$_['behaviorJudgeId'].Value -eq $hit.Key})
     $r=[ordered]@{Variant=$variation;File=$entry.Key;Animation=$an.ID;Start=$hit.Start;Stop=$hit.Stop;Judge=$hit.Key;Status='noBehavior';Type='';Ref='';Guard='';Perfect='';NormalAction='';PerfectAction='';Flag0='';Flag1=''}
     if($matchesForHit.Count -gt 1){$r.Status='multiple'}
     if($matchesForHit.Count -eq 1){
      $be=$matchesForHit[0];$r.Type=$be['refType'].Value;$r.Ref=$be['refId'].Value
      $r.Status='otherType'
      if($r.Type -eq 0){
       $atk=$tab['AtkParam_Npc'][[int]$r.Ref]
       $r.Status='noAttack'
       if($atk){
        $r.Status='ok'
        $r.Guard=Format-Number $atk['knockbackDist_Guard'].Value
        $r.Perfect=Format-Number $atk['knockbackDist_JustGuard'].Value
        $r.NormalAction=$atk['deflectedAction'].Value
        $r.PerfectAction=$atk['justDeflectedAction'].Value
        $r.Flag0=$atk['disableJustGuard_vsGuardAttribute0'].Value
        $r.Flag1=$atk['disableJustGuard_vsGuardAttribute1'].Value
       }
      }
     }
     [pscustomobject]$r
    }
   }
  }
 }
 if(@($rows|Where-Object Animation -eq 100003040).Count -ne 4){throw 'Isshin case mismatch'}
 $rows|Export-Csv "$dir/Judgments.csv"
 $rows|Where-Object Animation -eq 100003040|ConvertTo-Csv
 $rows|Group-Object Status|Select-Object Name,Count
}finally{[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',"$app\")}

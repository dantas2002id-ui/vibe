$ErrorActionPreference='Stop'
. "$PSScriptRoot/ReadEditor.ps1" SDT
. "$PSScriptRoot/EditorMetrics.ps1"
[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',($d.DataPath+'\'))
try{
 $dir="$PSScriptRoot/ComparativeResults"
 $cases=Import-Csv "$dir/Judgments.csv"
 $tab=$bank.Params
 $families=@(5060,5100,5400,7110)
 $index=@{};$uses=@{};$actors=@{}
 foreach($npc in $tab['NpcParam'].Rows){
  $var=[int]$npc['behaviorVariationId'].Value
  if([math]::Floor($var/10) -in $families){$actors[$var]=1+$actors[$var]}
 }
 foreach($b in $tab['BehaviorParam'].Rows){
  $var=[int]$b['variationId'].Value
  $j=[int]$b['behaviorJudgeId'].Value
  $uses[$j]=1+$uses[$j]
  if([math]::Floor($var/10) -notin $families){continue}
  $key="$var/$j"
  if(!$index.ContainsKey($key)){$index[$key]=[Collections.Generic.List[object]]::new()}
  $index[$key].Add($b)
 }
 $rows=foreach($group in $cases|Group-Object Variant){
  $v=[int]$group.Name
  $family=[int][math]::Floor($v/10)
  foreach($entry in Read-Group "c$family"){
   $subset=@($group.Group|Where-Object File -eq $entry.Key)
   if(!$subset.Count){continue}
   foreach($an in (Read-Timeline $entry).Animations|Where-Object ID -in $subset.Animation){
    foreach($ev in $an.Events|Where-Object Type -eq 1){
     $start=[math]::Round(60*$ev.StartTime,3)
     $raw=$ev.GetParameterBytes($false)
     if($raw.Length -lt 16){throw 'Event layout'}
     $j=[BitConverter]::ToInt32($raw,8)
     $other=foreach($alt in ($family*10)..($family*10+9)){
      if($alt -eq $v){continue}
      if($index.ContainsKey("$alt/$j")){$alt}
     }
     $direct=$index["$v/$j"]
     $exact=if($null -eq $direct){0}else{$direct.Count}
     [pscustomobject]@{Variant=$v;NPCs=$actors[$v];File=$entry.Key;Animation=$an.ID;Start=$start;Judge=$j;AttackType=[BitConverter]::ToInt32($raw,0);Direction=$raw[12];Source=$raw[13];State=[BitConverter]::ToInt16($raw,14);Exact=$exact;FamilyAlternatives=($other -join '|');GlobalRows=[int]$uses[$j]}
    }
   }
  }
 }
 if($rows.Count -ne $cases.Count){throw "Count $($rows.Count) / $($cases.Count)"}
 $rows|Export-Csv "$dir/VariantLinks.csv"
 $rows|Group-Object Variant,Exact,Source,AttackType,FamilyAlternatives|Select-Object Name,Count
 $lookups=foreach($case in $rows|Where-Object Exact -eq 0|Sort-Object Variant,Judge -Unique){
  $v=[int]$case.Variant;$j=[int]$case.Judge
  $candidate=if($j -ge 0){$v*1000+$j}else{-1}
  $atk=if($candidate -gt 0){$tab['AtkParam_Npc'][$candidate]}else{$null}
  $other=if($case.FamilyAlternatives){$index["$($case.FamilyAlternatives)/$j"]|Where-Object {$_['refType'].Value -eq 0}|ForEach-Object {$_['refId'].Value}}
  $refs=if($atk){@($tab['BehaviorParam'].Rows|Where-Object {$_['refId'].Value -eq $candidate -and $_['refType'].Value -eq 0}).Count}else{0}
  [pscustomobject]@{Variant=$v;Judge=$j;HypotheticalID=$candidate;RowExists=($null -ne $atk);References=$refs;FamilyAttack=($other -join '|')}
 }
 $lookups|Export-Csv "$dir/VariantCandidates.csv"
 $fields='knockbackDist_DirectHit knockbackDist_Guard knockbackDist_JustGuard deflectedAction justDeflectedAction deflectAction justDeflectAction guardAttribute disableGuard_vsGuardAttribute0 disableJustGuard_vsGuardAttribute0 disableGuard_vsGuardAttribute1 disableJustGuard_vsGuardAttribute1 guardAtkRate guardBreakRate repelLostStamDamage repelVictoryStamDamage_Attacker repelLostStamDamage_Attacker staminaDamageAttackHitParry'
 $attacks=foreach($id in ($cases|Where-Object Status -eq 'ok'|ForEach-Object {[int]$_.Ref}|Sort-Object -Unique)){
  $a=$tab['AtkParam_Npc'][$id]
  $r=[ordered]@{ID=$id}
  foreach($name in $fields.Split(' ')){
   if(!$a[$name]){throw $name}
   $r[$name]=Format-Number $a[$name].Value
  }
  [pscustomobject]$r
 }
 $attacks|Export-Csv "$dir/GuardChannels.csv"
 $guardCounts=foreach($name in 'AtkParam_Pc','AtkParam_Npc'){
  $table=$tab[$name]
  if(!$table){throw "Missing $name"}
  foreach($g in $table.Rows|Group-Object {$_['guardAttribute'].Value}){
   [pscustomobject]@{Table=$name;Attribute=$g.Name;Count=$g.Count}
  }
 }
 $guardCounts|Export-Csv "$dir/GuardAttributeCounts.csv"
 $guardCounts|ConvertTo-Csv
 $rare=@($tab['AtkParam_Pc'].Rows|Where-Object {$_['guardAttribute'].Value -eq 1}|ForEach-Object ID)
 $rareLinks=foreach($b in $tab['BehaviorParam_PC'].Rows|Where-Object {$_['refType'].Value -eq 0 -and $_['refId'].Value -in $rare}){
  [pscustomobject]@{Attack=$b['refId'].Value;Behavior=$b.ID;Variant=$b['variationId'].Value;Judge=$b['behaviorJudgeId'].Value}
 }
 $equipment=foreach($row in $tab['EquipParamWeapon'].Rows|Where-Object {$_['behaviorVariationId'].Value -in $rareLinks.Variant}){
  [pscustomobject]@{Weapon=$row.ID;Variant=$row['behaviorVariationId'].Value;Motion=$row['wepmotionCategory'].Value}
 }
 if($equipment){$equipment|Export-Csv "$dir/AttributeGear.csv";$equipment|Select-Object -First 8|ConvertTo-Csv}
 $groups=Read-Group c0000
 $flagArgs=[Collections.Generic.List[object]]::new()
 $signals=foreach($group in $groups){
  foreach($a in (Read-Timeline $group).Animations){
   $ev=@(Read-Events $a)
   $guard=@($ev|Where-Object {$_.Type -eq 0 -and $_.Key -eq 3})
   $judge=@($ev|Where-Object {$_.Type -eq 1 -and $_.Key -eq 100})
   if($guard.Count -or $judge.Count){
    foreach($flag in $a.Events|Where-Object Type -eq 0){
     $bytes=$flag.GetParameterBytes($false)
     if([BitConverter]::ToInt32($bytes,0) -ne 3){continue}
     $flagArgs.Add([pscustomobject]@{File=$group.Key;Animation=$a.ID;ArgA=Format-Number ([BitConverter]::ToSingle($bytes,4));ArgB=[BitConverter]::ToInt32($bytes,8);ArgC=$bytes[12];ArgD=$bytes[13];State=[BitConverter]::ToInt16($bytes,14)})
    }
    [pscustomobject]@{File=$group.Key;Animation=$a.ID;Guard=$guard.Count;Judge100=$judge.Count;Precise=@($ev|Where-Object {$_.Type -eq 67 -and $_.Key -eq 105010}).Count}
   }
  }
 }
 $motionIds=@($flagArgs.File|Sort-Object -Unique|ForEach-Object {[int]$_.Substring(1)})
 $byVariation=@{}
 foreach($be in $tab['BehaviorParam_PC'].Rows){
  if($be['refType'].Value -ne 0){continue}
  $id=$be['variationId'].Value
  $arg=$be['behaviorJudgeId'].Value
  if(!$byVariation.ContainsKey("$id/$arg")){$byVariation["$id/$arg"]=[Collections.Generic.List[object]]::new()}
  $byVariation["$id/$arg"].Add($be)
 }
 $paths=foreach($gear in $tab['EquipParamWeapon'].Rows|Where-Object {$_['wepmotionCategory'].Value -in $motionIds}){
  $motion=[int]$gear['wepmotionCategory'].Value
  $variation=$gear['behaviorVariationId'].Value
  foreach($arg in $flagArgs|Select-Object -ExpandProperty ArgB -Unique){
   $linked=$byVariation["$variation/$arg"]
   if(!$linked){[pscustomobject]@{Motion=$motion;Equipment=$gear.ID;Variation=$variation;ArgB=$arg;Behavior=-1;Attack=-1;Attribute=-1};continue}
   foreach($be in $linked){
    $attackId=[int]$be['refId'].Value
    $a=$tab['AtkParam_Pc'][$attackId]
    if($a){[pscustomobject]@{Motion=$motion;Equipment=$gear.ID;Variation=$variation;ArgB=$arg;Behavior=$be.ID;Attack=$attackId;Attribute=$a['guardAttribute'].Value}}
   }
  }
 }
 $compare=foreach($id in @($paths.Attack|Sort-Object -Unique|Where-Object {$_ -gt 0})){
  $a=$tab['AtkParam_Pc'][[int]$id]
  $r=[ordered]@{Attack=$id}
  foreach($field in 'guardAttribute','atkPhys','atkPhysCorrection','atkStam','hit0_Radius','guardAtkRate','knockbackDist_Guard'){
   $r[$field]=Format-Number $a[$field].Value
  }
  [pscustomobject]$r
 }
 $compare|Export-Csv "$dir/PlayerGuardCandidates.csv"
 $stats=foreach($a in $tab['AtkParam_Npc'].Rows){
  $g=$a['knockbackDist_Guard'].Value
  $j=$a['knockbackDist_JustGuard'].Value
  $rel=if($g -lt $j){'greater'}elseif($g -gt $j){'less'}else{'equal'}
  foreach($attr in 0,1){
   $mask=2*[int]$a["disableGuard_vsGuardAttribute$attr"].Value+[int]$a["disableJustGuard_vsGuardAttribute$attr"].Value
   [pscustomobject]@{Attribute=$attr;Mask=$mask;Relation=$rel;Reaction=[int]($a['deflectedAction'].Value -ne $a['justDeflectedAction'].Value)}
  }
 }
 $stats|Group-Object Attribute,Mask,Relation,Reaction|ForEach-Object {
  $r=$_.Group[0]
  [pscustomobject]@{Attribute=$r.Attribute;Mask=$r.Mask;Relation=$r.Relation;Reaction=$r.Reaction;Count=$_.Count}
 }|Export-Csv "$dir/GuardPopulation.csv"
 $paths|Export-Csv "$dir/GuardMapping.csv"
 $paths|Group-Object Motion,Variation,ArgB,Attack,Attribute|ForEach-Object {"PATH $($_.Name) $($_.Count)"}
 $flagArgs|Export-Csv "$dir/GuardArguments.csv"
 $flagArgs|Group-Object File,ArgA,ArgB,ArgC,ArgD,State|ForEach-Object {"$($_.Name) $($_.Count)"}
 $signals|Export-Csv "$dir/AttributeSignals.csv"
 $signals|Group-Object File,Guard,Judge100,Precise|ForEach-Object {"$($_.Name) $($_.Count)"}
 "Candidate $rare"
 if($rareLinks){$rareLinks|Export-Csv "$dir/AttributeOne.csv";$rareLinks|Select-Object -First 6|ConvertTo-Csv}
}finally{[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',"$app\")}

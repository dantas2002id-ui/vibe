. "$PSScriptRoot/ReadEditor.ps1" SDT
. "$PSScriptRoot/EditorMetrics.ps1"
# The editor locates the original Oodle library here. Keep the working directory in Tools.
[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',($d.DataPath+'\'))
try {
$tab=$bank.Params
$v=$p.VFS.VanillaFS
$player=@(Read-Group c0000)
$blade=Read-Timeline ($player|Where-Object Key -eq 'a50')
'# 30 · Sekiro | medições da instalação'
"ParamBank do Smithbox · $($tab.Count) tabelas · ParamVersion $($bank.ParamVersion) · $($player.Count) TAE em c0000.anibnd.dcx. Escala temporal normalizada a 60 Hz. — representa evento ausente no recorte."
''
'## Guarda · c0000 / a50'
'Chave 3 no evento 0 = guarda segundo a definição do editor. Evento 67 = efeito. Coluna 105010 = intervalo do efeito associado ao julgamento de defesa precisa. Fator = defStaminaAttackRate, não duração.'
''
'|Animação|Guarda|105010|Duração 105010 (ms)|Efeito associado|Fator|Sinal 11|'
'|---|---|---|---:|---|---:|---|'
foreach($an in $blade.Animations|Where-Object ID -in 203000,203001,203002,203005,203006,203007,203100,203300,203400,203500,203520){
 $ev=@(Read-Events $an)
 $judge=$ev|Where-Object {$_.Type -eq 67 -and $_.Key -eq 105010}
 $fx=$ev|Where-Object {$_.Type -eq 67 -and $_.Key -in 105020..105023}
 $factor=if($fx){Values-For $tab['SpEffectParam'][[int]$fx.Key] 'defStaminaAttackRate'}else{'—'}
 $window=if($judge){Event-Span $ev 67 105010}else{'—'}
 $ms=if($judge){Format-Number (($judge.Stop-$judge.Start)*1000/60)}else{'—'}
 $key=if($fx){$fx.Key}else{'—'}
 "|$($an.ID)|$(Event-Span $ev 0 3)|$window|$ms|$key|$factor|$(Event-Span $ev 0 11)|"
}
''
'|SpEffectParam|effectEndurance|stateInfo|spCategory|defStaminaAttackRate|'
'|---|---:|---:|---:|---:|'
foreach($id in 105010,105020,105021,105022,105023,105025,105026){
 "|$id|$(Values-For $tab['SpEffectParam'][$id] 'effectEndurance stateInfo spCategory defStaminaAttackRate')|"
}
''
'## Ligações por instância em mapa'
$maps=@($v.GetFileNamesMatching('map\mapstudio','msb.dcx$'))
$keep=1110850,1000900,1110800,1110890,1110801,1110891,1120800,1120830,1120860,1120890,1700800,1700850,1700852,1110920
$actors=foreach($fn in $maps){
 $m=[SoulsFormats.MSBS]::Read($v.GetFile($fn).GetData())
 foreach($en in $m.Parts.Enemies){
  if($en.EntityID -in $keep){
   [pscustomobject]@{Map=[IO.Path]::GetFileName($fn).Substring(0,6);Model=$en.ModelName;Npc=$en.NPCParamID;Think=$en.ThinkParamID;Entity=$en.EntityID}
  }
 }
}
if(@($actors).Count -ne $keep.Count){throw 'Recheck map associations for this build'}
"$($maps.Count) arquivos MSB consultados. Seleção por EntityID, sem deduzir a ligação pelo nome. Os campos numéricos são bases de configuração anteriores à aplicação de modificadores."
''
'|Mapa|EntityID|Modelo|NpcParam|NpcThinkParam|logicId|battleGoalID|BattleStartDist|eye_dist_normal|'
'|---|---:|---|---:|---:|---:|---:|---:|---:|'
foreach($a in $actors|Sort-Object Entity){
 "|$($a.Map)|$($a.Entity)|$($a.Model)|$($a.Npc)|$($a.Think)|$(Values-For $tab['NpcThinkParam'][$a.Think] 'logicId battleGoalID BattleStartDist eye_dist_normal')|"
}
''
'|NpcParam|behaviorVariationId|hp|stamina|staminaRecoverBaseVel|guardAngle|staminaControlParamId|Efeitos condicionais de recuperação|'
'|---|---:|---:|---:|---:|---:|---:|---|'
$rates=@($tab['SpEffectParam'].Rows|Where-Object {$_['conditionHp'].Value -gt 0 -and $_['staminaRecoverSpeedRate'].Value -ne 1})
$used=@(5221,5222,5223)
foreach($id in $actors.Npc|Sort-Object -Unique){
 $n=$tab['NpcParam'][$id]
 $effects=@($n.Cells|Where-Object {$_.Def.InternalName -match '^spEffectID\d+$' -and $_.Value -in $rates.ID}|ForEach-Object Value)
 $used+=$effects
 "|$id|$(Values-For $n 'behaviorVariationId hp stamina staminaRecoverBaseVel guardAngle staminaControlParamId')|$($effects -join ', ')|"
}
''
'|SpEffectParam|conditionHp|staminaRecoverSpeedRate|effectEndurance|replaceSpEffectId|'
'|---|---:|---:|---:|---:|'
foreach($id in ($used+@(109450,109451))|Sort-Object -Unique){
 "|$id|$(Values-For $tab['SpEffectParam'][$id] 'conditionHp staminaRecoverSpeedRate effectEndurance replaceSpEffectId')|"
}
''
'## Cadência de ataques em animações selecionadas'
'Contagem de animações no ANIBND principal com pelo menos um evento tipo 1. Não inclui todos os ataques possíveis. Cada intervalo é início–fim. Δ é a distância entre inícios em quadros equivalentes a 60 Hz.'
''
'|Modelo|Com evento 1|ID local|Janelas do evento 1|Δ|Julgamentos|'
'|---|---:|---:|---|---|---|'
$lookups=@{}; $coverage=@(); $allBehaviors=$tab["BehaviorParam"].Rows
foreach($alias in 'c5060','c5100','c5400','c7100','c7110'){
 $selected=switch($alias){
  c5060 {3018,3044}
  c5100 {3021,100003063}
  c5400 {3080,100003021}
  c7100 {3028,3007,8603}
  c7110 {3028,8603}
 }
 $withHit=@(foreach($entry in Read-Group $alias){
  $timeline=Read-Timeline $entry
  $timeline.Animations|Where-Object {$_.Events.Type -contains 1}
 })
 $variation=($actors|Where-Object Model -eq $alias|ForEach-Object {$tab['NpcParam'][$_.Npc]['behaviorVariationId'].Value}|Sort-Object -Unique)
 $judges=foreach($anim in $withHit){foreach($e in $anim.Events|Where-Object Type -eq 1){[BitConverter]::ToInt32($e.GetParameterBytes($false),8)}}
 $unique=@($judges|Sort-Object -Unique)
 $valid=@($allBehaviors|Where-Object {$_['variationId'].Value -in $variation -and $_['behaviorJudgeId'].Value -in $unique -and $_['refType'].Value -eq 0})
 $rows=@(foreach($key in ($valid|ForEach-Object {$_['refId'].Value}|Sort-Object -Unique)){ $target=$tab['AtkParam_Npc'][[int]$key];if($target){$target} })
 $less=@($rows|Where-Object {$_['knockbackDist_JustGuard'].Value -lt $_['knockbackDist_Guard'].Value}).Count
 $same=@($rows|Where-Object {$_['knockbackDist_JustGuard'].Value -eq $_['knockbackDist_Guard'].Value}).Count
 $diff=@($rows|Where-Object {$_['justDeflectedAction'].Value -ne $_['deflectedAction'].Value}).Count
 $restricted=@($rows|Where-Object {$_['disableJustGuard_vsGuardAttribute0'].Value -ne 0}).Count
 $coverage+="|$alias|$($variation -join ', ')|$($unique.Count)|$($rows.Count)|$less|$same|$($rows.Count-$less-$same)|$diff|$restricted|"
 foreach($an in $withHit|Where-Object ID -in $selected|Sort-Object ID){
  $hits=@(Read-Events $an|Where-Object Type -eq 1|Sort-Object Start)
  $spans=($hits|ForEach-Object {"$($_.Start)–$($_.Stop)"}) -join ', '
  $gaps=for($i=1;$i -lt $hits.Count;$i++){$hits[$i].Start-$hits[$i-1].Start}
  "|$alias|$($withHit.Count)|$($an.ID)|$spans|$($gaps -join ', ')|$($hits.Key -join ', ')|"
  if($an.ID -eq 3028 -and $alias -in 'c7100','c7110'){$lookups[$alias]=$hits.Key|Sort-Object -Unique}
 }
}
''
'## Defesa por família de ação'
'Conjunto de julgamentos distintos do evento 1 no arquivo principal. Cruza as variações das instâncias acima com BehaviorParam de refType 0, depois deduplica os refId existentes em AtkParam_Npc. Colunas menor, igual e maior comparam o recuo em JustGuard com o de guarda. Reação diferente compara justDeflectedAction e deflectedAction. Restrição indica disableJustGuard_vsGuardAttribute0 não nulo. Contagens sem ponderação por frequência ou fase. A presença na tabela não garante uso em combate.'
''
'|Modelo|Variações|Julgamentos|Ataques distintos|Menor|Igual|Maior|Reação diferente|Restrição 0|'
'|---|---|---:|---:|---:|---:|---:|---:|---:|'
$coverage
''
'## Genichiro · animação 3028'
'Combinar variationId e behaviorJudgeId em BehaviorParam. Exigir uma referência de ataque inequívoca. Dados de AtkParam_Npc sem buffs. Recuos em ordem direto, bloqueio e guarda precisa. Retorno = repelLostStamDamage_Attacker. Ação = justDeflectAction.'
''
'|Modelo|Judge|BehaviorParam|AtkParam_Npc|atkPhys|Direto|Guarda|Precisa|Retorno|Ação|'
'|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|'
foreach($alias in 'c7100','c7110'){
 $actor=$actors|Where-Object {$_.Model -eq $alias -and $_.Entity -in 1110800,1110801}
 $var=$tab['NpcParam'][$actor.Npc]['behaviorVariationId'].Value
 $behaviors=@($tab['BehaviorParam'].Rows|Where-Object {$_['variationId'].Value -eq $var})
 foreach($key in $lookups[$alias]){
  $behavior=$behaviors|Where-Object {$_['behaviorJudgeId'].Value -eq $key}
  if(@($behavior).Count -ne 1 -or $behavior['refType'].Value -ne 0){throw 'Ambiguous attack'}
  $at=$tab['AtkParam_Npc'][[int]$behavior['refId'].Value]
  "|$alias|$key|$($behavior.ID)|$($at.ID)|$(Values-For $at 'atkPhys knockbackDist_DirectHit knockbackDist_Guard knockbackDist_JustGuard repelLostStamDamage_Attacker justDeflectAction')|"
 }
}
''
'[Interpretação](31_EditorFindings.md) · [Índice](00_ResearchIndex.md)'
}finally{[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',"$app\")}

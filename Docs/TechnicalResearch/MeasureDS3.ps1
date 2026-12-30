. "$PSScriptRoot/ReadEditor.ps1" DS3
. "$PSScriptRoot/EditorMetrics.ps1"
$tab=$bank.Params
$player=@(Read-Group c0000)
$base=Read-Timeline ($player|Where-Object Key -eq 'a00')
'# 29 · Dark Souls III | medições da instalação'
"Smithbox ParamBank · $($tab.Count) tabelas · ParamVersion $($bank.ParamVersion) · $($player.Count) TAE em c0000.anibnd.dcx. Todos os tempos TAE abaixo estão normalizados a 60 Hz. Não são contagens de quadros renderizados."
''
'## Proteção e retomada da esquiva'
'Cada intervalo do sinal 8 mostra o stateInfo em parênteses. As colunas 26 e 11 indicam início de autorização para esquiva e movimento. 795 é o evento de poise. Contagem de variantes com assinatura idêntica entre os oito IDs consecutivos de cada família.'
''
'|a00 · primeiro ID|Iguais|Sinal 8|795|26|11|'
'|---|---:|---|---|---:|---:|'
foreach($first in 27100,27110,27120){
 $patterns=foreach($an in $base.Animations|Where-Object {$_.ID -ge $first -and $_.ID -lt $first+8}){
  $ev=@(Read-Events $an)
  $safe=($ev|Where-Object {$_.Type -eq 0 -and $_.Key -eq 8}|Sort-Object Start|ForEach-Object {"$($_.Start)–$($_.Stop) ($($_.Condition))"}) -join ', '
  $armor=($ev|Where-Object Type -eq 795|ForEach-Object {"$($_.Start)–$($_.Stop)"}) -join ', '
  "$safe|$armor|$(First-Frame $ev 26)|$(First-Frame $ev 11)"
 }
 foreach($group in $patterns|Group-Object){"|$first|$($group.Count)|$($group.Name)|"}
}
$ring=$tab['EquipParamAccessory'][20730]
$fx=$tab['SpEffectParam'][[int]$ring['refId'].Value]
$states=@($tab['SpEffectParam'].Rows|Where-Object {$_['stateInfo'].Value -eq 290})
''
"EquipParamAccessory 20730 → refId $($fx.ID) → stateInfo $($fx['stateInfo'].Value). Linhas SpEffectParam com estado 290: $($states.Count). Multiplicador neutralDamageCutRate $(Format-Number $fx['neutralDamageCutRate'].Value)."
''
'## Movimento de raiz | c0000_a00_hi.anibnd.dcx'
'Deslocamento horizontal entre primeiro e último ponto de referência, projeção XZ. Velocidade média líquida = deslocamento / duração. Pico = maior distância entre amostras XZ consecutivas dividida pelo intervalo uniforme. t90 = primeira amostra com distância à origem ≥ 90% do deslocamento final. Valores em unidades nativas, segundos e unidades/s. Não há correções do controlador nem blend.'
''
'|HKX a000|Amostras|Duração|ΔX|ΔZ|Distância|Média|Pico|t90|'
'|---|---:|---:|---:|---:|---:|---:|---:|---:|'
[void][Reflection.Assembly]::LoadFrom("$app/Libs/Havok.Files.dll")
$profile=[Havok.Files.HavokFile].GetMethod('Read').GetParameters()[1].ParameterType::DS3
$hb=[SoulsFormats.BND4]::Read($p.VFS.VanillaFS.GetFile('chr\c0000_a00_hi.anibnd.dcx').GetData())
$checkpoints=@()
foreach($id in 20000,20001,20002,20003,20010,20020,20030,20100,20101,20102,20103,20110,20120,20130,20200,27000,27102,27104,27106,27112,27114,27116,27122,27124,27126){
 $clip=$hb.Files|Where-Object Name -like "*a000_0$id.hkx"|Select-Object -First 1
 if(!$clip){throw "missing $id"}
 $doc=[Havok.Files.HavokFile]::Read($clip.Bytes.ToArray(),$profile,$null)
 $ref=$doc.Objects|Where-Object {$_.GetType().Name -eq 'hkaDefaultAnimatedReferenceFrame'}
 if(!$ref -or $ref.SampleCount -lt 2){continue}
 $s=$ref.m_referenceFrameSamples
 $dt=$ref.Duration/($s.Count-1)
 $x=$s[-1].X-$s[0].X
 $z=$s[-1].Z-$s[0].Z
 $len=[Math]::Sqrt($x*$x+$z*$z)
 if($id -in 27104,27112,27114,27116,27124){
  $points=foreach($frame in 24,26,30,32,42,44,56,60){
   $idx=[int][math]::Round($frame/(60*$dt))
   $diff=$s[$idx]-$s[0]
   Format-Number ([math]::Sqrt($diff.X*$diff.X+$diff.Z*$diff.Z))
  }
  $checkpoints+="|$id|"+($points -join '|')+'|'
 }
 $peak=0.0
 $t90=$null
 for($i=1;$i -lt $s.Count;$i++){
  $delta=$s[$i]-$s[$i-1]
  $peak=[Math]::Max($peak,[Math]::Sqrt($delta.X*$delta.X+$delta.Z*$delta.Z)/$dt)
  $shift=$s[$i]-$s[0]
  if($null -eq $t90 -and [Math]::Sqrt($shift.X*$shift.X+$shift.Z*$shift.Z) -ge .9*$len){$t90=$i*$dt}
 }
 "|$id|$($s.Count)|"+((@($ref.Duration,$x,$z,$len,($len/$ref.Duration),$peak,$t90)|ForEach-Object {Format-Number $_}) -join '|')+'|'
}
''
'## Deslocamento horizontal acumulado na raiz até o quadro indicado'
'Distância à origem no clipe intacto, inclusive se o jogo já permitir a troca de ação.'
''
'|ID|24|26|30|32|42|44|56|60|'
'|---|---:|---:|---:|---:|---:|---:|---:|---:|'
$checkpoints
''
'## Leves de espada longa · ligação temporal e custo'
$weapon=$tab['EquipParamWeapon'][2010000]
$variation=$weapon['behaviorVariationId'].Value
"EquipParamWeapon 2010000 · wepmotionCategory $($weapon['wepmotionCategory'].Value) · spAtkCategory $($weapon['spAtkCategory'].Value) · behaviorVariationId $variation."
$blade=Read-Timeline ($player|Where-Object Key -eq 'a23')
''
'|ID|Evento 1|Novo R1|Roll|Movimento|BehaviorParam_PC|AtkParam_Pc|Stamina|HitStopTime s|KnockbackDist|'
'|---|---|---:|---:|---:|---:|---:|---:|---:|---:|'
foreach($an in $blade.Animations|Where-Object ID -in 30000,30010,30020,34000,34010,34020){
 $ev=@(Read-Events $an)
 foreach($hit in $ev|Where-Object Type -eq 1){
  $be=$tab['BehaviorParam_PC'].Rows|Where-Object {$_['variationId'].Value -eq $variation -and $_['behaviorJudgeId'].Value -eq $hit.Key}
  if(@($be).Count -ne 1 -or $be['refType'].Value -ne 0){throw 'ambiguous attack'}
  $at=$tab['AtkParam_Pc'][[int]$be['refId'].Value]
  "|$($an.ID)|$($hit.Start)–$($hit.Stop)|$(First-Frame $ev 4)|$(First-Frame $ev 26)|$(First-Frame $ev 11)|$($be.ID)|$($at.ID)|$($be['stamina'].Value)|$(Values-For $at 'HitStopTime KnockbackDist')|"
 }
}
''
'AtkParam_Pc 2300000 · para cada forma, raio, ponto A, ponto B e tipo.'
foreach($i in 0,1){"- Forma $i → "+(Values-For $tab['AtkParam_Pc'][2300000] "Hit$($i)_Radius Hit$($i)_DmyPoly1 Hit$($i)_DmyPoly2 Hit$($i)_hitType")}
''
'## Verificação das onze armas de 27 · primeira ação leve (30000)'
'Análise direta de EquipParamWeapon, buscando primeiro a categoria especial quando existir evento próprio. Preparação, duração da união de janelas, próxima autorização para R1, esquiva, passo e bloqueio esquerdo em quadros a 60 Hz. O sinal 22 é uma autorização de saída. Não implica defesa efetiva imediata.'
''
'|Arma|ID|TAE|Preparo|Ativo|R1|Esquiva|Passo|Guarda|'
'|---|---:|---|---:|---:|---:|---:|---:|---:|'
$names=[ordered]@{'Dagger'=1000000;'Long Sword'=2010000;'Claymore'=6020000;'Zweihander'=6040000;'Rapier'=3020000;'Scimitar'=4030000;'Uchigatana'=5000000;'Battle Axe'=7010000;'Mace'=8010000;'Great Club'=8080000;'Winged Spear'=9010000}
foreach($name in $names.Keys){
 $weapon=$tab['EquipParamWeapon'][$names[$name]]
 $hit=$null
 foreach($cat in @($weapon['spAtkCategory'].Value,$weapon['wepmotionCategory'].Value)){
  if(!$cat){continue}
  $file=$player|Where-Object Key -eq "a$cat"
  if(!$file){continue}
  $an=(Read-Timeline $file).Animations|Where-Object ID -eq 30000
  if(!$an){continue}
  $ev=@(Read-Events $an)
  $hit=@($ev|Where-Object Type -eq 1|Sort-Object Start)
  if($hit.Count){break}
 }
 if(!$hit.Count){throw "missing event $name"}
 $last=0.0
 $sum=0.0
 foreach($z in $hit){
  $sum+=[math]::Max(0.0,$z.Stop-[math]::Max($last,$z.Start))
  $last=[math]::Max($last,$z.Stop)
 }
 "|$name|$($names[$name])|a$cat|$($hit[0].Start)|$sum|$(First-Frame $ev 4)|$(First-Frame $ev 26)|$(First-Frame $ev 11)|$(First-Frame $ev 22)|"
}
''
'[Interpretação](31_EditorFindings.md) · [Índice](00_ResearchIndex.md)'

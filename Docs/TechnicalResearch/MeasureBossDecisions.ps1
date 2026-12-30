# Run in a dedicated pwsh process. Never run Lua or persist its source.
. "$PSScriptRoot/ReadEditor.ps1" SDT
. "$PSScriptRoot/EditorMetrics.ps1"
[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',($d.DataPath+'\'))
$oldCulture=[Threading.Thread]::CurrentThread.CurrentCulture
try{
[Threading.Thread]::CurrentThread.CurrentCulture=[cultureinfo]::InvariantCulture
$v=$p.VFS.VanillaFS
function Load-Pack($map){[SoulsFormats.BND4]::Read($v.GetFile("script\$map.luabnd.dcx").GetData())}
[void][reflection.assembly]::LoadFrom("$app/Libs/LuaDecompilerCore.dll")
function Read-Ai($pack,$id){
$file=$pack.Files|Where-Object Name -like "*\$id.lua"|Select-Object -First 1
$reader=[LuaDecompilerCore.Utilities.BinaryReaderEx]::new($false,$file.Bytes.ToArray())
$chunk=[LuaDecompilerCore.LuaFile]::new($reader)
$engine=[LuaDecompilerCore.LanguageDecompilers.Lua50Decompiler]::new()
$fn=[LuaDecompilerCore.IR.Function]::new(0)
$engine.InitializeFunction($chunk.MainFunction,$fn)
$dec=[LuaDecompilerCore.LuaDecompiler]::new([LuaDecompilerCore.DecompilationOptions]::new())
$result=$dec.DecompileLuaFunction($engine,$fn,$chunk.MainFunction)
if($result.ErrorMessage){throw $result.ErrorMessage}
if($result.FunctionsWithWarnings.Count){Write-Host "Warnings $id $($result.FunctionsWithWarnings.Count)"}
$result.DecompiledSource
}

function Unique-Captures($text,$pattern){
 @([regex]::Matches($text,$pattern)|ForEach-Object {$_.Groups[1].Value}|Sort-Object -Unique)
}
function Block($text,$name){
 [regex]::Match($text,"(?ms)^Goal\.$name = function .*?(?=^Goal\.|\z)").Value
}
$comm=Load-Pack 'aicommon'
$cool=Read-Ai $comm 'common_func_FDP'
$shared=Read-Ai $comm 'common_battle_func'
if($cool -notmatch 'function SetCoolTime\(' -or $shared -notmatch 'function Common_Kengeki_Activate\('){throw 'Review common helpers'}
'# 33 · Sekiro | controles e reações nos objetivos de batalha'
'Contagens de referências nos scripts locais de cada objetivo, não frequências observadas. Análise estática pelo LuaDecompilerCore do Smithbox. Cada goal foi selecionado via MSB → NpcThinkParam.battleGoalID. A e K contam definições numeradas Act e Kengeki. T conta índices literais distintos consultados com IsFinishTimer. C conta chamadas SetCoolTime. R conta pontos de pedido de novo planejamento.'
''
'|Mapa|Entidade|Objetivo|A|K|T|C|R|Interrupções testadas por IsInterupt|'
'|---|---:|---:|---:|---:|---:|---:|---:|---|'
$goals=@{}
$pairs=@{}
foreach($map in 'm10_00_00_00','m11_01_00_00','m11_02_00_00','m17_00_00_00'){
 $msb=[SoulsFormats.MSBS]::Read($v.GetFile("map\mapstudio\$map.msb.dcx").GetData())
 $pack=Load-Pack $map
 foreach($en in $msb.Parts.Enemies|Where-Object EntityID -in 1000900,1110800,1110801,1110850,1110890,1110891,1120860,1120890,1700800,1700850|Sort-Object EntityID){
  $goal=[int]$bank.Params['NpcThinkParam'][$en.ThinkParamID]['battleGoalID'].Value
  $txt=Read-Ai $pack "$($goal)_battle"
  if(!$txt){throw "Empty $goal"}
  $goals[$goal]=$txt
  $a=[regex]::Matches($txt,'(?m)^Goal\.Act\d+ = function').Count
  $k=[regex]::Matches($txt,'(?m)^Goal\.Kengeki\d+ = function').Count
  $t=@(Unique-Captures $txt ':IsFinishTimer\((\d+)\)').Count
  $r=[regex]::Matches($txt,':Replanning\(').Count
  $c=[regex]::Matches($txt,'SetCoolTime\(').Count
  $events=(Unique-Captures $txt ':IsInterupt\(INTERUPT_(\w+)\)') -join ', '
  "|$($map.Substring(0,6))|$($en.EntityID)|$goal|$a|$k|$t|$c|$r|$events|"
  $pairs[$goal]=$en.ModelName
 }
}
''
'## Verificação do ramo de troca de golpes'
'Extração limitada a parâmetros numéricos e presença de vínculos. O número 40 pertence à tabela Kengeki, separada da seleção Act. T6 = valor atribuído ao temporizador 6 após a ação. Uma lacuna indica que o padrão consultado não foi localizado.'
''
'|Objetivo|Teste de vida própria|Peso nominal 40|Ataque candidato|T6|Inícios TAE a 60 Hz|'
'|---|---:|---:|---:|---:|---|'
foreach($goal in 710000,711000,710300,711300){
 $k=Block $goals[$goal] Kengeki_Activate
 $act=Block $goals[$goal] Kengeki40
 $hp=[regex]::Match($k,'local (\w+) = \w+:GetHpRate\(TARGET_SELF\)').Groups[1].Value
 $threshold=[regex]::Match($k,"IsFinishTimer\(6\) == true and $hp <= ([.\d]+) then\s+\w+\[40\] = (\d+)")
 $attacks=Unique-Captures $act 'GOAL_COMMON_Combo(?:Final|AttackTunableSpin), \d+, (\d+)'
 $timer=[regex]::Match($act,'SetTimer\(6, (\d+)\)').Groups[1].Value
 foreach($attack in $attacks){
 $starts=foreach($group in Read-Group $pairs[$goal]){
  $ta=Read-Timeline $group
  foreach($an in $ta.Animations|Where-Object {$attack -and $_.ID -eq [int]$attack}){
   (Read-Events $an|Where-Object Type -eq 1|Sort-Object Start).Start
  }
 }
 "|$goal|$($threshold.Groups[1].Value)|$($threshold.Groups[2].Value)|$attack|$timer|$($starts -join ', ')|"
 }
}
''
'## Controles de comparação'
'Presença de leitura explícita de SP no corpo do objetivo. Não detecta leituras indiretas em auxiliares. Somente chamadas com alvo literal.'
''
'|Objetivo|SP próprio|SP do alvo|Contagem de consultas SpaceCheck|'
'|---|---:|---:|---:|'
foreach($g in $goals.Keys|Sort-Object){
 $txt=$goals[$g]
 $self=[regex]::Matches($txt,':GetSp(?:Rate)?\(TARGET_SELF\)').Count
 $target=[regex]::Matches($txt,':GetSp(?:Rate)?\(TARGET_ENE_0\)').Count
 $space=[regex]::Matches($txt,'SpaceCheck\(').Count
 "|$g|$self|$target|$space|"
}
''
'[Interpretação](34_BossDecisions.md) · [Observação](35_PublicCombat.md) · [Índice](00_ResearchIndex.md)'
}finally{[Threading.Thread]::CurrentThread.CurrentCulture=$oldCulture;[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',"$app\")}

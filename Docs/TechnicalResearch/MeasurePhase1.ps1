# Consulta somente leitura. Executar nesta pasta. Saída textual no pipeline.
$ErrorActionPreference='Stop'
$root='../../Tools/Smithbox-3.0.0/app/Assets'
$steam='C:\Program Files (x86)\Steam\steamapps'
function Read-RowLabels($game,$table){
 (Get-Content -LiteralPath "$root/PARAM/$game/Param Row Names/English/$table.json" -Raw|ConvertFrom-Json).Entries
}
'# 26 · Smithbox 3.0.0 | consulta de parâmetros e limites'
'Gerado por MeasurePhase1.ps1. D = instalação. E = catálogos externos incluídos na ferramenta. M = cálculo independente sem execução dos jogos.'
''
'## D · controle de versão e acesso'
foreach($game in 'DARK SOULS III','Sekiro'){
 $id=if($game -eq 'Sekiro'){814380}else{374320}
 $v=[regex]::Match((Get-Content -Raw -LiteralPath "$steam\appmanifest_$id.acf"),'"buildid"\s+"(\d+)"').Groups[1].Value
 $files=Get-ChildItem -LiteralPath "$steam\common\$game" -Recurse -File -Attributes !ReparsePoint
 $loose=@($files|Where-Object Name -Match '\.(param|parambnd|tae|anibnd|hkx|dcx)$|^regulation\.bin$')
 "- $game · build $v · $($files.Count) arquivos · $(@($files|Where-Object Extension -eq '.bdt').Count) BDT · $($loose.Count) candidatos soltos."
}
'Os dados tabulares e tempos dos pacotes não foram lidos. Consulta aos catálogos e às definições distribuídos pelo Smithbox, sem carregar projeto no editor. Os IDs abaixo pertencem a tabelas distintas.'
''
'## E · DS3 | verificação cruzada do primeiro leve'
foreach($item in @(@('EquipParamWeapon',2010000),@('BehaviorParam_PC',102300000),@('AtkParam_Pc',2300000),@('SpEffectParam',112073000))){
 $row=Read-RowLabels DS3 $item[0]|Where-Object ID -eq $item[1]
 "- $($item[0]) · $($item[1]) · $($row.Entries -join ' ')"
}
'Os nomes do comportamento e do ataque concordam com a referência R2 do capítulo 25. O campo refId efetivo não está no catálogo de nomes. O ID do efeito do anel não informa a duração.'
''
'## E · Sekiro | SpEffectParam'
Read-RowLabels SDT SpEffectParam|Where-Object ID -In 105010,105020,105021,105022,105023,105025,105026,200250,300400|ForEach-Object {"- $($_.ID) · "+($_.Entries[0] -split ' -- ')[0]}
'Quatro estágios anotados. O catálogo não informa duração, chance, condição de incremento nem momento do reset. Uma diferença de SFX não prova que o dano mudou.'
''
'## E · Sekiro | contagem por família de personagem'
'Filtro de oito dígitos começando pelo número do alias de Characters.json. É um agrupamento exploratório, não uma relação de chave estrangeira.'
''
'|Alias|Personagem|NpcParam|NpcThinkParam|AtkParam_Npc|IDs de ataque distintos|'
'|---|---|---:|---:|---:|---:|'
$npc=Read-RowLabels SDT NpcParam
$think=Read-RowLabels SDT NpcThinkParam
$atk=Read-RowLabels SDT AtkParam_Npc
foreach($c in (Get-Content "$root/Aliases/SDT/Characters.json" -Raw|ConvertFrom-Json|Where-Object ID -In c5060,c5100,c5400,c7100,c7110)){
 $pattern='^'+$c.ID.Substring(1)+'\d{4}$'
 $hits=@($atk|Where-Object ID -Match $pattern)
 "|$($c.ID)|$($c.Name)|$(@($npc|Where-Object ID -Match $pattern).Count)|$(@($think|Where-Object ID -Match $pattern).Count)|$($hits.Count)|$(($hits.ID|Sort-Object -Unique|Measure-Object).Count)|"
}
''
'Não contar esses IDs como golpes visíveis. Um golpe pode usar vários registros e um mesmo conjunto pode ser compartilhado. Exemplos de divergência entre rótulos de IDs iguais nas duas tabelas:'
foreach($id in 50600000,71000000,71100000){
 $n=$npc|Where-Object ID -eq $id
 $t=$think|Where-Object ID -eq $id
 "- $id · NPC $($n.Entries[0]) · pensamento $($t.Entries[0])"
}
''
'## M · janela de fuga do Cinza em modelo discreto'
'Ensaio isolado a 120 passos por segundo. Relógios sincronizados, sem deslocamento, freeze ou colisão. Enumera cada possível instante de uma única entrada. Em cada passo testa a condição de saída antes de regenerar, conforme Duel.Simulate. Calcula imunidade no primeiro passo que alcança 705 ms. A fila dura 180 ms. Aritmética em ticks inteiros para os tempos, sem emular arredondamento float do Unity.'
''
'|Stamina|Espera restante (ms)|Primeiro toque (ms)|Último toque (ms)|Instantes eficazes|'
'|---:|---:|---:|---:|---:|'
foreach($case in @(@(25,860),@(24,0),@(24,600),@(24,700),@(15,250),@(8,0))){
 $s,$r=$case
 $impact=[math]::Ceiling(.705*120)
 $ok=@(foreach($tap in 0..($impact-1)){
  $energy=$s*120
  for($k=0;$k -lt $impact;$k++){
   if($k -ge 48 -and $k -ge $tap -and $k-$tap -lt .18*120 -and $energy -ge 25*120){
    $age=($impact-$k)/120
    if($age -ge .04 -and $age -lt .32){$tap}
    break
   }
   if(($k+1)*1000 -ge $r*120){$energy+=25}
  }
 })
 $range=if($ok.Count){"$([math]::Round($ok[0]*1000/120,1))|$([math]::Round($ok[-1]*1000/120,1))"}else{'—|—'}
 "|$s|$r|$range|$($ok.Count)|"
}
''
'Os instantes são de entrada e não de início da rolagem. O modelo permite um toque antes de 400 ms porque a fila pode sobreviver até a saída. Zero significa sem cobertura temporal neste modelo. Uma esquiva espacial ou uma execução que erre ainda pode evitar dano.'
''
'[Índice](00_ResearchIndex.md) · [Análise](28_Sekiro_Trials.md)'

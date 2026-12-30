# 26 · Smithbox 3.0.0 | consulta de parâmetros e limites
Gerado por MeasurePhase1.ps1. D = instalação. E = catálogos externos incluídos na ferramenta. M = cálculo independente sem execução dos jogos.

## D · controle de versão e acesso
- DARK SOULS III · build 10167187 · 89 arquivos · 8 BDT · 0 candidatos soltos.
- Sekiro · build 5794815 · 116 arquivos · 5 BDT · 0 candidatos soltos.
Os dados tabulares e tempos dos pacotes não foram lidos. Consulta aos catálogos e às definições distribuídos pelo Smithbox, sem carregar projeto no editor. Os IDs abaixo pertencem a tabelas distintas.

## E · DS3 | verificação cruzada do primeiro leve
- EquipParamWeapon · 2010000 · Long Sword
- BehaviorParam_PC · 102300000 · Straight Sword - 1H Light #1
- AtkParam_Pc · 2300000 · Straight Sword - 1H Light #1
- SpEffectParam · 112073000 · Ring - Carthus Bloodring
Os nomes do comportamento e do ataque concordam com a referência R2 do capítulo 25. O campo refId efetivo não está no catálogo de nomes. O ID do efeito do anel não informa a duração.

## E · Sekiro | SpEffectParam
- 105010 · Just guard judgment
- 105020 · Just guard performance change _1st
- 105021 · Just guard performance change_2nd time
- 105022 · Just guard performance change_3rd
- 105023 · Just guard performance change_4th and later
- 105025 · Just Guard Success SFX Change_Aim and Success
- 105026 · Just guard success SFX change_success with repeated hits
- 200250 · AI interrupt judgment_weak play count
- 300400 · Enemy Just Guard Success Production
Quatro estágios anotados. O catálogo não informa duração, chance, condição de incremento nem momento do reset. Uma diferença de SFX não prova que o dano mudou.

## E · Sekiro | contagem por família de personagem
Filtro de oito dígitos começando pelo número do alias de Characters.json. É um agrupamento exploratório, não uma relação de chave estrangeira.

|Alias|Personagem|NpcParam|NpcThinkParam|AtkParam_Npc|IDs de ataque distintos|
|---|---|---:|---:|---:|---:|
|c5060|Owl|8|5|105|105|
|c5100|Guardian Ape|10|6|79|79|
|c5400|Sword Saint Isshin|8|3|131|131|
|c7100|Genichiro Ashina|7|1|65|65|
|c7110|Genichiro, Way of Tomoe|4|1|69|69|

Não contar esses IDs como golpes visíveis. Um golpe pode usar vários registros e um mesmo conjunto pode ser compartilhado. Exemplos de divergência entre rótulos de IDs iguais nas duas tabelas:
- 50600000 · NPC Great Shinobi Owl - Ashina Castle · pensamento Owl (Father)
- 71000000 · NPC Genichiro Ashina · pensamento Genichiro Ashina - Ashina Reservoir
- 71100000 · NPC Genichiro, Way of Tomoe - Ashina Castle · pensamento Genichiro, Way of Tomoe - Ashina Reservoir

## M · janela de fuga do Cinza em modelo discreto
Ensaio isolado a 120 passos por segundo. Relógios sincronizados, sem deslocamento, freeze ou colisão. Enumera cada possível instante de uma única entrada. Em cada passo testa a condição de saída antes de regenerar, conforme Duel.Simulate. Calcula imunidade no primeiro passo que alcança 705 ms. A fila dura 180 ms. Aritmética em ticks inteiros para os tempos, sem emular arredondamento float do Unity.

|Stamina|Espera restante (ms)|Primeiro toque (ms)|Último toque (ms)|Instantes eficazes|
|---:|---:|---:|---:|---:|
|25|860|225|666.7|54|
|24|0|225|666.7|54|
|24|600|458.3|666.7|26|
|24|700|—|—|0|
|15|250|466.7|666.7|25|
|8|0|—|—|0|

Os instantes são de entrada e não de início da rolagem. O modelo permite um toque antes de 400 ms porque a fila pode sobreviver até a saída. Zero significa sem cobertura temporal neste modelo. Uma esquiva espacial ou uma execução que erre ainda pode evitar dano.

[Índice](00_ResearchIndex.md) · [Análise](28_Sekiro_Trials.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

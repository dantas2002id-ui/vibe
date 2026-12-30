# 30 · Sekiro | medições da instalação
ParamBank do Smithbox · 145 tabelas · ParamVersion 0 · 65 TAE em c0000.anibnd.dcx. Escala temporal normalizada a 60 Hz. — representa evento ausente no recorte.

## Guarda · c0000 / a50
Chave 3 no evento 0 = guarda segundo a definição do editor. Evento 67 = efeito. Coluna 105010 = intervalo do efeito associado ao julgamento de defesa precisa. Fator = defStaminaAttackRate, não duração.

|Animação|Guarda|105010|Duração 105010 (ms)|Efeito associado|Fator|Sinal 11|
|---|---|---|---:|---|---:|---|
|203000|0–36|0–12|200|105020|1|18–36|
|203001|0–56|0–24|400|105020|1|30–56|
|203002|0–36|0–12|200|105020|1|18–36|
|203005|0–36|0–6|100|105021|0.5|18–36|
|203006|0–36|0–4|66.667|105022|0.25|18–36|
|203007|0–36|—|—|—|—|18–36|
|203100|0–36|0–12|200|105020|1|18–36|
|203300|0–46|0–12|200|105020|1||
|203400|0–46|0–12|200|105020|1||
|203500|0–42|0–12|200|105020|1||
|203520|0–174|0–18|300|—|—||

|SpEffectParam|effectEndurance|stateInfo|spCategory|defStaminaAttackRate|
|---|---:|---:|---:|---:|
|105010|0 | 158 | 0 | 1|
|105020|0 | 204 | 196 | 1|
|105021|0 | 204 | 196 | 0.5|
|105022|0 | 204 | 196 | 0.25|
|105023|0 | 204 | 196 | 0.125|
|105025|1 | 902 | 197 | 1|
|105026|1 | 906 | 197 | 1|

## Ligações por instância em mapa
10 arquivos MSB consultados. Seleção por EntityID, sem deduzir a ligação pelo nome. Os campos numéricos são bases de configuração anteriores à aplicação de modificadores.

|Mapa|EntityID|Modelo|NpcParam|NpcThinkParam|logicId|battleGoalID|BattleStartDist|eye_dist_normal|
|---|---:|---|---:|---:|---:|---:|---:|---:|
|m10_00|1000900|c5060|50601010|50600000|506000 | 506000 | 25 | 120|
|m11_01|1110800|c7100|71001000|71000000|710000 | 710000 | 25 | 120|
|m11_01|1110801|c7110|71100000|71100000|711000 | 711000 | 25 | 120|
|m11_01|1110850|c5060|50600000|50601000|506000 | 506001 | 25 | 120|
|m11_01|1110890|c7100|71001000|71030000|710300 | 710300 | 25 | 120|
|m11_01|1110891|c7110|71100000|71130000|711300 | 711300 | 25 | 120|
|m11_01|1110920|c5430|54300000|54300000|540000 | 543000 | 25 | 120|
|m11_02|1120800|c7100|71000000|71000000|710000 | 710000 | 25 | 120|
|m11_02|1120830|c7110|71101000|71100000|711000 | 711000 | 25 | 120|
|m11_02|1120860|c5400|54000000|54000000|540000 | 540000 | 25 | 120|
|m11_02|1120890|c5400|54000000|54030000|540300 | 540300 | 25 | 120|
|m17_00|1700800|c5100|51000000|51000000|510000 | 510000 | 50 | 40|
|m17_00|1700850|c5100|51000100|51000100|510000 | 510010 | 50 | 40|
|m17_00|1700852|c5100|51000010|51000011|510000 | 510001 | 50 | 40|

|NpcParam|behaviorVariationId|hp|stamina|staminaRecoverBaseVel|guardAngle|staminaControlParamId|Efeitos condicionais de recuperação|
|---|---:|---:|---:|---:|---:|---:|---|
|50600000|50601 | 1916 | 660 | 60 | 60 | 5060000|300605, 300606, 300607|
|50601010|50600 | 2552 | 750 | 60 | 60 | 5060000|300605, 300606, 300607|
|51000000|51000 | 3520 | 1140 | 60 | 60 | 5100000|300600, 300601, 300602|
|51000010|51000 | 1600 | 480 | 30 | 60 | 5100000|300600, 300601, 300602|
|51000100|51000 | 2240 | 750 | 30 | 60 | 5100000|300600, 300601, 300602|
|54000000|54000 | 2240 | 660 | 60 | 60 | 5000000|300605, 300606, 300607|
|54300000|54000 | 1600 | 750 | 60 | 60 | 5000000|300605, 300606, 300607|
|71000000|71000 | 1598 | 660 | 60 | 60 | 5000000|300605, 300606, 300607|
|71001000|71000 | 1598 | 660 | 60 | 60 | 5000000|300605, 300606, 300607|
|71100000|71100 | 2556 | 900 | 40 | 60 | 5000000|300600, 300601, 300602|
|71101000|71100 | 2556 | 750 | 30 | 60 | 5000000|300600, 300601, 300602|

|SpEffectParam|conditionHp|staminaRecoverSpeedRate|effectEndurance|replaceSpEffectId|
|---|---:|---:|---:|---:|
|5221|75 | 0.75 | -1 | -1|
|5222|50 | 0.667 | -1 | -1|
|5223|25 | 0.5 | -1 | -1|
|109450|-1 | 0 | 0 | 109451|
|109451|-1 | 0 | 1 | -1|
|300600|80 | 0.6 | -1 | -1|
|300601|60 | 0.5 | -1 | -1|
|300602|40 | 0.333 | -1 | -1|
|300605|80 | 0.5 | -1 | -1|
|300606|60 | 0.334 | -1 | -1|
|300607|40 | 0.499 | -1 | -1|

## Cadência de ataques em animações selecionadas
Contagem de animações no ANIBND principal com pelo menos um evento tipo 1. Não inclui todos os ataques possíveis. Cada intervalo é início–fim. Δ é a distância entre inícios em quadros equivalentes a 60 Hz.

|Modelo|Com evento 1|ID local|Janelas do evento 1|Δ|Julgamentos|
|---|---:|---:|---|---|---|
|c5060|45|3018|68–70, 70–72, 72–74, 74–76, 76–78, 78–80, 80–82, 82–86|2, 2, 2, 2, 2, 2, 2|200, 200, 200, 200, 200, 200, 200, 200|
|c5060|45|3044|64–72, 80–90, 136–146, 180–190, 260–272|16, 56, 44, 80|350, 351, 352, 353, 230|
|c5100|45|3021|108–130, 198–204, 222–228, 256–262, 288–296|90, 24, 34, 32|140, 121, 122, 121, 122|
|c5100|45|100003063|106–118, 154–164, 218–236, 254–270, 374–380|48, 64, 36, 120|520, 521, 522, 523, 524|
|c5400|97|3080|90–92, 150–152, 162–164, 174–176, 186–188, 226–230|60, 12, 12, 12, 40|411, 416, 417, 418, 419, 412|
|c5400|97|100003021|60–72, 112–126, 188–202, 188–202|52, 76, 0|542, 543, 601, 941|
|c7100|47|3007|92–94, 94–96, 96–98, 98–100, 100–102|2, 2, 2, 2|140, 140, 140, 140, 140|
|c7100|47|3028|118–124, 140–144, 170–178, 194–198, 210–214, 226–232, 274–282|22, 30, 24, 16, 16, 48|290, 291, 291, 290, 291, 290, 292|
|c7100|47|8603|76–82, 98–102, 128–136, 150–156, 166–172, 184–190, 232–240|22, 30, 22, 16, 18, 48|290, 291, 291, 290, 291, 290, 292|
|c7110|45|3028|118–124, 138–142, 170–178, 192–198, 208–212, 226–232, 274–282|20, 32, 22, 16, 18, 48|290, 291, 291, 290, 291, 290, 292|
|c7110|45|8603|76–82, 98–102, 128–136, 150–156, 166–172, 184–190, 232–240|22, 30, 22, 16, 18, 48|290, 291, 291, 290, 291, 290, 292|

## Defesa por família de ação
Conjunto de julgamentos distintos do evento 1 no arquivo principal. Cruza as variações das instâncias acima com BehaviorParam de refType 0, depois deduplica os refId existentes em AtkParam_Npc. Colunas menor, igual e maior comparam o recuo em JustGuard com o de guarda. Reação diferente compara justDeflectedAction e deflectedAction. Restrição indica disableJustGuard_vsGuardAttribute0 não nulo. Contagens sem ponderação por frequência ou fase. A presença na tabela não garante uso em combate.

|Modelo|Variações|Julgamentos|Ataques distintos|Menor|Igual|Maior|Reação diferente|Restrição 0|
|---|---|---:|---:|---:|---:|---:|---:|---:|
|c5060|50600, 50601|42|76|18|58|0|18|12|
|c5100|51000|60|59|15|44|0|15|6|
|c5400|54000|103|102|36|60|6|42|10|
|c7100|71000|45|45|18|27|0|18|4|
|c7110|71100|43|42|12|30|0|11|4|

## Genichiro · animação 3028
Combinar variationId e behaviorJudgeId em BehaviorParam. Exigir uma referência de ataque inequívoca. Dados de AtkParam_Npc sem buffs. Recuos em ordem direto, bloqueio e guarda precisa. Retorno = repelLostStamDamage_Attacker. Ação = justDeflectAction.

|Modelo|Judge|BehaviorParam|AtkParam_Npc|atkPhys|Direto|Guarda|Precisa|Retorno|Ação|
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
|c7100|290|271000290|71000290|32 | 1 | 0.9 | 0.9 | 15 | 1|
|c7100|291|271000291|71000291|32 | 1 | 0.9 | 0.9 | 15 | 2|
|c7100|292|271000292|71000292|96 | 1.9 | 1.71 | 0.5 | 30 | 1|
|c7110|290|271100290|71100290|64 | 1 | 0.9 | 0.9 | 30 | 1|
|c7110|291|271100291|71100291|64 | 1 | 0.9 | 0.9 | 30 | 2|
|c7110|292|271100292|71100292|128 | 1.9 | 1.71 | 0.5 | 30 | 1|

[Interpretação](31_EditorFindings.md) · [Índice](00_ResearchIndex.md)

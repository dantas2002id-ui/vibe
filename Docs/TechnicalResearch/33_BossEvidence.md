# 33 · Sekiro | controles e reações nos objetivos de batalha
Contagens de referências nos scripts locais de cada objetivo, não frequências observadas. Análise estática pelo LuaDecompilerCore do Smithbox. Cada goal foi selecionado via MSB → NpcThinkParam.battleGoalID. A e K contam definições numeradas Act e Kengeki. T conta índices literais distintos consultados com IsFinishTimer. C conta chamadas SetCoolTime. R conta pontos de pedido de novo planejamento.

|Mapa|Entidade|Objetivo|A|K|T|C|R|Interrupções testadas por IsInterupt|
|---|---:|---:|---:|---:|---:|---:|---:|---|
|m10_00|1000900|506000|39|13|1|40|9|ActivateSpecialEffect, InactivateSpecialEffect, LoseSightTarget, ParryTiming, ShootImpact, TargetOutOfRange|
|m11_01|1110800|710000|23|29|5|47|1|ActivateSpecialEffect, ParryTiming, ShootImpact|
|m11_01|1110801|711000|36|29|6|48|4|ActivateSpecialEffect, InactivateSpecialEffect, ParryTiming, Shoot, ShootImpact|
|m11_01|1110850|506001|30|13|1|26|8|ActivateSpecialEffect, InactivateSpecialEffect, Inside_ObserveArea, LoseSightTarget, ParryTiming, ShootImpact, TargetOutOfRange|
|m11_01|1110890|710300|38|39|5|53|1|ActivateSpecialEffect, ParryTiming, ShootImpact|
|m11_01|1110891|711300|46|30|9|50|4|ActivateSpecialEffect, InactivateSpecialEffect, ParryTiming, Shoot, ShootImpact|
|m11_02|1120860|540000|34|15|2|43|3|ActivateSpecialEffect, Damaged, ParryTiming, Shoot, ShootImpact|
|m11_02|1120890|540300|36|19|3|48|3|ActivateSpecialEffect, Damaged, ParryTiming, Shoot, ShootImpact|
|m17_00|1700800|510000|40|8|3|14|2|ActivateSpecialEffect, Damaged, InactivateSpecialEffect, Inside_ObserveArea, Outside_ObserveArea|
|m17_00|1700850|510010|23|11|2|27|4|ActivateSpecialEffect, Inside_ObserveArea|

## Verificação do ramo de troca de golpes
Extração limitada a parâmetros numéricos e presença de vínculos. O número 40 pertence à tabela Kengeki, separada da seleção Act. T6 = valor atribuído ao temporizador 6 após a ação. Uma lacuna indica que o padrão consultado não foi localizado.

|Objetivo|Teste de vida própria|Peso nominal 40|Ataque candidato|T6|Inícios TAE a 60 Hz|
|---|---:|---:|---:|---:|---|
|710000|0.75|50|3028|50|118, 140, 170, 194, 210, 226, 274|
|711000|0.75|50|3028|50|118, 138, 170, 192, 208, 226, 274|
|710300|0.75|50|3040|50|118, 138, 168, 190|
|710300|0.75|50|3048|50|66|
|710300|0.75|50|3049|50|48, 62, 96, 116, 150|
|711300|0.75|50|3028|50|118, 138, 170, 192, 208, 226, 274|

## Controles de comparação
Presença de leitura explícita de SP no corpo do objetivo. Não detecta leituras indiretas em auxiliares. Somente chamadas com alvo literal.

|Objetivo|SP próprio|SP do alvo|Contagem de consultas SpaceCheck|
|---|---:|---:|---:|
|506000|6|0|39|
|506001|4|0|33|
|510000|4|0|0|
|510010|3|0|13|
|540000|5|0|21|
|540300|5|0|21|
|710000|8|0|23|
|710300|8|0|23|
|711000|6|0|20|
|711300|6|0|20|

[Interpretação](34_BossDecisions.md) · [Observação](35_PublicCombat.md) · [Índice](00_ResearchIndex.md)

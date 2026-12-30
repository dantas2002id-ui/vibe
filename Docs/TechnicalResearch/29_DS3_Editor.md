# 29 · Dark Souls III | medições da instalação
Smithbox ParamBank · 98 tabelas · ParamVersion 1350000 · 255 TAE em c0000.anibnd.dcx. Todos os tempos TAE abaixo estão normalizados a 60 Hz. Não são contagens de quadros renderizados.

## Proteção e retomada da esquiva
Cada intervalo do sinal 8 mostra o stateInfo em parênteses. As colunas 26 e 11 indicam início de autorização para esquiva e movimento. 795 é o evento de poise. Contagem de variantes com assinatura idêntica entre os oito IDs consecutivos de cada família.

|a00 · primeiro ID|Iguais|Sinal 8|795|26|11|
|---|---:|---|---|---:|---:|
|27100|8|0–26 (0), 26–32 (290)||42|44|
|27110|8|0–26 (0), 26–32 (290)|24–40|42|44|
|27120|8|0–24 (0), 24–30 (290)|24–50|56|60|

EquipParamAccessory 20730 → refId 112073000 → stateInfo 290. Linhas SpEffectParam com estado 290: 1. Multiplicador neutralDamageCutRate 1.3.

## Movimento de raiz | c0000_a00_hi.anibnd.dcx
Deslocamento horizontal entre primeiro e último ponto de referência, projeção XZ. Velocidade média líquida = deslocamento / duração. Pico = maior distância entre amostras XZ consecutivas dividida pelo intervalo uniforme. t90 = primeira amostra com distância à origem ≥ 90% do deslocamento final. Valores em unidades nativas, segundos e unidades/s. Não há correções do controlador nem blend.

|HKX a000|Amostras|Duração|ΔX|ΔZ|Distância|Média|Pico|t90|
|---|---:|---:|---:|---:|---:|---:|---:|---:|
|20000|41|1.333|0|-2|2|1.5|1.686|1.2|
|20001|41|1.333|0|2.015|2.015|1.511|2.094|1.2|
|20002|41|1.333|1.999|0|1.999|1.499|2.285|1.2|
|20003|41|1.333|-2.013|0|2.013|1.51|1.983|1.2|
|20010|41|1.333|0|-2|2|1.5|1.686|1.2|
|20020|41|1.333|0|-2.16|2.16|1.62|1.989|1.2|
|20030|51|1.667|0|-2.169|2.169|1.301|1.505|1.5|
|20100|23|0.733|0|-2.942|2.942|4.012|4.012|0.667|
|20101|23|0.733|0|2.74|2.74|3.736|4.1|0.667|
|20102|23|0.733|2.887|0|2.887|3.936|4.571|0.667|
|20103|23|0.733|-2.887|0|2.887|3.937|4.298|0.667|
|20110|25|0.8|0|-3.209|3.209|4.012|4.022|0.733|
|20120|25|0.8|0|-3.209|3.209|4.012|4.384|0.733|
|20130|30|0.967|0|-2.694|2.694|2.787|3.584|0.867|
|20200|18|0.567|0|-3.42|3.42|6.035|6.868|0.533|
|27000|31|1|0|2.5|2.5|2.5|7.863|0.6|
|27102|54|1.767|5.01|0|5.01|2.836|9.791|0.767|
|27104|54|1.767|0|-5.065|5.065|2.867|11.28|0.833|
|27106|54|1.767|0|4.436|4.436|2.511|8.49|0.6|
|27112|56|1.833|4.407|0|4.407|2.404|8.956|0.867|
|27114|56|1.833|0|-4.447|4.447|2.426|9.521|0.933|
|27116|56|1.833|0|3.771|3.771|2.057|6.886|0.633|
|27122|56|1.833|3.278|0|3.278|1.788|6.266|0.933|
|27124|56|1.833|0|-3.311|3.311|1.806|8.343|0.933|
|27126|56|1.833|0|2.98|2.98|1.625|4.961|0.867|

## Deslocamento horizontal acumulado na raiz até o quadro indicado
Distância à origem no clipe intacto, inclusive se o jogo já permitir a troca de ação.

|ID|24|26|30|32|42|44|56|60|
|---|---:|---:|---:|---:|---:|---:|---:|---:|
|27104|2.856|3.232|3.666|3.821|4.268|4.364|4.722|4.797|
|27112|2.389|2.65|2.88|2.947|3.424|3.567|4.178|4.242|
|27114|2.449|2.731|3.135|3.262|3.528|3.603|4.036|4.121|
|27116|2.274|2.504|2.854|2.972|3.663|3.735|4.196|4.181|
|27124|1.835|1.91|2.086|2.172|2.57|2.649|3.015|3.11|

## Leves de espada longa · ligação temporal e custo
EquipParamWeapon 2010000 · wepmotionCategory 23 · spAtkCategory 0 · behaviorVariationId 2300.

|ID|Evento 1|Novo R1|Roll|Movimento|BehaviorParam_PC|AtkParam_Pc|Stamina|HitStopTime s|KnockbackDist|
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
|30000|28–36|40|50|64|102300000|2300000|20|0.08 | 0.6|
|30010|20–28|40|48|64|102300010|2300010|20|0.08 | 0.8|
|30020|22–30|34|50|70|102300020|2300020|20|0.08 | 0.9|
|34000|30–38|42|60|66|102300200|2300200|25|0.08 | 0.6|
|34010|30–38|48|60|66|102300210|2300210|25|0.08 | 1|
|34020|26–34|38|56|62|102300220|2300220|25|0.08 | 0.9|

AtkParam_Pc 2300000 · para cada forma, raio, ponto A, ponto B e tipo.
- Forma 0 → 0.45 | 100 | 120 | 0
- Forma 1 → 0.2 | 120 | -1 | 2

## Verificação das onze armas de 27 · primeira ação leve (30000)
Análise direta de EquipParamWeapon, buscando primeiro a categoria especial quando existir evento próprio. Preparação, duração da união de janelas, próxima autorização para R1, esquiva, passo e bloqueio esquerdo em quadros a 60 Hz. O sinal 22 é uma autorização de saída. Não implica defesa efetiva imediata.

|Arma|ID|TAE|Preparo|Ativo|R1|Esquiva|Passo|Guarda|
|---|---:|---|---:|---:|---:|---:|---:|---:|
|Dagger|1000000|a20|20|6|30|38|44|42|
|Long Sword|2010000|a23|28|8|40|50|64|56|
|Claymore|6020000|a25|34|8|50|68|76|74|
|Zweihander|6040000|a26|44|6|78|96|104|98|
|Rapier|3020000|a27|26|4|40|52|56|54|
|Scimitar|4030000|a151|26|8|40|46|58|54|
|Uchigatana|5000000|a29|30|8|46|56|66|60|
|Battle Axe|7010000|a30|30|8|48|58|64|60|
|Mace|8010000|a33|32|8|54|68|78|74|
|Great Club|8080000|a35|48|10|78|100|122|108|
|Winged Spear|9010000|a36|34|6|48|62|68|66|

[Interpretação](31_EditorFindings.md) · [Índice](00_ResearchIndex.md)

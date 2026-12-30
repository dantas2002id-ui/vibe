# 27 · Dark Souls III | medição de eventos publicados
Rodada 3. E = fonte externa. M = cálculo sobre registros públicos. D = leitura da instalação. O = sem captura do jogo comercial. Esta análise complementa [21](21_DS3_Locomotion.md) e [22](22_DS3_Contact.md).

## O que foi efetivamente cruzado
D · Build 10167187. Oito conjuntos de arquivos de dados, sem PARAM ou TAE soltos identificados. E · A consulta a Param Row Names do Smithbox 3.0.0 confirma os rótulos de Long Sword, comportamento 102300000 e ataque 2300000. O par de rótulos é coerente com o exemplo de [Fig14](https://www.fig14.com/ds3/combat.html). Não é uma leitura do valor de refId nessa instalação.

M · Leitura em memória das 635 combinações únicas de categoria e animação da [tabela pública de eventos](https://raw.githubusercontent.com/heyobi/ds3-frame-dps/main/data/tae_light_attack_frames.csv). O [mapeamento de armas](https://raw.githubusercontent.com/heyobi/ds3-frame-dps/main/data/weapon_motion_categories.csv) informa categoria padrão e excepcional. Segui a prioridade por animação descrita pelo [autor](https://github.com/heyobi/ds3-frame-dps/blob/main/README.md). Os links acompanham a branch main, que pode mudar. Nenhuma tabela bruta importada no projeto.

## Procedimento reproduzível
1. Para descrever categorias, selecionar anim_id 30000 com janelas explícitas, cancelamento da mão direita preenchido e sem importação de outro evento. Sobraram 38 registros. Outros IDs e lacunas não contam como ataques com duração zero. Cada categoria pesa uma vez, independentemente do número de armas.
2. Ordenar pares início–fim, tratar cada um como intervalo fechado no início e aberto no fim. Calcular a duração da união, sem duplicar sobreposições. Medir preparo até o menor início. Medir intervalo posterior do maior fim até abertura de novo ataque direito. Usar 60 unidades por segundo, coerente com 28/60 e 36/60 no exemplo R2. São unidades de tempo do conjunto publicado, não amostras do PC.
3. Para os exemplos por arma, buscar separadamente 30000 e 34000 na categoria excepcional primeiro e usar a categoria base quando a linha não existe. Arredondar para ms só no final. Não tomar o cancelamento de R1 como recuperação total, saída para rolagem ou tempo de impacto efetivo.

|38 categorias 1H R1 inicial|Mínimo em quadros|Mediana|Máximo|Mediana em ms|
|---|---:|---:|---:|---:|
|Preparo|20|31|52|517|
|União ativa|4|8|10|133|
|Intervalo pós-ativo até R1|4|10|42|167|
|Abertura de novo R1|30|50|88|833|

As medianas são independentes. Não somar colunas de estatísticas para reconstruir uma animação. Os extremos podem corresponder a armas distintas.

## Exemplos por arma em milissegundos
|Arma|TAE 1H|Preparo 1H|Ativo 1H|Pós-ativo até R1|Próximo R1 desde início|Preparo 2H|
|---|---|---:|---:|---:|---:|---:|
|Dagger|a20|333|100|67|500|333|
|Long Sword|a23|467|133|67|667|500|
|Claymore|a25|567|133|133|833|533|
|Zweihander|a26|733|100|467|1300|767|
|Rapier|a27|433|67|167|667|533|
|Scimitar|a151|433|133|100|667|367|
|Uchigatana|a29|500|133|133|767|500|
|Battle Axe|a30|500|133|167|800|500|
|Mace|a33|533|133|233|900|567|
|Great Club|a35|800|167|333|1300|700|
|Winged Spear|a36|567|100|133|800|533|

### Verificações e implicações
- A Scimitar usa a151 em vez de a28 nessa consulta. Usar somente a base atrasaria o início estimado de 433 para 467 ms. A Winged Spear traz intervalos fora de ordem. A Uchigatana tem sobreposição. Somar comprimentos cegamente daria 14 quadros onde a união ocupa 8.
- Dagger e Zweihander ocupam 100 ms ativos. A diferença de 800 ms até a próxima autorização é dividida em 400 de preparo e 400 posteriores. Neste par, o peso temporal não exige prolongar o dano ativo.
- Long Sword e Rapier autorizam novo R1 no mesmo instante, mas a Rapier ocupa cerca de metade do período ativo. A abertura da segunda ação não caracteriza sozinha a dificuldade de acertar.
- A empunhadura não é um multiplicador universal. A Claymore abre mais cedo a duas mãos e a Rapier mais tarde. Não assumir mais dano ou alcance com base apenas em tempo.
- O conjunto tem valores ausentes. Por exemplo, na segunda ação de uma mão de a26 não há cancelamento direito explícito. Não substituir automaticamente pela esquerda.

## Série de espada longa e referência Cinza
M · Para a23, primeiro, segundo e terceiro R1 de uma mão têm início relativo nos quadros 28, 20 e 22 e próxima autorização em 40, 40 e 34. Se cada próximo elo começa no primeiro instante permitido, os primeiros contatos possíveis ficam em 28, 60 e 102 quadros, ou 467, 1.000 e 1.700 ms. Intervalos de 533 e 700 ms. Sem hitstop, latência, colisão ou atraso de fila. A média das três autorizações é 38 quadros, 633 ms. Isso explica o valor médio versus a primeira abertura de 667 ms, sem provar que todo ciclo real repita essa ordem.
D-C · No código auditado do Cinza os primeiros contatos ideais ficam em 160, 365+140 = 505 e 365+345+270 = 980 ms. Intervalos de 345 e 475 ms. O último espaçamento aumenta cerca de 38% no Cinza e 31% no exemplo a23. A forma relativa do ritmo já desacelera em ambos. O tempo absoluto e a antecipação inicial diferem. Começar o relógio no início da ação, não na pressão do botão que também pode carregar um forte.
P · Ao avaliar o protótipo no futuro, comparar primeiro a preparação corporal e o intervalo entre os danos, preservando a duração ativa como controle. Medir erro e acerto separadamente. Não importar a média como novo tempo global.

## Esquiva e divergência de 26/32
E · O catálogo identifica SpEffectParam 112073000 como o anel de Carthus. Em TAE/DS3/Enums/FlagType.json, 8 corresponde a invulnerabilidade, 7 à inibição de giro, 11 à autorização para movimento e 4 à autorização de ataque direito. O catálogo não fornece os instantes em que esses sinais ligam e desligam.
M · Na [tabela do anel](https://darksouls3.wikidot.com/ring%3Acarthus-bloodring), a diferença de 26 para 32 a 60 Hz representa 100 ms. Se o próximo roll abrir no quadro 42, o intervalo nominal desprotegido é de 16 ou 10 quadros, respectivamente. Não é necessariamente intervalo de stagger. A [reconstrução de movimento](https://www.fig14.com/ds3/movement.html) descreve 533 ms para a média sem esclarecer a mesma condição de equipamento.
P · Teste discriminante no quadro 29, cerca de 483 ms, a três quadros dos dois limites. Usar também 23 e 35 como controles. Testar com e sem anel mantendo a mesma faixa de carga, mesma direção e ataque cuja interseção continue possível. Alinhar pelo início do roll e reportar separadamente comando, evasão espacial e perda real de HP. Se falhar o controle tardio, o golpe provavelmente não cruzou a trajetória ou a referência temporal está incorreta. Não há medição local que resolva a disputa nesta rodada.

[Índice](00_ResearchIndex.md) · [Leitura Smithbox](26_Smithbox_Measurements.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

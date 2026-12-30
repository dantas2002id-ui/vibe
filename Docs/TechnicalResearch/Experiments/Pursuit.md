# O primeiro plano e o golpe iniciado pelo troll

A pergunta é se as escolhas possíveis ao iniciar a perseguição descrevem os ataques que o jogador acaba vendo. A observação da referência em [guarda e variantes](GuardVariants.md) é separada. Este ensaio usa apenas a lógica original de Cinza.

## Procedimento

DuelResearch.Pursuit, em ResearchArena, chama Turn, Walk e Approach. Compara oito regras em 30.720 trajetórias por regra. Três distâncias iniciais de 2,2, 4,6 e 7,2 m. Alvo parado, recuando, aproximando ou cruzando lateralmente por até 0,85 s. Cinco estados que combinam postura normal, jogador sob pressão, troll sob pressão, ambos sob pressão ou três magias lembradas. Última ação neutra ou avanço anterior. 128 sementes por célula. O mesmo primeiro sorteio foi conferido em todos os pares. Frequências de 60 e 120 passos por segundo direto no método. O primeiro é um teste de estresse e não equivale à renderização do duelo, que subdivide o tempo.

Conta início de golpe, não dano ou contato. Movimento, postura e memória mágica são entradas controladas, sem simulação completa das fases de guarda, recuperação e navegação. A resposta do alvo é prescrita, independente da decisão do troll. O tempo censurado em três segundos é incluído como 3 s na média. A amostra tem pesos experimentais, não representa frequência de jogadores reais.

## Resultado da primeira bateria

A 7,2 m contra alvo parado, em estado neutro sem ataque anterior, a política atual começou com 80 escolhas de avanço em 128, mas iniciou 109 avanços. Com três magias foram 110 planos e 125 avanços iniciados. O intervalo de decisão de 580 ms permite novos sorteios enquanto golpes de menor alcance ainda dependem de aproximação.

Tabela da distância inicial de 7,2 m, 5120 oportunidades por regra a 60 passos/s. A última coluna compara o conjunto inteiro de 15.360 pares entre 60 e 120.

|Regra|Avanços|Mudanças de golpe|Sem golpe até 3 s|Tempo médio em ms|Divergências de frequência|
|---|---:|---:|---:|---:|---:|
|0 atual|3027|2046|13|1194|0|
|1 extensão de 290 ms|2639|1534|51|1215|0|
|2 extensão de 580 ms|2517|1270|20|1240|30|
|3 extensão por proximidade de 400 ms|2985|1658|13|1131|0|
|4 chegada estimada em até 800 ms|2161|1526|9|1259|8|
|5 chegada em até 1500 ms|1784|1254|31|1364|0|
|6 chegada em até 750 ms|2253|1526|9|1245|8|
|7 só primeira intenção e até 800 ms|2604|1510|13|1226|0|

Todas as extensões exigem ganho de mais de 45 cm desde a decisão. Nas variantes 4 a 7 o tempo previsto usa distância excedente dividida pela velocidade de perseguição. A prorrogação é essa estimativa acrescida de 80 ms e exclui o avanço. A regra 7 só faz isso na primeira intenção do episódio. Foi selecionada para a segunda bateria por reduzir repetição sem aumentar omissões ou mudar o golpe entre frequências na grade original. As divergências das versões rejeitadas ficam registradas para reprodução, não como aprovação das regras.

## Validação em condições novas

DuelResearch.Holdout comparou 0 e 7 com 128 cenários novos para cada combinação de rumo, pressão e último ataque. Distância contínua de 4,1 a 8,1 m, variação da velocidade de 80% a 120% e movimento do alvo de 0,45 a 1,25 s. Duas frequências de 120 e 240 passos/s, total de 20.480 trajetórias. A tabela abaixo usa 120 passos/s.

|Métrica|Atual|Primeira intenção|
|---|---:|---:|
|Avanços em 5120 oportunidades|2879|2545|
|Repetição após avanço em 2560 oportunidades|885|743|
|Mudou o ataque antes de iniciar|1509|1010|
|Sem ataque até três segundos|41|41|
|Tempo médio limitado a 3 s|808,55 ms|838,44 ms|
|Avanços com três magias em 1024 oportunidades|821|734|
|Mudou o golpe entre 120 e 240 passos/s|8|8|

Os mesmos 41 casos de recuo ficaram sem ataque nas duas regras. Nos pares com avanço prévio houve 142 repetições evitadas e nenhuma nova. A frequência de repetição caiu 5,55 pontos percentuais. O custo foi de 29,89 ms na média geral. Com três magias o tempo até ataque subiu de 439,74 para 480,57 ms. Resta avaliar se essa diferença prejudica a pressão pretendida sobre usuários de magia. Oito escolhas variaram entre frequências em cada política. Não promover esta proposta sem comparar lutas completas.

[Dados por regra](../ComparativeResults/PursuitComparison.csv) · [Cenários novos](../ComparativeResults/HoldoutSummary.csv) · [Pares](../ComparativeResults/HoldoutPairs.csv). PursuitAudit.cjs e HoldoutAudit.cjs reconstroem os resumos. Uma segunda execução da grade com as oito variantes juntas reproduziu os oito CSV originais byte a byte.

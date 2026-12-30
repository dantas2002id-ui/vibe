# Prazo da intenção e alcance

Objetivo. Explicar as oito divergências de escolha observadas nas 5.120 oportunidades da segunda grade de [perseguição](Pursuit.md), por regra. O controle do jogo continua intacto.

## Repetição isolada

DuelResearch.Boundary executa a mesma função de aproximação com sementes 26, 49, 87 e 102, nos dois trajetos envolvidos, cinco estados de pressão, dois golpes anteriores e quatro frequências, para cada regra 0 e 7. São 640 aproximações. A seleção é deliberada e não serve para estimar nova frequência de divergências.

BoundaryAudit.cjs confere os 320 desfechos de 120 e 240 passos/s com Holdout e Holdout7, incluindo tempo e distância final. Reconstrói o primeiro evento em que mudam motivo do sorteio, plano ou início do golpe. Em BoundarySummary, gapMm positivo indica que falta percorrer distância até o limite do plano anterior. expiryMs corresponde ao saldo de vida desse plano após descontar o passo corrente. Na comparação de 480 e 960 usa-se o mesmo índice de evento quando disponível. O sinal de exclamação em sequence indica início efetivo. Idle no desfecho indica fim dos três segundos sem ataque.

| Semente | Trajetória | Casos por regra | 120 | 240 | 480 e 960 |
|---|---|---:|---|---|---|
| 26 | Recuo | 3 | Estocada | Duas investidas e um limite de tempo | Igual a 240 |
| 87 | Recuo | 2 | Investida | Estocada | Igual a 240 |
| 49 | Lateral | 2 | Investida | Estocada | Igual a 120 |
| 102 | Recuo | 1 | Limite de tempo | Estocada | Igual a 240 |

## Leitura do código e dos eventos

Approach desconta o tempo, troca a intenção se vencer e depois testa alcance e orientação. A intenção dura 580 ms. A aproximação usa passos discretos e reinicia o prazo no novo sorteio. A posição é integrada pela velocidade já atualizada em Walk. Pequenas diferenças em prazo e distância podem se acumular ao longo dos sorteios.

- Nos três casos da semente 26, o alvo estava dentro do limite de estocada por 1,26 e 1,37 mm. Com 120 passos/s ainda restavam 5 ms. Com 240 o prazo já tinha passado 3,33 ms, o que provocou novo sorteio mesmo dentro do alcance.
- Nos dois casos da semente 87, o primeiro grupo alcançou o limite com 2,40 mm de margem e 5 ms restantes. O segundo expirou faltando 4,77 mm.
- Na semente 49 a ordem se inverteu. Com 120 o prazo venceu apesar dos 16,88 mm de margem. Com 240 restavam 0,834 ms e a estocada começou por apenas 0,10 mm. As duas frequências maiores voltaram ao desfecho de 120.
- Na semente 102 ambos os planos expiraram. No novo sorteio a distância ficou 6,88 mm abaixo ou 19,21 mm acima de 3,65 m. A mudança cruza o limite de distância que altera os pesos em PickStrike. Em 120 saiu Heavy, sem tempo para iniciar, e em 240 saiu Thrust.

As mesmas oito chaves divergem nas duas políticas. A resolução maior não é uma verdade de referência. Este ensaio isola Approach e não simula diferentes taxas de renderização do jogo completo. AdvanceDuel usa subpassos de até 1/120 s, incluindo a fração final. Uma investigação futura pode comparar o mesmo fluxo de entradas num relógio com saldo acumulado. Não aumentar o alcance de golpes para encobrir a diferença.

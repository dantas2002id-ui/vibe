# Meias-voltas, pausas e degraus

O ensaio fora da rota inicial de [apoio](Support.md) acrescenta paradas nas escadas, avanço diagonal, corrida com meia-volta, diagonal com orientação mantida e outra mudança de direção depois da frenagem. As ordens são reproduzidas em FieldFree.WalkReview com base no instante local. A trajetória horizontal da raiz deve ser idêntica entre variantes da mesma frequência. As frequências podem diferir ligeiramente entre si. O roteiro é automatizado.

## Procedimento

Rodar FieldSlip.FreeLow, FieldSlip.Free e FieldSlip.FreeHigh em processos distintos, com -cinzaAlternate e um parâmetro adicional por vez. Sem o segundo parâmetro obtém-se o controle. Cada grupo grava em ComparativeResults/Alternate, separado por nome da proposta. SupportAudit.cjs produz SupportSummary.csv, com dados totais em phase=all. Os contadores Cost medem tentativas, ajustes e raios adicionais exclusivamente na busca de borda. Não abrangem a reavaliação final de piso nem o custo de CPU.

| Variante | Parâmetro adicional | Hipótese |
|---|---|---|
| base | nenhum | Trajetória original |
| Edge | -cinzaEdge | Repetir o ensaio condicionado à borda |
| Lane | -cinzaLane | Afastar o próximo apoio e o pé em balanço do pé plantado segundo a lateral do corpo |
| Pivot | -cinzaPivot | Orientar o afastamento pelo rumo desejado, respeitar o pouso e rever o chão após limitar a velocidade |
| Guide | -cinzaGuide | Restringir a antecipação angular e evitar empurrar o apoio contra a corrida |
| Sweep | -cinzaSweep | Acrescentar espaço ao pé em voo próximo da outra bota, usando a rotação do pé apoiado |

A separação entre botas usa projeções de vértices da bota e sola e subdivisão temporal com interpolação linear até três níveis. Valor nulo ou negativo significa que a folga não foi confirmada. Seu módulo não mede a profundidade de interpenetração. O número de intervalos sem confirmação é unresolved. A amostragem de chão é independente. Um valor baixo negativo em lowMm indica vértice sob a superfície amostrada.

## O que falhou nas primeiras tentativas

A 60 Hz, em 5,637 s, o controle colocou uma sola 18,5 mm abaixo do piso na descida. A distância horizontal acumulada foi de 79,125 mm, dos quais 0,197 mm nos intervalos com apoio próximo ao chão nas duas amostras. A verificação antes do limite de velocidade não garantia que a posição final estivesse sobre o mesmo degrau. Pivot e variantes posteriores repetem a consulta quando a limitação muda o alvo. O limite vertical adicional é dispensado ao pousar.

A 120 Hz, Edge fez duas correções por busca de borda com 654 raios. A 30 e 60 Hz não houve nenhuma nessa rota. Ainda assim, as curvas e a limitação vertical atuaram, deixando uma amostra sem apoio em cada frequência menor. Nas três frequências faltou confirmação de espaço entre botas em partes das viradas.

Lane eliminou os intervalos sem separação confirmada a 120 Hz, mas o erro de alcance subiu para 65,237 mm a 30 e 169,559 mm a 60 Hz. Na meia-volta a 60 Hz, aos 5,320 s, o apoio esquerdo ficou atrás do quadril e fora do alcance. Pivot corrigiu esse erro e o piso, porém virou a direção de afastamento cedo demais. Guide limitou essa antecipação e trouxe os intervalos sem folga confirmada a zero, cinco e dois em 30, 60 e 120 Hz. A folga mínima de 0,159 mm aos 30 Hz ainda é muito pequena.

## Resultado das curvas

Sweep deixou zero, dois e seis intervalos sem confirmação em ordem crescente de frequência. A versão Curve (-cinzaCurve) usa afastamento lateral na caminhada e radial ao correr. Deixou um único intervalo sem confirmação a 60 Hz, em 9,537 s. A versão Margin (-cinzaMargin) acrescenta até 31 mm na componente lateral ao virar, com peso condicionado à orientação da bota plantada e à proximidade. Todos os demais parâmetros permanecem iguais.

| Hz | Intervalos sem confirmação, controle → Margin | Menor folga Margin em mm | Deslocamento total em mm, controle → Margin | Pico do joelho em °/s, controle → Margin |
|---|---:|---:|---:|---:|
| 30 | 4 → 0 | 0,052 | 8,538 → 9,370 | 2.250 → 2.250 |
| 60 | 14 → 0 | 0,191 | 79,125 → 73,480 | 2.597 → 2.304 |
| 120 | 15 → 0 | 0,642 | 38,492 → 28,593 | 3.445 → 3.061 |

Margin completou as três frequências sem amostra de perda de apoio, com erro máximo de alcance de 0,007 mm e altura mínima de 0,538 mm. A folga entre botas ficou abaixo de 1 mm em todas as frequências. O pico de aceleração a 120 Hz aumentou de 1.558 para 1.966 m/s². A 30 Hz o deslocamento aumentou 0,832 mm. Como as propostas foram ajustadas após observar a rota, esses dados são de desenvolvimento. Nenhuma aprovação para migração.

ReadinessAudit.cjs registra em Readiness.csv a presença de erro de alcance superior a 0,1 mm, penetração maior que 0,1 mm, ausência de apoio e intervalo sem folga confirmada. O campo passesGeometry considera somente essas quatro condições. O próximo ensaio deve espelhar a rota e avaliar a desaceleração sem mudar o apoio.

## Verificação sem novos ajustes

Após definir Margin, repetir FreeLow, Free e FreeHigh com -cinzaReverseInput, primeiro sozinho e depois com -cinzaMargin. O roteiro inverte só a componente horizontal dos comandos, preservando o cenário, o calendário, a escolha inicial do pé, o giro de 180° e os limites laterais assimétricos. A comparação está em ReverseInput. Não é um espelho geométrico da cena.

| Hz | Intervalos sem confirmação, controle → Margin | Folga mínima em mm com Margin | Acumulado em mm, controle → Margin |
|---|---:|---:|---:|
| 30 | 4 → 0 | 0,310 | 8,350 → 7,688 |
| 60 | 10 → 0 | 0,118 | 21,897 → 27,943 |
| 120 | 10 → 0 | 7,161 | 39,051 → 30,168 |

As seis execuções mantiveram apoio, altura mínima de 0,538 mm e erro máximo de alcance de 0,007 mm. O pico do joelho ficou estável a 30 e 60 Hz e caiu de 2.853 para 2.560°/s a 120 Hz. A 60 Hz o acumulado piorou 6,046 mm. A parcela estável mudou de 0,203 para 0,212 mm. Investigar as transições e o pico de aceleração antes de integrar. Não ajustar a proposta usando estes dados e continuar apresentando o conjunto como validação independente.

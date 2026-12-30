# Pesos e correções de dobra

Contagem original de vértices com 1 a 7 influências acima de 0,00001 em ordem crescente: 5407, 4818, 1588, 683, 642, 206 e 36. A redistribuição mistura pesos dos vizinhos conectados por aresta nas faixas dos cotovelos, ombros e joelhos (1.164 vértices), conserva os quatro maiores e renormaliza. Gerador rejeita soma nula. O máximo final medido na base foi quatro.

O resultado somente com pesos piorou a compressão em algumas faixas. Para cada lado o gerador calcula um exemplo dobrado, relaxa os comprimentos das arestas por 18 iterações e traz a diferença ao espaço de repouso com a inversa da transformação ponderada local. Deslocamento limitado a 16 mm. O modelo do cálculo usa duas transformações, a avaliação usa a deformação do esqueleto completo. Seis corretivos na base, dois nos punhos, dois no colete e um na ombreira. A aplicação usa flexão medida dos braços e pernas e projeção do braço em relação ao tórax.

## Área deformada dividida pela área em repouso

Tools/CharacterLab/Measure.py mede faces a menos de 95 mm do centro da articulação esquerda. Colunas trazem P10, mediana e P90. Valores próximos de 1 indicam menor variação de área.

|Dobra|Lab inicial|Field sem corretivo|Field corrigido|
|---|---|---|---|
|Cotovelo 105°|0,441 / 1,000 / 1,416|0,422 / 0,998 / 1,375|0,745 / 0,974 / 1,135|
|Joelho 110°|0,372 / 0,900 / 1,392|0,378 / 0,897 / 1,433|0,686 / 0,909 / 1,240|
|Ombro 75°|0,458 / 0,946 / 1,227|0,449 / 0,967 / 1,221|0,757 / 0,973 / 1,170|

O Lab usa 180, 137 e 182 faces, Field usa 180, 133 e 179. A comparação mais controlada é entre as duas últimas colunas. Para repetir sem corretivo, desabilitar o valor das chaves apenas numa cópia do teste em memória. A medição não quantifica volume, auto-interseção, naturalidade temporal, ângulos extremos ou a exatidão da interpolação no Unity.

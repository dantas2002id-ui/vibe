# Corrida lateral e meia-volta

29/12/2026 · FieldLab · 48 percursos de cerca de 12 segundos. Duas direções de entrada lateral, três taxas de simulação por direção (30, 60 e 120 Hz) e oito variantes. O terreno não é espelhado. A rota inclui três trocas laterais em corrida entre 2,24 e 2,95 s, passo lateral com orientação mantida, meia-volta a 5,82 s e inversão curta na volta. TurnRateAudit verifica a posição horizontal da raiz quadro a quadro contra Reserve. As variantes receberam os mesmos comandos. Nenhum jogador participou.

## Resultados agregados

|Ajuste|Amostras fora do alcance|Quadros altos|Quadros com folga ≤ 0|Percursos afetados pela folga|Pior folga mm|Maior tempo de giro ms|
|---|---:|---:|---:|---:|---:|---:|
|Coast|2|1|13|5|−52,04|500|
|Reserve|0|1|13|5|−52,04|500|
|Inertia|2|0|12|5|−40,30|567|
|Limit|7|4|13|6|−36,73|667|
|Lane|0|1|11|5|−48,36|500|
|Radius|0|1|12|5|−41,12|500|
|Footprint|4|2|11|5|−35,55|500|
|Transit|4|2|6|3|−45,89|500|

Alcance significa erro de tornozelo acima de 0,1 mm. Quadro alto exige ambas as solas acima de 12 mm, o que pode acontecer em corrida natural. A folga é a estimativa geométrica sweptMm entre amostras de botas. Não confirma interpenetração visível de malhas. Quadros consecutivos podem ser do mesmo evento. O tempo até erro angular inferior a 5 graus parte do comando nominal de meia-volta, sujeito à amostragem. Somar quadros favorece ocorrências nas taxas mais altas.

Reserve reduz o pico de erro de alcance de 31,002 para 0,007 mm. No percurso invertido a 30 Hz, o p99 de aceleração do quadril sobe de 105,56 para 125,42 m/s². Essas derivadas incluem mudanças de animação e ruído da discretização. O maior p95 da duração de SolveIK é 180,9 µs em Reserve e 171 µs em Coast. O cronômetro mede tempo decorrido da função no editor, descartando as primeiras hz chamadas. Exclui o restante da avaliação do Animator e não permite estimar custo total de CPU nem FPS. A ordem dos testes não foi randomizada.

Inertia limita a variação do giro e ajusta o fim ao alvo. Limit restringe o giro a 275 graus por segundo. Ambos atrasam a resposta e pioram o alcance. Lane desvia o pé segundo o eixo do apoio e Radius usa distância radial. Lane eleva o pico de velocidade angular do joelho de 3.451 para 3.925 graus/s. Footprint separa centros estimados de botas em 29 cm. Transit estende a separação para 33,4 cm durante o balanço. Ambos geraram erro de alcance de até 59,969 mm. Não selecionar uma variante para produção.

## Onde inspecionar

Em Alternate a 60 Hz, o intervalo 6,003–6,037 s inclui a troca de apoio. Em 6,020 s a folga direta é −20,698 mm. Em ReverseInput a 120 Hz, a passagem rápida do pé direito entre 2,845 e 2,862 s produz um caso diferente. Próximo teste proposto com limite de alcance durante a escolha do destino e verificação da trajetória desde a última posição real. Comparar novamente com Reserve, avaliar uma rota inédita e revisar as duas passagens em câmera lenta antes de integrar.

## Reprodução

Rodar FieldSeries.Run em processos Unity separados com -cinzaSwitchback, -cinzaTurnRate, -cinzaCorridor e -cinzaFootprint. Usar logs próprios FieldSwitchback, FieldTurnRate, FieldCorridor e FieldFootprint em Logs com extensão .log. Cada sessão exige SERIES PASS 12. Rodar SwitchAudit.cjs, TurnRateAudit.cjs e SwitchComparison.cjs com Node. Dados em ComparativeResults/Switchback, TurnRate e Corridor. Resumo final em ComparativeResults/TurnRate/Comparison.csv.

## Verificação da geometria e trajetória realizada

O ensaio -cinzaMeshCheck repetiu Reserve e conferiu a igualdade de FreeClearance em todas as linhas. Para intervalos com folga estimada de até 1 mm, FieldSlip grava as posições inicial e final dos vértices e a topologia das duas botas e solas. MeshCheckAudit.cjs verifica a passagem de arestas pelo interior de triângulos da outra bota nas duas extremidades e em 15 interpolações lineares. Casos tangentes, coplanares ou entre amostras podem escapar. A interpolação não representa uma pose efetivamente renderizada. Um resultado positivo na extremidade final corresponde à malha amostrada pelo Unity.

Entre 13 intervalos não certificados de Reserve, cinco tinham interseção na pose final e sete adicionais só nas amostras intermediárias. Um intervalo não teve passagem estrita detectada. Os quatro intervalos adicionais com folga positiva até 1 mm não apresentaram passagem detectada. Os binários de diagnóstico são saídas do personagem próprio do laboratório.

|Variante|Intervalos sem certificação|Poses finais com cruzamento|Pico de velocidade do tornozelo m/s|Maior p99 de aceleração do tornozelo m/s²|
|---|---:|---:|---:|---:|
|Reserve|13|5|14,501|941|
|LandingAxis|10|3|14,501|941|
|SwingAxis|7|1|14,501|948|
|Tangent|1|0|19,518|1.675|
|Bounded|1|0|14,501|1.436|
|Actual|0|0|14,501|1.436|
|Damped|0|0|14,501|1.220|

LandingAxis aproxima cada bota por um retângulo orientado e escolhe o menor deslocamento de separação ao pousar. SwingAxis aplica a mesma projeção ao balanço. Tangent desloca a passagem na normal à trajetória limitada, mas pode extrapolar a velocidade. Bounded reaplica o limite. Em Alternate a 30 Hz, ainda atravessa durante a interpolação entre 6,220 e 6,253 s. A troca de apoio já havia mudado o destino planejado da outra bota. Actual armazena as duas posições resolvidas e rotações antes de atualizar qualquer pé. Damped também reduz o desvio quando o deslocamento pedido por quadro é pequeno.

Na rota inicial Damped manteve 4,519 mm de folga mínima, erro máximo de alcance de 0,007 mm e três quadros altos contra um em Reserve. A aceleração calculada ainda é maior na cauda da distribuição. A correção depende da distância percorrida por quadro. Comparar taxas separadamente antes de decidir. Recriar com -cinzaBootAxis, -cinzaPassBoot e -cinzaActualBoot, além de -cinzaMeshCheck. Os nomes de log são Field seguidos pelo nome do ensaio. As alternativas são exclusivas do laboratório.

## Segundo percurso e limites de velocidade

O percurso Zigzag muda as diagonais, inverte a corrida novamente no retorno e inclui paradas laterais. A primeira comparação usou Reserve e Damped sem ajuste ao percurso. Reserve registrou duas poses com interseção e cinco intervalos adicionais com passagem interpolada. Damped registrou uma pose e um intervalo adicional. As duas variantes deixaram três amostras fora do alcance em Alternate a 120 Hz, com erro máximo de aproximadamente 36 mm na inversão de 3,06 s. As variantes seguintes foram ajustadas após observar o percurso.

Flex eleva o limite de correção do quadril de 150 para 200 mm, sem obrigar esse deslocamento. A maior componente vertical registrada passa de 111 para 139 mm. Resolve a extensão das pernas e deixa o problema na troca de apoio a 30 Hz. Guarded amplia o desvio nos deslocamentos longos. Joint calcula o trajeto do segundo pé em relação ao deslocamento já resolvido do primeiro. A ordem fixa ainda precisa ser testada com o lado oposto primeiro.

Em 3,320 s o piso elevou o tornozelo depois do limite de velocidade. Floor tentou reduzir a componente horizontal, mas a nova posição não respeitava o piso. Budget usa até seis tentativas de repartir a distância disponível entre elevação e avanço antes de preservar a solução original. O limite é de 14,5 m/s e a auditoria conta excedentes acima de 14,55 m/s para tolerar a discretização. Clear amplia a margem geométrica na passagem longa, sem ganho nos indicadores principais.

Em ReverseInput a 30 Hz entre 7,820 e 7,853 s, a primeira certificação de Budget encontrou um limite inferior de 0,285 mm. Para intervalos positivos de até 1 mm, MeshCheckAudit subdivide o caminho linear em 32 partes e projeta os vértices dos dois extremos de cada parte em eixos horizontais, vertical e direções oblíquas refinadas pela diferença de pontos de suporte. A menor separação certificada nesse intervalo foi 4,75 mm. As duas medições são limites inferiores. Não extrapolar a trajetória linear para movimento real de ossos entre amostras.

Reprodução adicional com -cinzaZigzag, -cinzaFlexBoot, -cinzaExchange, -cinzaTravelBudget e -cinzaBudgetBack. Logs FieldZigzag, FieldFlexBoot, FieldExchange, FieldTravelBudget e FieldBudgetBack. Rodar TurnRateAudit, SwitchComparison, MeshCheckAudit e BootReport nessa ordem. O relatório final está em ComparativeResults/MeshCheck/BootReport.csv. A rota inicial é identificada por TurnRate e a nova por Zigzag. Os testes de custo variam com a atividade do editor.

### Conferência de retorno e prévia

Budget foi repetido no primeiro percurso sem afinar seus parâmetros. Nas 12 combinações de rota, direção e taxa não houve intervalo sem certificação, erro de alcance acima de 0,1 mm ou velocidade registrada acima de 14,55 m/s. O erro máximo de tornozelo foi 0,007 mm. A menor folga original na primeira rota foi 25,366 mm. Na segunda vale a distinção entre a medição inicial e o refinamento descrito acima. O controle Reserve acumulou sete poses finais com interseção e mais doze intervalos com passagem somente entre amostras.

|Custo observado|Primeira rota Reserve → Budget|Zigzag Reserve → Budget|
|---|---:|---:|
|Quadros com as duas solas acima de 12 mm|1 → 3|5 → 9|
|Maior p99 de aceleração do tornozelo em m/s²|941 → 1.220|989 → 1.308|
|Maior p95 de tempo de SolveIK em µs|180,9 → 185,9|175,4 → 179,1|

Em Cinza → Comparar movimento, E usa Reserve e F usa Budget no zigue-zague. Há controle livre experimental e pausas de 3,06 e 7,82 s. FieldReview.CheckZigzag e CheckBudget retornaram LANDING PASS v9 e v10, 1.440 verificações cada, no sentido invertido. As capturas de 7,82 s a 60 Hz mostram a perna direita muito dobrada para o lado nas duas versões. Em 3,06 s o primeiro plano oculta parte do pé na visão de F. Os dados de geometria não demonstram naturalidade. O controle livre ainda não passou por avaliação humana.

Próximo teste proposto com percurso e ritmo inéditos, inversão da ordem de cálculo dos pés e medida da orientação do joelho em relação ao quadril e à bota. Evitar reduzir a folga para esconder picos de aceleração. Manter Budget apenas no editor.

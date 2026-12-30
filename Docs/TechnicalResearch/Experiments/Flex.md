# Flexão, mão livre e distância entre botas

Experimento de movimento do Cinza no FieldLab. As alterações dependem de balanceTrial e do editor. A trajetória de doze segundos vem de ControllerRoute.csv. O movimento da raiz e a escolha de ações continuam independentes do experimento. A frequência é de simulação controlada, não uma medida de desempenho.

## De onde vinha o salto

Na passagem de recuo para avanço, o alvo era atualizado com uma mudança abrupta acima de 2,8 m/s. Em KneeBaseline/FieldSlipBalanceOnline120.csv, a perna direita passa de 0,287° a 33,433° entre 2,936678 e 2,945011 s. A transição concentrava a flexão após várias amostras em extensão completa. Limitar a distância longitudinal do pé em voo a 40 cm produziu 120,73 mm de deslizamento no retorno. Essa variante foi descartada.

A solução experimental reduz o comprimento nominal do passo rápido de 63 a 52 cm e antecipa a correção a partir de 0,5 m/s no eixo longitudinal, nos dois sentidos. A aproximação exponencial considera o tempo de quadro. O pé plantado continua ancorado. A troca lateral usa até 155 ms. O destino leva em conta a separação lateral e o ângulo das botas. Não há consulta a comandos futuros.

O salto de mão em 1,57 s era do lado esquerdo durante a corrida. O pulso livre segue a amostra animada em coordenadas locais com amortecimento de 44 ms. O peso de empunhadura mantém prioridade do cabo. A velocidade relativa usa a raiz e o rumo, sem descontar a inclinação da coluna. Não houve teste de golpes com duas mãos nesta rota.

## Como conferir

Executar FieldSlip.BalanceLow, FieldSlip.Balance e FieldSlip.BalanceHigh em processos separados do Unity no modo batch, sem -quit. Em seguida rodar pwsh -NoProfile -File Docs/TechnicalResearch/VerifyCurrent.ps1 a partir da raiz. O script também requer os logs e resultados dos laboratórios anteriores. FlexAudit.cjs isolado lê só os CSV do movimento. A pasta ComparativeResults/KneeBaseline contém a referência anterior. ForwardOnly registra uma tentativa intermediária.

Flex.csv soma o tempo com menos de um grau de flexão das duas pernas, excluindo 250 ms iniciais. Mede o módulo da diferença angular por segundo. O percentil 95 considera todas as amostras de ambos os lados. O tempo em extensão não é diagnóstico de lesão. O deslizamento usa a média das distâncias de vértices próximos ao piso em quadros sucessivos com ao menos oito contatos. É uma medida por intervalo e deve ser comparada na mesma frequência.

Clearance registra projeções de todas as posições deformadas das solas e dos cabedais. A primeira passagem avalia 36 eixos horizontais e a vertical. Quando preciso, busca eixos oblíquos. Um valor positivo certifica um plano separador. Valor não positivo é inconclusivo. A coluna sweptMm considera os dois extremos do intervalo e subdivide até três vezes para verificar trajetórias lineares entre os vértices. Não certifica rotações contínuas reais de ossos, calças, joelhos ou trechos fora do ensaio.

## Resultado da rota do controlador

|Hz|Pico de joelho em °/s, antes → depois|P95 em °/s|Extensão em ms|Mão relativa em m/s|Deslizamento em mm|Separação mínima certificada no intervalo em mm|
|---|---|---|---|---|---|---|
|30|2395 → 1814|799 → 797|500 → 167|6,38 → 3,56|0,536|2,475|
|60|2511 → 2102|859 → 799|233 → 0|10,31 → 4,14|2,840|19,258|
|120|3978 → 2101|878 → 875|408 → 183|17,71 → 6,34|9,716|10,468|

O movimento lateral anterior ainda deixava 11, 21 e 45 instantes sem prova de separação das solas. Após corrigir largura, os cabedais ainda apresentaram indícios de sobreposição em dois giros. Elevar o pé em até 10,5 cm passou na separação e piorou o P95 a 30 e 120 Hz. A versão mantida acrescenta no máximo 5,5 cm de altura e 3,5 cm de arco para fora durante a mudança de orientação. A margem de P95 a 30 e 120 Hz é pequena. As duas botas ficam acima de 12 mm do piso em 4, 0 e 5 quadros após o aquecimento. A largura projetada inverte em 2, 8 e 5 quadros, mesmo sem interseção certificada das malhas nos segmentos lineares.

## Repetição no lado oposto

FieldSlip.MirrorLow, Mirror e MirrorHigh invertem X, rumo e primeiro apoio. Não espelham a anatomia nem a espada. MirrorAudit.cjs compara cada pé com o oposto. Nas 2.471 amostras úteis, a posição e o rumo da raiz coincidem após reflexão na precisão registrada. Nenhum intervalo ficou inconclusivo. Margens mínimas de 3,221, 14,282 e 3,407 mm. Deslizamento máximo de 0,537, 2,840 e 5,610 mm. A diferença máxima dos tornozelos foi 20,13 mm na inversão a 30 Hz, 0,002 mm a 60 Hz e 33,748 mm no cruzamento a 120 Hz. Registrar o alvo e o comprimento alcançável antes de atribuir essa diferença à animação ou ao IK. Não promover ao jogo sem inspeção visual em controle livre.

|Corrida|Inversão|Giro|
|---|---|---|
|![Mão](../ComparativeResults/Frames/Flex1570.png)|![Pé](../ComparativeResults/Frames/Flex2920.png)|![Giro](../ComparativeResults/Frames/Flex3280.png)|

## Revisão final de alcance e quadril

Os resultados acima são da iteração anterior à transferência de peso. Os arquivos daquele ponto estão em ComparativeResults/KneeBaseline/Reach. A distância do alvo ao quadril era maior que a soma dos comprimentos de coxa e canela em cinco amostras por lado de percurso a 30 Hz, zero a 60 e 21 na rota direta e 14 na espelhada a 120 Hz. A folga calculada usa uma tolerância de 0,1 mm. Os alvos refletidos diferiam em até 0,001 mm. A diferença de 33,748 mm dos tornozelos aparecia após o planejamento. O erro máximo entre tornozelo e alvo foi de 102,031 mm no cruzamento em 6,028 s. A medição vem das posições dos ossos e do ponto solicitado ao IK, sem inferir a pressão do pé no solo.

Forçar a alternância dos pés aumentou o erro máximo a 281,411 mm e redirecionar o destino na inversão ainda produziu 117,479 mm. As duas tentativas foram descartadas. LoadShift calcula a distância disponível usando as duas pernas da pose corrente. Transfere parte da carga para a direção do apoio limitante, com margem de 6 mm, transição de 60 mm, deslocamento máximo de 115 mm e retorno exponencial de 44 ms. A posição do objeto raiz não muda. O cálculo é sequencial. Se os dois apoios forem incompatíveis, a segunda correção pode afetar o primeiro. O ensaio não cobre tal situação em terreno irregular.

|Hz|Joelho máximo antes → final em °/s|P95 antes → final em °/s|Pico relativo da mão antes → final em m/s|Deslizamento máximo final em mm|Maior diferença espelhada do tornozelo em mm|
|---|---|---|---|---|---|
|30|2395 → 1583|799 → 742|6,38 → 3,56|0,537|0,002|
|60|2511 → 1776|859 → 791|10,31 → 4,14|2,840|0,003|
|120|3978 → 1856|878 → 851|17,71 → 6,34|2,891|0,003|

Após 250 ms de aquecimento, nenhuma amostra excedeu o alcance em mais de 0,1 mm nos dois sentidos e nas três frequências. O resíduo máximo do tornozelo foi 0,007 mm. Na rota direta nenhum joelho caiu abaixo de 1° e não houve quadro com as duas solas acima de 12 mm. O pico de velocidade do centro dos quadris em relação à raiz na rota direta a 120 Hz caiu de 4,091 m/s com retorno instantâneo para 2,408 com amortecimento. Era 2,275 antes de corrigir alcance. A aceleração máxima por diferenças finitas passou de 296,061 a 381,708 m/s² com o amortecimento. A simetria dos tornozelos não resolveu a assimetria do tronco. O pico relativo na rota espelhada a 120 Hz ainda chega a 3,562 m/s. Conferir visualmente a saída do cruzamento e separar deslocamento do quadril, animação base e ajuste de altura. Não promover ao personagem jogável nesta etapa.

[Amostras de alcance](../ComparativeResults/Reach.csv) · [Quadril](../ComparativeResults/Hip.csv) · [Mão e flexão](../ComparativeResults/Flex.csv) · [Rota refletida](../ComparativeResults/Mirror.csv). AimAudit.cjs e HipAudit.cjs leem as trajetórias gravadas. A velocidade relativa do quadril desconta a translação da raiz e preserva os efeitos do giro. O máximo de aceleração é sensível à frequência e não representa força.

## Conferência visual

No Unity, fora de Play, abrir **Cinza → Comparar movimento**. A janela abre Assets/FieldLab/Field.unity ao iniciar. Salvar antes qualquer cena editada. Assistir na aba Game. Usar o controle sem correção, o apoio ajustado e o lado oposto. É possível focar os pés, reduzir a velocidade a 25%, pausar e avançar um quadro. A rota pausa aos 12 s. Encerrar o Play para repetir. A comparação usa o mesmo personagem e o mesmo trajeto de controlador. O controle usa a configuração básica da cena e não é a cópia histórica KneeBaseline. Na prévia, a posição e o rumo são interpolados entre amostras de 120 Hz. Nas medições, o relógio segue os índices discretos para preservar comparabilidade.

|Controle|Ajustado|Espelhado a 25%|
|---|---|---|
|![Controle](../ComparativeResults/Frames/Review6100.png)|![Ajustado](../ComparativeResults/Frames/Review6101.png)|![Espelhado](../ComparativeResults/Frames/Review6102.png)|

FieldReview.CheckBase, FieldReview.Check e FieldReview.CheckSlow em batch gravam a primeira imagem após 6,1 s. Logs em Logs/FieldCheckBase.log, Logs/FieldCheck.log e Logs/FieldCheckSlow.log. As três execuções alcançaram cross com 732, 732 e 2922 verificações. Conferidos os três enquadramentos. Os botões de pausa e avanço manual ainda precisam de avaliação humana. A renderização lenta não constitui uma quarta frequência de medição controlada.

## Diagnóstico posterior ao pacote FieldReview

A comparação decisiva está em [LoadBreakdown.csv](ComparativeResults/LoadBreakdown.csv). Rodar node Docs/TechnicalResearch/LoadBreakdown.cjs no projeto original. O script compara os centros dos quadris de KneeBaseline/Reach e do ensaio final de 120 Hz, retirando o deslocamento da raiz. O pacote anterior permanece fechado e verificado. Este diagnóstico suplementar usa os dados preservados nele.

|Sentido e instante|Base X em m/s|Diferença X em m/s|Resultado X em m/s|Velocidade 3D relativa em m/s|
|---|---|---|---|---|
|Direto 6,0783 s|+2,243|−1,309|+0,934|1,649|
|Espelhado 6,0783 s|+2,243|+1,083|+3,326|3,562|
|Direto 6,0867 s|−0,880|−1,339|−2,219|2,408|
|Espelhado 6,0867 s|−0,880|+1,175|+0,295|0,939|

A referência anterior ao ajuste de alcance mantém o mesmo componente lateral nos dois sentidos. Na primeira amostra, a velocidade vertical do parâmetro de abaixamento anterior é de apenas −0,0073 m/s nos dois casos. A diferença líquida de X entre as execuções se soma à base em um sentido e se opõe no outro. A diferença não isola a causa no clipe nem prova que espelhar todo o personagem resolveria o problema.

Próximo ensaio. Registrar velocidade lateral da pose recebida em OnAnimatorIK, contribuição da oscilação local, correção de alcance e posição final. Comparar a atenuação apenas da parcela lateral transitória da pelve nas trocas de apoio. Preservar mão dominante, trajetória e animação de ataque. Conferir 5,95–6,20 s em ambos os sentidos. Rejeitar se o ganho de um lado transferir o pico ao outro, se houver alvo inalcançável ou se falhar a separação.

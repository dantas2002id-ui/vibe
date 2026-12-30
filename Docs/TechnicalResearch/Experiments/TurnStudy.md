# O pé esquerdo na virada e na descida

Estudo posterior à [trilha de viradas](Alternate.md). Objetivo de reduzir o deslocamento da sola em transições e a mudança abrupta de velocidade na meia-volta. O controle deste estudo é Margin. A cena do jogo não recebe alterações de movimento.

## O que realmente aparece nos dados

O acumulado de 60 Hz mistura dois problemas. Na rota Alternate, durante a descida em 5,653 s, houve 58,600 mm em uma única amostra. O tornozelo ainda estava aproximadamente 58 mm atrás da posição de pouso no quadro anterior. A correção de altura colocou a sola perto do piso nesse ponto intermediário. Ao terminar o movimento, 14 vértices permaneceram dentro da faixa de contato de 12 mm. No ensaio anterior de comandos invertidos, o pico isolado em 9,503 s ocorreu na retomada da caminhada. O menor ponto da sola esquerda foi de 9,200 para 0,545 mm do chão, com 18 vértices próximos nas duas amostras. Assim, o número de milímetros da métrica não representa necessariamente arrasto com o peso do corpo apoiado.

Na meia-volta da rota Alternate a 120 Hz, o tornozelo esquerdo passou de X 0,793 para 0,873 e voltou para 0,827 m em dois intervalos. A previsão de giro de LeaveRoom mudava de 25 para 90 ms quando o peso chegava a 1. Foi testado se essa descontinuidade explica o pico. A aceleração usa a norma da diferença vetorial entre velocidades de intervalos vizinhos dividida pelo tempo entre seus pontos médios. É uma métrica de animação.

## Protocolo

Executar FieldSlip.FreeLow, Free e FreeHigh com -cinzaAlternate e um parâmetro de cada vez. Manter 30, 60 e 120 Hz separados. Cada coleta começa em processo novo do editor em batch sem -quit. Resultados em ComparativeResults/Alternate. A comparação de pares exige a mesma trajetória horizontal da raiz, rumo, tempo, bota e fase. TurnStudy.cjs lê os dados brutos e grava TurnStudy.csv.

| Parâmetro | Alteração |
|---|---|
| -cinzaMargin | Controle preservado |
| -cinzaBlend | Previsão interpolada continuamente em função do peso |
| -cinzaLanding | Interpolação e folga sobre o piso durante a aproximação |
| -cinzaWindow | Interpolação somente entre pesos 0,72 e 1, com folga |
| -cinzaToe | Somente folga, mantendo a previsão do controle |

A folga adicional é aplicada na última consulta de altura quando a limitação de velocidade impede alcançar o alvo. Ela vai de zero a 18 mm com transição suave entre 3 e 40 mm de distância horizontal ainda pendente. O algoritmo não recebe o nome da bota, a frequência ou o instante como condição de correção.

## Resultados da rota Alternate

| Hz | Acumulado Margin → Toe em mm | Pico por amostra Margin → Toe em mm | Menor folga entre botas com Toe em mm |
|---|---:|---:|---:|
| 30 | 9,370 → 9,370 | 3,383 → 3,383 | 0,052 |
| 60 | 73,480 → 14,881 | 58,600 → 1,713 | 0,191 |
| 120 | 28,593 → 28,593 | 1,929 → 1,929 | 0,642 |

A parcela com sola próxima a até 2 mm nas duas amostras permanece em 0,208 mm a 60 Hz. Esse ganho se concentra na passagem para o apoio. A 120 Hz, entre 4,86 e 5,40 s, o pico de aceleração caiu de 1.966 para 1.322 m/s² com Blend e 1.224 com Window. Fora desse intervalo, o máximo ainda chegou a 1.963 m/s² em 3,178 s. Blend, Landing e Window perderam a confirmação de espaço entre botas em dois intervalos a 30 Hz. A correção isolada Toe conservou os apoios e a separação, mas manteve o pico na meia-volta. As curvas de previsão continuam experimentais.

## Verificação independente do limiar de contato

FootTravel.cjs lê as posições do tornozelo e escreve FootTravel.csv e FootContacts.csv. Além da regra anterior de oito vértices, soma o movimento horizontal médio dos vértices quando houver ao menos um em contato. A coluna ankle12 soma a distância horizontal do tornozelo quando a maior das duas alturas mínimas das solas é até 12 mm, independentemente de quantos vértices tocam. Para comparar a sensibilidade ao corte, o script usa também 2, 6 e 20 mm e pesos contínuos exp(−(altura/escala)²) a 6, 12 e 20 mm. FootContacts contém as entradas na faixa de 12 mm. O percentil 95 descreve a velocidade horizontal no intervalo que termina na entrada. Essas grandezas não estimam força aplicada.

**Correção de interpretação.** No intervalo de 5,637 a 5,653 s a 60 Hz, o tornozelo percorreu 58,478 mm em Margin e em Toe. O que mudou foi a altura mínima antes do pouso, de 0,546 para 11,893 mm, reduzindo de 14 para dois o número de vértices próximos nos dois instantes. Com um único vértice necessário, o acumulado foi de 75,887 para 75,890 mm. A folga de Toe reduz a proximidade durante a passagem. Não comprova que o deslocamento horizontal foi resolvido. O intervalo de retomada com comandos invertidos permaneceu em 12,628 mm na métrica de vértices.

## Novas trajetórias

Em todos os casos abaixo a mudança é aplicada à perna em balanço na cena de teste. Os arquivos originais de Margin permanecem como controle.

- Plant adianta o arco horizontal em descidas longas e converge para o ponto de pouso no trecho final. Reduziu o movimento real no intervalo crítico de 58,478 para 1,483 mm a 60 Hz. O pico do joelho subiu de 2.304 para 2.804°/s. Um intervalo ficou sem confirmação de espaço a 30 Hz.
- Ramp usa rampas simétricas de velocidade no início e no fim do avanço em descidas. Atenua o ajuste final durante giros. No mesmo intervalo o tornozelo percorreu 15,538 mm e o pico de joelho ficou em 2.397°/s. Uma amostra ficou sem confirmação de espaço a 120 Hz.
- Coast evita antecipar a descida enquanto a direção do corpo ainda difere do rumo desejado. Fixed também congela a escolha do ponto de apoio nos últimos 42% da passada, limitado a 70 ms. Feather mantém Fixed e interpola a previsão somente para pesos acima de 0,93. Os três ensaios usam FieldSeries.Run com -cinzaRefine e ficam em ComparativeResults/Refine.
- FieldSeries.Run sem parâmetros extras repete Margin nas duas direções e Ramp na original, e mede Ramp com comandos invertidos. SeriesAudit.cjs exige igualdade byte a byte de 36 arquivos anteriores. Os resultados ficam em SeriesCheck. Cada caso reabre a cena e reinicia a medição em uma nova sessão de Play Mode. O arquivo de comandos invertidos da retomada anterior já foi consultado para o diagnóstico. O ensaio não é um teste cego de generalização.

## Inspeção visual

No menu Cinza → Comparar movimento, A reproduz Margin e B reproduz apenas a folga de Toe. Marcar Foco nos pés, escolher a pausa Degrau e avançar um quadro de cada vez. As duas prévias também aceitam a inversão de esquerda e direita. A pausa depende do relógio do editor. Para repetir as capturas em 60 Hz usar FieldReview.CheckReference e FieldReview.CheckLanding.

| Instante | A | B |
|---|---|---|
| Antes | ![A antes](../../../Logs/Support6304.png) | ![B antes](../../../Logs/Support6305.png) |
| Pouso | ![A pouso](../../../Logs/Support6504.png) | ![B pouso](../../../Logs/Support6505.png) |

A diferença de altura é sutil e a posição horizontal praticamente coincide. As imagens isoladas não permitem concluir que o movimento parece natural.

## Remarcação do apoio e validação em trilha nova

No menu de prévia, C usa Coast na rota Alternate. A bateria FieldSeries.Run com -cinzaTiming compara Target (redução gradual da correção do alvo), Soft (redução mais antecipada na caminhada) e Quiet (também muda a previsão angular). Os três perderam apoio a 30 Hz nas duas direções e apresentaram erro de alcance de até 186,5 mm. São resultados negativos. No controle de desenvolvimento, Coast passou nas seis combinações e reduziu o deslocamento horizontal de 58,478 para 15,538 mm no caso crítico a 60 Hz, mas manteve a brusquidão da meia-volta. Fixed reduziu o pico da rota a 120 Hz para 1.568 m/s² e aumentou o deslocamento registrado para 34,65 mm, contra 18,18 com Coast.

A rota de validação muda tempos, direções e pausas. FieldSeries.Run com -cinzaValidation grava Margin e Coast em Validation. Falta de alcance acima de 0,1 mm em cinco das seis combinações em ambos, apesar do sucesso na rota anterior. A 30 Hz na direção original, a bota direita ficou até 36,99 mm sob o piso e houve uma amostra sem apoio. O limite de correção de quadril de 115 mm foi investigado em uma segunda bateria depois de observar o problema. A partir daí essa trilha é de desenvolvimento.

FieldSeries.Run com -cinzaReachStudy compara Reserve, com limite de 150 mm, e Project, com rechecagem de alcance após o amortecimento e até três iterações limitadas a 155 mm. ReachAudit.cjs compara os alvos dos tornozelos com Coast e rejeita mudanças de mais de 0,01 mm. Picos de aceleração do quadril são obtidos nas posições mundiais dos dois ossos superiores da perna. Não são acelerações do centro de massa.

| Hz e direção | Erro máximo de Coast em mm | Erro máximo de Reserve em mm | Menor folga das botas em Reserve em mm |
|---|---:|---:|---:|
| 30 normal | 17,128 | 0,007 | 7,466 |
| 30 invertida | 6,182 | 0,007 | 9,838 |
| 60 normal | 10,020 | 0,007 | 3,159 |
| 60 invertida | 22,106 | 0,007 | 0,675 |
| 120 normal | 20,968 | 0,007 | 6,743 |
| 120 invertida | 0,007 | 0,007 | 6,231 |

Ambas as propostas eliminaram perda de apoio e penetração nas seis combinações. A 30 Hz normal, as acelerações máximas do quadril foram 148,0 com Coast, 157,3 com Reserve e 172,0 m/s² com Project. Em 60 Hz invertido Project teve pico menor. A opção D usa Reserve por simplicidade. A janela também oferece exploração livre com esse ajuste. A variante D está em trilha diferente de A, B e C. Usar Validation/Coast para comparação numérica. FieldReview.CheckCoast e FieldReview.CheckReserve repetem as prévias automáticas. As opções são experimentais.

O log completo antigo de FieldTiming foi substituído por engano na primeira execução da série de movimento. O marcador anterior foi preservado no pacote ReverseReview. A nova execução de DuelResearch.Timing validou os 24 pares e repôs FieldTiming.log com uma execução completa. A série de movimento está em FieldTimingStudy.log e deve usar esse nome em novas execuções.

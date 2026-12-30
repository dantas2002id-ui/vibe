# Relógio de defesa e amostragem de golpes

Experimentos exclusivos da ResearchArena do Cinza. Não são medições internas de jogos comerciais. Os cenários usam o controlador, a postura e a consulta de contato do próprio projeto. Não há clique físico, captura de tela em alta velocidade nem medida de atraso do monitor.

## Separar comando, simulação e apresentação

DuelResearch.Cadence testa o ataque pesado parado a 1,45 m. A abertura nominal ocorre em 820 ms. Foram 221 comandos espaçados de 1 ms entre 640 e 860 ms, segurando ou soltando após 12 ms. Cada um é repetido com duas fases de início do quadro e oito cadências, 30, 50, 60, 90, 120, 144, 240 Hz e uma sequência irregular. O relógio de teste usa 720.000 unidades/s. O motor continua usando segundos em ponto flutuante.

| Tratamento | Instantes com desfecho variável por tipo de pressão entre 221 | Parries após 820 ms por tipo entre 3.536 testes |
|---|---:|---:|
| 0 · Comando antecipado ao início do quadro | 49 | 127 |
| 1 · Comando no instante registrado dentro do quadro | 9 | 0 |
| 2 · Acumulador de 120 Hz com divisão no evento | 0 | 0 |

Os valores foram iguais para toque e pressão mantida. No modo 2, os intervalos com parry foram de 659 a 820 ms. O primeiro resultado ficou 1 ms além da janela nominal de 160 ms. O teste reproduz a ordem atual de atualização da defesa e a discretização da pose. display é o final do quadro que já contém o resultado, e clock é o fim do intervalo processado. O percentil 95 de display menos 820 ms foi de 25,667 ms nos três métodos. Repetibilidade lógica não implica redução da latência percebida.

## Fase do golpe e geometria

DuelResearch.StrikeClock altera o primeiro intervalo da simulação em oitavos de passo. São quatro golpes, cinco distâncias por golpe, dois valores do indicador de lado e 26 instantes de comando nas bordas da janela, mais controle sem defesa. Os golpes de duas mãos e o primeiro soco da sequência não oferecem duas direções independentes. O indicador de lado foi mantido para comparação. A referência é a simulação de 1.000 Hz. Ela tocou em 821, 531, 731 e 471 ms, respectivamente para pesado, estocada, avanço e primeiro soco. A diferença de um milissegundo para a ficha é compatível com o acúmulo de ponto flutuante.

Com 120 passos/s, de 260 combinações por golpe, a mudança da fase de simulação mudou o resultado em 70 no pesado, 60 na estocada, 60 no avanço e 70 no soco. A bateria anterior conservava o início da simulação. Nenhum dos dois resultados autoriza arredondar uma janela de defesa a partir da taxa de renderização.

DuelResearch.Fringe usa 33 distâncias por golpe, nove ângulos de −24° a 24°, quatro fases a 120 e 240 Hz e uma referência a 1.000 Hz. Sem comando defensivo. Das 297 posições por golpe, 295 acertaram no pesado, 105 na estocada, 59 no avanço e 227 no primeiro soco da sequência. No avanço a 4,80 m e 6°, o contato veio aos 842 ms, 112 ms depois da abertura. No primeiro soco houve três perdas em duas posições a 120 Hz. Os demais golpes não tiveram divergência de acerto nessa grade.

## Borda do primeiro soco

DuelResearch.Onset refina a grade ao redor de 1,45 m a −24° e 2,45 m a −12°. São 442 posições e quatro fases a 120 Hz. As referências a 1.000 e 2.000 Hz coincidem em acerto ou erro. A regra original deixou passar 29 contatos em 1.768 comparações. Dividir o passo ao abrir a janela recuperou os 29, sem contato adicional. A divisão mais densa da fase ativa não trouxe ganho de classificação nessa grade. O ensaio é específico ao primeiro soco, com intervalo nominal de 470 a 574 ms. A margem numérica de sete unidades do relógio, cerca de 9,7 microssegundos, posiciona a amostra dentro da janela.

## Jogador em movimento

DuelResearch.MovingContact testa 128 sementes em cada direção, direita, esquerda, aproximação e recuo. O jogador parte do repouso e mantém um comando constante. A amostra de abertura não resolve sozinha o deslocamento. Por exemplo, dois casos à direita registraram dano em 581,25 ms. O teste de sobreposição de intervalos usava a pose no fim do passo que cruzava o encerramento da janela.

DuelResearch.Bounds inclui outras 128 sementes por direção. BoundsAudit.cjs exige que o controle e a amostra de abertura repitam exatamente as linhas anteriores a 120 Hz. As referências de 2.000 e 4.000 Hz agora também respeitam as duas bordas. As comparações são relativas a uma simulação mais densa, sem pretensão de verdade física.

| Regra | Intervenção | Divergências nas primeiras 2.048 comparações | Nas 2.048 novas |
|---|---|---:|---:|
| 0 | Original | 9 | 8 |
| 1 | Abertura | 6 | 8 |
| 3 | Abertura e encerramento | 4 | 4 |
| 4 | Também subdividir a fase ativa a até 480 Hz | 4 | 4 |
| 5 | Subdividir desde o começo a até 480 Hz | 0 | 0 |

Na regra 0 houve nove e oito acertos registrados fora da janela. Nem todos mudam a classificação do golpe. Com as duas bordas explícitas não há medição posterior ao encerramento. A média de chamadas de simulação até o primeiro contato ou fim do ensaio passou de 70,98 para 257,73 no segundo grupo com a regra 5. Não comparar diretamente custo de CPU por esses totais, pois a regra original pode continuar até a próxima pulsação ao errar e a regra limitada encerra mais cedo.

## Separar erro de trajetória e erro de amostragem

DuelResearch.RampContact combina as mesmas duas baterias com mais 128 sementes por direção. A regra 6 mantém as duas bordas e corrige o deslocamento de aceleração do jogador. Em um intervalo de duração dt, o deslocamento original usa a velocidade ao fim do passo. Partindo do repouso, em linha reta, com comando constante e aceleração 43 m/s², o excesso é metade da aceleração multiplicada pelo quadrado do tempo ainda acelerando no passo. A regra 7 combina essa correção com subdivisão da fase ativa a até 480 Hz. Não aplicar essa fórmula a mudanças de direção, frenagem, rolagem ou recuo de impacto sem outra derivação.

Nas primeiras duas baterias as regras 6 e 7 coincidiram com a classificação da referência. Na terceira, a regra 6 divergiu em sete das 2.048 comparações e a 7 em quatro. A regra 5 permaneceu sem divergência. O percentil 95 do erro absoluto de tempo nos contatos comuns foi 1,667 ms com a regra 7 contra 1,833 ms com a 5, com médias de 88,14 e 256,90 chamadas por tentativa. As quatro divergências da 7 correspondem a quatro fases da mesma aproximação, semente 296 à direita.

DuelResearch.Micro verifica 21 distâncias com diferença de 0,1 mm de −1 a +1 mm ao redor de cada um dos casos 262 e 296, na fase zero, cinco frequências e três tratamentos. MicroAudit.cjs compara a posição do jogador ao deslocamento analítico para aceleração seguida de velocidade constante. No caso central 296 a referência de 4.000 Hz com movimento original passou 0,2043 mm além da posição analítica e não acertou. Aplicando a mesma correção de aceleração em todas as frequências, a 120, 2.000 e 4.000 Hz houve contato aos 573,9903 ms. O desvio da posição ficou entre −0,0337 e −0,0009 mm nesses três casos. A divergência anterior dependia da trajetória da referência. Isso não demonstra que o conjunto de golpes seja contínuo ou fisicamente exato.

No recuo 262 a correção de posição sozinha a 120 Hz ainda perdeu o contato central. A subdivisão da fase ativa recuperou o toque aos 497,917 ms, ante 496 ms a 4.000 Hz. Conservar a abordagem 7 como hipótese. Próximo teste com deslocamento variável, reversão e soltura de guarda, comparando posições antes do impacto e atraso de resposta. Não confundir o recorte de primeiro soco com uma luta completa.

## Reprodução

Executar no Unity em batch, sem -quit, cada método de DuelResearch em processo próprio. Cadence, StrikeClock, Fringe, Onset, MovingContact, Bounds, RampContact e Micro geram respectivamente 21.216, 27.000, 10.692, 6.188, 5.120, 22.528, 27.648 e 630 linhas. Usar Logs/Field seguido pelo nome do método e extensão .log. Os dados incluem controles repetidos e não representam esse número de lutas independentes. Os relatórios em ComparativeResults são recalculados por VerifyCurrent.ps1. A referência de alta frequência também usa o mesmo código de animação e ponto flutuante.

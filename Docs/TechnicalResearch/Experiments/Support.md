# Controle de apoio e degraus

A questão é reduzir as mudanças bruscas de pose preservando contato, separação das botas e resposta aos comandos. Os dois percursos originais de [FieldFree](FieldFree.md) permanecem como referência. Os testes são exclusivos do editor em FieldLab. Cada execução usa o mesmo relógio e compara as amostras por instante, bota, fase e posição horizontal da raiz.

## Como reproduzir

Executar um processo por método do Unity 6000.7.1f1 em batch, sem -quit. Os sufixos Low, vazio e High correspondem a 30, 60 e 120 Hz. Não combinar parâmetros.

| Parâmetro extra | Métodos | Dados em ComparativeResults | Mudança |
|---|---|---|---|
| -cinzaDescent | FieldSlip.Free com os três sufixos | Descent | Limitar descida do alvo do tornozelo a 7,5 m/s em degraus com queda maior que 75 mm |
| -cinzaSettle | FieldSlip.Terrain com os três sufixos | Settle | Reduzir a progressão perto das extremidades da interpolação da passada |
| -cinzaArc | FieldSlip.Free e FieldSlip.Terrain com os três sufixos | Arc | Separar a elevação do avanço horizontal, registrar a subida na escolha do apoio e limitar a queda em todo o arco |

DescentAudit.cjs compara as duas intervenções isoladas com os respectivos controles. SupportAudit.cjs confere os pares e calcula os totais por fase e percurso em SupportSummary.csv. Usar o comando geral VerifyCurrent.ps1 para repetir a análise fora do editor.

A métrica original soma a distância horizontal média dos vértices da sola a até 12 mm do piso, exigindo oito vértices próximos nas duas amostras. A decomposição adicional separa os intervalos em que o ponto mais baixo da mesma sola está a até 2 mm nas duas amostras dos demais. Essa separação é uma aproximação da fase de apoio, sem sensor de força. Comparamos totais dentro de cada frequência. São excluídos os primeiros 650 ms do controle livre e os instantes fora de [0,25 s, 25 s) no roteiro de terreno. Velocidades e acelerações são diferenças finitas, sensíveis ao passo e à precisão do CSV. A aceleração é a variação do vetor velocidade no espaço do mundo. Não mede força articular.

## Ensaios isolados

O limite de descida reduziu o pico do joelho de 2.534 para 2.145°/s a 60 Hz e de 3.172 para 2.246°/s a 120 Hz. A 30 Hz não houve mudança. O percentil 99 a 120 Hz se manteve em 1.691°/s. A intervenção atuou nos extremos, com pouco efeito no restante do ciclo.

A 30 Hz no terreno, 20,022 de 20,221 mm estavam nas transições. A aproximação de apoio estável acumulou 0,199 mm. A curva Settle reduziu o total para 7,249 mm e a parcela estável para 0,138 mm. O pico do joelho subiu de 1.527 para 1.631°/s e o de aceleração do tornozelo de 320 para 370 m/s². A redução de uma métrica isolada não justifica integração.

## Revisão do arco

Na primeira tentativa em terreno a 120 Hz, recalcular a intensidade de subida com cada nova estimativa do apoio resultou em um pico de aceleração do tornozelo de 2.120 m/s². Entre 7,395 e 7,403 s a altura do tornozelo direito caiu de 1,431 para 1,317 m. Evidência em ArcFirst. Na revisão, o campo StepTarget.climb é fixado na escolha do passo e a queda tem limite mesmo se o apoio estimado mudar de altura. O destino continua sendo reamostrado no piso. A mudança conjunta impede atribuir o ganho a apenas um dos ajustes.

No controle livre com Arc, as duas solas ficaram acima de 12 mm em uma amostra a 60 e em uma a 120 Hz. A 120 Hz o problema ocorre em 4,012 s, com a sola que aterrissa ainda a 51,5 mm e a outra já a 16,9 mm. A 30 Hz no terreno o pico do joelho subiu de 1.527 para 1.777°/s. Esses resultados impedem recomendar Arc.

## Apoio condicionado à borda

Executar os mesmos seis métodos de Arc com -cinzaEdge. A saída vai para Edge. O limite de 7,5 m/s na descida volta a atuar somente em quedas de mais de 75 mm. A curva reduz a progressão nas extremidades principalmente em piso nivelado. Durante os primeiros 75% do balanço, se o piso exigir uma elevação súbita, a bota tenta primeiro subir até o limite e procura por cinco bisseções a posição horizontal que mantém a folga. Se a posição de origem não comporta essa elevação com a nova orientação, o ajuste preserva a correção original do piso. O teste usa os vértices das solas e raios verticais. Não modela toda a face vertical do degrau.

| Percurso | Hz | Soma em mm, controle → Edge | Pico do joelho em °/s, controle → Edge |
|---|---:|---:|---:|
| Terreno | 30 | 20,221 → 13,369 | 1.527 → 1.527 |
| Terreno | 60 | 30,079 → 20,635 | 1.844 → 1.843 |
| Terreno | 120 | 57,229 → 39,954 | 3.279 → 2.765 |
| Livre | 30 | 8,540 → 5,607 | 1.910 → 1.910 |
| Livre | 60 | 17,949 → 11,533 | 2.534 → 2.145 |
| Livre | 120 | 36,213 → 22,302 | 3.172 → 2.337 |

Não houve amostras com ambas as solas acima de 12 mm em Edge. A menor folga estimada entre botas foi 19,257 mm. Erro máximo de alcance de 0,007 mm. A maior parte da diferença acumulada continua vindo da entrada e saída do apoio. Em controle livre a 120 Hz a parcela estável caiu de 0,383 para 0,321 mm. O pico de aceleração do tornozelo no terreno a 120 Hz continuou em 1.680 m/s². Medir o custo de consultas extras e repetir com trajetórias fora da calibração antes de considerar integração.

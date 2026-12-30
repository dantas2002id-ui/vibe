# Resultados do controlador real

[Protocolo](../Experiments/Arena.md) · [Referências](../GameAnalysis/Duels.md). Cada teste usa um relógio simulado, sem medida de latência de hardware ou desempenho gráfico.

## Movimento

[RollControl](RollControl.csv) · A 60 Hz, saindo da origem, soltar termina em 2,880, segurar em 3,321 e inverter em 2,439. Lateral acrescenta 0,441 no eixo X. A curva básica não muda, mas Walk se sobrepõe após 320 ms. A 120 Hz o último instante protegido observado foi 316,667 ms e o fim da ação foi observado aos 491,667 ms. A posição em 325 ms já é 2,474 de 2,880, cerca de 86%. A coluna at325 amostra no primeiro quadro em ou depois de 325 ms. Comparar com a fração das raízes DS3 como hipótese de distribuição, pois as unidades e a semântica dos eventos diferem.

[Movement](Movement.csv) · Walk e Turn chamados diretamente a 120 Hz atingem velocidade 4,6 em 108,33 ms, repouso em 91,67 ms e giro de 180° em 175 ms. A inversão até velocidade oposta plena leva 175 ms. O teste isolado não usa os subpassos de AdvanceDuel.

[Braking](Braking.csv) · Sem subpassos a distância de parada varia de 0,126667 a 0,180208. No controlador real cai para 0,177083–0,180208. A integral exata proposta para desaceleração constante 54 produz 0,195926 em todas as frequências. A invariância custaria quase 1,9 cm extras em 60 Hz. Manter o controle atual até comparar em jogo. A primeira entrada leve aceita durante uma rolagem a 60 Hz ocorreu em 316,67 ms. A última testada foi 483,33 ms. Isso mede a fila até a saída, não cancelamento imediato. Buffer nominal normal 180 ms e de combo 330 ms em Duel.cs.

## Defesa

[GuardSweep](GuardSweep.csv) · Últimos contatos precisos na grade de 120 Hz após zero a quatro erros espaçados em 200 ms: 158,33 / 91,67 / 50 / 33,33 / 33,33 ms. Guarda frontal mantida. A primeira defesa precisa aplicou 6,84 à postura própria e 29,88 à inimiga com pausa de 79 ms. Em Sekiro os eventos de efeito 105010 medidos no capítulo 30 incluem 200, 100, 66,7 ms e ausência. A seleção em execução dessa sequência não foi demonstrada. O Cinza conserva um piso positivo.

[Recovery](Recovery.csv) · Tempo para recuperar 20 de 80 pontos com 100 de vida, 1,342 s defendendo e 2,892 s livre. Com 1 de vida, 6,633 s e 13,858 s. A espera inicial está incluída. Não confundir com soma ou produto dos efeitos de Sekiro.

[BossPolicy](BossPolicy.csv) · A 3,66 de distância com jogador em 74 e chefe em 71, sem ataque anterior, o avanço ocupa 620 de 1000 intervalos. Com três magias, 858. Se a ação anterior foi avanço e não há magia, 185. Com jogador em 75 e sem outras mudanças, 657. A postura do chefe 72 não ativou Cautious no editor testado, 72,01 ativou. Em 73 o avanço ficou em 347. A origem numérica do limite ainda precisa de teste. Proporções de PickStrike em grade determinística, sem incluir aproximação, interrupção ou probabilidade de ação efetivamente concluída.

Boundary.csv confirma ativação em 72,00001 mas não em 72 apesar dos mesmos bits armazenados para corte e valor em 72. Ainda sem causa confirmada. SecondContact.csv usa acerto frontal seguido de novo contato sem novo toque, só relógio de defesa. Em 16 ticks defende até 65° testados, falha a 66°, sem segunda defesa perfeita.

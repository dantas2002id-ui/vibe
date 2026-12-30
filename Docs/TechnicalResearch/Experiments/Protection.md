# Janela de proteção, fila de ataque forte e parry

Resultados de Cinza no editor. Não são dados de outros jogos. Nenhuma dessas variantes entrou na cena principal.

## Comparação manual

Abrir Assets/Scenes/ResearchArena.unity no editor, entrar em Play e clicar em Game.

|Tecla|Ação|
|---|---|
|1|Troll prepara golpe forte. O teste aplica o botão direito no começo do quadro que o recebeu.|
|2|Mesmo golpe, processando primeiro a parte do quadro anterior ao evento.|
|3|Repetir uma vez a última tentativa concluída de 1 ou 2 com o outro tratamento.|
|4|Ataque leve e fila atual de esquiva.|
|5|Ataque leve com aproveitamento do tempo restante quando o impacto interrompe o quadro.|
|6|Variante de 5 com fila de esquiva de 210 ms na transição estudada.|
|Shift esquerdo + 4, 5 ou 6|Iniciar já no ataque forte.|
|Ctrl esquerdo + 4, 5 ou 6|Começar com leve e preparar o forte aos 380 ms.|
|M junto de 4, 5 ou 6|Posicionar longe para errar. Combina com Shift ou Ctrl.|
|Espaço|Pedir esquiva durante os ensaios de ataque.|
|0|Sair e restaurar o duelo.|

Iniciar com o botão solto. A comparação do parry armazena apenas os instantes de pressionar e soltar o botão direito e os intervalos simulados na memória do ensaio. É descartada ao sair ou iniciar outra tentativa. A repetição usa a mesma sequência de intervalos, um por quadro, de modo que a duração visual pode variar com a taxa de renderização. Quadros acima de 60 ms são limitados e eventos fora do intervalo são restringidos à sua borda. A prévia não mede latência de hardware nem comportamento de jogadores.

## Esquiva após ataque

DuelResearch.Protection simulou 8.928 casos em 30, 60, 90, 120, 144 e 240 Hz com quatro deslocamentos da fase do primeiro quadro. Cada série usou 31 pedidos espaçados de 10 ms. Para a fila, um leve inicia e o forte entra aos 380 ms com o prazo real da fila. O pedido de esquiva varia de 380 a 680 ms. Para o forte já em curso, varia de 760 a 1060 ms. O ataque já iniciado não é interrompido por esta proposta. O teste do forte começa na ação, sem os 260 ms para reconhecer o botão mantido. O modo de referência conserva o consumo de tempo da versão ativa. O segundo redistribui a pausa e o terceiro altera também o prazo do comando.

|Situação|Atual, aceitos de 744|Pausa redistribuída, 180 ms|Pausa redistribuída, 210 ms|P95 até proteção, 180 → 210 ms com pausa redistribuída|
|---|---|---|---|---|
|Forte na fila, leve erra|332|332|332|166,67 → 166,67 ms|
|Forte na fila, leve acerta|502|476|483|200 → 200 ms|
|Forte em curso, erra|489|489|567|200 → 233,33 ms|
|Forte em curso, acerta|300|307|382|208,33 → 233,33 ms|

O denominador é uma grade de laboratório. Não representa a probabilidade de sucesso humano. Ao mudar apenas o prazo de 180 para 210 ms foram aceitos mais 160 pedidos. Nenhum pedido aceito pelos dois tratamentos teve mudança no primeiro quadro protegido. A fila maior aceita ordens mais antigas e aumenta o tempo de espera observado em parte das tentativas. Comparar diretamente a combinação com o jogo atual pode enganar. Após um leve que acertou, a combinação aceitou 19 pedidos a menos que a versão atual, porque a recuperação também mudou. Manter as variantes separadas.

## Verificação por dano

O primeiro pedido aceito por combinação foi reproduzido em cinco pontos. Início da rolagem, quadro anterior à proteção, primeiro e último protegidos e primeiro exposto. Injeção controlada de Tick na borda externa do quadro, a 1,45 m, com golpe pesado no início da janela ativa. Para o troll, a validação também passa por FistContact. Os 1.440 contatos de cada atacante foram confirmados. No início da rolada ainda houve dano de 18 pelo comum e 28 pelo troll. Apenas as duas amostras dentro da proteção zeraram o dano. A regra do controlador é idade da rolada de 40 ms inclusive a 320 ms exclusive. O intervalo entre quadros observados não é a idade interna. O teste não simula um chefe escolhendo quando contra-atacar.

[Resumo da grade](../ComparativeResults/ProtectionSummary.csv) · [Contatos comuns](../ComparativeResults/ProtectionEdges.csv) · [Troll](../ComparativeResults/TrollEdges.csv). O controlador de prévia e a simulação independente coincidiram em aceitação e primeiro instante protegido em 108 casos. Avaliação humana pendente.

## Parry e bloqueio

DuelResearch.Parry inicia um ataque forte do troll a 1,45 m e avalia a defesa no fluxo completo de AdvanceDuel. Contato nominal de 820 ms. Cada tratamento mede 14.160 combinações. Seis frequências, quatro fases, cinco históricos, botão mantido ou solto e 59 instantes em grade de 5 ms entre 240 ms antes e 50 ms depois. Um toque rápido dura um quadro de entrada. A pressão de defesa é observada pela variação de postura e vida.

|Frequência|Maior atraso nominal ainda aceito com um toque, quadro inteiro|Mesmo teste em ordem cronológica|
|---|---|---|
|30 Hz|30 ms|0 ms|
|60 e 90 Hz|10 ms|0 ms|
|120 e 144 Hz|5 ms|0 ms|
|240 Hz|0 ms|0 ms|

O segundo tratamento avança a simulação até o evento e então aplica a defesa. Na grade, nenhum toque final posterior ao contato nominal contou como parry nesse tratamento. Um toque anterior ainda pode salvar uma sequência antes de o toque final chegar. A coluna priorOnly identifica esses casos. A outra borda ficou entre 155 e 165 ms em entradas isoladas. Há arredondamento por quadro, subpasso e resolução da grade.

Os prazos nominais calculados a partir da regra são 160, 96, 57,6 e 34,56 ms para zero a três toques anteriores separados por 120 ms. Após pausa de 540 ms o prazo retornou a 160 ms. Não confundir prazo previsto com duração observada. Exemplo a 60 Hz na primeira fase, sem histórico. Um toque 20 ms antes gerou 6,84 de postura no jogador e 29,88 no troll. Com 200 ms, manter a guarda gerou 36 de postura e evitou dano. Soltar cedo custou 28 de vida.

[Comparação](../ComparativeResults/ParryComparison.csv) · [Janela atual](../ComparativeResults/ParryWindows.csv) · [Janela ordenada](../ComparativeResults/ParryOrderedWindows.csv). DuelResearch.Timing verificou 24 pares de reproduções controladas. A aprovação vale para a lógica do ensaio, sem validar cliques físicos, rede ou jogo publicado.

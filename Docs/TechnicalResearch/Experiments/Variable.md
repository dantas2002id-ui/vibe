# Frenagem, inversão e prazo da defesa

29/12/2026 · Unity 6000.7.1f1 · ensaio de editor no primeiro soco de Flurry. Propostas locais, sem mudança de regras no jogador compilado.

## Trajetória e contato

DuelResearch.Variable gerou 10.560 linhas. Cada modo de teste cruza 96 sementes, cinco roteiros e quatro defasagens do relógio. Os roteiros compartilham sementes. Há parada, inversão, curva para frente, inversão com guarda sustentada e solta, e inversão com toque de 12 ms. A velocidade de comando lateral varia de 0,20 a 0,52 da escala de entrada. As referências analíticas de 2 e 4 kHz usam uma fase por roteiro e concordaram nas 480 classificações. Compartilham o motor, logo podem compartilhar erros. Todos os modos separam eventos de comando e bordas da janela de contato, inclusive o controle. A taxa nominal de base é 120 Hz. O campo hz indica a base externa.

|Modo|Contatos extras|Defesas divergentes|p95 tempo ms|p95 posição mm|Passos médios|
|---|---:|---:|---:|---:|---:|
|0 Walk usual|4|3|6,667|18,476|64,88|
|1 Walk até 480 Hz|0|0|1,583|4,796|249,93|
|2 Integral de velocidade|0|3|7,167|10,296|64,90|
|3 Integral e até 480 Hz na janela|0|3|1,750|2,570|81,27|
|6 Como 3 com subdivisão ao pressionar e ao vencer|0|0|1,750|2,451|81,91|

Nenhum contato perdido. Percentis nos 1.412 contatos comuns por modo contra 4 kHz. Posição do herói imediatamente antes de Deflect ou dano, em instantes próprios de contato. Inclui o efeito da diferença de tempo. Passos medem chamadas de simulação, sem equivalência garantida com CPU. A integral usa aceleração 73 até a velocidade deixar de se opor ao comando, 43 depois e 54 ao parar. Não testa a animação da passada.

Os quatro extras são a mesma soltura, semente 67, nas quatro fases. Nos toques 12 e 53 a defesa sobrou entre 0,407 e 2,490 ms em três combinações. UpdateDefense desconta dt antes de abrir os 160 ms, então o intervalo inicial fica de fora. O modo 6 reduz esse intervalo a 7 unidades do relógio de 720.000 unidades/s. O segundo ensaio mostra por que esse ajuste é insuficiente.

## Prazo no instante do impacto

DuelResearch.Deadline gerou 2.496 linhas. Herói parado a 1,42 m, guarda mantida ou liberada em 12 ms, oito fases, 60/120/240/480 Hz, treze deslocamentos entre −8 e +8 ms, incluindo igualdade e ±1 unidade. Critério proposto a partir de parryTime > 0 no código local. Se o impacto ocorre exatamente no vencimento, resta bloqueio para a guarda mantida e dano para a solta. A expectativa usa o instante observado de contato. Em 64 casos por modo com corte no vencimento, o golpe já ocorre até 7 unidades antes da amostra alvo de 338407.

|Modo|Erros por 832 casos|Erros em igualdade|
|---|---:|---:|
|0 Contador atual|334|64|
|1 Primeiro intervalo curto e corte no vencimento|144|128|
|2 Prazo absoluto no fim do passo e corte no vencimento|0|0|

A grade concentra casos extremos de propósito. Essas proporções não estimam frequência em partidas. O modo 2 fornece diretamente o prazo do único comando elegível ao editor. Ainda falta simular nova pressão, penalidade por repetição, interrupção e segundo golpe sem restaurar defesa consumida. Não aprovar integração a partir deste teste.

## Reprodução

Executar cada método em processo separado com -batchmode -executeMethod, logs FieldVariable.log e FieldDeadline.log em Logs. Rodar node Docs/TechnicalResearch/VariableAudit.cjs e node Docs/TechnicalResearch/DeadlineAudit.cjs. Em ComparativeResults estão Variable.csv, VariableDifferences.csv, VariableSummary.csv, Deadline.csv e DeadlineSummary.csv. Os tempos de contato usam unidades inteiras e remaining usa segundos. Os nomes earlyInvalid e lateInvalid classificam vencimento anterior e posterior ao contato.

## Repetição e consumo

DuelResearch.Repeat exercita MouseActions, UpdateDefense e Deflect diretamente em 3.960 sequências. Cada modo usa 120, 240 e 480 Hz, zero a quatro pressões anteriores, intervalos finais de 120, 499, 500 e 501 ms e onze tempos entre 30 e 161 ms. O grupo sem pressão anterior é repetido para cada intervalo. A métrica é cobertura de combinações, sem interpretação estatística.

Uma defesa é mantida, solta aos 12 ms ou interrompida por Hurt por 4 ms. O primeiro contato é seguido por outro em 10 ms sem novo comando. Após mais 8 ms, há uma nova pressão mantida por 110 ms até o terceiro contato. Um sucesso deve limpar a penalidade e permitir o terceiro parry. Sem sucesso prévio a nova janela é de no máximo 96 ms. Contatos impostos, sem animação, avanço de IA, aplicação de dano ou pausa de impacto. O retorno open significa defesa indisponível.

|Modo|Casos|Penalidade divergente|Primeiro contato divergente|Segundo|Terceiro|
|---|---:|---:|---:|---:|---:|
|Controle|1.980|396|258|0|258|
|Prazos absolutos|1.980|0|0|0|0|

A proposta calcula a penalidade no instante da pressão, mantém os prazos de 500 ms e da janela em unidades inteiras e zera ambos no parry. A interrupção cancela apenas a janela. Nenhum modo reutilizou um parry já consumido. O terceiro contato depende do primeiro, portanto os desvios nas duas colunas não devem ser somados como falhas independentes. Recalcular com RepeatAudit.cjs sobre ComparativeResults/Repeat.csv. Próxima validação com sequência física e pausas reais de impacto.

## Dois socos com pausa de impacto

DuelResearch.PairClock e PairFine chamam Simulate com o herói parado a 1,45 m e a sequência Flurry real. São 13.104 e 17.712 linhas, quatro modos, três frequências internas (120/240/480 Hz), quatro fases iniciais e três respostas ao primeiro golpe. A pausa de impacto gerada pelo jogo é consumida em unidades inteiras fora de Simulate. Nenhum segundo comando cai dentro da pausa. Isso não valida a fila de entrada do dispositivo.

O primeiro golpe atinge aos 470 ms. O segundo alcança o alvo aos 939 ms de tempo ativo (470 + 104 + 92 + 273). Somar a pausa de 79 ms após parry, 38 após bloqueio ou 42 após dano produz os prazos de 1.018, 977 e 981 ms. A primeira guarda abre aos 390 ou 250 ms e solta aos 600 ms. O terceiro cenário começa sem defesa. O segundo comando mantém guarda até o contato. Adota-se como proposta resolver um impacto no fim do intervalo antes de aplicar o comando de mesmo instante. O vencimento da janela também é exclusivo. São convenções do ensaio.

PairClock testa 770 a 1.040 ms de 3 em 3 ms. PairFine varia ±20 unidades do relógio ao redor do impacto e das antecedências de 96 e 160 ms. Uma unidade vale 1/720 ms. A coluna press está em ms no primeiro arquivo e em unidades inteiras no segundo. Os limites finos foram escolhidos para expor arredondamentos.

|Modo|Erros frente ao contato nominal na grade de 3 ms|Erros na grade fina|Comandos instáveis nas duas grades|
|---|---:|---:|---:|
|0 Contador local e idade acumulada|112|2.972|14 e 123|
|1 Prazos de defesa absolutos|154|2.952|13 e 0|
|2 Prazos e cortes com margem de 7 unidades|24|1.656|0 e 12|
|3 Relógio inteiro para golpe e defesa|0|0|0 e 0|

O modo 1 elimina as divergências de defesa relativas ao instante observado, mas pode aceitar uma entrada depois do contato nominal. O modo 2 também tem casos estáveis e errados. PairClockAudit.cjs confere o tempo absoluto dos dois impactos no modo 3, a pausa, o resultado, a penalidade e a vida. Nenhum modo perdeu contatos. As 7.704 sequências do modo 3 validam a convenção neste caso controlado. Ainda falta separar o instante de abertura da colisão da entrada tardia na área do punho quando o alvo se desloca. Não extrapolar para todos os golpes.

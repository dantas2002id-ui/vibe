# Contato, defesa e decisão

Execução em Play Mode com DuelResearch.Run e RESEARCH PASS em Logs/ResearchPrecision.log. Apenas arena de editor. A hipótese é que permissividade espacial, instante do dano e seleção de ataques possam ser isolados antes de ajustar animações.

## Cautela

[Precision.csv](Precision.csv) compara sete floats consecutivos. Para limite 100, o intermediário ampliado vale 72,0000028610. Em 72 exatos, a condição original é falsa e as alternativas com conversão explícita, armazenamento por bits e produto cruzado são verdadeiras. Em 72,0000076294 todas são verdadeiras. O controle de 75% no limiar é verdadeiro. Fixando a postura do jogador em 74, a primeira amostra de estocada passa de 427 para 414. É uma fronteira numérica reproduzida neste editor. Confirmar no player antes de decidir a regra inclusiva. Essa diferença isolada dificilmente explica problemas de ritmo fora do limiar.

[GuardHistory.csv](GuardHistory.csv) cruza três históricos, quatro ângulos, sete intervalos, guarda e novo toque, 336 casos de UpdateDefense e Deflect. Com guarda mantida, novo toque frontal após defesa precisa ainda funciona no tick 16 e falha no 24. Após erro funciona no 12 e falha no 16. O primeiro tick tem idade zero. Entre 65 e 66 graus a guarda deixa de cobrir. Sem novo toque, manter guarda não equivale a renovar precisão. A matriz isola a regra e exclui pausa de impacto e reação de um jogador.

## Espada do Errante

[BladeArc.csv](BladeArc.csv) usa 361 alvos por golpe e frequência, 1,40–3,20 m em passos de 10 cm e ±90° em passos de 10°. Tick e Pose simulam um ataque livre. Comparamos o setor lógico com o segmento local 0,54–1,91 da arma e uma cápsula vertical hipotética de eixo entre 0,32 e 1,57 m. Distância combinada de referência 39 cm. Os pontos são posições iniciais. O avanço está incluído. Sem colisão com o inimigo real, interrupção ou reação.

[ArcSummary.csv](ArcSummary.csv) via pwsh -File Docs/TechnicalResearch/AnalyzeArc.ps1. A 120 Hz e 39 cm, cada linha abaixo usa a grade inteira. A última coluna usa somente contatos comuns.

|Golpe|Ambos|Só setor|Desses, contato fora da janela|Só lâmina|Mediana visual menos lógica em ms|
|---|---:|---:|---:|---:|---:|
|Leve 1|87|92|45|0|16,66|
|Leve 2|70|113|85|0|8,33|
|Leve 3|34|150|13|0|0|
|Forte|85|161|65|0|25|

No segundo golpe a temporização merece inspeção. No terceiro, 60 posições laterais aceitas pelo setor ficam fora do volume durante toda a animação. Mover apenas a janela não resolveria esses casos. Verificar a extensão frontal e o arco desenhado, preservar a legibilidade do finalizador. A mediana zero do terceiro esconde a cobertura pequena. As proporções da grade polar não estimam frequência em partidas. A análise inclui 60 e 240 Hz, raios 31 e 47 cm e frente até ±30°. Distâncias alternativas usam quatro casas decimais.

## Isshin

[Judgments.csv](Judgments.csv) via TraceJudgments.ps1. Para c5400, 100003040, em quadros a 60 Hz, recuo de guarda comum e precisa em unidades do parâmetro.

|Janela|Julgamento|Ataque|Recuos|Ações|
|---|---:|---:|---|---|
|106–118|730|54000730|5,4 / 5,4|11 / 11|
|136–148|731|54000731|5,4 / 5,4|0 / 11|
|212–232|733|54000733|0,45 / 0,50|0 / 2|
|212–232|941|54000941|0 / 0|0 / 0|

Só o julgamento 733 aumenta 11,11%. Há 500 e 1266,67 ms entre inícios distintos. Sobreposição não prova soma de impulsos nem dois impactos. Separar seleção de reação e recuo em testes próprios. Dos 78 eventos inspecionados, 66 têm vínculo direto. Sem comportamento exato ficam 50601 com 340, 341, 350 duas vezes, 351 duas vezes, 352, 353 e 360, 51000 com 161 duas vezes e 71100 com -1. Não atribuir de outra variante.

## Validação espacial independente

Executar node Docs/TechnicalResearch/FitArc.cjs para gerar [ArcValidation.csv](ArcValidation.csv). A metade da grade com soma par dos índices absolutos de distância e ângulo foi usada para ajuste a 120 Hz e 39 cm. Os 181 pontos restantes por golpe formam o teste. Mantivemos o setor original como requisito e adicionamos uma restrição sobre ângulo e distância iniciais, simétrica ou livre para cada lado. A busca exige pelo menos 95% de retenção no ajuste e minimiza casos só lógicos mais três vezes os contatos perdidos. São critérios experimentais. O primeiro empate segue a ordem dos laços.

|Ataque|Só setor original|Só setor simétrico|Só setor assimétrico|Contatos retidos assimétrico|Ângulos e alcance inicial|
|---|---:|---:|---:|---:|---|
|1|45|43|3|43/43|−90 a 0°, 250 cm|
|2|56|38|7|34/34|0 a 60°, 250 cm|
|3|76|3|3|17/17|±10°, 260 cm|
|4|80|36|7|42/43|−60 a 0°, 270 cm|

Resultado a 120 Hz e 39 cm. Os casos de setor sem contato caem de 257 para 20 com 136 de 137 contatos preservados. A 60 Hz a proposta deixa 26 casos e perde zero contatos, a 240 Hz deixa 18 e perde um. Nenhuma dessas amostras é uma luta independente. O finalizador é vertical em Assets/Swordplay.cs. Nos outros três a assimetria sugere que parte do arco atravessa o alvo durante a preparação. Cortar o lado inteiro tornaria a mira frágil perto do eixo. Antes de cogitar produção, testar varredura entre poses e comparar com janela deslocada em oponentes móveis.

## Catálogo de Dark Souls III

Executar pwsh -NoProfile -File Docs/TechnicalResearch/WeaponAudit.ps1 com o ambiente de Smithbox já preparado. [Weapons.csv](Weapons.csv) contém 291 linhas-base de EquipParamWeapon com ID a partir de 1000000 divisível por 10000. Esse filtro pode incluir itens indisponíveis e excluir variantes. Para cada ação 30000, 30010 e 34000 buscar a categoria especial e depois a comum se a primeira não contiver evento 1. Essa resolução é hipótese de análise. Linhas de saída representam eventos ou uma ausência por ação.

|Ação|Vínculo direto|Sem comportamento|Sem evento encontrado|
|---|---:|---:|---:|
|30000|195|168|19|
|30010|144|141|62|
|34000|168|168|46|

507 vínculos abrangem 169 registros de equipamento, 33 linhas de tempo distintas e 196 ataques únicos. A fórmula auxiliar 100000000 + 1000 × variação + julgamento reproduziu os 507 IDs e não recuperou os 477 ausentes. Evitar preencher lacunas com uma arma parecida. Formas com raio positivo nos índices de 0 a 15 registram raio, dois pontos de fixação e tipo. Raio não fornece alcance sem posição dos pontos.

Para 30000, os equipamentos 1020000 e 2010000 têm pausa 0,08 e custos 12 e 20. As janelas são 20–26 e 28–36 a 60 Hz. Ambos autorizam novo R1 quatro quadros após o fim, mas liberam movimento 18 e 28 quadros depois. Uma recuperação única para todas as saídas perderia essa diferença. Autorizações estáticas não medem a transição executada.

## Alvos em movimento

[Crossings.csv](Crossings.csv) e [CrossingSummary.csv](CrossingSummary.csv). A hipótese é que ligar as poses conserve mais contatos do que usar apenas o quadro atual. A referência usa o segmento da arma amostrado a 240 Hz dentro da janela semiaberta de Stats. Variamos profundidade de 1,55 a 2,75 m, deslocamento lateral de −80 a 80 cm no início da janela e velocidade constante em 0, ±2,5 e ±5 m/s. São 500 trajetórias repetidas em três cadências de observação da mesma animação. O alvo móvel não controla a mira nem causa reação. Os 100 controles parados incluem 41 contatos. Os 400 móveis incluem 175.

|Método a 60 Hz em movimento|Contatos comuns|Extras|Perdidos|
|---|---:|---:|---:|
|Setor|174|172|1|
|Setor filtrado pela posição inicial|67|33|108|
|Segmento no quadro atual|157|0|18|
|Extremos interpolados linearmente|175|0|0|
|Interpolação linear iniciada 50 ms antes|175|93|0|
|Base linear e direção esférica|175|0|0|

O filtro espacial não generalizou. Antecipar a abertura aumentou contatos fora da referência. A 30 Hz o teste pontual perde 55 e o linear perde um. No segundo golpe, z 2,45, x 0,40 e velocidade +5, a distância mínima real da amostra é 0,322196 m. A corda produz 0,390286 e a direção esférica 0,340070. Com raio 0,39 a diferença muda a decisão. Na versão esférica todos os controles e trajetórias coincidem na classificação. Os atrasos p95 são 29,17, 12,50 e 4,17 ms respectivamente a 30, 60 e 120 Hz. O instante registrado é o quadro de entrega.

A primeira verificação exigia atraso não negativo. Falhou uma vez no terceiro ataque a 30 Hz, z 2,15, x 0,40 e velocidade −2,5. A estimativa chegou a 366,67 ms e a referência a 370,83 ms. O teste agora admite antecipação de uma amostra de referência. O critério estrito continua violado nesse caso. Não antecipar parry ou dano a partir dessa estimativa sem validar a ordem dos eventos.

Tudo é reamostragem do mesmo movimento, com subpassos de 1/240 s e cápsula ideal. Próxima etapa é variar o relógio real de integração, rotação do atacante e parada por impacto. Não há autorização implícita para migrar o protótipo.

### Reprodução a partir da raiz Unity

1. Executar DuelResearch.Run no editor em lote e conferir RESEARCH PASS. Para os catálogos usar os scripts de leitura descritos acima somente se faltar a saída.
2. Executar pwsh -NoProfile -File Docs/TechnicalResearch/AnalyzeArc.ps1, node Docs/TechnicalResearch/FitArc.cjs e node Docs/TechnicalResearch/Crossings.cjs.
3. Executar pwsh -NoProfile -File Docs/TechnicalResearch/VerifyContact.ps1. CONTACT PASS verifica cardinalidades, unicidade, presença e tempo do contato angular, histórico frontal, limiar convertido e vínculo 733. As contagens são específicas desta revisão.

## Pausa, giro e deflexão

[ImpactClock.csv](ImpactClock.csv), [ClockSummary.csv](ClockSummary.csv). Integrações independentes com AdvanceDuel real e uma cópia experimental do laço que desconta da pausa o tempo restante do quadro. Quatro golpes, alvo atordoado a 1,95 m, giro de 0, 45 ou 90°, quatro fases do primeiro quadro e seis cadências. Os 288 pares mantiveram dano, ângulo e idade simulada do primeiro acerto. O teste isola a rotação durante o preparo. Não verifica a lâmina contra um esqueleto articulado.

|FPS|Pausa extra média original em ms|Máximo em ms|Retorno em quadro anterior com a variante por 48|
|---|---:|---:|---:|
|30|12,500|25,000|18|
|60|4,167|8,334|0|
|90|2,083|2,778|0|
|120, 144 e 240|0|0|0|

A pausa extra é o relógio externo menos a idade da ação na retomada menos a pausa nominal observada no controle. O laço atual consome pausa ao entrar e encerra quando o impacto cria outra pausa durante Simulate. A fração restante desaparece. A variante consome a fração imediatamente e deixa resíduo máximo de 0,001 ms nos CSV. O efeito pode alterar a fase interna mesmo nos casos que retomam no mesmo quadro renderizado.

[FlurryClock.csv](FlurryClock.csv) e [FlurryPairs.csv](FlurryPairs.csv). Sequência real de quatro ataques do troll em guarda mantida, com um toque sintético por golpe disparado quando a idade do ataque cruza o limiar de antecedência. Grade de 6 frequências × 4 fases × 6 políticas × 4 modos. Cada política tem 96 oportunidades por modo. A tabela conta deflexões precisas e divergências pareadas entre relógios.

|Antecedência desejada em ms|Quadro atual|Quadro corrigido|Passo atual|Passo corrigido|Divergências por quadro / passo|
|---|---:|---:|---:|---:|---:|
|Sem toque|0|0|0|0|0 / 0|
|20|90|88|96|96|8 / 0|
|80|96|96|96|96|0 / 0|
|145|96|96|96|96|0 / 0|
|160|96|96|93|93|0 / 0|
|175|25|25|0|0|6 / 0|

Todos os outros resultados foram bloqueios com vida integral. O total igual em 175 esconde seis inversões. Das 14 diferenças, 11 foram a 30 FPS, duas a 60 e uma a 90. Quando o estímulo é recalculado a cada passo, a troca de relógio deixa de alterar a classificação nesta matriz. Essa política conhece a idade do golpe e não representa um jogador. Não usar como assistência de defesa. A janela nominal é 160 ms. Um comando solicitado 175 ms antes pode ser amostrado tarde e entrar na janela. O próximo controle deve reproduzir os mesmos instantes externos de botão em todos os modos, incluindo pressão e soltura durante a pausa.

Após DuelResearch.Run, executar node Docs/TechnicalResearch/ClockAudit.cjs e node Docs/TechnicalResearch/FlurryAudit.cjs. O primeiro confere os pares e a conservação de tempo. O segundo verifica cardinalidade, ausência de duplicação, vida e classificações. Nenhuma alteração aplicada a AdvanceDuel, UpdateDefense ou ao jogo principal.

## Repetição por relógio externo

[ExternalDefense.csv](ExternalDefense.csv), [ExternalSummary.csv](ExternalSummary.csv) e [ExternalControls.csv](ExternalControls.csv). Executar node Docs/TechnicalResearch/ExternalAudit.cjs. O primeiro toque vai de 390 a 430 ms. O segundo dura 24 ms em 17 horários distintos, de 485 a 1030 ms. Seis cadências e quatro fases formam 408 casos por modo. Cada caso usa a mesma sequência do troll até o segundo contato.

|Tratamento|Deflexões no segundo contato|Dano de 11|Mudanças ante o anterior|
|---|---:|---:|---:|
|Relógio original e botões por quadro|219|189|—|
|Pausa descontada e botões por quadro|225|183|10|
|Pausa descontada e divisão nos eventos|225|183|24|

Os modos por quadro entregam ao começo do intervalo o que foi observado até o fim. A divisão simula até o evento antes de aplicá-lo. Nos casos de 920, 960, 990, 1000 e 1010 ms os três aceitam todas as 24 defesas. A 1030 ms aceitam 8, 6 e zero. Em 860 ms aceitam 9, 11 e 16. Os toques entre 485 e 560 ms expiram antes do segundo ataque. A coluna consumed mede o primeiro fechamento de quadro que encontrou a solicitação já consumida, com resolução limitada pelo quadro.

Dois controles removem o segundo comando. Um mantém as divisões temporais e o outro remove essas divisões. Todos os 408 pares receberam dano e o segundo impacto foi observado no mesmo quadro. O modo com segundo toque e divisão também marcou o mesmo quadro nesses 408 casos. Isso reduz o risco de atribuir um deslocamento de quadro à leitura da entrada, mas não exclui diferenças internas inferiores ao quadro. São eventos sintéticos, sem medição de latência de mouse ou tela. Antes de produção testar fila real e cadência irregular.

## Fila, duração e cancelamento

[QueueClock.csv](QueueClock.csv), [QueueSummary.csv](QueueSummary.csv), [QueueLatency.csv](QueueLatency.csv). Rodar node Docs/TechnicalResearch/QueueAudit.cjs. Ataque leve iniciado manualmente contra alvo atordoado a 1,95 m. Segundo comando em dez instantes, duração 20, 245, 255, 260, 265 ou 280 ms. Ritmos constantes de 120, 60, 30 Hz e ciclos de 10/30/15/25, 10/10/50/10 e 10/10/100/10 em unidades de 1/1200 s. Quatro fases. Limite de 60 ms de simulação por quadro como no controlador. No CSV at, startAt e clipped usam 6000 unidades por segundo. Uma execução preliminar com conversão errada foi descartada. O verificador exige que a entrega com duração conhecida ocorra entre o vencimento e o quadro seguinte e que o início nunca preceda a entrega.

|Modo por 1440 casos|Tipo divergente|Leve encadeado|Forte iniciado|Sem nova ação|p95 até iniciar forte em ms|
|---|---:|---:|---:|---:|---:|
|0 atual|331|803|387|250|158,33|
|1 pausa corrigida|331|797|405|238|150|
|2 duração conhecida e fila 180 ms|0|651|435|354|166,67|
|3 fila forte 220 ms|0|651|522|267|216,67|
|4 fila forte 260 ms|0|651|588|201|250|
|5 fila forte 330 ms|0|651|699|90|316,67|
|6 fila 330 ms limitada a 260 ms externos|0|651|540|249|233,33|

A partir do modo 2 o teste injeta a ação determinada pelo intervalo de tempo externo no primeiro quadro que inclui a soltura ou o limiar de 260 ms. O zero é consequência da construção. Isso mede a fila possível com duração conhecida, sem validar aquisição física do mouse. No modo 0, 130 dos 240 casos de exatamente 260 ms viraram leves. A matriz está concentrada na borda de classificação. Não extrapolar a taxa para partidas. Em 5 a espera máxima desde a entrega foi 416,67 ms, em 6 foi 258,33 ms. Mais ações iniciadas podem significar comandos antigos indesejados. A perda inclui pedidos feitos cedo demais para a recuperação atual.

[Cancel.csv](Cancel.csv) e [CancelSummary.csv](CancelSummary.csv) via node Docs/TechnicalResearch/CancelAudit.cjs. Segundo forte enfileirado em 380 ms com validade experimental de 330 ms. Nove atrasos de 0 a 200 ms para defesa mantida, esquiva ou ambas, seis cadências, quatro fases e quatro variantes. Quando o forte já iniciou a repetição termina e issued é negativo. Os números abaixo contam somente pedidos entregues antes do início. A ordem no mesmo quadro é forte, defesa, esquiva.

|Relógio e fila de esquiva|Defesas iniciadas|Esquivas iniciadas|Ambos, esquiva / guarda|
|---|---:|---:|---:|
|Atual 180 ms|178/178|165/178|165 / 13|
|Corrigido 180 ms|172/172|166/172|166 / 6|
|Corrigido 210 ms|172/172|172/172|172 / 0|
|Corrigido 240 ms|172/172|172/172|172 / 0|

Nenhum forte pendente sobreviveu ao cancelamento. As falhas de esquiva vêm depois da substituição do comando. Em 210 ms o p95 de espera foi 166,67 ms e o máximo 183,33. Não há ganho na amostra ao subir para 240. Proposta de comparação jogável com 210 ms apenas nessa transição. Não há teste de invulnerabilidade no início da esquiva nem validação subjetiva de peso. Não aplicar a outras transições automaticamente.
Atualização sobre 733. A guarda comum tem restrição para atributo 0. Comparação dos recuos condicionada ao atributo em [Guarda e variantes](../Experiments/GuardVariants.md).

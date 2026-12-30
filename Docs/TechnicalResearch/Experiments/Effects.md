# Efeitos e visibilidade de uma sequência

## Procedimento

No editor em lote, usar o comando de [Arena](Arena.md) com EffectResearch.Run e Logs/Effects.log. Conferir EFFECT PASS e executar node Docs/TechnicalResearch/EffectAudit.cjs. O ensaio usa a cópia ResearchArena, controlador real, primeiro e segundo golpes do troll e defesa mantida. Parry solicitado no tick 47 exceto em Block. Passos a 120 Hz. Em 27 instantes separados por 25 ms, do contato até 650 ms, oito combinações renderizadas sobre a mesma pose mais repetição sem efeitos. Seis cenários, 1458 imagens calculadas a 512 × 288. Sem intervenção no duelo principal.

Máscara 1 ativa as faíscas reais, 2 a faixa do punho atacante amostrada nos últimos 125 ms até o contato, 4 uma camada de bruma. A soma seleciona combinações. O rastro representa a mão do troll desarmado. A lâmina do herói é avaliada como alvo de leitura. O teste verifica vida dos dois, postura, idade dos golpes, contato e índice da sequência antes e depois de cada renderização. A nona captura não apresentou diferenças acima do limiar. Isto exclui interferência imediata da renderização na simulação compartilhada. Não é uma repetição de oito lutas livres.

Diferença se pelo menos um canal mudar 12 níveis em 255. Duas áreas de 32 × 32 centradas no punho e no ponto local 1,10 da arma. Contraste é o desvio de luma. Recuperação exige até 51 pixels alterados e variação relativa de contraste até 10% durante o restante da janela de 0 a 475 ms, com pelo menos três amostras estáveis. Medida perceptual indireta, não uma taxa de erros humanos. Os picos usam toda a sequência de 650 ms. O cronômetro da CPU inclui aquecimento e a GPU não foi medida.

## Comparação

|Cenário|Pico de tela com tudo|Perda máxima de contraste na mão|Recuperação mão / arma|
|---|---:|---:|---|
|[Bruma frontal](../ComparativeResults/EffectFrontSummary.csv)|13,01%|61,83%|Ambas pendentes|
|[Bruma atrás](../ComparativeResults/EffectBackSummary.csv)|5,19%|36,26%|Ambas pendentes|
|[Centro dos corpos](../ComparativeResults/EffectRootSummary.csv)|20,60%|23,29%|Pendente / 75 ms|
|[Mãos e espada](../ComparativeResults/EffectSummary.csv)|18,25%|0,05%|50 / 75 ms|
|[Câmera espelhada](../ComparativeResults/EffectLeftSummary.csv)|17,02%|4,59%|125 / 150 ms|
|[Bloqueio](../ComparativeResults/EffectBlockSummary.csv)|18,24%|0%|50 / 25 ms|

Front e Back usam escala e posição distintas para compensar distância. Root conserva a tentativa anterior de inverter o eixo vertical, além de não acompanhar as extremidades. Comparar o conjunto de intervenções, sem atribuir toda a melhora a uma variável. A primeira tentativa com material compartilhando dados incorretamente produziu um retângulo visível e foi descartada. A atual usa parâmetros por material e atenua a densidade em torno da projeção das duas mãos, lâmina e troncos. Conferir convenção de eixo em outros backends e ao variar a resolução. A área alterada de tela não mede por si só legibilidade. A bruma isolada nas três variantes finais não excedeu o limiar nas duas regiões.

Em parry, os contatos ocorreram nos ticks 57 e 123, com postura do herói indo a 3,8 e 23,8 e postura inimiga a 16,6. No bloqueio foram 57 e 120, com 20 e 40 de postura do jogador e zero do chefe. Vida do jogador permaneceu em 100. O intervalo menor no bloqueio é compatível com a pausa mais curta. Falta validar oclusão real por máscaras de objeto, rastro da espada, magias e movimento de câmera. Nenhum efeito foi promovido ao jogo.

|Frontal|Atenuação localizada|
|---|---|
|![Frente](../ComparativeResults/Frames/EffectFront0_7.png)|![Ajuste](../ComparativeResults/Frames/Effect0_7.png)|

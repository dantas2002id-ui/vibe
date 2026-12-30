# 21 · Dark Souls III | da intenção ao apoio
Complementa [02](02_DarkSouls3_Movement.md). Build 10167187. O · Sem cronometragem direta da execução comercial. Números de R1 são resultados externos de reconstrução. Nenhuma distância de clipe é garantia da distância final no cenário.

## Cadeia de evidências
D · MoveSpeedLevel, MoveDirection, RollingAngle, CsHkCharacterProxy e hknpCharacterProxy coexistem com geradores de clipe, transição, referência animada e IK em DarkSoulsIII.exe. E · MoveParam.xml do Smithbox separa quatro direções para walk, dash e escape, superDash, giros grandes e limites turnNoAnimAngle, turn45Angle, turn90Angle e turnWaitNoAnimAngle. A existência das colunas não identifica a linha do jogador. O nome dash de uma coluna tampouco garante que seja o sprint no controle.
E · R1 descreve intenção filtrada, seleção de animação, deslocamento relativo da raiz, rotação para mundo e solução cinemática. Em R1 a subida do nível é linear a 3 ou 4,5 por segundo e a descida a 3. É um escalar de seleção, não aceleração em m/s². O mapeamento analógico inicial segue desconhecido. O manual D1 estabelece caminhada, corrida e sprint para o jogador.

|R1, referência externa|Duração do clipe|Velocidade da raiz|Distância nominal calculada|
|---|---:|---:|---:|
|Andar|1,33 s|1,50 m/s|2,00 m|
|Correr|0,73–0,80 s|3,7–4,0 m/s|2,70–3,20 m|
|Sprint frontal|0,57–0,67 s|6,04 m/s|3,44–4,05 m|
|Giro local|0,67–0,73 s|90° ou 180° por clipe|não aplicável|

I · Os intervalos multiplicam extremos, sem supor pareamento entre clipes. A passagem de corrida para sprint eleva tanto a cadência como o deslocamento por ciclo. Acelerar a reprodução de uma corrida de passo curto tende a aumentar a frequência sem dar projeção ao corpo. Comparar em comprimentos de perna por ciclo antes de converter unidades.

## Mudanças de direção e mira
E · R1 relata seleção direcional travada, liberação angular durante sprint e mistura de direções na esquiva. Distingue parada imediata com nível baixo, freada direcional e uma saída de sprint que admite giro de retorno quando a direção ultrapassa 90°. Não generalizar a ausência de mistura bidimensional a todas as ações.
D-C · Em Duel.Update a soma WASD é normalizada. Mesmo uma direção única aciona a velocidade-alvo completa. Turn permite 1.050°/s ao herói, 430°/s ao inimigo. Uma inversão livre a essa taxa leva no mínimo 171 ms se não houver Face instantâneo. A velocidade atravessa zero em cerca de 63 ms na inversão frontal de 4,6. Nesse instante a rotação uniforme teria percorrido apenas cerca de 66°. Ao iniciar um ataque, Face pode realinhar o corpo imediatamente.
I · O intervalo entre pés já invertidos e tronco ainda a girar pode gerar deslizamento. Em lock a divergência intencional entre mirada e passada é desejável. Avaliar pela trajetória do pé plantado e direção da bacia, nunca apenas pelo alinhamento do peito.
P · Separar os testes de giro em repouso, freada após sprint, curva em movimento e órbita. Marcar pé em apoio, passo de captura, transferência pélvica, recuperação dos braços. Se a câmera gira sem comando lateral, medir a direção em mundo congelada no instante da intenção e a que resulta da câmera atual. Uma curva em tela não prova desvio da raiz.

## Rolagem, por camadas
E · R1 publica deslocamentos leves, médios e pesados de 5,07 / 4,45 / 3,31 m na reconstrução. Razões 1,14 / 1 / 0,74. R3 apresenta o seguinte quadro em 60 Hz. Mantidos os limites publicados, sem converter extremo inclusivo em certeza de um quadro adicional.

|Tipo|I-frames normais|Com anel|Resistência indicada|Cancelamento da rolada|
|---|---|---|---|---|
|Leve|0–26|0–32|sem indicação|42|
|Média|0–26|0–32|24–40|42|
|Pesada|0–24|0–30|24–50|56|

**Divergência aberta.** R1 rotula 0–0,533 s como invulnerabilidade na média. R3 dá aproximadamente 0,433 s sem anel e 0,533 s com Carthus Bloodring. Coincidência numérica não prova equipamento na análise de R1. Uma flag ativa e a aceitação do dano podem ainda ter critérios diferentes. O cancelamento por analógico em 0,733 s de R1 e o quadro 42 de R3 não são necessariamente a mesma saída. Não fazer média.
P · Fixar versão, carga, ausência de buffs, direção, arma inimiga e terreno. Cruzar com/sem anel, leve/média/pesada e aproximação frontal/lateral. Deslocar o instante relativo do impacto em torno de 400, 433, 467, 500 e 533 ms. Só contar tentativa com interseção espacial demonstrável. Medir HP, reação, primeira troca de direção e segundo roll separadamente. Uma falha por sair do alcance não conta como imunidade.

## D-C · derivação da curva de Cinza
Em Assets/Duel.cs, u = limitar(t/0,49), x = u(1,45 − 0,45u). Distância = 2,88x²(3 − 2x). Derivada no interior = 2,88 × 6x(1−x)(1,45−0,90u)/0,49. Valores sem colisão, recuo, separação nem Walk.

|Tempo s|Distância|Velocidade instantânea|Evento|
|---:|---:|---:|---|
|0,040|0,106|4,95|abre proteção|
|0,160|1,120|9,97|aproximação ao pico|
|0,245|1,918|8,37|metade do tempo, dois terços do percurso|
|0,320|2,446|5,62|fecha proteção e admite Walk|
|0,400|2,772|2,59|controle parcial|
|0,480|2,879|0,23|alvo de Walk pleno|
|0,490|2,880|0|fim da curva|

Aos 320 ms ainda restam 0,434 unidades da curva. Walk volta com Ease em 160 ms e desloca a mesma posição que Tick. Com direção contrária o vetor pode inverter antes do fim. Stride.ShoulderRoll usa fase pela curva, portanto a pose e a translação efetiva podem divergir. Com entrada constante e sem limite de aceleração, a área do alvo de Walk entre 0,32 e 0,49 é 4,6 × (0,16/2 + 0,01) = 0,414. Estimativa contínua, não medida. StartMove(Idle) conserva a velocidade.
P · Comparar neutro, mesma direção, lateral e retorno. Guardar separadamente avanço da curva, entrada livre, correção de colisão e deslocamento do contato dorsal. O primeiro quadro apoiado deve permanecer próximo do mesmo ponto da superfície enquanto houver compressão. Se a deriva surgir apenas ao segurar movimento, investigar a soma antes de refazer a pose.

## Terreno e contato
E · R1 atribui a translação a um proxy cinemático com varredura e deslizamento. O autor testa outro solver. Os dados do estudo sobre inclinação máxima, dimensões e pousos não validam um CharacterController com iguais valores. D · Marcadores de IK não confirmam travamento da sola. D1 trata escada de mão como interação própria.
P · Distinguir escadaria caminhável, escada vertical, borda e rampa. Em subida medir distância ao longo da superfície e projeção horizontal. Em descida medir duração sem apoio e alcance da perna. Em parede oblíqua separar erro tangencial de penetração normal. Ajuste da pelve só depois de resolver a raiz. Testar os dois pés com a câmera fixa e com lock, pois um erro de oclusão pode parecer perda de apoio.

[Índice](00_ResearchIndex.md) · [Evidência estática](20_Phase1Evidence.md) · [Fontes da rodada](25_Phase1Sources.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

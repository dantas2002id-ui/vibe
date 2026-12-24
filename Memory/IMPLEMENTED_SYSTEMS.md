# Sistemas implementados

Em SampleScene, pressione Play. WASD desloca a 4,6 m/s. Tab alterna mira travada e giro horizontal pelo mouse. Espaço custa 25 e rola 2,88 m em terreno livre, com proteção de 0,04 até antes de 0,32 s. Sem direção, recua. Clique esquerdo para leve e segure por 0,26 s para forte. Custam 18 e 34 e causam 22 e 43 no primeiro golpe. R reinicia.

Duel.cs usa distância e cone de frente, sem depender de colisores. Cada golpe só pode causar dano uma vez. Preparação, janela ativa e recuperação em segundos para leve (0,16 / 0,13 / 0,21), pesado (0,44 / 0,15 / 0,44), corte da Sentinela (0,82 / 0,16 / 0,83) e estocada (0,53 / 0,16 / 0,61). A Sentinela usa corte de 28, estocada de 20, investida de 32 e rajada de quatro golpes de 11, 11, 11 e 19. Cada pulso acerta uma vez. Dano recebido interrompe o jogador e limpa o comando pendente. Última ação aguarda até 0,18 s de simulação. Impacto pausa por 42 ou 77 ms. Losango indica alvo travado. A Sentinela sinaliza ataques só pela pose. A espada mantém o material original.

Combo com três cliques esquerdos. Cada golpe custa 18 e causa 22, 22 e 36 de dano respectivamente. A fila mantém o próximo leve por 0,33 s durante os dois primeiros golpes. Com resistência suficiente, o próximo ataque começa após 75 ms de recuperação. Sem comando, a recuperação é completa. Há 0,34 s após recuperar para continuar. Dano recebido, ataque pesado ou esquiva interrompem a sequência. A câmera se afasta lateralmente em curta distância com mira travada.
Q lança dardo a 13 m/s após 0,19 s, custa 16 de resistência, causa 18 e reduz pela metade a velocidade de aproximação por 1,8 s. Recarga de 2,4 s. E dispara raio vermelho após 0,32 s, custa 28, causa 32 e empurra. Recarga de 4 s. Mira travada aponta ao alvo no disparo. Dano interrompe preparação sem reembolsar resistência. A câmera amortece giro, posição e enquadramento separadamente durante a esquiva.
Mata das Brumas é o estudo visual atual em SampleScene. Clareira de 7,1 m de raio com vegetação decorativa, vaga-lumes e névoa. O limite radial do duelo permanece.

A esquiva usa a direção de deslocamento sem girar a raiz. Ataques preservam parte do embalo nos primeiros 130 ms e permitem um passo no fim da recuperação.

Rolada desacelera ao longo de 0,49 s e retoma passos aos 0,32 s com direção mantida. Botão direito defende pela frente sem gastar resistência. A pressão de bloqueios, ataques e magias preenche a postura. Quanto menor a vida, mais lenta a recuperação. A guarda acelera a recuperação após pausa. Parry inicial de 0,16 s. Tentativas repetidas sem sucesso em 0,5 s encurtam a janela. Acertos restauram a janela, acumulam postura nos dois lados e protegem o jogador de quebra naquele impacto.

Postura máxima de 100 para jogador e chefe, 52 para o soldado de treino. Quebra do inimigo permite execução com clique esquerdo a até 3,25 m por 1,85 s. Quebra do jogador dura 0,84 s com recuperação via rolada a partir de 0,4 s. F2 reinicia o duelo alternando entre chefe e soldado. Barra do chefe no topo, do jogador embaixo e barras do soldado sobre a cabeça.
Sentinela com 360 HP e soldado com 164 HP. A recuperação de postura em vida cheia é de 11,2/s em repouso e 23,2/s em guarda após a pausa. Oponentes avaliam uma vez por ação se defendem golpes frontais, tentam parry ou saem da trajetória de uma magia. Parry inimigo causa 24 de postura e interrompe o combo. A mira mágica fixa o ponto na preparação. Gelo ativo impede o passo lateral.
Inimigos planejam pausas e guardas antes do próximo ataque, circulam e podem cobrir o começo da preparação e parte da recuperação. A fase de acerto deixa abertura. A reação a uma animação varia no tempo e não interrompe ataques já assumidos. O parry inimigo tem janela própria, sem sincronização exata com o acerto do jogador.
A Sentinela escolhe golpes por distância, postura de ambos e último golpe. Pressiona a partir de 75% de postura do jogador, poupando-se quando a própria postura chega a 72%. Na quebra do jogador inicia execução com impacto único em 0,705 s por 80% da vida máxima, restrita ao alcance e à direção inicial. A recuperação por rolada continua disponível a partir de 0,4 s com 25 de resistência. O soldado não executa.
Execução do jogador com avanço, estocada aos 0,38 s e retirada da lâmina. Sentinela mantém impacto em 0,705 s e 80% da vida máxima. Acerto de execução aplica pausa de 137 ms, faíscas e detritos. A queda letal precede a tela final. Sentinela lembra lançamentos confirmados de Q ou E nos últimos 9 s. Com dois ou três aumenta progressivamente a tentativa de esquiva, a velocidade de aproximação e a preferência por investida. O gelo ainda impede o desvio e reduz o avanço.

## 2026-12-24 — Mata das Brumas
Cena 3D renderizada a 360 linhas com filtro Point. Texturas procedurais de musgo, pedra molhada, casca e metal. Errante de capa azul-petróleo bordada e Sentinela de elmo com chifres. Captura frontal em Assets/DuelChecks.cs.

## HUD da Mata das Brumas
Barras de vida e fôlego junto ao brasão, postura do chefe acima e do jogador abaixo. Selos de gelo e raio com tempo restante. F1 alterna lista de controles sem pausar a partida.

Movimentação articulada com transferência de peso, flexão da passada, contrapeso da mão livre e poses distintas de gelo e raio. Os feitiços partem da mão esquerda, com compensação lateral na mira livre.

Empunhadura de duas mãos com giro da lâmina, cortes diagonais alternados, golpe vertical e estocada. A mão esquerda se libera nas magias e na esquiva. O dano mantém a regra de distância, direção e janela temporal.

Errante sem armadura, cabelo em mechas, cicatriz, camisa, colete, faixa e botas. A corrida desacopla o braço esquerdo da espada. Tronco e quadril giram em oposição na passada.
Errante com malha flexível nos cotovelos, ombros e joelhos, mandíbula e maçãs do rosto remodeladas e detalhes faciais pixelados aderentes à pele.
Trilha do Vale em F3 ou Trilha.cmd. WASD anda, Shift esquerdo corre, mouse gira a câmera, Espaço rola e F salta. R reinicia. F3 ou Esc retorna a um duelo reiniciado. Salto exclusivo da trilha.
Rolagem com entrada pelo ombro e apoio no plano do piso. Corrida com avanço do quadril, inclinação do peito e recuperação do calcanhar. Alcance e invulnerabilidade preservados.
Corrida com balanço longitudinal dos cotovelos e ombros mais baixos. Flexão do pescoço e da cabeça em pivôs encadeados na rolada.
Errante com gola seguindo o peito, pele sombreada em paleta comum no rosto, tórax, pescoço e mãos, cotovelos com compressão interna, punhos afunilados e dedos modelados.

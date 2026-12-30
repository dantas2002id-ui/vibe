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

Stone.shader aplica trama ao linho, pespontos e desgaste ao colete, textura à faixa e às botas, cota de malha com elos alternados e filetes de latão em aço azulado. O peitoral recebe o motivo da lança da capa. Sentinela e soldado usam quadril, elmo, ombreiras e grevas articulados.
Sentinela e soldado transferem o peso sobre a perna de apoio. No avanço do Sentinela, a perna de trás impulsiona o corpo e a da frente recebe o peso. Janela de acerto e dano preservados.

Troll da Mata como chefe de teste, pele oliva com manchas, presas, orelhas pontudas, calção de couro e pés descalços. A pose articula o corpo com os mesmos tempos de caminhada, avanço, defesa e golpes. A guarda se abre a curta distância e o troll recolhe os braços para limitar a sobreposição com o jogador.

Troll desarmado com esmagamento em área, soco com passada, sequência de quatro golpes alternados com gancho e martelada final, investida e execução com ambas as mãos. Bloqueios usam os antebraços. O golpe pesado levanta detritos mesmo se o jogador evitar o dano. O troll encurta as pausas quando sua postura permite.
A execução do troll usa impulso do pé direito, passada com o esquerdo e transferência de peso antes de esmagar. As mãos partem da pose anterior e o cotovelo acompanha o recuo do golpe. Os dois pulsos rápidos do combo têm 0,273 s de preparo e a martelada final tem 0,356 s.
Estudo realista selecionável por F4 com materiais de couro, linho, pedra e casca, fisionomia esculpida, cabelo em mechas, fogo animado e luz de conjuração.

Assets/CharacterLab/Lab.unity contém manequim MPFB, Animator, IK nativo e câmera próprios. Ver Docs/DevelopmentEnvironment/CharacterPipeline.md.

FieldLab é um ensaio distinto de CharacterLab. Ver CharacterModeling.md, CharacterAnatomy.md, CharacterMaterials.md e CharacterValidation.md. O protagonista de combate e o troll permanecem como estavam.

Arena experimental disponível em Assets/Scenes/ResearchArena.unity. Cenários pelas teclas 7, 8 e 9.

Arena experimental de contato acessível por DuelResearch.Run. Resultados e reprodução em Docs/TechnicalResearch/ComparativeResults/Contact.md.

Ensaio jogável de recuperação na ResearchArena, teclas 4/5/6, Espaço e 0. 1098 ensaios, RESEARCH PASS, CONTACT PASS e ARENA PASS. Instruções em Docs/TechnicalResearch/Experiments/Arena.md. Pendente julgamento humano. Próximo passo técnico é quantificar apoio e deslize do FieldLab.

FieldLab em duplicata com rota real e balanço. Resultados em Docs/TechnicalResearch/Experiments/Support.md. Pouso melhorou. Pico de joelho a 120 Hz e distância entre superfícies continuam pendentes. Sem migração. Segue estudo de material.

Cena Surface isolada e aprovada, 288 amostras e 12 capturas. Resultados em Docs/TechnicalResearch/Experiments/Surface.md. GPU não medida. Próxima tarefa é inverter a ordem das capturas e testar VFX em movimento.

Efeitos na arena concluídos em seis cenários. EFFECT PASS e auditoria de 1458 renderizações em Docs/TechnicalResearch/Experiments/Effects.md. Próximo estudo de V Rising, sem ativar progressão.

AbilityLab isolado, ABILITY PASS 34. Resultados em Docs/TechnicalResearch/Experiments/Abilities.md. Sem pacote ECS ou progressão real. Próximo estudo de relações espaciais de Skyrim.

Skyrim e capela experimental em Docs/TechnicalResearch/Experiments/World.md. CROSSING PASS, 201 posições e áudio sintético medido. Próximo estudo Hades II e contrato futuro de diálogos.

FieldLab em Assets/FieldLab e Assets/Editor/FieldSlip.cs. Docs/TechnicalResearch/Experiments/Flex.md registra arco de giro, alvo de mão livre e separação de solas e botas a 30, 60 e 120 Hz nos dois sentidos. VerifyCurrent.ps1 passou com os seis ensaios. A instrumentação seguinte detectou alcance excedido na inversão lateral. Continuar por AimAudit.cjs. Nada migrado para o jogo.

Menu de editor Cinza → Comparar movimento com controle, ajuste e lado oposto. Foco nos pés, velocidade de 25%, pausa e avanço de quadro. A prévia é um trajeto prescrito. Não substitui controle de jogo. Procedimento em Docs/TechnicalResearch/Experiments/Flex.md.
Trilha livre em Cinza → Comparar movimento e comparação de parry por teclas 1, 2 e 3 na ResearchArena. Ver Docs/TechnicalResearch/Experiments/FieldFree.md e Protection.md. Tabelas de alcance, piso, defesa e parry conferidas. Não houve alteração do duelo principal. Pendente comprovação humana dos controles.
Instrumentação de perseguição e comparação de primeira intenção no editor. Proposta 7 permanece experimental. Ver Docs/TechnicalResearch/Experiments/Pursuit.md.

ResearchArena executa duelos automatizados com cinco trajetórias e ensaio sincronizado por terceira magia. Instrumentação exclusiva de editor em ResearchEncounters. Ver Docs/TechnicalResearch/Experiments/Encounters.md.

FieldLab compara terreno, controle livre e rota com meias-voltas. Comandos, variantes e métricas em Docs/TechnicalResearch/Experiments/Support.md e Alternate.md. DuelResearch.Boundary reproduz eventos de expiração por passo.

FieldReview oferece quatro prévias e exploração com ajuste do quadril. FieldSeries automatiza sessões isoladas. DuelResearch inclui Cadence, StrikeClock, Fringe, Onset, MovingContact, Bounds, RampContact e Micro somente no editor.

### 2026-12-29 — Trajetória e defesa no editor

Assets/ResearchVariable.cs e Assets/ResearchDeadline.cs acionados por DuelResearch, com sondas condicionais em Duel e Defense. Quatro contatos extras em uma soltura e três parries tardios no controle. Prazo absoluto acertou 832/832 testes de pressão única. Ver Docs/TechnicalResearch/Experiments/Variable.md. Falta validar repetição, interrupção e consumo. Sem integração.

- Ensaios de editor para defesa repetida, corrida lateral, giro e separação das botas. Métodos e comandos em Docs/TechnicalResearch/Experiments/Switchback.md e Variable.md.

- DuelResearch.PairClock e PairFine simulam dois socos com pausa. Retreat, Rim e Space medem recuo parcial e influência da borda. Apenas no editor.

- FieldSlip grava geometria somente nos intervalos de interesse de séries específicas. MeshCheckAudit.cjs e BootReport.cjs separam cruzamentos em poses e interpolações. EdgeOnly testa regra 17 perto do limite do duelo.

- Cinza → Comparar movimento inclui E e F, controle livre e pausas adicionais. E é Reserve e F é Budget em zigue-zague.

- Ensaio de editor -cinzaKneePhase com dados separados por rota, variante e frequência. Ver Docs/Relatorio-Retomada.md.

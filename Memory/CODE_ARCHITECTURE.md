# Mapa do código

Assets/Scenes/SampleScene.unity entra pelo bootstrap Sanctuary.Launch em Assets/Duel.cs. Sanctuary é uma classe parcial. Duel controla posições, câmera, estados e dano. Assets/Sanctuary.cs gera cenário e modelos sem prefabs. Assets/Display.cs exibe o RenderTexture e HUD e contém o teste opcional -cinzaTest. Assets/Resources/Stone.shader aplica iluminação em faixas. Assets/Editor/CinzaBuild.cs gera Build/Cinza.exe. Versões em ProjectSettings/ProjectVersion.txt e Packages/manifest.json.
Assets/Motion.cs controla poses, capa e faíscas reutilizáveis. Assets/Duel.cs simula passos de até 1/120 s. O teste -cinzaTest passou para Assets/DuelChecks.cs.
Assets/ShoulderCamera.cs controla a direção da vista, o acompanhamento e a ocultação de cenário. Duel.cs mantém o estado do combo. Motion.cs diferencia as poses e os efeitos do terceiro golpe.
Assets/Magic.cs gerencia efeitos reutilizáveis, disparo, impacto e recargas. Assets/Duel.cs integra as magias na fila e simulação. Assets/Display.cs mostra recargas. Assets/ShoulderCamera.cs mantém velocidades de amortecimento independentes.
Assets/Grove.cs substitui a construção do claustro em Stage. Agrupa blocos em malhas com cores por vértice, mantendo árvores próximas separadas para ocultação pela câmera. Assets/Resources/Grove.shader calcula manchas de luz, solo e névoa.
Assets/Duel.cs separa AdvanceDuel (pausa e subpassos) da leitura de entrada. Fighter armazena direção da rolagem e pose anterior para interpolação em Assets/Motion.cs. Assets/DuelChecks.cs usa o mesmo AdvanceDuel para testes de cadência.
Assets/Defense.cs interpreta toque ou pressão prolongada, controla guarda e resolve Deflect antes de aplicar dano em Duel.cs. Assets/Motion.cs mistura rolada e passada.
Assets/Posture.cs controla limites, pressão, recuperação e padrão de ataques. Assets/Duel.cs resolve pulsos, avanço e execução. Assets/Defense.cs aplica parry e bloqueio. Assets/Display.cs escolhe o posicionamento por tipo de duelo. Assets/Motion.cs define as poses.
Assets/EnemyReactions.cs seleciona reações, controla a duração da defesa e deslocamento lateral. Assets/Duel.cs agenda a avaliação e resolve contato. Assets/Magic.cs testa acerto na posição atual usando direção definida pelo ponto inicial. Assets/Posture.cs centraliza EnemyLife e EnemyHealthRatio para Assets/Display.cs.
Assets/EnemyReactions.cs concentra plano de pausa, passo lateral, guarda e janela de parry. Assets/Sparring.cs com -sparring conduz duelos automatizados pelo mesmo AdvanceDuel e depois um duelo em tempo real. Assets/DuelChecks.cs com -cinzaTest cobre regressões separadamente.
Assets/BossTactics.cs mantém uma escolha de aproximação por até 0,58 s, seleciona o golpe e resolve a execução. Assets/Posture.cs dispara TryPunish ao quebrar a postura do jogador. Assets/Motion.cs anima o golpe e Assets/ShoulderCamera.cs ajusta o enquadramento.
Assets/ExecutionMotion.cs anima impacto e queda após encerrar simulação. Assets/Motion.cs e ShoulderCamera.cs controlam poses e enquadramento. Assets/SpellAwareness.cs recebe lançamentos em Magic.cs, com expiração em Duel.cs. BossTactics.cs e EnemyReactions.cs usam MagePressure.

## 2026-12-24 — Arte da arena
Assets/Knight.cs constrói as peças de armadura e a capa. Assets/Motion.cs posiciona os segmentos conforme as poses. Assets/Chapel.cs complementa Assets/Grove.cs com ruínas e braseiros. Assets/Duel.cs envia as posições dos combatentes ao material do chão. Assets/Resources/Grove.shader trata superfícies, sombra de contato e névoa. Assets/Resources/Stone.shader trata metais e tecidos.

## Ferramentas externas
Tools/game-dev.cmd resolve a instalação portátil em ../.tools/cinza. Tools/Test-Toolkit.ps1 valida o ambiente sem depender do Editor. Ver Memory/TOOLKIT.md.

Assets/Display.cs cria texturas de 33×33 para os três selos e desenha a interface via OnGUI em Repaint. Assets/Duel.cs trata F1 e libera texturas e fonte.

Assets/Motion.cs calcula os apoios no espaço da raiz e converte para o corpo. Assets/Knight.cs usa Palm de Assets/Magic.cs para guiar o braço livre. Assets/DemoRecorder.cs ativa somente com -cinzaVideo e usa comandos simulados, seguido por PracticeInput. Grava 690 quadros em Temp/Film a 30 Hz para codificação externa.

Assets/Swordplay.cs calcula arco de ataque, contrapeso e alcance das duas mãos. Assets/Motion.cs mistura poses pelo centro da pega. Assets/Knight.cs posiciona manoplas e resolve cotovelos. Assets/DuelChecks.cs mede alinhamento e distância. Para reprodução lateral usar -cinzaVideo -sword.

Assets/Wanderer.cs gera o protagonista e articula cabeça, clavículas, faixa, bacia e pernas. Assets/Knight.cs preserva o modelo dos inimigos e compartilha a espada. Assets/Swordplay.cs usa posição dinâmica dos ombros. Assets/DemoRecorder.cs aceita -cinzaVideo -errante.
Assets/LimbSkin.cs atualiza as seções das mangas, antebraços e calças com os pontos articulares do Errante. Assets/Wanderer.cs gera o rosto e Assets/Resources/Stone.shader usa o acabamento 7 para os traços faciais.
Assets/Trail.cs cria o cenário sob demanda, alterna a arena e controla deslocamento e câmera fora do limite do duelo. Assets/Motion.cs e Assets/Knight.cs aplicam poses de trilha. Assets/Resources/Grove.shader texturiza a estrada. Para filmar usar -cinzaVideo -trilha.
Assets/Stride.cs gera a malha do colete, aplica rotação parcial da bacia, calcula a passada rápida e ajusta a altura de rolagem pelos vértices de apoio, incluindo os membros de Assets/LimbSkin.cs.
Assets/Wanderer.cs liga a cabeça ao pescoço articulado. Assets/Knight.cs interpola direções de braço e antebraço para a corrida livre. Assets/Trail.cs mede o arco dos cotovelos e a elevação das clavículas.
Assets/Anatomy.cs constrói a gola e a malha cervical em espaço do tronco. FlexWaist chama FitNeck após Spine. As bordas usam a última seção das costelas e a primeira da mandíbula. RollSupport lê o mesmo vetor deformado.

Motion.Pose chama Spine para os dois lutadores antes de FitGrip. A posição calculada das clavículas orienta a empunhadura e as ombreiras. Leg compartilha a solução do joelho entre calça e greva. PivotPlate gira peças em torno da junta sem mover a raiz do lutador. DemoRecorder aceita -cinzaVideo -wardrobe para gravar materiais e passadas.
Stride.ArmorStep sincroniza as fases da passada com o avanço angular de Walk e usa RollSole para girar no calcanhar e na ponta da bota. RushDistance fornece a curva de avanço. SwordStrike controla carga, impulso e absorção do peso. RushFoot usa o deslocamento efetivo desde o ponto de apoio rushLanding, calculado na simulação aos 0,65 s. DemoRecorder aceita -cinzaVideo -footwork.

Assets/Troll.cs usa os pontos de articulação do chefe e posiciona o rosto com o giro cervical. Assets/TrollSkin.cs combina volumes afunilados por união suave e extrai uma superfície com Surface Nets em coordenadas do tronco. A malha usa buffers reaproveitados. LateUpdate atualiza o troll apenas no duelo de chefe. F2 alterna os renderizadores do troll e do soldado.

Assets/Brawl.cs separa as poses e os alcances do troll dos ataques armados. BrawlTiming mantém os estados da IA. BrawlPose define alvos dos punhos e postura do tronco. BrawlArm resolve os dois cotovelos. CarrySwing conserva a posição das mãos entre pulsos. FistContact consulta a pose na janela ativa. Tick resolve uma ocorrência de dano por pulso. O soldado recupera a espada ao alternar com F2.
StartMove guarda as posições anteriores dos dois punhos e pés no espaço da raiz e a orientação dos punhos. BrawlPose interpola a preparação, a guarda e a troca de braço. PunishFoot usa a distância escolhida na quebra de postura, o deslocamento realizado e os apoios alternados. CheckContinuity mede a transição das mãos e a aterrissagem.
Study.cs alterna os estilos e constrói a cabeça. Atmosphere.cs gerencia efeitos e luz das magias. Resources/LightingStudy.hlsl e SurfaceStudy.hlsl aplicam os materiais de Portrait.png e Materials.png. Embers.shader desenha brilho, chamas e feixe.

Tools/CharacterLab/Build.py gera FBX. Assets/Editor/LabSetup.cs cria o laboratório e LabCheck.cs testa em Play Mode. Assets/Duel.cs exclui a cena de laboratório da inicialização automática apenas no editor.

Tools/CharacterLab/Field.py chama Anatomy.py. Assets/Editor/FieldSetup.cs cria Assets/FieldLab/Field.unity. FieldMotion.cs dirige o percurso. Assets/Editor/FieldCheck.cs testa no editor. Ver CharacterRigging.md, AnimationArchitecture.md e ProceduralAnimation.md.

Assets/ResearchArena.cs adiciona cenários de teste ao Sanctuary somente no editor. Assets/Editor/DuelResearch.cs coordena Play Mode. Protocolo em Docs/TechnicalResearch/Experiments/Arena.md.

Assets/ResearchBlade.cs integra a classe parcial Sanctuary apenas em editor. MeasureDuel chama MeasureBladeArc e mede alvos virtuais sem aplicar dano. Docs/TechnicalResearch/Crossings.cjs agrega as linhas por cadência e movimento.

Assets/ResearchRecovery.cs compartilha o controlador da comparação jogável e da grade automática apenas no editor. O componente ResearchArena assume o Update durante a medição e libera o controle em 0, 7–9 ou OnDisable.

Assets/Editor/FieldSlip.cs mede o FieldLab. Assets/FieldLab/FieldPlan.cs fornece variantes opcionais em editor e lê a trajetória produzida por Assets/ResearchRoute.cs na arena. Dados em Docs/TechnicalResearch/ComparativeResults.

MaterialLab/Surface em Assets é uma cópia isolada da cena Field. SurfaceLab aplica materiais em memória. Assets/Editor/SurfaceStudyCheck.cs verifica isolamento e coleta medições. Assets/Duel.cs exclui a cena somente em UNITY_EDITOR.

Assets/Editor/EffectResearch.cs chama Assets/ResearchEffects.cs na arena de editor. Afterglow.shader contém rastro e bruma. EffectAudit.cjs confere pares e recuperação.

Assets/Editor/AbilityLab usa ficha JSON, modificadores, estoque, ação, alvo e projétil separados. Execução somente em editor.

Assets/CrossingLab.cs conduz a cena CrossingLab em editor, usa a floresta do Cinza com Sanctuary desativado após criação. CrossingCheck mede luz e sinal sintetizado.

Contrato futuro de diálogos isolado em Docs/TechnicalResearch/DialogueContract.cjs, sem integração no jogo.

FieldLab em Assets/FieldLab e Assets/Editor/FieldSlip.cs. Docs/TechnicalResearch/Experiments/Flex.md registra arco de giro, alvo de mão livre e separação de solas e botas a 30, 60 e 120 Hz nos dois sentidos. VerifyCurrent.ps1 passou com os seis ensaios. A instrumentação seguinte detectou alcance excedido na inversão lateral. Continuar por AimAudit.cjs. Nada migrado para o jogo.

FieldReview em Assets/Editor abre a cena Field do laboratório com três variantes. O sinal de revisão vive em SessionState. A câmera de pés e a interpolação de rota são optativas. FieldPlan.LoadShift só participa em balanceTrial no editor. As duas pernas determinam uma translação adicional do corpo e a raiz mantém a trajetória. FieldSlip mede vértices de botas, alcance e pose. AimAudit, HipAudit e MirrorAudit em Docs/TechnicalResearch analisam as saídas. VerifyCurrent agrega as verificações. Checkpoint.ps1 reúne evidências e fontes selecionadas para reprodução offline.
FieldPlan.BalanceOffset separa deslocamento da animação, oscilação local, filtro lateral e alcance do IK. FieldSlip exporta essas parcelas em Aim e MirrorAim para LateralAudit.cjs. O modo Terrain usa outra saída e não altera a rota do duelo.
FieldFree oferece locomoção limitada à trilha. ResearchTiming controla a comparação com eventos do Input System em memória. ResearchProtection e ResearchParry são ensaios do editor, acessíveis por DuelResearch. VerifyCurrent integra as auditorias de piso e defesa.
ResearchPursuit.cs executa Approach, Walk e Turn em grades isoladas por semente. A entrada é DuelResearch.Pursuit ou Holdout. GuardAudit, PursuitAudit e HoldoutAudit integram VerifyCurrent. A IA de produção não foi substituída.

DuelResearch.Encounters e Matched chamam Sanctuary em Play Mode. ResearchEncounters ativa a coleta de decisão em BossTactics, liberação em SpellAwareness, alcance em Duel, mão em Brawl e defesa em Defense sob UNITY_EDITOR. O finally descarta os observadores. Nenhuma política nova ativa fora do ensaio.

FieldSlip habilita experiências por parâmetros de processo. FieldFree controla a rota alternativa, FieldPlan calcula os apoios e FieldSlip amostra a geometria. SupportAudit verifica correspondência da raiz e ReadinessAudit consolida falhas. O caminho sem parâmetros conserva o controle.

FieldSeries coordena Play Mode via SessionState e reinicia FieldSlip. ResearchCadence divide o tempo de eventos em unidades inteiras. ResearchStrikeClock testa o primeiro contato do controlador existente. Ver Docs/TechnicalResearch/Experiments/Cadence.md.

### 2026-12-29 — Trajetória e defesa no editor

Assets/ResearchVariable.cs e Assets/ResearchDeadline.cs acionados por DuelResearch, com sondas condicionais em Duel e Defense. Quatro contatos extras em uma soltura e três parries tardios no controle. Prazo absoluto acertou 832/832 testes de pressão única. Ver Docs/TechnicalResearch/Experiments/Variable.md. Falta validar repetição, interrupção e consumo. Sem integração.

- ResearchRepeat e Defense usam repeatProbe no editor. FieldSeries seleciona os percursos e FieldSlip grava os tempos do SolveIK durante os ensaios de FieldFree e FieldPlan.

- DuelRadius permanece constante no jogador compilado. No editor ResearchEncounters restaura o limite no início de cada ensaio e no finally. ResearchPairClock fornece ao Tick a idade do ataque em unidades inteiras apenas sob pairAbsolute.

- FieldSeries.BootMode seleciona alternativas de FieldPlan no editor. FieldFree fornece rotas Switchback e Zigzag. MeshCheckAudit lê a geometria das botas e solas em arquivos binários locais. Ver Docs/TechnicalResearch/Experiments/Switchback.md.

- FieldSeries seleciona KneePhase e FieldSlip registra geometria e Animator por perna. Docs/TechnicalResearch/KneePhase.cjs interpola as passagens pelo limiar de 12 mm.

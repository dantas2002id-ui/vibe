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

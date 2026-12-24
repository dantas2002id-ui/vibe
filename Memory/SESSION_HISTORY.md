# Histórico

## Preparação inicial

Foram instaladas 11 skills no perfil local do Codex e preparada a documentação do projeto. Nenhum sistema de jogo foi implementado nesta etapa. A próxima ação é localizar o projeto Unity e registrar a versão e os pacotes encontrados.

Nas próximas entradas inclua data, alteração, arquivos, evidência e pendências.

## 2026-12-23 — Acesso local ao Unity

Instalada Unity CLI 1.4.0. Os comandos unity editors e unity projects confirmaram Editor 6000.7.1f1 instalado e nenhum projeto cadastrado. Atualizado Planning/TASKS.md. Falta escolher 2D ou 3D, criar o projeto e testar o console do Editor.

## 2026-12-23 — Primeiro duelo

Projeto criado em pasta própria com AGENTS.md, Memory e Planning locais. Assets/Sanctuary.cs, Duel.cs, Display.cs, Resources/Stone.shader e Editor/CinzaBuild.cs implementam arena, duelo e build Windows. Logs/compile.log terminou com código 0. Build/Cinza.exe -cinzaTest registrou CINZA TEST True em Logs/visible.log para dano leve e pesado, acerto único, resistência, esquiva, dano recebido e reinício. preview.png mostra o rodapé corrigido em 960 × 540. Próximo passo é testar manualmente o ritmo e a direção visual antes de ampliar o escopo.

## 2026-12-23 — Ritmo do duelo

Assets/Duel.cs, Motion.cs, Sanctuary.cs e Display.cs receberam aceleração, fila de uma ação, impacto, poses, mira e estocada. Build/Cinza.exe recompilado. Assets/DuelChecks.cs verificou sequência, dano frontal, desvio lateral, esquiva, movimento e comandos. Logs/visible.log terminou com CINZA TEST True. Capturas de poses em corte.png, estocada.png e impacto.png. Próximo passo é validar manualmente o peso dos golpes e a leitura das duas preparações.

## 2026-12-23 — Combo e câmera experimental

Assets/Duel.cs, Motion.cs, ShoulderCamera.cs, Display.cs e Sanctuary.cs atualizados. Build/Cinza.exe gerado. Assets/DuelChecks.cs e Logs/visible.log registram CINZA TEST True, vida da Sentinela em 158, 136 e 100, material da lâmina constante e alinhamento inicial. Capturas preview.png, estocada.png, esquiva.png e finalizador.png. Próximo passo é avaliar manualmente o conforto da câmera e o ritmo do combo.

## 2026-12-24 — Magias e esquiva

Assets/Magic.cs integrado ao duelo. Ajustados giro e enquadramento em Assets/ShoulderCamera.cs e rolamento em Assets/Motion.cs. Build/Cinza.exe recompilado. Logs/visible.log registra CINZA magias True e CINZA TEST True. Capturas gelo.png e raio.png. Validar conforto em sequência de esquivas e ritmo entre magia e espada.

## 2026-12-24 — Estudo de floresta

Assets/Grove.cs e Assets/Resources/Grove.shader criam a Mata das Brumas. Assets/Sanctuary.cs, Assets/Duel.cs e Assets/Display.cs integram o cenário. Build/Cinza.exe recompilado com CINZA TEST True em Logs/visible.log. Capturas preview.png, raio.png e finalizador.png revisadas. Avaliar direção artística e visibilidade junto às bordas. A floresta é experimental.

## 2026-12-24 — Fluidez na floresta

Ajustados Assets/Duel.cs e Assets/Motion.cs. Assets/DuelChecks.cs reproduziu perda do combo no contato e giro abrupto antes da correção. Build/Cinza.exe recompilado. Logs/visible.log registrou CINZA TEST True após repetir os testes de combate, magias e cadência. Medidas em Memory/OPTIMIZATION.md. Próximo passo é avaliar manualmente o ritmo em duelo livre.

## 2026-12-24 — Saída da rolada e defesa

Assets/Defense.cs, Duel.cs, Motion.cs e Display.cs atualizados. Assets/DuelChecks.cs testou duração das pressões, rolada e recuperação após parry incluindo pausa de impacto. Logs/visible.log registrou CINZA defesa True e CINZA TEST True em Build/Cinza.exe. Captura parry.png. Avaliar em partida o tempo para ataque forte e parry.

## 2026-12-24 — Postura e novos ataques

Assets/Posture.cs e integração em Duel, Defense, Motion, Magic, Sanctuary e Display. Build/Cinza.exe atualizado. Assets/DuelChecks.cs validou bloqueio, parry com barra cheia, recuperação, execução, investida e rajada. Logs/visible.log registrou CINZA TEST True. Quatro acertos sem defesa e 75,53 de postura inimiga com quatro parries sem perda de vida. Capturas postura.png, comum.png e execucao.png. Avaliar em jogo o balanceamento do chefe e do treino via F2.

## 2026-12-24 — Vida e reações defensivas

Assets/EnemyReactions.cs integrado ao duelo, HP corrigido na interface e balanceamento revisto. Build/Cinza.exe recompilado. Assets/DuelChecks.cs testa separadamente morte por HP, execução e decisões com probabilidades controladas. Logs/visible.log registrou CINZA TEST True. Em golpes leves isolados, 17 foram suficientes contra a Sentinela e 8 contra o soldado. Capturas vida.png e comum.png. Próximo passo é avaliar o ritmo em duelo livre.

## 2026-12-24 — Ritmo defensivo

Atualizados Assets/EnemyReactions.cs, Duel.cs, Motion.cs e DuelChecks.cs. Adicionado Assets/Sparring.cs. Build/Cinza.exe recompilado. Logs/visible.log confirmou CINZA TEST True. Logs/balance.log registrou 320 duelos concluídos e duelo em tempo real de 20,3 s com vitória do chefe. Próximo passo é testar a percepção de ritmo por um jogador humano.

## 2026-12-24 — Decisão de ataque e execução

Assets/BossTactics.cs substitui a rotação fixa da Sentinela. Build/Cinza.exe atualizado. Logs/boss.log documenta 320 duelos automatizados e uma luta em tempo real. Logs/visible.log confirmou TACTICS execution True e CINZA TEST True na versão final, com testes de impacto, dano letal e roladas em quatro cadências. Captura sentinela-execucao.png conferida após ajuste do campo de visão. Avaliar a janela de fuga em jogo.

## 2026-12-24 — Execuções e adversário adaptativo

Assets/ExecutionMotion.cs e Assets/SpellAwareness.cs integrados. Build/Cinza.exe recompilado. Logs/adaptive.log registrou 320 duelos automatizados e uma luta em tempo real antes do último ajuste visual. Logs/visible.log confirmou CINZA TEST True após ajustes e comparação de magias nas mesmas condições. Capturas execucao-impacto.png e execucao-queda.png. Avaliar conforto e equilíbrio em duelo humano.

## 2026-12-24 — Floresta medieval e armaduras
Refeitos os guerreiros, ruínas e materiais procedurais. Substituídos discos de sombra por sombreamento no piso. Build/Cinza.exe recompilado com sucesso em Logs/compile.log. Logs/visible.log confirmou CINZA TEST True. Conferida preview.png após ajuste. Ver também cavaleiro.png e corte.png. Próximo passo é avaliar a leitura dos ataques em movimento com a nova paleta.

## 2026-12-24 — Ferramentas locais
Tools/game-dev.cmd integra Node portátil, Game Development Studio e Blender. Memory/TOOLKIT.md registra fontes, versões, ressalvas e propostas. Tools/Test-Toolkit.ps1 passou em quatro diagnósticos e dois modelos de teste. O GLB do cubo foi normalizado e validado sem erros ou avisos. Auditoria npm passou de três entradas de severidade alta a zero após substituições locais. Próxima validação sugerida com malha articulada. Jogo e pacotes inalterados.

## 2026-12-24 — HUD medieval
Assets/Display.cs recebeu brasão, molduras, tipografia, ícones de magia e mira dourada. Assets/Duel.cs alterna ajuda via F1. Build/Cinza.exe recompilado. Logs/visible.log confirmou CINZA TEST True. Em gelo.png conferida recarga sobre o ícone a 1280×720. Avaliar F1 em duelo manual.

## 2026-12-24 — Organização e versionamento
Removidos ZIPs já extraídos de Blender e Node e tutorial padrão sem referências. Captures/ reúne os PNGs e recebe as novas capturas de Assets/DuelChecks.cs. Build/Cinza.exe recompilado e Logs/visible.log confirmou CINZA TEST True. README.md orienta restauração. Git inicializado na raiz deste jogo, sem caches, binários gerados ou preferências pessoais. Confirmar o hash no GitHub após envio.

## Backup GitHub confirmado
O primeiro envio para dantas2002id-ui/vibe, branch main, foi verificado com git ls-remote. O commit 121c0f0 contém 131 arquivos. O bundle local foi restaurado para conferência. Nas próximas entregas, verificar git status e o hash remoto após o envio.

## Movimento e demonstração
Apoio dos pés independente da rotação do tronco, balanço contralateral, impulso nos golpes e mão esquerda sincronizada à carga e ao disparo. Build/Cinza.exe recompilado. Logs/Test.log registrou CINZA TEST True, três acertos e esquiva lateral de 2,88 m em simulações a 30, 60, 90 e 144 Hz. Logs/Video.log confirmou a captura. Cinza-Movimento.mp4 local com 26 s em 720p e repetição a 0,5×. Avaliar em controle manual o apoio durante inversões e a mira livre de perto.

## Espada e anatomia
Novo manejo compartilhado entre Errante, Sentinela e soldado. Guarda e altura dos golpes ajustadas após revisão lateral. Logs/Test.log confirmou CINZA TEST True e GRIP com 1782 amostras, separação máxima abaixo de 0,001 e alcance local máximo 0,664. Cinza-Espadas.mp4 mostra câmera lateral e repetições. Avaliar transições manuais e possíveis interseções com armaduras.

## Errante sem armadura
Adaptada referência fornecida pelo jogador. Clavículas móveis, olhar compensado, bacia independente, joelhos articulados e mão livre na corrida. Build/Cinza.exe atualizado. Logs/Test.log confirmou CINZA TEST True, GRIP e RUN. Revisadas capturas de frente e de costas. Cinza-Errante.mp4 enviado ao Drive privado. Avaliar controle manual nas inversões bruscas e retorno à guarda.

## Anatomia e rosto do Errante
Substituídas junções redondas por malhas contínuas de braços e pernas e remodelada a face. Captures/Errante-Rosto.jpg e Captures/Errante-Corpo.jpg conferem a apresentação. Logs/Test.log confirmou CINZA TEST True, RUN e GRIP em 1782 poses. Errante-Detalhes.mp4 verificado e entregue no Drive privado. Avaliar dobras durante esquivas e execuções em jogo livre.

## Trilha do Vale
Construída trilha F3 sem combate, com marcha, corrida, viradas, rolagem e salto. Corrigida perda de velocidade a 30 Hz. Logs/Test.log confirmou TRAIL regression True e CINZA TEST True. Captures/Trilha.jpg e Cinza-Trilha.mp4, vídeo privado entregue pelo Drive. Avaliar resposta manual e curvas com câmera livre.

## Rolagem pelo ombro e corrida
Substituída a elevação artificial por apoio calculado na malha. Colete articulado na cintura e nova projeção do corpo em corrida. Logs/Test.log confirmou CINZA TEST True e TRAIL regression True. Captures/Rolagem.jpg e Captures/Corrida.jpg. Cinza-Corrida.mp4 entregue no Drive privado. Avaliar controle manual e transição para a guarda.

## Corrida e conexão cervical
Corrigidos o afastamento da cabeça e a abertura excessiva dos braços. Revisão lateral e traseira em Cinza-Bracos.mp4, entregue no Drive privado. Logs/Test.log confirmou TRAIL regression True e CINZA TEST True. Avaliar as transições manuais entre guarda e corrida.

## Continuidade do modelo do Errante
Pescoço deformável preso à mandíbula e ao gibão, gola acompanhando o peito, luz de pele unificada, ombros, cotovelos, mãos e cabo refinados. Logs/Test.log confirmou CINZA TEST True, TRAIL regression True e emendas sem afastamento mensurável. Captures/Pele.jpg e Captures/PerfilPele.jpg. Errante-Pele.mp4 validado e entregue no Drive privado. Próximo passo é avaliar manualmente as transições entre guarda, corrida e esquiva.

## Backup do Errante e da Trilha do Vale
Reunidos os avanços desde 2859358 no código, shaders, capturas e documentação. README.md inclui o procedimento de teste e as medições de empunhadura e emendas. Vídeos de demonstração permanecem fora do Git. Próxima revisão manual na transição de corrida para guarda.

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

## Tecidos e armadura articulada
Refinados linho, couro, faixa, cota de malha e aço. Sentinela e soldado compartilham cálculos de postura corporal, passada e joelho com o Errante. Logs/Test.log confirmou CINZA TEST True e TRAIL regression True. Captures/Linho.jpg, Captures/Armadura.jpg e Captures/Passada-Sentinela.jpg registram a revisão. Cinza-Armadura.mp4 entregue no Drive privado. Avaliar sobreposições de placas durante execuções e mudanças de direção em controle manual.

## Passada e impulso do Sentinela
Corrigidos apoio e balanço na caminhada de ambos os inimigos. Avanço do Sentinela com carga, impulso, suspensão e aterrissagem em distância variável. Logs/Test.log confirmou CINZA TEST True e TRAIL regression True. Captures/Impulso.jpg e Captures/Apoio.jpg. Cinza-Impulso.mp4 conferido no Drive privado. Próxima avaliação manual em curvas e contra esquivas laterais.

## Troll da Mata
Chefe de teste sem armadura com pele contínua. Ajustadas as clavículas, os cotovelos e a guarda em curta distância. Logs/Test.log confirmou CINZA TEST True, TRAIL regression True e 96 poses sem desconexão. Captures/Troll.jpg e Captures/Troll-Passada.jpg. Cinza-Troll.mp4 entregue no Drive privado. Avaliar articulações em controle manual e a trajetória da lâmina no contato.

## Troll de punhos nus
Ataques e execução sem arma, com defesa pelos antebraços, postura inclinada e pausas menores. O soldado segue armado. Referências de comportamento em D&D Basic Rules 2014 e Valheim. Logs/Test.log confirmou CINZA TEST True, TRAIL regression True e quatro contatos e defesas perfeitas no combo. Captures/Troll-Punhos.jpg e Captures/Troll-Esmagamento.jpg. Cinza-Punhos.mp4 conferido no Drive privado. Avaliar a legibilidade do último golpe e o ritmo em jogo manual.

## Transições das mãos e apoio na execução
O troll parte da pose anterior nos ataques, abre o recuo do punho e firma o pé antes de esmagar. Logs/Test.log confirmou CINZA TEST True, TRAIL regression True e quatro parries sem dano. Captures/Troll-Passo.jpg e Captures/Troll-Apoio.jpg. Cinza-Apoio.mp4 enviado e verificado no Drive privado. Próxima avaliação manual em curvas e interrupções.

## Estudo de realismo e limpeza
Versão experimental com F4, nova cabeça, texturas geradas, mechas, fogo, magias e ajustes de movimento. Logs/StudyTest.log confirmou CINZA TEST True. Avaliar perfis, escala do corpo e desempenho no PC. Removidos os 14 MP4 locais e enviadas as 14 cópias do Drive à lixeira a pedido do usuário. Registros anteriores de vídeos são históricos. Não enviar novas prévias sem pedido.

## Pesquisa técnica | 26/12/2026
Auditoria e fase 1 inicial em Docs/TechnicalResearch/00_ResearchIndex.md. Nove instalações conferidas nas duas bibliotecas em leitura. Relatórios 18 e 19 registram builds, formatos e marcadores. Estudos 02–05 comparam as referências com o duelo e separam hipóteses. Sem alterações de gameplay nem execução dos jogos. Próximo passo em 17_ResearchProgress.md, observações cronometradas antes de ajustes.

## Fase 1 · segunda rodada | 26/12/2026
Instalado Smithbox portátil 3.0.0 em Tools/Smithbox-3.0.0, ignorado pelo Git. Somente leitura de esquemas e marcadores, sem iniciar editor ou jogos. Docs/TechnicalResearch/20_Phase1Evidence.md reproduzido. Capítulos 21–25 registram curvas de movimento, contato, defesa bilateral, comportamento de três chefes e fontes. Próximo passo em 17_ResearchProgress.md. Nenhum ajuste de gameplay.

## Fase 1 · terceira rodada | 26/12/2026
Docs/TechnicalResearch/26_Smithbox_Measurements.md reproduzido com MeasurePhase1.ps1. Somente catálogos da ferramenta, sem valores locais de pacotes. Capítulos 27–28 distinguem medidas publicadas, cálculo e ensaios pendentes. Nenhuma execução dos jogos ou edição do gameplay. Retomar em Docs/TechnicalResearch/17_ResearchProgress.md.

## Fase 1 · parâmetros originais consultados | 26/12/2026
Docs/TechnicalResearch/29_DS3_Editor.md e 30_Sekiro_Editor.md registram consultas pelo módulo do editor Smithbox, com Oodle original do Sekiro em memória autorizada. Síntese em 31_EditorFindings.md e reprodução em 32_EditorMethod.md. Duas execuções iguais e 205 arquivos estáveis, incluindo 27 hashes de pacotes. Sem gameplay alterado. Próxima evidência em execução para diferenciar evento programado de contato real.

## Fase 1 · Decisões de Sekiro e partidas públicas

Docs/TechnicalResearch/33_BossEvidence.md a 35_PublicCombat.md. Dez objetivos em quatro mapas e quatro clipes públicos. Cinco intervalos de Tomoe não distinguem 3028 de 8603. Sem abrir Steam ou Sekiro ou modificar o jogo. Inventários iguais em 205 arquivos, incluindo 27 hashes. Próximo passo é comparar oportunidades equivalentes em lutas completas.

## Fase 1 · Lutas completas e ambiente
Docs/TechnicalResearch/36_FullFights.md compara duas partidas de Genichiro e uma do Grande Shinobi por amostragem. Sem taxa causal de deflexão ou repetição. Docs/DevelopmentEnvironment/Audit.md registra Blender portátil e URP, sem humanoide importado comprovado. Só documentação. Próximo passo de pesquisa é anotar oportunidades contínuas com defensor identificável.

## Laboratório humanoide
Checkpoint ../Cinza-preRig.tar antes da instalação. MPFB 2.0.18, OptiX, Material Maker 1.8 e seis pacotes UPM. Reconstrução de Assets/CharacterLab/Lab.unity passou em Play Mode com 4 estados, 710 consultas de piso e 76 amostras de mão. Ver Docs/DevelopmentEnvironment/ValidationResults.md. Próxima etapa proposta é comparar apoio dos pés e contato com arma antes de qualquer migração.

## FieldLab | estudo anatômico
Checkpoint ../Cinza-preAnatomy.tar. Assets/FieldLab/Field.unity mantém o combate separado. Comparação de pesos, corretivos e 28 amostras em CharacterSkinning.md e CharacterValidation.md. Teste passou com 11 corretivos e apoio entre −1,4 e 1,9 mm nas dez medições. Próxima proposta é validar movimento contínuo e grip com o controlador real em duplicata da cena.

## Pesquisa de duelos e retomada
RESEARCH PASS. Auditoria, 24 raízes, 104 sequências e arena em Docs/TechnicalResearch/ResearchProgress.md. Continuar diagnóstico de 72 e Isshin. Sem migração ou publicação.

## Contato da espada e cautela
Arena aprovada em Play Mode. Fronteira de 72%, defesa, Isshin e catálogo de armas medidos. Ver Docs/TechnicalResearch/ComparativeResults/Contact.md. Próximo ensaio de varredura e alvo móvel em duplicata. Sem migração.

Alvos móveis concluídos. RESEARCH PASS e CONTACT PASS. A direção esférica preservou 175/175 contatos móveis por frequência, com uma antecipação de 4,16 ms. Próximo teste usa integração independente e giro. Ver Docs/TechnicalResearch/ComparativeResults/Contact.md.

Pausa e defesa testadas em 288 pares de ataque e 576 sequências de troll. RESEARCH PASS. Próximo controle usa relógio externo para os mesmos comandos de guarda durante pausa. Detalhes em Docs/TechnicalResearch/ComparativeResults/Contact.md.

Relógio externo verificado em 2040 execuções. Controles preservaram o quadro de impacto em 408/408 pares. Scripts e limites em Docs/TechnicalResearch/ComparativeResults/Contact.md. Continuar com cadência irregular e fila.

Fila e cancelamento concluídos em 10080 e 2592 ensaios. Proposta de comparar 210 ms ao sair de ataque leve. Ver Docs/TechnicalResearch/ComparativeResults/Contact.md. Sem produção.

Ensaio jogável de recuperação na ResearchArena, teclas 4/5/6, Espaço e 0. 1098 ensaios, RESEARCH PASS, CONTACT PASS e ARENA PASS. Instruções em Docs/TechnicalResearch/Experiments/Arena.md. Pendente julgamento humano. Próximo passo técnico é quantificar apoio e deslize do FieldLab.

Percurso contínuo e rota de combate em duplicata. Ver Docs/TechnicalResearch/Experiments/Support.md e ComparativeResults/Support.csv. Pendente análise de juntas e pés no ar.

FieldLab em duplicata com rota real e balanço. Resultados em Docs/TechnicalResearch/Experiments/Support.md. Pouso melhorou. Pico de joelho a 120 Hz e distância entre superfícies continuam pendentes. Sem migração. Segue estudo de material.

Cena Surface isolada e aprovada, 288 amostras e 12 capturas. Resultados em Docs/TechnicalResearch/Experiments/Surface.md. GPU não medida. Próxima tarefa é inverter a ordem das capturas e testar VFX em movimento.

## Retomada após teste de ordem
Revisão conjunta SESSION PASS. 12 capturas URP idênticas em ordem inversa. Próximo experimento de oclusão com rastro e faísca no cenário isolado. Ver Docs/TechnicalResearch/ResearchProgress.md no topo. Não migrar protótipos. Sem publicação.

Verificação final SESSION PASS com limites para velocidade do tornozelo, penetração, deriva da raiz e igualdade das imagens. Cópia local parcial em Docs/TechnicalResearch/Checkpoints/Arena-Field-Surface.zip com 106 entradas de evidência, cenas e scripts selecionados. Não substitui o projeto e seus arquivos meta. Abrir Docs/TechnicalResearch/ResearchProgress.md pelo início.

Efeitos na arena concluídos em seis cenários. EFFECT PASS e auditoria de 1458 renderizações em Docs/TechnicalResearch/Experiments/Effects.md. Próximo estudo de V Rising, sem ativar progressão.

AbilityLab isolado, ABILITY PASS 34. Resultados em Docs/TechnicalResearch/Experiments/Abilities.md. Sem pacote ECS ou progressão real. Próximo estudo de relações espaciais de Skyrim.

Skyrim e capela experimental em Docs/TechnicalResearch/Experiments/World.md. CROSSING PASS, 201 posições e áudio sintético medido. Próximo estudo Hades II e contrato futuro de diálogos.

Hades II e contrato futuro documentados em Docs/TechnicalResearch/Experiments/Dialogue.md. DIALOGUE PASS 9. Nenhum save ou personagem real criado. Retomar prioridade de joelhos e viradas no FieldLab.

FieldLab em Assets/FieldLab e Assets/Editor/FieldSlip.cs. Docs/TechnicalResearch/Experiments/Flex.md registra arco de giro, alvo de mão livre e separação de solas e botas a 30, 60 e 120 Hz nos dois sentidos. VerifyCurrent.ps1 passou com os seis ensaios. A instrumentação seguinte detectou alcance excedido na inversão lateral. Continuar por AimAudit.cjs. Nada migrado para o jogo.

## Retomada — movimento e verificação em cópia independente

O ponto atual é Docs/TechnicalResearch/ResearchProgress.md. Em Unity, usar Cinza → Comparar movimento. Foram testadas a rota direta e a refletida a 30, 60 e 120 Hz e três prévias incluindo câmera lenta. A última transferência de peso eliminou o excesso de alcance da perna na amostra e reduziu o erro máximo de 102,031 para 0,007 mm. Nenhuma mudança promovida ao duelo jogável. Docs/TechnicalResearch/VerifyCurrent.ps1 passou no projeto e na extração de Docs/TechnicalResearch/Checkpoints/FieldReview.zip em Logs/ReviewReplay. Hash conferido. O pacote de auditoria preserva medições e fontes selecionadas, sem repositório completo. Não houve publicação.

Continuar pela assimetria e aceleração do quadril em 6,078 s na rota espelhada a 120 Hz. Ler Docs/TechnicalResearch/Experiments/Flex.md e ComparativeResults/Hip.csv dentro da pesquisa. Separar pose original, compensação vertical e deslocamento de carga. Manter a conferência de alcance, deslizamento e folga de botas a cada ajuste. Depois validar controle livre e piso irregular.
Após o pacote FieldReview, LoadBreakdown.cjs em Docs/TechnicalResearch mediu +2,243 m/s de velocidade lateral de base nos dois sentidos em 6,0783 s. No espelhado a diferença adicional é +1,083 m/s. No direto é −1,309. Ver a última seção de Experiments/Flex.md. Próximo teste isola o movimento lateral recebido antes de LoadShift. Preservar lado dominante e validar os dois sentidos.
FieldLab, correção lateral medida nos dois sentidos e em três frequências. Pico no cruzamento a 120 Hz de 2,408 para 1,660 m/s no direto e de 3,562 para 2,109 m/s no espelhado. A 30 Hz o pico anterior foi preservado. Resultados em Docs/TechnicalResearch/Experiments/Lateral.md. Ensaio de piso irregular em andamento, sem promoção ao jogo.
Trilha livre em Cinza → Comparar movimento e comparação de parry por teclas 1, 2 e 3 na ResearchArena. Ver Docs/TechnicalResearch/Experiments/FieldFree.md e Protection.md. Tabelas de alcance, piso, defesa e parry conferidas. Não houve alteração do duelo principal. Pendente comprovação humana dos controles.

## Retomada — validação de chefes

Leitura do Smithbox em modo de consulta. Docs/TechnicalResearch/Experiments/GuardVariants.md separa restrição de defesa, reação e recuo. Sete animações ainda sem ligação direta completa. Na arena isolada, a hipótese de ampliar apenas a primeira intenção do troll reduziu repetições em 142 de 2560 oportunidades de uma segunda grade. Os mesmos 41 casos de recuo ficaram sem ataque em três segundos. A espera média aumentou 29,89 ms. Métodos DuelResearch.Pursuit e Holdout, análise em Docs/TechnicalResearch/Experiments/Pursuit.md.

A próxima investigação é validar a proposta 7 em lutas completas e comparar a pressão após três magias. Instruções em Docs/TechnicalResearch/ResearchProgress.md. Nenhuma migração para a IA principal, nenhuma publicação. O pacote local de auditoria é Docs/TechnicalResearch/Checkpoints/PursuitReview.zip.

## 2026-12-28 — Perseguição em lutas completas

A regra 7 não manteve a vantagem no duelo completo. 2.752 lutas e mais 1.536 simulações sincronizadas, com CSV idêntico ao repetir a bateria sincronizada. A regra 16 preservou o primeiro ataque e reduziu de 70 para 60 as repetições contra recuo, com duas mortes adicionais. Propostas somente no editor. Ver Docs/TechnicalResearch/Experiments/Encounters.md e Docs/TechnicalResearch/ResearchProgress.md. Retomar apoio no piso e joelho em FieldFree.

## 2026-12-28 — Apoio em viradas e prazo da IA

Experimentos isolados em Docs/TechnicalResearch/Experiments/Support.md, Alternate.md e Boundary.md. Margin eliminou intervalos sem folga confirmada no roteiro alternativo em 30, 60 e 120 Hz. Folga inferior a 1 mm, aceleração a 120 Hz e deslocamento a 30 Hz ainda preocupam. Próximo passo em Docs/TechnicalResearch/ResearchProgress.md. Verificar em percurso espelhado e testar com controle humano antes de integrar. Retomada local em Docs/TechnicalResearch/Checkpoints/SupportReview.zip. Sem publicação.

## 2026-12-28 — Validação com comandos invertidos

Sem recalibrar Margin, as entradas invertidas tiveram 4, 10 e 10 intervalos sem separação confirmada no controle e zero nas três frequências com a proposta. Folga mínima de 0,118 mm a 60 Hz. Soma piorou 6,046 mm nessa frequência. Preservar os resultados. Ver Docs/TechnicalResearch/Experiments/Alternate.md e Docs/TechnicalResearch/ResearchProgress.md. Pacote ReverseReview.zip em Docs/TechnicalResearch/Checkpoints. Sem alteração da política do jogo.
ReverseReview extraído e validado com CURRENT PASS e HASH PASS. Intervalos para retomar com Margin e pé esquerdo. ReverseInput 60 Hz em 9,503361 s teve 12,628 mm contra 0,332 mm no controle. Alternate 120 Hz em 5,070009 s teve 1965,718 m/s². Estudar pouso e giro sem recalibrar no teste reservado.

## 2026-12-28 — Viradas, alcance e contato

Nova prévia A–D e controle livre no laboratório. Reserve restaurou o alcance na nova trilha. No primeiro soco o instante do contato depende da trajetória. A regra 7 de ResearchStrikeClock combina aceleração em linha reta e subpassos na janela ativa. Próximo ensaio com mudança de direção, frenagem e guarda. Ver Docs/TechnicalResearch/ResearchProgress.md e Checkpoints/CadenceReview.zip dentro de Docs/TechnicalResearch. Testes automáticos, sem integração no jogo, sem publicação.

### 2026-12-29 — Trajetória e defesa no editor

Assets/ResearchVariable.cs e Assets/ResearchDeadline.cs acionados por DuelResearch, com sondas condicionais em Duel e Defense. Quatro contatos extras em uma soltura e três parries tardios no controle. Prazo absoluto acertou 832/832 testes de pressão única. Ver Docs/TechnicalResearch/Experiments/Variable.md. Falta validar repetição, interrupção e consumo. Sem integração.

### 2026-12-29 — Defesa repetida e corrida lateral

DuelResearch.Repeat concluiu 3.960 sequências isoladas e FieldSeries.Run quatro séries de 12 percursos. Ver Docs/TechnicalResearch/Experiments/Variable.md e Switchback.md no mesmo diretório. Sem promoção ao jogo. Próximo passo com destino alcançável durante a troca de apoio, além de defesa em sequência com pausa de impacto.

### 2026-12-29 — Dois socos e espaço de recuo

30.816 sequências e 3.072 duelos adicionais. Ver Docs/TechnicalResearch/Experiments/Variable.md e Encounters.md. Prazos de defesa e golpe coincidiram no modo 3. A regra 16 perdeu contatos em espaço aberto. Conferir efeito de limitar o ajuste à borda. Sem mudança de balanceamento.

### 2026-12-29 — Borda e botas

A regra 17 foi testada em 4.608 duelos sem substituir o controle. Na rota Switchback, Damped eliminou os cruzamentos com 4,519 mm de folga mínima. A rota Zigzag revelou uma nova troca de apoio problemática. Consultar Docs/TechnicalResearch/Experiments/Switchback.md e Encounters.md. Laboratório isolado.

### 2026-12-29 — Prévia E/F e retorno à primeira rota

Budget passou nas 12 combinações de duas rotas do laboratório, sem alerta de separação ou falha de alcance. E e F registraram LANDING PASS com 1.440 verificações cada. Mais aceleração e quadros altos. As capturas de 7,82 s mostram flexão lateral a investigar. Próximo passo em Docs/TechnicalResearch/Experiments/Switchback.md. Manter a proposta isolada. Sem alteração de balanceamento, publicação ou acesso à Steam nesta sessão.

### 2026-12-29 — Fechamento BootReview

Checkpoints/BootReview.zip dentro de Docs/TechnicalResearch foi conferido por SHA256 e extração com CURRENT PASS. Complemento local posterior em Docs/TechnicalResearch/Experiments/KneeReview.md e KneeReview.cjs. Na F invertida aos 7,82 s, o joelho direito apresenta 74,49°, 98,78° e 56,78° a 30/60/120 Hz. Alinhar pelas fases de apoio e registrar o plano de flexão. Sem avaliação humana ou integração.

Complemento arquivado em Docs/TechnicalResearch/Checkpoints/KneeSupplement.zip com três entradas verificadas e SHA256. O CSV foi reproduzido identicamente a partir da extração de BootReview.

### Solicitação de encerramento da próxima sessão

Ao terminar a próxima sessão de trabalho, gerar relatório com alterações, testes, limitações e próximos passos. Incluir o relatório e os arquivos versionáveis de Cinza no commit, enviar ao origin e verificar o commit remoto. Respeitar .gitignore, proteger credenciais e informar exclusões ou bloqueios. Pedido registrado para a próxima retomada. Commit e envio pendentes.

### 2026-12-29 — Alinhamento pela passada

FieldSeries.Run -cinzaKneePhase passou nos 12 percursos e VerifyCurrent.ps1 retornou CURRENT PASS. KneePhase.cjs analisou 24 pernas. Em F invertido, flexão no meio do balanço de 68,4°, 112,1° e 89,6° a 30, 60 e 120 Hz. Ver Docs/Relatorio-Retomada.md. Próximo teste com passo acumulado e ordem dos pés invertida.

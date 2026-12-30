# Desempenho

Plataforma e meta de FPS em aberto. Compare capturas na mesma cena e dispositivo com a mesma resolução. Registre tempo por quadro, picos, memória e custo visual das mudanças.
2026-12-24 — Assets/DuelChecks.cs mediu pico de 139,38 graus/s na direção horizontal de mira travada em 48 passos de 0,01 s com esquiva lateral a 1,6 m da Sentinela. Logs/visible.log. Não mede a rotação final da câmera após ajuste de ombro.
2026-12-24 — MeasureFeel a 120 passos/s em Logs/baseline.log e Logs/visible.log. Tempo até parar o deslocamento anterior ao inverter direção de 125 para 66,7 ms. Avanço nos primeiros 100 ms de ataque em movimento de 0 para 0,283 m. Maior mudança do tronco por passo na esquiva para trás de 154,6 para 11,8 graus. Cliques no contato passaram de 1 para 3 acertos. FrameCheck com pausas a 30/60/90/144 fps simulados deu 3 acertos e esquiva lateral de 2,880 m em cada caso. Não é medição de desempenho gráfico.
2026-12-24 — ControlCheck em Logs/visible.log. Mínimo de 4,57 a 4,60 m/s entre 0,32 e 0,65 s na mesma direção mantida, com 30/60/90/144 fps simulados. Sem caminhar, FrameCheck confirmou 2,88 m.
2026-12-24 — Logs/prior.log, 24 duelos por adversário antes da revisão, 25,37 e 20,03 iniciativas de ataque por minuto. Logs/balance.log, 160 por tipo depois. Chefe 19,27/min, 597 bloqueios e 102 parries em 1147 contatos. Soldado 17,26/min, 306 e 52 em 621. Cada sequência rápida conta como uma iniciativa. O jogador automatizado venceu 118/160 e 160/160 respectivamente. Não são taxas previstas para jogadores humanos.
2026-12-24 — Logs/boss.log, 160 duelos automatizados contra a Sentinela. 374 bloqueios e 67 parries em 809 contatos (46,2% e 8,3%). Jogador automatizado venceu 73 de 160. A série ocorreu antes do ajuste final da câmera, sem mudança posterior de regras.
2026-12-24 — Logs/visible.log, testes controlados em 100 sementes por magia e estado. A 5,3 m, sem e com adaptação máxima, dardo errou 21 e 81 vezes, raio 18 e 81 vezes. Escolha de investida a 5 m sem golpe anterior passou de 62 para 86 em 100 amostras uniformes. Não são médias de duelo livre.
Logs/Test.log — CheckRun amostrou 96 poses frontais e laterais. Ponta da lâmina a pelo menos 0,521 m do piso, rotação relativa máxima de 26,53 graus entre peito e bacia na corrida frontal. CheckGrips mediu 1.782 poses sem separação detectada no cabo. São medições de poses simuladas.
Logs/Video.log — TRAIL com três saltos e aterrissagens, pico de 1,01 m e duas rolagens, última de 2,88 m. Logs/Test.log — regressão de salto, rolagem e retorno à arena em 30, 60, 90 e 144 Hz simulados, mais teste de subpassos a 30 Hz.
Logs/Test.log — CheckContact a 120 Hz nas quatro direções com distância mínima do colete ao plano de 0,002 m e 7 amostras abaixo de 0,02 m. GRIP com 1782 poses sem afastamento detectado.
Logs/Test.log — corrida livre a 4,6 m/s em 72 poses com afastamento lateral máximo do cotovelo de 0,041 m e variação de altura da clavícula de até 0,010 m no espaço do tronco. Encaixe cervical com erro medido de 0,00000 m nas quatro direções da rolada.
Logs/Test.log após a revisão da pele — 232 poses de rolagem em quatro direções com erro de emenda 0,000000 na precisão registrada. Apoio 0,0020, empunhadura sem afastamento em 1782 amostras. Balanço lateral 0,041 e arco 0,239 mantidos.
CheckArmor avaliou 256 poses de dois inimigos a 2,12 e 3,74 m/s. Distância máxima entre grevas e juntas de 0,000000 na precisão registrada. CheckGrips manteve 1.782 poses sem separação mensurável.
CheckDrive mediu desvio de 0,00000 m no calcanhar durante apoio reto e ao aterrissar em avanços iniciados a 5,30 e 3,86 m. Elevação mínima entre as duas solas no ápice de 0,217 m. Dano do avanço mantido em 32.
CheckTroll em Logs/Test.log — 96 superfícies conectadas. 196 poses a 1,24 m entre raízes com mínimo de 0,509 m entre mãos do troll e eixo do jogador no plano horizontal. Execução completa de CheckTroll em 1182 ms, incluindo reconstrução, conectividade e poses adicionais. Não equivale ao tempo de quadro.
Troll desarmado — 96 poses conectadas. Mínimo de 0,378 m entre punhos e eixo do jogador em 196 poses próximas. CheckBrawl registrou punho a 0,15 m do piso e pico de 2,58 m. Quatro parries mantiveram 100 HP e aplicaram 75,53 de postura. Empunhadura agora cobre somente os 1.215 casos com espada.
CheckContinuity — a 240 Hz, o pico entre amostras passou de 0,1977 m na primeira revisão a 0,0867 m. No início das transições o máximo foi 0,0235 m. Desvio do calcanhar após aterrissagem de 0,00000 m em piso plano nas distâncias iniciais de 1,65 m, 2,96 m e 3,87 m.
Versão realista usa resolução vertical de pelo menos 720 em vez de 360. Desempenho em telas maiores ainda não medido.

Laboratório humanoide com 13.380 vértices na malha Blender, 64 ossos e quatro submalhas no Unity. Teste a tempo simulado em Docs/DevelopmentEnvironment/ValidationResults.md, sem medição de desempenho real.

CharacterSkinning.md compara variação de área por articulação. O teste em tempo simulado não é benchmark. Várias peças skinned, blend shapes e sondas de piso adicionais exigem perfil de custo antes da migração.

Medições temporais do controlador em Docs/TechnicalResearch/ComparativeResults/Readout.md. Subpassos reais limitaram variação da frenagem a 0,003125 unidade. Não são medições de frame time.

- 4332 posições no ensaio de espada. Validação a 120 Hz reduziu casos só lógicos de 257 para 20 e reteve 136/137 contatos estimados. Teste offline em Docs/TechnicalResearch/ComparativeResults/Contact.md.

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

Efeitos na arena concluídos em seis cenários. EFFECT PASS e auditoria de 1458 renderizações em Docs/TechnicalResearch/Experiments/Effects.md. Próximo estudo de V Rising, sem ativar progressão.

AbilityLab isolado, ABILITY PASS 34. Resultados em Docs/TechnicalResearch/Experiments/Abilities.md. Sem pacote ECS ou progressão real. Próximo estudo de relações espaciais de Skyrim.

Skyrim e capela experimental em Docs/TechnicalResearch/Experiments/World.md. CROSSING PASS, 201 posições e áudio sintético medido. Próximo estudo Hades II e contrato futuro de diálogos.

Hades II e contrato futuro documentados em Docs/TechnicalResearch/Experiments/Dialogue.md. DIALOGUE PASS 9. Nenhum save ou personagem real criado. Retomar prioridade de joelhos e viradas no FieldLab.
Em Docs/TechnicalResearch/Experiments/Flex.md os picos de flexão de 2395, 2511 e 3978°/s caíram a 1814, 2102 e 2101 na primeira solução com arco. Não é benchmark de FPS.

Revisão final do FieldLab. Em 30, 60 e 120 Hz na rota direta os picos de flexão ficaram em 1583, 1776 e 1856°/s. Deslizamento por intervalo de até 0,537, 2,840 e 2,891 mm. Nenhum alvo inalcançável nas 9884 amostras úteis de pé considerando os dois sentidos. Pico de velocidade relativa do quadril no cruzamento a 120 Hz de 2,408 m/s no percurso direto e 3,562 no espelhado. Evidência em Docs/TechnicalResearch/ComparativeResults/Hip.csv e Reach.csv.
Após o pacote FieldReview, LoadBreakdown.cjs em Docs/TechnicalResearch mediu +2,243 m/s de velocidade lateral de base nos dois sentidos em 6,0783 s. No espelhado a diferença adicional é +1,083 m/s. No direto é −1,309. Ver a última seção de Experiments/Flex.md. Próximo teste isola o movimento lateral recebido antes de LoadShift. Preservar lado dominante e validar os dois sentidos.
FieldLab, correção lateral medida nos dois sentidos e em três frequências. Pico no cruzamento a 120 Hz de 2,408 para 1,660 m/s no direto e de 3,562 para 2,109 m/s no espelhado. A 30 Hz o pico anterior foi preservado. Resultados em Docs/TechnicalResearch/Experiments/Lateral.md. Ensaio de piso irregular em andamento, sem promoção ao jogo.
Controle livre e roteiro de piso em três frequências sem amostras suspensas e com erro de alcance até 0,007 mm. 8928 casos de esquiva e 28320 de parry em Docs/TechnicalResearch/Experiments/Protection.md.
Em 5120 trajetórias novas a 120 Hz, tempo censurado em 3 s de 808,55 para 838,44 ms. Com três magias recentes, 439,74 para 480,57 ms. Métricas de decisão, não de desempenho de CPU.

2.752 duelos com 11.680 avanços e 1.536 execuções com intervenção sincronizada. No recuo, 316 de 446 avanços repetidos ficaram fora de alcance na segunda bateria. Docs/TechnicalResearch/Experiments/Encounters.md.

Em 30 Hz no terreno, Edge reduziu a soma de 20,221 para 13,369 mm. Na nova rota a 120 Hz o teste de borda consumiu 654 raios extras. Cost cobre somente a busca de borda. Readiness.csv e SupportSummary.csv em Docs/TechnicalResearch/ComparativeResults.

Reserve reduziu o erro de alcance na trilha nova para até 0,007 mm. O tratamento 7 no terceiro grupo de RampContact usou 88,14 chamadas médias ante 256,90 no tratamento 5. Não são tempos de CPU.

### 2026-12-29 — Trajetória e defesa no editor

Assets/ResearchVariable.cs e Assets/ResearchDeadline.cs acionados por DuelResearch, com sondas condicionais em Duel e Defense. Quatro contatos extras em uma soltura e três parries tardios no controle. Prazo absoluto acertou 832/832 testes de pressão única. Ver Docs/TechnicalResearch/Experiments/Variable.md. Falta validar repetição, interrupção e consumo. Sem integração.

- SolveIK no editor teve máximo dos p95 de 180,9 µs em Reserve e 171 µs em Coast. Ver Docs/TechnicalResearch/Experiments/Switchback.md para limites e dados.

- Em 7.704 sequências estacionárias, prazos absolutos do modo 3 coincidiram com o impacto nominal. Retirar a borda após a terceira magia mudou a comparação das políticas. Ver Docs/TechnicalResearch/Experiments/Encounters.md.

- Budget manteve erro de tornozelo até 0,007 mm e eleva o maior p99 da aceleração de 989 para 1.308 m/s² em Zigzag. Ver Docs/TechnicalResearch/ComparativeResults/MeshCheck/BootReport.csv.

- Docs/TechnicalResearch/ComparativeResults/MeshCheck/KneeReview.csv mede flexão e velocidade de cada joelho na segunda rota. Diferença de fase ainda não isolada.

- Resultados de fase em Docs/TechnicalResearch/ComparativeResults/KneePhase/Summary.csv. A 60 Hz, F apresentou 143 mm de desvio para dentro no meio do balanço direito invertido.

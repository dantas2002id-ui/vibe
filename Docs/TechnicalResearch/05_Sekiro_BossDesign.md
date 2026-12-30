# Sekiro | ritmo e decisões do chefe
D · sekiro.exe no build de 04 contém NpcThinkParam, GoalCommon, Lua, EzState e hkbStateMachine. E · [S4] separa logicId, battleGoalID, distância e ângulos de percepção, esquecimento e retorno. I · É plausível separar percepção, escolha e execução. Registro de máquina de estados de animação não identifica a IA de um chefe. Sem evidência suficiente para afirmar árvore de comportamento, pesos ou leitura de controles.
E · [S5] descreve Genichiro usando arco quando o jogador abre espaço, alternativas após salto e repertório ampliado com raio. [S1] explica por que sequências exigem mais de uma defesa. I · Reutilizar um começo familiar e mudar uma continuação visivelmente distinguível testa aprendizado. Punir toda cura imediatamente tornaria o próprio comando a pista dominante.

## D-C · BossTactics.cs, Brawl.cs, Duel.cs
PickStrike sorteia proporcionalmente a pesos. Valores base antes de memória, postura ou magia.

|Distância|Pesado|Estocada|Avanço|Série|
|---|---:|---:|---:|---:|
|até 2,35|38|19|0|32|
|até 3,65 acima da anterior|12|46|24|18|
|mais de 3,65|4|28|62|6|

A curta distância a série passa de 32/89 ≈ 36% para 68,8/125,8 ≈ 55% quando o jogador atinge 75% de postura, sem outros modificadores. A 72% de postura própria o chefe favorece estocada ×1,9 e reduz avanço ×0,52 e série ×0,55. O último ataque pesa ×0,18 ou ×0,14 dependendo do tipo. MagePressure aumenta o avanço fora da faixa curta. Approach guarda intenção por 0,58 s, reconsidera avanço perto e exige alinhamento acima de 0,97. Frequência de escolha não equivale à frequência de golpes iniciados.

|Troll|Preparo|Ativo|Recuperação|Lógica a inspecionar|
|---|---:|---:|---:|---|
|Pesado|0,82|0,16|0,81|apoio e área entre mãos|
|Estocada|0,53|0,145|0,53|passo anterior ao contato|
|Avanço|0,73|0,18|0,73|RushDistance entre 0,29 e 0,73 s e avanço adicional na fase ativa|
|Série de quatro|0,47 / 0,273 / 0,273 / 0,356|0,104 cada|0,092 entre pulsos e 0,74 final|Turn entre pulsos, contato por punho|

D-C · As aberturas da série ocorrem teoricamente em 0,470 / 0,939 / 1,408 / 1,960 s sem freeze e arredondamento. O último intervalo é 83 ms maior. Punish se compromete com um eixo. Em 0,705 s verifica profundidade entre 0 e 2,48, desvio lateral inferior a 0,9 e ausência de imunidade. Dano 80 de 100. Saída de Stun pelo roll a partir de 0,40 s com 25 de stamina. I · A janela nominal de 305 ms inclui 40 ms antes da imunidade. Sem stamina a punição pode ser inevitável. Medir antes de propor exceção.

## P · protótipo futuro de fase
- Fase inicial ensina o punho que avança e o fim longo da série. Em nova fase preservar o início, abrir a mão e deslocar a bacia lateralmente antes de uma varredura alternativa. Escolher a ramificação numa pausa identificável, nunca corrigir retroativamente após a esquiva. Terminar cada ramo com oportunidade de resposta.
- No limite da arena testar rolagem perpendicular e alvo passando atrás. Preservar visão simultânea de mão e pés. Se a câmera perder o contato, corrigir enquadramento antes de reduzir dificuldade.
- Repetir com sementes iguais em três faixas de distância, postura baixa/alta dos dois, histórico de magia alto/baixo. Separar decisões, planos expirados, ataques iniciados, contatos, defesas e punições. Comparar pares de trajetórias idênticas com comandos privados diferentes. Uma decisão divergente antes de um sinal observável merece revisão.
- Registrar taxa de repetição, distribuição dos intervalos, tempo punível e reconhecimento da variante sem HUD. Alternar ataques aleatoriamente não é critério de sucesso. Exigir possibilidade de prever a resposta pela pose depois da escolha.

[Índice](00_ResearchIndex.md) · [Fontes](16_ResearchSources.md)

[Continuação da fase 1 · rodada 2](24_Sekiro_Bosses.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

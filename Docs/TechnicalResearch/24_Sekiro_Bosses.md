# 24 · Sekiro | como investigar decisões e sequências
Complementa [05](05_Sekiro_BossDesign.md). O · Casos de guias publicados, sem gravação própria. Nenhuma árvore de um chefe específico foi recuperada.

## Separar decisões por escala
D · No sekiro.exe aparecem NpcThinkParam, NpcAiActionParam, GoalCommon, AddSubGoal, ApproachTarget, SidewayMove, GetDist, IsInsideTarget, GetHpRate, IsTargetGuard, GetAttackPassedTime, SetTimer, IsFinishTimer, IsInterupt e ComboAttack. O levantamento também acha esses termos no DS3. Nomes compartilhados não explicam a diferença de ritmo. A pesquisa não confirmou AIAttackParam como termo literal no PE.
E · Em PARAM/SDT/Defs/NpcThinkParam.xml há percepção, ângulos, esquecimento, início de batalha, logicId e battleGoalID. AIAttackParam.xml oferece um modelo de dados de 47 entradas incluindo reserva. Não foi identificada linha de Genichiro, Coruja ou Macaco associada a esse esquema.

|Camada possível|Campos do esquema externo|Pergunta a testar|
|---|---|---|
|Abertura|isFirstAttack, enableAttackOnBattleStart, doesSelectOnTargetDown|o que pode começar sequência e o que requer queda?|
|Posicionamento|turnTimeBeforeAttack, frontAngleRange, upAngleThreshold, downAngleThershold|há tempo de virar antes de comprometer a direção?|
|Zona ideal|minOptimalDistance, maxOptimalDistance e dois pares de ângulo|alcance de seleção difere do alcance do contato?|
|Preferência|selectionTendency e variações short, middle, far e outRange|o repertório muda gradualmente ou por limiar?|
|Disponibilidade|intervalForExec, goalLifeMin e goalLifeMax|é recarga da ação ou duração da intenção?|
|Derivação|deriveAttackId1 a 16, comboExecDistance e comboExecRange|a continuação depende da distância e do setor após o golpe?|
|Chegada|minArriveDistance, maxArriveDistance, successDistance|onde termina a aproximação e o que conta como êxito?|

I · Dezesseis espaços de referência não significam dezesseis continuações usadas. Valores padrão do XML não são chances ou limites de um chefe. Um grafo de ações, regras funcionais e scripts de objetivos podem produzir os mesmos traços. Uma máquina de animação não demonstra a estrutura da IA.

## Três estudos de caso
### Genichiro · manter a iniciativa
E · S5 descreve arco quando se abre distância, respostas distintas depois de salto e nova ameaça elétrica em fase posterior. I · A distância pode alterar o custo de buscar repouso. O começo compartilhado exige uma segunda leitura. A pista relevante é a orientação do ataque de saída, não o salto sozinho.
P · Comparar recuo sem cura, recuo com cura e cura após compromisso do chefe. Manter trajetória e fase equivalentes. Contar oportunidades em que o chefe estava livre. Se o arco ocorrer nos dois recuos, a distância explica ao menos parte da associação. Em outra série, classificar estocada ou varredura pela primeira divergência de ombro e arma. Medir tempo até o contato depois da divergência.

### Coruja (Pai) · ramificação antes do compromisso
E · R6 relata preparação acima da cabeça após varredura. Evasão lateral precoce pode levar a novo arco lateral. Recuo precoce pode resultar em perseguição aérea. Esperar o sinal vocal permite outra punição.
I · O relato é compatível com reavaliação da posição durante a preparação. Não comprova leitura de botão. Uma escolha anterior combinada com rotação também poderia parecer uma nova decisão.
P · Comparar passo lateral, esquiva lateral e deslocamento para trás em três momentos da elevação. Marcar a posição efetiva do alvo quando a mão ultrapassa a linha dos ombros. Se trajetórias espaciais próximas produzirem variantes diferentes, investigar estado de evasão e tempo. Se a animação permanecer igual e só mudar orientação, classificar como rastreamento.

### Macaco Guardião · criatura grande e segunda linguagem corporal
E · R7 descreve uma sucessão de cinco golpes iniciada com os braços e terminada em salto e queda dos punhos, possível sequência curta e mudança posterior para espada. I · Uma mudança de fase pode alterar o ponto de atenção, dos ombros e do centro de massa para a linha da arma, sem apagar tudo o que se aprendeu sobre esquiva e guarda.
P · Para o troll desarmado, testar outra solução original. Primeira sequência ensina apoio de uma mão e golpe da outra. Se o alvo sair do setor, manter a mão no solo e recuperar o equilíbrio. Se permanecer, transferir peso para um golpe curto com o braço livre. Sinalizar o ramo pela abertura da mão de apoio e deslocamento da pelve. Uma fase posterior pode inverter o lado de apoio mantendo o mesmo sinal. Nenhuma arma, animação ou sequência importada.

## Auditoria do troll
D-C · Em Assets/EnemyReactions.cs a preparação já sorteia cobertura antes do movimento. A cobertura inicial termina 245 ms antes do contato nominal. A de retorno só começa 290 ms após o ativo. Pulsos posteriores ao primeiro da série ficam de fora. A janela de contra-ataque do chefe usa distância temporal absoluta menor que 86 ms do instante escolhido, portanto até 172 ms de largura total, limitada pela faixa temporal da cobertura. Não confundir essa largura com os 160 ms unilaterais do herói.
D-C · ConsiderDefense avalia uma ação depois do atraso. Marcar considered antes das verificações de estado pode consumir a oportunidade mesmo que o chefe ainda esteja ocupado. Em resposta corpo a corpo elegível a até 3,15 unidades, a mesma amostra testa 0,81 e 0,27. Em 100 oportunidades ideais, 19 não levantariam guarda, 54 iniciariam guarda comum e 27 teriam intenção de aparar. Entre os que levantam guarda, 27/81 = 1/3. O contato real ainda precisa cair na janela. Não interpretar 27% como taxa final de parry.
D-C · PlanPause dá ao troll neutro 0,36–0,705 s após fator 0,75. Pressionando e sem cautela, 0,1425–0,285 s. Cauteloso sem pressão, 0,68–1,06 s. Quando ambos estão ameaçados, a escolha Pressing prevalece no intervalo, mas Cautious impede o fator 0,75. A chance planejada de guarda é 18% sob pressão, 83% em cautela isolada e 53% neutro. Think exige ainda tempo restante superior a 0,16 s na hora de levantar guarda. Portanto várias pausas curtas nem permitem a tentativa.
D-C · SpellAwareness guarda três liberações em nove segundos. A primeira não eleva a pressão. A segunda leva a 0,5 e a terceira a 1. O lançamento em curso não treina a própria reação. Sem lentidão e sem Pressing, a perseguição passa por 2,12 / 2,93 / 3,74. A chance condicional de esquiva passa por 43 / 62,5 / 82%. Bloqueios incluem distância inferior a 1,8 e chill. O tempo de espera após iniciar o passo lateral cai de 2,8 para 1,22 s.
I · Longe, sem repetição ou postura alta, o avanço vale 62/(4+28+62+6) = 62%. Com pressão mágica máxima, 229,4/267,4 ≈ 85,8%. Se o último movimento foi avanço, o mesmo cenário resulta em 32,116/70,116 ≈ 45,8%. O risco de previsibilidade cresce no primeiro avanço após a sequência de magias, mesmo com memória de repetição.

## Protocolo sem implementação
1. Separar oportunidades de decisão, plano sorteado, movimento iniciado, pulsos, interseções, guarda comum, desvio perfeito, dano e ruptura. Atribuir um ID por decisão e um por contato possível.
2. Medir bloqueios comuns e aparos sobre contatos elegíveis pré-defesa, reportando também o total defendido. Separar ataques físicos e magias. Comparar com os objetivos históricos aproximados de metade defendida e 6–10% aparados. Distinguir se a metade inclui aparos.
3. Agrupar por encontro para evitar contar pulsos dependentes como amostras independentes. Como referência apenas, 400 contatos independentes a 50% dariam margem normal aproximada de ±4,9 pontos a 95%. A 8% seriam ±2,7. Para confrontos correlacionados, reamostrar por encontro e apresentar intervalos por estilo.
4. Medir repetição condicional ao último movimento e ao conjunto legal. Separar fase, parede, distância, postura e magia. Comparar reconhecimento da pista sem HUD com e sem som. Uma decisão pode ser variada e ainda ser injusta se o ramo só ficar visível depois da última resposta possível.
5. P · Registrar para cada ramo a primeira pista discriminante, o último instante de esquiva/guarda eficaz e a primeira ação de retorno. Margem = último instante eficaz menos primeira pista discriminante. Margem negativa indica que o jogador teria de adivinhar, salvo se existir resposta comum válida para ambos os ramos.

[Índice](00_ResearchIndex.md) · [Evidência estática](20_Phase1Evidence.md) · [Fontes da rodada](25_Phase1Sources.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

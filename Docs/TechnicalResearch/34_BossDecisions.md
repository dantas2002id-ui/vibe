# 34 · Sekiro | como o chefe escolhe a próxima ação
[Índice](00_ResearchIndex.md) · [Métricas](33_BossEvidence.md) · [Confronto com gravações](35_PublicCombat.md) · [Parâmetros](30_Sekiro_Editor.md)

## O que mudou desde a rodada 4
D · O capítulo 30 ligou a entidade da arena ao identificador de objetivo. Nesta rodada segui esse identificador até o módulo de batalha do mapa e examinei condições, temporizadores e destinos das ações. Foram consultados dez objetivos em quatro mapas do build 5794815. Os identificadores de temporizador são locais ao contexto do agente. Um mesmo número em outro módulo não implica a mesma finalidade.

**Resultado central.** A escolha normal de movimento e a resposta a uma troca de golpes têm conjuntos de opções separados. Em Genichiro existe uma verificação de troca antes da seleção normal. Quando não há efeito de troca elegível, essa via pode devolver o controle à seleção comum. Um efeito ativo, um pedido de nova decisão, a escolha de uma ação, a ativação de um subobjetivo e o acerto físico são cinco acontecimentos diferentes.

D = estrutura e constantes identificadas nos arquivos, com leitura estática sujeita a erro do descompilador. E = interpretação de nomes pela ferramenta. O = observação externa no capítulo 35. I = interpretação ainda sem confirmação causal. P = proposta original para Cinza. Os identificadores são referências de pesquisa. Não há código ou arquivos de jogo exportados.

## 1 · Vínculos e método
- Em script/m11_01_00_00.luabnd.dcx foram examinados os objetivos 710000, 711000, 710300, 711300 e 506001. Em m10_00_00_00, 506000. Em m11_02_00_00, 540000 e 540300. Em m17_00_00_00, 510000 e 510010. Consulte 33 para as entidades de origem. A presença de uma cópia do mesmo módulo em outro mapa não identifica por si só uma luta.
- O pacote script/aicommon.luabnd.dcx fornece auxiliares compartilhados. As partes relevantes foram a escolha de resposta em common_battle_func e a regra de recência em common_func_FDP. A análise usou o módulo LuaDecompilerCore do Smithbox 3.0.0 sobre Lua 5.0 em memória. Nenhum script do jogo foi executado. Os textos intermediários não foram gravados. A autorização de Oodle foi usada como na rodada 4.
- [MeasureBossDecisions.ps1](MeasureBossDecisions.ps1) reproduz os vínculos MSB, os indicadores de estrutura e o recorte do ramo 40 em um processo PowerShell isolado na pasta desta pesquisa. A leitura qualitativa das condições foi manual, complementada por consultas temporárias em memória. O relatório 33 mede ocorrências no texto interpretado. Chamadas em auxiliares, variáveis indiretas e ações herdadas podem escapar da contagem. Não há estimativa de tempo de CPU, latência ou probabilidade a partir dessas contagens.
- D · O seletor compartilhado de troca soma pesos, faz um sorteio inteiro e usa faixas cumulativas. Há tratamento para nenhum candidato e para seleção forçada de depuração. No caminho normal, um peso de 50 só seria 50% se o total elegível fosse 100. Os pesos vistos antes dos últimos filtros ainda podem mudar.

## 2 · Genichiro | medir a distância certa na hora certa

### Seleção comum do objetivo 710000
D · Antes de chegar à distribuição por distância, há verificações de contexto como estado do alvo, ação comum, abertura, efeito próprio e orientação traseira. A distância aqui é o valor de GetDist, não metros medidos em tela. Os exemplos abaixo isolam a passagem frontal sem substituir a lógica completa.

|Condição local|Evidência selecionada|Leitura para um experimento|
|---|---|---|
|Distância ≥ 7|Pesos nominais 300 e 600 para 10 e 15|A opção 15 encadeia os IDs 3014 e 3015. Em condições idênticas e sem filtros posteriores, razão 2 para 1|
|5 ≤ distância < 7|A base distribui 300, 100 e 100. SP próprio ≤ 360 introduz peso 300 para 9|A participação condicional de 9 nessa etapa seria 300/800 = 37,5%|
|3 < distância < 5|Os demais pesos somam 75. O mesmo teste de SP pode acrescentar 300|A mesma opção passaria a 300/375 = 80% antes de outras regras|
|Distância ≤ 3|A opção 24 ganha peso 30 quando o temporizador 7 permite|A disponibilidade muda sem exigir mudança na posição|
|Alvo caído em até 5 unidades|Efeitos 109031 ou 110125 habilitam peso para 16|Investigar a transição observável de queda separada de uma suposta leitura de botão|

D · O efeito 109900 do alvo, anotado como corrida no catálogo, revê várias opções e zera a 9. Um temporizador 6 ainda ativo também pode zerar a 9. Há ainda mudança forte ligada à memória numérica 2 e filtros posteriores. Consequentemente, 37,5% e 80% são resultados condicionais do trecho indicado. Não são frequências reais de luta. O teste de SP usa o próprio chefe. A ordem crescente ou decrescente da barra visível em relação a esse recurso não deve ser presumida.

I · Um observador que meça apenas a distância final verá variação mesmo quando o sistema segue regras estáveis. Medir distância no começo da ação, antes de seu avanço. Separar entrada de luta, reentrada após troca, recuperação, alvo correndo, posição traseira e SP próprio. Não usar número de golpes individuais como número de decisões.

### O elo entre seleção e a sequência 3028
D · Nos objetivos 710000 e 711000 a seleção Kengeki exige um estado de troca reconhecido. O índice 40 nesse contexto pode ganhar peso 50 quando o temporizador 6 terminou e a **vida do próprio chefe** está em 75% ou menos. Se esse temporizador estiver em curso, o peso é zerado nesse trecho. O candidato passa ainda pela regra de recência do ataque 3028. Uma vez escolhido, o ramo substitui os subobjetivos pendentes, solicita a finalização 3028 e arma o temporizador 6 com valor 50. Outros caminhos também escrevem nesse temporizador. Não interpretar o número 50 como intervalo fixo entre duas ocorrências.

D · A regra compartilhada SetCoolTime mantém zero se o peso não for positivo. Para peso positivo, se o tempo desde o ataque ainda está dentro do limite, retorna o valor alternativo passado pelo chamador. No caso examinado, limite 15 e valor alternativo 1. Fora desse intervalo, preserva o peso recebido. Portanto, uma regra **reduz o peso** e outra pode **impedir a escolha**. A consulta de recência não transforma um peso zero em 1. Unidades e interação com pausas não foram medidas em tempo real.

M · Exemplo de sensibilidade para esse ramo, mantendo por hipótese 50 pontos de alternativas. Com peso 50 a chance seria 50%. Com 1, seria 1/51, cerca de 1,96%. Com bloqueio integral, zero. Não se confirmou um denominador constante na partida.

D · O objetivo 711000 também tem uma ação comum 40 ligada a 3085. Confundi-la com a resposta Kengeki40 faria a análise atribuir o ataque errado ao vídeo. Na variante 710300 o ramo da troca solicita primeiro 3040, depois considera dois finais diferentes, 3048 ou 3049, com um teste de distância em torno de 4,5. O nome targetDist recuperado nessa condição não basta para saber quando a distância foi amostrada. Em 711300 a resposta examinada volta a 3028. Isso impede identificar uma variante apenas por ter visto sete contatos.

**Limite da inferência.** Não ficou demonstrado que vida abaixo de 75% seja condição necessária para toda execução possível dessa animação. O achado se refere a uma atribuição de peso em uma rota específica. Também não basta estar abaixo desse limite. O efeito de troca, os outros candidatos, a memória e a possibilidade de interrupção ainda importam.

## 3 · Coruja | interrupção, geometria e punição
D · No objetivo 506000, o efeito de quebra do jogador tem uma opção específica de resposta. Um evento de quebra também pode solicitar novo planejamento. A ação 40 da seleção normal agenda uma espera de valor 0,1 e uma tentativa de ataque 3040, com alcance de aproximação parametrizado em função do raio. Não é a mesma ação 40 de Genichiro. O caminho da reação pode ser precedido por condições prioritárias.
O bloco de interrupção recusa certas respostas em escada ou sem o estado próprio 200004. O estado 3506030 interfere nas reações ao momento de defesa e ao impacto de disparo. Perder o alvo durante deslocamento lateral e sair de uma faixa observada são causas de revisão do plano. Pedir replanejamento não equivale a garantir acerto, cancelar toda animação ou já ter escolhido o próximo golpe.
D · Para alvo no setor traseiro de 180°, há faixas acima de 7, acima de 5 até 7, e até 5. Entre elas mudam os pesos relativos de virar e das opções 30 e 31. Em outro ramo, o efeito próprio 3506040 distingue distância acima de 8 da faixa mais curta. O objetivo 506001 inclui ainda observação de entrada em área. Não misturar as duas versões do Coruja.
I · Esses controles sustentam reatividade espacial. Não foi isolada uma correspondência inequívoca entre cada ramo e o golpe acima da cabeça descrito em 24. Não afirmar que o chefe lê o comando de rolar. Para refutar a hipótese de orientação contínua, comparar a primeira divergência da pose em dois deslocamentos que terminam na mesma posição, com início diferente.

## 4 · Macaco Guardião | proximidade, setores e transição
D · Em 510000 há mais de uma distribuição por distância, com limites que incluem 5, 7, 8, 12, 18 e 22 em ramos distintos. A escolha depende do estado anterior. O objetivo instala regiões de observação, incluindo setor traseiro de 120° com raio 7 ou 8 conforme a ação. Há verificações de entrada, saída e dano. Em uma ramificação, o temporizador 4 ainda ativo ou HP próprio de até 60% retira peso da opção 6.
D · Em uma faixa de distância ≥ 22, o peso nominal de 12 chega a 250 entre 450 no recorte inicial. Um filtro posterior pode zerá-lo. A ação 12 referencia 3014, com evento de projétil no quadro equivalente 190, julgamento 290. A ligação por BehaviorParam 251000290 é de tipo 1 e aponta a Bullet 51000290. A linha tem vida 3, distância 30, velocidade inicial 100 e ângulo de busca 30, mantidas as unidades da tabela. O catálogo rotula esse projétil como arremesso do Macaco Guardião. O julgamento 290 aqui não é o de Genichiro. O modelo e a variação fazem parte do vínculo.
D · O objetivo 510010 e o 510000 compartilham o modelo na leitura anterior, mas diferem em controles de região, número de consultas de espaço e caminhos de replanejamento. A contagem zero de SpaceCheck em 510000 não implica ausência de percepção espacial. As áreas observadas exercem uma função diferente.

## 5 · Isshin | assimetria dos lados e eventos
D · O objetivo 540000 consulta a contagem de execuções e o estado próprio 200050 antes de alguns ramos de posição. No setor de trás existe um limite 3,2 menos o raio do chefe. Nos setores laterais esquerdo e direito aparecem limites diferentes, 4 e 4,5 menos o raio, ambos com piso 1,5. Uma opção de peso 100 aparece no trecho esquerdo analisado, sem equivalente direto no mesmo trecho direito. Entre os sinais de interrupção aparecem disparo, impacto do disparo, dano, efeito e oportunidade de parry.
I · Orbitar em sentido contrário pode mudar o conjunto de respostas mesmo com a mesma distância aparente. Para testar, registrar o lado do chefe, não o lado da tela, e selecionar amostras em que a direção do peito esteja estável. Os parâmetros não revelam qual lado é objetivamente mais fácil. O objetivo 540300 deve ser amostrado à parte.

## 6 · Onde o Cinza já difere
D-C · Assets/BossTactics.cs usa diretamente a postura do jogador a partir de 75% e a do chefe a partir de 72%. Assets/EnemyReactions.cs observa a ação após espera variável. Assets/SpellAwareness.cs memoriza liberações concluídas. No recorte dos dez objetivos de Sekiro foram encontradas chamadas explícitas de SP próprio e nenhuma chamada GetSp ou GetSpRate com TARGET_ENE_0 literal. Isso não exclui efeitos, sinais de quebra, auxiliares nem decisões internas da engine. O 75% observado no ramo de Genichiro é vida própria. Não é validação do 75% de postura do jogador usado no Cinza.

P · Manter o comportamento atual como controle. Para o troll, registrar no futuro qual evento abriu a decisão, se houve perda de alcance, quais opções eram legais, qual foi apenas desencorajada e o instante em que a mão se comprometeu. Comparar três situações com o mesmo movimento do jogador e sementes controladas.
1. Após aparo, verificar se conservar o contato ou recuar altera a próxima ação disponível.
2. Após magia concluída, separar reação ao lançamento da reação ao impacto e da memória das últimas liberações.
3. Após quebra, distinguir a decisão de punir da validação espacial posterior. Registrar tentativas que erram sem redefinir o eixo do golpe.

Critério proposto de coerência: se a evidência visível e o estado interno permitido forem os mesmos, uma entrada privada diferente não deveria sozinha alterar a intenção antes da primeira pista observável. Esse é um alvo de design para o Cinza. Não se provou uma regra universal de Sekiro.

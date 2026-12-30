# 31 · O que os pacotes confirmam sobre movimento, defesa e chefes
Rodada 4 · 26/12/2026 · [Dark Souls III](29_DS3_Editor.md) · [Sekiro](30_Sekiro_Editor.md) · [Método e verificação](32_EditorMethod.md)

**Leitura prioritária para as próximas sessões.** As análises 21–28 registram as perguntas e as fontes comunitárias que motivaram a pesquisa. Os resultados abaixo atualizam as conclusões sobre os dados locais. A execução em jogo permanece uma camada de validação separada.

D indica dados dos arquivos instalados. M indica cálculo. E indica interpretação de nomes fornecidos pelo Smithbox ou fontes anteriores. I indica inferência. P indica proposta exclusiva para avaliação futura no Cinza. O · Sem jogo comercial executado, sem captura e sem gameplay do Cinza alterado.

## 1 · Dark Souls III | a esquiva tem mais de um relógio

**D · Proteção.** Os oito clipes de cada família compartilham a mesma assinatura de proteção e saídas no recorte medido. Em a00, família 27110–27117, o evento 0 com FlagType 8 aparece duas vezes. O primeiro intervalo vai de 0 a 26 sem requisito adicional indicado por StateInfo. O segundo vai de 26 a 32 e exige 290 na interpretação da definição. Acessório 20730 → efeito 112073000 → estado 290. Só uma linha de SpEffectParam na instalação tem esse estado. O catálogo identifica o acessório como Carthus Bloodring. A análise anterior de 533 ms havia tratado as duas partes como contínuas sem especificar a condição. A separação existe no arquivo.

|Família interpretada|Proteção base|Extensão com estado 290|Nova esquiva|Movimento|Evento 795|
|---|---:|---:|---:|---:|---:|
|Leve|433 ms|até 533 ms|700 ms|733 ms|ausente|
|Média|433 ms|até 533 ms|700 ms|733 ms|400–667 ms|
|Pesada|400 ms|até 500 ms|933 ms|1.000 ms|400–833 ms|

M · Limites em intervalos equivalentes a 60 Hz, excluindo o extremo final na conta. A média tem 267 ms entre o fim da proteção base e o primeiro sinal de nova esquiva. Na pesada são 533 ms. O evento de resistência 795 cruza parcialmente o fim da imunidade. Continuar a animação sem ser interrompido não comprova ausência de dano. A remissão de 795 para a linha 50 de ToughnessParam na média traz correctionRate 0,15 e spEffectId 6360. Não traduzir 0,15 diretamente em porcentagem de redução de dano à vida.

**D e M · Deslocamento.** O clipe 27114 percorre 4,447 unidades no eixo horizontal até o último ponto de referência. Aos 26 quadros percorreu 2,731 (61,4%). Aos 42, 3,528 (79,3%). Aos 44, 3,603 (81,0%). Restam 0,844 no clipe se continuar sem troca. Não somar essa cauda ao passo seguinte automaticamente. A variante de sentido oposto 27116 chega a 4,196 no quadro 56 e termina a 3,771. Há retorno de pelo menos 0,425. Um interpolador que obriga a distância a sempre crescer perderia esse retorno. Direções são relativas ao eixo do clipe, não ao mundo após rotação.
Comparando 27104, 27114 e 27124, a relação leve/média na curva completa é 1,139 e pesada/média 0,745. Porém, no primeiro sinal de movimento de cada uma, as distâncias são 4,364, 3,603 e 3,110. A diferença diminui entre média e pesada porque a pesada libera o passo mais tarde. O clipe sozinho não determina o deslocamento de uma esquiva cancelada.

**D e M · Marcha e corrida.** Os quatro ciclos 20000–20003 têm 41 amostras e médias líquidas de 1,499–1,511. Os quatro 20100–20103 têm 23 amostras. Ao longo de −Z, 4,012. Em +Z, 3,736. Lateralmente, 3,936–3,937. A direção de retorno fica aproximadamente 6,9% abaixo da frontal. O ciclo 20200 chega a 6,035. Em relação ao 20100, a frequência cresce cerca de 29% e o percurso por ciclo, 16%. A combinação produz cerca de 50% mais velocidade. A velocidade da raiz não revela por si só a inclinação do tronco, a aderência em rampas ou o algoritmo de IK.

**P · Comparação justa.** Em Cinza, RollDistance desloca 2,88 ao longo de 490 ms e libera Walk aos 320 ms. Nesse instante já foram percorridos aproximadamente 85% da curva. Em 27114, cerca de 81% no primeiro sinal de movimento. O principal contraste é o tempo absoluto e a forma de retomar o apoio. Medir translação residual e velocidade do pé ao reassumir controle. Não aumentar a duração do roll para 1,833 s só porque esse é o comprimento do clipe. Preservar direção da esquiva, liberação de controle e término visual como parâmetros independentes.

## 2 · Dark Souls III | compromisso e saídas

D · EquipParamWeapon 2010000 aponta para variação 2300, categoria 23. O primeiro leve de uma mão em a23, animação 30000, sinaliza julgamento 0. BehaviorParam_PC 102300000 liga a 2300000 em AtkParam_Pc. Stamina nominal 20, hitstop 0,08 s. A forma 0 referencia dois pontos 100 e 120 com raio 0,45. A forma 1 tem ponto 120, segundo índice −1 e raio 0,20. A participação exata da segunda forma em uma parede depende da lógica de colisão, não determinada pela tabela.

M · A janela do primeiro golpe termina no quadro 36. As esperas adicionais até cada autorização são 4 quadros para R1, 14 para rolar, 20 para guarda e 28 para caminhar. Equivalem a 67, 233, 333 e 467 ms. No terceiro leve o intervalo ativo termina em 30, R1 já abre em 34 e movimento só em 70. Mesmo quando dois golpes têm igual tempo de encadeamento pós-contato, a recuperação livre pode mudar.
A duas mãos os três custos nominais são 25 em vez de 20. A primeira autorização de R1 muda de 40 para 42 e a da rolagem de 50 para 60. A mesma arma altera o risco de sair da troca mais do que o tempo para continuar atacando. O deslocamento de recuo parametrizado nos três leves de uma mão é 0,6 / 0,8 / 0,9. O hitstop das seis linhas fica em 80 ms. Não há evidência nessa amostra de que o último golpe exija pausa maior.

**Conferência de 27.** As onze linhas locais confirmam os tempos publicados de preparo, união ativa e novo R1 do primeiro leve de uma mão, após arredondamento em ms. Todas as onze permitem o próximo R1 antes da esquiva, a esquiva antes do sinal de guarda e a guarda antes do movimento. Isso vale para as linhas medidas, não necessariamente para toda arma ou ramo de habilidade. Na adaga são 30/38/42/44, na Zweihander 78/96/98/104. Ambas têm seis quadros ativos. A distância temporal entre R1 e movimento passa de 14 para 26 quadros.

**P · Cinza.** Um teste isolado de compromisso deveria comparar a matriz de saídas mantendo a animação inalterada. A defesa perfeita deve depender do instante em que a guarda efetivamente puder começar. Um toque feito cedo pode conservar intenção sem ganhar uma nova janela de precisão. Ao testar o golpe final, separar deslocamento do alvo, reação do torso e hitstop. Evitar acumular aumento de todos os efeitos sem observar a legibilidade da resposta seguinte.

## 3 · Sekiro | guarda normal, deflexão e repetição

D · No grupo a50 de c0000, 203000 tem guarda 0–36 e efeito 105010 em 0–12. Assim é possível observar 600 ms de autorização nominal de guarda e 200 ms de julgamento especial no mesmo clipe. A variante 203005 mantém 36, com 6 para o julgamento. A 203006 mantém 36, com 4 para o julgamento. Em 203007 existe guarda de 36 sem esse evento. Há também variantes mais longas. A 203001 contém 24 para o julgamento e 56 para guarda. Não identificar esse clipe como ação específica só pela duração.
O campo effectEndurance do efeito 105010 é zero. Isso não significa que a janela seja nula. O intervalo foi lido na linha temporal do evento 67. Os efeitos 105020, 105021, 105022 e 105023 têm defStaminaAttackRate de 1, 0,5, 0,25 e 0,125. Essa coluna trata da taxa, não dos segundos. As razões das durações observadas 12/6/4 não são 1/0,5/0,25. Nas 65 tabelas TAE do arquivo principal do jogador, a busca por eventos 66/67 com o ID no primeiro inteiro não encontrou 105023. Em especial 203007 não demonstra aplicação explícita de 105023.
I · Os rótulos comunitários e os eventos sustentam variantes de penalização por repetição. Não estabelecem a condição exata para entrar em cada uma. Ficam abertos o peso de pressionar ou soltar, a política de reset, o tratamento de defesa aérea e o comportamento do relógio em pausa de impacto. A afirmação de que o quarto toque sempre tem zero de janela excederia a evidência.

D-C · Cinza reduz 160/96/57,6/34,56 ms por repetição aceita em 500 ms. O modelo de quatro durações do Cinza não é o mesmo conjunto de intervalos observado em a50. A principal pergunta de design passa a ser se a repetição extrema deve conservar alguma possibilidade de precisão. Não há decisão tomada.

## 4 · Sekiro | saúde, recuperação e variantes

D · Efeitos do jogador identificados em 5221–5223 usam condições de vida 75/50/25 e taxas individuais 0,75 / 0,6666667 / 0,5. Os chefes selecionados usam outros grupos. No Castelo, 71001000 traz 300605–607, condições 80/60/40 e taxas 0,5 / 0,334 / 0,4988024. O modelo de Tomoe 71100000 traz 300600–602, condições 80/60/40 e taxas 0,6 / 0,5 / 0,3333333. Confirmadas referências nos campos spEffectID da linha NPC. Não assumir idêntica curva para todos.

|Grupo|Acima do primeiro limiar|Abaixo do primeiro|Abaixo do segundo|Abaixo do terceiro|
|---|---:|---:|---:|---:|
|5221–23|1|0,75|0,50|0,25|
|300605–07|1|0,50|0,167|0,0833|
|300600–02|1|0,60|0,30|0,10|

**I e M · Hipótese de aplicação cumulativa.** As três colunas finais multiplicam sucessivamente os fatores. Não são taxas finais medidas. Embora o produto explique bem por que a taxa individual 0,4988 cresce após 0,334, o acúmulo, a igualdade exata na fronteira e a interação com estados de defesa precisam de observação. A dupla 109450 → 109451 zera a taxa de recuperação e a segunda linha dura 1 s. A tabela não prova que todo golpe aplique essa dupla.
A base staminaRecoverBaseVel de 71001000 é 60 contra 40 em 71100000, enquanto a capacidade stamina passa de 660 a 900. Sem outros multiplicadores, a razão capacidade/velocidade passa de 11 para 22,5. É uma relação entre campos, não tempo real de recuperação. Melhor medir o declive da barra em intervalos estáveis sem novo dano. Uma forma de separar multiplicação de substituição é comparar o mesmo inimigo perto de 70, 50 e 30% de vida, mantendo o estado e a fase.

## 5 · Sekiro | identidade do chefe e ritmo

**D · Duas ligações que o catálogo não resolvia.** O Coruja 1110850 em m11_01 usa NPC 50600000 e pensamento 50601000. Em m10_00, 1000900 usa NPC 50601010 e pensamento 50600000. Ambos têm logicId 506000, mas battleGoalID 506001 e 506000. Já as instâncias 1110800 e 1110890 de Genichiro reutilizam NPC 71001000 com lógica e objetivo distintos. E a variante 1110801 usa NPC 71100000. Não inferir identidade de combate por igualdade de IDs nem pelas texturas do modelo. O vínculo foi obtido em Parts.Enemies dos mapas, não por adivinhação de prefixos.

**D · Genichiro.** Em 3028 de c7100, os sete inícios ocorrem nos quadros 118, 140, 170, 194, 210, 226 e 274. Os intervalos são aproximadamente 367, 500, 400, 267, 267 e 800 ms. O primeiro instante é relativo ao clipe inteiro. O motor pode iniciar animações com transição ou deslocamento temporal. O espaçamento final é três vezes o anterior. Em c7110 os inícios segundo, quarto e quinto se antecipam dois quadros cada. O primeiro, o terceiro, o sexto e o último permanecem iguais. A sequência 8603 coincide nas duas variantes. Há variação de ritmo sem acelerar tudo uniformemente.
Nos primeiros seis eventos de 3028, os julgamentos alternam entre 290 e 291, com recuo de guarda e guarda precisa de 0,9 nas linhas acessadas. No último, o julgamento 292 muda para 1,71 e 0,5. O parâmetro de recuo em defesa precisa é cerca de 71% menor nesse final. atkPhys sobe de 32 para 96 em c7100 e de 64 para 128 em c7110. O retorno parametrizado ao atacante em c7100 dobra de 15 para 30. Em c7110 já era 30. São valores brutos, não vida perdida por um personagem específico. O sexto evento de c7100 usa o mesmo julgamento 290 do primeiro e quarto. Não foi encontrada nessa linha uma restrição exclusiva de defesa para o sexto. Não atribuir o nome público Floating Passage definitivamente a 3028 sem sincronizar uma execução.

**D · Outros chefes.** Em c5060, 3044 espaça inícios em 16/56/44/80 quadros. Em c5100, 3021 usa 90/24/34/32. Em c5400, 3080 intercala 60/12/12/12/40. A duração do trecho rápido de Isshin entre o segundo e o quinto início é 600 ms. Em contraste, oito eventos contíguos com julgamento 200 no clipe 3018 do Coruja podem representar uma ação segmentada. Na animação 100003021 de Isshin, dois eventos são simultâneos. Não contar todos como comandos defensivos necessários.

**I · O resultado da guarda depende do ataque.** Na amostra de c7100 o recuo perfeito é menor em 18 das 45 linhas e igual em 27. Em c5400 é menor em 36, igual em 60 e maior em 6. A razão é distribuição das linhas acessíveis, não frequência durante uma luta. Um deslocamento universal menor para todo parry não reproduziria a diversidade do conjunto.

**P · Cinza.** Para o troll, testar uma sequência curta com distância mantida nos elos intermediários e oportunidade de resposta vinculada à defesa final. Comparar o tempo até o primeiro contra-ataque alcançável contra o mesmo teste com recuo uniforme. Medir se a defesa perfeita facilita ficar perto e se a recuperação longa do final segue visível. Não replicar coreografia, dados ou personagens externos. A proposta usa apenas o princípio observado de separar ritmo, posição e consequência.

## Questões ainda abertas
- Como o motor seleciona e interrompe cada animação em função do comando, câmera, colisão e estado anterior.
- Quanto tempo efetivo cada defesa aceita em torno do contato com efeitos e modificadores ativos.
- Se os sinais temporais de movimentação e defesa autorizam ação no mesmo passo ou apenas no seguinte.
- Que regra dinâmica escolhe a próxima ação dos chefes. Um battleGoalID identifica o objetivo, sem revelar pesos, prioridades ou caminhos tomados.
- O que os jogadores efetivamente reconhecem sem assistência visual. Nenhum resultado acima substitui um teste de leitura por pessoas.

[Índice](00_ResearchIndex.md)

A rodada 5 amplia a leitura dos objetivos em [decisões dos chefes](34_BossDecisions.md) e [gravações públicas](35_PublicCombat.md).

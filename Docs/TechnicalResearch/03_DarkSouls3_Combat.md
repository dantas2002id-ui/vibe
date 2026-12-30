# Dark Souls III | compromisso, colisão e resposta
## Evidência
D · Mesmo build de 02. DarkSoulsIII.exe contém TimeAct, .anibnd, AtkParam_Pc, AtkParam_Npc, BehaviorParam, EquipParamWeapon, SwordArtsParam, ToughnessParam, SuperArmor, SpEffectParam e marcadores separados para efeitos sonoros e visuais de contato [19]. Não há tabelas ou timelines soltas identificadas. Não se conhece a ordem interna das consultas.
E · [T2] descreve eventos temporais que ativam comportamentos. [D3] distingue janelas de contato, cancelamento e dados por categoria com exceções por arma. O próprio estudo aponta possível diferença entre abertura do cancelamento e começo efetivo do próximo golpe. [D4] descreve resistência a interrupção dependente da ação. [D5] relata roll retido após reação de dano, evidência fraca para duração ou regra universal.
I · Um evento pode habilitar uma tentativa sem garantir acerto. Separar autorização temporal, forma espacial, alvo elegível e consequência permite balancear a mesma animação em contextos diferentes. Poise é uma pergunta sobre interromper uma ação. Postura é uma pergunta sobre abrir uma execução ao longo de uma troca. Não presumir que compartilham medidor.

## D-C · Assets/Duel.cs, Stats e Tick
Valores em segundos desde StartMove, sem freeze, sem incluir espera do botão. Alcance em unidades da simulação.

|Ação|Preparo|Ativo|Recuperação|Alcance|Avanço nominal|Dano|Primeira cadeia possível|
|---|---:|---:|---:|---:|---:|---:|---:|
|Leve 1|0,16|0,13|0,21|2,32|0,32|22|0,365|
|Leve 2|0,14|0,13|0,20|2,34|0,36|22|0,345|
|Leve 3|0,27|0,15|0,42|2,53|0,62|36|fim|
|Forte|0,44|0,15|0,44|2,64|0,54|43|fim|

- Defense.cs distingue soltar cedo de manter por 0,26 s. Sem fila ou interrupção, o forte exige cerca de 0,70 s do início da pressão até a abertura ativa. Medir do botão e do início da pose evita confundir atraso de comando com antecipação animada.
- Fila normal de 0,18 s e de 0,33 s para continuar leves elegíveis. O próximo leve requer 0,075 s de recuperação e 18 de stamina. Após retorno a Idle há ainda chainTime de 0,34 s. O giro de correção na ação termina a 65% do preparo. A retomada de passos nos últimos 0,105 s exige fila vazia.
- Stamina máxima 100. Três leves custam 54, forte 34 e roll 25. Um combo seguido de forte deixa 12 sem regeneração. Spend reinicia espera de 0,86 s. Depois a taxa é 25/s ou 8/s defendendo. A esquiva é segura em [0,04, 0,32) s. Não confundir com duração da curva.
- A simulação testa sobreposição do passo com a janela, aplica avanço e testa distância e produto escalar. O herói não exige interseção da lâmina com um volume corporal. A marca hit precede Safe e Deflect. Um contato evitado já consome a tentativa daquele pulso. Ao zerar HP o alvo entra em Hurt, com a pressão avaliada no ramo alternativo.
- Em Brawl.cs o troll exige ainda distância horizontal menor que 0,52 ao punho, ou 1,27 ao centro entre punhos no pesado. A altura é descartada. I · Em escadas isso pode aceitar um punho acima do jogador. No golpe do herói o setor pode alcançar alguém antes de a lâmina cruzar o corpo.

## P · como validar sem reescrever
1. Registrar por ação instante de entrada, aceitação, início, primeiro e último contato elegível, custo, alvo, motivo da rejeição, cancelamento, reação e retorno. Contar tempo real e simulado em separado.
2. Conservar setor amplo como filtro. Em paralelo, sem aplicar dano, comparar com cápsulas varridas entre base, meio e ponta da arma contra tronco e membros. Amostrar arcos rápidos por deslocamento angular. Guardar apenas divergências e duração de CPU. Não chamar Pose duas vezes como efeito colateral.
3. Repetir a 30/60/120 fps, lateral e frontal, beira da arena, alvo cruzando o arco, dois alvos hipotéticos e golpe começando já sobreposto. Exigir no máximo um resultado por ação, pulso e alvo. Variar entrada um subpasso antes e depois das bordas.
4. Comparar três perfis de teste com o mesmo adversário. Corte largo deve cobrir lateral, estocada deve premiar alinhamento e pesado pode resistir a impacto fraco apenas na fase declarada. A quebra de postura e a morte têm prioridade. Cancelamento defensivo durante recuperação só entra em experimento após medir a fila atual.
5. Para DS3 usar gravação autorizada com entrada visível, arma e carga registradas. Medir primeiro dano por varredura de distância, repetir em erro e bloqueio. O primeiro quadro de dano dá limite sobre contato, não toda a janela ativa. Não usar dados de PvP como relógio de PvE.

[Índice](00_ResearchIndex.md) · [Fontes](16_ResearchSources.md)

[Continuação da fase 1 · rodada 2](22_DS3_Contact.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

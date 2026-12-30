# 22 · Dark Souls III | anatomia temporal do ataque
Complementa [03](03_DarkSouls3_Combat.md). D · AtkParam_Pc, AtkParam_Npc, BehaviorParam, EquipParamWeapon, SprjChrSuperArmorModule e ToughnessParam no PE. E · Esquemas comunitários do Smithbox. O · Sem eventos por quadro extraídos do jogo instalado.

## Uma ação, várias autorizações
E · R2 descreve o primeiro ataque leve de espada longa de uma mão. São tempos publicados para um exemplo, em relógio da animação. O estudo usa reconstrução própria.

|Instante|Evento publicado|Consequência testável|
|---|---|---|
|0–167 ms|giro desabilitado|não esperar realinhamento imediato|
|167–400 ms|correção disponível|mudança de direção ainda pode alterar arco|
|333 ms|checagem genérica de entrada|o próprio autor considera incerta a relação com buffer|
|400 ms|fim da correção|aproximadamente 67 ms até ativar ataque|
|467–600 ms|evento de contato|janela nominal de 133 ms|
|667 ms|outro ataque de mão direita|67 ms após fechamento|
|833 ms|esquiva|233 ms após fechamento|
|1.067 ms|movimento pelo analógico|467 ms após fechamento|

E · D3 calcula 0,633 s para cadência sustentada 1H R1 da Long Sword. R2 atribui 0,667 s à primeira transição. A diferença de cerca de 34 ms não deve ser removida arredondando. Cadência de ciclo, primeira transição e início efetivo da execução são medições diferentes. O ataque carregado de R2 possui ramificação durante o preparo. Não confundir com o tempo para decidir se um clique vira forte em Cinza.

## Anatomia de dados, confiança por camada
1. E · TAE/DS3/Defs/Character.xml, evento 1, contém AttackType, AttackIndex, BehaviorJudgeID e DirectionType. O evento sinaliza tentativa, sem determinar dano por si só.
2. E · BehaviorParam.xml contém variationId, behaviorJudgeId, refType, refId e stamina. R2 associa variação da arma e julgamento ao comportamento. A definição permite referência indireta. Nem todo comportamento é golpe corpo a corpo.
3. E · AtkParam.xml expõe pares de pontos, raios, tipo e prioridade, sameAttackJudgmentId, HitStopTime e AtkSuperArmorCorrection. R2 propõe cápsula de lâmina e uma esfera separada de obstáculo junto à empunhadura. A hipótese de usar corpos de ragdoll como hurtboxes permanece explicitamente incerta no estudo.
4. E · Ação 224 expõe TurnSpeed e IsLockOnCheck. 236 distingue redução inicial e final do movimento. 760 contém distância de referência, faixa habilitada, ângulo e distância de chegada. A presença dessas opções não prova magnetismo num golpe específico. 300 distingue autorização antecipada de transição. 305 e 795 descrevem resistência adicional e poise.
5. E · R2 reporta pausa de 80 ms nesse exemplo. D-C · A pausa perfeita do Cinza é 79 ms. Grandezas próximas aplicadas a eventos diferentes, sem justificativa para igualar todos os impactos.

## D-C · comparação normalizada
Desde StartMove, o leve 1 de Cinza abre em 160 ms e fecha em 290. O encadeamento pode começar aos 365 ms. Intervalo ativo de 130 ms e espera posterior mínima de 75 ms. R2 aponta 133 e 67 ms no exemplo externo. A diferença maior aparece **antes** do contato e na diversidade de saídas. No Cinza a correção por Turn termina a 104 ms, com 56 ms de compromisso final. O clique solto soma sua duração ao relógio externo. Em um leve solto após 100 ms, contato nominal desde pressionar = 260 ms, fora da fila e de pausas.
O movimento residual de StartMove salva velocity para leves e fortes. A integral do termo em Tick equivale a velocidade inicial × 0,065 s. Correndo a 4,6 isso acrescenta até 0,299 unidade na direção anterior, além de 0,32 do primeiro leve orientado pela frente. Ao trocar de alvo, a soma vetorial pode produzir desvio lateral. Em parede ou perto do alvo os limites de avanço não equivalem ao limite desse impulso.
I · Alongar toda animação afetaria contato, recuperação e cadeia ao mesmo tempo. Medir separadamente preparação de ombro, transferência da bacia, travamento da mira, passagem da lâmina, desaceleração e retomada. Um ataque pode transmitir força sem alongar a janela de dano.

## Testes discriminantes propostos
- **Fila**. Variar o segundo comando em passos de um quadro. Registrar o último comando perdido, primeiro retido e primeiro iniciado. Repetir acerto, erro, defesa e colisão com parede. Comparar leve seguido de leve, giro, guarda e roll. Se apenas o contato deslocar o relógio real, descontar hitstop antes de inferir duração da fila.
- **Espaço**. Avaliar três faixas, perto da guarda, meio e ponta. Cruzar alvo estático e transversal. Uma lâmina em rotação pode atravessar o alvo entre amostras. Varrer base e ponta e subdividir pelo ângulo. Se o erro máximo de corda admitido for e e o raio do arco r, exigir r(1−cos(Δθ/2)) ≤ e. Exemplo proposto com r=1 e e=0,02 dá cerca de 23° por segmento. Não resolve por si só um alvo móvel.
- **Prioridade**. Para dois volumes simultâneos do mesmo golpe, ordenar pelo primeiro tempo de impacto e prioridade explícita. Comparar bloqueio na guarda, defesa perfeita e saída de imunidade já dentro do arco. Não pagar stamina duas vezes. Separar contatos de pulsos genuinamente distintos.
- **Poise e stagger**. Cruzar três armas de teste com preparo, trecho comprometido e retorno, mantendo idêntico o golpe recebido. Registrar HP, interrupção, deslocamento e direito à próxima ação. Repetir com segundo impacto antes da recuperação. D4 e R2 motivam separar resistência temporária do jogador e ruptura duradoura de criatura. Não presumir que a barra de postura do Cinza corresponda às duas.
- **Troca simultânea**. Simulate chama Tick do herói primeiro e só chama o inimigo sem freeze ou fim. Um empate pode favorecer o herói. Ensaiar −1, 0 e +1 subpasso em relação ao contato inimigo. Registrar se o ataque foi interrompido, apenas atrasado ou eliminado pela morte. Comparar antes de definir política de empate.

[Índice](00_ResearchIndex.md) · [Evidência estática](20_Phase1Evidence.md) · [Fontes da rodada](25_Phase1Sources.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

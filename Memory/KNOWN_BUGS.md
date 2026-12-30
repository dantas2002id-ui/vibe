# Falhas conhecidas

Nenhum relato registrado. Inclua ambiente, passos, resultado esperado e observado, frequência e estado da correção.
2026-12-24 — Corrigidos giro instantâneo ao rolar para trás e perda do comando de próximo leve no contato. Regressões cobertas por MeasureFeel e FrameCheck em Assets/DuelChecks.cs.
2026-12-24 — A rolada perdia deslocamento aos 0,36 s e travava até 0,49 s. Corrigida a curva em Duel.cs e retomada de caminhada verificada por ControlCheck.
2026-12-24 — Corrigida divisão inteira de HP nas barras do chefe e do soldado. Qualquer dano esvaziava a barra visual. EnemyHealthRatio usa divisão fracionária. Não foi reproduzida sobrevivência com HP real igual a zero. HealthCheck cobre espada, gelo, raio e barra parcial.
Resolvido na trilha — resíduo de tempo zerava a velocidade ao fim do quadro a 30 Hz. Subpassos insignificantes descartados e verificação de imobilidade proporcional ao tempo.
Corrigida elevação no meio do rolamento. O apoio foi desenvolvido para piso plano. Terreno inclinado ainda exige adaptação.
Corrigida separação da cabeça na esquiva. Removida a translação independente do crânio e reduzida a abertura lateral dos cotovelos na corrida.
Corrigidas as normais invertidas das mangas e antebraços. A ordem dos triângulos agora considera o sentido de construção do membro.
Corrigido deslizamento do ataque de avanço com posição de apoio baseada no trajeto efetivo limitado pelo alvo. Teste de apoio em piso plano.
Na estocada e no avanço a lâmina ainda pode atravessar o jogador durante o impacto. O teste de conectividade do troll cobre a superfície do corpo, não colisão completa da arma, presas ou demais detalhes. Pode ocorrer fusão visual quando superfícies de pele se tocam.
A espada do troll foi retirada. A guarda do jogador e o modelo do troll ainda podem se sobrepor visualmente em alguns ângulos. O limite para punhos mede a distância horizontal ao eixo, sem testar todos os triângulos do jogador.
Corrigidos os saltos da mão na saída da guarda e o avanço sem passo da execução. O teste de apoio mede o calcanhar virtual no piso plano entre 0,37 e 0,99 s.
Estudo de realismo mantém parte da geometria angular. A textura facial é frontal e a iluminação de contato é aproximada.

Laboratório isolado. A leitura esparsa de IK em lote foi corrigida com AlwaysAnimate e tempo controlado. As bordas de materiais e o apoio dos pés ainda exigem revisão.

FieldLab. A primeira passagem de IK usava pulso em vez de palma e não cobria toda a sola. Correções e medições em CharacterValidation.md. Avaliar bordas do cabelo, colete, apoio longitudinal, punhos extremos e custo do conjunto antes da migração.

Cautious em 72 retornou falso no teste de editor apesar de corte armazenado igual. Investigar precisão antes de mudar produção.

- Em editor o chefe só entra em cautela acima de 72 exatos. O setor do finalizador vertical cobre laterais sem contato estimado. Ver Docs/TechnicalResearch/ComparativeResults/Contact.md antes de alterar regras.

- AdvanceDuel perde até 25 ms no quadro de impacto a 30 FPS na amostra. Correção isolada mudou 14/576 defesas com entrada por quadro. Validar eventos externos antes de migrar.

- Em 13 de 178 pedidos de esquiva antes do forte enfileirado o ataque foi cancelado mas a esquiva expirou. Ver ensaio Cancel em Docs/TechnicalResearch/ComparativeResults/Contact.md.

- No percurso padrão do FieldLab a medição contínua revelou picos de 406 mm em contato e 109 mm de penetração. Ensaios alternativos apenas em editor.

- Pico de flexão do joelho de 3977,679 graus/s na inversão a 120 Hz e largura assinada negativa nos giros do FieldLab experimental. Captura de tempo de GPU do editor indisponível. Ver Docs/TechnicalResearch/Experiments.
FieldLab, alvo de apoio excede alcance no cruzamento a 120 Hz. Ver Docs/TechnicalResearch/ComparativeResults/Reach.csv.

Atualização do alcance no FieldLab. Corrigido no roteiro medido mediante transferência de peso. Ainda existe aceleração brusca do quadril após a troca de lado e assimetria entre os sentidos. O ensaio não garante ausência de contato de roupas, de joelhos ou de rotações intermediárias não lineares.
Na trilha houve aumento do deslizamento acumulado a 30 Hz, de 8 para 20 mm. Na defesa por quadro a ordem de processamento pode aceitar toque posterior ao instante nominal do golpe. Alternativas só no laboratório.
Na segunda grade de perseguição, oito decisões diferem entre 120 e 240 passos por segundo em cada política. Investigar os limites temporais e de distância. Não supor equivalência entre frequência do método e FPS.

Contagem experimental após o passo perdia 45 de 8.388 avanços por troca imediata para Punish ou Stun. Corrigida no instante da colisão. A repetição contra recuo contínuo ainda é uma limitação da IA original.

Na rota alternativa a 60 Hz o controle penetrou 18,5 mm no degrau. Algumas propostas perdem apoio ou excedem o alcance. Não integrar apenas com base em menor deslocamento. Em Approach a expiração e o alcance podem mudar de ordem com o passo. Ver Docs/TechnicalResearch/Experiments/Boundary.md.

O contato pode ser amostrado após encerrar a janela. Há sensibilidade à aceleração e à fase da simulação. No laboratório o controle penetrou o piso em 36,99 mm em diagonal. Ver Experiments/TurnStudy.md e Cadence.md em Docs/TechnicalResearch. Sem correção publicada.

### 2026-12-29 — Trajetória e defesa no editor

Assets/ResearchVariable.cs e Assets/ResearchDeadline.cs acionados por DuelResearch, com sondas condicionais em Duel e Defense. Quatro contatos extras em uma soltura e três parries tardios no controle. Prazo absoluto acertou 832/832 testes de pressão única. Ver Docs/TechnicalResearch/Experiments/Variable.md. Falta validar repetição, interrupção e consumo. Sem integração.

- FieldLab ainda apresenta folga varrida não positiva em cinco dos seis percursos Reserve. Investigar 6,020 s na rota direta e 2,853 s na inversa. Ver Docs/TechnicalResearch/Experiments/Switchback.md.

- Na rota Zigzag com Damped ainda ocorreu interseção de botas a 30 Hz e falha de alcance a 120 Hz. As alternativas de laboratório precisam verificar custo de aceleração antes de adoção.

- Diferença de flexão e desvio do joelho permanece após alinhamento pela metade do balanço. Maior desvio em F invertido a 60 Hz. Causa ainda em investigação.

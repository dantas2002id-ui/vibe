# Sekiro | defesa como sequência de decisões
D · C/common/Sekiro, build 5794815, sekiro.exe 1.6.0.0. Cinco pares Data1–5, pack.dat, áudio e vídeo. Data1.bdt começa por 44435800. Isso identifica apenas o prefixo. Em 19 aparecem JustGuardParam, Deflect, GuardBreak e TimeAct. O teste por substring não prova que GuardParam seja uma tabela independente de JustGuardParam.
E · [S1] distingue pressão por ataque bloqueado e dano à vitalidade sem guarda. Desviar no instante do contato pressiona o oponente. Uma sequência pode exigir várias respostas antes do contra-ataque. Vitalidade baixa retarda recuperação. A execução tem oportunidade limitada. [S2] recomenda alternar ataque e deflexão para negar descanso. [S3] discrimina recuos de contato direto, guarda e guarda precisa nos campos knockbackDist_DirectHit, knockbackDist_Guard e knockbackDist_JustGuard. São definições externas, sem valores locais lidos.
I · Separar deslocamentos preserva a distância necessária para o próximo elo. Um deflect não precisa atordoar nem interromper o agressor. Reservar “parry” no vocabulário do Cinza para a defesa precisa já indicada na HUD. Interrupção e direito a contra-ataque são efeitos independentes. Não foram confirmadas janela absoluta, curva de penalidade por spam ou fila defensiva interna de Sekiro.

## D-C · Defense.cs, Posture.cs e Duel.cs
- UpdateDefense consome parryTap mesmo fora de Idle/Block. Não há fila defensiva persistente nessa rotina. Comando pendente ou ataque pressionado pode cancelar a janela. Deflect exige Block e produto escalar ≥ 0,42, cerca de 65° de meia abertura. A imunidade é testada primeiro em Tick.
- Tentativas dentro de 0,5 s dão janelas nominais de 160, 96, 57,6 e 34,56 ms, com teto de três reduções. Acerto zera penalidade e janela. São tempos do Cinza. Se o jogador mantém guarda, o fim da janela ainda permite bloqueio.
- Uma pressão 36 de pesado consome 36 em guarda. Com desvio perfeito consome 6,84 sem permitir quebra naquele contato e devolve 29,88 ao chefe. A barra do defensor pode ficar cheia. Um bloqueio comum posterior pode quebrá-la. Recuo de guarda 2,2 ou 7 se romper. No perfeito é o adversário que recebe impulso de 1,9.
- Clash aciona faísca, pausa de 79 contra 38 ms e shake de 0,11 contra 0,05. Testar separadamente som de impacto, timbre de defesa precisa e confirmação de quebra. Os valores de Clash não demonstram diferenciação sonora.
- Recuperação só em Idle/Block. quiet acumula antes do teste de estado, portanto o tempo da ação já pode contar. Após 1,1 s em repouso ou 0,48 s em guarda, taxas base 11,2 e 23,2 por segundo.

|Vida restante|Fator|Repouso/s|Guarda/s|
|---|---:|---:|---:|
|acima de 75%|1|11,2|23,2|
|acima de 50 até 75%|0,68|7,616|15,776|
|acima de 25 até 50%|0,37|4,144|8,584|
|até 25%|0,14|1,568|3,248|

## P · ensaio com oráculo definido
1. Fixar distância, orientação e stamina. Variar o comando em torno do contato e registrar frame de entrada, consumo, mudança de estado, contato, freeze e devolução da agência. Repetir soltando, segurando e repetindo no vazio. Incluir dois taps no mesmo quadro para detectar perda de bordas.
2. Partir de postura 99, receber pesado perfeito, em seguida comum. Esperar barra 100 sem stun no primeiro e quebra no segundo se não houve recuperação. Repetir com chefe a 75 de postura para testar quebra do atacante. Validar que não continue um pulso cancelado.
3. Comparar quatro golpes defendidos e quatro desviados. Pressão bruta 20+20+20+31 = 91, retorno perfeito acumulado 75,53 e custo protegido 17,29 se todos conectarem. O recuo pode tirar o próximo golpe de alcance. Registrar esse caso como mudança espacial, não falha de timing.
4. Testar entrada no fim da recuperação. Se houver perda recorrente, experimentar reter apenas intenção de guarda até o primeiro passo permitido, preservando o instante original para precisão. Nunca conceder novo tempo perfeito a um toque antigo.
5. Distinguir resposta a corte, estocada e agarrão pela preparação do corpo. Testar guarda, desvio preciso e evasão lateral com e sem HUD. Usar faísca curta e som no contato. Preservar ausência de barra de antecipação e de cor anunciando ataque.

[Índice](00_ResearchIndex.md) · [Fontes](16_ResearchSources.md)

[Continuação da fase 1 · rodada 2](23_Sekiro_Deflection.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

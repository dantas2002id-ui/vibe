# 23 · Sekiro | a troca entre atacante e defensor
Complementa [04](04_Sekiro_DefenseAndParry.md). Build 5794815. O · Sem medição direta. Separar a regra pública, o modelo do editor e a estimativa comunitária.

## O que a defesa decide
E · Yamamura descreve a possibilidade de avançar contra a postura durante a ofensiva inimiga [R5]. A orientação oficial [S1–S2] associa perda de vitalidade a recuperação mais lenta e admite vários desvios antes de contra-atacar. Logo, ler um contato exige saber se a iniciativa mudou, se o atacante ainda tem continuação e se a distância permite a resposta.
D · No PE há JustGuard, Deflect, HitEffectSeJustGuardParam e HitEffectSfxConceptJustGuardParam. A última dupla distingue nomes relacionados a som e efeitos visuais. Não estabelece qual recurso toca nem a intensidade. A busca de JustGuardParam da rodada anterior também encontra o sufixo desses nomes. Não foi encontrada definição autônoma homônima no diretório de definições SDT verificado.
E · Leitura de PARAM/SDT/Defs no Smithbox 3.0.0.

|Pergunta|Evidência externa|O que permanece aberto|
|---|---|---|
|É permitido defender?|AtkParam guarda disableGuard e disableJustGuard por atributo 0/1|quais ataques e defesas combinam em cada linha|
|Quem reage?|deflectAction e justDeflectAction, deflectedAction e justDeflectedAction|em qual instante cada estado substitui a ação|
|Quem perde pressão?|repelVictoryStamDamage_Attacker, repelLostStamDamage_Attacker e repelLostStamDamage|significado numérico final, escala e modificadores|
|A ruptura muda a animação?|doesBreakRepelStamDamage descreve transição associada à ruptura por repulsão|exceções por ataque e chefe|
|O que significa parry?|isDisableParry e staminaDamageAttackHitParry coexistem com campos de JustGuard|não equiparar parry por contato e desvio oportuno apenas pela tradução|
|Quanto espaço resta?|AtkParam distingue knockbackDist para acerto, guarda e JustGuard. NpcParam separa taxas conforme jogador ou inimigo|não deduzir produto ou prioridade entre parâmetros|
|Como se recupera?|NpcParam inclui staminaRecoverBaseVel e SpEffect inclui staminaRecoverChangeSpeed e staminaRecoverSpeedRate|a curva de vitalidade e ordem das modificações não foram recuperadas|

I · Termos internos de stamina podem cobrir fenômenos apresentados como postura. Não há evidência de que cada campo corresponda à barra visível. O desenho mais útil para Cinza é considerar separadamente os dois participantes. Um acerto perfeito pode repelir, abrir oportunidade curta, romper ou simplesmente manter a cadência.

## Tempo, repetição e incerteza
E · R4 atribui a janela inicial a 6 intervalos de 30 Hz, equivalentes a 12 de 60 Hz ou aproximadamente 200 ms. A mesma resposta relata penalidade cumulativa associada à soltura recente, restauração após sucesso e recuperação depois de tempo sem soltura. O relato sobre limite zero e 30 quadros sem soltar carece de confirmação independente da base temporal. Não transformar em especificação. A entrevista R5 não dá duração.
D-C · No Cinza a penalidade ocorre em nova pressão aceita dentro de 500 ms. Não depende diretamente da soltura. A primeira janela é 160 ms, 9,6 intervalos a 60 Hz. A quarta é 34,56 ms, 2,07 intervalos a 60 Hz ou 1,04 a 30. O número de amostras possíveis varia com a fase do quadro. Update lê uma vez, Simulate subdivide. Freeze consome tempo antes de UpdateDefense. O relógio de segurar ataque em MouseActions usa dt de Update, portanto pode avançar enquanto o relógio defensivo não avança.
D-C · Pressionar direita limpa ataque pendente antes de verificar se a guarda está disponível. No mesmo Update, espaço ou magia podem repor pending. UpdateDefense consome o tap, avalia elegibilidade e pode anular a defesa se houver ação. Um botão ainda mantido quando termina a recuperação pode entrar em bloqueio sem janela perfeita. Em Block um desvio bem-sucedido zera parryTime e parryLock. Para outra defesa precisa é necessária nova borda.

### Ensaios que distinguem explicações
|Par controlado|Manter igual|Diagnóstico|
|---|---|---|
|mesmo instante de nova pressão, variar duração da guarda anterior|impacto e intervalo entre pressões|se mudar, investigar tempo desde soltura|
|mesma soltura anterior, variar início da primeira pressão|segundo toque e contato|se mudar, investigar tempo desde pressão ou duração|
|duas tentativas vazias contra dois sucessos|intervalo entre toques|isolar restauração por acerto|
|soltar e manter no fim da recuperação|mesmo instante inicial|separar guarda contínua de retenção de toque|
|dois impactos com um toque e depois dois toques|trajetória e tempo do ataque|distinguir consumo da janela de imunidade por contato|
|mesma sequência em postura baixa e cheia|vida, distância, dificuldade e equipamento|separar custo protegido, ruptura e animação|

P · Registrar quadro do botão, começo da pose, primeiro efeito de contato, reação dos dois corpos, som, HP, postura e próxima ação. Uma imagem de faísca não basta para inferir resposta. Em vídeo de 60 Hz cada intervalo tem 16,67 ms. Dois eventos localizados apenas por primeiro quadro visível admitem diferença com incerteza de até um intervalo para cada lado, antes de latência do controle. Sem entrada visível reportar apenas intervalo entre sinais audiovisuais.

## Cinza | quebra e execução revisadas
D-C · O limiar de 25 de stamina se aplica na tentativa de sair do Stun. Não precisa estar disponível no instante da quebra. Tick encerra stun por tempo em 0,84 s. Contato nominal da punição em 0,705 s. A simulação consulta stamina antes de regenerar naquele passo. A partir de 0,40 s pode trocar stun por roll, desde que exista comando válido. A imunidade começa 40 ms depois e termina em 320 ms. Para cobrir o impacto por imunidade isolada deve valer 0,04 ≤ 0,705 − início < 0,32. Interseção com a saída permitida resulta em aproximadamente [0,400, 0,665] s. A geometria pode salvar fora dessa faixa.
I · Aproximação contínua com espera restante r e stamina s na quebra, sem pausa ou outro gasto. Primeiro tempo de disponibilidade para s abaixo de 25 é r + (25−s)/25. Usar o maior entre esse valor e 0,40. Se s já for suficiente, r não importa.

|s inicial|r em s|Saída mais cedo|Cobertura nominal com novo comando|
|---:|---:|---:|---|
|25|0,86|0,400|sim|
|24|0|0,400|sim|
|24|0,60|0,640|sim, pouca margem|
|24|0,70|0,740|tarde para imunidade|
|15|0,25|0,650|sim, na borda|
|8|0|0,680|tarde para imunidade|

P · Ensaiar a grade com comando novo e com comando aos 0,20 s. A fila de 180 ms deste último tende a expirar antes da primeira saída. Medir fase relativa entre os relógios do chefe e do jogador, posição após deslocamento e direção. Classificar derrota em recurso indisponível, comando expirado, direção, contato tardio ou ausência de ação possível. Não alterar custo sem observar frequência desses casos.

[Índice](00_ResearchIndex.md) · [Evidência estática](20_Phase1Evidence.md) · [Fontes da rodada](25_Phase1Sources.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

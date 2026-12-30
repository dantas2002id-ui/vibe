# Decisões

2026-12-23 — O usuário escolheu Unity, 3D com estética pixel art, combate isométrico soulslike e prioridade para movimento, combate e visual. Casa adiada. Para o teste local foram usados Unity 6000.7.1f1 e URP, sem compromisso de plataforma final.
2026-12-23 — Indicar o alvo travado e remover a barra de antecipação por solicitação do jogador. Manter compromisso com a animação e aceitar comandos perto do final da recuperação.
2026-12-23 — Combo de três leves com terceiro mais forte e leitura do inimigo apenas por movimento. Câmera sobre o ombro em avaliação, sem decisão definitiva sobre substituir a isométrica.
2026-12-24 — Q para dardo de gelo e E para raio místico vermelho. Custos, recargas e efeitos secundários provisórios.
2026-12-24 — Ataque forte segurando o botão do leve por solicitação do jogador. Botão direito para defesa e parry, tempos e custos em avaliação.
2026-12-24 — Postura inspirada em Sekiro com barras por tipo de combatente. Substitui quebra de guarda por resistência e atordoamento automático em cada parry. Investida e sequência rápida solicitadas. F2 e balanceamento são escolhas do protótipo.
2026-12-24 — Dobrar a vida de ambos os inimigos, manter vitória por vida ou execução e reduzir em 20% a taxa de recuperação de postura. Aplicada ao jogador e inimigos. Frequências de reações são provisórias.
2026-12-24 — Alvos médios aproximados de 50% de bloqueios comuns e 6 a 10% de parries entre contatos de espada. Manter aberturas e variação entre duelos. Sem cota por luta.
2026-12-24 — Chefe varia ataques por distância e postura, aumenta agressividade contra jogador à beira da quebra e tenta causar 80% da vida máxima com execução evitável. Limiar e tempos são parâmetros de teste.
2026-12-24 — Dar peso às duas execuções e adaptar apenas o chefe a uso frequente de magia. Janela de 9 s e intensidade são parâmetros experimentais.

## 2026-12-24 — Direção visual
Manter combate 3D em floresta medieval de fantasia sombria, com protagonista humanoide de armadura e acabamento pixel art por shaders.
Adaptar a referência do protagonista sem armadura preservando o estilo 3D pixelado atual e a armadura dos adversários.
Preservar o movimento do Errante ao refinar a anatomia. A malha acompanha as poses existentes sem alterar a cinemática nem os tempos de combate.

Compartilhar a lógica de movimento do Errante com os inimigos. Preservar o alcance, os tempos dos ataques e as decisões da IA ao ajustar a pose.

Para avaliar a origem da rigidez das animações, o chefe de teste usa um troll sem armadura. O soldado permanece disponível em F2. A aparência definitiva do chefe segue em aberto.

Manter o Troll da Mata sem arma. A agressividade vem de golpes encadeados e avanços com o corpo. Preservar defesa, parry e esquiva do jogador e a espada do soldado.

O laboratório de personagens fica isolado do protagonista conforme solicitado. Mantido URP. A validação do modelo experimental não autoriza sua adoção no combate.

A solicitação de validar primeiro em cena experimental foi atendida com FieldLab separado do Lab anterior. Nenhuma adoção no combate foi decidida.

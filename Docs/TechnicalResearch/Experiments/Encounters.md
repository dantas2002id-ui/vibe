# Perseguição em lutas completas

A grade de [perseguição](Pursuit.md) terminava na decisão de atacar. Aqui o controlador do Cinza resolve o duelo até a primeira morte ou 60 s. A arena tem raio de 7,1 m. Consideramos borda a posição do jogador acima de 6,95 m do centro. Cada passo avança 1/120 s do relógio de teste, incluindo congelamento de impacto. Os perfis são automatizados. Nenhuma medida representa a habilidade de uma pessoa.

## Reprodução

Na raiz do projeto executar DuelResearch.Encounters pelo Unity em batch sem -quit, registrando Logs/FieldEncounters.log. Depois rodar VerifyCurrent.ps1. Os CSV ficam em ComparativeResults. O roteiro está em Assets/ResearchEncounters.cs e as intervenções só existem no editor durante o ensaio.

- Sementes 401–464. Encounters compara a regra 0 original à 7 em aproximação, diagonal e recuo com magia. EncounterRange testa 8 e 9 no recuo. EncounterPaths cruza mais duas trajetórias com as quatro regras.
- Sementes novas 701–764. MemoryTrial compara as mesmas quatro regras e a regra 10 em cada perfil com magia. A ordem das regras foi invertida. São 1.024 duelos exploratórios e 960 adicionais.
- As decisões de entrada têm o mesmo calendário por semente, com direção relativa aos lutadores. O recuo é contínuo em mage. Weave repete 210 passos de recuo, 180 de aproximação e 90 laterais. Orbit combina lateral com uma componente radial alternada. A cada quatro decisões há uma tentativa de magia. Desvios, interrupções, recursos e morte mudam as ações concretizadas e a sequência futura de sorteios.
- A regra 7 estende uma vez a primeira intenção elegível conforme o estudo anterior. As regras 8 e 9 restringem o início de avanços consecutivos sob pressão de magia de 5,68 m para 4,60 ou 3,65 m. A regra 10 mantém registro dos lançamentos, mas zera a resposta ao histórico em velocidade, seleção, reação e esquiva. Ela mede o conjunto desses efeitos.
- O instante da terceira magia é a primeira liberação com três registros vivos na memória de nove segundos. nextAfter mede o próximo início de golpe, mesmo que a memória expire. response exige pressão plena e pode ocorrer numa sequência posterior. Tempos ausentes ficam em -1 nos dados brutos. Medianas de tempo incluem apenas respostas observadas. A duração máxima censura o desfecho.
- HitsMin usa contatos com perda de vida por tempo total. As diferenças pareadas usam a média das taxas individuais por semente. Os intervalos descritivos de 95% reamostram pares de duelos, 2.000 vezes na exploração e 4.000 na segunda bateria. Não há correção para comparações múltiplas. Execuções ficam fora da contagem de ataques comuns e podem encerrar a luta. Uma sequência rápida pode produzir vários contatos.

## Resultado da primeira proposta

Na exploração, a regra 7 interferiu em 73 de 192 lutas. Houve 427 → 438 repetições, todas no recuo com magia, e 48 → 54 lutas sem desfecho. A diferença mediana entre os grupos no tempo até um ataque com pressão plena foi de 975 para 1.258 ms. Nas 46 sementes com resposta nos dois grupos, a média das diferenças foi de +247 ms.

No segundo conjunto o recuo teve 446 → 421 repetições e a taxa agrupada de contatos com dano passou de 2,38 para 2,78 por minuto. Isso inverte o sentido da diferença inicial de 2,80 para 2,62. A vantagem observada na grade curta não se sustentou de maneira consistente em luta completa. Manter a política original.

## Memória e distância

Nas sementes 701–764, com recuo, o troll repetiu 446 de 673 oportunidades com memória e 376 de 568 sem ela, cerca de 66% nos dois casos. Entre os que chegaram a atacar após a terceira magia, a mediana foi de 967 ms com memória e 1.625 ms sem ela, com 45 e 44 respostas. Em trajetória alternada houve 28 repetições com memória e 19 sem ela. Em movimento lateral, uma e zero. Não se pode isolar o efeito da parede com esses perfis. Além da trajetória, variam as oportunidades de lançar, a duração do combate e os resultados das ações.

Restringir a distância do segundo avanço somente sob pressão de magia reduziu as contagens de repetição nas duas baterias. Na segunda, as regras 8 e 9 geraram 367 e 317 repetições, com 51 e 41 contatos desses golpes contra 38 do controle. O intervalo pareado da taxa de dano inclui zero para ambas. Em movimento lateral nenhuma das duas mudou o resultado em qualquer das 64 sementes novas.

## Geometria do golpe

RushTrace registra um evento por avanço. RushAudit confere os totais por duelo. A ordem de classificação em RushSummary é encerramento antes da janela, nunca dentro de 2,16 m, ausência de ângulo elegível, punho a pelo menos 52 cm no plano ou contato. O valor 99 significa distância não medida. A pose é consultada pela colisão existente. Não há segunda avaliação de animação. Deslocamento lateral absoluto e recuo projetado usam o eixo inicial até a primeira amostra ativa. O golpe conserva sua direção.

Nas 446 repetições do recuo com memória original na segunda bateria, três terminaram antes da janela, 316 nunca alcançaram o alvo, três falharam pelo ângulo, 86 pela separação do punho e 38 tocaram. Entre as 383 iniciadas junto à borda, as medianas foram 5,08 m de separação inicial, 1,04 m lateral e 1,05 m de recuo até o início da janela. Ampliar a mão ou a área de impacto não resolveria a principal causa medida.

## Auditoria do contato

Nos primeiros 8.388 avanços, conferir guard.hit depois do passo omitia 45 contatos. Comparando as mesmas chaves após mover a coleta para a colisão em Duel.cs, 40 iniciaram Punish e cinco passaram a Stun. StartMove limpa hit em ambos. A leitura de parry e bloqueio agora ocorre em Deflect, mesmo com postura quebrada. A liberação é registrada em RememberSpell. A falha era do instrumento. Nenhuma alteração nas regras de dano. A coluna other registra toque sem perda de vida nem defesa registrada. safe identifica invulnerabilidade na colisão de avanço. O conjunto inteiro passou pela medição corrigida.

## Decisão a partir do movimento observado

Mais 768 duelos nas sementes 1001–1064, registrados em Observed.csv. Para um segundo avanço, a regra 11 estima a velocidade do jogador pelo deslocamento nos 200 ms anteriores. Reduz o limite de 5,68 m em 0,73 vezes a velocidade de afastamento e 0,35 vezes o módulo da velocidade lateral, respeitando 3,65 m. A regra 12 usa 4,25 m fixos. A 13 aplica a 11 com teto de 4,65 m. Independem da memória de magia. Nenhuma redireciona o golpe após a decisão.

| Recuo | Repetições / oportunidades | Toques nas repetições | Contatos com dano por minuto | Próximo ataque após três magias | Respostas / exposições |
|---|---:|---:|---:|---:|---:|
| Original | 408 / 645 | 61 | 3,14 | 825 ms | 47 / 48 |
| 11 | 280 / 535 | 51 | 3,23 | 1.417 ms | 41 / 41 |
| 12 | 211 / 480 | 34 | 2,99 | 1.342 ms | 40 / 40 |
| 13 | 239 / 490 | 49 | 3,21 | 1.175 ms | 40 / 41 |

Com a regra 13, a proporção de repetições tocando o alvo subiu de 15% para 21%, com menos contatos em números absolutos. O intervalo da diferença pareada de dano vai de −0,50 a +0,93 contatos por minuto. Nenhuma das três alterou o perfil lateral. O número de exposições mudou, portanto a diferença entre medianas não identifica um custo causal por lançamento. As novas regras são propostas e ficam restritas ao laboratório.

No total há 2.752 duelos e 11.680 avanços. O próximo teste deve sincronizar o estado na terceira liberação, manter a direção comprometida e separar latência de início e tempo até o primeiro contato. Medir também variação entre sementes e perdas por morte ou fim do ensaio.

## Mesma situação na terceira magia

DuelResearch.Matched e MatchedAudit.cjs usam 128 sementes novas de 1501 a 1628 por perfil em quatro condições, 1.536 execuções adicionais. A regra original vale até o fim do passo da primeira liberação com três registros ativos. O teste compara instante, pontos de vida, posições, ação e idade da ação do troll, plano, último golpe, espera e número de ataques prévios. Se não há exposição, o desfecho deve coincidir. Há 93 recuos, 56 alternâncias e 54 trajetórias laterais com exposição. A memória já afetou a decisão no passo de liberação.

A partir do passo seguinte, 10 desliga a resposta futura à memória, 13 aplica a restrição de movimento e 16 espera o primeiro ataque começar antes de aplicar a 13. A primeira decisão da 16 deve coincidir em instante e tipo com a original. A coleta termina após seis segundos, morte ou limite de 60 s. Ignoram-se contatos de golpes iniciados antes ou no passo da exposição. O primeiro toque inclui bloqueio, parry ou invulnerabilidade e pode vir de um golpe posterior. A coluna damage registra o tempo até perda de vida por golpe comum. Em MatchedSummary as medianas consideram ocorrências observadas. A diferença restrita atribui 6 s a eventos ausentes, inclusive quando a observação terminou cedo. É um indicador operacional sensível a truncamento.

| Recuo, 93 casos | Início mediano | Inícios até 1,5 s | Repetições / inícios | Duelo com toque | Duelo com dano | Mortes do jogador |
|---|---:|---:|---:|---:|---:|---:|
| Original | 1.083 ms | 54 | 70 / 216 | 37 | 34 | 0 |
| 10 | 1.825 ms | 38 | 32 / 144 | 31 | 27 | 0 |
| 13 | 1.325 ms | 51 | 50 / 201 | 41 | 39 | 3 |
| 16 | 1.083 ms | 54 | 60 / 208 | 38 | 36 | 2 |

Na regra 16 houve dois ganhos e uma perda de contato por semente em relação ao controle. As 56 alternâncias e 54 trajetórias laterais mantiveram os indicadores originais. Não há evidência suficiente de benefício para o jogador. A regra 13 merece cautela pela demora e pelas mortes. Manter as duas como propostas.

## Recuo parcial e limite da arena

29/12/2026. DuelResearch.Retreat, Rim e Space geraram 1.024 duelos cada. Em cada lote há 128 sementes, quatro durações de recuo e duas políticas. Após liberar a terceira magia registrada, o jogador continua recuando por um intervalo fixo e passa a circular lateralmente. A regra 16 conserva o primeiro ataque e só então adota a regra 13 para limitar o alcance de decisão de avanços repetidos. As coordenadas e demais campos do instantâneo antes da mudança são conferidos por RetreatAudit.cjs. Observação de até 6 s, incluindo pausas. Contato pode incluir parry, bloqueio ou esquiva. Dano exige redução de vida.

Em Retreat foram expostas 94 das 128 sementes 2101–2228. Recuos de zero e 0,5 s não mudaram os desfechos registrados. Com 1,5 s apenas uma linha mudou e os totais de contato e dano ficaram iguais. Em 6 s a repetição caiu de 70 para 59, com 37 para 39 duelos com toque e 33 para 34 com dano. Quatro ganhos de toque e duas perdas. Mortes permaneceram em três.

Rim e Space usam o mesmo conjunto novo de 2501–2628. As 104 sementes expostas incluem 96 com posição do jogador além de 6,95 m na terceira magia. Em Space o limite de posição e o teste de borda da esquiva mudam juntos de 7,1 para 40 m após o instantâneo. Nenhum quadro observado nesse lote chegou a 15 cm do limite maior. A mudança diz respeito à simulação de duelo no editor. O cenário visual não foi ampliado. A posição inicial já reflete o confinamento anterior.

|Raio e recuo|Repetições controle → 16|Duelos com toque|Duelos com dano|Primeira alteração perto da borda / alterados|
|---|---:|---:|---:|---:|
|7,1 m · 2,5 s|49 → 48|72 → 71|66 → 64|6/10|
|7,1 m · 3,5 s|58 → 54|70 → 71|64 → 63|15/21|
|7,1 m · 4,5 s|71 → 60|54 → 60|51 → 54|20/28|
|7,1 m · 6 s|79 → 60|43 → 44|39 → 39|25/31|
|40 m · 2,5 s|62 → 57|40 → 36|36 → 34|0/15|
|40 m · 3,5 s|77 → 71|26 → 23|23 → 21|0/23|
|40 m · 4,5 s|94 → 82|27 → 23|22 → 20|0/35|
|40 m · 6 s|83 → 68|19 → 18|15 → 16|0/25|

Em 4,5 s, sete ganhos e uma perda de contato com a borda próxima viraram um ganho e cinco perdas com espaço livre. O efeito do ajuste depende do espaço disponível. Menos repetições também podem acompanhar menos ataques totais. Em 6 s no espaço aberto os inícios caíram de 150 para 137. A mediana apenas entre contatos observados caiu de 3.100 para 2.092 ms, mas a diferença restrita piorou 28 ms. Não recomendar a troca de IA com estes resultados. Testar a hipótese de restringir o ajuste ao recuo já limitado pela borda, com sementes novas. Evitar interpretar as quatro trajetórias da mesma semente como participantes independentes.

## Ajuste limitado à borda

DuelResearch.EdgeOnly repete o teste com 192 sementes novas de 3001 a 3192, três regras, quatro durações de recuo e dois limites de posição. Foram 4.608 duelos. Das 192 sementes, 150 atingiram a exposição. A regra 17 só aplica a restrição da 16 quando o jogador está a menos de 15 cm do limite. A ativação considera a posição, mesmo se o jogador já tiver parado de recuar. Não consulta comandos futuros.

|Recuo em 7,1 m|Repetições controle / 16 / 17|Duelos com toque|Duelos com dano|Mortes do jogador|
|---|---|---|---|---|
|2,5 s|72 / 70 / 71|98 / 99 / 99|84 / 86 / 85|6 / 6 / 6|
|3,5 s|92 / 83 / 86|84 / 86 / 85|75 / 75 / 74|7 / 7 / 7|
|4,5 s|108 / 97 / 100|68 / 70 / 72|61 / 63 / 64|4 / 5 / 5|
|6 s|119 / 99 / 101|59 / 58 / 59|55 / 51 / 52|5 / 5 / 5|

Em espaço livre a regra 17 nunca interveio e os registros coincidiram com o controle. Na arena a regra 17 diminuiu as repetições nos quatro percursos, mas também reduziu os inícios de 335 para 319 em 6 s. Houve três duelos a menos com dano nesse perfil. A direção do efeito da 16 no toque em 6 s também mudou entre os lotes. Não há base para mudar o balanceamento. Comparar percepção de variedade e pressão antes de considerar adoção. Registros em ComparativeResults/EdgeOnly.csv e EdgeOnlySummary.csv, conferidos por RetreatAudit.cjs.

# 35 · Sekiro | decisões e ritmo em combate real

[Índice](00_ResearchIndex.md) · [Decisões da IA](34_BossDecisions.md) · [Medições locais](30_Sekiro_Editor.md)

## O que a gravação permite testar

A sequência de contatos de Genichiro tem um trecho central rápido seguido por uma pausa longa. O intervalo final observado foi 820 ms contra 800 ms nas duas sequências candidatas de Tomoe. O ritmo é compatível com ambas. Os flashes não revelam qual decisão precedeu o primeiro golpe.

Usei gravações públicas em GIF, sem áudio, examinadas em memória. Steam e Sekiro permaneceram fechados durante a análise. A versão instalada foi a fonte das previsões. A versão, velocidade de reprodução original, edição e possíveis modificações das partidas públicas são desconhecidas.

## Genichiro, Caminho de Tomoe

[Publicação no Tenor](https://tenor.com/view/sekiro-parry-get-parried-clang-clang-deflect-gif-15299406514620790298) · [GIF medido](https://media1.tenor.com/m/1FJpKlJE9hoAAAAC/sekiro-parry.gif) · [Script de medição](MeasurePublicClip.ps1)

O nome no HUD identifica a variante. Na cobertura do castelo, a troca próxima produz sete grupos de faíscas visíveis. Conferi uma grade de 48 quadros e três ampliações. O primeiro clarão já estava em curso no início do recorte.

Para reproduzir, em PowerShell 7 no Windows com acesso à rede, executar `./MeasurePublicClip.ps1 -ReadPublicClip`. Conferir a identidade do GIF antes de comparar resultados.

- 498 × 421 px, 88 quadros, 3.120 ms. SHA-256 DA0CC271C41C327E14B3E5FCFDAA36F2B9D74641F224F862D3B99E7DCB65883D.
- Somar os atrasos individuais de 30 a 70 ms. Amostrar a cada quatro pixels desde (80,153), com x < 425 e y < 380, excluindo a legenda superior.
- Contar pontos com R > 175 e R − B > 55. Registrar o primeiro quadro com pelo menos 100 pontos em cada grupo separado por queda abaixo do limiar. Uma faísca pode resultar de mais de um tipo de contato.

|Quadro desde zero|Início (ms)|Pontos|Intervalo utilizável (ms)|
|---:|---:|---:|---:|
|0|0|481|—|
|6|210|200|—|
|20|730|150|520|
|31|1120|410|390|
|40|1420|154|300|
|49|1760|547|340|
|72|2580|562|820|

### Comparação sem ajustar a velocidade

Nos eventos locais a 60 Hz, c7110/3028 tem marcas 118, 138, 170, 192, 208, 226 e 274. Em c7110/8603 são 76, 98, 128, 150, 166, 184 e 232. Alinhei os sete eventos por ordem, excluindo o intervalo inicial truncado em todos os casos. Cada previsão equivale à diferença entre marcas multiplicada por 1000/60. O erro médio absoluto usa os cinco intervalos completos da mesma sequência.

|Candidato|Previsões em ms|Erro médio em ms|Erro com limiar 175|
|---|---|---:|---:|
|c7110/3028|533,3 · 366,7 · 266,7 · 300 · 800|26,0|23,3|
|c7110/8603|500 · 366,7 · 266,7 · 300 · 800|27,3|30,0|
|c7100/3028, controle de outra variante|500 · 400 · 266,7 · 266,7 · 800|31,3|43,3|

Para a primeira candidata os resíduos em ms foram −13,3, +23,3, +33,3, +40 e +20. O trecho durou 2.370 ms frente a 2.266,7 ms previstos (+4,56%). Com 125 pontos nada mudou. Com 175 os inícios passaram a 0, 210, 760, 1120, 1450, 1760 e 2580 ms.

As duas candidatas de Tomoe diferem em apenas um intervalo utilizável. A vantagem média de 1,3 ms é inferior à resolução temporal do GIF. Os intervalos compartilham marcas e representam uma única ocorrência. A diferença acumulada pode incluir o instante de contato dentro da janela ativa, pausas de impacto e conversão da gravação. Não é uma medida isolada de nenhum desses efeitos.

## Outras situações observadas

Tempos aproximados por inspeção visual de amostras a partir do início de cada GIF. Os três arquivos têm atrasos de 50 ms por quadro.

- [Genichiro e aproximação](https://tenor.com/view/genichiro-sekiro-parry-deathblow-gif-6668881056196244021), 226 quadros. Na porção inicial examinada, o arco aparece à distância, a separação diminui e há faíscas perto de 1,05 s e 2,8–3,2 s. A ação aérea elétrica entre 4,55 e 5,65 s antecede um clarão de resposta e texto perto de 7,4 s. A ordem é visível, mas não permite atribuir a aproximação a uma condição de distância específica.
- [Genichiro e avisos sucessivos](https://tenor.com/view/sekiro-genichiro-gif-22177980), 131 quadros. Aviso em torno de 0,45 s e eletricidade no ar entre 0,9 e 1,35 s. Outro aviso perto de 4,15 s e eletricidade entre 4,6 e 6,5 s. A diferença entre avisos não mede o temporizador de uma ação identificada.
- [Macaco Guardião](https://tenor.com/view/sekiro-monkey-gif-22083763), 88 quadros, 12 amostras. Salto à distância entre 0,35 e 1,55 s, jogador atingido perto de 1,95 s e sinal de morte por volta de 2,75 s. Demonstra ameaça com separação inicial. O recorte não distingue o projétil ou objetivo responsável.

Coruja e Isshin permanecem com evidência estática nesta rodada. Nenhum clipe fornece comandos, confirmação individual de deflexão, pesos internos ou leitura dos temporizadores.

## Como testar a escolha em novas partidas

Contar uma oportunidade por retorno à escolha de ação, evitando contar cada golpe do combo. Separar variante, fase e arena. Registrar distância aparente, orientação, obstáculos, desfecho da última troca, vida do chefe, postura do jogador e tempo desde a última sequência reconhecível. Marcar cortes e estados ambíguos como desconhecidos.

Comparar trocas semelhantes com vida do chefe acima e abaixo de 75%, mantendo a postura do jogador na mesma faixa. Repetir separando bloqueio e deflexão. Para investigar repetição, comparar oportunidades após uso recente e após espera, registrando também ações concorrentes e interrupções. Reportar ocorrências sobre oportunidades por luta. Mesmo uma associação forte não identifica o valor de um peso interno. Para distinguir 3028 de 8603, priorizar gravações completas desde a preparação, com o primeiro contato e a recuperação visíveis.

## Integridade

Comparação dos inventários locais ai-before.csv e ai-after.csv em LocalReadOnly. Os 205 arquivos monitorados mantiveram caminho, tamanho e data de modificação. Os 27 hashes SHA-256 calculados coincidiram. A verificação se limita ao conjunto inventariado.

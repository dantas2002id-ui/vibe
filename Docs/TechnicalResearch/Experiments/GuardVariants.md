# Guarda e variantes de Sekiro

Releitura pelo Smithbox local, 145 tabelas do jogo. CheckVariants.ps1 utiliza a montagem original em leitura, com a DLL de descompressão original já autorizada. Nenhum jogo iniciado. O relatório deriva de parâmetros e intervalos, sem extrair modelos, animações ou código. O cruzamento é estático. Não observa os argumentos usados em uma luta em execução.

## Sete animações ainda sem ligação direta completa

A definição Character.xml do editor descreve o evento 1 com o julgamento inteiro com sinal no deslocamento 8. A nova leitura conferiu os identificadores, arquivo, início e animação dos 78 eventos de referência. Foram 66 correspondências diretas. Os demais doze eventos não devem ser preenchidos por semelhança.

|Variante|Animações|Achado|
|---|---|---|
|50601|3039, 3044, 3048, 3093|Nove eventos de sete julgamentos distintos têm correspondentes em 50600. Nenhuma prova de herança.|
|51000|3008, 3027|O julgamento 161 ocorre em vinte linhas no catálogo global, nenhuma na família 5100. O ataque 51000161 também não aparece pelo número sugerido.|
|71100|3004|O valor −1 não tem linha correspondente. O significado do sinal permanece aberto.|

[Eventos](../ComparativeResults/VariantLinks.csv) e [candidatos](../ComparativeResults/VariantCandidates.csv). A origem e o estado do evento não explicaram as ausências. O tipo do ataque distingue os eventos 160 e 161, mas não estabelece um vínculo por si só.

## Defesa depende do atributo

A descrição local de AtkParam.xml distingue ignorar guarda e ignorar defesa precisa para cada atributo. O campo guardAttribute do atacante não basta para classificar o defensor. A máscara usada por GuardAudit.cjs vale 2 para ignorar guarda comum, 1 para ignorar precisa, 3 para ambas e 0 sem essas restrições. Outras condições ainda podem impedir a defesa.

No conjunto completo de 2396 linhas NPC, 1987 permitem comparar os dois canais pelo filtro de atributo 0. Em 83 o parâmetro de recuo preciso é maior. Pelo atributo 1 são 2158 e 95. São contagens de linhas, sem frequência de uso. Das 52 linhas distintas de ataque resolvidas no recorte de sete animações mais a amostra de Isshin, só 54000733 apresentou aumento.

|Isshin 100003040|Máscara 0 / 1|Recuo comum / preciso|Ação após defesa comum / precisa|
|---|---|---|---|
|730|3 / 3|5,4 / 5,4|11 / 11|
|731|0 / 0|5,4 / 5,4|0 / 11|
|733|2 / 0|0,45 / 0,50|0 / 2|
|941|3 / 3|0 / 0|0 / 0|

Para o julgamento 733 o aumento aritmético de 11,11% só é comparável pelo filtro do atributo 1. Com atributo 0, o golpe sinaliza ignorar a guarda comum. Em 731 a reação troca embora o recuo fique constante. A sobreposição temporal com 941 não prova aplicação de dois impulsos. Não deduzir metros, atordoamento ou prioridade de colisão a partir destes números.

## Hipótese sobre o defensor

Entre 442 entradas de atributo 0 e uma de atributo 1 na tabela do jogador, a exceção é 7600100. A busca nos arquivos temporais encontrou a chave 3 do evento 0 com ArgB 90 em 6 eventos de a00 e 112 de a50. Em a76 foram 21 com ArgB 100. O campo ArgB não tem nome semântico na definição. O cruzamento com categoria de movimento e variação de equipamento aponta a50 / 5000 / 90 → 5000090 (atributo 0) em seis equipamentos e a76 / 7600 / 100 → 7600100 (atributo 1) em dois.

Ao trocar os argumentos como controle negativo, a76 / 7600 / 90 falhou. a50 / 5000 / 100 também encontrou seis ligações, mas para 5000100, com raio 0,4 e correção física 225. Os dois candidatos principais têm esses campos zerados. Existem variações sem correspondência e a associação continua hipótese. Não rotular a arma em uso nem inferir fallback. [Argumentos](../ComparativeResults/GuardArguments.csv), [teste cruzado](../ComparativeResults/GuardMapping.csv), [propriedades](../ComparativeResults/PlayerGuardCandidates.csv) e [máscaras](../ComparativeResults/GuardEligibility.csv).

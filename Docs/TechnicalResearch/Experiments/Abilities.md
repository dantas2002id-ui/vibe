# Habilidades e execução por componentes

## V Rising

O manifesto 1604030 em C identifica a instalação com VERSION v1.1.13.0-r99712-b17. O diretório de mesmo nome em D não forneceu arquivos no inventário imediato. VRInventory.cjs abre JSON e lista nomes de arquivos apenas na instalação registrada. [Quatro conjuntos](../ComparativeResults/VRVersions.csv).

|Conjunto|Assemblies|Cabeçalhos|Seções|Entradas no diretório de arquivos de conteúdo|
|---|---:|---:|---:|---:|
|Raiz cliente|185|218|1183|4411|
|Raiz servidor|185|218|372|0|
|v3 cliente|177|199|1022|3999|
|v3 servidor|177|199|199|0|

A soma das seções é 2776. Agrupando o nome antes do primeiro ponto, todo grupo possui cabeçalho no mesmo conjunto. Igualdade de contagens não comprova identidade binária. Cinco assemblies com prefixo Unity.Entities e dois com ProjectM.Gameplay em cada conjunto. O [estúdio descreve DOTS](https://blog.stunlock.com/v-rising-dev-update-4-v-rising-engine-and-cutting-edge-technology/). Esses dados não revelam o esquema de um prefab, a lista de sistemas que processa cada magia ou se todas compartilham o mesmo fluxo.

[Leitura lexical](../ComparativeResults/VRVocabulary.csv). Das 8379 entradas inglesas, 97 mencionam cooldown, 54 projétil e 267 duração. Vinte combinam projétil e duração. Quatro das oito ocorrências de carga de feitiço combinam recarga. Das 67 menções a joias, 66 identificadores têm correspondente na localização brasileira. São contagens de texto, sem cópia de conteúdo ou dedução de número de habilidades. As expressões regulares em inglês podem omitir sinônimos. As chaves JSON variam em capitalização.

A [versão 1.0](https://blog.stunlock.com/v-rising-1-0-patch-notes/) separou derrotar V Blood de escolher feitiço por escola e nível, descreveu seis escolas e 18 passivas e distinguiu taxa de recuperação de redução direta de duração. Na [1.1](https://blog.stunlock.com/v-rising-1-1-patch-notes/) foram revistos gatilhos de cargas de feitiço e arma. A leitura sugere separar pontos de progressão, contador de gatilho e estoque de usos. Não assumir que esses três recursos tenham o mesmo ciclo. Joias da [atualização Gloomrot](https://blog.stunlock.com/update-1-secrets-of-gloomrot-patch-notes/) motivam separar a personalização de uma habilidade da instância que produz o efeito. A solução abaixo é própria.

## Experimento do Cinza

Em Assets/Editor/AbilityLab, Study.json define dados para Q e E baseados em Magic.cs e Duel.cs e um pulso de teste. AbilityStudy.cs separa ficha, construção, estoque, conjuração, projétil e efeitos no alvo. StudyChecks.Run no Unity em lote com -quit e log Logs/Ability.log. Depois executar node Docs/TechnicalResearch/AbilityAudit.cjs. [34 verificações](../ComparativeResults/AbilityChecks.csv) e [custo](../ComparativeResults/AbilitySummary.csv).

|Ficha|Custo|Preparo / recuperação em ms|Recarga em ms|Dano / postura|
|---|---:|---:|---:|---:|
|Gelo|16|190 / 250|2400|18 / 8|
|Raio|28|320 / 390|4000|32 / 15|
|Pulso de estudo|12|150 / 240|3000 por uso|8 / 5 mais efeito periódico|

Dardo a 13 unidades/s com 1350 ms de vida e teste de segmento percorrido contra alvo estacionário. Raio instantâneo com projeção de 0 até 16 e distância transversal estritamente abaixo de 0,8. Pulso de duas cargas com raio inclusivo 3,5. Validação de cinco posições. Em duas conjurações sobrepostas, três alvos receberam 16 de dano imediato e 18 periódico, os dois externos ficaram intactos. A reaplicação renova duração e conserva o relógio dos pulsos, com dois acúmulos. Outra fonte substitui a anterior. A última marca no extremo inclusivo ainda causa dano. O frio expira antes da verificação de sinergia no limite.

Modificadores experimentais. Taxa adicional de 25% reduz 2400 para 1920 ms. Uma arma soma 9 ao dano do raio enquanto o frio está ativo. Entradas duplicadas não contam duas vezes. O teste de progressão separa primeira vitória de ponto disponível e escolha de escola. Recusar escola incompatível preserva o ponto e repetir o chefe não gera outro. Estado apenas em memória de ensaio. Sem conteúdo desbloqueável real.

## Desempenho

Dois aquecimentos e 12 pares alternando ordem. Passos de 10 ms com estímulos determinísticos. Verificação de igualdade dos campos de estoque, preparo, alvo, projétil e energia ao fim de cada par. Sem novas alocações gerenciadas detectadas na região cronometrada. Tempo mediano em microssegundos por passo para o conjunto inteiro.

|Unidades|Por objeto|Componentes em vetores e três passagens|
|---:|---:|---:|
|2|0,0341|0,0392|
|16|0,3298|0,3528|
|128|2,7647|2,8891|
|1024|22,0849|22,7976|

Mede a lógica simplificada de duas habilidades com alvos independentes em editor. A segunda variante usa índice de entidade e vetores de componentes. Não inclui Jobs, Burst, mudanças estruturais, consultas por arquétipos, física, apresentação ou pacote Entities. Nenhum pacote foi adicionado. Não extrapolar para custo de ECS real. Proposta para o duelo é manter dados separados e execução por personagem até haver evidência de gargalo. Antes de integrar, tratar interrupção, mira móvel em 3D, múltiplas fontes simultâneas, política de reembolso e validação com o controlador real.

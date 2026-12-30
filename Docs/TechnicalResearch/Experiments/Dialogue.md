# Memória narrativa e apresentação futura

## Referência observada

Hades II, Steam build 25481925, executáveis Ship e Release com versão de arquivo 143476. Leitura local dos 479 arquivos Lua em Content/Scripts com NarrativeAudit.cjs. Nenhum script executado. O scanner descarta comentários e cadeias de texto antes de classificar tabelas por chaves diretas. Contagens de sintaxe não representam falas exclusivas, tempo de tela ou probabilidade de seleção. Não há transcrição de narrativa, imagens, áudio ou código do jogo.

[Assinaturas](../ComparativeResults/NarrativeOverview.json) e [campos](../ComparativeResults/NarrativeFields.csv). Text junto de Cue, Speaker ou Portrait identifica 32.158 tabelas em 179 arquivos. Inclui fala ambiente. Destas, 4.005 mencionam retrato diretamente, 432 saída de retrato e 188 espera nessa saída. Identificação do orador pode ser indireta. Uma referência não comprova que o áudio esteja disponível. Contagem de arquivos por substring no levantamento antigo não equivale a estes critérios.

[Contextos](../ComparativeResults/NarrativeContexts.csv). Grupo significa tabela com pelo menos dois filhos diretos que passam o filtro de fala. Atribuição ao contexto nomeado ancestral mais próximo. Requisitos e uso único contam presença de chave, sem avaliar seu valor booleano.

|Contexto|Tabelas candidatas|Com retrato|Grupos|Com requisitos e uso único|
|---|---:|---:|---:|---:|
|Interação|10343|2508|1723|1656|
|Presentes|1494|762|331|325|
|Introdução de chefe|1856|313|473|452|
|Voz|1439|0|101|11|
|Outros|17026|422|1448|186|

[Referências entre funções](../ComparativeResults/NarrativeCalls.csv). Em NarrativeLogic há referências a elegibilidade tanto na seleção aleatória quanto na primeira elegível, e consulta de estado dentro da elegibilidade. A apresentação referencia criação e atualização de texto, animação, reprodução e pausa de som. Há indicadores de histórico, interação, escolhas, troca de retrato, espera e controle de entrada. O scanner associa referências ao último cabeçalho nomeado e não resolve escopos aninhados, chamadas indiretas ou prioridade efetiva. Não foi demonstrado um algoritmo de revelação gradual ou tempo real de transição. Não inferir regra de expressão facial a partir de retratos.

## Contrato futuro do Cinza

DialogueContract.cjs verifica apenas comportamento de dados isolado, sem conectar Unity ou saves reais. Nenhum personagem, relação ou missão de teste entra no cânone. O planejamento disponível confirma gestão da casa e deixa seu papel em aberto. Manter identificadores estáveis e referências opcionais a local, interlocutor, afinidade, fase de missão, visita e fatos, sem exigir um modelo social específico.

1. O jogo emite um evento com ator, gatilho, local, visita e relógio lógico. Bloquear conversa durante luta ou interação exclusiva. Separar avisos de combate de diálogos com retrato.
2. Filtrar gatilho, ator, fatos positivos e impeditivos, pré-requisitos concluídos, afinidade mínima e fase da missão. A frequência pode ser única, uma vez por visita ou repetível após intervalo. Prioridade maior vence, depois menor contagem, interação mais antiga e identificador estável. É uma proposta própria.
3. Abrir sessão com identificador crescente, versão do conteúdo e revisão de estado. A UI recebe chaves de texto, interlocutor, lado, expressão, retrato e voz opcionais. Exibir nome localizado mesmo sem retrato. A função de teste segmenta grafemas. Na integração futura, primeiro comando revela o restante e o próximo confirma. Voz opcional nunca bloqueia progresso. Troca de orador deve atualizar foco e expressão sem exigir troca de painel. Respeitar leitura instantânea e redução de movimento.
4. Só aplicar efeitos e histórico após confirmação da última linha. Conferir sessão, índice, revisão e versão. Repetir confirmação antiga não concede vínculo novamente. Se surgir ameaça, cancelar a sessão sem consumir fala. Com conteúdo atualizado ou missão modificada, reavaliar antes de continuar. Na retomada gerar novo identificador para invalidar callbacks atrasados.
5. Persistência futura precisa de gravação transacional de estado e efeitos no mesmo save e migração por versão. O teste usa cópia de objetos e serialização em memória. Não cobre falha de disco, sincronização remota, duas sessões concorrentes, localização real ou mixagem.

## Evidência e limites

Executar node Docs/TechnicalResearch/DialogueContract.cjs. [Nove grupos de testes](../ComparativeResults/DialogueTests.csv) incluem ordenação, exclusões, abandono, callback repetido, recarga, vínculos, cooldown, grafemas, referências inválidas, ciclo de dependência, mudança de versão e revisão. O último grupo percorre 64 sementes de 250 passos com 2852 confirmações finais. Verifica no máximo uma concessão do fato único, uma interação de retorno por visita e rejeição do segundo envio de cada comando. Não há implementação definitiva da interface. Antes de adotar, definir com o usuário elenco, consequências e regras sociais e validar os fluxos com roteiro próprio.

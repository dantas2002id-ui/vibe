# Riscos e critérios de revisão
|Prioridade proposta|Risco|Detecção e resposta|
|---|---|---|
|Alta|Confundir marcador estático com função ativa|Exigir observação ou leitura de dados independentes antes de declarar regra interna|
|Alta|Ataque visualmente errado após mudar pose|Comparar trajetória e volume sem alterar dano. Reverter a mudança isolada|
|Alta|Comando perdido em freeze ou recuperação|Rastrear entrada física e consumo simulado, inclusive clique direito que limpa pending|
|Alta|Dupla punição de stamina e postura|Testar limites de recurso. Se inevitável, avaliar custo específico para saída de stun|
|Alta|Agressão parece leitura de botão|Repetir pares de decisões com mesmos eventos visíveis e sementes|
|Média|Ataque eclipsado por câmera, névoa e magias|Isolar camadas, limitar duração e luzes antes de alterar IA|
|Média|Custo de física, ECS ou materiais excessivo|Comparar p95 e alocações com protótipo. Adiar infraestrutura sem ganho demonstrável|
|Alta|Ferramenta escreve cache ou pacote, ou altera instalação|Não executar sem aprovação e isolamento de saídas. Preferir relatórios agregados próprios|
|Alta|Mudança de build invalida conclusão|Conferir manifesto, PE e fonte a cada retomada. Não versionar conteúdo proprietário|

[Índice](00_ResearchIndex.md) · [Fontes](16_ResearchSources.md)

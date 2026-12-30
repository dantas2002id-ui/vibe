# Auditoria histórica

Base local 0e91e8f. main e origin/main apontavam para o mesmo objeto local, sem consulta remota. Três commits acessíveis, 121c0f0 (protótipo e HUD), 2859358 (registro da verificação do backup), 0e91e8f (Errante e trilha). Sem stash listado. Antes deste ensaio havia 47 linhas modificadas e 57 entradas novas no status abreviado. Diretórios agrupados pelo Git não correspondem a quantidade de arquivos. Nenhum arquivo de Docs estava em HEAD. Checkpoint local ../Cinza-beforeResearchLab.tar inclui fontes e documentação antes do experimento, sem a área LocalReadOnly.

[Inventário inicial](SourceInventory.csv) gerado por AuditCorpus.ps1. Comparação textual com HEAD em 131 entradas de documentação, scripts, C# e shaders. 16 iguais, 24 alteradas, 91 sem equivalente. Escopo no script. Leitura automatizada, contagem de pendências e revisão dirigida do histórico, planejamento, testes e sistemas prioritários. Não significa revisão manual linha a linha. Sem acesso presumido a conversas externas, branches apagadas ou arquivos de sessões privadas. Não foram encontrados TODO/FIXME/HACK/WIP explícitos nos scripts C# consultados. As tarefas em aberto estão sobretudo em Planning/TASKS.md.

## Evolução

O núcleo de duelo antecede a trilha. O histórico posterior registra defesa adaptativa, exposição da postura, mortes por vida, leitura por animação, câmera às costas, duas magias e troca do chefe armado pelo troll de punhos. Testes visuais com realismo e depois humanoides MPFB não substituíram o personagem de produção. A proposta inicial de casa em Planning/ROADMAP.md continua proposta. A perspectiva aberta em GAME_DESIGN e o pixelado descrito em PROJECT_CONTEXT precedem a decisão atual de câmera elevada e realismo estilizado pictórico. Nenhum desses textos deve anular as escolhas mais recentes.

|Sistema|Classificação e motivo|
|---|---|
|Movimento e esquiva|Implementado mas insuficiente. Há controle durante aterrissagem, sem medida contínua do pé real.|
|Combo, pesado, custo e buffer|Parcialmente validado. Comandos e duração de contato são distintos. Falta colisão geométrica contra múltiplos alvos.|
|Guarda, deflexão e recuperação|Implementado e validado no recorte determinístico. Pendente sensação sob atraso e pressão humana.|
|Postura, execução e dano letal|Implementado, regressão de morte por vida e saída de stun pendentes nesta rodada.|
|Troll e soldado|IA contextual implementada mas insuficiente. Escolha de intenção medida, decisões por luta ainda pendentes.|
|Câmera, mira, HUD, floresta, trilha|Implementação provisória. Há histórico de capturas e controles, faltam avaliações humanas e perfil.|
|Corpo e animações|Laboratório validado no recorte de poses, integração parcial. FieldLab não é Fighter.|
|Magias|Dois lançamentos implementados. Progressão e escolhas de build pesquisadas, sem implementação confirmada.|
|Casa, interações e persistência|Adiadas intencionalmente. Nenhuma economia aprovada.|
|Narrativa e relacionamentos|Impossível confirmar um cânone completo nas fontes examinadas. Preservar design existente.|
|IA por árvore formal, ragdoll, streaming e render proprietário|Pendentes de investigação. O formato de arquivo não identifica essas implementações.|

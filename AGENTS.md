# games vibe

Para arte 3D, diagnóstico e testes do Cinza, consulte [o guia local](Memory/TOOLKIT.md). O game-dev está em Tools/game-dev.cmd e independe do PATH global. Verifique a instalação com Tools/Test-Toolkit.ps1. Separe testes de modelos dos testes de combate no Unity.

Para retomar o jogo, consulte Memory/PROJECT_CONTEXT.md, a última entrada de Memory/SESSION_HISTORY.md e Planning/TASKS.md. Use a skill code-memory quando disponível. Confira o estado atual dos arquivos antes de agir.

Se o projeto Unity estiver em uma subpasta, identifique a raiz por ProjectSettings/ProjectVersion.txt e Packages/manifest.json. Use a memória local do jogo se já existir. Ao organizar um jogo em pasta própria, leve estes documentos junto dele, conciliando instruções existentes. Mantenha contextos de jogos diferentes separados.

Ao concluir trabalho relevante, atualize as tarefas e o histórico com o que mudou, evidência disponível e próximo passo. Registre decisões aceitas em Memory/TECHNICAL_DECISIONS.md. Documente sistemas em IMPLEMENTED_SYSTEMS.md, arquitetura em CODE_ARCHITECTURE.md, bugs em KNOWN_BUGS.md e medições em OPTIMIZATION.md, todos dentro de Memory. Use caminhos relativos. Preserve propostas como propostas até a confirmação. Não registre credenciais.

Para pesquisa de referências, consulte [o índice técnico](Docs/TechnicalResearch/00_ResearchIndex.md) e o progresso em 17. Preserve a distinção entre evidência local, fontes externas, observações, inferências e propostas.

Para o laboratório humanoide, consultar Docs/DevelopmentEnvironment/InstalledTools.md e ValidationResults.md. Tools/CharacterLab/Validate.ps1 testa a cena isolada com o editor fechado. -Rebuild regenera o estudo e pode sobrescrever edições manuais.

Para o estudo anatômico separado, consultar Memory/CharacterValidation.md e Memory/CharacterSkinning.md. Tools/CharacterLab/TestField.ps1 usa a cena salva. -Rebuild sobrescreve apenas os recursos gerados do estudo FieldLab e a cópia intermediária Library/Field.blend.

Retomada técnica pela ordem Docs/TechnicalResearch/ResearchIndex.md, ResearchProgress.md e ResearchBacklog.md. Conferir o estado do Git e o último teste antes de repetir leituras. Arena de pesquisa exclusiva do editor. Preservar a Steam e separar evidências de hipóteses.

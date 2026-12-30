# Fontes e ferramentas | escopo e confiança
Data local de consulta 26/12/2026. As fontes públicas não certificam compatibilidade exata com as builds de [18](18_Inventory.md). Marcadores em [19](19_Metadata.md) foram lidos localmente. Nenhum editor de terceiros executado.

## Dark Souls III
- D1 · [FromSoftware, ações](https://www.fromsoftware.jp/manual/darksouls3/ps4/action1.html). Alta para movimentação e lock. Mapeamento de controle PS4 não transferido para PC.
- D2 · [FromSoftware, equipamento no Windows](https://www.fromsoftware.jp/manual/darksouls3/win/menu1.html). Alta para restrições de peso, sem deduzir limiares.
- D3 · [heyobi, análise comunitária de tempos](https://github.com/heyobi/ds3-frame-dps/blob/main/README.md). Média para separar animação, avanço e cancelamento. Consultada a metodologia publicada, sem executar programas ou importar tabelas.
- D4 · [Wikidot, Poise](https://darksouls3.wikidot.com/poise/noredirect/true). Média para relação entre ação e resistência. Não aplicar números de regulações diferentes.
- D5 · [Discussão Steam sobre fila depois de dano](https://steamcommunity.com/app/374320/discussions/0/4345480979792047341/). Baixa, caso de teste e não especificação.

## Sekiro
- S1 · [Activision, mecânicas](https://support.activision.com/sekiro/articles/sekiro-shadows-die-twice-game-mechanics). Alta para vitalidade, postura, sequência de deflexões e execução.
- S2 · [FromSoftware, orientações iniciais](https://www.sekiro.jp/news_detail_190326_01.html). Alta para cadência e pressão.
- S3 · [Paramdex SDT, AtkParam](https://raw.githubusercontent.com/soulsmods/Paramdex/master/SDT/Defs/AtkParam.xml). Média para nomenclatura e separação de reações.
- S4 · [Paramdex SDT, NpcThinkParam](https://raw.githubusercontent.com/soulsmods/Paramdex/master/SDT/Defs/NpcThinkParam.xml). Média para organização de dados de percepção. Valores padrão do esquema não são parâmetros de um chefe.
- S5 · [PC Gamer, Genichiro](https://www.pcgamer.com/how-to-beat-genichiro-in-sekiro-shadows-die-twice/). Média para exemplos de repertório, baixa para causalidade da IA.
- Metodologia complementar · [GDC 2021, Melee AI in The Last of Us Part II](https://gdcvault.com/play/1027346/Melee-AI-in-The-Last). Resumo da apresentação sobre coerência entre controles, comportamento e visual. Não descreve a implementação da FromSoftware.

## Candidatos a análise futura
- T1 · [Smithbox](https://github.com/vawser/Smithbox). Projeto lista DS3 e Sekiro e leitura direta de arquivos, mas disponibilidade depende do editor. Primeira opção para conferir tabelas se puder operar com instalação somente leitura, sem materializar dados proprietários. Validar versão, procedência, requisitos e destino de cache antes de solicitar uso.
- T2 · [DSAnimStudio](https://github.com/Meowmaritus/DSAnimStudio). Suporte declarado aos dois jogos e eventos TimeAct. Editor com escrita de arquivos e possibilidade de gerar cópias. Inadequado ao fluxo atual quando exigir extração. Preferir observação externa.
- T3 · [xEdit](https://github.com/TES5Edit/TES5Edit). Leitura de registros Bethesda, também edita plugins. Considerar apenas consulta isolada na fase 3.
- T4 · [AssetRipper](https://github.com/AssetRipper/AssetRipper). Candidato para versões Unity suportadas, sem autorização para exportar conteúdo. Não assume compatibilidade com formatos próprios.
- T5 · [ILSpy](https://github.com/icsharpcode/ILSpy). Adequado para metadados .NET, não trata GameAssembly nativa como DLL de IL. PEReader bastou nesta rodada.
- R1 · [Autodesk, ferramentas RE ENGINE da Capcom](https://www.autodesk.com/blogs/media-and-entertainment/ideas-and-ingenuity-behind-capcoms-in-house-re-engine-tools-for-dragons-dogma-2/). Referência de engine, não de parâmetros físicos.
- R2 · [SGG Modding](https://github.com/SGG-Modding). Identificação comunitária de engine. Nenhum carregador de mods necessário para contagem textual.

Não foi feito inventário global de ferramentas instaladas. Não instalar, elevar privilégios, rodar ferramenta desconhecida ou permitir gravação em biblioteca sem respeitar o escopo do usuário. Nenhuma modificação Steam faz parte desta pesquisa.

[Índice](00_ResearchIndex.md) · [Fontes](16_ResearchSources.md)

[Fontes adicionais R1–R7 e instalação verificada do Smithbox](25_Phase1Sources.md)

Rodada 3 · [Dados de ataque publicados e metodologia](27_DS3_TimingStudy.md) e [fontes de defesa e limites das medições](28_Sekiro_Trials.md).

[Rodada 4 · fontes primárias locais, versão dos leitores e controle de integridade](32_EditorMethod.md)

Rodada 5 · [Objetivos locais e Smithbox](33_BossEvidence.md) e [quatro gravações públicas, método e identificação da amostra principal](35_PublicCombat.md).

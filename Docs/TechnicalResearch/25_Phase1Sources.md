# 25 · Fontes, método e limites | rodada 2
Coleta local em 26/12/2026. Referências D1–D5 e S1–S5 continuam no [catálogo inicial](16_ResearchSources.md).

## Ferramenta
[Distribuição oficial Smithbox 3.0.0](https://github.com/vawser/Smithbox/releases/tag/3.0.0). Pacote portátil Smithbox-3.0.0.zip, 178019952 bytes. SHA-256 conferido antes da extração contra o digest do ativo publicado no GitHub, f7a7f4f5439ec317161efc87a0b6412f764ea64d0b167c8233c0e73d1e52e024. Instalação local em Tools/Smithbox-3.0.0/app, excluída do Git. Conferência de integridade não é auditoria de segurança. Não foi aberto o editor gráfico nem configurado acesso aos jogos, atualização ou serviço MCP. A compatibilidade efetiva de leitura de pacotes destas builds não foi verificada. DSAnimStudio não instalado.
Os XML em Assets/PARAM/{DS3,SDT}/Defs e Assets/TAE/{DS3,SDT}/Defs sob a ferramenta são **esquemas externos**, não dados de uma linha específica instalada. O XML de personagem na pasta DS3 declara BB na raiz. Por isso a identificação aqui segue o caminho da distribuição e a presença de eventos específicos, sem inferir versão de um clipe. O diretório Assets da Unity não recebeu arquivos.

## Reprodução da leitura
Na raiz de Docs/TechnicalResearch, executar ./Phase1.ps1 com PowerShell 7. O script imprime o inventário reduzido, sem gravação própria. Usa FileStream em leitura e leitura XML local. Busca termos predefinidos em ASCII ou UTF-16LE por blocos de 4 MiB com 128 bytes de sobreposição. A ocorrência pode pertencer a uma cadeia maior ou biblioteca genérica. Ausência não prova inexistência. Para comparação, verificar buildid e FileVersion antes de confrontar com 20. Nenhum dump, tabela de parâmetros do jogo, cópia de recurso ou código de terceiros foi incorporado ao repositório.
Os cálculos de 21–24 são derivados de fórmulas no código e de números publicados. Sem captura local, execução do Unity ou medição de desempenho. O tempo de simulação exclui pausas salvo indicação contrária.

## Referências adicionais
- R1 · [Fig14, Movement and Collision](https://www.fig14.com/ds3/movement.html). Reconstrução comunitária, confiança média para cruzar nomenclatura e baixa a média para números transferidos à execução comercial. O autor distingue clipes e solver alternativo.
- R2 · [Fig14, Combat](https://www.fig14.com/ds3/combat.html). Mesma investigação de R1, não é confirmação independente. Útil para separar eventos e saídas da espada longa. O próprio estudo classifica a hipótese de hurtboxes e parte da leitura de entrada como incertas.
- R3 · [Wikidot, Carthus Bloodring](https://darksouls3.wikidot.com/ring%3Acarthus-bloodring). Tabela comunitária a 60 Hz, controle de equipamento. Conflito com R1 mantido em 21.
- R4 · [Arqade, precisão do deflect](https://gaming.stackexchange.com/questions/387925/how-precise-is-the-deflect-mechanic-in-sekiro). Fonte secundária sobre análise de quadros. Confiança limitada, especialmente para reset e mínimo. Nenhum gráfico de penalidade foi certificado.
- R5 · [Game Informer, entrevista com Masaru Yamamura](https://gameinformer.com/2019/01/15/how-sekiro-plays-differently-than-dark-souls). Fonte primária de intenção de design anterior ao lançamento. Não fixa números da versão final.
- R6 · [PlayStation Universe, Owl (Father)](https://www.psu.com/news/sekiro-shadows-die-twice-owl-father-boss-guide-hirata-estate/). Relato de variantes por posição e instante de evasão. Não demonstra como o algoritmo escolhe.
- R7 · [PlayStation Universe, Guardian Ape](https://www.psu.com/news/sekiro-shadows-die-twice-guardian-ape-boss-guide-sunken-valley/). Guia de repertório e fase. Não demonstra probabilidade nem armação interna.

[Índice](00_ResearchIndex.md) · [Evidência estática](20_Phase1Evidence.md) · [Fontes da rodada](25_Phase1Sources.md)

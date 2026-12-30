# 32 · Como a consulta ao editor foi realizada

## Escopo verificado
Rodada 4, 26/12/2026. Steam app 374320, build 10167187, Game/DarkSoulsIII.exe 1.15.2.0. Steam app 814380, build 5794815, sekiro.exe 1.6.0.0. A raiz de referência é a biblioteca C identificada em [18](18_Inventory.md). Consultar apenas instalações próprias e autorizadas. As saídas ficam em Docs/TechnicalResearch. Não houve alteração do Unity, das bibliotecas Steam ou execução dos jogos.

**Editor usado.** Distribuição [Smithbox 3.0.0](https://github.com/vawser/Smithbox/releases/tag/3.0.0) verificada em [25](25_Phase1Sources.md). PowerShell 7.7 em processo próprio carregou Smithbox.Program.dll, o módulo do editor. Em vez de automatizar uma janela, foram usados diretamente ProjectEntry, ProjectVFS, ParamData e ParamBank da distribuição. Para eventos, mapas e movimento foram usados os leitores TAE, MSBS, BND4 e Havok.Files incluídos com o Smithbox. Nem interface gráfica, nem servidor MCP, nem injeção nos jogos. Não foi executado o fluxo normal de criação de projeto que copia DLL do jogo.

- [ProjectVFS](https://github.com/vawser/Smithbox/blob/3.0.0/src/Smithbox.Program/Editors/Project%20Editor/ProjectVFS.cs) separa o sistema de arquivos originais e o de projeto. Foi consultado VanillaFS. O nome identifica a origem, sem constituir uma garantia de bloqueio de escrita pelo sistema operacional.
- [ParamBank](https://github.com/vawser/Smithbox/blob/3.0.0/src/Smithbox.Program/Editors/Param%20Editor/Data/ParamBank.cs) fornece Load. A sessão temporária não chama Save. Sem definições globais persistentes, sem salvamento automático e sem recarga de parâmetros em memória de jogo.
- A consulta inicial do Sekiro falhou por falta da biblioteca Oodle no diretório da ferramenta. Após autorização específica, o processo carregou oo2core_6_win64.dll pelo caminho original do Sekiro. Em escopo local do processo, o diretório base usado para resolver a dependência apontou para a instalação durante a leitura. A pasta de trabalho continuou em Tools. Não se copiou essa DLL e nenhuma configuração global foi alterada. A autorização é específica para essa dependência nesta pesquisa.
- Fontes adicionais de nomenclatura são os arquivos da instalação do Smithbox em Assets/TAE/{DS3,SDT}/Defs/Character.xml, Enums/FlagType.json, PARAM/{DS3,SDT}/Defs e Param Row Names. Os nomes legíveis vêm da ferramenta. Valores e tempos em 29–30 foram lidos dos jogos.

## Proveniência e cálculos
1. [ReadEditor.ps1](ReadEditor.ps1) prepara o projeto transitório no diretório ignorado LocalReadOnly e carrega definições e tabelas. DS3 apresentou 97 definições e 98 tabelas. Sekiro apresentou 160 definições e 145 tabelas. Tabelas podem compartilhar definições e há definições não utilizadas. ParamVersion retornou 1350000 e 0, respectivamente. Não interpretar o zero como versão comercial.
2. [EditorMetrics.ps1](EditorMetrics.ps1) lê os eventos correlacionados sem salvar arquivos de animação. A interpretação dos campos segue as definições daquele build da ferramenta. Em 0 usa FlagType e StateInfo, em 1 usa BehaviorJudgeID, em 67 o identificador do efeito. Nos tempos, multiplicar segundos por 60 e arredondar a três casas. Para duração, subtrair início do fim. O instante final não acrescenta um quadro na conta.
3. [MeasureDS3.ps1](MeasureDS3.ps1) liga armas a curvas e julgamentos e lê referências de movimento via HavokFile.Read, perfil DS3. O suporte a hkaDefaultAnimatedReferenceFrame permitiu calcular agregados XZ sem exportar clipes, ossos ou curvas completas. A amostragem nos pontos de corte usa o instante mais próximo. As famílias de esquiva foram comparadas pelos sinais 8, 26, 11 e intervalos 795, não por igualdade de todos os dados dos clipes.
4. [MeasureSekiro.ps1](MeasureSekiro.ps1) cruza mapas, NPC, pensamento, efeitos, julgamentos e ataques. Os arquivos principais de c0000, c5060, c5100, c5400, c7100 e c7110 foram consultados em memória. A contagem por julgamento não considera scripts ativados em execução, eventos importados indiretamente ou ações em outros arquivos. A soma das linhas por família não representa todo o jogo.
5. As amostras e colunas são deliberadamente limitadas às perguntas de pesquisa. Não foram versionados arquivos de jogo, dumps integrais ou conteúdo exportado do Smithbox. As contas descrevem os dados base, não latência real dos controles.

## Repetição e controle
Na pasta deste documento e com as mesmas permissões, cada script roda em um novo processo de PowerShell. O diretório LocalReadOnly deve permanecer ignorado pelo Git. Em outra máquina, conferir as versões e os caminhos antes de executar. Não executar DLLs de terceiros substituídas ou sem autorização.

~~~powershell
pwsh -NoProfile -File ./MeasureDS3.ps1
pwsh -NoProfile -File ./MeasureSekiro.ps1
~~~

Os comandos imprimem as medições. As mensagens de diagnóstico Definitions e Read não fazem parte das tabelas. A segunda execução, em processos novos, reproduziu integralmente os dois relatórios após normalização de finais de linha e retirada dessas duas mensagens.

[CheckSteam.ps1](CheckSteam.ps1) enumera arquivos regulares em ambas as instalações, sem seguir pontos de reanálise. Antes da leitura do editor e depois da segunda execução foram comparados nomes relativos, tamanhos e LastWriteTimeUtc, além de SHA-256 de todos os .bhd, .bdt e .dat encontrados. Os dois CSV de controle permanecem apenas no diretório local ignorado. O script não altera a Steam.

|Escopo|Antes|Depois|Diferenças|
|---|---:|---:|---:|
|Arquivos regulares nas duas instalações|205|205|0|
|Arquivos conferidos também por SHA-256|27|27|0|

Não houve hash dos demais 178 arquivos. O controle confirma estabilidade dos campos comparados, não substitui monitoramento contínuo de escrita ou teste em jogo.

[Resultados DS3](29_DS3_Editor.md) · [Resultados Sekiro](30_Sekiro_Editor.md) · [Conclusões](31_EditorFindings.md) · [Índice](00_ResearchIndex.md)

# Registro de evidências

D = dados locais, T = teste do Cinza, H = hipótese. CSVs contêm métricas, não modelos, código ou animações de terceiros.

- D · [histórico](HistoricalAudit.md), [inventário](SourceInventory.csv), Memory/SESSION_HISTORY e Planning/TASKS. Fontes iniciais preservadas antes dos arquivos de laboratório.
- D · leitura de diretórios e quatro bytes de amostra. DS3 Data5.bdt BDF4, Sekiro Data5.bdt, Dragon’s Dogma 2 re_chunk_000.pak KPKA, Wicked bundle UnityFS, Skyrim BSA, Hades II e V Rising bancos RIFF, FC 27 CAS, Valheim pacote Unity e PoE 2 BK2. Segunda pasta VRising vazia não contada. Não interpretar áudio como evidência de arquitetura. Não houve execução de jogos Steam.
- D · [análise anterior DS3](29_DS3_Editor.md) e [Sekiro](30_Sekiro_Editor.md). Leitura desta rodada por [RootWindows](RootWindows.ps1) e [ChainDefense](ChainDefense.ps1) usando os leitores existentes, processos PowerShell separados e DLL Oodle original em memória para Sekiro. Sem exportar dados brutos.
- T · [protocolo](Experiments/Arena.md), [resultados](ComparativeResults/Readout.md). O log Logs/ResearchDuel.log é local e substituível. Valores observados não representam telemetria do jogo comercial.
- Ferramentas verificadas no fluxo: pwsh 7.7, Unity 6000.7.1f1, Smithbox 3.0.0. Blender MPFB e Material Maker constam no [ambiente](../DevelopmentEnvironment/InstalledTools.md). [Smithbox](https://github.com/vawser/Smithbox) já permite a consulta. [DSAnimStudio](https://github.com/Meowmaritus/DSAnimStudio) é candidato à inspeção temporal. [UnityPy](https://github.com/K0lb3/UnityPy) é candidato para dados serializados de Wicked, testar primeiro a versão e um cabeçalho. Sem novas instalações. Ghidra, ILSpy, AssetRipper, Cpp2IL, Il2CppDumper, RenderDoc, xEdit, Creation Kit, Champollion e BSA Browser não foram necessários nesta rodada. Ausência no PATH não prova ausência no sistema. Não usar ferramentas de instrumentação contra processos protegidos.

## Rodada de laboratório

- T · Unity 6000.7.1f1. [Efeitos](Experiments/Effects.md), seis sequências pareadas. Tempo de GPU indisponível.
- D/T · V Rising build 23521359. [Habilidades](Experiments/Abilities.md), metadados, documentação do estúdio, comparação de componentes sem DOTS.
- D/T · Skyrim Special Edition 1.7.104.0, build 24914197. [Mundo](Experiments/World.md), registros de Skyrim.esm e índices BSA, capela experimental em trilho.
- D/H · Hades II 143476, build 25481925. [Contrato de diálogo](Experiments/Dialogue.md), análise lexical e testes de arquitetura em memória.
- T · FieldLab em seis execuções com rota direta e refletida. [Flexão](Experiments/Flex.md). Separação certificada apenas para interpolação linear das malhas medidas.
- T · FieldLab, seis trajetórias pareadas e decomposição X/Y em [Lateral](Experiments/Lateral.md).
- T · Controle livre no FieldLab, grade de esquiva com duas fontes de dano e parry em ordem cronológica. [Piso](Experiments/FieldFree.md) e [defesa](Experiments/Protection.md).
- D/H · Releitura local de 145 tabelas e 78 julgamentos. Ligações por ArgB permanecem hipóteses. Ver Experiments/GuardVariants.md.
- T · Perseguição original do Cinza em 245.760 trajetórias e segunda grade de 20.480. Experiments/Pursuit.md.

- T · Experiments/Encounters.md. 11.680 avanços e 1.536 simulações sincronizadas. Repetição com igualdade de SHA256 em Matched.csv. Sem avaliação humana.

- T · Experiments/Boundary.md. 640 aproximações e eventos por regra. Experiments/Support.md e Alternate.md com controle de raiz e separação geométrica. Sem validação humana.
- T · TurnStudy.md e Cadence.md em Experiments. Prévia no editor, séries de apoio e contato. Hipóteses limitadas às trajetórias verificadas.

- [Frenagem e prazo do parry](Experiments/Variable.md) — 13.056 simulações. Falta validar repetição e consumo.

- [Corrida e meia-volta](Experiments/Switchback.md) — 48 percursos. [Repetição](Experiments/Variable.md) — 3.960 sequências adicionais.

- [Defesa em sequência](Experiments/Variable.md) e [recuo parcial](Experiments/Encounters.md) — 30.816 sequências e 3.072 duelos. Sem integração.

- [Geometria das botas](Experiments/Switchback.md) e [política 17](Experiments/Encounters.md). MeshCheckAudit avalia triângulos próprios. EdgeOnly compara 4.608 duelos.

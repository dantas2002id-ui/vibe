# Cinza | Pesquisa técnica
**Para a rodada 5, consulte [decisões dos chefes](34_BossDecisions.md), [evidência local](33_BossEvidence.md) e [combate gravado](35_PublicCombat.md).**

**Para a rodada 4, consulte a [síntese da leitura direta dos pacotes](31_EditorFindings.md).** A rodada 4 substitui as estimativas de duração e os vínculos inferidos das rodadas anteriores onde há medição local. A rodada 5 acrescenta observação de partidas públicas, sem executar o jogo localmente.

- [29 · Movimento, esquiva e combate de Dark Souls III](29_DS3_Editor.md)
- [30 · Deflexão, postura e chefes de Sekiro](30_Sekiro_Editor.md)
- [31 · Interpretação e implicações para Cinza](31_EditorFindings.md)
- [32 · Método, reprodução e controle de integridade](32_EditorMethod.md)

Primeira rodada documental. Leia [progresso](17_ResearchProgress.md) antes de continuar. 01–05 são a auditoria e a fase 1 inicial. 06–12 guardam evidências preliminares e perguntas. 13–15 são propostas revisáveis.

- [01 ProjectArchitecture](01_ProjectArchitecture.md)
- [02 DarkSouls3 Movement](02_DarkSouls3_Movement.md)
- [03 DarkSouls3 Combat](03_DarkSouls3_Combat.md)
- [04 Sekiro DefenseAndParry](04_Sekiro_DefenseAndParry.md)
- [05 Sekiro BossDesign](05_Sekiro_BossDesign.md)
- [06 VRising AbilitiesAndProgression](06_VRising_AbilitiesAndProgression.md)
- [07 Skyrim WorldAndAtmosphere](07_Skyrim_WorldAndAtmosphere.md)
- [08 NoRestForTheWicked Shaders](08_NoRestForTheWicked_Shaders.md)
- [09 NoRestForTheWicked VFX](09_NoRestForTheWicked_VFX.md)
- [10 DragonsDogma2 Physics](10_DragonsDogma2_Physics.md)
- [11 Hades2 DialogueSystem](11_Hades2_DialogueSystem.md)
- [12 ComplementaryReferences](12_ComplementaryReferences.md)
- [13 IntegrationArchitecture](13_IntegrationArchitecture.md)
- [14 ImplementationRoadmap](14_ImplementationRoadmap.md)
- [15 TechnicalRisks](15_TechnicalRisks.md)
- [16 ResearchSources](16_ResearchSources.md)
- [17 ResearchProgress](17_ResearchProgress.md)
- [18 Inventory](18_Inventory.md)
- [19 Metadata](19_Metadata.md)

## Convenção
- D — evidência direta, alta confiança apenas no arquivo ou código identificado. D-C identifica o próprio Cinza. Caminhos Unity relativos à raiz do jogo.
- E — fonte externa numerada em 16. Manuais descrevem regras públicas. Comunidade descreve modelos sujeitos a versão e erro.
- O — observação de execução. Nenhuma sessão executada ou filmagem medida nesta rodada, em todos os capítulos. Relatos publicados ficam em E.
- I — inferência refutável, confiança média ou baixa. Um nome embutido pode vir de bibliotecas ou código inativo.
- P — proposta original ou experimento. Nenhuma decisão de implementação aprovada.

## Reprodução
C e D em 18 correspondem respectivamente a C:\Program Files (x86)\Steam\steamapps e D:\SteamLibrary\steamapps. Cada título inicia em common seguido da pasta do cabeçalho. A versão de distribuição é o buildid do manifesto, distinta da versão de arquivo. Em PowerShell 7 nesta pasta, ./Inventory.ps1 e ./Metadata.ps1 imprimem relatórios. Compare o build antes de reutilizar resultados. O segundo lê cabeçalhos PE e procura apenas presença de termos predefinidos nos dois executáveis da fase 1, em blocos com sobreposição. CLR indica metadados gerenciados na imagem, não a linguagem de todo o jogo. Resultados por substring podem coincidir dentro de nomes maiores. Não executar binários dos jogos nem abrir projetos de editores sobre as instalações.

Amostragem de leitura bem-sucedida nas 16 entradas. Fora do recorte há Vampire Survivors, GONE Fishing (estado 6), just volleyball, Counter-Strike 2, EA SPORTS FC 27, Steamworks Common Redistributables e Wallpaper Engine. Pastas sem manifesto não contam como instalação verificada.

## Rodada 2 · aprofundamento da fase 1
- [20_Phase1Evidence](20_Phase1Evidence.md)
- [21_DS3_Locomotion](21_DS3_Locomotion.md)
- [22_DS3_Contact](22_DS3_Contact.md)
- [23_Sekiro_Deflection](23_Sekiro_Deflection.md)
- [24_Sekiro_Bosses](24_Sekiro_Bosses.md)
- [25_Phase1Sources](25_Phase1Sources.md)

## Rodada 3 · medições da fase 1
- [26 · Catálogos Smithbox e modelo de recuperação](26_Smithbox_Measurements.md)
- [27 · Medições de eventos de DS3 e controle da esquiva](27_DS3_TimingStudy.md)
- [28 · Defesa de Sekiro e comparação entre chefes](28_Sekiro_Trials.md)

Rodada 6 · [Três lutas completas por amostragem](36_FullFights.md) e [auditoria do ambiente](../DevelopmentEnvironment/Audit.md).

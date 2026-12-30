# Arena de pesquisa

Abrir Assets/Scenes/ResearchArena.unity em Play Mode. A inicialização normal monta a floresta e os lutadores. Teclas 7, 8 e 9 preparam pressão no jogador, postura alta do chefe ou histórico de três magias a distância. Testar fora da trilha. Controles experimentais apenas no editor. Não entrar na lista de build.

Para repetir, fechar o editor do Cinza e executar na raiz pelo PowerShell:

    & "$env:ProgramFiles/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe" -batchmode -projectPath (Get-Location).Path -executeMethod DuelResearch.Run -logFile (Join-Path (Get-Location) Logs/ResearchDuel.log) | Out-Null

Não passar -quit. O teste sai após Play Mode. Conferir RESEARCH PASS. Assets/ResearchArena.cs chama funções reais da classe parcial Sanctuary. Assets/Editor/DuelResearch.cs cria a cena somente se ausente.

|Objetivo e hipótese|Teste e critério|Resultado e limite|
|---|---|---|
|DS3, separar controle e proteção|20 esquivas, janela amostrada e saída em menos de 1 s|Passou. Sem medir colisão contra inimigo.|
|Comparar frenagem|Integral até repouso contra Walk e AdvanceDuel, erro analítico abaixo de 0,0001 e alguma entrada aceita por frequência|Passou. Variante não integrada.|
|Sekiro, efeito de tentativas|140 contatos frontais, 5 níveis e 28 instantes. Todos devem ser defendidos|Passou. Sem teste lateral.|
|Postura e chefes|16 recuperações e 480 contextos de escolha com 1000 amostras uniformes cada|Resultados descritivos. Falta validar contato real em luta livre.|

[Leitura e próximos testes](../ComparativeResults/Readout.md)

## Comparação jogável de esquiva

Em Assets/Scenes/ResearchArena.unity, entrar em Play Mode e clicar na aba Game. Usar 4 para o controle, 5 para descontar a pausa no quadro e 6 para também aceitar a esquiva por 210 ms durante o ataque leve. Cada tecla inicia um leve contra o troll atordoado. Tocar Espaço uma vez na recuperação para rolar à direita. Repetir a mesma tecla para tentar de novo. A leitura congela em 1,45 s. A tecla 0 restaura o duelo. As teclas 7 a 9 saem do ensaio e iniciam os outros cenários. Sem gravação de comandos pessoais.

[Grade de rolagem](../ComparativeResults/RollSummary.csv). CheckRecovery chama o mesmo controlador em 1098 ensaios sem interface. A 60 Hz o primeiro pedido aceito na grade de 5 ms passa de 385 para 355 ms. A 120 Hz passa de 380 para 345 ms. Não antecipa automaticamente a proteção. A 120 Hz o p95 até a primeira amostra protegida aumenta de 200 para 233,33 ms porque passam a ser aceitos pedidos mais antigos. Sem lacunas após a primeira aceitação nas 18 séries. Essa comparação depende da fase do quadro. Falta avaliação humana.

A execução completa usa Logs/ResearchPrecision.log no parâmetro -logFile. Depois executar pwsh -NoProfile -File Docs/TechnicalResearch/VerifyArena.ps1. Saídas esperadas RESEARCH PASS, CONTACT PASS e ARENA PASS. A postura usa Recovery.csv e a rolagem RollRecovery.csv. O validador rejeita sobreposição dos dois relatórios.

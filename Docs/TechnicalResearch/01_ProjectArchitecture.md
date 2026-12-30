# Auditoria | ponto de partida do Cinza
## D-C · configuração inspecionada
ProjectSettings/ProjectVersion.txt indica Unity 6000.7.1f1. Packages/manifest.json declara URP 17.7.0, Input System 6.7.0 e uGUI 2.7.0. GraphicsSettings.asset deixa a referência global vazia. Em ProjectSettings/QualitySettings.asset o índice 1 aponta pelo GUID 4b83569d67af61e458304325a23e5dfd para Assets/Settings/PC_RPAsset.asset. Avaliar o PC com o override URP de qualidade. Verificar a qualidade efetiva em execução antes de medir shaders.

## Fluxo do duelo
D-C · Em Assets/Duel.cs, Sanctuary parcial cria a dupla de Fighter. O bootstrap em tempo de execução e os campos compartilhados facilitam ensaios, mas uma mudança em uma parte pode mudar a ordem das demais. AdvanceDuel desconta freeze e subdivide o tempo restante em passos de até 1/120 s. O último pode ser menor. Isso não cria amostras de teclado a 120 Hz.
1. Simulate expira combo ocioso, atualiza memória de magia e projéteis e verifica término. Um acerto de magia pode encerrar a simulação antes da defesa.
2. Atualiza defesa, recupera postura, trata saída de stun e execução, regenera stamina e processa reações. Só então admite a ação pendente em Idle.
3. Stats escolhe BrawlTiming para o troll. Brawl.cs consulta Pose para contato. Motion.cs, Stride.cs e Swordplay.cs articulam o corpo procedural. Alterar a apresentação do punho pode alterar a validade de um golpe.
4. BossTactics.cs planeja, EnemyReactions.cs resolve respostas, SpellAwareness.cs mantém contexto de magia. Defense.cs e Posture.cs separam reconhecimento da guarda de quebra e efeito. ShoulderCamera.cs controla a orientação da visão.

## Direção e restrições
D-C · Memory/PROJECT_CONTEXT.md registra protótipo Windows, Errante sem armadura, floresta e trilha F3, estudo de realismo e alternativa pixelada F4. A câmera atual acompanha por trás com lock. A nova referência pede mais altura e distância, com realismo pictórico. Manter o enquadramento atual como controle. Casa e narrativa ficam fora desta rodada.
I · O maior risco de manutenção é o acoplamento temporal entre apresentação e dano. Separar arquivos partial não isola o estado. P · Começar com rastreamento passivo nos ensaios de DuelChecks.cs. Preservar os testes de trilha e duelo existentes. Logs anteriores não equivalem a uma execução nesta pesquisa.

[Índice](00_ResearchIndex.md) · [Fontes](16_ResearchSources.md)

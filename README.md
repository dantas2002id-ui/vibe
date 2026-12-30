# Cinza

Protótipo de combate 3D em uma floresta medieval, com câmera em terceira pessoa e acabamento pixel art.

![Duelo na Mata das Brumas](Captures/preview.png)

## Restaurar no Windows

Para testar movimento sem combate, pressione F3 no duelo ou abra Trilha.cmd depois de compilar. F3 alterna entre modos e reinicia o duelo. Na trilha, WASD anda, o mouse gira a câmera, Shift esquerdo corre, Espaço rola, F salta e R volta ao início.

Abra a raiz deste repositório pelo Unity Hub com Unity 6000.7.1f1. Aguarde a restauração dos pacotes e abra Assets/Scenes/SampleScene.unity. Use Play para jogar e F1 para ver os comandos.

Para gerar Build/Cinza.exe, execute na raiz com o Editor fechado em PowerShell.

~~~powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe' -batchmode -quit -projectPath "$PWD" -executeMethod CinzaBuild.Windows -logFile "$PWD/compile.log" | Out-Null
~~~

A cena, o código, os shaders, as configurações, os pacotes declarados, as capturas e a documentação estão versionados. O executável, os caches e as ferramentas portáteis externas são locais. O Blender e game-dev são opcionais para editar arte e dispensáveis para compilar o jogo. Veja [ferramentas](Memory/TOOLKIT.md).

## Errante e movimentação

![Errante em guarda, com a nova gola e as mãos na espada](Captures/PerfilPele.jpg)

- O Errante usa camisa de linho e colete. A [vista frontal](Captures/Pele.jpg) mostra o acabamento da pele e a união do pescoço com a gola e a mandíbula.
- Na [corrida](Captures/Corrida.jpg), o tronco se inclina para a frente e o braço livre acompanha a passada. Na [rolagem](Captures/Rolagem.jpg), a malha do corpo determina o contato com o chão.
- O Errante e o soldado usam o mesmo cálculo de alcance para manter as mãos na espada. Na conjuração, a mão livre acompanha a carga e o disparo.
- O [Troll da Mata](Captures/Troll-Punhos.jpg) luta com as mãos nuas. Observe o preparo dos punhos para distinguir o esmagamento, o soco com avanço, a sequência rápida e a investida. F2 alterna entre o chefe e o soldado armado.
- A [Trilha do Vale](Captures/Trilha.jpg) permite avaliar caminhada, corrida, curvas, saltos e esquivas sem inimigos.

### Como conferir

Depois de compilar, execute no PowerShell da raiz do projeto.

~~~powershell
New-Item -ItemType Directory -Force Logs | Out-Null
Start-Process .\Build\Cinza.exe -ArgumentList "-cinzaTest -logFile `"$PWD/Logs/Test.log`"" -Wait
Select-String 'BRAWL|TROLL samples|GRIP samples|ROLL support|TRAIL regression|CINZA TEST' Logs/Test.log
~~~

A última execução passou nos testes de combate e trilha. Em 1.215 amostras de empunhadura e 232 poses de rolagem, os testes não detectaram separação das mãos do cabo nem das bordas do pescoço na precisão registrada. Ainda falta avaliar manualmente o retorno à guarda após mudanças bruscas de direção.

Consulte o [histórico](Memory/SESSION_HISTORY.md), as [medições](Memory/OPTIMIZATION.md) e as [tarefas](Planning/TASKS.md). Os vídeos de prévia ficam fora do repositório.

## Estudo visual
A versão de teste abre com materiais realistas. F4 alterna a apresentação durante o duelo ou a trilha. O modo pixelado mantém 360 linhas. O estudo usa a altura da tela com mínimo de 720 linhas. O rosto é uma escultura procedural com textura frontal. O corpo e a vegetação ainda usam a geometria estilizada do protótipo.

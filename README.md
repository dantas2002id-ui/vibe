# Cinza

Protótipo de combate 3D em uma floresta medieval, com câmera em terceira pessoa e acabamento pixel art.

![Duelo na Mata das Brumas](Captures/preview.png)

## Restaurar no Windows

Abra a raiz deste repositório pelo Unity Hub com Unity 6000.7.1f1. Aguarde a restauração dos pacotes e abra Assets/Scenes/SampleScene.unity. Use Play para jogar e F1 para ver os comandos.

Para gerar Build/Cinza.exe, execute na raiz com o Editor fechado em PowerShell.

~~~powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe' -batchmode -quit -projectPath "$PWD" -executeMethod CinzaBuild.Windows -logFile "$PWD/compile.log" | Out-Null
~~~

A cena, o código, os shaders, as configurações, os pacotes declarados, as capturas e a documentação estão versionados. O executável, os caches e as ferramentas portáteis externas são locais. O Blender e game-dev são opcionais para editar arte e dispensáveis para compilar o jogo. Veja [ferramentas](Memory/TOOLKIT.md).

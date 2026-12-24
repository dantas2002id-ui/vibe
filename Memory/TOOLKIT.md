# Ferramentas do Cinza

Execute a partir da raiz do jogo. Binários portáteis em ../.tools/cinza, fora de Assets. A instalação é local a este workspace. Não publicar esse diretório com o jogo.

    .\Tools\Test-Toolkit.ps1
    .\Tools\game-dev.cmd --version
    .\Tools\game-dev.cmd asset inspect ..\.tools\cinza\sample.glb --json
    .\Tools\game-dev.cmd asset validate ..\.tools\cinza\normalized.glb --json

Para um modelo próprio, usar caminhos novos e preservar a origem. A normalização é opcional. Conferir unidades, eixos, pivôs, materiais, esqueleto e animações antes e depois. Um GLB validado ainda precisa ser testado no Unity. Para a importação atual, preferir FBX exportado do Blender e texturas em arquivos separados. Avaliar glTFast se GLB virar formato de produção.

    .\Tools\game-dev.cmd asset normalize entrada.glb --output saida.glb --jsonl

## Instalação local e manutenção

- [Game Development Studio](https://github.com/theisegoria/game-development-studio/releases/tag/v1.5.1) 1.5.1, distinto do plugin de instruções 1.0.2. [Node](https://nodejs.org/dist/v24.24.0/) 24.24.0 e [Blender](https://download.blender.org/release/Blender4.5/) 4.5.18 LTS. SHA-256 dos arquivos conferidos e registrados em ../.tools/cinza/verified.txt. O lançador fixa o hash do executável do Blender. Ao atualizar, revisar a origem, o hash e o caminho.
- Na pasta de ferramentas, package.json e package-lock.json registram as substituições locais do SDK MCP para 1.32.3 e Zod para 4.6.7. O pacote original pede Zod 3. Testes locais passaram, compatibilidade com todos os comandos não verificada. Reinstalação de dependências com npm ci --ignore-scripts usando o Node local e o tarball preservado. Repetir npm audit e os testes. Sem servidor ou chaves de provedores.
- Blender em ../.tools/cinza/blender-4.5.18-windows-x64/blender.exe. Para automação local usar --background --factory-startup --disable-autoexec com scripts próprios. [Exportação glTF](https://docs.blender.org/manual/en/4.5/addons/import_export/scene_gltf2.html).
- O diagnóstico genérico não equivale a captura do Cinza. Os modelos de adaptador encontrados foram generic-sample e genome-game. Para o jogo, usar Build/Cinza.exe -cinzaTest e conferir CINZA TEST True no log novo. O teste atualiza PNGs em Captures/. Nenhum teste de jogo foi necessário para instalar ferramentas. Metal requer macOS. BasisU e CoACD permanecem opcionais para compressão e colisores complexos.

## Prioridades de trabalho propostas

1. Arte e leitura. Comparar silhueta e lâmina em repouso, giro, parry e execução contra mata e fogo. Conferir 1280×720 e 1920×1080 e uma resolução não múltipla de 360. Separar cintilação de textura, escala de saída e movimento da câmera antes de mexer em Grove.shader ou Stone.shader. [Discussão sobre pixelização 3D](https://www.reddit.com/r/Unity3D/comments/1ny72xg/) traz hipóteses, não uma correção comprovada no Cinza.
2. Animação. Knight.cs e Motion.cs já articulam peças por código. Prototipar [Two Bone IK](https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.2/manual/constraints/TwoBoneIKConstraint.html) em personagem com rig se necessário. Conferir posição da mão na empunhadura, cotovelo, pé plantado e ordem de avaliação das camadas. [Discussão sobre IK e animação aditiva](https://discussions.unity.com/t/additive-animations-on-top-of-ik/889937).
3. Câmera. Usar [Third Person Follow](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineThirdPersonFollow.html) como referência de pivô e amortecimento. Comparar com ShoulderCamera.cs em esquiva lateral e ao passar junto a um arco antes de trocar a câmera.
4. Desempenho. Usar [Profiler no Player](https://docs.unity3d.com/6000.0/Documentation/Manual/profiler-profiling-applications.html) em build de desenvolvimento, Frame Debugger para passes e Unity Test Framework para regressões quando necessário. Comparar mesma sequência e resolução, tempo de CPU/GPU e alocações. Não inferir FPS de um teste funcional.
5. Integração. Unity CLI 1.4.0 verificada. Preferir [CLI oficial](https://github.com/Unity-Technologies/skills/blob/main/skills/unity-cli/SKILL.md) e testes existentes. Context7 para documentação, Sound para áudio solicitado. Nenhum pacote adicional do Unity, serviço remoto, assinatura ou mudança de backend foi aplicado.


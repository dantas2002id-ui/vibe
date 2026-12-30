# Cinza | auditoria do ambiente contra o anexo

Somente inventário. Presente significa localizado. Disponível não implica ativado, licenciado para cada asset ou testado em produção. Caminhos relativos à raiz do Cinza. Referência operacional em [TOOLKIT](../../Memory/TOOLKIT.md).

## 1 · Estação e dependências

- Editor 6000.7.1f1 em ProjectSettings/ProjectVersion.txt e na instalação. Unity Hub registrado pelo Windows como 4.0.4.65535. Git 2.56.0.windows.4. Espaço livre aproximado C 98 GB e D 469 GB.
- Ryzen 7 5700G, 31,9 GiB de RAM utilizável, RTX 5060 Ti com 16.311 MiB reportados por nvidia-smi. Windows 11 e monitor QHD informados pelo usuário. Resolução ativa não confirmada.
- Python global aponta ao alias WindowsApps que falhou. O intérprete do Blender respondeu 3.11.15. Node local 24.24.0 e game-dev 1.5.1 conforme guia, binários e arquivos presentes. O guia registra substituições locais do SDK MCP e Zod 4 em lugar de 3. Compatibilidade parcial já registrada, evitar atualização indiscriminada.
- Assets tem 30 scripts C#, três shaders, dois HLSL, dois PNG e uma cena. Packages e ProjectSettings definem o projeto. Build e Captures contêm resultados anteriores. Tools abriga automação e Smithbox. O inventário não iniciou editores ou testes que regeneram capturas.

## 2–5 · Blender e integração

|Requisito|Evidência|Pendente|
|---|---|---|
|Blender|../.tools/cinza/blender-4.5.18-windows-x64/blender.exe, LTS portátil. Python integrado, io_scene_fbx, io_scene_gltf2 e rigify em 4.5/scripts/addons_core.|Confirmar ativação, GPU Cycles CUDA/OptiX, diretórios de saída e exportação de rig sem controles.|
|MPFB 2 e anatomia|Não localizado na distribuição consultada. Rigify incluído.|Verificar extensões de usuário, conteúdo e licenças, retopologia, UV, pesos, IK/FK e deformação.|
|Automação Blender|Tools/game-dev.cmd, Tools/Test-Toolkit.ps1 e exemplos GLB locais. O teste de referência verifica 12 triângulos.|GLB simples não valida humanoide. Sem MCP Blender exposto nesta sessão. Python local é alternativa já disponível.|
|Automação Unity|Assets/Editor/CinzaBuild.cs chama BuildPipeline. DuelChecks, DemoRecorder e ShoulderCamera são próprios. Skills Unity disponíveis.|Sem MCP Unity exposto nesta sessão nem pacote correspondente identificado. Falta validar inspeção interativa, console, Animator e Play Mode. Não instalar uma segunda ponte por padrão.|

## 6 · Unity

Packages/manifest.json, packages-lock.json e Library/PackageCache confirmam URP 17.7.0, Shader Graph 17.7.0 transitivo, Test Framework 1.9.0 e Performance Testing 6.7.0. GraphicsSettings tem referência global vazia, mas QualitySettings seleciona índice 1, cujo GUID resolve para Assets/Settings/PC_RPAsset.asset. Portanto o perfil PC configura URP. Sem troca de pipeline. Sem gráfico .shadergraph no jogo ou relatório novo de profiling.

Outras dependências diretas do manifesto incluem Input System 6.7.0, uGUI 2.7.0, Collab Proxy 2.15.0, Rider 3.1.2, Visual Studio 2.0.29 e módulos internos, inclusive partículas, IA e animação.

Ausentes do lock consultado como pacotes separados estão Animation Rigging, Cinemachine, Visual Effect Graph, AI Navigation, ProBuilder e Recorder. A câmera e captura próprias já cobrem parte da finalidade. Avaliar cada lacuna pelo teste prático. Os módulos internos de IA e partículas não demonstram instalação de AI Navigation ou VFX Graph.

## 7–9 · Conteúdo e pesquisa

- Mixamo e outras bibliotecas não têm conjunto de clipes humanoides importado em Assets. Faltam origem, permissão de uso, retarget e validação de idle, marcha, corrida, sprint, deslocamento lateral, esquiva, espada, guarda e impacto.
- Material Maker e editores dedicados não foram confirmados. Blender oferece uma rota para UV e baking ainda sem validação nesta cadeia. Não foi confirmado catálogo PBR licenciado de Poly Haven ou ambientCG. Registrar licença por recurso antes de importar.
- Smithbox 3.0.0 isolado em Tools, com executáveis Vulkan, OpenGL e MCP. A consulta anterior está em [evidências](../TechnicalResearch/33_BossEvidence.md). Binário MCP não demonstra servidor ativo. AssetRipper, Cpp2IL, Il2CppDumper, ILSpy, DSAnimStudio, xEdit, Creation Kit, Champollion, leitor BSA e RenderDoc não foram confirmados como ferramentas configuradas do projeto. São opcionais conforme o título. O inventário não varreu os SSDs nem a Steam. Parte do registro do Windows teve acesso restrito.

## 10–14 · O que falta comprovar

1. Priorizar um humanoide original ou licenciado em cena isolada. Não há FBX, GLB, .blend, .anim, .controller ou avatar separado em Assets. A única cena é SampleScene. A modelagem procedural atual não comprova o fluxo solicitado.
2. Validar malha contínua, UV, materiais, esqueleto de deformação, pesos e exportação FBX. Conferir escala, eixos, Humanoid Avatar, Animator, giros, pés, mãos, juntas, câmera e desempenho. Comparar com o protagonista antes de considerar migração.
3. Preservar o trabalho pendente antes de qualquer instalação ou experiência. Git já indicava alterações em Assets, Packages e ProjectSettings. Não foi criado checkpoint nesta conferência documental. O bundle existente não comprova cobertura das alterações atuais.
4. Os dez documentos específicos pedidos no anexo ainda não estavam em Docs/DevelopmentEnvironment. Este inventário consolida o diagnóstico. Permanecem pendentes InstalledTools, UnityPackages, BlenderConfiguration, MCPIntegrations, CharacterPipeline, AnimationPipeline, MaterialPipeline, ResearchTools, ToolLicenses e ValidationResults com testes e recuperação reais. AGENTS.md já referencia o guia local.

Nenhuma instalação, alteração de preferências, importação, autenticação, aceite de termos ou execução de cena nesta rodada.

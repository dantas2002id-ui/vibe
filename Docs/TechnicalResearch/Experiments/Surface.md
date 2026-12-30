# Materiais e leitura do personagem

## O que foi possível confirmar em No Rest for the Wicked

WickedMeta.cjs abre cinco arquivos locais com acesso de leitura. Cabeçalho e metadados do formato serializado 22, Unity 6000.1.15f1. Verificado tamanho declarado contra tamanho real e intervalos de todos os objetos. A árvore de tipos está ausente nos cinco. Não foram lidos os corpos dos objetos, extraídos recursos, iniciados jogos ou interpretados shaders proprietários. Referências de formato e identificadores públicos em [AssetStudio](https://github.com/Perfare/AssetStudio/blob/master/AssetStudio/SerializedFile.cs) e [Unity Class ID](https://docs.unity3d.com/6000.0/Documentation/Manual/ClassIDReference.html).

[Metadados agregados](../ComparativeResults/WickedMeta.csv). globalgamemanagers tem 19 objetos, globalgamemanagers.assets 6359, resources.assets 4549, level0 22, sharedassets0.assets 7. Entre eles há 156 materiais, 509 Texture2D, 140 shaders, 31 compute shaders, 31 malhas e um RenderTexture. Em globalgamemanagers.assets, 29 registros de ComputeShader somam 11.370.800 bytes serializados. Os cinco arquivos não cobrem o catálogo inteiro. Contagens não permitem afirmar quais passes foram ligados, qual shader trata a pele ou quanto tempo de GPU consome cada operação. A pesquisa anterior de assemblies está em [materiais](../08_NoRestForTheWicked_Shaders.md).

## Experimento próprio

Abrir Assets/MaterialLab/Surface.unity no editor e entrar em Play Mode. A cena contém uma cópia do FieldLab. A partir de 1,15 s congela o modelo. Usar 0 para URP Lit original, 1 para cinza, 2 para cor local, 3 para textura e normal, 4 para tecido, brilho de metal e pele e 5 para bruma por distância. L troca a direção de luz. A cena não está na lista de build. Em Assets/Duel.cs a única edição desta etapa adiciona o caminho da cena à exceção de inicialização sob UNITY_EDITOR. A primeira execução teve interferência da floresta e foi descartada. O verificador agora exige um único FieldMotion e ausência de Sanctuary.

Hipótese de que luz de preenchimento fria em áreas de sombra melhore a leitura do rosto sem saturar metal. Assets/MaterialLab/Warden.shader usa a luz principal do URP e harmônicos ambientes, cor do material, perturbação da normal, trama com atenuação por derivadas, resposta especular dependente de superfície, preenchimento direcional e compressão suave de altas luzes em metais. Trata-se de aproximação artística. Não calcula transporte físico na pele. Mantém as malhas e mapas do projeto. As variantes usam a mesma implementação com parâmetros diferentes. Não medir custo isolado de uma instrução a partir das diferenças entre elas.

Executar SurfaceStudyCheck.Run pelo comando de [Arena](Arena.md) com Logs/SurfaceStudy.log. Conferir SURFACE PASS e executar pwsh -NoProfile -File Docs/TechnicalResearch/SurfaceAudit.ps1. O teste usa PC_RPAsset, resolução de 640 × 640, 46 renderizadores e 14 materiais temporários, câmera fixa, luz quente nas rotações de 38° com yaw 143° e 38°. Oito quadros de aquecimento e 24 amostras por combinação, total de 288. O deslocamento observado da cabeça ficou em zero. A cena usa o ambiente do laboratório e não valida sombras entre árvores.

## Leitura e custo

[Tempos](../ComparativeResults/Surface.csv), [regiões finais](../ComparativeResults/SurfaceReadout.csv), [primeiro teste](../ComparativeResults/FirstReadout.csv) e [antes da correção do metal](../ComparativeResults/SurfaceBeforeMetal.csv). A análise usa média e desvio padrão de luma nos valores RGB da captura em escala de 0 a 255, sem linearização. Regiões fixas são aproximações. A primeira leitura de calça incluía o pomo e a de lâmina incluía fundo. Somente comparar face entre a primeira e a última versão. As duas últimas usam as mesmas regiões.

|Modo|Luz|Média rosto|Desvio rosto|CPU mediana em ms|CPU p95 em ms|
|---|---|---:|---:|---:|---:|
|Lit|Frontal|72,50|23,32|1,477|1,998|
|4|Frontal|79,64|22,25|1,186|1,804|
|Lit|Contraluz|55,84|6,40|1,549|2,539|
|4|Contraluz|65,83|11,36|1,187|1,518|

No modo 4 em contraluz o desvio passou de 6,24 para 11,36 após o preenchimento. A compressão acima do pico linear 0,64 reduziu de 71 a zero os pixels com canal no limite na região do pomo sob luz frontal, mantendo a leitura média da amostra da lâmina em 166. A inspeção visual mostrou mais definição no nariz e na boca. O formato do cabelo, os dedos e a silhueta das botas ainda dependem da geometria.

Tempo da chamada Camera.Render na CPU em editor, sujeito a aquecimento, sincronização e ordem fixa de captura. FrameTimingManager não forneceu tempo útil de GPU. Não inferir ganho de desempenho no jogo. O contador de memória registrou 4.916.256 bytes para o alvo e 42.224 bytes para os materiais temporários. Não é a memória total de vídeo.

Próximo ensaio deve inverter a ordem de medição, isolar GPU em player de teste, validar movimento e analisar oclusão de efeitos durante deflexões. Sem promoção de shader.

### Capturas selecionadas

|URP Lit|Material 4|
|---|---|
|![Frontal original](../ComparativeResults/Frames/Material0.png)|![Frontal experimental](../ComparativeResults/Frames/Material4.png)|
|![Contraluz original](../ComparativeResults/Frames/Material6.png)|![Contraluz experimental](../ComparativeResults/Frames/Material10.png)|

## Ordem invertida

Executar SurfaceStudyCheck.Reverse com Logs/SurfaceReverse.log. O relatório [SurfaceOrder.csv](../ComparativeResults/SurfaceOrder.csv) compara os arquivos originais e os gerados na ordem inversa. As 12 capturas foram idênticas byte a byte. A mediana frontal de Lit mudou de 1,477 para 1,281 ms. Em contraluz, o modo 4 passou de 1,187 para 1,118 ms. Não atribuir essas oscilações ao shader. O teste não mede a GPU.

# Construção de mundo e travessia

## Escopo da leitura de Skyrim

WorldAudit.cjs percorre Skyrim.esm da instalação Special Edition em memória. Apenas o mestre base, sem resolução de alterações posteriores de DLC, saves ou mods. As informações salvas são agregadas. O leitor valida limites de grupos e tamanhos após descompressão zlib convencional e relaciona registros por FormID na mesma origem. Não exporta geometria, nomes de personagens, cenas, sons ou scripts. Estrutura conferida em [formato de plugins](https://github.com/BadDogSkyrim/BethesdaLibrary/blob/main/docs/file-formats/plugins.md) e nas definições Mutagen de [Cell](https://raw.githubusercontent.com/Mutagen-Modding/Mutagen/dev/Mutagen.Bethesda.Skyrim/Records/Major%20Records/Cell.xml), [PlacedObject](https://raw.githubusercontent.com/Mutagen-Modding/Mutagen/dev/Mutagen.Bethesda.Skyrim/Records/Major%20Records/PlacedObject.xml), [Location](https://raw.githubusercontent.com/Mutagen-Modding/Mutagen/dev/Mutagen.Bethesda.Skyrim/Records/Major%20Records/Location.xml) e [Region](https://raw.githubusercontent.com/Mutagen-Modding/Mutagen/dev/Mutagen.Bethesda.Skyrim/Records/Major%20Records/Region.xml).

### Armazenamento e localização

[Visão geral](../ComparativeResults/WorldOverview.json) e [células](../ComparativeResults/WorldCells.csv). 37 espaços, 17.568 células, 638 locais com 617 vínculos de pai resolvidos, 317 regiões das quais 53 trazem RDWT. As 703.837 referências de objetos e atores foram relacionadas a uma célula. Para referências externas, tentar o endereço da posição com piso matemático em X e Y por 4096 unidades, inclusive coordenadas negativas. Manter associação de origem se não houver célula espacial. [Escala da grade e LOD](https://dyndolod.info/How-LOD-Works).

Em 18.843 referências o destino espacial diferiu do grupo de armazenamento. [Comparação](../ComparativeResults/WorldStorage.csv). No maior exterior, 11.186 células, pelo armazenamento apenas uma tinha marcador. Pela posição são 342. As células com referência de porta passam de uma para 343. Conclusão para o Cinza: indexar por posição separadamente de persistência e propriedade. Um objeto persistente pode pertencer a outra área de ativação.

[Anéis de distância](../ComparativeResults/WorldRings.csv). Menor distância de Chebyshev em células até um marcador, com 5 representando 5 ou mais. A grade inteira inclui bordas pouco povoadas. Em células com marcador, 342/342 têm registro de navegação e 251/342 têm referência de base NPC_. No primeiro anel são 2163/2260 e 902/2260. No quarto, 235/426 e 20/426. Não inferir densidade de inimigos ativos, acessibilidade real ou efeito causal. Inclui referências inicialmente desabilitadas. Uma referência NAVM não comprova caminho contínuo. Campos de água são presença de XCLW, inclusive sentinelas.

### Portas e ambiente

As 1722 referências de teleporte resolvem pares recíprocos, 861 pares. Partindo do maior exterior, há 458 ligações orientadas para dentro, de 316 células para 345 interiores únicos. [Busca em largura](../ComparativeResults/WorldDepth.csv) seguindo portas recíprocas internas encontra mais 57 interiores no segundo salto, seis no terceiro e quatro no quarto. Os 178 restantes ficam fora desse subconjunto de origens e rotas. Não afirmar que são inalcançáveis.

[Vínculos no limiar](../ComparativeResults/WorldDoors.csv). Das 458 ligações, 452 têm ambiente acústico explícito no destino e duas na origem. 442 têm modelo de luz interno, 457 configuração de imagem e 290 zona de encontro. Ausência de campo não prova silêncio ou falta de luz. Pode existir herança. Hipótese de projeto: usar perfis independentes de som, luz e encontros, cada um com limite de ativação próprio. A identidade de local pode continuar após a porta.

### Rotinas e encontros

[Inventário](../ComparativeResults/WorldRoutines.json) e [atividade por categoria](../ComparativeResults/WorldActivity.csv). Ver [NPC](https://raw.githubusercontent.com/Mutagen-Modding/Mutagen/dev/Mutagen.Bethesda.Skyrim/Records/Major%20Records/Npc.xml), [Package](https://raw.githubusercontent.com/Mutagen-Modding/Mutagen/dev/Mutagen.Bethesda.Skyrim/Records/Major%20Records/Package.xml) e [EncounterZone](https://raw.githubusercontent.com/Mutagen-Modding/Mutagen/dev/Mutagen.Bethesda.Skyrim/Records/Major%20Records/EncounterZone.xml). Das 5118 bases de NPC, 2052 ligam diretamente ao menos um pacote, 1285 ligam vários e 765 apontam a horário entre 0 e 23 no campo PSDT. A presença de múltiplos pacotes com horário não implica horas distintas. Não resolvemos herança de template, aliases de missão, scripts ou prioridade em execução. Das 527 listas de NPC, 78 apontam para outras listas e 200 possuem entradas de níveis diferentes. Isto não prova ciclos.

|Categoria do local|Células internas|Com ator que tem horário explícito|Com zona explícita|Com modelo de luz|
|---|---:|---:|---:|---:|
|Casa|119|97|7|116|
|Loja|26|22|1|26|
|Estalagem|22|16|1|21|
|Masmorra|224|6|215|223|
|Mina|17|6|2|17|

Categorias por palavras-chave diretas do local em XLCN. Podem se sobrepor. Ator colocado é um indício de atividade e pode se deslocar ou permanecer desabilitado. Para a casa do Cinza, propor uma agenda com local preferido e substituição temporária por ameaça. Para a ruína, uma regra separada de ocupação e retorno. Não atrelar a ressurreição do encontro à entrada no prédio.

### Distância e representação

ArchiveAudit.cjs consulta apenas o índice dos arquivos numerados Meshes e Textures em BSA 105. [Formato](https://fileformats.org/data/archive/bsa/) e [tabela](../ComparativeResults/ArchiveLOD.csv). Contagens de pastas, arquivos e tamanhos das tabelas validadas. Em Meshes1 existem 9584 BTR, 1078 BTO e 386 BTT. Entre eles, 8283, 2073, 560 e 132 nomes com o segundo campo 4, 8, 16 e 32. O filtro DDS por pasta contendo terrain é amplo e não comprova carregamento. Manter uma silhueta distante barata e ativar objetos pequenos depois é proposta compatível com a escala atual.

## Experimento original da capela

Assets/Scenes/CrossingLab.unity em Play Mode. W e S movem a câmera, teclas 1 a 3 selecionam vistas. O laboratório usa a floresta local, alvenaria com material próprio, vegetação e um altar votivo. Movimento sobre trilho de 9,55 m. Sem jogador controlável, NPC ou streaming de disco. Assets/Editor/Vigil.shader dá resposta de luz às tochas e velas. A primeira captura reutilizava a textura de casca nas paredes. O material de pedra e o enquadramento foram corrigidos.

|Exterior|Entrada|Interior|
|---|---|---|
|![Exterior](../ComparativeResults/Frames/Crossing0.png)|![Entrada](../ComparativeResults/Frames/Crossing57.png)|![Capela](../ComparativeResults/Frames/Crossing72.png)|

Executar CrossingCheck.Run com Logs/Crossing.log e node Docs/TechnicalResearch/CrossingAudit.cjs. CROSSING PASS. [201 posições](../ComparativeResults/Crossing.csv) e [métricas](../ComparativeResults/CrossingMetrics.json). Detalhes entram em z −4,777 e saem em −5,636 na volta. Duas mudanças e nenhuma extra durante 60 oscilações perto do limiar. A maior variação de luma média foi 3,5269 em 255. A posição inicial repetida voltou ao mesmo valor. Câmera renderizada em lote, sem medir custo de GPU ou carregamento de disco.

[Vento](../ComparativeResults/CrossingAudio.csv) gerado por ruído filtrado em memória, sem músicas ou sons externos. Mistura suavizada entre −1,1 e +1,1 m. Verificação numérica a 48 kHz em blocos de 50 ms. Média de RMS de 0,0172 fora e 0,00542 dentro, queda aproximada de 10 dB. Pico 0,07294. O ensaio não ouviu o dispositivo. A versão interativa usa a frequência do dispositivo. Próximo controle deve incluir passagem lateral, três aproximações independentes, percepção em movimento e um ponto de coleta com retorno persistente.

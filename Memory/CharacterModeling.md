# Estudo do Errante | modelagem

[Anatomia](CharacterAnatomy.md) · [Esqueleto](CharacterRigging.md) · [Pesos](CharacterSkinning.md) · [Materiais](CharacterMaterials.md) · [Validação](CharacterValidation.md)

## Diagnóstico anterior à alteração

O Errante de combate combina anéis de 12 pontos nos membros (Assets/LimbSkin.cs), pescoço com 7 fileiras de 32 pontos (Anatomy.cs) e influência procedural do quadril na cintura (Stride.cs). Partes seguem referenciais distintos. O troll usa uma superfície de distância de célula 0,027 (TrollSkin.cs), que une volumes, mas não mantém a mesma topologia de deformação de um humanoide. Não há uma contagem fixa representativa do troll em todas as poses. Separar esse problema do shader e dos tempos de combate.

O Lab já oferece base anatômica, mas delimita materiais por altura e coordenada lateral no corpo. As fronteiras seguem as faces, o pé parece pintado e os dedos não seguram uma arma. A primeira medição encontrou 884 vértices com mais de quatro pesos. Os quatro ciclos originais animam principalmente rotações periódicas. O script tenta acertar um único alvo de mão e ajusta altura dos tornozelos sem prender o apoio. Não existe Blend Tree, máscara ou simulação de circulação de peso completa. Root Motion está desligado. Essas observações motivaram uma variante antes de qualquer troca no combate.

## Referências e limites

Leitura local apenas de catálogos de diretório e oito bytes do maior contêiner selecionado por jogo. As duas bibliotecas estavam acessíveis. Nenhum arquivo de referência foi executado ou incorporado.

|Referência|Evidência local e fonte|Aplicação independente|
|---|---|---|
|Dragon’s Dogma 2|re_chunk_000.pak começa com KPKA. [Autodesk e Capcom](https://www.autodesk.com/blogs/media-and-entertainment/ideas-and-ingenuity-behind-capcoms-in-house-re-engine-tools-for-dragons-dogma-2/) contextualizam produção e otimização.|Separar articulação, controle de massa e adaptação ao piso. Não foi determinado o sistema muscular interno.|
|No Rest for the Wicked|11 arquivos bundle, maior com UnityFS. [Direção de arte com Moon Studios](https://www.youtube.com/watch?v=JgRxPqUi0j4) e [portfólio](https://tsabszy.artstation.com/projects/Al85Jq).|Diferenciar silhueta, tom e material de cada camada. A paleta e a geometria são do estudo.|
|Dark Souls III|8 pares BHD/BDT, Data5.bdt começa com BDF4. [Medições anteriores via Smithbox](../Docs/TechnicalResearch/29_DS3_Editor.md) mostram eventos e saídas distintas em 30000 e 30010.|Separar antecipação, aceleração e recuperação. Não deduzir curvas de raiz ou pesos de um evento.|
|Sekiro|Data5.bdt e [trocas já observadas](../Docs/TechnicalResearch/36_FullFights.md). [Entrevista](https://blog.playstation.com/2019/03/13/sekiro-shadows-die-twice-final-pre-launch-interview/).|Manter guarda e deflexão como respostas com tempos distintos. Nenhuma janela de dano alterada.|
|EA Sports FC 27|121 arquivos CAS e 100 TOC. [EA sobre captura de movimento](https://www.ea.com/playtesting/news/ea-markerless-motion-capture) é contexto geral, sem confirmação específica do jogo.|Comparar apoio, desaceleração e giro. Nenhuma mecânica esportiva.|

Os contêineres não comprovam hierarquias, shaders, polígonos, blend shapes, curvas ou mecanismos proprietários. Não houve extração de modelos ou nova observação em execução desses cinco jogos. O escopo visual desta rodada é o FieldLab.

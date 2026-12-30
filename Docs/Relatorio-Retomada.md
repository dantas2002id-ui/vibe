# Cinza · Relatório de 29/12/2026

## Resultado

A diferença entre as poses do joelho direito permanece mesmo quando as amostras são alinhadas pela fase do passo. Na inversão da rota Zigzag, a versão F chega à metade do balanço com flexão de 112° a 60 Hz, contra 68° a 30 Hz e 90° a 120 Hz. A orientação da bota também muda. Manter a correção no laboratório até testar a troca de apoio em passo fixo.

## Medições novas

O editor registrou quadril, joelho e tornozelo em 3D, eixo entre os quadris, direção dos dedos, estado do Animator e tempo normalizado. Foram 12 percursos com duas variantes, dois sentidos e três frequências. A tabela mostra a perna direita no sentido invertido.

|Variante|Hz|Flexão aos 7,82 s|Início e fim do balanço em s|Flexão no meio|Desvio lateral no meio em mm|
|---|---:|---:|---|---:|---:|
|E · Reserve|30|69,6°|7,795–7,947|75,6°|−57|
|E · Reserve|60|102,6°|7,775–7,907|113,4°|−89|
|E · Reserve|120|49,7°|7,831–7,947|88,8°|−65|
|F · Budget|30|74,5°|7,792–7,948|68,4°|−25|
|F · Budget|60|98,7°|7,775–7,899|112,1°|−143|
|F · Budget|120|56,8°|7,831–7,947|89,6°|−66|

Aos 7,82 s a sola de F estava a 175 mm do piso a 60 Hz e a 0,5 mm a 120 Hz. O ensaio anterior usava a amostra mais próxima. Este interpola os valores no instante solicitado. Para comparar a mesma fração da passada, selecionamos o intervalo de mais de 50 ms com a sola acima de 12 mm cujo centro fica mais próximo de 7,82 s. O desvio mede a projeção do joelho em relação à linha quadril–tornozelo no eixo lateral do quadril. Valores negativos indicam deslocamento para dentro. Não é uma medida clínica. A 30 Hz há só quatro amostras no balanço observado. Não há avaliação humana nem prova de que o controlador de animação seja a causa.

## Conteúdo do salvamento

O salvamento inclui as alterações acumuladas desde 0e91e8f, os recursos do projeto, estudos anteriores e a nova instrumentação do editor. A sessão atual não transferiu as propostas para a jogabilidade principal. Os arquivos ignorados pelo Git, incluindo caches, builds e logs locais, ficam fora do repositório. Os resultados numéricos estão em [Summary.csv](TechnicalResearch/ComparativeResults/KneePhase/Summary.csv).

- [Movimento e geometria](TechnicalResearch/Experiments/Switchback.md) — Budget passou nas duas rotas quanto a alcance e separação das botas. A aceleração do tornozelo ainda exige revisão.
- [Defesa](TechnicalResearch/Experiments/Variable.md) — o relógio absoluto funcionou em dois socos contra alvo parado. Faltam alvos que entram na área de contato durante o ataque.
- [IA](TechnicalResearch/Experiments/Encounters.md) — o ajuste da regra 17 ficou restrito à borda. Os resultados não justificam mudar o balanceamento.

## Verificação e retomada

Unity 6000.7.1f1 retornou SERIES PASS 12 com FieldSeries.Run e -cinzaKneePhase. VerifyCurrent.ps1 retornou CURRENT PASS para a bateria anterior. Para recalcular os 24 registros novos, executar node Docs/TechnicalResearch/KneePhase.cjs a partir da raiz. No menu Cinza → Comparar movimento, inverter o sentido e comparar E e F a 25% da velocidade. Próximo teste proposto com passo acumulado, registrando a troca de apoio e invertendo a ordem de resolução dos pés para investigar o desvio de 60 Hz.

# Trilha do laboratório com controle livre

Abrir o menu **Cinza → Comparar movimento**, selecionar **Explorar a trilha · controle livre** e dar foco à aba Game. A calibração da sola exige permanecer em repouso na placa inicial durante 0,65 s. O controlador ignora a entrada nesse intervalo. WASD usa os eixos fixos da trilha. Shift esquerdo corre, Espaço mantém a direção do corpo para testar passos laterais e recuos. A janela também oferece foco nos pés, redução a 25% e avanço por quadro. Encerrar o Play para voltar. Apenas a prévia de rotas gravadas pausa aos 12 s.

O terreno é a cena Field.unity. O movimento é de laboratório, com aceleração e frenagem próprias e limites de percurso. Não existe integração com inimigos ou inventário. A câmera fica voltada para a subida e não gira com o personagem. O teste de entrada usa vetores simulados no mesmo caminho de locomoção depois da leitura de teclado e não prova o funcionamento físico do teclado.

## Evidência e limites

O modo Terrain mede o roteiro original de 25 s em rampa, degraus e lajes inclinadas, seguido de poses de combate. A variante Free injeta uma sequência de deslocamentos laterais, corrida de ida, parada, retorno e frenagem no controlador novo. São protocolos diferentes. A telemetria usa o solo imediatamente abaixo de cada vértice da sola. Deslizamento é o máximo por intervalo da distância horizontal média dos vértices com contato em duas amostras, exigindo ao menos oito vértices. Valores dependem do passo de tempo. Quadros sem apoio têm ambas as solas acima de 12 mm. Este teste não mede forças nem colisões da perna com o espelho vertical de cada degrau.

## Resultado

Recalcular só a posição de pouso com a orientação anterior deixou 29 amostras abaixo do piso em mais de 12 mm a 60 Hz. Reamostrar a orientação eliminou as penetrações, mas o retângulo aproximado das botas causou 20 quadros sem apoio. Na versão final, cada sola é amostrada uma vez em posição neutra e usada tanto para pouso quanto em voo. O pé sobe antes de avançar na escada e adianta a descida do percurso horizontal antes de baixar. A folga sobre a borda cresce até 21 mm durante o arco e se anula no contato. Os 128 pontos por sola são caros para múltiplos personagens. Medir o custo isolado antes de considerar produção.

|Hz|Máximo por intervalo no terreno em mm|Acumulado terreno antes → depois em mm|Máximo no controle livre em mm|Pico de joelho no controle livre em °/s antes → depois|
|---|---|---|---|---|
|30|2,180|8,06 → 20,22|2,674|2184 → 1910|
|60|2,476|34,26 → 30,08|3,075|3114 → 2534|
|120|2,574|68,85 → 57,23|3,021|3500 → 3172|

Nos seis percursos não houve amostra útil com as duas solas acima de 12 mm ou com bota sem separação confirmada. O máximo erro de alcance foi 0,007 mm. O acumulado de 30 Hz piorou apesar do pico menor. O pico de joelho de 3172°/s a 120 Hz continua alto na descida. O teste não garante os mesmos resultados para trajetórias arbitrárias. Não habilitar no duelo.

Métodos de Unity em processos separados sem -quit. FieldSlip.TerrainLow, Terrain, TerrainHigh, FreeLow, Free e FreeHigh, além de FieldReview.CheckFree. A prévia de 60 Hz chegou a Z 10,95 e voltou a −3,25. Ver [terreno](../ComparativeResults/Terrain.csv) e [controle livre](../ComparativeResults/Free.csv). TerrainAudit.cjs e FreeAudit.cjs são executados por VerifyCurrent.ps1. As referências intermediárias estão em ComparativeResults/HipBaseline.

|Rampa|Subida|Descida|
|---|---|---|
|![Rampa](../ComparativeResults/Frames/Free3750.png)|![Escada](../ComparativeResults/Frames/Free4180.png)|![Volta](../ComparativeResults/Frames/Free7900.png)|

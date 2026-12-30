# Quadril na troca de direção

A referência histórica está em ComparativeResults/HipBaseline. O ensaio manteve a rota do controlador com repetição nos dois sentidos nas três frequências. São posições do personagem de laboratório, sem mudanças no duelo.

Em 6,07833 s, a projeção X do centro dos quadris recebido antes do IK variou a +2,265 m/s nos dois sentidos. A oscilação adicional era −0,023 m/s. A translação de alcance trabalhava a favor do salto em um sentido e contra no outro. Alterar apenas o alcance arriscaria perder contato do pé. A correção age sobre o deslocamento lateral recebido antes de LoadShift, preservando as duas pernas como restrição. Os alvos, a raiz e a mão dominante não são espelhados pelo filtro.

O primeiro filtro amortecia qualquer variação com tempo de 45 ms. Na rota direta a 30 Hz o pico passou de 0,956 para 0,964 m/s. O resultado foi descartado. A variante seguinte preserva uma faixa de deslocamento livre de 0,18 m/s do quadril local. Acima dela, usa aproximação exponencial de 60 ms. Peso crescente em deslocamentos predominantemente laterais, suavizado em 65 ms, com correção limitada a 35 mm. São valores experimentais próprios. A faixa livre foi escolhida após medir o balanço regular perto de 0,14 m/s. O filtro usa exclusivamente dados do quadro corrente e memória da pose anterior.

|Hz|Sentido|Pico de velocidade relativa em m/s|Pico de aceleração em m/s²|
|---|---|---|---|
|30|Direto|0,956 → 0,956|28,65 → 28,65|
|30|Refletido|0,897 → 0,897|23,90 → 23,90|
|60|Direto|1,040 → 1,040|83,88 → 35,46|
|60|Refletido|0,999 → 0,999|85,67 → 35,12|
|120|Direto|2,408 → 1,660|381,71 → 152,40|
|120|Refletido|3,562 → 2,109|366,57 → 141,08|

A velocidade é a norma da diferença de posições por segundo após subtrair a translação da raiz. A aceleração usa a diferença vetorial das velocidades. Comparar cada frequência com sua própria referência. Nenhuma fase medida teve aumento nos máximos registrados de velocidade relativa ou aceleração. A assimetria residual a 120 Hz é 0,449 m/s. O maior erro do tornozelo permaneceu em 0,007 mm.

Reprodução por FieldSlip.BalanceLow, Balance, BalanceHigh, MirrorLow, Mirror e MirrorHigh. Executar VerifyCurrent.ps1 após os seis processos finalizarem. O script chama HipAudit.cjs antes de LateralAudit.cjs. O segundo rejeita aumentos por fase além da tolerância numérica e exige queda de pelo menos 40% na aceleração máxima do cruzamento a partir de 60 Hz. Ver [comparativo](../ComparativeResults/LateralComparison.csv) e [parcelas por amostra](../ComparativeResults/Lateral.csv). O ensaio é prescrito e ainda requer inspeção livre.

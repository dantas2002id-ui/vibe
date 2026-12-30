# Dark Souls III | deslocamento e câmera
## O que a instalação permite afirmar
D · C/common/DARK SOULS III/Game, build 10167187, DarkSoulsIII.exe 1.15.2.0. Em 18 há oito pares BHD/BDT, áudio FMOD, Bink e Steam API. Sem configuração solta pelos padrões pesquisados. Em 19 coexistem Dantelion, Havok Behavior, hkbCharacterControllerModifier, hkbClipGenerator, hkbBlenderGenerator, hkbStateMachine, hkbTransitionEffect, hkaDefaultAnimatedReferenceFrame, hkbFootIkDriver, hkbFootIkModifier, LockOn e Rolling.
I · Forte indicação de infraestrutura para combinar clipes, transições e deslocamento animado. Confiança baixa sobre quais nós estão ativos em caminhada. Um tipo de IK registrado não prova que os pés do jogador usam esse algoritmo. Não foi lido o grafo do personagem.
E · [D1] distingue caminhada e corrida por amplitude, sprint com stamina, rolamento direcional e recuo sem direção. Lock preserva a frente para o alvo e permite troca. [D2] vincula restrições à carga equipada. [D3] relata amostras de deslocamento da raiz em ataques. Isso sustenta separar avanço e extensão do braço. Não extrapolar para toda locomoção ou assumir faixas de peso de mods.

## D-C · referência mensurável em Assets/Duel.cs e ShoulderCamera.cs
Walk aproxima o vetor velocidade do desejado. Em linha reta, 4,6 unidades/s com aceleração 43 dá cerca de 107 ms até o máximo. Frear a 54 leva 85 ms e cerca de 0,196 unidade contínua. Inverter começa a 73 até cruzar zero e então volta a 43. Estimativa de 170 ms para inverter completamente. A integração discreta e os limites da arena alteram esses resultados. Guarda mira 2,1 unidades/s. RollDistance usa 2,88 × Ease(u × (1,45 − 0,45u)), u limitado por t/0,49. O incremento por diferença da curva preserva a distância ideal sem obstáculos.
TrackTarget durante a rolagem muda a suavização de 0,135 para 0,23 s e limita a velocidade de 255 para 145 graus/s. O eixo da câmera pode continuar girando depois de escolhida a direção do roll. Medir deslocamento em mundo e em tela separadamente.

## P · ensaio de movimento
|Caso|Manter constante|Medir e decidir|
|---|---|---|
|Partida, parada, 90° e 180°|piso plano, direção fixa de câmera, mesma entrada|tempo até 90% da velocidade, cruzamento de zero, distância de frenagem. Comparar inclinação do tórax com aceleração, não com yaw da câmera|
|Livre e travado|órbita nos dois sentidos e cruzamento pelo alvo|ângulo peito–alvo, raio e oscilação de tela. Separar direção dos pés da mira quando o erro crescer|
|Andar, correr, sprint|mesmo percurso, três amplitudes e comando de sprint|tempo em trecho central, cadência, consumo por distância. Tratar sprint como variante futura|
|Carga e esquiva|mesma trajetória, câmera lateral, três cargas documentadas|distância, tempo até novo comando e intervalo de imunidade por colisão controlada, medidos separadamente|
|Escadas, rampa, borda|subir e descer nos dois sentidos|erro vertical de sola, troca de apoio, penetração e deriva lateral. Medir raiz antes de corrigir pose|

P · Para terreno irregular testar uma cápsula com varredura e projeção tangencial, limite de degrau e normal de apoio filtrada. Ajustar pelve dentro do alcance das pernas e travar apenas o pé em apoio. Liberar na decolagem e no roll. Na parede consumir o trecho bloqueado da curva sem acumular impulso. Comparar com a trilha plana antes de alterar Stride. Preferir velocidade por código na exploração e curva por ação limitada por colisão nos golpes. Uma segunda fonte aplicando root motion integral duplicaria o avanço.
O · Sem velocidades, inclinações, distâncias ou tempos absolutos medidos em DS3. Para filmagem sem escala usar alturas do avatar por segundo e informar perspectiva e incerteza.

[Índice](00_ResearchIndex.md) · [Fontes](16_ResearchSources.md)

[Continuação da fase 1 · rodada 2](21_DS3_Locomotion.md)

[Atualização posterior · medições diretas dos pacotes e correções das hipóteses](31_EditorFindings.md)

# FieldLab | validação estrutural

Abrir Assets/FieldLab/Field.unity no editor e pressionar Play. A volta automática dura 25 s. C alterna ombro e vista externa. V alterna inspeção aproximada e tem prioridade. Na segunda volta o colete e a ombreira ficam ocultos. Para repetir a prova em lote com o editor fechado, executar Tools/CharacterLab/TestField.ps1. Com -Rebuild regenera FBX, configuração do estudo e cena. Checkpoint anterior em ../Cinza-preAnatomy.tar com fontes, configurações, documentação e scripts do laboratório, excluindo a área LocalReadOnly e os binários. Restaurar seletivamente em diretório separado para preservar mudanças posteriores.

## Evidência

Execução em Play Mode com relógio simulado a 30 fps. Logs/FieldPlay.log terminou com FIELD END True, 4.072 consultas de pé com superfície e 11 canais corretivos. 28 capturas geradas em Logs, com inspeção visual por amostragem. 19 fases do roteiro usando quatro ciclos e variações procedurais. A câmera traseira reproduz a distância, altura e campo de visão do perfil aberto de ShoulderCamera. Não reproduz colisão, suavização dinâmica e todos os modos de mira.

- [Repouso](../Docs/DevelopmentEnvironment/FieldEvidence/Field25.png) · [guarda](../Docs/DevelopmentEnvironment/FieldEvidence/Field27.png) · [corte](../Docs/DevelopmentEnvironment/FieldEvidence/Field14.png).
- [Subida](../Docs/DevelopmentEnvironment/FieldEvidence/Field3.png) · [descida](../Docs/DevelopmentEnvironment/FieldEvidence/Field7.png) · [terreno irregular](../Docs/DevelopmentEnvironment/FieldEvidence/Field6.png) · [ombro](../Docs/DevelopmentEnvironment/FieldEvidence/Field22.png).
- [Medições de deformação](CharacterSkinning.md) · [referências](CharacterModeling.md) · [ensaio de movimento](AnimationArchitecture.md) · [IK](ProceduralAnimation.md).

## Contato

FieldCheck deforma as duas solas via BakeMesh e mede a menor distância vertical assinada ao piso entre os vértices. Na primeira tentativa a escala FBX foi aplicada duas vezes. Os resultados inválidos foram descartados. O apoio estimado é o menor dos dois valores. Critério local de ensaio de 12 mm em cada uma das dez amostras, não uma tolerância universal.

|Amostra|Repouso|Marcha|Rampa|Subida|Corrida|Giro|Retorno|Descida|Sprint|Subida sem colete|
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
|Apoio em mm|0,5|0,5|−1,4|0,5|1,9|0|1,9|0,5|−1,4|0,5|

O retorno sobre lajes antes registrava penetração de 41,9 mm. A sondagem transversal e longitudinal após fixação corrigiu a amostra. Valor negativo é penetração. Não se mediu deslizamento acumulado ou colisão entre todas as faces ao longo da volta.

Na janela de duas mãos com influência acima de 0,995 entre guarda e final do ataque, a distância máxima entre o ponto calculado da palma secundária e o alvo do cabo ficou abaixo de 0,01 mm. Esse teste mede o alinhamento dos pontos do rig. Não garante contato individual de cada dedo. A guarda e o corte foram examinados visualmente.

## Limites

Amostras mostraram melhora dos apoios, da ligação das mãos e da silhueta. Permanecem mechas rígidas, pequenos recortes de roupa, expressão simplificada e uma transição de golpe que precisa ser avaliada contra o adversário real. A iluminação muda durante a volta. A verificação cobre poses e trajetória roteirizada, sem duelo real ou medição contínua da fluidez percebida. O alvo é visual. Não substituir o Errante ou o troll com base somente neste resultado.

Percurso contínuo e rota de combate em duplicata. Ver Docs/TechnicalResearch/Experiments/Support.md e ComparativeResults/Support.csv. Pendente análise de juntas e pés no ar.

# Fila de pesquisa atual

1. Duelos completos concluídos. Replicar a proposta 16 em novos perfis e conferir o custo de latência. Ver ResearchProgress.md. A política é proposta. Não substituir a IA usada no jogo.
2. Testar controle livre com avaliação humana, câmera lenta e percurso irregular. Validar margens e aceleração em novas viradas. Consultar Experiments/Alternate.md.
3. Conferir parry com entradas físicas na comparação de tempo e testar esquiva após ataque forte nas duas condições de contato. Nos sete casos externos sem vínculo, buscar nova evidência sem assumir que animações compartilhadas sejam executadas na mesma variante.
4. Materiais e efeitos. Medir GPU em execução gráfica adequada e confirmar percepção de contraste na câmera de combate. Oclusão por área não estima compreensão humana.
5. Habilidades. Comparar custo com ECS real apenas em projeto isolado se houver justificativa de escala. Manter progressão inativa.
6. Mundo. Conferir o áudio no mixer real e testar transmissão de interiores. O trilho atual usa áudio de referência e não valida desempenho de streaming.
7. Narrativa. Manter o contrato de memória como proposta. Escrita de história, personagens e integração com o save aguardam decisão.

[Fila histórica e hipóteses anteriores](ResearchBacklogHistory.md)
Prioridade atual em ResearchProgress.md. Validar aproximação com direção variável e Reserve em terreno novo.

- [Frenagem e prazo do parry](Experiments/Variable.md) — 13.056 simulações. Falta validar repetição e consumo.

- [Corrida e meia-volta](Experiments/Switchback.md) — 48 percursos. [Repetição](Experiments/Variable.md) — 3.960 sequências adicionais.

- [Defesa em sequência](Experiments/Variable.md) e [recuo parcial](Experiments/Encounters.md) — 30.816 sequências e 3.072 duelos. Sem integração.

- [Geometria das botas](Experiments/Switchback.md) e [política 17](Experiments/Encounters.md). MeshCheckAudit avalia triângulos próprios. EdgeOnly compara 4.608 duelos.

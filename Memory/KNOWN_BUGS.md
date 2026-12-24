# Falhas conhecidas

Nenhum relato registrado. Inclua ambiente, passos, resultado esperado e observado, frequência e estado da correção.
2026-12-24 — Corrigidos giro instantâneo ao rolar para trás e perda do comando de próximo leve no contato. Regressões cobertas por MeasureFeel e FrameCheck em Assets/DuelChecks.cs.
2026-12-24 — A rolada perdia deslocamento aos 0,36 s e travava até 0,49 s. Corrigida a curva em Duel.cs e retomada de caminhada verificada por ControlCheck.
2026-12-24 — Corrigida divisão inteira de HP nas barras do chefe e do soldado. Qualquer dano esvaziava a barra visual. EnemyHealthRatio usa divisão fracionária. Não foi reproduzida sobrevivência com HP real igual a zero. HealthCheck cobre espada, gelo, raio e barra parcial.
Resolvido na trilha — resíduo de tempo zerava a velocidade ao fim do quadro a 30 Hz. Subpassos insignificantes descartados e verificação de imobilidade proporcional ao tempo.
Corrigida elevação no meio do rolamento. O apoio foi desenvolvido para piso plano. Terreno inclinado ainda exige adaptação.
Corrigida separação da cabeça na esquiva. Removida a translação independente do crânio e reduzida a abertura lateral dos cotovelos na corrida.
Corrigidas as normais invertidas das mangas e antebraços. A ordem dos triângulos agora considera o sentido de construção do membro.

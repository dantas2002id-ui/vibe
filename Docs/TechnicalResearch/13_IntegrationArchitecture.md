# Integração candidata | fase 5
P · Manter Sanctuary como coordenador e adaptar uma fronteira por vez. Nomes abaixo são responsabilidades propostas.
1. Entrada carimbada e câmera fornecem intenção em mundo. A câmera segue a pose resolvida, sem realimentar a direção já comprometida.
2. Ação aceita reserva custo e fixa perfil temporal. Motor limita deslocamento contra o chão e obstáculos. Pose amostra o mesmo relógio e fornece pontos de contato. Física visual secundária não escreve na raiz.
3. Contato identifica ação, pulso e alvo. Resolver imunidade, defesa, dano, interrupção, quebra e morte em ordem explícita. Conservar a prioridade atual do Tick do herói sobre o do inimigo até medir empates. Publicar resultado uma vez para HUD, som e VFX.
4. IA observa mundo, memória e eventos públicos. Fase restringe opções. Habilidades usam o mesmo resolvedor, com efeitos compostos. Progressão libera fichas e narrativa futura consome somente eventos confirmados.
5. Ambiente e materiais URP têm orçamento de contraste compartilhado com VFX. Ajustar câmera antes de calibrar densidade e detalhe.

Separar dados imutáveis de estado por combatente. Inicialmente funções pequenas e registros no protótipo, sem serviços globais novos. Extrair módulos testáveis quando houver consumidores independentes. Reavaliar ECS só com medição de muitas entidades. Peso vem do preparo, transferência e recuperação. Manter precisão defensiva na resolução do contato.

[Índice](00_ResearchIndex.md) · [Fontes](16_ResearchSources.md)

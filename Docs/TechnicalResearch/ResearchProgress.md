# Cinza — retomada da investigação

## Próximo ensaio

Retomar por [joelho e fase de passada](Experiments/KneeReview.md). BootReview.zip verificado. Este complemento local é posterior ao pacote.

Começar por [relógio e contato](Experiments/Cadence.md) e [viradas e descida](Experiments/TurnStudy.md). O menu Cinza → Comparar movimento oferece A, B, C na rota anterior, D na rota nova, E/F no zigue-zague e exploração livre com correção dos pés. Não foi feita migração ao jogo principal.

1. [Sequência com pausas](Experiments/Variable.md) validada em alvo parado. Testar entrada tardia no alcance, esquiva e janela durante pausa. Preservar FieldTiming.log.
2. [Geometria das botas](Experiments/Switchback.md) em duas rotas. Ver ComparativeResults/MeshCheck/BootReport.csv para pose, trajetória interpolada, alcance e aceleração. Budget passou nas duas rotas. Priorizar joelho e aceleração na inversão. Repetir em percurso novo, trocando a ordem dos pés. Ainda falta avaliação humana.
3. [Recuo parcial](Experiments/Encounters.md) e ajuste restrito à borda concluídos. Verificar a percepção de pressão antes de selecionar qualquer política.

## Reproduzir o que já funciona

- **Movimento**. Menu Cinza → Comparar movimento, selecionar Explorar a trilha e clicar em Game. WASD, Shift esquerdo para correr, Espaço mantém orientação. A janela permite câmera lenta e foco nos pés. [Quadril](Experiments/Lateral.md) e [terreno](Experiments/FieldFree.md). Investigar deslizamento acumulado de 30 Hz e flexão na descida rápida.
- **Combate**. Assets/Scenes/ResearchArena.unity no editor. Teclas 1 e 2 comparam a ordem do botão direito em relação ao impacto. 3 reproduz a última tentativa com a outra regra. 4 a 6 com Espaço comparam esquiva. Usar Shift esquerdo para forte, Ctrl esquerdo para leve com forte na fila e M para errar. 0 sai. [Defesa](Experiments/Protection.md). Verificação lógica concluída. Inspeção humana pendente.
- **Referências**. [Máscaras e variantes de Sekiro](Experiments/GuardVariants.md). Sete animações permanecem sem vínculo direto completo. Não atribuir julgamentos de outra variante. O aumento aritmético de recuo em 733 é condicionado ao tipo de guarda.
- **Histórico**. [Retomada anterior](ResearchProgressField.md), [índice](ResearchIndex.md), [tarefas futuras](ResearchBacklog.md).

## Evidência

Rodar pwsh -NoProfile -File Docs/TechnicalResearch/VerifyCurrent.ps1 na raiz do Cinza com Node e PowerShell 7. Recalcula análises a partir dos registros, sem abrir o Unity ou ler a Steam. Arquivo local Checkpoints/BootReview.zip e soma SHA256. Extrair em pasta nova se os logs temporários tiverem sido limpos. O pacote contém dados e fontes selecionadas, não uma cópia jogável. Para recriar simulações executar os métodos de editor indicados nos relatórios, em processos separados, usando Unity 6000.7.1f1 no modo batch sem -quit.

Manter o jogo principal sem integração prematura. Nenhuma publicação solicitada nesta retomada. Steam exclusivamente para leitura sem iniciar jogos. Preservar dados e scripts dentro do projeto. Conferir o saldo de cinco horas antes de continuar, com a reserva de 5% pedida pelo usuário.

Retomada mais recente em [Relatório de fase](../Relatorio-Retomada.md). Próximo teste com passo acumulado e ordem dos pés.

# Cinza — ponto de retomada

## Ponto atual antes da investigação de chefes

O estudo lateral anterior foi concluído nos seis percursos. Ver [quadril](Experiments/Lateral.md), [controle livre](Experiments/FieldFree.md) e [esquiva e parry](Experiments/Protection.md). Os controles continuam restritos a laboratórios do editor. O novo recorte de auditoria é Checkpoints/TrailDefense.zip. Próxima etapa é reavaliar os sete vínculos de animação em aberto na pesquisa de chefes e isolar a resposta defensiva. As prioridades abaixo são históricas.

## Histórico da etapa anterior

No projeto Unity 6000.7.1f1, usar **Cinza → Comparar movimento** fora do Play. O menu abre a cena Field. Comparar o controle sem correção, o apoio ajustado e o lado oposto. Observar o cruzamento de 5,7 a 6,3 s com foco nos pés e a 25%. Pausar no retorno e avançar quadro a quadro. O relatório [Flexão, apoio e mão livre](Experiments/Flex.md) contém as tentativas, a tabela final, imagens e comandos.

Após o pacote, [decomposição lateral](ComparativeResults/LoadBreakdown.csv) identificou soma de +2,243 e +1,083 m/s em X no sentido espelhado. Ver a última seção de [Flexão](Experiments/Flex.md). O próximo passo é instrumentar a parcela lateral da pose antes da transferência de peso.

**Próxima investigação** é a aceleração do centro dos quadris durante a saída lateral, especialmente no sentido espelhado. Abrir [Hip.csv](ComparativeResults/Hip.csv), [Reach.csv](ComparativeResults/Reach.csv) e [Mirror.csv](ComparativeResults/Mirror.csv). Não repetir a extração de arquivos de jogos. Separar contribuição da animação base, da correção de altura e de LoadShift. Medir o pico por fase, a variação entre quadros e a curvatura com o mesmo relógio. A raiz e os alvos dos pés têm que continuar alinhados. Ver [fila priorizada](ResearchBacklog.md).

## O que ficou validado

- [Movimento](Experiments/Flex.md). Rota de controlador em dois sentidos a 30, 60 e 120 Hz. Sem alvos acima do alcance nos dados úteis. Verificação de separação geométrica das botas entre poses por interpolação linear. Os picos de flexão e velocidade relativa da mão caíram nas três frequências. A prévia visual foi iniciada em três variantes por linha de comando. Sensação de controle e naturalidade ainda requerem avaliação humana.
- [Combate e defesa](ComparativeResults/Contact.md) e [arena](Experiments/Arena.md). Usar 4, 5, 6, Espaço e 0. A proposta de fila para a passagem de forte a esquiva continua experimental.
- [Materiais](Experiments/Surface.md) e [efeitos](Experiments/Effects.md). Estudo de contraste e oclusão com câmera nos dois sentidos. GPU ainda sem medição confiável.
- [Habilidades](Experiments/Abilities.md). Configuração de dados e testes em C# no editor. O ensaio de componentes não equivale a medir Unity Entities.
- [Mundo](Experiments/World.md). Leitura agregada de relações espaciais e cena CrossingLab com transição de luz e som. [Diálogo](Experiments/Dialogue.md). Testes de seleção e retomada em memória.

## Reproduzir

Na raiz do projeto, executar pwsh -NoProfile -File Docs/TechnicalResearch/VerifyCurrent.ps1. Requer Node e PowerShell 7. Recalcula relatórios e confere evidências de execuções anteriores. Não executa o Unity nem consulta a Steam. Para rodar as cenas novamente, usar os métodos de editor de cada relatório. O [pacote local](Checkpoints/FieldReview.zip) preserva evidências e fontes selecionadas para auditoria separada. Não é um projeto Unity completo. Ver [instruções](Checkpoints/README.md).

## Escopo preservado

Sem promoção ao duelo, à progressão ou ao save. Não publicar. Manter Steam e jogos fechados e arquivos da Steam exclusivamente como fontes de leitura. Não transferir recursos dos jogos. Preservar edições locais e contexto de outros projetos. Manter a pesquisa, ferramentas auxiliares e resultados dentro do Cinza. Consultar saldo da janela de cinco horas ao retomar se o usuário mantiver o limite de 5% de reserva.

[Histórico de retomadas](ResearchProgressHistory.md) · [índice](ResearchIndex.md) · [evidências](EvidenceRegistry.md)

# Retomada após estudo narrativo
[Diálogo](Experiments/Dialogue.md). Próxima prioridade é o pico de joelho na inversão em FieldLab. Histórico abaixo.

# Retomada após a capela
[Mundo](Experiments/World.md). Continuar Hades II. Histórico abaixo.

# Retomada após habilidades
[Comparação](Experiments/Abilities.md). Continuar Skyrim pelas células. Histórico abaixo.

# Retomada após VFX
[Resultados](Experiments/Effects.md). Estudo de oclusão executado. Continuar V Rising pela separação entre cliente, v3 e servidor. Histórico abaixo.

# Retomada atual do Cinza

## Onde continuar

Abrir [superfícies](Experiments/Surface.md) e [plano de efeitos](09_NoRestForTheWicked_VFX.md). O próximo ensaio é a oclusão da próxima ação durante os efeitos de impacto em uma duplicata da arena. Manter câmera, trajetória, exposição e distribuição de comandos fixas. Usar pares com e sem rastro, faísca e bruma. Registrar tempo para recuperar contraste de mão e arma, área de tela coberta e se instante de contato, HP e postura coincidem. Separar GPU de CPU. Não houve medição válida de GPU ainda. Não iniciar comparações de ECS antes de terminar o experimento visual ou registrar o impedimento.

## Evidência disponível

- [Contato e defesa](ComparativeResults/Contact.md) contém cautela, Isshin, 291 registros de equipamento, varredura de lâmina, pausa, fila e repetição de comandos. [Cena jogável de recuperação](Experiments/Arena.md) usa 4, 5, 6, Espaço e 0.
- [FieldLab](Experiments/Support.md) contém medição contínua em terreno e rota gerada por Turn, Walk e React. Revisar flexão de joelho na inversão a 120 Hz, largura negativa em giro, distância das superfícies e velocidade das mãos. A leitura de DD2 permanece limitada. Nenhuma atribuição da biomecânica do protótipo a esse jogo.
- [Materiais](Experiments/Surface.md) contém leitura de metadados do Wicked, URP, dados de duas ordens de captura e imagens. Teclas 0 a 5 e L na cena Surface. Nenhum shader migrado.
- Verificar locais com pwsh -NoProfile -File Docs/TechnicalResearch/VerifySession.ps1 na raiz do Cinza. Último resultado SESSION PASS. O script reprocessa CSV existentes e espera os logs locais e imagens de Logs. As imagens selecionadas estão em ComparativeResults/Frames. As instruções para gerar dados novamente estão nos relatórios. Não repetir a pesquisa de parâmetros sem necessidade.

## Limites e continuidade

Pesquisa isolada de editor, sem mudança de regras do jogo. Assets/Duel.cs ganhou apenas a exceção do laboratório Surface no editor nesta etapa. FieldMotion só ativa as variantes quando solicitadas. Preservar as outras edições locais preexistentes. Não publicar. Bibliotecas Steam exclusivamente para leitura, sem abrir jogos, sem copiar recursos ou modificar arquivos. Manter documentação no projeto. Verificar o saldo de cinco horas antes de prosseguir conforme solicitado pelo usuário. O saldo é dinâmico.

Esta seção substitui os próximos passos históricos abaixo. A fila posterior inclui V Rising, Skyrim e Hades II. Revisitar comportamento de chefes com dados de oportunidades independentes, sem transformar parâmetros estáticos em certezas de IA.

---

# Ponto de retomada

Última execução bem-sucedida em Play Mode. Ver [resultados](ComparativeResults/Readout.md) e [fila](ResearchBacklog.md). Foram completados o inventário inicial, leitura adicional de 24 raízes e 104 sequências, ensaio controlado e comparação de frenagem. Sem migração para produção.

Retomar na fronteira de cautela do chefe em Assets/BossTactics.cs. No método MeasureDuel de Assets/ResearchArena.cs registrar a representação binária de Limit(guard)*.72f e da postura em torno de 72. Comparar uma variante isolada sem trocar a condição real. Depois executar a matriz de defesa lateral e a sequência de Isshin. Usar [arena](Experiments/Arena.md). Resultados locais não publicados. Não repetir os dumps nem substituir os capítulos 29 a 36.

ATUALIZAÇÃO FINAL substitui a próxima ação acima. Boundary.csv e SecondContact.csv já executados, RESEARCH PASS. Bits armazenados iguais em 72, mas as duas expressões retornaram falso. Próximo passo: comparar expressão intermediária com arredondamento explícito em float no Mono, depois investigar a cadeia de Isshin 100003040.

[Contato e decisão](ComparativeResults/Contact.md) substitui a pendência de 72% e Isshin. Próximo ensaio com alvo móvel e varredura entre poses.

Alvos móveis concluídos. RESEARCH PASS e CONTACT PASS. A direção esférica preservou 175/175 contatos móveis por frequência, com uma antecipação de 4,16 ms. Próximo teste usa integração independente e giro. Ver Docs/TechnicalResearch/ComparativeResults/Contact.md.

Pausa e defesa testadas em 288 pares de ataque e 576 sequências de troll. RESEARCH PASS. Próximo controle usa relógio externo para os mesmos comandos de guarda durante pausa. Detalhes em Docs/TechnicalResearch/ComparativeResults/Contact.md.

Relógio externo verificado em 2040 execuções. Controles preservaram o quadro de impacto em 408/408 pares. Scripts e limites em Docs/TechnicalResearch/ComparativeResults/Contact.md. Continuar com cadência irregular e fila.

Fila e cancelamento concluídos em 10080 e 2592 ensaios. Proposta de comparar 210 ms ao sair de ataque leve. Ver Docs/TechnicalResearch/ComparativeResults/Contact.md. Sem produção.

Ensaio jogável de recuperação na ResearchArena, teclas 4/5/6, Espaço e 0. 1098 ensaios, RESEARCH PASS, CONTACT PASS e ARENA PASS. Instruções em Docs/TechnicalResearch/Experiments/Arena.md. Pendente julgamento humano. Próximo passo técnico é quantificar apoio e deslize do FieldLab.

Percurso contínuo e rota de combate em duplicata. Ver Docs/TechnicalResearch/Experiments/Support.md e ComparativeResults/Support.csv. Pendente análise de juntas e pés no ar.

FieldLab em duplicata com rota real e balanço. Resultados em Docs/TechnicalResearch/Experiments/Support.md. Pouso melhorou. Pico de joelho a 120 Hz e distância entre superfícies continuam pendentes. Sem migração. Segue estudo de material.

Cena Surface isolada e aprovada, 288 amostras e 12 capturas. Resultados em Docs/TechnicalResearch/Experiments/Surface.md. GPU não medida. Próxima tarefa é inverter a ordem das capturas e testar VFX em movimento.






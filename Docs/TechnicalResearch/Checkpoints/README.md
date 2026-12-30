# Pacote de auditoria do movimento

FieldReview.zip é um recorte local para reproduzir as verificações com Node e PowerShell 7. Contém medições, capturas, relatórios, fontes selecionadas do laboratório, scripts e apenas as linhas de aprovação necessárias dos logs. Não contém o Unity, a biblioteca de jogos, credenciais ou um clone completo do projeto. O material de pesquisa anterior e as demais cenas ficam no projeto.

Extrair em uma pasta nova dentro do projeto e, na raiz extraída, executar pwsh -NoProfile -File Docs/TechnicalResearch/VerifyCurrent.ps1. O comando recalcula os relatórios do pacote e verifica os registros históricos. Para rodar novamente o Unity usar a raiz original do Cinza. Não extrair sobre o projeto ativo.

Para gerar outro pacote, usar pwsh -NoProfile -File Docs/TechnicalResearch/Checkpoint.ps1 -Name OutroNome. O script valida primeiro, recusa nomes existentes e gera a soma SHA256 ao lado do arquivo.
TrailDefense.zip inclui o laboratório em terreno irregular e os testes de proteção, além das medições anteriores. Executar VerifyCurrent.ps1 na raiz extraída conforme as instruções acima.
A versão TrailDefense inclui os ensaios de piso e combate. PursuitReview acrescenta os cruzamentos numéricos offline de guarda, oito regras de perseguição e validação pareada. Não é preciso ler a Steam para reproduzir VerifyCurrent.

BootReview.zip inclui Budget, as prévias E/F, defesa em sequência e a regra 17. Ver Experiments/Switchback.md, Experiments/Variable.md e Experiments/Encounters.md. Use VerifyCurrent.ps1 no diretório extraído.

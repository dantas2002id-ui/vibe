# Retomada após BootReview

O pacote Checkpoints/BootReview.zip foi extraído, teve a soma SHA256 conferida e retornou CURRENT PASS em VerifyCurrent.ps1. Contém os dados brutos desta análise. O complemento KneeReview.cjs e seu resultado foram produzidos depois do fechamento do ZIP. Rodar node Docs/TechnicalResearch/KneeReview.cjs a partir do projeto.

## Joelho direito em Zigzag invertido

O campo knee mede o ângulo entre o segmento quadril–joelho e o segmento joelho–tornozelo. A extensão reta equivale a zero. Não mede a orientação lateral. Amostra mais próxima de 7,82 s.

|Hz|E · Reserve|F · Budget|Pico local E / F em graus por segundo|
|---|---:|---:|---:|
|30|69,61°|74,49°|1.582 / 1.599|
|60|102,67°|98,78°|1.663 / 1.469|
|120|49,72°|56,78°|1.949 / 1.623|

Pico local entre 7,7 e 8,1 s. Mesma marca temporal não garante mesma fase de passada. Conferir a ordem da troca de apoio e o instante real em que a animação inicia. Registrar posição tridimensional de cada joelho, eixo do quadril e direção da bota. Alinhar os dados por início e fim do apoio antes de atribuir as diferenças à cinemática inversa. Comparar a atualização por tempo acumulado com o passo atual, preservando todos os registros existentes.

No editor, abrir Cinza → Comparar movimento, inverter esquerda e direita, selecionar a pausa em 7,82 s e comparar E e F. Inspecionar também 3,06 s sem o foco nos pés para evitar oclusão. F é experimental. Sem integração, envio ou acesso à Steam nesta retomada.

Reprodução conferida na cópia extraída de BootReview. O CSV gerado pelo script complementar teve SHA256 idêntico ao original.

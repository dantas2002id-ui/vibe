# Animação

Quatro ciclos originais no FBX a 30 fps. Idle 0–60, Walk 61–93, Run 94–114, Turn 115–168. O último combina giro do tronco com alcance da mão. Cada estado dura três segundos na demonstração com transição de 180 ms. Movimento no lugar, sem deslocamento de gameplay. Avatar humanoide, Animator Controller e IK Pass. LabMotion usa raycast sob os pés e alvo Grip target durante Turn. Câmera orbital. Testar separadamente inclinações, desníveis, velocidade real e arma.

Para retarget de material autorizado, importar um FBX separado, criar Avatar Humanoid conforme a hierarquia de origem, validar mapeamento e T pose e aplicar o clipe a uma cópia do controlador. Copiar Avatar apenas com hierarquia idêntica. Conferir root motion e contatos. Nenhum download do Mixamo ou aceite de conta. O nome do rig MPFB indica convenção de ossos. Sprint, esquiva e golpes não integram os quatro clipes experimentais.

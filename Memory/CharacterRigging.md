# Esqueleto e ligação ao Unity

Tools/CharacterLab/Field.py parte do rig mixamo_unity do MPFB, não de animações comerciais. Ajusta o repouso em T antes de animar. Pelve, cadeia de coluna, pescoço, cabeça, clavículas, mãos, dedos, coxas, pernas e pés são dirigidos pelo Avatar Humanoid. O importador em Assets/Editor/FieldSetup.cs exige Avatar válido. Comparar as referências dos ossos, não a contagem de bones de um único renderer de roupa.

A orientação das mãos é determinada pelo vetor pulso–nós e pelo eixo entre indicador e mínimo. FieldMotion calcula os dois alvos no mesmo referencial da espada. Após o IK, corrige a base da palma e flexiona as falanges. O segundo ponto fica 11,4 cm abaixo do primeiro. O valor é do estudo. Não há torção distribuída por ossos auxiliares, rig facial completo ou colisão dedo a dedo. Reavaliar auxiliares sob pronação máxima. O componente usa Animator IK nativo com IK Pass. Animation Rigging continua disponível para constraints adicionais.

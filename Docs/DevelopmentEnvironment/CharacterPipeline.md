# Humanoide experimental

Abrir Assets/CharacterLab/Lab.unity e pressionar Play. Somente essa cena no editor pula a inicialização de Sanctuary. A cena de distribuição continua SampleScene.

Tools/CharacterLab/Build.py gera adulto MPFB, ajusta proporções, aplica máscaras e formas, usa a malha base com UV e pesos do rig mixamo_unity. Normaliza braços e pernas em T e aplica a pose de repouso preservando a deformação. Mantém uma malha com 13.380 vértices antes da divisão por UV e materiais do FBX. Sem retopologia manual. Exporta somente esqueleto e malha selecionados, sem ossos terminais extras. LabSetup.Build importa como Humanoid e cria uma cena de inspeção. O teste usa pesos do MPFB, sem gerar um control rig Rigify.

Para outro NPC, duplicar destinos de FBX, controlador e cena antes de variar parâmetros. Manter o contrato de nomes ou adaptar o mapeamento. Revisar rotações, dedos, joelho e ombro sob carga, interseções, escala e ordem dos materiais. Não substituir o Errante sem comparação de qualidade.

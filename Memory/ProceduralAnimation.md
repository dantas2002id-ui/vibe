# Ajustes de pose

Update calcula posição do ensaio, giro, velocidade filtrada, distribuição de equipamento, inclinação e amortecimento. OnAnimatorIK posiciona a raiz corporal, pés, mãos e olhar. LateUpdate corrige a empunhadura a partir dos nós da mão, ativa corretivos de dobra e acompanha o corpo com a câmera.

Cada pé consulta a superfície abaixo do tornozelo, da ponta e do calcanhar. Ao detectar um degrau de 6,5 a 19 cm, o pé em apoio busca o limite do espelho e o pé em trânsito ganha altura. A projeção da frente na normal orienta o pé. Uma âncora de apoio é liberada na elevação ou ao exceder 23,5 cm de deslocamento. A pelve acompanha a correção mais baixa com suavização. A orientação usa a normal sob o tornozelo. As sondas longitudinais não modelam a flexibilidade da sola. Medir deriva na fase de apoio completa e testar desníveis acima de 12 cm ainda é necessário.

O ensaio soma respiração, redistribuição de peso, inclinação por aceleração e giro do peito. Os canais Flex nos olhos aproximam uma piscada. Cabelo e faixa recebem atraso filtrado proporcional à velocidade e à inclinação. Sem simulação de pano e sem colisão fio a fio. A mira do ensaio aponta à frente com pequenos desvios. O lock-on real do combate permanece no controlador original.


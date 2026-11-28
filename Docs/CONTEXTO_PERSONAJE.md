# CONTEXTO_PERSONAJE

> Documento de referencia del protagonista. Las decisiones escritas aquí son las que definen el diseño.
> Última actualización: 2026-11-27

## 1. Resumen

Protagonista de **Marz.IA**. Trabaja para su IA central, la **Central Lógica Artificial (CLA)**. Es un **robot** que se llama **Marz**; de cariño, **Marcy**. Es un **robot detective** que caza criminales de la ley universal, el mejor en su trabajo. Su algoritmo siempre hace lo mismo, aunque el criminal parezca arrepentido. Corre sin parar durante todo el juego.

## 2. Diseño visual

- **Estilo y tamaño:** no es pixel art (decidido por el usuario, 2026-11-27). **2D con dibujo cartoon** (contorno limpio, colores planos y sombreado suave; no 3D). Robot adorable: cabeza grande con cara-pantalla y ojos de luz, cuerpo y extremidades cortos, sin copiar a ningún personaje. Lo genera el usuario con ChatGPT o Gemini (`Arte/Marcy/prompt.md`). Debe leerse bien en una pantalla de móvil pequeña.
- **Aspecto inicial (decidido por el usuario, 2026-11-27):** robot sin ropa, **blanco** con **partes en azul de policía** y una **estrella de policía** en el pecho. No hace falta que vista de detective.
- **Trajes:** se le podrá vestir en el juego (por ejemplo, de detective). Cómo se consiguen y dónde se eligen: por decidir.
- **Versión elegida (2026-11-27):** la 2.ª de `Arte/Marcy/originales/propuestas_1.png`, con cambios: sin orejas de gato, ojos de luz blancos o azules, expresión más seria de agente detective y la estrella en el lado izquierdo del pecho (el del corazón). Rehecha: **`Arte/Marcy/originales/marcy_v3.png`** es la base del diseño de Marcy ; la **v4** (`marcy_v4.png`) le añade gris en las articulaciones y piezas de armadura. Se le añade un cañón en el antebrazo derecho (de ahí sale el disparo) y una mochila de propulsión con luz en la espalda (prompt 1d). Sin luz de sirena en el casco (descartada por el usuario). **v5** con cañón y mochila: `marcy_v5_frente_espalda.png`. Hoja de personaje final: **`Arte/Marcy/originales/hoja_personaje_final.png`** (frente, espalda, perfil, tres cuartos y las tres formas del cañón). **El cañón se transforma** (decidido por el usuario, 2026-11-27): cada antebrazo puede pasar de mano a cañón y al revés; en el futuro podrá disparar con las dos manos (blanco y azul, cabeza redonda con cara-pantalla negra, ojos de luz blancos, cejas y boca rectas, auriculares azules con luz amarilla, cuerpo negro en la cintura, estrella dorada pequeña en el lado del corazón). Hoja de personaje (frente, espalda, perfil y tres cuartos): `Arte/Marcy/originales/hoja_personaje_1.png`.

## 3. Animaciones

| Animación | Fotogramas | Duración |
|---|---|---|
| Correr de espaldas (la principal, en bucle) | 6 fotogramas (`Arte/Marcy/carrera_espalda_3/`, de `originales/carrera_espalda_3.png`, la tira corregida), con fundido de uno a otro en el último 40 % de cada fotograma (aprobado por el usuario, 2026-11-27). Animar por piezas se descartó | 12 fotogramas/s (vuelta de 0,5 s) |
| Saltar (de espaldas) | Salto C (elegido 2026-11-27): sube rápido (25 %), se queda arriba (30 %) y cae (45 %), hasta 0,9 veces su altura, con sombra en el suelo. 7 fotogramas sin fundido (`Arte/Marcy/salto_espalda_2/`, escala ×1,18; la tira ya trae parte de la subida y el juego pone el resto) | 0,8 s |
| Cambiar de carril | Sin dibujos nuevos: desplazamiento suave e inclinación de 10° hacia donde va, girando desde los pies (propuesta D, elegida 2026-11-27) | 0,12 s (inclinación 0,24 s) |
| Efectos | `Arte/Efectos/`: polvo al pisar (cada 0,25 s), impulso al despegar, nube al aterrizar, líneas de velocidad al cambiar de carril; sombra en el suelo siempre (aprobados 2026-11-27) | 0,22-0,35 s cada uno |
| Correr apuntando | 6 fotogramas (`Arte/Marcy/apuntar_der_3/`, cámara desde atrás y un poco desde arriba, brazo del cañón hacia arriba en la imagen), con fundido; escala 270/251. Apunta con el brazo del último deslizamiento (izquierda = dibujos volteados). Con un objeto en la mano usa la carrera normal (brazo bajado) | 12 fotogramas/s |
| Recibir daño, explotar | por definir | |

## 4. Pendiente

- Forma exacta del robot, a partir de las imágenes que genere el usuario. Enseñarlas en `Arte/Marcy/revision`.
- Trajes: cuáles, cómo se consiguen y dónde se eligen.

## 5. Decisiones cerradas (NO volver a preguntar)

- Es un robot detective.
- Nombre: Marz; apodo: Marcy.
- Se le nota el daño (chispas, humo, piezas sueltas) y explota con la vida a cero.
- No se agacha.
- Estilo: 2D con dibujo cartoon (ni pixel art ni 3D).
- Aspecto inicial: blanco con partes azules de policía y estrella de policía en el pecho; sin ropa. Los trajes son opcionales.

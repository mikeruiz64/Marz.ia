# DISEÑO

> Diseño esencial del juego (paso 2). Última actualización: 2026-11-27
> **Aprobado** = decidido por el usuario · **Propuesta** = falta que lo apruebe · **Pendiente** = sin decidir

## 1. Armas

**Aprobado:**
- Marcy dispara sola. El disparo se elige en la pantalla **Arsenal** del menú, no en la preparación.
- Cada disparo nuevo tiene **otra gracia** además de más daño (opción A), para que elegir tenga sentido.
- Daño base: disparo n = 2^(n-1) (1, 2, 4, 8…).
- Los objetos hacen **mucho más** que el disparo (propuesta aceptada: ×10 o ×20 del disparo; el número exacto se ajusta en el prototipo).
- **De dónde sale el disparo (2026-11-27):** de un cañón que se forma en el antebrazo de Marcy; cada brazo puede ser mano o cañón, y más adelante podrá disparar con los dos.
- **Brazo que apunta (decidido por el usuario, 2026-11-27):** el del último deslizamiento a izquierda o derecha (cuenta aunque Marcy ya esté en el borde). El objeto se lanza con esa mano y después sigue apuntando y disparando con ella.
- Objeto inicial: **mazo de policía**. Disparo inicial: uno solo, de velocidad y fuerza medias.
- En el nivel solo se ven **tantas casillas como objetos se equiparon** (1, 2 o 3). Una casilla vacía muestra **el mismo dibujo del objeto, sin color**.
- Se equipan hasta **3 objetos** (objeto 1, 2 y 3), **una unidad cada uno** hasta usarlo. El nivel **empieza con las casillas llenas**. Si una casilla está vacía y Marcy recoge ese objeto en el camino, **se vuelve a llenar** (nunca más de 1). Lo recogido no suma al inventario de armas.
- Se puede empezar un nivel **sin disparo** o **sin objetos**, pero **nunca sin las dos cosas**: al menos una.
- Arma trasera: se desbloquea tras el primer nivel de persecución.
- **Lanzar un objeto (corregido por el usuario, 2026-11-27):** tocar la casilla del objeto → Marcy **deja de disparar** y lo lleva en la mano → **tocar otra vez cualquier parte de la pantalla** para lanzarlo → vuelve a disparar. Mientras lo lleva puede seguir cambiando de carril y saltando.
- **En horizontal:** tocar la casilla → **deslizar hacia el enemigo** para lanzarlo (tocar la pantalla sigue siendo saltar).
- **No se puede guardar** un objeto ya tocado: una vez en la mano hay que lanzarlo (o se pierde en un charco). **Sí se puede cambiar** por otro: tocar otra casilla llena cambia el de la mano y el anterior vuelve a su casilla (decidido por el usuario, 2026-11-27).
- Con el objeto en la mano su casilla dice **"¡Lanzar!"** y tocarla también lo lanza (además de tocar cualquier otro sitio).
- **Recoger objetos (2026-11-27):** los del suelo no se cogen saltando; algunos salen **en el aire** y solo se cogen saltando (pasar por debajo no los coge).
- **Bajar rápido:** en el aire, deslizar hacia abajo hace caer enseguida al suelo.


## 2. Pantallas

1. **Menú principal:** Jugar, Tutoriales, Arsenal, Libro, Expedientes, Ajustes.
2. **Arsenal:** elegir el disparo y los 3 objetos.
3. **Selección de niveles:** con el aviso de historia actualizada.
4. **Preparación** (aprobada): el enemigo del nivel con un botón a su expediente, el disparo y los objetos que lleva (**solo se ven**: para cambiarlos hay que volver al Arsenal) y el botón para empezar. Botón: **"¡Atrápalo!"**.
5. **Juego:** vidas de Marcy como **iconos de Marcy** (no barra), barra de vida del enemigo **con porcentaje** que cambia de color (verde > 60 %, amarillo > 30 %, rojo), casillas con el **icono del objeto en color** cuando lo tienen y **"¡Lanzar!"** cuando está en la mano (cambiado por el usuario, 2026-11-27), casillas de objetos, advertencias de peligro, **tiempo** y pausa. Referencia de interfaz del usuario: inspirarse *un poco* en Bendy in Nightmare Run (sin copiarlo).
6. **Pausa:** Continuar, Reiniciar, Menú.
7. **Victoria:** la derrota del enemigo (siempre igual), el tiempo y el **récord**, y lo desbloqueado. Los avisos **"Nuevo expediente"** e **"Historia actualizada"** no salen aquí: aparecen como **notificación al volver al menú**.
8. **Derrota:** Marcy explota; Reintentar o Menú.
9. **Libro:** la historia.
10. **Expedientes:** una **carpeta de detective**. Por cada enemigo vencido: foto, armas usadas, tiempo récord, arrestado o eliminado, causa, nivel de peligro con letras. Muestra también el **caso actual** (el enemigo por atrapar). Las hojas siguientes se ven **bloqueadas con un candado gris**, no en blanco.

## 2a. Tutorial (decidido por el usuario, 2026-11-27)

- Las instrucciones (cómo moverse, saltar, lanzar…) **solo se explican en un tutorial**, que **no es el nivel 1**. Durante los niveles no aparecen textos de ayuda.
- Los tutoriales son **niveles cortos, opcionales y fuera del canon** (no cuentan en la historia), con **su propia sección en el menú**.
- Habrá **varios tutoriales**, uno por tipo de ataque. **Por ahora solo uno, basado en Canchino**: se hará cuando estén definidos sus ataques.

## 2b. Enemigos: ataques a futuro (decidido por el usuario, 2026-11-27)

- Ataques al estilo de los jefes de **Cuphead** (como referencia de mecánica, sin copiarlo): **3 fases** distintas por enemigo.
- Un ataque puede cubrir **varios carriles, incluso los 3**, pero siempre con **al menos un carril con un ataque diferente que se pueda esquivar** (por ejemplo, uno que se salta).
- **El nivel 1 sigue con un solo carril por ataque**, como está.
- **Las fases empiezan ya con Canchino** (decidido por el usuario). Cambian con su vida: fase 2 por debajo del 60 %, fase 3 por debajo del 30 % (los mismos cortes que el color de la barra). **No se avisa** de la fase en la que se está (ni en pantalla ni en el nombre), y el aviso de peligro **no dice** si el ataque se salta o no (decidido por el usuario).

**Los ataques de Canchino se diseñan después de su diseño exacto** (dependen de lo que pueda hacer físicamente). Los de la tabla son **provisionales** para el prototipo.

| Fase de Canchino (provisional) | Ataque por un carril |
|---|---|
| 1 | un proyectil; aviso 1,5 s; se esquiva cambiando de carril o saltando |
| 2 | ráfaga de 2 proyectiles seguidos; aviso 1,1 s; más rápidos |
| 3 | proyectil **alto que no se salta**: hay que cambiar de carril; aviso 0,9 s; ataques más seguidos |

## 3. Nivel 1: Canchino

**Aprobado:**
- **Solo vertical**, corriendo hacia arriba con Canchino delante. Sin duración mínima ni máxima; se cuenta el **tiempo** y se guarda el **récord** (para el expediente).
- **Escenario: un callejón** con sus obstáculos típicos.
- **Canchino:** perro de **raza china** (que se note que es de China, sin caricatura de rasgos). Criminal de bajo nivel, **robo de banco**. **Ocupa siempre los 3 carriles** (corregido por el usuario): no cambia de carril y cualquier disparo le da salvo que lo pare un escudo.
- **Ataque:** lanza proyectiles hacia atrás por un carril; antes aparece en ese carril una **advertencia de peligro que parpadea cada vez más rápido**. La advertencia sale **en la fila de Marcy** (debajo de ella) y el ataque va **normalmente a su carril** (decidido por el usuario, 2026-11-27).
- **Barra de vida** de Canchino arriba de la pantalla; solo con el disparo tardaría unos 90 s.
- **Marcy:** 3 vidas, cada golpe quita una. **Vida extra** que aparece en algún sitio al que hay que ir y desaparece a los pocos segundos (4,5 s; antes 3).

**Aprobado:** obstáculos del callejón (sección 4).

**Pendiente:** la raza de Canchino (se decide con el arte, en el paso 4). La vida extra en horizontal.

## 4. Obstáculos del callejón

**Aprobado (2026-11-27):** algunos obstáculos hacen de **escudo para el enemigo** (paran los disparos) y Marcy puede **romperlos con sus disparos**, unos más fácilmente que otros. De más fácil a más difícil: cajas → bolsas → rejillas; los contenedores no se rompen.

| Obstáculo | Cómo se esquiva | ¿Escudo? ¿Se rompe? |
|---|---|---|
| Cajas apiladas | cambiar de carril o saltar | escudo; se rompen fácil y abren el carril |
| Bolsas de basura | saltar o cambiar de carril | escudo; algo más duras que las cajas; rotas, abren el carril |
| Contenedor de basura | cambiar de carril; **no se salta** | escudo; **no se rompe** |
| Rejilla (es la valla de obra) | pasar por el carril libre | deja pasar los disparos **según el grosor de la bala** (el disparo inicial **pasa**, decidido por el usuario el 2026-11-27); se rompe, pero es más dura que las bolsas: casi obliga a esquivarla |
| Charco de aceite o agua | cambiar de carril antes o saltarlo | no afecta a los disparos. Si Marcy lo pisa, resbala (un momento sin poder cambiar de carril) y, si lleva un objeto en la mano, **se le cae**: se pierde y la casilla queda vacía |

**Confirmado por el usuario:**
- El objeto lanzado sale **recto por el carril de Marcy**, sin apuntar al centro del enemigo: nunca falla (decidido por el usuario, 2026-11-27).
- Los objetos lanzados **no** chocan con los escudos (siempre aciertan) y **no** rompen obstáculos: eso solo lo hacen los disparos.
- Lo que aguanta cada obstáculo se ajusta en el prototipo.

**Reglas para colocar obstáculos (del usuario):**
- **No llenar el nivel** de obstáculos hasta hacerlo absurdamente difícil.
- Dejar siempre **espacio de sobra para reaccionar** a cualquier caso.
- Propuesta para cumplirlo: nunca bloquear los 3 carriles sin una salida, separar los obstáculos lo bastante para tener al menos ~1 s de reacción y no hacer coincidir un ataque de Canchino con un obstáculo en el único carril libre.

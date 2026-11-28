# CONTEXTO

> Última actualización: 2026-11-28

> **PRÓXIMA SESIÓN: empezar directamente por la prueba 3D / 2.5D ([Docs/PRUEBA_3D.md](Docs/PRUEBA_3D.md)).** El usuario quiere niveles verticales en 3D (como Bendy in Nightmare Run) y horizontales en 2.5D (como Super Mario Run). Hasta que la prueba lo confirme, el proyecto sigue siendo 2D.

**Repositorio:** https://github.com/mikeruiz64/Marz.ia

## Objetivo

Videojuego **2D** (en revisión: posible paso a 3D en vertical y 2.5D en horizontal, ver [Docs/PRUEBA_3D.md](Docs/PRUEBA_3D.md)) en **Unity 6**, **solo para móviles** y **en vertical**. Se llama **Marz.IA** (decidido por el usuario el 2026-11-27; antes "Marzia.la" y "Marzia.IA"). La carpeta se llama `Marz.IA` (antes `Marzia.la`, renombrada el 2026-11-27).

**Género:** juego de correr sin parar (*auto-runner* / *endless runner*). El protagonista corre solo. Unas zonas son de plataformas de perfil (como *Mario Run*) y otras de carriles con deslizamientos del dedo (como *Subway Surfers*). Usa **las 4 direcciones**: según el tramo, el camino va hacia arriba, abajo, izquierda o derecha de la pantalla, pero sin llegar a ser un laberinto. **Estilo:** **no** pixel art (descartado por el usuario el 2026-11-27); **2D con dibujo cartoon** (no 3D, decidido por el usuario el 2026-11-27); Marcy como robot adorable, generado por el usuario con ChatGPT o Gemini (prompts en `Arte/Marcy/prompt.md`).

**Historia (del usuario, 2026-11-27):**
- Marcy es un **robot detective** que caza criminales que han roto la **ley universal**: actúa en muchos planetas y galaxias.
- Es el mejor en su trabajo y por eso lo llaman siempre para los **criminales de alto nivel**.
- En la historia hay enemigos más fuertes y más débiles que él. En el juego, aun así, la dificultad **sube cada nivel** (o pide más estrategia), sin depender de lo fuerte que sea el enemigo en la historia.
- Unos enemigos son malos de verdad y otros parecen arrepentidos, pero **el algoritmo de Marcy siempre hace lo mismo**.
- En la historia, según el crimen y el historial, Marcy puede **matar o solo arrestar**. En los niveles la derrota se ve **siempre igual**, sin saber si murió o solo fue derrotado.
- Algunos enemigos son más peligrosos que Marcy: en esos niveles **lo persiguen a él** y tiene que defenderse.
- **Niveles de persecución (decidido por el usuario, 2026-11-27):** hay un **arma que dispara siempre hacia atrás**. Se desbloquea **justo después del primer nivel de persecución**: en ese nivel Marcy no la tiene y tiene que sobrevivir y vencer **solo con los objetos**. Los objetos también se pueden lanzar hacia atrás.
- La historia es **opcional pero recomendada**: al avanzar se avisa de que hay historia nueva con el contexto del siguiente nivel, y se puede seguir jugando sin leerla.

- **Cómo se cuenta (decidido por el usuario, 2026-11-27):** con **un libro** que narra la historia y con un **expediente** de cada caso (crimen, historial, veredicto: arrestado o eliminado). Se avisa cuando hay historia o expediente nuevo.
- Marcy trabaja para su IA central, la **Central Lógica Artificial (CLA)**, que le asigna los casos.

**Alcance (decidido por el usuario, 2026-11-27):** el juego son **niveles**. En cada nivel hay un **enemigo** al que Marcy tiene que dañar hasta vencerlo; la carrera **no termina hasta vencerlo** (infinita en teoría). Cada nivel tiene un enemigo distinto; algunos pueden repetirse, pero cada vez más difíciles. Los niveles se construyen con **tramos** de camino en las 4 direcciones (propuesta técnica).

**Combate (decidido por el usuario, 2026-11-27):**
- Marcy **dispara sola**. El jugador solo **desliza el dedo para esquivar** los ataques del enemigo.
- Por el nivel Marcy **recoge objetos** para lanzarlos al enemigo. Desde que el jugador elige qué objeto lanzar hasta que lo lanza, Marcy **deja de disparar**, pero sigue corriendo y esquivando.
- El disparo **no se mejora**, pero **se puede cambiar** para cada enfrentamiento.
- Marcy **se va dañando poco a poco** y se le nota: chispas, humo, piezas sueltas.
- Tiene **3 vidas, sin barra de vida**: cada golpe quita una y se le nota más el daño. Al tercero **explota**, vuelve al menú y puede reintentar el nivel enseguida.
- El **disparo** y los **objetos** se eligen **en el menú**, antes de elegir nivel (ver [Docs/DISENO.md](Docs/DISENO.md)). Los disparos nuevos se consiguen al vencer enemigos.

**Controles (decididos por el usuario, 2026-11-27).** Siempre hay **3 carriles**. No hay agacharse (quitado por el usuario).

| Acción | Corriendo en vertical | Corriendo en horizontal |
|---|---|---|
| Cambiar de carril | deslizar izquierda / derecha | deslizar arriba / abajo |
| Saltar | deslizar arriba | tocar la pantalla |
| Bajar rápido (en el aire) | deslizar abajo | por definir |
| Lanzar objeto | tocar su casilla (abajo, 3 casillas): deja de disparar; tocar otra vez cualquier parte de la pantalla: lo lanza solo al enemigo, esté delante o detrás, sin fallar, y vuelve a disparar | tocar su casilla (deja de disparar) y deslizar hacia el enemigo (izquierda o derecha), también si está detrás; arriba o abajo cambia de carril. Un objeto tocado no se puede guardar, pero sí cambiar por otro |
- La posición del enemigo depende del nivel y de la dirección de la carrera (se verá más adelante). **Por defecto, nivel 1:** el enemigo va delante, a cierta distancia, y Marcy corre hacia él, hacia arriba de la pantalla.

**Protagonista:** un robot llamado **Marz** (de cariño, **Marcy**). El personaje principal se describe en [Docs/CONTEXTO_PERSONAJE.md](Docs/CONTEXTO_PERSONAJE.md), que es la **fuente de verdad** del personaje.

## Paso actual

**Paso 4 · Diseño completo**: arte, Marcy, niveles, sonido e interfaz. **Siguiente tarea: la prueba 3D / 2.5D** ([Docs/PRUEBA_3D.md](Docs/PRUEBA_3D.md)). Se cierra cuando está definido lo necesario para producir. El prototipo en gris del paso 3 es la base jugable (las pruebas con otras personas son las del paso 7).

**Estado del paso 4 (2026-11-27):** Marcy diseñado (blanco y azul de policía, estrella en el pecho, cañón transformable en el antebrazo, mochila; ver `Docs/CONTEXTO_PERSONAJE.md`). En el juego ya tiene carrera, salto, cambio de carril, sombra, efectos de polvo y disparo desde el cañón. El arte se genera con ChatGPT (`Arte/Marcy/prompt.md`) y se recorta con los scripts de `Arte/Marcy/scripts/`. Referencias de movimiento en `Docs/REFERENCIAS_ANIMACION.md`. Falta: daño y explosión de Marcy, Canchino, interfaz, sonido y niveles.

Pasos cerrados por el usuario: **1 · Idea**, **2 · Diseño esencial** y **3 · Prototipo** (todos el 2026-11-27; el 3, porque el usuario lo da por divertido). Lo escrito aquí y en `Docs/DISENO.md` está aprobado salvo lo marcado como propuesta o pendiente.

## Diseño

El diseño del juego (pantallas, armas, nivel 1) está en [Docs/DISENO.md](Docs/DISENO.md).

## Historia del proyecto

1. 2026-11-26: se crea la carpeta con los documentos de seguimiento.
2. 2026-11-26: se instala el módulo de Android, el usuario define el concepto y se crea el proyecto de Unity (plantilla 2D con URP) configurado para Android en vertical.

## Decisiones

- **Motor:** Unity 6000.4.8f1 (el mismo que Percy Jackson).
- **Guardado (decidido por el usuario, 2026-11-27):** sin iniciar sesión dentro del juego. Los datos (récords, progreso, armas) se guardan en la cuenta con la que se instaló: **Google Play Games** en Android y **Game Center / iCloud** en iPhone. Mientras tanto, el prototipo guarda en el móvil (PlayerPrefs).
- **Referencia de interfaz:** un poco al estilo de Bendy in Nightmare Run (indicación del usuario, 2026-11-27), sin copiarlo.
- **Código del prototipo:** `Assets/Scripts/Nivel.cs` tiene las reglas sin depender de Unity (se simula en pruebas); `Assets/Scripts/Juego.cs` se crea solo al cargar la escena y lleva toques, pantallas y dibujo (IMGUI con rectángulos, provisional hasta el paso 5). Los ajustes (velocidad, vidas de obstáculos, multiplicador del objeto…) son constantes al principio de `Nivel.cs`.
- **Proyecto:** plantilla *2D cross-platform* de Unity (URP 2D, Input System). `Assets/Editor/ConfigurarMovil.cs` aplica los ajustes de móvil; no se cambian a mano.
- **Android:** identificador `com.marzia.juego` (también en iOS), mínimo Android 8 (API 26), ARM64 con IL2CPP. Solo vertical (normal y del revés).
- **Lenguaje:** se sigue con Unity y **C#** (el usuario prefería Python o JavaScript, pero eligió quedarse con Unity el 2026-11-26).
- **Plataforma:** Android e iPhone. Android se compila aquí; iPhone necesita un Mac para el último paso (ver [INSTRUCCIONES.md](INSTRUCCIONES.md)).
- **Forma de trabajar:** el orden de pasos de Juego Naia. El usuario tiene la última palabra. El arte viene de varias fuentes y es propuesta hasta que él lo confirma.
- **Controles:** solo táctiles (botones en pantalla, gestos). Nada que dependa de teclado o ratón.
- **Rendimiento:** apuntar a 60 fps en un móvil de gama baja; el PC de desarrollo tiene 8 GB y gráfica integrada, así que proyecto ligero.
- **Arte:** de varias fuentes (lo que trae el usuario, scripts propios u otras herramientas). Las fuentes van en `Arte/`, fuera de `Assets/`. Cada animación se aprueba antes en `Arte/<personaje>/revision` abierta en Brave.
- **Textos:** con fuente incluida en el proyecto (no fuentes del sistema, que en Android no existen).

## Por decidir

Ver la sección "Preguntas abiertas" de [PENDIENTES.md](PENDIENTES.md).

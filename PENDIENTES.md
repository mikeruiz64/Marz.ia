# PENDIENTES

> Última actualización: 2026-11-29

> **PRÓXIMA SESIÓN → empezar por la prueba 3D / 2.5D: [Docs/PRUEBA_3D.md](Docs/PRUEBA_3D.md).**
> `[ ]` pendiente · `[~]` en progreso · `[x]` hecho · 🔴 alta · 🟡 media · 🟢 baja

## Preguntas abiertas (para el usuario)

- [x] Género: correr sin parar, mezcla de *Mario Run* y *Subway Surfers* — 2026-11-26
- [x] 2D, en vertical — 2026-11-26
- [x] Protagonista: robot Marz (Marcy); juego: Marz.IA (cambiado el 2026-11-27) — 2026-11-26
- [x] "4 direcciones": el camino cambia de sentido por tramos (arriba, abajo, izquierda, derecha), sin llegar a ser un laberinto — 2026-11-26
- [x] Estilo: se prueba pixel art, **no es decisión final** — 2026-11-26
- [x] Lenguaje: se sigue con Unity y C# — 2026-11-26
- [x] Orden de trabajo de Juego Naia adoptado; el usuario decide; arte de varias fuentes; pruebas en varios móviles e iPhone — 2026-11-26
- [x] Historia base: robot detective de la ley universal; enemigos que huyen o que lo persiguen; historia opcional con aviso — 2026-11-27
- [x] Niveles de persecución: arma trasera que se desbloquea tras el primero (ese se supera solo con objetos); lanzar hacia atrás deslizando en horizontal, tocando en vertical — 2026-11-27
- [x] **Paso 1 · Idea cerrado** por el usuario — 2026-11-27

- [ ] 🔴 Primer nivel en gris: tramos, longitud, velocidad y dificultad
- [x] Primer enemigo: Canchino (robo de banco), huye cambiando de carril, un ataque con advertencia parpadeante — 2026-11-27
- [x] Disparo inicial único y mazo de policía; regla de daño ×2 — 2026-11-27
- [x] Vidas: cada golpe quita una, al tercero explota. Objetos ×10-×20. Disparos con su propia gracia (opción A). Arsenal en el menú. Expedientes como carpeta de detective. Nivel 1 en un callejón, con tiempo. Canchino de raza china sin caricatura — 2026-11-27
- [x] Casillas llenas al empezar y se rellenan al recoger; botón "¡Atrápalo!"; obstáculos que hacen de escudo y se rompen; empezar con disparo u objetos, al menos uno — 2026-11-27
- [x] Obstáculos confirmados, nueva forma de lanzar objetos, reglas para no saturar el nivel — 2026-11-27
- [x] En horizontal se lanza deslizando hacia el enemigo; un objeto tocado no se puede guardar — 2026-11-27
- [x] **Paso 2 · Diseño esencial cerrado** por el usuario — 2026-11-27

## Paso 4 · Diseño completo (actual)

- [ ] 🔴 **SIGUIENTE: prueba 3D / 2.5D** (el usuario aceptó hacerla el 2026-11-28). Plan completo en [Docs/PRUEBA_3D.md](Docs/PRUEBA_3D.md). Rama de git `prueba-3d` y escena nueva, sin tocar el prototipo 2D
  - [ ] Usuario: elegir herramienta de imagen a 3D (Meshy, Tripo o HiggsField) y crear la cuenta; crear cuenta de Adobe para Mixamo
  - [ ] Modelo 3D de Marcy desde `Arte/Marcy/originales/hoja_personaje_final.png` (FBX o GLB, pose T/A); revisarlo antes de seguir
  - [ ] Esqueleto y animaciones en Mixamo: correr, saltar, esquivar de lado
  - [ ] Unity: escena `Prueba3D`, carril de 3 carriles en 3D, cámara detrás y por encima, sombreado tipo dibujo animado con contorno, renderizador Universal añadido; cambio de carril y salto con las medidas aprobadas; opcional cámara de perfil (2.5D)
  - [ ] APK de la prueba en el móvil: aspecto y fluidez (contador de fps)
  - [ ] Decidir: si sale bien, cambiar CONTEXTO a vertical 3D / horizontal 2.5D y reorganizar PENDIENTES; si no, seguir en 2D

- [x] Paquetes de Unity actualizados a su última versión compatible (Input System 1.20.1, Timeline, Visual Scripting, Visual Studio, Rider, Version Control); pruebas [OK] — 2026-11-29
- [ ] 🟢 Decidir si se pasa el editor de 6000.4.8f1 a 6000.4.12f1 (solo arreglos) desde Unity Hub; también lo usa Percy Jackson
- [x] Estilo: 2D con dibujo cartoon (ni pixel art ni 3D); robot adorable. Dos tandas en pixel art descartadas — 2026-11-27
- [x] Aspecto inicial de Marcy: blanco con partes azules de policía y estrella de policía en el pecho, sin ropa — 2026-11-27
- [x] Primeras propuestas traídas; elegida la 2.ª con cambios (sin orejas, ojos blancos o azules, cara más seria, estrella en el lado del corazón) — 2026-11-27
- [x] Diseño de Marcy: `Arte/Marcy/originales/marcy_v3.png` (cejas más tranquilas que la v2) — 2026-11-27
- [x] Hoja de personaje: `Arte/Marcy/originales/hoja_personaje_1.png` — 2026-11-27
- [x] v4: gris en articulaciones y piezas de armadura (`marcy_v4.png`) — 2026-11-27
- [x] v5 con cañón en el antebrazo y mochila (`marcy_v5_frente_espalda.png`); el cañón se transforma en mano y al revés, en cualquier brazo — 2026-11-27
- [x] Hoja de personaje final con manos y con cañón (`hoja_personaje_final.png`) — 2026-11-27
- [x] Poses de espaldas como referencia (`poses_espalda_1.png`): el cañón cambia de brazo y apunta hacia atrás; los efectos van dibujados — 2026-11-27
- [x] Piezas sueltas de Marcy de espaldas (`piezas_espalda_1.png`): bien separadas, falta la mochila — 2026-11-27
- [x] Mochila suelta (`originales/mochila_espalda_1.png`), recortada y puesta en el montaje — 2026-11-27
- [x] Piezas recortadas con fondo transparente en `Arte/Marcy/piezas_espalda/` (script `Arte/Marcy/scripts/recortar.py`) — 2026-11-27
- [x] Carrera de espaldas animada por piezas (`Arte/Marcy/revision/correr.html`): **rechazada** por el usuario («horribles») — 2026-11-27
- [x] Forma de animar: fotograma a fotograma generado con ChatGPT — 2026-11-27
- [x] Primer ciclo de 6 fotogramas (`originales/carrera_espalda_1.png`): buen formato, pero al usuario le gusta más el movimiento de `poses_espalda_1.png`; el cañón apunta hacia atrás — 2026-11-27
- [x] Ciclo de carrera con el prompt 5 (`originales/carrera_espalda_2.png`), separado en 6 fotogramas (`Arte/Marcy/carrera_espalda/`, script `fotogramas.py`) y en bucle en `revision/carrera.html` — 2026-11-27
- [x] Carrera aprobada por el usuario: a 12 fotogramas/s y con el fotograma 1 — 2026-11-27
- [x] Suavizado elegido: fundido entre fotogramas — 2026-11-27
- [x] Marcy en el prototipo: carrera de espaldas a 12 fotogramas/s con fundido, en lugar del cubo (`Assets/Resources/Marcy/`); el aviso de peligro, más alto para que su texto quede encima de la cabeza — 2026-11-27
- [x] Quitado el filo blanco del borde de Marcy (los scripts de recorte limpian la mezcla con el fondo) y ajustada la importación en Unity (mipmaps sí, sin compresión) — 2026-11-27
- [x] APK con Marcy instalado en el móvil del usuario; captura ampliada: borde limpio, sin filo blanco — 2026-11-27
- [x] Revisado por el usuario en el móvil: sin líneas raras (tampoco al saltar), carrera fluida y tamaño correcto — 2026-11-27
- [x] Tira corregida con el prompt 5c (`originales/carrera_espalda_3.png`, fotogramas en `Arte/Marcy/carrera_espalda_3/`): mismas posturas, cabeza igual en todos; el cañón ya no enseña la boca salvo en el fotograma 2 — 2026-11-27
- [x] Elegida la tira 3 y puesta en el juego — 2026-11-27
- [ ] 🟢 Opcional: corregir solo el fotograma 2 de la tira 3 (aún enseña la boca del cañón)
- [x] Fundido limitado al último 40 % de cada fotograma (menos tiempo con brazos y piernas transparentes), en el juego y en la página de revisión — 2026-11-27
- [x] Salto en el juego: 4 fotogramas (`Arte/Marcy/salto_espalda/`) escalados ×0,90, más una subida extra de 1,2 unidades en arco; comprobado con capturas en Windows (sube, arriba, cae) e instalado en el móvil — 2026-11-27
- [ ] 🟡 Cañón del salto: enseña la boca en los 4 fotogramas (prompt 6b)
- [x] Vídeos de referencia (Bendy in Nightmare Run y Super Mario Run) estudiados fotograma a fotograma; medidas en `Docs/REFERENCIAS_ANIMACION.md`. Vídeos en `Arte/Referencias/`, fuera de git — 2026-11-27
- [x] Salto elegido: C (0,8 s; sube 25 %, arriba 30 %, cae 45 %; 0,9 alturas de Marcy) con sombra en el suelo. Puesto en el juego con los 4 dibujos; pruebas [OK]; instalado en el móvil — 2026-11-27
- [x] Salto de 7 fotogramas (`originales/salto_espalda_2.png` → `Arte/Marcy/salto_espalda_2/`): Marcy un 18 % más pequeño que en la carrera (se iguala) y con la subida ya dibujada (≈ 0,4 alturas; el juego añade el resto) — 2026-11-27
- [x] Elegido el salto C con 7 dibujos, sin fundido; puesto en el juego e instalado en el móvil — 2026-11-27
- [ ] 🟡 Niveles de persecución: Marcy de frente, corriendo hacia la cámara (como en la referencia de Bendy); hará falta su carrera de frente
- [ ] 🟡 Tramos horizontales: Marcy de perfil (referencia: Super Mario Run)
- [x] Cambio de carril D en el juego: 0,12 s con arranque y frenado suaves e inclinación de 10° que se endereza en 0,24 s; sombra también al correr; comprobado con captura e instalado — 2026-11-27
- [x] Hoja de efectos traída (`originales/efectos_1.png`), recortada en `Arte/Efectos/` con `scripts/efectos.py` (cierra los huecos del borde para no vaciar el blanco de dentro; corta los fotogramas por los huecos más anchos) — 2026-11-27
- [x] Efectos aprobados y puestos en el juego (`Assets/Resources/Efectos/`): polvo en cada paso que se queda en el suelo, impulso al despegar, nube al aterrizar y líneas de velocidad al cambiar de carril; comprobado con capturas e instalado — 2026-11-27
- [x] Las balas salen de la punta del cañón (posición medida en cada dibujo de carrera y salto con `scripts/canon.py`) y siguen rectas por su carril — 2026-11-27
- [x] Primeras tiras apuntando (`originales/apuntar_der_1.png`, `apuntar_ambas_1.png`): **apuntan hacia atrás** (se ve la boca del cañón); se guardan por si sirven para el arma que dispara hacia atrás (niveles de persecución) — 2026-11-27
- [x] Tira con el prompt 8c (`originales/apuntar_der_2.png`): sin luz, pero el brazo va hacia el lado y se ve el agujero de la boca de frente: sigue apuntando hacia nosotros — 2026-11-27
- [x] Tira con el prompt 8d (`originales/apuntar_der_3.png`): apunta al frente (brazo hacia arriba en la imagen, sin luz ni boca de frente). Recortada con `--cabeza-ancha` (la cabeza se mide por su fila más ancha), escala ×1,08, izquierda volteada, punta medida con `canon.py --punta`; en `revision/apuntar.html` — 2026-11-27
- [x] Prueba hacia dentro de la pantalla (prompt 8e, `originales/apuntar_der_4.png`): el brazo queda tapado por el cuerpo; solo se ve la hombrera y no se entiende que apunta — 2026-11-27
- [x] Elegida la del brazo hacia arriba. En el juego: Marcy corre apuntando y dispara con el brazo del último deslizamiento a izquierda o derecha (aunque no pueda moverse); empieza con la derecha. Con un objeto en la mano no dispara y corre con el brazo bajado; el objeto se lanza desde esa mano. La izquierda se dibuja volteando (carrera, apuntado y salto). Capturas e instalado — 2026-11-27
- [ ] 🟡 Apuntar con las dos manos (prompt 8d con «los dos brazos»), si se quiere más adelante
- [ ] 🟡 Salto apuntando (ahora el salto usa los brazos abiertos)
- [ ] 🔴 Después: animaciones de daño y explosión de Marcy, o empezar con Canchino (lo elige el usuario)
- [ ] 🟡 Disparo y lanzamiento del mazo con dibujo (ahora son rectángulos); cañón en el otro brazo o en los dos (más adelante)
- [ ] 🟢 El usuario volverá más adelante a las pruebas del prototipo y sus cambios (dicho el 2026-11-27)
- [ ] 🔴 Pasar la carrera elegida a Unity (piezas con pivotes en jerarquía, sin deformar) y poner a Marcy en el prototipo
- [ ] 🟢 Más adelante: disparar con los dos brazos
- [ ] 🔴 Poses para la animación (correr de espaldas, saltar, cambiar de carril): prompt 3 de `Arte/Marcy/prompt.md`
- [ ] 🟡 Trajes para vestir a Marcy (p. ej. de detective): cuáles, cómo se consiguen y dónde se eligen (¿en el Arsenal?)
- [ ] 🟡 Buena animación de Marcy al cambiar de carril (el usuario lo nota raro con el cubo)
- [ ] 🟡 Diseño exacto de Canchino (raza sin caricatura) y sus ataques definitivos; luego su tutorial
- [ ] 🟡 Interfaz (un poco al estilo de Bendy in Nightmare Run, sin copiarlo), sonido y resto de niveles

## Paso 3 · Prototipo (cerrado)

- [x] Nivel 1 en gris jugable: carriles, toques, disparo, mazo, ataques con aviso, escudos, charco, vidas, vida extra, tiempo, preparación, pausa, victoria y derrota — 2026-11-27
- [x] Pruebas automáticas (8/8): reglas de las filas, bot gana 10/10 en 76-130 s, charco, casillas, escudos — 2026-11-27
- [x] `Builds/MarzIA.apk` compilado (34 MB) y dibujo revisado con capturas — 2026-11-27
- [x] Correcciones del usuario: Canchino en los 3 carriles, solo las casillas equipadas (vacía = objeto sin color), vidas con icono de Marcy, avisos al volver al menú, récord guardado — 2026-11-27
- [x] Barra del enemigo con porcentaje y colores; "¡Lanzar!" en la casilla llena — 2026-11-27
- [x] Canchino con 3 fases (propuesta: normal / ráfaga de 2 / proyectil alto que no se salta), cortes al 60 % y 30 % — 2026-11-27
- [x] Sin textos de ayuda en el nivel ("Toca la pantalla para lanzar" quitado) — 2026-11-27
- [ ] 🟡 Tutorial de Canchino: nivel corto, opcional y fuera del canon, en la sección Tutoriales del menú (habrá más, uno por tipo de ataque). Se hace cuando estén sus ataques
- [ ] 🟡 Ataques de Canchino: se definen cuando esté su diseño exacto (paso 4); los actuales son provisionales. Sin avisos de fase ni pistas de si se salta
- [x] Ataques en 2 o 3 carriles a la vez, preparados para enemigos futuros (Canchino sigue con 1): el primero va al carril de Marcy, los demás al resto; con los 3 atacados uno se salta; nunca encierran a Marcy con los obstáculos — 2026-11-27
- [x] El aviso de peligro sale en la fila de Marcy, en el carril atacado (probado por el usuario: funciona bien) — 2026-11-27
- [ ] 🔴 Que el usuario lo pruebe en el editor (Simulator) y en su Android
  - [x] Pruebas automáticas otra vez 10/10 y APK al día (sin cambios desde la última compilación) — 2026-11-27
  - [x] Instalado por USB y probado por el usuario en su móvil — 2026-11-27
- [ ] 🔴 Preguntas para afinar (se responden mientras se avanza en el paso 3):
  - [x] ¿Va muy rápido o muy lento? Comparado con Lenta y Rápida: se queda la Normal y se quita el selector — 2026-11-27
  - [x] ¿Canchino tarda mucho o poco en caer? Bien por ahora; más adelante se compara con otros enemigos — 2026-11-27
  - [x] ¿Los ataques se ven venir a tiempo? Sí — 2026-11-27
  - [x] ¿Algo se siente raro al tocar o deslizar? Algo, quizá por ser un cubo: ver la animación de cambio de carril en el paso 4 — 2026-11-27
  - [x] ¿Va fluido? Sí, por ahora — 2026-11-27
  - [x] El objeto lanzado sale recto por el carril de Marcy (no va al centro del enemigo) — 2026-11-27
- [x] Ajustes afinados jugando por el usuario; se seguirán retocando si hace falta — 2026-11-27
- [x] La rejilla deja pasar el disparo inicial; si para o no depende del grosor de cada disparo — 2026-11-27
- [x] Se quita la prueba con 5 personas del paso 3: las pruebas con gente son las del paso 7 (decidido por el usuario) — 2026-11-27
- [x] **Paso 3 · Prototipo cerrado** por el usuario: es divertido — 2026-11-27
- [ ] 🟢 Idea del usuario: velocidades distintas con ciertos enemigos o jefes futuros
- [x] Casilla llena con el icono del objeto en color; en la mano dice "¡Lanzar!" y tocarla lo lanza; con varios objetos se puede cambiar el de la mano — 2026-11-27
- [x] Objetos del suelo que no se cogen saltando y objetos en el aire que solo se cogen saltando (40 %) — 2026-11-27
- [x] Deslizar abajo en el aire baja rápido al suelo — 2026-11-27
- [x] La vida extra dura 4,5 s (antes 3) — 2026-11-27

## Paso 2 · Diseño esencial (cerrado)
- [ ] 🟡 Vida extra en horizontal
- [x] Lista de pantallas (en `Docs/DISENO.md`) — 2026-11-27
- [x] La historia se cuenta con un libro y con expedientes de cada caso — 2026-11-27
- [x] Marcy tiene una IA central dentro de la historia — 2026-11-27
- [x] El juego se llama **Marz.IA** y el robot **Marz** (Unity actualizado, identificador `com.marzia.juego`) — 2026-11-27
- [x] IA central: **Central Lógica Artificial (CLA)** — 2026-11-27
- [ ] 🟡 iPhone: el usuario **no tiene Mac** (2026-11-27). Decidir en el paso 3: Mac en la nube, Unity Build Automation o un Mac prestado
- [x] Alcance: niveles; en cada uno la carrera sigue hasta vencer a un enemigo (distinto o repetido con más dificultad). Se descarta la propuesta de dos modos — 2026-11-27
- [x] Combate: disparo automático, deslizar para esquivar, objetos que se lanzan (sin disparar mientras), disparo cambiable por enfrentamiento, Marcy se daña poco a poco; nivel 1 con el enemigo delante y carrera hacia arriba — 2026-11-27
- [x] Controles en vertical y horizontal, explosión con 3 vidas, casillas de objetos, elección de disparo y objetos antes del nivel — 2026-11-27
- [x] Al perder las 3 vidas: menú y reintento inmediato. Objetos: se recogen por el camino, sin obligación. Sin agacharse — 2026-11-27
- [ ] 🟡 ¿Gratis, con anuncios o de pago? ¿Se publicará en Google Play?

## v0.1: base

- [x] Documentos de seguimiento (CONTEXTO, INSTRUCCIONES, PENDIENTES, AUDITORIA, CONTEXTO_PERSONAJE) — 2026-11-26
- [x] Módulo Android Build Support instalado (SDK 34-36, NDK, OpenJDK 17) — 2026-11-26
- [x] Proyecto de Unity (plantilla 2D, URP) con Android y vertical (`ConfigurarMovil.cs`) — 2026-11-26
- [x] `.gitignore` de Unity — 2026-11-26
- [ ] 🔴 *Safe Area* (muescas), 60 fps y controles táctiles con Input System
- [ ] 🟡 Escena de prueba con un control táctil que funcione en el Device Simulator
- [ ] 🟡 Primera compilación `.apk` probada en un móvil real
- [ ] 🟡 Primera prueba en iPhone (necesita Mac)
- [x] Módulo iOS Build Support instalado e identificador de iOS configurado — 2026-11-26
- [ ] 🟡 Guardado en la nube con la cuenta de la tienda: Google Play Games (Saved Games, inicio de sesión automático) y Game Center / iCloud. Necesita la cuenta de desarrollador de Google Play (pago único de 25 USD) y la de Apple; se hace hacia el paso 8
- [x] Repositorio de GitHub (https://github.com/mikeruiz64/Marz.ia) — 2026-11-27

## Historial

| Fecha | Hecho |
|---|---|
| 2026-11-26 | Carpeta y documentos de seguimiento creados |
| 2026-11-26 | Módulo de Android instalado en Unity |
| 2026-11-26 | Concepto definido; proyecto de Unity creado y configurado para Android en vertical |
| 2026-11-26 | Orden de trabajo de Juego Naia adoptado; Unity con C#; iOS comprobado |
| 2026-11-27 | Alcance (niveles con enemigo) y reglas básicas del combate |
| 2026-11-27 | Historia, persecuciones, libro y expedientes; el juego pasa a llamarse Marz.IA y el robot Marz |
| 2026-11-27 | IA central: Central Lógica Artificial (CLA). Paso 1 cerrado |
| 2026-11-27 | Paso 3: el usuario lo prueba en su móvil; selector de velocidad, la rejilla deja pasar el disparo inicial, objeto recto por su carril; pruebas 12/12 |
| 2026-11-27 | Casillas con icono y "¡Lanzar!" en la mano, cambiar de objeto, objetos en el aire, bajar rápido, vida extra más larga; velocidad Normal; pruebas 15/15 |
| 2026-11-27 | Aviso de peligro en la fila de Marcy; ataques en varios carriles preparados para el futuro; pruebas 18/18 |
| 2026-11-27 | Paso 3 cerrado por el usuario; empieza el paso 4 · Diseño completo |

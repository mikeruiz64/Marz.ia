# Prueba 3D / 2.5D

> Planteada por el usuario el 2026-11-28. **Es lo primero de la próxima sesión.**
> Última actualización: 2026-11-28

## Por qué

El usuario quiere que los niveles **verticales sean 3D** (como Bendy in Nightmare Run: cámara detrás y por encima, escenario con profundidad y curvas) y los **horizontales 2.5D** (como Super Mario Run: modelos 3D jugando en un plano de perfil). Hasta ahora el proyecto es 2D. Antes de cambiar la decisión en `CONTEXTO.md` se hace esta prueba para ver si es viable con las herramientas, el equipo y el móvil del usuario.

Ventaja principal: **un solo modelo 3D de Marcy** sirve para todos los ángulos (espalda, perfil, frente) y para los dos tipos de nivel; se acaba el problema de pedir una tira de dibujos por cada ángulo y postura.

## Qué se aprovecha y qué no

- **Se aprovecha:** las reglas del juego (`Assets/Scripts/Nivel.cs`) y sus pruebas (`Assets/Editor/PruebasPrototipo.cs`), que no dependen del dibujo; el diseño de Marcy y su hoja de personaje (`Arte/Marcy/originales/hoja_personaje_final.png`) como referencia del modelo; las medidas de movimiento (`Docs/REFERENCIAS_ANIMACION.md`: salto C de 0,8 s, cambio de carril D de 0,12 s con 10° de inclinación, efectos).
- **No se usaría en el juego:** los dibujos 2D de animación (carrera, salto, apuntar). Podrían servir para menús, el libro o los expedientes.

## Pasos de la prueba

Se hace en una **rama de git aparte** (`prueba-3d`) y en una **escena nueva**, sin tocar el prototipo 2D que funciona.

1. **Modelo 3D de Marcy** a partir de la hoja de personaje, con una herramienta de IA de imagen a 3D:
   - Opciones: **Meshy** o **Tripo** (web, planes gratuitos limitados) o la herramienta de 3D de HiggsField (de pago, por créditos). El usuario elige y crea la cuenta; ChatGPT no genera modelos 3D.
   - Formato de salida: **FBX** o **GLB**, en "pose T" o "pose A" si la herramienta lo permite (facilita el esqueleto).
   - Original sin tocar en `Arte/Marcy/3D/originales/`.
2. **Esqueleto y animaciones** con **Mixamo** (gratis, cuenta de Adobe): subir el modelo, colocar los puntos (barbilla, muñecas, codos, rodillas, ingle) y descargar: correr, saltar y, si hay, una de esquivar de lado. Riesgo: la cabeza de Marcy es muy grande; si Mixamo falla, probar a marcar la barbilla más abajo o buscar otra herramienta de auto-rig.
3. **Unity:**
   - Escena `Assets/Scenes/Prueba3D.unity` con un carril recto de 3 carriles en 3D (cajas simples), cámara **detrás y por encima** como en Bendy.
   - Sombreado tipo dibujo animado (toon/cel shading con URP) y contorno, para mantener el estilo 2D cartoon de Marcy.
   - El proyecto usa el renderizador 2D de URP: hará falta un renderizador **Universal** para luces y sombras 3D (se añade sin romper lo 2D).
   - Marcy corriendo; cambio de carril y salto con las medidas ya aprobadas (0,12 s y 10°; salto C).
   - Opcional: una segunda cámara **de perfil** para ver cómo quedaría el 2.5D.
4. **Móvil:** compilar el APK de la prueba e instalarlo en el móvil del usuario (CPH2695) para ver aspecto y fluidez (objetivo: 60 fps; medir con un contador en pantalla).

## Qué tiene que hacer el usuario

- Elegir la herramienta de imagen a 3D y crear la cuenta (Meshy, Tripo u otra).
- Crear la cuenta de Adobe para Mixamo.
- Subir la hoja de personaje a la herramienta 3D y traer el modelo (FBX o GLB). Las instrucciones paso a paso se darán en la sesión, y el modelo se revisa antes de seguir.

## Cómo se decide

- **Sale bien** (Marcy reconocible y con buen aspecto, animaciones aceptables, fluido en el móvil): se cambia la decisión en `CONTEXTO.md` (vertical 3D, horizontal 2.5D), se reorganiza `PENDIENTES.md` y se pasa el prototipo a 3D reutilizando `Nivel.cs`.
- **Sale mal:** se anota exactamente por qué (modelo, animación, rendimiento o trabajo) y se sigue en 2D con lo ya hecho.
- El usuario tiene la última palabra en cualquier caso.

## Riesgos

- Calidad del modelo generado por IA (manos, cabeza, simetría) y que no se parezca a Marcy.
- Mixamo con proporciones chibi (cabeza enorme, piernas cortas).
- Rendimiento en móviles de gama baja con 3D.
- El PC de desarrollo (8 GB, gráfica integrada): Unity en 3D irá más lento.
- Arte generado con IA: se declara en la ficha de la tienda (paso 8).

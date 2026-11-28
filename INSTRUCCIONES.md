# INSTRUCCIONES

> Última actualización: 2026-11-26

## Cómo trabajar en cada sesión

1. Leer `CONTEXTO.md`, `INSTRUCCIONES.md`, `PENDIENTES.md` y `Docs/CONTEXTO_PERSONAJE.md`. El diseño del juego está en `Docs/DISENO.md`.
2. Seguir por la primera tarea 🔴 de `PENDIENTES.md`. **Próxima sesión: la prueba 3D / 2.5D de `Docs/PRUEBA_3D.md`.**
3. Al terminar: marcar lo hecho en `PENDIENTES.md`, actualizar `CONTEXTO.md` si cambió una decisión y añadir una entrada arriba en `AUDITORIA.md`.
4. Las decisiones cerradas de `Docs/CONTEXTO_PERSONAJE.md` no se cambian ni se vuelven a preguntar salvo que lo pida el usuario.

## Orden de trabajo (el mismo de Juego Naia)

Se avanza **un paso cada vez**: no se empieza el siguiente hasta que el usuario dé el actual por terminado o lo bastante terminado. Lo que surja de otro paso se apunta en `PENDIENTES.md` y se retoma cuando toque. El paso actual se indica en `CONTEXTO.md`.

| Etapa | Paso | Se cierra cuando… |
|---|---|---|
| Idea | 1. Concepto, género, historia y alcance | El usuario lo aprueba y no hay contradicciones |
| Diseño | 2. Diseño esencial: mecánicas, controles táctiles y un nivel en gris, sin arte final | Se puede construir sin inventar nada |
| Diseño | 3. Prototipo: el primer nivel en gris en el móvil | El usuario lo da por divertido; si no, se vuelve al 2 (sin prueba con otras personas: esa es la del paso 7) |
| Diseño | 4. Diseño completo: arte, Marcy, niveles, sonido e interfaz | Está definido lo necesario para producir |
| Desarrollo | 5. Nivel de muestra con calidad final | Sirve de modelo y se sabe cuánto cuesta cada nivel |
| Desarrollo | 6. El resto, zona a zona, probando cada una | Se juega de principio a fin |
| Pruebas | 7. Pruebas y pulido: errores, equilibrio, traducción y accesibilidad | 10 personas lo terminan sin ayuda |
| Publicación | 8. Preparar la salida: ficha de la tienda, tráiler, licencias, declaración del uso de IA | Todo listo y probado en varios móviles (Android e iPhone) |
| Publicación | 9. Publicar | Se puede descargar de la tienda |
| Distribución | 10. Distribuir y difundir | Lo decide el usuario al llegar |
| Resto | 11. Después: corregir errores, escuchar opiniones | Versión estable |

**Reglas:**
- **El usuario tiene la última palabra** en todas las decisiones.
- Distinguir siempre entre **aprobado**, **propuesta**, **pendiente** e **inferencia**. No inventar datos ni dar por aprobado lo que no lo está.
- **El arte viene de varias fuentes** (lo que trae el usuario, scripts propios u otras herramientas). Todo es propuesta hasta que el usuario lo confirma. En la fase de diseño llegarán muchas pruebas que se irán mejorando.
- Al integrar arte recibido: conservar el original sin tocar y cambiar solo tamaño y posición. No redibujar; si un arreglo puede tocar el dibujo, preguntar antes.
- **Pruebas en varios móviles**, Android e iPhone.

## Requisitos

- Unity **6000.4.8f1** (`C:\Program Files\Unity\Hub\Editor\6000.4.8f1\Editor\Unity.exe`).
- Módulo **Android Build Support** (con OpenJDK y Android SDK & NDK): Unity Hub → Installs → 6000.4.8f1 → Add modules. Instalado el 2026-11-26.
- Módulo **iOS Build Support**: instalado. Desde Windows Unity solo **exporta el proyecto de Xcode**; compilarlo e instalarlo en un iPhone necesita un **Mac** (propio, prestado o alquilado en la nube) o Unity Build Automation (de pago), y una cuenta de Apple (gratis: la app caduca a los 7 días; Apple Developer, 99 USD/año: TestFlight y App Store).
- Aseprite (`C:\Herramientas\Aseprite\aseprite.exe`), Python 3 y Brave para el arte.

## Abrir y probar el juego

1. Unity Hub → **Add** → **Add project from disk** → esta carpeta (Unity 6000.4.8f1).
2. Abre `Assets/Scenes/SampleScene.unity` y pulsa **Play**. Usa el **Simulator** (pestaña de la vista de juego → *Simulator*, elige un móvil): el ratón hace de dedo. Arrastrar a los lados cambia de carril, arrastrar hacia arriba salta, tocar la casilla del mazo y luego cualquier sitio lo lanza.
3. **Pruebas automáticas:** **Herramientas → Probar prototipo** (o `Unity -batchmode -projectPath . -executeMethod PruebasPrototipo.Probar`). Simulan partidas y comprueban las reglas.
4. **APK:** **Herramientas → Compilar APK** (o `-executeMethod ConfigurarMovil.CompilarApk`): deja `Builds/MarzIA.apk`. Para instalarlo, copiarlo al móvil y abrirlo (hay que permitir instalar apps de origen desconocido). Con el móvil conectado por USB (depuración USB activada): `"<Unity>/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb.exe" install -r Builds/MarzIA.apk`.
5. Si se pierden los ajustes de móvil: **Herramientas → Configurar móvil** (o `Unity -batchmode -projectPath . -executeMethod ConfigurarMovil.Configurar -quit`).

- **En el editor:** Game view con una resolución de móvil (p. ej. 1080×1920 o 1920×1080 según la orientación) o el **Device Simulator** (Window → General → Device Simulator).
- **En Android:** File → Build Profiles → Android → Build And Run, con el móvil conectado por USB y la depuración USB activada.
- **En iPhone:** File → Build Profiles → iOS → Build (genera una carpeta de Xcode) → abrirla en un Mac con Xcode → elegir el iPhone y pulsar Run.

## Revisar sprites y animaciones

1. `python -m http.server 8765 --bind 127.0.0.1` en la carpeta del proyecto.
2. Abrir en Brave `http://127.0.0.1:8765/Arte/<personaje>/revision/index.html`.
3. Esperar a que el usuario elija (a menudo responde en el chat).

## Git y GitHub

- Mensajes de commit **en español**, cortos ("Se corrigen las rutas de archivos").
- Los commits los firma el usuario. No se añaden coautores, firmas ni menciones a herramientas en commits, ramas, pull requests ni archivos.
- Antes de cada commit, buscar en el proyecto menciones a asistentes de IA, coautorías o firmas automáticas (la lista de palabras está en las instrucciones globales del usuario) y quitar lo que aparezca.
- No subir `Library/`, `Temp/`, `Logs/`, `UserSettings/` ni compilaciones (`.apk`, `.aab`): van en `.gitignore`.

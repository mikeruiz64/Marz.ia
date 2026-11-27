# Marz.IA

Juego 2D para móviles, en vertical, de correr sin parar. Marz (Marcy) es un robot detective que persigue a criminales que han roto la ley universal por planetas y galaxias.

- Marcy corre y dispara solo; el jugador desliza el dedo para cambiar de carril (3 carriles) y saltar.
- En cada nivel hay un enemigo, y la carrera no acaba hasta vencerlo.
- El camino cambia de dirección (arriba, abajo, izquierda, derecha) según el tramo.
- Marcy recoge objetos para lanzarlos al enemigo.
- Tiene 3 vidas, y el daño se le nota en el cuerpo.

**Estado:** prototipo del nivel 1 en gris.

## Requisitos

- Unity **6000.4.8f1** con el módulo de **Android**.

## Abrir el proyecto

1. Clona el repositorio: `git clone https://github.com/mikeruiz64/Marz.ia.git`
2. En Unity Hub: **Add → Add project from disk** y elige la carpeta clonada.
3. La primera vez Unity crea `Library/` y tarda unos minutos.
4. Abre `Assets/Scenes/SampleScene.unity`.

## Estructura

| Carpeta | Contenido |
|---|---|
| `Assets/Scripts` | Código del juego |
| `Assets/Editor` | Herramientas del editor (configuración móvil, pruebas) |
| `Assets/Scenes` | Escenas |
| `Assets/Settings` | Ajustes de render (URP 2D) |
| `Docs` | Diseño del juego y del personaje |
| `Packages`, `ProjectSettings` | Configuración del proyecto de Unity |

Documentos de seguimiento: [CONTEXTO](CONTEXTO.md) · [PENDIENTES](PENDIENTES.md) · [Diseño](Docs/DISENO.md) · [Personaje](Docs/CONTEXTO_PERSONAJE.md)

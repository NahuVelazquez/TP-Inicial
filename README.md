# Parkour Legends

Juego de plataformas 3D hecho en Unity, para uno o dos jugadores, en el que hay que juntar estrellas antes de que se acabe el tiempo.

<!-- Cuando tengas un GIF o una captura, guardala en docs/ y descomentá la línea de abajo:
![Parkour Legends](docs/demo.gif)
-->

## Cómo jugar

**Descargá el juego** desde la sección [Releases](../../releases) (Windows), descomprimilo y abrí el `.exe`. No hace falta instalar Unity.

- **Un jugador:** juntá la cantidad mínima de estrellas antes de que termine el temporizador para ganar.
- **Dos jugadores (pantalla dividida):** gana quien junte más estrellas cuando se acaba el tiempo.
- En el mapa hay **poderes de salto y de velocidad**. Si caés al agua o al vacío, volvés al punto de partida.

### Controles

| Acción | Jugador 1 | Jugador 2 |
| --- | --- | --- |
| Moverse | W A S D | Flechas |
| Saltar | Espacio | Ctrl |
| Correr | Shift izquierdo | Shift derecho |
| Cámara | Mouse | — |

También se puede jugar con joystick.

## Características

- Modo de un jugador y modo de dos jugadores locales con pantalla dividida (Cinemachine).
- Movimiento en tercera persona con el Input System de Unity.
- Coleccionables: estrellas que suman puntos y poderes temporales de salto y velocidad.
- Temporizador, puntaje y pantalla de victoria o derrota.
- Reaparición al caer al agua o al vacío, y ascensores.
- Menú principal, reglas, controles, opciones de audio y pausa.

## Mi parte en el proyecto

Es un trabajo práctico en equipo de la Tecnicatura Universitaria en Informática (UNGS, 2026). Mis aportes fueron:

- El diseño y la construcción del mapa y del escenario completos.
- La programación del movimiento del personaje.
- Los coleccionables: estrellas y poderes de salto y velocidad.
- La aplicación de animaciones al personaje, incluidos los bailes.

## Cómo abrir el proyecto

1. Instalá **Unity 6** (versión `6000.5.7f1` o compatible) desde Unity Hub.
2. Cloná el repositorio y abrilo con Unity Hub → *Add project from disk*.
3. Abrí la escena `Assets/Scenes/MenuInicial.unity` y tocá Play.

## Tecnologías

Unity 6 · C# · Cinemachine · Input System · TextMesh Pro

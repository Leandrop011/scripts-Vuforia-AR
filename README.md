# Vuforia AR

Juego sencillo de realidad aumentada hecho en Unity con Vuforia Engine. Al mostrar la imagen a la cámara aparece un escenario encima; el jugador, una cápsula, debe recoger las 8 galletas.

## Requisitos

- Unity 6000.5.0f1 con URP
- Vuforia Engine 11.4.4
- Webcam y una license key de Vuforia (plan Basic)

## Contenido del repositorio

Este repositorio contiene solo los scripts C# del taller. La escena, los materiales, el paquete de Vuforia y la license key no están incluidos.

## Configuración usada en Unity

1. Vuforia Engine instalado y license key en *Window > Vuforia Configuration*.
2. `ARCamera` para la webcam e `ImageTarget` con la imagen a reconocer.
3. El escenario, el jugador y las galletas son hijos del `ImageTarget`.

## Controles

| Acción | Control |
| --- | --- |
| Mover | Joystick en pantalla, WASD o flechas |
| Saltar | Espacio |
| Reiniciar | R |

## Scripts

- `MovimientoJugador`: mueve la cápsula sobre el plano de la imagen, con gravedad propia.
- `JoystickFijo`: joystick en pantalla para mouse o dedo.
- `Cookie`: se destruye al chocar con el jugador y avisa al contador.
- `ControlJuego`: contador, victoria, reinicio y aviso de imagen perdida.
- `Assets/Editor`: constructores del menú *Juego AR > Construir juego*, que arma la escena.

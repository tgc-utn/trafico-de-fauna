# Configuración

Todo se configura en `Media\config.xml`, dentro de la carpeta del juego. Los cambios se toman al volver a abrir el
juego.

> [!NOTE]
> Las distancias están en unidades del escenario, los tiempos en segundos y los ángulos en grados.

- [camara](#camara)
- [fisica](#fisica)
- [graficos](#graficos)
- [guardia](#guardia)
- [keys](#keys)
- [levels](#levels)
- [ventana](#ventana)

## camara

La cámara sigue al mono desde atrás.

| Tag                        | Por defecto | Qué hace                                                                              |
| -------------------------- | ----------- | ------------------------------------------------------------------------------------- |
| `displacementY`            | 22          | Altura, sobre el mono, del punto al que mira la cámara.                               |
| `distanciaVisual`          | 1200        | Radio alrededor del mono en el que se dibujan y animan los objetos.                   |
| `facingBackwardMinOffsetZ` | 1           | `minOffsetZ` cuando el mono camina hacia atrás y mira a la cámara.                    |
| `facingBackwardOffsetZ`    | -105        | `offsetZ` cuando el mono camina hacia atrás y mira a la cámara.                       |
| `minOffsetZ`               | -1          | Si una pared la acerca a menos de esta distancia, la cámara queda ahí.                |
| `offsetY`                  | 15          | Altura de la cámara sobre el mono.                                                    |
| `offsetYForMinOffsetY`     | 30          | Altura de la cámara cuando queda en `minOffsetZ`.                                     |
| `offsetZ`                  | -98         | Distancia detrás del mono (negativa). Si una pared se interpone, la cámara se acerca. |

## fisica

Movimiento y colisiones del mono.

| Tag                               | Por defecto | Qué hace                                                               |
| --------------------------------- | ----------- | ---------------------------------------------------------------------- |
| `anguloGolpe`                     | 45          | Cuánto puede desviarse el mono de la caja de bananas para romperla.    |
| `anguloSalto`                     | 45          | Cuánto puede desviarse el mono de la plataforma siguiente para saltar. |
| `boundingSphereAgachadoCenterY`   | 10          | Altura del centro de la esfera de colisión, agachado.                  |
| `boundingSphereCenterY`           | 16          | Altura del centro de la esfera de colisión.                            |
| `boundingSphereDebug`             | 0           | 1 activa el [modo debug](architecture.md#modo-debug).                  |
| `boundingSphereRadio`             | 15          | Radio de la esfera de colisión.                                        |
| `boundingSphereRadioAgachado`     | 10          | Radio de la esfera de colisión, agachado.                              |
| `duracionSegundosSalto`           | 1           | No se usa.                                                             |
| `frecuenciaSonidoCaminar`         | 0.1         | Cada cuánto suenan los pasos cargando un escondite móvil.              |
| `frecuenciaSonidoCorrer`          | 0.1         | Cada cuánto suenan los pasos al caminar.                               |
| `gravedad`                        | -8          | Fuerza de gravedad. No tiene efecto: el mono la desactiva al crearse.  |
| `slideFactor`                     | 1.3         | Cuánto se desliza el mono al chocar una pared en ángulo.               |
| `velocidadCaminar`                | 210         | Velocidad, por segundo.                                                |
| `velocidadCargandoEsconditeMovil` | 70          | Velocidad cargando un escondite móvil, por segundo.                    |
| `velocidadRotacion`               | 150         | Giro, en grados por segundo.                                           |
| `velocidadSalto`                  | 425         | Velocidad al saltar entre plataformas, por segundo.                    |

Aunque `anguloGolpe` y `anguloSalto` digan 45, el margen real es de unos 48 grados: el código lo calcula con `Acos`
en lugar de `Cos`, así que el valor se parece pero no es exacto. En `anguloGolpe` además depende de la distancia a
la caja.

## graficos

| Tag                  | Por defecto | Qué hace                                                         |
| -------------------- | ----------- | ---------------------------------------------------------------- |
| `antialiasing`       | 4           | Muestras por pixel del antialiasing: 2, 4 u 8. 0 lo apaga.       |
| `filtroAnisotropico` | 16          | Nitidez de las texturas vistas en ángulo: de 2 a 16. 0 lo apaga. |

Si la placa de video no soporta el valor, el juego usa el mayor que soporte.

## guardia

Valores comunes a todos los guardias.

| Tag                           | Por defecto | Qué hace                                                                   |
| ----------------------------- | ----------- | -------------------------------------------------------------------------- |
| `alturaVision`                | 30          | Altura de la línea de visión hacia el mono, que ningún objeto debe cortar. |
| `alturaVisionAgachado`        | 15          | Altura de la línea de visión con el mono agachado.                         |
| `anguloRotacionVigilancia`    | 90          | Cuánto gira al vigilar en un waypoint.                                     |
| `anguloVision`                | 45          | Ángulo de visión hacia cada lado de la dirección en la que mira.           |
| `distanciaAtaque`             | 40          | Si al perseguir llega a esta distancia, el mono pierde una vida.           |
| `distanciaVisual`             | 300         | Distancia máxima de visión.                                                |
| `distanciaVisualEspaldas`     | 25          | A esta distancia ve al mono aunque esté de espaldas o escondido.           |
| `duracionSegundosVigilancia`  | 7           | Cuánto vigila en un waypoint.                                              |
| `velocidadCaminar`            | 100         | Velocidad al patrullar, por segundo.                                       |
| `velocidadCorrer`             | 180         | Velocidad al perseguir, por segundo.                                       |
| `velocidadRotacion`           | 200         | Giro al cambiar de dirección, en grados por segundo.                       |
| `velocidadRotacionVigilancia` | 50          | Giro al vigilar, en grados por segundo.                                    |

Con `anguloVision` pasa lo mismo que con `anguloSalto`: aunque diga 45, el guardia ve unos 48 grados hacia cada lado.

## keys

| Tag         | Por defecto  | Qué hace                                                                                 |
| ----------- | ------------ | ---------------------------------------------------------------------------------------- |
| `action`    | `Space`      | Cambiar de sector, rescatar, agarrar y soltar escondites, saltar y avanzar los diálogos. |
| `backward`  | `DownArrow`  | Retroceder.                                                                              |
| `crouch`    | `LeftAlt`    | Agacharse.                                                                               |
| `enter`     | `Return`     | Avanzar los diálogos.                                                                    |
| `forward`   | `UpArrow`    | Avanzar.                                                                                 |
| `turnLeft`  | `LeftArrow`  | Girar a la izquierda.                                                                    |
| `turnRight` | `RightArrow` | Girar a la derecha.                                                                      |

Para saltar se mantiene `action` sobre una plataforma de salto. Las teclas usan los nombres de DirectInput. `Esc`
(menú y pausa) y las teclas del menú (`↑`, `↓`, `Enter` y `Espacio`) no se pueden cambiar.

## levels

Los niveles, en el orden en que se juegan. Cada `level` tiene el nombre de su carpeta en `Media\Levels` (`name`) y
dónde arranca el mono: `sectorInicial` y `conectorInicial`. Hoy hay uno solo, `Level1-SelvaMisionera`.

## ventana

| Tag    | Por defecto | Qué hace                                              |
| ------ | ----------- | ----------------------------------------------------- |
| `modo` | `Original`  | Modo de ventana: `FullScreen`, `Original` o `Window`. |

- `FullScreen`: pantalla completa sin bordes.
- `Original`: sin bordes y de 1024x600, como las pantallas de las netbooks.
- `Window`: con barra de título.

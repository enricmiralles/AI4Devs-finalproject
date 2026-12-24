# E07-HU04 — Detalle de los errores de la prueba

| Campo | Valor |
|---|---|
| Épica | [E07 — Prueba](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** ver, al terminar la prueba, los errores que he cometido agrupados por verbo **para**
saber qué verbos tengo que repasar y por qué me he equivocado.

## Descripción

Justo después de enviar la prueba y ver su nota (E07-HU03), el alumno ve el detalle de sus errores. Para cada verbo en
el que ha fallado algo, se agrupan sus formas con lo que escribió, la respuesta correcta y el tipo de error, con los
mismos mensajes que en la práctica (E05). Los verbos sin ningún error no se detallan.

El detalle se ve al terminar la prueba. Consultarlo después, desde el historial, queda fuera de alcance de esta épica.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Tras enviar la prueba, el alumno ve su nota y el detalle de sus errores. |
| R2 | El detalle agrupa los errores por verbo: cada verbo con algún error es un bloque. |
| R3 | En cada bloque se muestra el verbo (su infinitivo), la forma que se dio como pista y, de cada forma con error, lo que escribió el alumno y la respuesta correcta. |
| R4 | De cada forma con error se indica de qué tipo es: incorrecta, otra forma del verbo (p. ej. el pasado en el lugar del participio), parcialmente correcta (p. ej. una forma de dos palabras con solo una) o con un error leve de escritura, sin responder, o aceptada por la IA cuando esté disponible (E09). |
| R5 | Las formas que acertó en un verbo con otros errores se muestran como correctas, para que el verbo se vea completo. |
| R6 | Los verbos en los que ha acertado todo no se detallan. Si no ha cometido ningún error, se le felicita y no se muestra ningún bloque. |
| R7 | Los verbos del detalle se ordenan alfabéticamente por el infinitivo. |
| R8 | El detalle se puede ver en el móvil, la tableta y el ordenador. |
| R9 | Desde el detalle, el alumno puede volver a la ronda o empezar otra prueba si la ronda sigue activa. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El detalle usa la corrección que se acaba de calcular (E07-HU03) y los mismos textos que la corrección de la práctica. |
| RN2 | El detalle solo se ve al terminar la prueba. Una vez que el alumno sale de esa pantalla, no se puede volver a ver (E08). |
| RN3 | Una forma parcialmente correcta o con un error leve de escritura se muestra en el detalle, con su aviso, aunque puntúe algo. |
| RN4 | Una forma en blanco cuenta como error (sin responder) y se muestra con su respuesta correcta. |
| RN5 | La respuesta correcta que se muestra de la traducción es la principal del catálogo. |
| RN6 | El detalle solo lo ve el alumno que hizo la prueba. El profesor consulta solo la nota y el número de pruebas (E08). |

## Criterios de aceptación

### CA1: Detalle tras la nota

- **Dado** que acabo de enviar una prueba
- **Cuando** veo mi nota
- **Entonces** veo debajo, o a continuación, el detalle de mis errores

### CA2: Errores agrupados por verbo

- **Dado** que he fallado el participio de *sing* y el pasado de *go* en una prueba
- **Cuando** veo el detalle
- **Entonces** veo un bloque para *go* y otro para *sing*, cada uno con sus errores

### CA3: Contenido de un bloque

- **Dado** que en *sing* la pista fue el infinitivo y escribí «sang» en el participio
- **Cuando** veo su bloque
- **Entonces** veo que escribí «sang», que la respuesta correcta es «sung» y que he escrito el pasado en lugar del participio

### CA4: Las formas acertadas se ven

- **Dado** que en *go* he acertado el participio y fallado el pasado
- **Cuando** veo el bloque de *go*
- **Entonces** veo el participio como correcto y el pasado como error

### CA5: Verbos sin errores

- **Dado** que en *be* he acertado las tres formas
- **Cuando** veo el detalle
- **Entonces** *be* no aparece en él

### CA6: Prueba sin errores

- **Dado** que no he cometido ningún error
- **Cuando** veo el resultado
- **Entonces** veo la nota 100 y un mensaje de felicitación, sin ningún bloque de errores

### CA7: Error leve de escritura

- **Dado** que escribí «gorw» en lugar de «grow»
- **Cuando** veo el detalle
- **Entonces** veo que es un error leve de escritura, que la forma puntuó la mitad y que la respuesta correcta es «grow»

### CA8: Formas en blanco

- **Dado** que dejé en blanco el pasado de *take*
- **Cuando** veo el detalle
- **Entonces** *take* aparece con el pasado sin responder y su respuesta correcta «took»

### CA9: Orden de los verbos

- **Dado** que he cometido errores en *write*, *go* y *buy*
- **Cuando** veo el detalle
- **Entonces** los veo en el orden *buy*, *go*, *write*

### CA10: No se puede volver a ver

- **Dado** que he visto el detalle de una prueba y he salido de esa pantalla
- **Cuando** busco ese detalle más tarde
- **Entonces** no está disponible

## Fuera de alcance

- Consultar el detalle de pruebas ya hechas, por el alumno o por el profesor.
- Gráficas, estadísticas o evolución de los errores.
- Practicar directamente los verbos fallados.
- La corrección (E05), la nota (E07-HU03) y la corrección con IA (E09).

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué detalle se ve al terminar la prueba? | Responsable de producto | Los errores cometidos, agrupados por verbo (R2). |
| ¿Se puede consultar después? | Responsable de producto | No en esta épica: solo al terminar (RN2). |
| ¿Se muestran los verbos acertados? | Responsable de producto | No, solo los que tienen algún error (R6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra como respuesta correcta (RN5) | Enric Miralles (redacción asistida por IA) |

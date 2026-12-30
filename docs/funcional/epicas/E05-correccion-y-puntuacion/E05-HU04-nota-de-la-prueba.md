# E05-HU04 — Nota de la prueba

| Campo | Valor |
|---|---|
| Épica | [E05 — Corrección y puntuación](epica.md) |
| Estado | Implementada |
| Prioridad | Alta (prioridad 1 del plazo) |
| Perfil | Alumno |
| Validada por | Enric Miralles |

## Historia

**Como** alumno, **quiero** ver al terminar una prueba mi nota en porcentaje, **para** saber cómo voy antes de la
prueba del aula.

## Descripción

Cada forma que hay que completar vale un punto y la nota es el porcentaje de puntos obtenidos sobre el total, de 0 a
100. Los puntos de cada respuesta salen de la corrección (E05-HU01 a E05-HU03, y E05-HU05 y E05-HU06 si están
disponibles, y E09-HU01 si está disponible), así que pueden ser fracciones de punto. La nota es orientativa y no tiene valor académico.

Esta historia solo define cómo se calcula y se muestra la nota. Cómo se hace la prueba, qué verbos entran y dónde se
guarda su resultado se resuelve en E07; la nota máxima de cada ronda, en E08.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Cada respuesta que hay que completar vale como máximo un punto. La forma que se da como pista no cuenta: cada verbo de la prueba suma 3 puntos posibles. |
| R2 | La nota es: puntos obtenidos ÷ puntos posibles × 100. |
| R3 | Las respuestas en blanco cuentan en los puntos posibles y valen 0. |
| R4 | La nota se muestra como un número entero, redondeado al más cercano (las medias, hacia arriba). |
| R5 | Se guarda la nota exacta, sin redondear: es la que cuenta para comparar las pruebas (p. ej. la nota máxima de la ronda, E08) y para volver a corregirlas (E07). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | La nota va de 0 a 100. |
| RN2 | El redondeo se aplica siempre, también cerca de los extremos: una nota exacta de 99,6 se muestra como 100 y una de 0,2, como 0. |
| RN3 | La nota es orientativa y no tiene valor académico. |
| RN4 | Cuando una prueba se vuelve a corregir (E12-HU10 y E07), la nota se calcula con esta misma regla. |

## Criterios de aceptación

### CA1: Todo correcto

- **Dado** una prueba de 3 verbos (9 puntos posibles)
- **Cuando** acierto todas las respuestas
- **Entonces** mi nota es 100

### CA2: Nota con decimales

- **Dado** una prueba de 3 verbos (9 puntos posibles)
- **Cuando** obtengo 8,5 puntos (una forma de dos palabras con solo una de ellas)
- **Entonces** veo la nota 94 (94,44 redondeado)

### CA3: Respuestas en blanco

- **Dado** una prueba de 2 verbos (6 puntos posibles)
- **Cuando** acierto tres respuestas y dejo las otras tres en blanco
- **Entonces** mi nota es 50

### CA4: Casi todo correcto

- **Dado** una prueba de 50 verbos (150 puntos posibles)
- **Cuando** obtengo 149,5 puntos (99,67 %)
- **Entonces** veo la nota 100, aunque no lo he acertado todo

### CA5: Casi nada correcto

- **Dado** una prueba de 50 verbos (150 puntos posibles)
- **Cuando** obtengo medio punto (0,33 %)
- **Entonces** veo la nota 0, aunque he acertado algo

### CA6: Nada correcto

- **Dado** una prueba de 2 verbos
- **Cuando** no acierto ninguna respuesta
- **Entonces** mi nota es 0

## Fuera de alcance

- Qué verbos entran en la prueba y cómo se hace (E07).
- La nota máxima de cada ronda y el historial (E08).
- Ver el detalle de las pruebas ya hechas, respuesta a respuesta.
- Notas con valor académico o con otra escala (sobre 10, letras...).

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se muestra una nota que no es un número entero? | Responsable de producto | Como un entero redondeado; se guarda la nota exacta (R4, R5). |
| ¿Se puede ver 100 sin haberlo acertado todo, o 0 habiendo acertado algo, por el redondeo? | Responsable de producto | Sí: se redondea siempre (RN2). Un 99,6 se muestra como 100 y un 0,2, como 0. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU05) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Referencia corregida a E12-HU10 (RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Validada | Enric Miralles |
| 2026-12-30 | Implementada | Enric Miralles |

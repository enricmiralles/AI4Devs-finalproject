# E05-HU01 — Corregir una forma del verbo

| Campo | Valor |
|---|---|
| Épica | [E05 — Corrección y puntuación](epica.md) |
| Estado | Implementada |
| Prioridad | Alta (prioridad 1 del plazo) |
| Perfil | Alumno |
| Validada por | Enric Miralles (2026-12-30) |

## Historia

**Como** alumno, **quiero** que cada forma del verbo que completo (infinitivo, pasado simple o participio) se corrija al
momento y ver siempre la respuesta correcta, **para** saber si me sé el verbo y aprender el que no me sé.

## Descripción

En la práctica (E06) y en la prueba (E07), de cada verbo se da una forma como pista y el alumno completa las demás.
Esta historia corrige las formas de una sola palabra comparándolas con el catálogo: si la respuesta coincide, es
correcta y vale un punto; si no, vale cero. El criterio es el mismo en la práctica y en la prueba.

Esta historia es la base de la corrección. Las demás la amplían: las formas con dos palabras (E05-HU02), la traducción
(E05-HU03), la nota de la prueba (E05-HU04), los errores leves de escritura (E05-HU05) y los acentos (E05-HU06).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Cada forma que el alumno completa se corrige comparándola con la del catálogo. |
| R2 | Una respuesta igual a la del catálogo es correcta y vale 1 punto. |
| R3 | Al comparar no se tienen en cuenta las mayúsculas ni los espacios del principio y del final, y varios espacios seguidos cuentan como uno. |
| R4 | Una respuesta en blanco vale 0 y consta como sin responder. |
| R5 | Una respuesta distinta de la del catálogo vale 0 y es incorrecta, también si es otra forma del mismo verbo. |
| R6 | *Eliminado: la corrección no devuelve mensajes.* |
| R7 | Siempre se muestra la respuesta correcta, tanto si el alumno ha acertado como si no. |
| R8 | La forma que se da como pista no se corrige ni puntúa. |
| R9 | Los signos de puntuación al final de la respuesta (punto, coma, punto y coma, dos puntos, exclamación e interrogación) no se tienen en cuenta. |
| R10 | Los distintos tipos de apóstrofo (p. ej. «’» y «'») son el mismo. |
| R11 | La corrección de cada respuesta da su estado (correcta, parcialmente correcta, incorrecta o sin responder), sus puntos y la respuesta correcta, sin ningún mensaje que explique el resultado. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El criterio de corrección es el mismo en la práctica y en la prueba ([ADR-N-0002](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)). |
| RN2 | Una forma vale como máximo 1 punto. |
| RN3 | Fuera de las mayúsculas y los espacios de sobra, cualquier diferencia con el catálogo hace que la respuesta no sea correcta, también un acento ([ADR-N-0016](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)). Los errores leves de escritura y los acentos pueden puntuar en parte (E05-HU05 y E05-HU06). |
| RN4 | Si la respuesta coincide con la forma que se pide, es correcta aunque también coincida con otra forma del verbo (p. ej. *cut*, *cut*, *cut*). |
| RN5 | Se corrige con el catálogo tal como está en ese momento. Si el administrador modifica después el verbo, las pruebas ya hechas se vuelven a corregir (E12-HU10 y E07). |

## Criterios de aceptación

### CA1: Respuesta correcta

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «went»
- **Entonces** la forma es correcta, vale 1 punto y veo «went» como respuesta correcta

### CA2: Mayúsculas y espacios de sobra

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «  Went »
- **Entonces** la forma es correcta y vale 1 punto

### CA3: Respuesta incorrecta

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «goed»
- **Entonces** la forma es incorrecta, vale 0 y veo «went» como respuesta correcta

### CA4: Sin respuesta

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** lo dejo en blanco
- **Entonces** la forma consta como sin responder, vale 0 y veo «went» como respuesta correcta

### CA5: Otra forma del mismo verbo

- **Dado** que tengo que completar el participio de *sing*
- **Cuando** respondo «sang»
- **Entonces** la forma es incorrecta, vale 0 y veo «sung» como respuesta correcta

### CA6: Formas iguales en el verbo

- **Dado** que tengo que completar el participio de *cut*, que es igual que su infinitivo y su pasado
- **Cuando** respondo «cut»
- **Entonces** la forma es correcta y vale 1 punto

### CA7: La pista no puntúa

- **Dado** un verbo en el que se me da el infinitivo como pista
- **Cuando** completo el pasado, el participio y la traducción
- **Entonces** solo se corrigen y puntúan esas tres respuestas

### CA8: Mismo criterio en la práctica y en la prueba

- **Dado** que respondo «goed» al pasado de *go* una vez en la práctica y otra en una prueba
- **Cuando** se corrigen
- **Entonces** en las dos la respuesta es incorrecta, vale 0 y veo «went» como respuesta correcta

### CA9: Coincide con varias formas

*Eliminado: la corrección no devuelve mensajes.*

### CA10: Una palabra de otra forma

*Eliminado: la corrección no devuelve mensajes.*

### CA11: Puntuación al final

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «went.»
- **Entonces** la forma es correcta y vale 1 punto

## Fuera de alcance

- Las formas con dos palabras o con dos alternativas (E05-HU02).
- La traducción (E05-HU03).
- Los errores leves de escritura y los acentos (E05-HU05 y E05-HU06).
- La nota de la prueba (E05-HU04).
- Cómo se presentan las preguntas y la corrección en la práctica y en la prueba (E06 y E07).
- Que el profesor ajuste los criterios de corrección.

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se tienen en cuenta las mayúsculas y los espacios de sobra? | Responsable de producto | No (R3). |
| Si el alumno escribe otra forma del mismo verbo, ¿cómo se trata? | Responsable de producto | Vale 0: es una confusión real, no un despiste, aunque se parezca a un error leve de escritura (E05-HU05). |
| ¿La corrección explica el motivo del resultado? | Responsable de producto | No: da el estado, los puntos y la respuesta correcta (R11). |
| ¿Cuenta un punto que el teclado añade al final? | Responsable de producto | No: la puntuación final se ignora (R9). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU05) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Casos límite: otra forma que coincide con varias o con una sola de sus palabras, puntuación final y apóstrofos (R6, R9, R10, CA9 a CA11). Referencia corregida a E12-HU10 (RN5) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | La corrección ya no devuelve mensajes que expliquen el resultado (R4, R5, R6, R11, CA4, CA5; CA9 y CA10 eliminados) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Validada | Enric Miralles |
| 2026-12-30 | Implementada: validada la implementación por el responsable de producto | Enric Miralles |

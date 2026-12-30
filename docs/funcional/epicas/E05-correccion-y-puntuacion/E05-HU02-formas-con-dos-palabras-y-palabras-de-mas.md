# E05-HU02 — Formas con dos palabras y palabras de más

| Campo | Valor |
|---|---|
| Épica | [E05 — Corrección y puntuación](epica.md) |
| Estado | Implementada |
| Prioridad | Alta (prioridad 1 del plazo) |
| Perfil | Alumno |
| Validada por | Enric Miralles |

## Historia

**Como** alumno, **quiero** que en una forma con dos palabras se me puntúe la parte que sé y que se me descuente si
escribo palabras de más, **para** que la nota refleje lo que sé sin premiar que escriba varias respuestas a la vez.

## Descripción

El catálogo indica qué formas tienen dos palabras (E12-HU03):

- **Dos palabras obligatorias:** hay que dar las dos, como el pasado de *be*, *was / were*.
- **Dos alternativas:** vale cualquiera de las dos, como el pasado de *learn*, *learnt / learned*.

Esta historia amplía la corrección de una forma (E05-HU01) con una regla única de proporción: la forma vale la parte de
las palabras que el alumno ha acertado, y las palabras de más reducen esa parte en la misma proporción.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El alumno puede escribir varias palabras en una forma, separadas por espacios, barras o comas, en cualquier orden. Las palabras «o», «or», «y», «i» y «and» sueltas entre ellas también separan y no cuentan como palabras. |
| R2 | En una forma con dos palabras obligatorias, cada palabra acertada vale la mitad del punto. |
| R3 | En una forma con dos alternativas, vale cualquiera de las dos, y dar las dos no resta. Si escribe varias palabras y no son las dos alternativas bien escritas, se puntúa cada palabra escrita (R5). |
| R4 | Si el alumno escribe más palabras de las que pide la forma, se descuenta en la misma proporción. |
| R5 | La puntuación de la forma es: la suma de lo que vale cada palabra acertada (1 si está bien escrita; 1/2 con un error leve, E05-HU05) ÷ el mayor de estos dos números: las palabras que pide la forma o las que ha escrito el alumno. Cada palabra del catálogo se acierta una sola vez. |
| R6 | *Eliminado: la corrección no devuelve mensajes.* |
| R7 | Como respuesta correcta se muestran las dos palabras de la forma, indicando si hay que dar las dos o si vale cualquiera (como en el catálogo, E12-HU03). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Una forma con una sola palabra pide una palabra; una con dos obligatorias, dos; una con dos alternativas, una. |
| RN2 | Una misma palabra escrita dos veces solo cuenta una vez como acertada, pero cuenta dos veces como escrita. |
| RN3 | El orden de las palabras y el separador que use el alumno no cambian la puntuación. |
| RN4 | Ejemplos de la regla (R5): |

| Forma del catálogo | Respuesta del alumno | Puntos |
|---|---|---|
| *was / were* (las dos) | «was were» o «were, was» | 1 |
| *was / were* (las dos) | «was» | 1/2 |
| *was / were* (las dos) | «was was» | 1/2 |
| *was / were* (las dos) | «was were been» | 2/3 |
| *went* | «went goed» | 1/2 |
| *went* | «went gone goed» | 1/3 |
| *learnt / learned* (cualquiera) | «learned» | 1 |
| *learnt / learned* (cualquiera) | «learnt / learned» | 1 |
| *learnt / learned* (cualquiera) | «learnt went» | 1/2 |
| *learnt / learned* (cualquiera) | «learnt or learned» | 1 |
| *learnt / learned* (cualquiera) | «learnt learnd» | 3/4 (con E05-HU05; sin ella, 1/2) |
| *learnt / learned* (cualquiera) | «learnt learned went» | 2/3 |

## Criterios de aceptación

### CA1: Las dos palabras obligatorias

- **Dado** que tengo que completar el pasado de *be* (*was / were*, las dos)
- **Cuando** respondo «were, was»
- **Entonces** la forma es correcta y vale 1 punto

### CA2: Solo una de las dos palabras obligatorias

- **Dado** que tengo que completar el pasado de *be* (*was / were*, las dos)
- **Cuando** respondo «was»
- **Entonces** la forma es parcialmente correcta, vale medio punto y veo «was / were» como respuesta correcta

### CA3: Una alternativa

- **Dado** que tengo que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **Cuando** respondo «learned»
- **Entonces** la forma es correcta y vale 1 punto

### CA4: Las dos alternativas

- **Dado** que tengo que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **Cuando** respondo «learnt / learned»
- **Entonces** la forma es correcta y vale 1 punto

### CA5: Palabras de más en una forma de una palabra

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «went goed»
- **Entonces** la forma es parcialmente correcta, vale medio punto y veo «went» como respuesta correcta

### CA6: Palabras de más en una forma de dos palabras

- **Dado** que tengo que completar el pasado de *be* (*was / were*, las dos)
- **Cuando** respondo «was were been»
- **Entonces** la forma es parcialmente correcta y vale 2/3 de punto

### CA7: Palabra repetida

- **Dado** que tengo que completar el pasado de *be* (*was / were*, las dos)
- **Cuando** respondo «was was»
- **Entonces** la forma es parcialmente correcta y vale medio punto

### CA8: Las alternativas unidas con «o»

- **Dado** que tengo que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **Cuando** respondo «learnt o learned»
- **Entonces** la forma es correcta y vale 1 punto

### CA9: Una alternativa bien y la otra con un error

- **Dado** que tengo que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **Cuando** respondo «learnt learnd»
- **Entonces** la forma es parcialmente correcta y vale 3/4 de punto

### CA10: Las dos alternativas y una palabra de más

- **Dado** que tengo que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **Cuando** respondo «learnt learned went»
- **Entonces** la forma es parcialmente correcta y vale 2/3 de punto

## Fuera de alcance

- Cómo indica el administrador las formas con dos palabras (E12-HU03).
- Formas con más de dos palabras o con más de dos alternativas.
- Los errores leves de escritura en una de las palabras (E05-HU05).

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se puntúan las palabras de más? | Responsable de producto | Con la misma regla de proporción que las que faltan (R5 y RN4). |
| ¿Importa el orden de las dos palabras y cómo se separan? | Responsable de producto | No: cualquier orden, separadas por espacios, barras o comas (R1, RN3). |
| ¿Se puede escribir «learnt o learned», como se muestra la respuesta? | Responsable de producto | Sí: «o» y «or» separan y no cuentan (R1). |
| ¿Se puede escribir «was y were»? | Responsable de producto | Sí: «y», «i» y «and» separan y no cuentan, igual que «o» y «or» (R1). |
| Si una alternativa está bien y la otra mal escrita, ¿cuánto vale? | Responsable de producto | Se puntúa cada palabra escrita: «learnt learnd» vale 3/4 (R3, R5). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU03) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Casos límite: «o» y «or» como separadores, cada palabra escrita puntúa también en las alternativas y avisos combinados (R1, R3, R5, R6, RN4, CA8 a CA10) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | La corrección ya no devuelve mensajes que expliquen el resultado (R6 eliminado, CA2, CA5 a CA7, CA9, CA10) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | «y», «i» y «and» también son separadores (R1) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Historia validada | Enric Miralles |
| 2026-12-30 | Implementada | Enric Miralles |

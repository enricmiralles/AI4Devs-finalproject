# E05-HU03 — Corregir la traducción

| Campo | Valor |
|---|---|
| Épica | [E05 — Corrección y puntuación](epica.md) |
| Estado | Implementada |
| Prioridad | Alta (prioridad 1 del plazo) |
| Perfil | Alumno |
| Validada por | Enric Miralles (2026-12-30) |

## Historia

**Como** alumno, **quiero** que mi traducción se dé por buena si coincide con cualquiera de las del catálogo, en
castellano o en catalán, **para** demostrar que conozco el significado del verbo en el idioma que prefiera.

## Descripción

Cada verbo del catálogo tiene una o varias traducciones, en castellano o en catalán, sin indicar a qué idioma pertenece
cada una (E12-HU02). Lo que se quiere comprobar es que el alumno conoce el significado, así que vale cualquiera de ellas,
sea cual sea el idioma en que usa la plataforma
([ADR-N-0001](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)).

A diferencia de las formas, una traducción puede tener varias palabras (p. ej. «posar-se d'acord»), así que se compara
la respuesta entera y no se aplica la proporción de las palabras de E05-HU02.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | La traducción es correcta si coincide con cualquiera de las del catálogo, en castellano o en catalán, y vale 1 punto. |
| R2 | Al comparar no se tienen en cuenta las mayúsculas ni los espacios del principio y del final, y varios espacios seguidos cuentan como uno, no cuenta la puntuación final y los apóstrofos son equivalentes (como en E05-HU01). |
| R3 | Se compara la respuesta entera con cada traducción. Si el alumno escribe varias traducciones (p. ej. «coger, agafar»), la respuesta no coincide con ninguna y vale 0. |
| R4 | Una respuesta en blanco vale 0 y consta como sin responder. |
| R5 | Una respuesta que no coincide con ninguna traducción vale 0 y es incorrecta. |
| R6 | Si la respuesta es correcta, se muestra como respuesta correcta la traducción del catálogo con la que coincide. Si no lo es, se muestra la traducción principal del catálogo. |
| R7 | El punto volado se puede escribir como un punto: «il.luminar» es igual que «il·luminar». |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | No se indica ni se tiene en cuenta a qué idioma pertenece cada traducción ([ADR-N-0001](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)). |
| RN2 | La corrección distingue los acentos: «reir» no es igual a «reír» ([ADR-N-0016](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)). Un acento que falta o que sobra puede puntuar en parte (E05-HU06). |
| RN3 | El criterio es el mismo en la práctica y en la prueba. |
| RN4 | Una traducción que no está en el catálogo solo se puede dar por buena con la corrección con IA (E09-HU01). |

## Criterios de aceptación

### CA1: Traducción en castellano

- **Dado** el verbo *take*, con las traducciones «coger» y «agafar»
- **Cuando** respondo «coger»
- **Entonces** la traducción es correcta y vale 1 punto

### CA2: Traducción en el otro idioma de la plataforma

- **Dado** que uso la plataforma en castellano y el verbo *take* tiene las traducciones «coger» y «agafar»
- **Cuando** respondo «agafar»
- **Entonces** la traducción es correcta, vale 1 punto y veo «agafar» como respuesta correcta

### CA3: Traducción con varias palabras

- **Dado** el verbo *agree*, con la traducción «posar-se d'acord»
- **Cuando** respondo «Posar-se  d'acord» (con mayúscula y dos espacios)
- **Entonces** la traducción es correcta y vale 1 punto

### CA4: Traducción incorrecta

- **Dado** el verbo *take*, con las traducciones «coger» (la principal) y «agafar»
- **Cuando** respondo «comer»
- **Entonces** la traducción es incorrecta, vale 0 y veo «coger» como respuesta correcta

### CA5: Varias traducciones a la vez

- **Dado** el verbo *take*, con las traducciones «coger» y «agafar»
- **Cuando** respondo «coger, agafar»
- **Entonces** la traducción no se da por correcta y vale 0

### CA6: Sin el acento

- **Dado** el verbo *laugh*, con la traducción «reír»
- **Cuando** respondo «reir»
- **Entonces** la traducción no se da por correcta

### CA7: Sin respuesta

- **Dado** el verbo *take*
- **Cuando** dejo la traducción en blanco
- **Entonces** la traducción consta como sin responder, vale 0 y veo la traducción principal del catálogo

### CA8: Punto volado escrito como punto

- **Dado** el verbo *light*, con la traducción «il·luminar»
- **Cuando** respondo «il.luminar»
- **Entonces** la traducción es correcta y vale 1 punto

### CA9: Apóstrofo del móvil

- **Dado** el verbo *sit*, con la traducción «asseure's»
- **Cuando** respondo «asseure’s»
- **Entonces** la traducción es correcta y vale 1 punto

## Fuera de alcance

- Distinguir las traducciones por idioma.
- Puntuar en parte una traducción con un error leve o un acento de menos o de más (E05-HU05 y E05-HU06).
- Aceptar sinónimos o traducciones que no están en el catálogo (E09-HU01).

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| Si el alumno escribe varias traducciones separadas por comas, ¿cómo se corrige? | Responsable de producto | Se compara la respuesta entera: no coincide con ninguna traducción y vale 0 (R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU02) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (R6, CA4, CA7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Casos límite: puntuación final, apóstrofos y punto volado (R2, R7, CA8, CA9) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | La corrección ya no devuelve mensajes que expliquen el resultado (R4, R5, CA7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Validada | Enric Miralles |
| 2026-12-30 | Implementada: validada la implementación por el responsable de producto | Enric Miralles |

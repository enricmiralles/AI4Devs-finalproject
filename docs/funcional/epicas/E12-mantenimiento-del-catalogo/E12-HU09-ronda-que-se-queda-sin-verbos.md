# E12-HU09 — Ronda que se queda sin verbos

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** ver claramente qué ronda mía se ha quedado sin verbos porque el administrador los ha
desactivado **para** añadirle otros antes de que mis alumnos la necesiten.

## Descripción

Cuando el administrador desactiva un verbo, este se quita de las rondas que todavía no han empezado (E12-HU06). Si una
de esas rondas tenía solo verbos desactivados, se queda sin ninguno. La ronda no se borra ni se avisa al profesor: se
marca como «sin verbos», y mientras siga así los alumnos no pueden practicar ni hacer pruebas en ella. Cuando el
profesor le añade al menos un verbo, la ronda funciona con normalidad.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Una ronda que se queda sin verbos sigue existiendo, con su nombre, fechas y máximo de la prueba. |
| R2 | En la lista de rondas del curso (E04-HU03), la ronda aparece marcada como «sin verbos», además de su situación por fechas. |
| R3 | Mientras no tenga verbos, los alumnos no pueden practicar ni hacer pruebas en ella aunque haya llegado su fecha de inicio. |
| R4 | El profesor le añade verbos como en E04-HU05. Como una ronda sin verbos no tiene pruebas, no se le avisa de ninguna pérdida de datos. |
| R5 | En cuanto la ronda tiene al menos un verbo, deja de estar marcada y, si está activa, se puede practicar y hacer pruebas en ella. |
| R6 | El profesor puede también cambiar sus fechas o borrarla (E04-HU04, E04-HU06). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Una ronda solo se queda sin verbos porque se le quitan verbos desactivados estando sin empezar (E12-HU06), también si vuelve a no empezada al retrasar su inicio. El profesor no puede dejar una ronda sin verbos al editar su lista (E04-HU01, E04-HU05). |
| RN2 | No se avisa al profesor ni a los alumnos de que la ronda se ha quedado sin verbos. El profesor lo ve en la lista de su curso. |
| RN3 | Si el administrador reactiva los verbos, no vuelven a la ronda (E12-HU06). |
| RN4 | Una ronda que ha empezado no se queda sin verbos al desactivarlos: conserva los desactivados (E12-HU06). |
| RN5 | Si una ronda con prácticas o pruebas, a la que se le ha retrasado el inicio, se queda sin verbos, se borran sus prácticas y pruebas (E04-HU04). |

## Criterios de aceptación

### CA1: Ronda sin verbos

- **Dado** una ronda mía que todavía no ha empezado y que tiene un único verbo
- **Cuando** el administrador desactiva ese verbo
- **Entonces** la ronda sigue en mi lista, marcada como «sin verbos»

### CA2: Fecha de inicio con la ronda vacía

- **Dado** una ronda sin verbos
- **Cuando** llega su fecha de inicio
- **Entonces** los alumnos no pueden practicar ni hacer pruebas en ella

### CA3: Añadir verbos

- **Dado** una ronda sin verbos
- **Cuando** le añado un verbo activo
- **Entonces** la ronda deja de estar marcada y, si está activa, los alumnos pueden practicar y hacer pruebas

### CA4: Sin aviso de pérdida

- **Dado** una ronda sin verbos
- **Cuando** le añado verbos
- **Entonces** se guarda sin aviso de borrado de pruebas

### CA5: Ronda con algún verbo

- **Dado** una ronda no empezada con tres verbos
- **Cuando** el administrador desactiva uno
- **Entonces** la ronda conserva dos verbos y no se marca como sin verbos

### CA6: Ronda ya empezada

- **Dado** una ronda activa con un único verbo
- **Cuando** el administrador lo desactiva
- **Entonces** la ronda conserva el verbo y los alumnos pueden seguir practicando y haciendo pruebas

### CA7: Borrar la ronda vacía

- **Dado** una ronda sin verbos
- **Cuando** la borro y confirmo
- **Entonces** desaparece de la lista

### CA8: La ronda vacía no conserva actividad

- **Dado** una ronda con prácticas y pruebas, con el inicio retrasado a un día posterior a hoy y un único verbo
- **Cuando** el administrador desactiva ese verbo
- **Entonces** la ronda queda sin verbos y sin prácticas ni pruebas

## Fuera de alcance

- Avisar al profesor de que sus rondas han perdido verbos.
- Que los verbos desactivados vuelvan a la ronda al reactivarlos.

## Decisiones relacionadas

- [ADR-N-0028: Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos](../../adr-negocio.md#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con una ronda que todavía no ha empezado y se queda sin verbos porque el administrador los ha desactivado? | Responsable de producto | Se conserva y se marca como sin verbos; no admite práctica ni prueba hasta que se le añada alguno (R1 a R5). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E04-HU07 a E12-HU09: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Contemplada la ronda que vuelve a no empezada (RN1, RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Una ronda que se queda sin verbos pierde sus prácticas y pruebas (R4, RN5, CA8) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Enlace actualizado a ADR-N-0028, que sustituye a ADR-N-0027, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |

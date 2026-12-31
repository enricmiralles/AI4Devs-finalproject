# E12-HU06 — Desactivar y reactivar un verbo

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** desactivar un verbo del catálogo, y reactivarlo si hace falta, **para** que no se
use en rondas nuevas sin alterar las rondas que ya han empezado.

## Descripción

Un verbo que ya está en alguna ronda no se puede borrar (E12-HU07): se desactiva. Desactivarlo lo retira del uso futuro
sin cambiar lo que ya ha ocurrido: las rondas que ya han empezado, activas o pasadas, lo conservan, y las que todavía
no han empezado lo pierden
([ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)). Como esto afecta a
rondas que ha preparado un profesor, antes de desactivarlo se le muestra al administrador qué cursos y rondas lo
incluyen.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador puede desactivar un verbo activo y reactivar uno desactivado. |
| R2 | Antes de desactivar un verbo, se muestran los cursos y las rondas que lo incluyen, separadas en dos grupos: las rondas ya empezadas (que lo conservan) y las que todavía no han empezado (de las que se quitará). Si alguna ronda se va a quedar sin verbos y tiene prácticas o pruebas, se avisa de que se borrarán. El administrador confirma o cancela. |
| R3 | Si el verbo no está en ninguna ronda, solo se pide confirmación. |
| R4 | Un verbo desactivado no se puede añadir a ninguna ronda, ni nueva ni ya existente, y no aparece en la consulta del catálogo del profesor (E12-HU08). |
| R5 | Las rondas ya empezadas (activas o pasadas) que incluyen el verbo no cambian: se sigue practicando, entra en la prueba de las rondas activas y se ve en el historial. |
| R6 | Los verbos desactivados se quitan de la lista de las rondas que todavía no han empezado: al desactivarlos y también cuando una ronda ya empezada vuelve a no empezada porque el profesor retrasa su inicio (E04-HU04). |
| R7 | Al reactivar un verbo, vuelve a poder añadirse a las rondas y a aparecer en la consulta del profesor. No vuelve a las rondas de las que se quitó. |
| R8 | En el catálogo del administrador, el verbo desactivado aparece con su situación (E12-HU01). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Una ronda ha empezado cuando ha llegado su fecha de inicio, aunque ya haya terminado. |
| RN2 | No se avisa al profesor de que se ha desactivado un verbo ni de que se ha quitado de sus rondas: lo ve en la ronda. |
| RN3 | Desactivar y reactivar un verbo no cambia ninguna nota ni ningún resultado ya guardado, salvo que una ronda no empezada se quede sin verbos: entonces se borran sus prácticas y pruebas (E12-HU09). |
| RN4 | Solo el administrador desactiva y reactiva verbos. |

## Criterios de aceptación

### CA1: Verbo sin rondas

- **Dado** un verbo activo que no está en ninguna ronda
- **Cuando** lo desactivo y confirmo
- **Entonces** el verbo aparece como desactivado en el catálogo

### CA2: Aviso con los cursos y las rondas

- **Dado** un verbo que está en una ronda activa de un curso y en una ronda todavía no empezada de otra
- **Cuando** pido desactivarlo
- **Entonces** veo los dos cursos y las dos rondas, con la activa entre las que lo conservan y la no empezada entre las que lo perderán, y se me pide confirmación

### CA3: Cancelar

- **Dado** que estoy viendo el aviso antes de desactivar un verbo
- **Cuando** cancelo
- **Entonces** el verbo sigue activo y ninguna ronda cambia

### CA4: Ronda ya empezada

- **Dado** un verbo que está en una ronda activa
- **Cuando** lo desactivo
- **Entonces** el verbo sigue en esa ronda: el alumno lo puede practicar y puede entrar en su prueba

### CA5: Ronda pasada

- **Dado** un verbo que está en una ronda ya terminada del curso activo de un alumno
- **Cuando** lo desactivo
- **Entonces** el alumno sigue viendo el verbo en esa ronda y puede practicarlo

### CA6: Ronda no empezada

- **Dado** un verbo que está en una ronda que todavía no ha empezado
- **Cuando** lo desactivo
- **Entonces** el verbo deja de estar en la lista de verbos de esa ronda

### CA7: No se puede añadir a una ronda

- **Dado** un verbo desactivado
- **Cuando** un profesor prepara una ronda
- **Entonces** no puede añadir ese verbo, y no lo ve al consultar el catálogo

### CA8: Reactivar

- **Dado** un verbo desactivado que se quitó de una ronda no empezada al desactivarlo
- **Cuando** lo reactivo
- **Entonces** el verbo vuelve a estar activo y se puede añadir a las rondas, pero no vuelve por sí solo a la ronda de la que se quitó

### CA9: Ronda que vuelve a no empezada

- **Dado** un verbo desactivado que una ronda ya empezada conserva
- **Cuando** el profesor retrasa el inicio de la ronda a un día posterior a hoy
- **Entonces** el verbo deja de estar en la lista de verbos de esa ronda

### CA10: Aviso del borrado de prácticas y pruebas

- **Dado** una ronda no empezada con prácticas y pruebas, cuyo único verbo voy a desactivar
- **Cuando** pido desactivarlo
- **Entonces** se me avisa de que la ronda se quedará sin verbos y se borrarán sus prácticas y pruebas, y se me pide confirmación

## Fuera de alcance

- Qué pasa con una ronda que todavía no ha empezado y se queda sin verbos al desactivar los suyos (E04).
- Avisar al profesor de los cambios en sus rondas.
- Borrar un verbo (E12-HU07).

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con las rondas que ya incluyen un verbo cuando el administrador lo retira del catálogo? | Responsable de producto | Si está en alguna ronda no se puede borrar, solo desactivar. Las rondas ya empezadas lo conservan sin cambios y las que no han empezado lo pierden (R5, R6). |
| ¿Se avisa al desactivar un verbo que está en rondas? | Responsable de producto | Sí: se muestran al administrador los cursos y las rondas que lo incluyen (R2). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E02-HU06 a E12-HU06: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Los verbos desactivados se quitan también de las rondas que vuelven a no empezadas (R6, CA9) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadida la excepción de la ronda que se queda sin verbos (RN3) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el aviso al administrador del borrado de prácticas y pruebas (R2, CA10) | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | CA5 precisado: se practica en las rondas pasadas del curso activo, no en las de los cursos pasados (E13-HU15) | Enric Miralles (redacción asistida por IA) |

# E12-HU07 — Borrar un verbo que no se ha usado

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** borrar un verbo que no está en ninguna ronda **para** quitar del catálogo los verbos
que sobran o que se dieron de alta por error.

## Descripción

Borrar un verbo lo elimina del catálogo para siempre. Para no alterar nunca una ronda, solo se puede borrar un verbo
que no está en ninguna; si lo está, aunque sea en una ronda pasada de un curso finalizado, solo se puede desactivar
(E12-HU06) ([ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)).
Esto vale también para los verbos del catálogo precargado (E02-HU09).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador puede borrar un verbo, activo o desactivado, que no está en ninguna ronda. |
| R2 | Antes de borrarlo se pide confirmación, indicando que el borrado es definitivo. |
| R3 | Si el verbo está en alguna ronda, no se borra: se muestra un mensaje que indica que solo se puede desactivar. |
| R4 | Un verbo borrado desaparece del catálogo y su infinitivo queda libre para dar de alta otro verbo. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Se tienen en cuenta todas las rondas de todos los cursos: activas, pasadas y todavía no empezadas, también las de los cursos finalizados. |
| RN2 | El borrado no se puede deshacer. |
| RN3 | Solo el administrador borra verbos. |

## Criterios de aceptación

### CA1: Borrar un verbo sin uso

- **Dado** un verbo que no está en ninguna ronda
- **Cuando** lo borro y confirmo
- **Entonces** el verbo desaparece del catálogo

### CA2: Cancelar

- **Dado** que se me pide confirmar el borrado de un verbo
- **Cuando** cancelo
- **Entonces** el verbo sigue en el catálogo

### CA3: Verbo en una ronda no empezada

- **Dado** un verbo que solo está en una ronda que todavía no ha empezado
- **Cuando** intento borrarlo
- **Entonces** veo un mensaje que indica que está en uso y que solo se puede desactivar, y el verbo no se borra

### CA4: Verbo en un curso finalizado

- **Dado** un verbo que solo estuvo en una ronda pasada de un curso finalizado
- **Cuando** intento borrarlo
- **Entonces** veo un mensaje que indica que está en uso y que solo se puede desactivar, y el verbo no se borra

### CA5: Reutilizar el infinitivo

- **Dado** que he borrado el verbo *swim*
- **Cuando** doy de alta un verbo nuevo con el infinitivo *swim*
- **Entonces** el alta se hace sin problemas

## Fuera de alcance

- Borrar un verbo que está en alguna ronda (se desactiva, E12-HU06).
- Recuperar un verbo borrado: hay que darlo de alta de nuevo.
- Borrar varios verbos a la vez.

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede borrar un verbo que solo ha estado en rondas pasadas? | Responsable de producto | No: solo si no está en ninguna ronda; si no, se desactiva (RN1). Así las rondas pasadas nunca cambian. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E02-HU07 a E12-HU07: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |

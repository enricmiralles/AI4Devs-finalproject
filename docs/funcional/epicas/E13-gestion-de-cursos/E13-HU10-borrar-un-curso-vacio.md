# E13-HU10 — Borrar un curso sin uso

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Baja |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** borrar un curso que he creado por error y no he llegado a usar **para** que no aparezca
en mi lista.

## Descripción

Un curso que nunca ha tenido alumnos y no tiene rondas no contiene nada que conservar, así que se puede borrar. Un curso que
ya se ha usado no se borra: se finaliza (E13-HU08), para no perder lo que hicieron sus alumnos.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor borra un curso suyo que nunca ha tenido alumnos (ni actuales ni dados de baja) y no tiene rondas, tras confirmarlo. Las rondas que haya tenido y se hayan borrado (E04-HU06) no cuentan. |
| R2 | El curso desaparece de su lista y su nombre queda libre para otro curso. |
| R3 | Si el curso ha tenido alumnos o tiene rondas, no se ofrece borrarlo. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Un curso borrado no se puede recuperar. |
| RN2 | Se puede borrar un curso sin uso tanto activo como finalizado. |

## Criterios de aceptación

### CA1: Borrar un curso sin uso

- **Dado** un curso mío que nunca ha tenido alumnos y no tiene rondas
- **Cuando** lo borro y confirmo
- **Entonces** el curso desaparece de mi lista

### CA2: Curso con alumnos

- **Dado** un curso mío con un alumno, aunque esté dado de baja
- **Cuando** busco la opción de borrarlo
- **Entonces** no lo tengo disponible; solo puedo finalizarlo

### CA3: Curso con rondas

- **Dado** un curso mío sin alumnos pero con una ronda
- **Cuando** busco la opción de borrarlo
- **Entonces** no lo tengo disponible

### CA4: Cancelar

- **Dado** que estoy borrando un curso sin uso
- **Cuando** cancelo
- **Entonces** el curso sigue en mi lista

### CA5: Curso con las rondas borradas

- **Dado** un curso mío que nunca ha tenido alumnos y cuyas rondas he borrado todas
- **Cuando** busco la opción de borrarlo
- **Entonces** la tengo disponible

## Fuera de alcance

- Borrar un curso que ha tenido alumnos o que tiene rondas.

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede borrar un curso? | Responsable de producto | Solo si nunca ha tenido alumnos y no tiene rondas (R1, R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU10 a E13-HU10: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Las rondas borradas no impiden borrar el curso (R1, R3, CA5) | Enric Miralles (redacción asistida por IA) |

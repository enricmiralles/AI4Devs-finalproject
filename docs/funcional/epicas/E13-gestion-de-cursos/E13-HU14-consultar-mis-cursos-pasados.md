# E13-HU14 — Consultar mis cursos pasados

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** ver los cursos en los que he estado antes **para** poder repasar los verbos de cursos
anteriores.

## Descripción

El alumno conserva sus cursos pasados: los que el profesor ha finalizado (E13-HU08) y aquellos de los que le han dado de
baja (E13-HU05). Esta historia es la lista de esos cursos, el historial del alumno. Desde cada uno se abren sus rondas
(E13-HU15). Es también lo que ve quien no tiene curso activo (E13-HU16).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El alumno ve la lista de sus cursos pasados, con el nombre de cada uno. |
| R2 | Entran en la lista los cursos finalizados en los que está o estuvo, y aquellos de los que lo dieron de baja aunque sigan activos para los demás. |
| R3 | La lista está ordenada del curso más reciente al más antiguo, según la fecha de inicio de su ronda más reciente; los cursos sin rondas empezadas van al final, ordenados por nombre. |
| R4 | De cada curso se indica por qué es pasado: «finalizado» o «baja». |
| R5 | Desde cada curso, el alumno abre sus rondas (E13-HU15). |
| R6 | Si el alumno no tiene ningún curso pasado, se le indica que todavía no tiene historial. |
| R7 | El curso activo del alumno no aparece en esta lista: es al que llega al entrar (E04-HU09). |
| R8 | La lista se puede consultar desde el menú en cualquier momento, tenga o no curso activo. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El alumno solo ve sus propios cursos. No ve a los demás alumnos ni al profesor de un curso pasado. |
| RN2 | Un curso finalizado que el profesor reabre (E13-HU09) deja de ser pasado para sus alumnos: vuelve a ser su curso activo si no tienen otro. |
| RN3 | Si a un alumno dado de baja lo vuelven a añadir al curso (E13-HU03), el curso deja de ser pasado para él. |
| RN4 | Un curso en el que el alumno ha estado dado de baja y luego de alta aparece una sola vez. |

## Criterios de aceptación

### CA1: Lista de cursos pasados

- **Dado** un alumno que estuvo en dos cursos ya finalizados y está en un tercero activo
- **Cuando** consulta sus cursos pasados
- **Entonces** ve los dos finalizados y no ve el activo

### CA2: Curso del que me han dado de baja

- **Dado** un alumno al que han dado de baja de un curso que sigue activo para los demás
- **Cuando** consulta sus cursos pasados
- **Entonces** ve ese curso, marcado como «baja»

### CA3: Orden

- **Dado** un alumno con un curso pasado del año anterior y otro de hace dos años
- **Cuando** consulta sus cursos pasados
- **Entonces** ve primero el del año anterior

### CA4: Sin historial

- **Dado** un alumno que solo ha estado en su curso activo
- **Cuando** consulta sus cursos pasados
- **Entonces** se le indica que todavía no tiene historial

### CA5: Reabrir un curso

- **Dado** un curso finalizado que el profesor reabre
- **Cuando** un alumno que no tiene otro curso activo entra en la plataforma
- **Entonces** ese curso es su curso activo y ya no aparece entre los pasados

### CA6: Alta de nuevo

- **Dado** un alumno dado de baja de un curso al que su profesor vuelve a añadir
- **Cuando** consulta sus cursos pasados
- **Entonces** ese curso no aparece, porque vuelve a ser su curso activo

### CA7: Solo mis cursos

- **Dado** un alumno
- **Cuando** consulta sus cursos pasados
- **Entonces** no ve ningún curso en el que no haya estado

## Fuera de alcance

- Las rondas de cada curso pasado y los resultados en ellas (E13-HU15).
- Finalizar, reabrir y dar de baja (E03).
- Ver quién es el profesor o los compañeros de un curso pasado.

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué ve el alumno sin curso activo? | Responsable de producto | Sus cursos pasados, con un mensaje (E13-HU16). |
| ¿Se muestra el profesor o el año escolar de cada curso? | Responsable de producto | Pendiente: de un curso solo se guarda su nombre (E13-HU01), así que solo se muestra el nombre. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E08-HU03 a E13-HU14: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Referencias actualizadas: E08-HU01 es ahora E13-HU16, y la entrada al curso activo es de E04-HU09 | Enric Miralles (redacción asistida por IA) |

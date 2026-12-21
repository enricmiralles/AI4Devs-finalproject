# E03-HU14 — Curso de pruebas precargado

| Campo | Valor |
|---|---|
| Épica | [E03 — Cursos](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** que la plataforma traiga ya un curso de pruebas con sus alumnos **para** preparar rondas
y que los alumnos practiquen y hagan pruebas sin esperar a la gestión de cursos.

## Descripción

En una primera fase no hay gestión de cursos: la plataforma trae un único curso de pruebas, con un conjunto de alumnos
de pruebas, creados por la propia versión de la plataforma. Su profesor es la cuenta administradora inicial. Con ese
curso trabajan las rondas (E04), la práctica (E06), la prueba (E07) y el seguimiento (E08). La gestión de cursos desde
la plataforma llega con E13, después de E12
([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)).
Por eso esta historia se comprueba a través de esas épicas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Una instalación nueva trae un curso de pruebas, activo, con un conjunto de alumnos de pruebas, sin que nadie haga nada. |
| R2 | El profesor del curso de pruebas es la cuenta administradora inicial, que recibe también el perfil de profesor. |
| R3 | Los alumnos de pruebas son cuentas que trae la propia versión de la plataforma. No tienen ningún perfil: son alumnos porque están en el curso de pruebas, que es su curso activo. |
| R4 | El profesor entra en el curso de pruebas para preparar sus rondas (E04) y ver los resultados de sus alumnos (E08). Los alumnos de pruebas entran directamente en él (E08-HU01). |
| R5 | Hasta E13 no hay ninguna gestión de cursos desde la plataforma: no se pueden crear, cambiar, finalizar, reabrir ni borrar cursos, ni añadir, dar de baja o gestionar alumnos en ellos. No se ofrece ninguna de esas acciones. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Las cuentas de los alumnos de pruebas son cuentas locales como cualquier otra: el administrador las gestiona desde la gestión de cuentas (E01). |
| RN2 | El curso de pruebas sigue las reglas de los cursos: el alumno solo está en un curso activo y el profesor solo ve los datos de sus alumnos ([ADR-N-0017](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)). |

## Criterios de aceptación

### CA1: Instalación nueva

- **Dado** una instalación nueva de la plataforma
- **Cuando** la cuenta administradora inicial entra
- **Entonces** tiene el perfil de profesor y puede preparar rondas en el curso de pruebas (E04-HU01)

### CA2: Un alumno de pruebas entra

- **Dado** una instalación nueva
- **Cuando** un alumno de pruebas entra en la plataforma
- **Entonces** va directamente al curso de pruebas (E08-HU01)

### CA3: Sin gestión de cursos

- **Dado** que soy el profesor del curso de pruebas
- **Cuando** busco cómo crear un curso o añadir un alumno
- **Entonces** no se me ofrece ninguna de esas acciones

## Fuera de alcance

- Crear, cambiar, finalizar, reabrir, borrar y pasar cursos, y añadir, dar de baja o gestionar a sus alumnos (E13).
- Cursos pasados del alumno (E13-HU14 y E13-HU15).
- Varios cursos o varios profesores.

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)
- [ADR-N-0026: La gestión de cursos se aplaza: primera fase con un curso de pruebas](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cómo se llama el curso de pruebas, cuántos alumnos de pruebas trae, con qué datos y cómo reciben su contraseña? | Responsable de producto | |
| ¿El alumno del piloto (PRD, riesgos) usa una de las cuentas de pruebas? | Responsable de producto | |
| Hasta E13 nada impide quitar el perfil de profesor a la cuenta administradora (E01-HU09), y el curso de pruebas se quedaría sin profesor. ¿Se acepta? | Responsable de producto | |
| ¿Qué pasa con el curso y los alumnos de pruebas al llegar E13 (se conservan como un curso más o se retiran)? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-21 | Creación: primera fase con un curso de pruebas ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)) | Enric Miralles (redacción asistida por IA) |

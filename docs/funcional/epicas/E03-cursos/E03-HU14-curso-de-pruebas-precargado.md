# E03-HU14 — Curso de pruebas precargado

| Campo | Valor |
|---|---|
| Épica | [E03 — Cursos](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | Enric Miralles (2026-12-24) |

## Historia

**Como** profesor, **quiero** que la plataforma traiga ya un curso de pruebas con sus alumnos **para** preparar
rondas y que los alumnos practiquen y hagan pruebas sin esperar a la gestión de cursos.

## Descripción

En una primera fase no hay gestión de cursos: la plataforma trae un único curso de pruebas, creado por la propia
versión de la plataforma. Su profesor es la cuenta administradora inicial, que está también como alumna, y los demás
alumnos de pruebas son los que se definen en la configuración de cada instalación. Con ese curso trabajan las rondas (E04), la práctica (E06), la prueba (E07) y el seguimiento (E08). La gestión de cursos desde
la plataforma llega con E13, después de E12
([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)).
Por eso esta historia se comprueba a través de esas épicas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Una instalación nueva trae un curso de pruebas, activo, llamado «Curso de pruebas», con varios alumnos: la cuenta administradora inicial (R2) y los alumnos de pruebas definidos en la configuración de la instalación (R6), sin que nadie haga nada más. |
| R2 | El profesor del curso de pruebas es la cuenta administradora inicial, que recibe también el perfil de profesor. Es además alumna del curso, para poder practicar y hacer pruebas. |
| R3 | Los alumnos de pruebas de la configuración son cuentas que crea la propia versión de la plataforma, sin ningún perfil: son alumnos porque están en el curso de pruebas, que es su curso activo. |
| R4 | El profesor entra en el curso de pruebas para preparar sus rondas (E04) y ver los resultados de sus alumnos (E08). Los alumnos de pruebas entran directamente en él (E04-HU09); la cuenta administradora entra en él como profesora desde «Mis cursos» (E04-HU09). |
| R5 | Hasta E13 no hay ninguna gestión de cursos desde la plataforma: no se pueden crear, cambiar, finalizar, reabrir ni borrar cursos, ni añadir, dar de baja o gestionar alumnos en ellos. No se ofrece ninguna de esas acciones. |
| R6 | La configuración de cada instalación tiene la lista de alumnos de pruebas, con uno o más. De cada uno se indican el usuario (correo), la contraseña y el nombre y, si se quiere, los apellidos. El alumno entra con ese usuario y esa contraseña. |
| R7 | Si después se añade un alumno a la lista, se crea su cuenta y se añade al curso de pruebas al reiniciar la plataforma. Los que ya están en el curso no se modifican ni se quitan, aunque cambien o desaparezcan de la lista. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Las cuentas de los alumnos de pruebas son cuentas locales como cualquier otra: el administrador las gestiona desde la gestión de cuentas (E01). |
| RN2 | El curso de pruebas sigue las reglas de los cursos: el alumno solo está en un curso activo y el profesor solo ve los datos de sus alumnos ([ADR-N-0017](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)). |
| RN3 | Se puede quitar el perfil de profesor a la cuenta administradora inicial (E01-HU09), aunque el curso de pruebas se quede sin un profesor que pueda usarlo. La plataforma no se lo devuelve sola: se lo puede volver a dar un administrador. |
| RN4 | Al llegar E13, el curso y los alumnos de pruebas se conservan como un curso y unas cuentas más. |

## Criterios de aceptación

### CA1: Instalación nueva

- **Dado** una instalación nueva de la plataforma
- **Cuando** la cuenta administradora inicial entra
- **Entonces** tiene el perfil de profesor y puede preparar rondas en el curso de pruebas (E04-HU01), del que es también alumna

### CA2: Un alumno de pruebas entra

- **Dado** una instalación nueva con dos alumnos de pruebas en la configuración
- **Cuando** cualquiera de ellos entra en la plataforma con su usuario y su contraseña de la configuración
- **Entonces** va directamente al curso de pruebas (E04-HU09)

### CA3: Sin gestión de cursos

- **Dado** que soy el profesor del curso de pruebas
- **Cuando** busco cómo crear un curso o añadir un alumno
- **Entonces** no se me ofrece ninguna de esas acciones

### CA4: Añadir un alumno a la configuración

- **Dado** una instalación con el curso de pruebas ya creado
- **Cuando** se añade un alumno a la lista de la configuración y se reinicia la plataforma
- **Entonces** el alumno nuevo puede entrar y está en el curso, y los demás siguen igual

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
| ¿Cómo se llama el curso de pruebas, cuántos alumnos de pruebas trae, con qué datos y cómo reciben su contraseña? | Responsable de producto | Un único curso, «Curso de pruebas», con la cuenta administradora inicial como profesora y alumna y los alumnos que se definan en la configuración, con su usuario y su contraseña (R1, R2, R6, R7). |
| ¿El alumno del piloto (PRD, riesgos) usa una de las cuentas de pruebas? | Responsable de producto | |
| Hasta E13 nada impide quitar el perfil de profesor a la cuenta administradora (E01-HU09), y el curso de pruebas se quedaría sin profesor. ¿Se acepta? | Responsable de producto | Sí (RN3). |
| ¿Qué pasa con el curso y los alumnos de pruebas al llegar E13 (se conservan como un curso más o se retiran)? | Responsable de producto | Se conservan (RN4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-21 | Creación: primera fase con un curso de pruebas ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)) | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Validada por el responsable de producto. Resueltas las dudas: un único alumno de pruebas, con el usuario y la contraseña en la configuración (R1, R3, R6), se puede quitar el perfil de profesor a la cuenta administradora (RN3) y el curso se conserva al llegar E13 (RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Cambio de criterio del responsable de producto: varios alumnos de pruebas en lugar de uno. La cuenta administradora inicial es profesora y alumna, y los demás se definen en una lista de la configuración, que se puede ampliar (R1 a R4, R6, R7, RN1, RN4, CA1, CA2, CA4). La historia sigue Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Implementada. CA1 y CA2 se terminan de comprobar en pantalla con E04-HU01 y E08-HU01 | Enric Miralles (redacción asistida por IA) |
| 2026-12-28 | La cuenta administradora entra en el curso desde «Mis cursos» (R4), por E04-HU09. La historia sigue Implementada | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Referencia actualizada a E04-HU09, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |

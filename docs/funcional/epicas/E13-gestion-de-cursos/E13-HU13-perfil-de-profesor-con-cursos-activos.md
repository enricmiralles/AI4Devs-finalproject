# E13-HU13 — No quitar el perfil de profesor a quien tiene cursos activos

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** que no se pueda quitar el perfil de profesor a quien todavía tiene cursos activos
**para** que ningún alumno se quede en un curso sin profesor.

## Descripción

E01-HU09 permite quitar el perfil de profesor sin más comprobaciones y deja para esta épica la de los cursos activos
(E01-HU09 RN1 y RN2). Antes de quitar el perfil, sus cursos activos se tienen que finalizar (E13-HU08) o pasar a otro
profesor (E13-HU12). Los cursos finalizados se conservan.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Si la cuenta tiene algún curso activo, no se le puede quitar el perfil de profesor: el administrador ve un mensaje con la lista de esos cursos y el perfil no cambia. |
| R2 | Si solo tiene cursos finalizados, el perfil se quita como indica E01-HU09. Sus cursos finalizados se conservan con sus alumnos y sus resultados. |
| R3 | La persona deja de ver sus cursos finalizados mientras no tenga el perfil de profesor. Si se le vuelve a dar (E01-HU09), los recupera. |
| R4 | El administrador puede pasar a otro profesor los cursos finalizados de quien ya no es profesor (E13-HU12), y sigue viéndolos en la consulta de todos los cursos (E13-HU11). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | La regla se aplica también cuando un administrador se quita a sí mismo el perfil de profesor (E01-HU09 RN4). |
| RN2 | Desactivar la cuenta de un profesor con cursos activos sí se permite (E01-HU13): sus cursos siguen activos y el administrador puede pasarlos a otro profesor. |

## Criterios de aceptación

### CA1: Profesor con cursos activos

- **Dado** un profesor con un curso activo
- **Cuando** intento quitarle el perfil de profesor
- **Entonces** veo un mensaje con el nombre de ese curso y el perfil no cambia

### CA2: Profesor solo con cursos finalizados

- **Dado** un profesor cuyos cursos están todos finalizados
- **Cuando** le quito el perfil de profesor
- **Entonces** el perfil se quita y sus cursos finalizados siguen apareciendo en la consulta de todos los cursos

### CA3: Después de pasar sus cursos

- **Dado** un profesor cuyo único curso activo he pasado a otro profesor
- **Cuando** le quito el perfil de profesor
- **Entonces** el perfil se quita

### CA4: Recuperar el perfil

- **Dado** una persona a la que se quitó el perfil de profesor cuando tenía cursos finalizados
- **Cuando** se le vuelve a dar el perfil
- **Entonces** vuelve a ver esos cursos finalizados en su lista

### CA5: Administrador que se quita el perfil de profesor

- **Dado** que soy administrador y profesor, con un curso activo
- **Cuando** intento quitarme el perfil de profesor
- **Entonces** veo el mensaje con mi curso activo y sigo siendo profesor

## Fuera de alcance

- Pasar o finalizar automáticamente los cursos activos al quitar el perfil.

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué pasa con los cursos de un profesor al que se le quita el perfil? | Responsable de producto | No se le puede quitar si tiene cursos activos; los finalizados se conservan y el administrador puede pasarlos a otro profesor (R1 a R4). |
| ¿Se puede desactivar la cuenta de un profesor que tiene cursos activos? | Responsable de producto | Sí (E01-HU13); sus cursos siguen activos y después el administrador los pasa a otro profesor (RN2). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Duda resuelta: se puede desactivar la cuenta de un profesor con cursos activos (RN2; ADR-N-0017) | Enric Miralles (redacción asistida por IA) |
| 2026-12-13 | R3: volver a dar el perfil de profesor a una cuenta existente es de E01-HU09 (antes E01-HU08) | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU13 a E13-HU13: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |

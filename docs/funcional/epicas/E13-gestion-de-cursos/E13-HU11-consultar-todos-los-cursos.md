# E13-HU11 — Consultar todos los cursos

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** consultar todos los cursos de la plataforma, con su profesor y sus alumnos,
**para** saber cómo están organizados los alumnos y poder resolver los casos que un profesor no puede resolver solo.

## Descripción

Cada profesor solo ve sus cursos (E13-HU01). El administrador necesita una vista de conjunto, por ejemplo para saber en
qué curso está un alumno, para pasar los cursos de un profesor que se va a otro (E13-HU12) o antes de quitarle el
perfil de profesor (E13-HU13). Es una consulta: el administrador no gestiona los alumnos ni las rondas de los cursos de
los demás.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador ve la lista de todos los cursos, con el nombre, el profesor que lo lleva, su situación (activo o finalizado) y el número de alumnos. |
| R2 | La lista se puede filtrar por situación y por profesor, y buscar por el nombre del curso. La búsqueda no distingue mayúsculas de minúsculas ni palabras con o sin acento. |
| R3 | El administrador puede abrir cualquier curso y ver sus alumnos, con los mismos datos que ve el profesor (E13-HU04), en solo lectura. |
| R4 | Por defecto, la lista muestra los cursos activos. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Desde esta consulta, el administrador no añade ni da de baja alumnos, ni finaliza, reabre o borra cursos. Solo puede pasar un curso a otro profesor (E13-HU12). |
| RN2 | Si el administrador también es profesor, gestiona sus propios cursos como cualquier profesor (E13-HU01). |

## Criterios de aceptación

### CA1: Todos los cursos

- **Dado** que hay cursos de dos profesores distintos
- **Cuando** abro la consulta de cursos como administrador
- **Entonces** veo los cursos activos de los dos, cada uno con su profesor y su número de alumnos

### CA2: Filtrar por profesor

- **Dado** que hay cursos de varios profesores
- **Cuando** filtro por un profesor
- **Entonces** solo veo los cursos de ese profesor

### CA3: Cursos finalizados

- **Dado** que hay cursos activos y finalizados
- **Cuando** filtro por los finalizados
- **Entonces** solo veo los finalizados

### CA4: Buscar por nombre

- **Dado** un curso llamado «3.º ESO Árbol»
- **Cuando** busco «arbol»
- **Entonces** el curso aparece en la lista

### CA5: Alumnos de un curso

- **Dado** un curso de otro profesor
- **Cuando** lo abro
- **Entonces** veo sus alumnos con sus datos y su situación, sin opciones para añadirlos, darlos de baja ni gestionar el curso

### CA6: Sin perfil de administrador

- **Dado** que soy profesor y no administrador
- **Cuando** entro en la plataforma
- **Entonces** no tengo la consulta de todos los cursos

## Fuera de alcance

- Que el administrador cree cursos para otros profesores o gestione sus alumnos y sus rondas.
- Ver los resultados de los alumnos de todos los cursos (E08).

## Decisiones relacionadas

- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué papel tiene el administrador en los cursos de los profesores? | Responsable de producto | Las consulta todas y puede pasar un curso a otro profesor (R1, RN1, E13-HU12). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU11 a E13-HU11: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |

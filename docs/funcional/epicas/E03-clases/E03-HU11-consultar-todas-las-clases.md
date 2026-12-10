# E03-HU11 — Consultar todas las clases

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** consultar todas las clases de la plataforma, con su profesor y sus alumnos,
**para** saber cómo están organizados los alumnos y poder resolver los casos que un profesor no puede resolver solo.

## Descripción

Cada profesor solo ve sus clases (E03-HU01). El administrador necesita una vista de conjunto, por ejemplo para saber en
qué clase está un alumno, para pasar las clases de un profesor que se va a otro (E03-HU12) o antes de quitarle el
perfil de profesor (E03-HU13). Es una consulta: el administrador no gestiona los alumnos ni las rondas de las clases de
los demás.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El administrador ve la lista de todas las clases, con el nombre, el profesor que la lleva, su situación (activa o finalizada) y el número de alumnos. |
| R2 | La lista se puede filtrar por situación y por profesor, y buscar por el nombre de la clase. La búsqueda no distingue mayúsculas de minúsculas ni palabras con o sin acento. |
| R3 | El administrador puede abrir cualquier clase y ver sus alumnos, con los mismos datos que ve el profesor (E03-HU04), en solo lectura. |
| R4 | Por defecto, la lista muestra las clases activas. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Desde esta consulta, el administrador no añade ni da de baja alumnos, ni finaliza, reabre o borra clases. Solo puede pasar una clase a otro profesor (E03-HU12). |
| RN2 | Si el administrador también es profesor, gestiona sus propias clases como cualquier profesor (E03-HU01). |

## Criterios de aceptación

### CA1: Todas las clases

- **Dado** que hay clases de dos profesores distintos
- **Cuando** abro la consulta de clases como administrador
- **Entonces** veo las clases activas de los dos, cada una con su profesor y su número de alumnos

### CA2: Filtrar por profesor

- **Dado** que hay clases de varios profesores
- **Cuando** filtro por un profesor
- **Entonces** solo veo las clases de ese profesor

### CA3: Clases finalizadas

- **Dado** que hay clases activas y finalizadas
- **Cuando** filtro por las finalizadas
- **Entonces** solo veo las finalizadas

### CA4: Buscar por nombre

- **Dado** una clase llamada «3.º ESO Árbol»
- **Cuando** busco «arbol»
- **Entonces** la clase aparece en la lista

### CA5: Alumnos de una clase

- **Dado** una clase de otro profesor
- **Cuando** la abro
- **Entonces** veo sus alumnos con sus datos y su situación, sin opciones para añadirlos, darlos de baja ni gestionar la clase

### CA6: Sin perfil de administrador

- **Dado** que soy profesor y no administrador
- **Cuando** entro en la plataforma
- **Entonces** no tengo la consulta de todas las clases

## Fuera de alcance

- Que el administrador cree clases para otros profesores o gestione sus alumnos y sus rondas.
- Ver los resultados de los alumnos de todas las clases (E08).

## Decisiones relacionadas

- [ADR-N-0015: Varios administradores](../../adr-negocio.md#adr-n-0015-varios-administradores)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué papel tiene el administrador en las clases de los profesores? | Responsable de producto | Las consulta todas y puede pasar una clase a otro profesor (R1, RN1, E03-HU12). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |

# E08-HU05 — Ver los resultados de los alumnos en una ronda

| Campo | Valor |
|---|---|
| Épica | [E08 — Seguimiento e historial](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** ver, en una ronda de mi curso, las prácticas, las pruebas y la nota máxima de cada alumno
**para** saber si se está usando la herramienta y quién necesita un empujón.

## Descripción

Es la respuesta al problema de partida: el profesor no sabe cuánto se practica en casa. Al abrir una ronda de su curso
(E04-HU03), además de la lista de sus verbos, ve una tabla con una fila por alumno y, en cada una, el número de prácticas, el número de pruebas y la nota
máxima. Los alumnos dados de baja del curso se ocultan por defecto; el profesor puede mostrarlos. Solo ve estos datos
de uso: no las respuestas ni el detalle de las pruebas, porque los alumnos son menores de edad. Los resultados de cada
alumno en todas las rondas están en E08-HU06.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al abrir una ronda de un curso suyo, activo o finalizado, el profesor ve la lista de los alumnos del curso con su nombre y apellidos. |
| R2 | De cada alumno se muestra el número de prácticas, el número de pruebas enviadas y la nota máxima en esa ronda, con las reglas de E08-HU02 (nota entera, «sin pruebas» si no ha hecho ninguna). |
| R3 | La lista está ordenada por apellidos y nombre. |
| R4 | Los alumnos dados de baja del curso no aparecen por defecto. El profesor puede mostrarlos, y entonces aparecen marcados como baja. |
| R5 | Se muestra el total de alumnos de la lista y cuántos de ellos han practicado alguna vez en la ronda. |
| R6 | Si el curso no tiene alumnos, se le indica. |
| R7 | En una ronda que todavía no ha empezado, cada alumno aparece con la actividad que tenga: 0 prácticas, 0 pruebas y «sin pruebas», salvo que la conserve porque se ha retrasado el inicio de la ronda (E04-HU04). |
| R8 | En un curso finalizado, los resultados se ven en solo lectura. |
| R9 | Se ve bien en el móvil, la tableta y el ordenador, y en castellano y en catalán. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El profesor solo ve los resultados de los alumnos de sus propios cursos. El administrador no tiene esta consulta (ver «Fuera de alcance»). |
| RN2 | El profesor solo ve el número de prácticas, el de pruebas y la nota máxima: no ve las respuestas de las prácticas (que no se guardan, E06-HU03 RN2) ni las de las pruebas ni su detalle. |
| RN3 | Los resultados de un alumno dado de baja son los que consiguió mientras estuvo en el curso: se conservan (E13-HU05). Si lo vuelven a añadir, reaparece con ellos. |
| RN4 | Los resultados de cada alumno son los de esta ronda: practicar o hacer pruebas en otra no los modifica. |
| RN5 | Los resultados se muestran como están en el momento de consultar. Una prueba borrada por un cambio de verbos (E04-HU05) deja de contar y una nota recalculada (E12-HU10) se muestra ya recalculada. |
| RN6 | Todas las notas son orientativas y no tienen valor académico. |

## Criterios de aceptación

### CA1: Resultados de la ronda

- **Dado** una ronda de mi curso con tres alumnos que han practicado y hecho pruebas
- **Cuando** la abro
- **Entonces** veo una fila por alumno con su número de prácticas, de pruebas y su nota máxima

### CA2: Alumno que no usa la herramienta

- **Dado** un alumno de mi curso que no ha hecho nada en la ronda
- **Cuando** abro la ronda
- **Entonces** aparece con 0 prácticas, 0 pruebas y «sin pruebas»

### CA3: Resumen de uso

- **Dado** una ronda de un curso de 10 alumnos de los que 7 han practicado
- **Cuando** la abro
- **Entonces** veo que 7 de 10 alumnos han practicado

### CA4: Alumnos dados de baja ocultos

- **Dado** un curso con un alumno dado de baja
- **Cuando** abro una ronda
- **Entonces** el alumno de baja no aparece

### CA5: Mostrar las bajas

- **Dado** un curso con un alumno dado de baja que tuvo 5 prácticas en la ronda
- **Cuando** pido ver también a los alumnos de baja
- **Entonces** aparece marcado como baja, con sus 5 prácticas

### CA6: Cambio de verbos

- **Dado** una ronda en la que cambio los verbos y se borran las pruebas
- **Cuando** abro la ronda
- **Entonces** todos los alumnos aparecen con 0 pruebas y «sin pruebas», y conservan sus prácticas

### CA7: Solo datos de uso

- **Dado** un alumno con pruebas en la ronda
- **Cuando** abro la ronda
- **Entonces** veo su número de pruebas y su nota máxima, pero no sus respuestas ni el detalle de sus errores

### CA8: Curso finalizado

- **Dado** un curso finalizado
- **Cuando** abro una de sus rondas
- **Entonces** veo los resultados de sus alumnos, sin poder cambiar nada

### CA9: Curso sin alumnos

- **Dado** un curso sin alumnos
- **Cuando** abro una de sus rondas
- **Entonces** se me indica que no tiene alumnos

### CA10: Solo mis cursos

- **Dado** una ronda del curso de otro profesor
- **Cuando** intento consultar sus resultados
- **Entonces** no los veo

## Fuera de alcance

- Los resultados de un alumno en todas las rondas (E08-HU06).
- El detalle de las pruebas, las respuestas, las gráficas de evolución, el tiempo dedicado y los verbos más fallados.
- La consulta del administrador de los resultados de todos los cursos (E13-HU11 solo le da la lista de cursos).
- Exportar las notas.
- Pantallas de métricas del piloto: el porcentaje de alumnos que practican se mira directamente en los resultados guardados.

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué se hace con los alumnos dados de baja? | Responsable de producto | Se ocultan por defecto y se pueden mostrar (R4). |
| ¿Se muestra la nota máxima con decimales? | Responsable de producto | No, entera (R2). |
| ¿Hace falta el resumen «X de Y han practicado» (R5)? | Responsable de producto | Sí, es la métrica de uso del PRD (R5). Aceptado. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU10) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU05, E13-HU11) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Las rondas no empezadas muestran la actividad que conserven (R7) | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Enlace actualizado a ADR-N-0033, que sustituye a ADR-N-0020, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Precisado que los resultados se ven además de la lista de verbos de la ronda (E04-HU03) | Enric Miralles (redacción asistida por IA) |

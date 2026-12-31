# E13-HU15 — Repasar las rondas de un curso pasado

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Media |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** abrir un curso pasado y ver sus rondas, mis resultados en ellas y sus verbos **para**
consultar los verbos y mi progreso de años anteriores.

## Descripción

Desde su historial (E13-HU14), el alumno abre un curso pasado y ve sus rondas igual que las de su curso activo
(E04-HU08), con sus prácticas, sus pruebas y su nota máxima (E08-HU02). Puede abrir cada ronda para ver sus verbos
(E06-HU01). Los cursos pasados, finalizados o de baja, son de solo consulta: ve sus resultados y los verbos, pero ni practica ni
hace pruebas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al abrir un curso pasado, el alumno ve sus rondas ya empezadas y con verbos, de la más reciente a la más antigua, con su nombre, sus fechas y su situación. |
| R2 | De cada ronda ve sus prácticas, sus pruebas y su nota máxima, con las mismas reglas que en E08-HU02. |
| R3 | Al abrir una ronda, ve sus verbos como tarjetas (E06-HU01). |
| R4 | En ningún curso pasado, finalizado o de baja, se ofrece practicar (E06-HU02): el alumno solo consulta. |
| R5 | No ofrece hacer pruebas en ninguna ronda de un curso pasado, aunque la ronda siga dentro de sus fechas. |
| R6 | Las rondas que no habían empezado al finalizar el curso, o que no tienen verbos, no aparecen. |
| R7 | Si el curso pasado no tiene ninguna ronda que mostrar, se le indica. |
| R8 | El curso pasado se ve marcado como «finalizado» o «baja», igual que en la lista (E13-HU14). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Las rondas de un curso pasado se ven siempre como pasadas, tengan las fechas que tengan (E13-HU08, E04-HU08 RN3). |
| RN2 | Los resultados que se ven son los que el alumno consiguió mientras estuvo en el curso: en un curso pasado no aumentan, porque no se puede practicar ni hacer pruebas. |
| RN3 | Las prácticas y las pruebas que ya tenía se conservan aunque lo den de baja o se finalice el curso (E13-HU05, E13-HU08). |
| RN4 | Se ven los verbos con las formas y traducciones actuales del catálogo (E12-HU05). |
| RN5 | El alumno solo ve sus propios datos y los de los cursos que están en su historial. |

## Criterios de aceptación

### CA1: Rondas de un curso finalizado

- **Dado** un curso finalizado con tres rondas empezadas
- **Cuando** el alumno la abre desde su historial
- **Entonces** ve las tres rondas como pasadas, con sus fechas, y sus prácticas, pruebas y nota máxima

### CA2: Sin práctica en un curso pasado

- **Dado** una ronda de un curso finalizado
- **Cuando** el alumno la abre
- **Entonces** ve sus verbos y sus resultados, y no se le ofrece practicar

### CA3: Sin pruebas

- **Dado** una ronda de un curso finalizado cuyas fechas aún no han terminado
- **Cuando** el alumno la abre
- **Entonces** no se le ofrece hacer la prueba

### CA4: Ronda no abierta

- **Dado** un curso finalizado con una ronda que no había empezado
- **Cuando** el alumno abre el curso
- **Entonces** esa ronda no aparece

### CA5: Curso del que me han dado de baja

- **Dado** un alumno dado de baja de un curso que sigue activo para los demás
- **Cuando** abre ese curso desde su historial
- **Entonces** ve sus rondas empezadas, con sus resultados y sus verbos, pero no puede practicar ni hacer pruebas

### CA5b: Resultados fijos tras la baja

- **Dado** un alumno dado de baja con 5 prácticas en una ronda
- **Cuando** consulta de nuevo esa ronda desde su historial
- **Entonces** sigue viendo 5 prácticas y no se le ofrece practicar más

### CA6: Curso sin rondas

- **Dado** un curso pasado sin rondas empezadas
- **Cuando** el alumno la abre
- **Entonces** se le indica que no tiene rondas

### CA7: Resultados conservados

- **Dado** una ronda en la que hice 2 pruebas con nota máxima 90 antes de que se finalizara el curso
- **Cuando** la abro desde el historial
- **Entonces** veo 2 pruebas y la nota máxima 90

### CA8: Solo mi historial

- **Dado** un alumno
- **Cuando** intenta abrir un curso que no está en su historial
- **Entonces** no la ve ni accede a sus rondas

## Fuera de alcance

- Hacer pruebas en una ronda pasada: no se admiten (E07).
- Practicar en las rondas de un curso pasado, finalizado o de baja: no se admite.
- Lista de los cursos pasados (E13-HU14).
- El detalle de las pruebas ya hechas y las gráficas de evolución.
- Las rondas de un curso finalizado que el profesor reabre: vuelven a ser las de su curso activo (E13-HU09).

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué rondas ve un alumno dado de baja: las que habían empezado al darle de baja o todas las empezadas del curso, incluidas las que el profesor cree después? | Responsable de producto | Las empezadas en el momento de consultar, incluidas las que se creen después de su baja (R1). |
| ¿Se puede practicar en los cursos pasados? | Responsable de producto | No: son de solo consulta, sean finalizados o de baja (R4). Rectificado el 2026-12-10; sustituye a lo que decían E13-HU05 R4 y E06-HU02 RN1. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-10 | Rectificación: los cursos pasados (finalizados o de baja) son de solo consulta: se ven resultados y verbos, pero no se practica (R4, RN2, CA2, CA5) | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU05) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E08-HU04 a E13-HU15: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Enlace actualizado a ADR-N-0033, que sustituye a ADR-N-0020, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |

# E08-HU06 — Ver los resultados de un alumno en todas las rondas

| Campo | Valor |
|---|---|
| Épica | [E08 — Seguimiento e historial](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** abrir a un alumno de mi clase y ver sus prácticas, pruebas y nota máxima en cada ronda
**para** saber cuánto estudia y cómo evoluciona.

## Descripción

Complementa la vista por ronda (E08-HU05): el profesor elige a un alumno de la lista de su clase (E03-HU04) y ve una
fila por ronda con el número de prácticas, de pruebas y la nota máxima de ese alumno. Sirve para hablar con un alumno
concreto o ver su evolución de una ronda a otra. Como en E08-HU05, el profesor solo ve datos de uso, no las respuestas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Desde la lista de alumnos de una clase suya, el profesor abre a un alumno y ve los resultados de ese alumno en las rondas de la clase. |
| R2 | Se muestra una fila por ronda de la clase, de la más reciente a la más antigua, con el nombre, las fechas y la situación de la ronda. |
| R3 | De cada ronda se muestra el número de prácticas, el número de pruebas enviadas y la nota máxima del alumno, con las reglas de E08-HU02 (nota entera, «sin pruebas»). |
| R4 | Las rondas que todavía no han empezado se muestran sin actividad, con 0 prácticas, 0 pruebas y «sin pruebas». |
| R5 | Se muestra también el total de prácticas y de pruebas del alumno en la clase. |
| R6 | Un alumno dado de baja se puede abrir desde la lista de la clase, donde aparece marcado como baja (E03-HU04): sus resultados se conservan. |
| R7 | Si la clase no tiene rondas, se le indica. |
| R8 | En una clase finalizada, los resultados se ven en solo lectura. |
| R9 | Se ve bien en el móvil, la tableta y el ordenador, y en castellano y en catalán. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El profesor solo ve los resultados de los alumnos de sus propias clases, y solo los de las rondas de esa clase: no ve lo que el alumno hizo en otras clases (E03-HU04 RN2). |
| RN2 | El profesor no ve las respuestas ni el detalle de las pruebas (E06-HU03 RN2). |
| RN3 | Las prácticas, pruebas y nota máxima de cada fila son los de E08-HU05 para ese alumno: ambas vistas muestran siempre lo mismo. |
| RN4 | El total de pruebas suma solo las pruebas que cuentan (no las descartadas ni las borradas por un cambio de verbos, E04-HU05). |
| RN5 | Las notas son orientativas y no tienen valor académico. |

## Criterios de aceptación

### CA1: Resultados de un alumno

- **Dado** un alumno de mi clase con actividad en tres de las cuatro rondas
- **Cuando** lo abro
- **Entonces** veo cuatro filas, una por ronda, con sus prácticas, pruebas y nota máxima

### CA2: Coincide con la vista por ronda

- **Dado** una ronda en la que un alumno tiene 8 prácticas y 2 pruebas con nota máxima 75
- **Cuando** abro la ronda (E08-HU05) y abro al alumno
- **Entonces** veo los mismos datos en las dos vistas

### CA3: Ronda sin empezar

- **Dado** una ronda que empieza la semana próxima
- **Cuando** abro a un alumno
- **Entonces** esa ronda aparece con 0 prácticas, 0 pruebas y «sin pruebas»

### CA4: Totales

- **Dado** un alumno con 20 prácticas y 3 pruebas repartidas en las rondas
- **Cuando** lo abro
- **Entonces** veo el total: 20 prácticas y 3 pruebas

### CA5: Alumno dado de baja

- **Dado** un alumno dado de baja de mi clase
- **Cuando** lo abro desde la lista de la clase
- **Entonces** veo sus resultados, que se conservan, con la marca de baja

### CA6: Sin lo de otras clases

- **Dado** un alumno que también ha practicado en rondas de la clase de otro profesor
- **Cuando** lo abro
- **Entonces** veo solo sus resultados en las rondas de mi clase

### CA7: Clase finalizada

- **Dado** una clase finalizada
- **Cuando** abro a uno de sus alumnos
- **Entonces** veo sus resultados en solo lectura

### CA8: Clase sin rondas

- **Dado** una clase sin rondas
- **Cuando** abro a un alumno
- **Entonces** se me indica que la clase todavía no tiene rondas

### CA9: Alumnos de otro profesor

- **Dado** un alumno que no está en ninguna clase mía
- **Cuando** intento ver sus resultados
- **Entonces** no los veo

## Fuera de alcance

- Los resultados de todos los alumnos en una ronda (E08-HU05).
- El detalle de las pruebas, las gráficas de evolución, el tiempo dedicado y los verbos más fallados.
- Ver los resultados de un alumno en otras clases u otros profesores.
- Exportar las notas.

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Hay vista por ronda y por alumno? | Responsable de producto | Ambas, en historias separadas (E08-HU05 y esta). |
| ¿Hace falta el total de la clase (R5)? | Responsable de producto | Sí (R5). Aceptado. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |

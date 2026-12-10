# E08-HU03 — Consultar mis clases pasadas

| Campo | Valor |
|---|---|
| Épica | [E08 — Seguimiento e historial](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** ver las clases en las que he estado antes **para** poder repasar los verbos de cursos
anteriores.

## Descripción

El alumno conserva sus clases pasadas: las que el profesor ha finalizado (E03-HU08) y aquellas de las que le han dado de
baja (E03-HU05). Esta historia es la lista de esas clases, el historial del alumno. Desde cada una se abren sus rondas
(E08-HU04). Es también lo que ve quien no tiene clase activa (E08-HU01).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El alumno ve la lista de sus clases pasadas, con el nombre de cada una. |
| R2 | Entran en la lista las clases finalizadas en las que está o estuvo, y aquellas de las que lo dieron de baja aunque sigan activas para los demás. |
| R3 | La lista está ordenada de la clase más reciente a la más antigua, según la fecha de inicio de su ronda más reciente; las clases sin rondas empezadas van al final, ordenadas por nombre. |
| R4 | De cada clase se indica por qué es pasada: «finalizada» o «baja». |
| R5 | Desde cada clase, el alumno abre sus rondas (E08-HU04). |
| R6 | Si el alumno no tiene ninguna clase pasada, se le indica que todavía no tiene historial. |
| R7 | La clase activa del alumno no aparece en esta lista: está en su pantalla de inicio (E08-HU01). |
| R8 | La lista se puede consultar desde el menú en cualquier momento, tenga o no clase activa. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El alumno solo ve sus propias clases. No ve a los demás alumnos ni al profesor de una clase pasada. |
| RN2 | Una clase finalizada que el profesor reabre (E03-HU09) deja de ser pasada para sus alumnos: vuelve a ser su clase activa si no tienen otra. |
| RN3 | Si a un alumno dado de baja lo vuelven a añadir a la clase (E03-HU03), la clase deja de ser pasada para él. |
| RN4 | Una clase en la que el alumno ha estado dado de baja y luego de alta aparece una sola vez. |

## Criterios de aceptación

### CA1: Lista de clases pasadas

- **Dado** un alumno que estuvo en dos clases ya finalizadas y está en una tercera activa
- **Cuando** consulta sus clases pasadas
- **Entonces** ve las dos finalizadas y no ve la activa

### CA2: Clase de la que me han dado de baja

- **Dado** un alumno al que han dado de baja de una clase que sigue activa para los demás
- **Cuando** consulta sus clases pasadas
- **Entonces** ve esa clase, marcada como «baja»

### CA3: Orden

- **Dado** un alumno con una clase pasada del curso anterior y otra de hace dos cursos
- **Cuando** consulta sus clases pasadas
- **Entonces** ve primero la del curso anterior

### CA4: Sin historial

- **Dado** un alumno que solo ha estado en su clase activa
- **Cuando** consulta sus clases pasadas
- **Entonces** se le indica que todavía no tiene historial

### CA5: Reabrir una clase

- **Dado** una clase finalizada que el profesor reabre
- **Cuando** un alumno que no tiene otra clase activa entra en la plataforma
- **Entonces** esa clase es su clase activa y ya no aparece entre las pasadas

### CA6: Alta de nuevo

- **Dado** un alumno dado de baja de una clase al que su profesor vuelve a añadir
- **Cuando** consulta sus clases pasadas
- **Entonces** esa clase no aparece, porque vuelve a ser su clase activa

### CA7: Solo mis clases

- **Dado** un alumno
- **Cuando** consulta sus clases pasadas
- **Entonces** no ve ninguna clase en la que no haya estado

## Fuera de alcance

- Las rondas de cada clase pasada y los resultados en ellas (E08-HU04).
- Finalizar, reabrir y dar de baja (E03).
- Ver quién es el profesor o los compañeros de una clase pasada.

## Decisiones relacionadas

- [ADR-N-0007: El alumno no es un perfil](../../adr-negocio.md#adr-n-0007-el-alumno-no-es-un-perfil)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué ve el alumno sin clase activa? | Responsable de producto | Sus clases pasadas, con un mensaje (E08-HU01). |
| ¿Se muestra el profesor o el curso de cada clase? | Responsable de producto | Pendiente: de una clase solo se guarda su nombre (E03-HU01), así que solo se muestra el nombre. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |

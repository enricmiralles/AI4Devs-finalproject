# E13-HU04 — Consultar los alumnos de mi curso

| Campo | Valor |
|---|---|
| Épica | [E13 — Gestión de cursos](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** ver la lista de alumnos de cada uno de mis cursos, con sus datos y la situación de su
cuenta, **para** saber quién está en el curso y si puede entrar en la plataforma.

## Descripción

El profesor necesita saber quién está en su curso y detectar a los alumnos que no pueden entrar (por ejemplo, porque no
han confirmado el correo o porque su cuenta está inactiva). Solo ve los datos de la cuenta de sus alumnos; su uso y sus
notas se consultan en el seguimiento (E08).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al abrir un curso suyo, el profesor ve la lista de sus alumnos con el nombre, los apellidos, el correo y la situación de la cuenta: activa, inactiva, bloqueada temporalmente o pendiente de confirmar el correo (con la misma prioridad que en E01-HU13 R7). |
| R2 | La lista está ordenada por apellidos y nombre. |
| R3 | Los alumnos dados de baja del curso (E13-HU05) aparecen aparte, marcados como baja. |
| R4 | La lista se puede consultar también en los cursos finalizados, en solo lectura. |
| R5 | Desde la lista, el profesor tiene las acciones que le permiten E13-HU05 a E13-HU07 sobre cada alumno. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El profesor solo ve los alumnos de sus cursos. No ve las cuentas de las demás personas de la plataforma (E01-HU14 RN1). |
| RN2 | De cada alumno solo ve el nombre, los apellidos, el correo y la situación de su cuenta. No ve en qué otros cursos está o ha estado. |

## Criterios de aceptación

### CA1: Lista de alumnos

- **Dado** un curso mío con tres alumnos
- **Cuando** lo abro
- **Entonces** veo a los tres, ordenados por apellidos, con su nombre, sus apellidos, su correo y la situación de su cuenta

### CA2: Alumno que no puede entrar

- **Dado** un alumno de mi curso cuya cuenta está inactiva
- **Cuando** abro el curso
- **Entonces** veo al alumno con la situación «inactiva»

### CA3: Alumnos dados de baja

- **Dado** un curso en el que he dado de baja a un alumno
- **Cuando** lo abro
- **Entonces** veo a ese alumno aparte de los demás, marcado como baja

### CA4: Curso finalizado

- **Dado** un curso mío finalizado
- **Cuando** lo abro
- **Entonces** veo sus alumnos, pero no tengo ninguna acción para añadirlos, darlos de baja ni gestionar sus cuentas

### CA5: Curso de otro profesor

- **Dado** que soy profesor
- **Cuando** intento abrir un curso de otro profesor
- **Entonces** no puedo verla

### CA6: Curso sin alumnos

- **Dado** un curso mío sin alumnos
- **Cuando** lo abro
- **Entonces** veo un mensaje que indica que el curso no tiene alumnos y la opción de añadirlos

## Fuera de alcance

- El número de prácticas, de pruebas y la nota máxima de cada alumno (E08).
- Buscar o filtrar alumnos dentro del curso.

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué puede consultar el profesor de las cuentas de sus alumnos? | Responsable de producto | El nombre, los apellidos, el correo y la situación de la cuenta de los alumnos de sus cursos (R1, RN2). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E03-HU04 a E13-HU04: la gestión de cursos se aplaza a después de E12 ([ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |

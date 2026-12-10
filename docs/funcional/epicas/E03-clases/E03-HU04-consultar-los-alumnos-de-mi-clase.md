# E03-HU04 — Consultar los alumnos de mi clase

| Campo | Valor |
|---|---|
| Épica | [E03 — Clases](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** ver la lista de alumnos de cada una de mis clases, con sus datos y la situación de su
cuenta, **para** saber quién está en la clase y si puede entrar en la plataforma.

## Descripción

El profesor necesita saber quién está en su clase y detectar a los alumnos que no pueden entrar (por ejemplo, porque no
han confirmado el correo o porque su cuenta está inactiva). Solo ve los datos de la cuenta de sus alumnos; su uso y sus
notas se consultan en el seguimiento (E08).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Al abrir una clase suya, el profesor ve la lista de sus alumnos con el nombre, los apellidos, el correo y la situación de la cuenta: activa, inactiva, bloqueada temporalmente o pendiente de confirmar el correo (con la misma prioridad que en E01-HU13 R7). |
| R2 | La lista está ordenada por apellidos y nombre. |
| R3 | Los alumnos dados de baja de la clase (E03-HU05) aparecen aparte, marcados como baja. |
| R4 | La lista se puede consultar también en las clases finalizadas, en solo lectura. |
| R5 | Desde la lista, el profesor tiene las acciones que le permiten E03-HU05 a E03-HU07 sobre cada alumno. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | El profesor solo ve los alumnos de sus clases. No ve las cuentas de las demás personas de la plataforma (E01-HU14 RN1). |
| RN2 | De cada alumno solo ve el nombre, los apellidos, el correo y la situación de su cuenta. No ve en qué otras clases está o ha estado. |

## Criterios de aceptación

### CA1: Lista de alumnos

- **Dado** una clase mía con tres alumnos
- **Cuando** la abro
- **Entonces** veo a los tres, ordenados por apellidos, con su nombre, sus apellidos, su correo y la situación de su cuenta

### CA2: Alumno que no puede entrar

- **Dado** un alumno de mi clase cuya cuenta está inactiva
- **Cuando** abro la clase
- **Entonces** veo al alumno con la situación «inactiva»

### CA3: Alumnos dados de baja

- **Dado** una clase en la que he dado de baja a un alumno
- **Cuando** la abro
- **Entonces** veo a ese alumno aparte de los demás, marcado como baja

### CA4: Clase finalizada

- **Dado** una clase mía finalizada
- **Cuando** la abro
- **Entonces** veo sus alumnos, pero no tengo ninguna acción para añadirlos, darlos de baja ni gestionar sus cuentas

### CA5: Clase de otro profesor

- **Dado** que soy profesor
- **Cuando** intento abrir una clase de otro profesor
- **Entonces** no puedo verla

### CA6: Clase sin alumnos

- **Dado** una clase mía sin alumnos
- **Cuando** la abro
- **Entonces** veo un mensaje que indica que la clase no tiene alumnos y la opción de añadirlos

## Fuera de alcance

- El número de prácticas, de pruebas y la nota máxima de cada alumno (E08).
- Buscar o filtrar alumnos dentro de la clase.

## Decisiones relacionadas

- [ADR-N-0012: Las cuentas no se eliminan y reglas de acceso y de gestión de cuentas](../../adr-negocio.md#adr-n-0012-las-cuentas-no-se-eliminan-y-reglas-de-acceso-y-de-gestión-de-cuentas)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué puede consultar el profesor de las cuentas de sus alumnos? | Responsable de producto | El nombre, los apellidos, el correo y la situación de la cuenta de los alumnos de sus clases (R1, RN2). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |

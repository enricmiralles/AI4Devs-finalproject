# E06-HU03 — Contar mis prácticas

| Campo | Valor |
|---|---|
| Épica | [E06 — Práctica](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Alta |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** que quede constancia de cada verbo que practico en una ronda **para** que mi profesor y yo
sepamos cuánto practico.

## Descripción

Uno de los problemas que resuelve la plataforma es que el profesor no sabe cuánto se practica en casa, y una de las
métricas del piloto es que todas las rondas tengan alguna práctica. Por eso cada verbo que el alumno practica en una
ronda (E06-HU02) y se le corrige, habiendo respondido al menos una forma, cuenta como una práctica de esa ronda. Si lo
deja todo en blanco, se le corrige igualmente (ve las respuestas correctas), pero no cuenta.

Esta historia solo guarda las prácticas. El número de prácticas de cada ronda lo ven el alumno y el profesor en el
seguimiento y el historial (E08); hasta entonces, en el piloto, se consulta directamente en los resultados guardados.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Cada verbo que se corrige en la práctica, con al menos una forma respondida, cuenta como una práctica de la ronda en la que se practica. |
| R2 | Un verbo corregido con todas las formas en blanco no cuenta como práctica. |
| R3 | Un verbo que el alumno deja sin enviar al parar no cuenta como práctica. |
| R4 | Si el alumno practica el mismo verbo varias veces, cada vez cuenta como una práctica. |
| R5 | De cada práctica se guarda el alumno, la ronda, el verbo y la fecha y la hora. |
| R6 | La práctica cuenta tanto si las respuestas son correctas como si no. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Qué cuenta como práctica: ver [ADR-N-0033](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó). |
| RN2 | No se guardan las respuestas ni el resultado de la práctica: solo lo necesario para contar las prácticas y continuar donde se dejó (E06-HU04). Los alumnos son menores de edad. |
| RN3 | Una práctica pertenece a la ronda en la que se hace. Si un verbo está en varias rondas, practicarlo en una no suma en las demás. |
| RN4 | Las prácticas se conservan aunque el profesor cambie los verbos de la ronda (E04-HU05), aunque el verbo practicado ya no esté en ella, y aunque el administrador modifique o desactive el verbo (E12-HU05 y E12-HU06). La excepción es una ronda que se queda sin verbos: sus prácticas se borran (E12-HU09). |
| RN5 | Las prácticas se conservan aunque el curso se finalice o se dé de baja al alumno (E13-HU05 y E13-HU08). |
| RN6 | Al borrar una ronda se borran también sus prácticas, tras advertir al profesor (E04-HU06). |
| RN7 | Ver las tarjetas de la ronda (E06-HU01) no cuenta como práctica. |

## Criterios de aceptación

### CA1: Un verbo practicado

- **Dado** una ronda sin prácticas mías
- **Cuando** practico el verbo *go* y respondo las tres formas
- **Entonces** la ronda tiene una práctica mía

### CA2: Respuestas incorrectas

- **Dado** una ronda sin prácticas mías
- **Cuando** practico *go* y fallo las tres formas
- **Entonces** la ronda tiene una práctica mía

### CA3: Al menos una respuesta

- **Dado** una ronda sin prácticas mías
- **Cuando** practico *go*, respondo solo el pasado y dejo el resto en blanco
- **Entonces** la ronda tiene una práctica mía

### CA4: Todo en blanco

- **Dado** una ronda sin prácticas mías
- **Cuando** envío *go* con todas las formas en blanco
- **Entonces** veo las respuestas correctas, pero la ronda sigue sin prácticas mías

### CA5: Parar sin enviar

- **Dado** que se me propone *go* en la práctica
- **Cuando** paro sin enviarlo
- **Entonces** no se cuenta ninguna práctica de *go*

### CA6: Repetir un verbo

- **Dado** que he practicado *go* en una ronda
- **Cuando** vuelvo a practicarlo en la misma ronda
- **Entonces** la ronda tiene dos prácticas mías

### CA7: Verbo en dos rondas

- **Dado** que *go* está en la ronda 1 y en la ronda 2
- **Cuando** lo practico en la ronda 2
- **Entonces** la práctica cuenta en la ronda 2 y no en la ronda 1

### CA8: El profesor quita el verbo

- **Dado** que he practicado *go* en una ronda
- **Cuando** el profesor quita *go* de esa ronda
- **Entonces** la ronda conserva mi práctica

### CA9: Ver las tarjetas

- **Dado** una ronda sin prácticas mías
- **Cuando** solo miro sus tarjetas
- **Entonces** la ronda sigue sin prácticas mías

## Fuera de alcance

- Mostrar el número de prácticas al alumno y al profesor (E08).
- Guardar las respuestas o el resultado de la práctica.
- Medir el tiempo dedicado y los verbos más fallados.

## Decisiones relacionadas

- [ADR-N-0028: Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos](../../adr-negocio.md#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos)
- [ADR-N-0033: Práctica seguida que siempre continúa donde se dejó](../../adr-negocio.md#adr-n-0033-práctica-seguida-que-siempre-continúa-donde-se-dejó)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cuenta un verbo enviado con todas las formas en blanco? | Responsable de producto | No: se corrige, pero no cuenta (R2). |
| ¿Cuenta cada repetición del mismo verbo? | Responsable de producto | Sí (R4). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU05, E12-HU06) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU05, E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadida la excepción de la ronda que se queda sin verbos (RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Enlace actualizado a ADR-N-0027, que sustituye a ADR-N-0018, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Una ronda con prácticas se puede borrar, y sus prácticas se borran con ella (RN6) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Enlace actualizado a ADR-N-0028, que sustituye a ADR-N-0027, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-31 | Enlace actualizado a ADR-N-0033, que sustituye a ADR-N-0020, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |

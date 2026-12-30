# E04-HU06 — Borrar una ronda sin actividad

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Baja |
| Perfil | Profesor |
| Validada por | — |

## Historia

**Como** profesor, **quiero** borrar una ronda que he creado por error y en la que nadie ha practicado ni hecho
pruebas **para** que no aparezca en el curso ni confunda a mis alumnos.

## Descripción

Una ronda en la que ningún alumno ha hecho nada no contiene nada que conservar. Una ronda con actividad no se borra,
para no perder el trabajo de los alumnos: si el profesor no la quiere, la deja como está o cambia sus fechas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor borra una ronda de un curso suyo activo en la que ningún alumno ha hecho prácticas ni pruebas, tras confirmarlo. |
| R2 | La ronda desaparece de la lista del curso y de lo que ven los alumnos, y su nombre queda libre para otra ronda del curso. |
| R3 | Si la ronda tiene alguna práctica o prueba, no se ofrece borrarla. |
| R4 | Se puede borrar una ronda sea cual sea su situación (no empezada, activa o pasada), siempre que no tenga actividad. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Una ronda borrada no se puede recuperar. |
| RN2 | Borrar una ronda cambia qué verbos son nuevos en las demás (E04-HU03, RN5). No se borra nada más. |
| RN3 | Un curso que ha tenido alguna ronda, aunque se haya borrado, no se puede borrar (E13-HU10). |
| RN4 | En un curso finalizado no se pueden borrar sus rondas (E13-HU08), ni en los cursos de otros profesores. |
| RN5 | Si se han borrado las pruebas de una ronda al cambiar sus verbos (E04-HU05), la ronda sigue teniendo las prácticas que hubiera y, por tanto, se puede borrar solo si no hay ninguna. |

## Criterios de aceptación

### CA1: Borrar una ronda sin actividad

- **Dado** una ronda mía no empezada, sin prácticas ni pruebas
- **Cuando** la borro y confirmo
- **Entonces** desaparece de la lista de rondas del curso

### CA2: Ronda activa sin actividad

- **Dado** una ronda activa en la que ningún alumno ha hecho nada
- **Cuando** la borro y confirmo
- **Entonces** desaparece de la lista del curso y de lo que ven los alumnos

### CA3: Ronda con prácticas

- **Dado** una ronda en la que un alumno ha hecho una práctica
- **Cuando** busco la opción de borrarla
- **Entonces** no la tengo disponible

### CA4: Ronda con pruebas

- **Dado** una ronda con una prueba hecha
- **Cuando** busco la opción de borrarla
- **Entonces** no la tengo disponible

### CA5: Cancelar

- **Dado** que estoy borrando una ronda sin actividad
- **Cuando** cancelo
- **Entonces** la ronda sigue en la lista

### CA6: Nombre libre

- **Dado** una ronda «Semana 4» que acabo de borrar
- **Cuando** creo otra ronda llamada «Semana 4» en el mismo curso
- **Entonces** se crea sin problema

### CA7: El curso ya no se puede borrar

- **Dado** un curso sin alumnos con una ronda que acabo de borrar
- **Cuando** busco la opción de borrar el curso
- **Entonces** no la tengo disponible, porque ha tenido rondas

### CA8: Ronda de otro profesor

- **Dado** una ronda sin actividad de un curso de otro profesor
- **Cuando** intento borrarla, también conociendo su dirección
- **Entonces** no se borra y se me responde igual que si la ronda no existiera, sin saber si tiene actividad

### CA9: Borrar una ronda con actividad sin pasar por la pantalla

- **Dado** una ronda mía con alguna práctica o prueba
- **Cuando** intento borrarla aunque la pantalla no me lo ofrezca
- **Entonces** la ronda no se borra y se conservan sus prácticas y pruebas

### CA10: Curso finalizado, sin pasar por la pantalla

- **Dado** una ronda sin actividad de un curso mío finalizado
- **Cuando** intento borrarla aunque la pantalla no me lo ofrezca
- **Entonces** no se borra y se me indica que el curso está finalizado

## Fuera de alcance

- Borrar una ronda con prácticas o pruebas.
- Borrar solo las pruebas de una ronda sin cambiar sus verbos.

## Decisiones relacionadas

- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede borrar una ronda que ya tiene prácticas o pruebas? | Responsable de producto | Solo si no tiene ninguna práctica ni prueba (R1, R3). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08, E13-HU10) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el control de acceso a rondas ajenas (CA8) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el rechazo del borrado que la pantalla no ofrece (CA9, CA10) | Enric Miralles (redacción asistida por IA) |

# E04-HU06 — Borrar una ronda

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Implementada |
| Prioridad | Baja |
| Perfil | Profesor |
| Validada por | Enric Miralles (2026-12-30) |

## Historia

**Como** profesor, **quiero** borrar una ronda de mi curso, sabiendo qué se perderá si mis alumnos ya han practicado o
hecho pruebas, **para** quitar una ronda creada por error o que ya no quiero, sin hacerlo por descuido.

## Descripción

El profesor puede borrar cualquier ronda de un curso suyo activo, tenga o no actividad. Si tiene prácticas o pruebas,
antes de borrarla se le advierte de cuántas se van a perder y se le recuerda que puede bloquearla sin perder nada
cambiando sus fechas (E04-HU04). Si aun así confirma, se borran la ronda, sus prácticas y sus pruebas.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor borra una ronda de un curso suyo activo, tenga o no prácticas y pruebas, tras confirmarlo. |
| R2 | La ronda desaparece de la lista del curso y de lo que ven los alumnos, y su nombre queda libre para otra ronda del curso. |
| R3 | Si la ronda tiene alguna práctica o prueba, antes de borrarla se advierte de que tiene actividad y de cuántas prácticas y cuántas pruebas se van a borrar. |
| R4 | Se puede borrar una ronda sea cual sea su situación (no empezada, activa o pasada). |
| R5 | La advertencia indica la alternativa de bloquear la ronda sin perder nada cambiando sus fechas (E04-HU04): con la fecha de fin ya pasada no se hacen más pruebas y, con el inicio en el futuro, tampoco más prácticas. |
| R6 | Al confirmar, se borran la ronda y todas sus prácticas y pruebas, de todos los alumnos. Si cancela, no cambia nada. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Una ronda borrada, con sus prácticas y pruebas, no se puede recuperar. |
| RN2 | Borrar una ronda cambia qué verbos son nuevos en las demás (E04-HU03, RN5). No se borra nada de las otras rondas. |
| RN4 | En un curso finalizado no se pueden borrar sus rondas (E13-HU08), ni en los cursos de otros profesores. |
| RN5 | Al confirmar se borran todas las prácticas y pruebas que haya en ese momento, también las hechas después de mostrarse la advertencia, sin volver a avisar. |
| RN6 | Una prueba o una práctica que un alumno tenga a medias en una ronda borrada no se puede enviar ni se guarda. |
| RN7 | No se avisa a los alumnos. Dejan de ver la ronda y sus notas, también en el historial. |

## Criterios de aceptación

### CA1: Borrar una ronda sin actividad

- **Dado** una ronda mía no empezada, sin prácticas ni pruebas
- **Cuando** la borro y confirmo
- **Entonces** desaparece de la lista de rondas del curso

### CA2: Ronda activa sin actividad

- **Dado** una ronda activa en la que ningún alumno ha hecho nada
- **Cuando** la borro y confirmo
- **Entonces** desaparece de la lista del curso y de lo que ven los alumnos

### CA3: Advertencia con actividad

- **Dado** una ronda con doce prácticas y cinco pruebas
- **Cuando** pido borrarla
- **Entonces** se me advierte de que tiene actividad y de que se borrarán doce prácticas y cinco pruebas, se me indica que puedo bloquearla cambiando sus fechas y se me pide confirmación

### CA4: Borrar una ronda con actividad

- **Dado** que estoy viendo la advertencia de borrado de una ronda con actividad
- **Cuando** confirmo
- **Entonces** la ronda desaparece, con sus prácticas y pruebas, y los alumnos no la ven ni en el historial

### CA5: Cancelar

- **Dado** que estoy borrando una ronda, con o sin actividad
- **Cuando** cancelo
- **Entonces** la ronda sigue en la lista, con sus prácticas y pruebas

### CA6: Nombre libre

- **Dado** una ronda «Semana 4» que acabo de borrar
- **Cuando** creo otra ronda llamada «Semana 4» en el mismo curso
- **Entonces** se crea sin problema

### CA7: El curso se puede borrar

- **Dado** un curso mío sin alumnos, ni actuales ni dados de baja, con una sola ronda
- **Cuando** borro la ronda y busco la opción de borrar el curso
- **Entonces** la tengo disponible

### CA8: Ronda de otro profesor

- **Dado** una ronda de un curso de otro profesor
- **Cuando** intento borrarla, también conociendo su dirección
- **Entonces** no se borra y se me responde igual que si la ronda no existiera, sin saber si tiene actividad

### CA9: Sin confirmación

- **Dado** una ronda mía con alguna práctica o prueba
- **Cuando** intento borrarla sin haber confirmado la advertencia
- **Entonces** la ronda no se borra y se conservan sus prácticas y pruebas

### CA10: Curso finalizado, sin pasar por la pantalla

- **Dado** una ronda de un curso mío finalizado
- **Cuando** intento borrarla aunque la pantalla no me lo ofrezca
- **Entonces** no se borra y se me indica que el curso está finalizado

### CA11: Actividad posterior a la advertencia

- **Dado** que estoy viendo la advertencia de borrado y un alumno envía otra prueba
- **Cuando** confirmo
- **Entonces** se borra también esa prueba, sin una advertencia nueva

### CA12: Prueba a medias en una ronda borrada

- **Dado** un alumno con una prueba empezada en una ronda
- **Cuando** borro la ronda y después el alumno intenta enviarla
- **Entonces** no se corrige ni se guarda

## Fuera de alcance

- Borrar solo las prácticas o las pruebas de una ronda sin borrarla.
- Un estado de ronda anulada o bloqueada: para bloquearla se cambian sus fechas (E04-HU04).
- Recuperar una ronda borrada.

## Decisiones relacionadas

- [ADR-N-0028: Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos](../../adr-negocio.md#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos)
- [ADR-N-0017: Pertenencia a las clases y gestión de los alumnos por el profesor](../../adr-negocio.md#adr-n-0017-pertenencia-a-las-clases-y-gestión-de-los-alumnos-por-el-profesor)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Se puede borrar una ronda que ya tiene prácticas o pruebas? | Responsable de producto | Sí, tras una advertencia que indica cuántas se borran y la alternativa de bloquearla cambiando las fechas (R3, R5, R6). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08, E13-HU10) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el control de acceso a rondas ajenas (CA8) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el rechazo del borrado que la pantalla no ofrece (CA9, CA10) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Se puede borrar una ronda con actividad, con advertencia previa; la historia pasa a llamarse «Borrar una ronda» | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Un curso cuyas rondas se borran se puede borrar: se quita RN3 y cambia CA7 | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Historia validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Implementada | Enric Miralles (redacción asistida por IA) |

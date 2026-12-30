# E04-HU05 — Cambiar los verbos de una ronda

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Implementada |
| Prioridad | Alta |
| Perfil | Profesor |
| Validada por | Enric Miralles (2026-12-30) |

## Historia

**Como** profesor, **quiero** añadir o quitar verbos de una ronda ya creada, sabiendo qué se perderá si ya hay pruebas
hechas, **para** corregir la lista de verbos o ajustarla sin hacerlo por descuido.

## Descripción

La lista de verbos define la prueba: las notas de las pruebas ya hechas solo son comparables si se hicieron con los
mismos verbos. Por eso, si el profesor cambia los verbos de una ronda que ya tiene pruebas hechas, esas pruebas se
borran, y antes de hacerlo se le avisa y debe confirmarlo. Las prácticas no se borran: se conserva su recuento. Si la
ronda no tiene pruebas, el cambio se hace sin aviso. Si las tiene, se avisa sea cual sea su situación, también si no ha
empezado porque se le ha retrasado el inicio (E04-HU04).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor añade y quita verbos de una ronda de un curso suyo activo, buscándolos en el catálogo como al crear la ronda (E04-HU01). |
| R2 | La ronda debe seguir teniendo al menos un verbo. |
| R3 | Si la ronda no tiene ninguna prueba hecha, los cambios se guardan sin aviso. |
| R4 | Si la ronda tiene pruebas hechas y el profesor cambia su lista de verbos, antes de guardar se le avisa de que se borrarán todas las pruebas de la ronda, con cuántas pruebas y de cuántos alumnos son. Debe confirmar para que se guarde y, si cancela, no cambia nada. |
| R5 | Al confirmar, se guardan los verbos nuevos y se borran todas las pruebas de la ronda, de todos los alumnos. |
| R6 | Las prácticas hechas se conservan y siguen contando en el recuento de la ronda. |
| R7 | Solo cuenta la lista que se guarda: si queda igual que la guardada, no es un cambio (no hay aviso ni se borra nada), aunque el profesor haya quitado y vuelto a poner verbos antes de guardar. |
| R8 | En la lista de verbos de la ronda, los verbos desactivados en el catálogo que la ronda ya conservaba (E12-HU06) se indican como tales. El profesor puede quitarlos, pero, una vez guardada la lista sin ellos, no puede volver a añadirlos. |
| R9 | Los verbos se editan en la misma pantalla que el nombre, las fechas y el máximo (E04-HU04). Si el profesor cancela un aviso, no se guarda ningún cambio. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Cualquier cambio en la lista de verbos (añadir o quitar) de una ronda con pruebas borra todas sus pruebas, no solo las de los verbos afectados. |
| RN2 | El borrado de pruebas no se puede deshacer. |
| RN3 | El aviso y la confirmación se piden siempre que la ronda tenga pruebas, sea activa, pasada o no empezada. |
| RN4 | Solo se pueden añadir verbos activos del catálogo (E12-HU06). |
| RN5 | Cambiar los verbos de una ronda puede cambiar qué verbos son nuevos en las demás (E04-HU03, RN5), pero no borra nada en ellas. |
| RN6 | En un curso finalizado no se pueden cambiar los verbos de sus rondas (E13-HU08), ni en los cursos de otros profesores. |
| RN7 | No se avisa a los alumnos. Dejan de ver las pruebas borradas en su historial y, si era su mejor nota, ya no cuenta. |
| RN8 | Al confirmar se borran todas las pruebas que haya en ese momento, también las enviadas después de mostrarse el aviso, sin volver a avisar. |
| RN9 | Una prueba en curso se descarta en cuanto se guarda un cambio de verbos (E07-HU03), aunque un cambio posterior deje la lista como estaba. |
| RN10 | Si se guarda dos veces desde dos pestañas, el segundo guardado sustituye al primero sin avisar de que la ronda había cambiado, aunque con ello se borren pruebas enviadas entre los dos. |

## Criterios de aceptación

### CA1: Cambio sin pruebas

- **Dado** una ronda mía que todavía no ha empezado
- **Cuando** añado dos verbos y quito uno y guardo
- **Entonces** la ronda tiene la lista nueva, sin ningún aviso

### CA2: Aviso con pruebas hechas

- **Dado** una ronda activa con cinco pruebas hechas por tres alumnos
- **Cuando** añado un verbo y pido guardar
- **Entonces** se me avisa de que se borrarán las cinco pruebas de los tres alumnos y se me pide confirmación

### CA3: Confirmar

- **Dado** que estoy viendo el aviso de borrado de pruebas
- **Cuando** confirmo
- **Entonces** la ronda tiene los verbos nuevos y ya no tiene ninguna prueba, y sus alumnos pueden hacer pruebas nuevas con la lista nueva

### CA4: Cancelar

- **Dado** que estoy viendo el aviso de borrado de pruebas
- **Cuando** cancelo
- **Entonces** la ronda conserva sus verbos y sus pruebas

### CA5: Las prácticas se conservan

- **Dado** una ronda con diez prácticas de un alumno
- **Cuando** cambio sus verbos y confirmo
- **Entonces** el alumno sigue teniendo diez prácticas en esa ronda

### CA6: Ronda sin pruebas pero con prácticas

- **Dado** una ronda activa con prácticas pero sin ninguna prueba
- **Cuando** cambio sus verbos
- **Entonces** se guarda sin aviso

### CA7: Sin cambio real

- **Dado** una ronda con pruebas
- **Cuando** abro la lista de verbos, quito un verbo, lo vuelvo a poner y guardo
- **Entonces** no se me avisa y no se borra ninguna prueba

### CA8: Quitar el último verbo

- **Dado** una ronda con un solo verbo
- **Cuando** lo quito e intento guardar
- **Entonces** se me indica que la ronda necesita al menos un verbo y no se guarda

### CA9: Verbo desactivado en la ronda

- **Dado** una ronda activa con un verbo que el administrador ha desactivado
- **Cuando** abro su lista de verbos
- **Entonces** el verbo aparece como desactivado y puedo quitarlo; una vez guardada la lista sin él, no puedo volver a añadirlo

### CA10: Ronda pasada con pruebas

- **Dado** una ronda pasada con pruebas hechas
- **Cuando** cambio sus verbos
- **Entonces** se me muestra el mismo aviso y, si confirmo, se borran sus pruebas

### CA11: Curso finalizado

- **Dado** una ronda de un curso mío finalizado
- **Cuando** busco cambiar sus verbos
- **Entonces** no puedo

### CA12: Ronda de otro profesor

- **Dado** una ronda de un curso de otro profesor, con pruebas hechas
- **Cuando** intento ver o cambiar sus verbos, también conociendo su dirección
- **Entonces** no veo sus verbos ni cuántas pruebas o alumnos tiene, no se cambia ni se borra nada y se me responde igual que si la ronda no existiera

### CA13: Sin confirmación

- **Dado** una ronda con pruebas hechas
- **Cuando** intento guardar otra lista de verbos sin haber confirmado el borrado
- **Entonces** no se cambian los verbos ni se borra ninguna prueba

### CA14: Añadir un verbo desactivado

- **Dado** una ronda mía y un verbo desactivado en el catálogo
- **Cuando** intento añadirlo aunque la pantalla no me lo ofrezca
- **Entonces** no se guarda el cambio ni se borra ninguna prueba

### CA15: Curso finalizado, sin pasar por la pantalla

- **Dado** una ronda de un curso mío finalizado
- **Cuando** intento cambiar sus verbos aunque la pantalla no me lo ofrezca
- **Entonces** no se cambia nada, no se borra ninguna prueba y se me indica que el curso está finalizado

### CA16: Ronda no empezada con pruebas

- **Dado** una ronda con pruebas cuyo inicio he retrasado a un día posterior a hoy
- **Cuando** cambio sus verbos
- **Entonces** se me avisa del borrado y se me pide confirmación

### CA17: Quitar y volver a poner un verbo desactivado

- **Dado** una ronda con pruebas y un verbo desactivado
- **Cuando** lo quito, lo vuelvo a marcar antes de guardar y guardo
- **Entonces** el verbo sigue en la ronda, no se me avisa y no se borra ninguna prueba

### CA18: Prueba enviada mientras veo el aviso

- **Dado** que estoy viendo el aviso de borrado de 5 pruebas y un alumno envía otra
- **Cuando** confirmo
- **Entonces** se borran las 6 pruebas, sin un aviso nuevo

### CA19: Volver a la lista anterior con una prueba en curso

- **Dado** un alumno con una prueba empezada en una ronda
- **Cuando** cambio sus verbos, guardo, vuelvo a dejarlos como estaban y guardo
- **Entonces** el alumno no puede enviar esa prueba

### CA20: Solo quitar verbos

- **Dado** una ronda con pruebas y varios verbos
- **Cuando** quito uno y pido guardar
- **Entonces** se me avisa del borrado y se me pide confirmación

### CA21: Sustituir un verbo por otro

- **Dado** una ronda con pruebas
- **Cuando** quito un verbo, añado otro y pido guardar
- **Entonces** se me avisa del borrado y se me pide confirmación

### CA22: Prácticas y pruebas en la misma ronda

- **Dado** una ronda con prácticas y pruebas
- **Cuando** cambio sus verbos y confirmo
- **Entonces** se borran las pruebas y se conservan las prácticas

### CA23: Cancelar descarta todo

- **Dado** una ronda con pruebas, en la que he cambiado el nombre y los verbos
- **Cuando** cancelo el aviso de borrado de pruebas
- **Entonces** no se guarda ni el nombre ni los verbos

## Fuera de alcance

- Cambiar el nombre, las fechas o el máximo de la prueba (E04-HU04).
- Borrar solo las pruebas de los verbos quitados o recalcularlas (no se hace: se borran todas).
- Cómo ve el alumno sus pruebas y su nota máxima (E08).

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué puede hacer el profesor con una ronda que ya tiene prácticas o pruebas? | Responsable de producto | Cambiar los verbos borra todas las pruebas de la ronda, con aviso y confirmación; las prácticas no se tocan (R4 a R6). |
| ¿Se borran las pruebas también si solo se añaden verbos? | Responsable de producto | Sí: cualquier cambio de la lista las borra (RN1). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU06) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el control de acceso a rondas ajenas (CA12) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el rechazo de los cambios que la pantalla no ofrece (CA13 a CA15) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Precisados cuándo se avisa (RN3), qué cuenta como cambio (R7, R8, CA9), qué pruebas se borran (RN8) y el descarte de la prueba en curso (RN9); añadidos CA16 a CA22 | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadidos la pantalla común con E04-HU04 y el guardado desde dos pestañas (R9, RN10, CA23) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Historia validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Implementada | Enric Miralles (redacción asistida por IA) |

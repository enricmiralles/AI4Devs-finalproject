# E04-HU04 — Cambiar el nombre, las fechas y el máximo de una ronda

| Campo | Valor |
|---|---|
| Épica | [E04 — Rondas](epica.md) |
| Estado | Implementada |
| Prioridad | Media |
| Perfil | Profesor |
| Validada por | Enric Miralles (2026-12-30) |

## Historia

**Como** profesor, **quiero** cambiar el nombre, las fechas y el máximo de verbos de la prueba de una ronda **para**
corregir un error o ajustar el calendario sin perder lo que mis alumnos ya han hecho.

## Descripción

El profesor puede cambiar estos tres datos de una ronda en cualquier momento, también cuando ya tiene prácticas o
pruebas, y también si la ronda es pasada (por ejemplo, para alargarla un día). Los resultados ya guardados se
conservan. La excepción es retrasar el inicio de una ronda ya empezada que conserva verbos desactivados: se le quitan,
con aviso y confirmación, y, si se queda sin ninguno, se borran sus prácticas y pruebas. Cambiar los verbos tiene su
propia historia (E04-HU05), aunque se hace en la misma pantalla.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | El profesor cambia el nombre, la fecha de inicio, la fecha de fin y el máximo de verbos de la prueba de una ronda de un curso suyo activo. |
| R2 | Puede quitar el máximo, de modo que la prueba incluya todos los verbos. |
| R3 | Se aplican las mismas validaciones que al crear la ronda (E04-HU01): nombre único en el curso, fin no anterior al inicio, máximo entero de 1 o más. |
| R4 | Al cambiar solo el nombre, las fechas o el máximo, no se muestra ningún aviso de pérdida de datos y no se borra ninguna práctica ni prueba, salvo en el caso de R6 y R7. |
| R5 | La situación de la ronda (no empezada, activa, pasada) se recalcula con las fechas nuevas. |
| R6 | Si el nuevo inicio hace que una ronda ya empezada pase a no empezada y conserva verbos desactivados, antes de guardar se avisa de qué verbos se le quitarán. Debe confirmar para que se guarde. |
| R7 | Si con ello la ronda se queda sin verbos, el aviso indica además que se borrarán sus prácticas y pruebas. |
| R8 | Estos datos y los verbos (E04-HU05) se editan en la misma pantalla. Si el profesor cancela un aviso, no se guarda ningún cambio. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Las prácticas y pruebas ya hechas se conservan al cambiar el nombre, las fechas o el máximo, también si con las fechas se quitan verbos desactivados y la ronda conserva alguno. Solo se borran si se queda sin verbos (RN9). |
| RN2 | El nuevo máximo solo afecta a las pruebas que se empiecen después del cambio: una prueba empezada antes mantiene sus verbos aunque se envíe después, y la nota de las pruebas ya hechas no cambia. |
| RN3 | Si se alargan las fechas de una ronda pasada y vuelve a estar activa, admite pruebas de nuevo, salvo que su curso esté finalizado. |
| RN4 | En un curso finalizado no se puede cambiar ninguna ronda (E13-HU08), ni en los cursos de otros profesores. |
| RN5 | Cambiar las fechas de una ronda puede cambiar qué verbos son nuevos en las demás (E04-HU03, RN5). No se borra nada por ello. |
| RN6 | No se avisa a los alumnos de los cambios. |
| RN7 | Si al cambiar el inicio la ronda pasa a no empezada, los alumnos dejan de verla, con sus notas, también en el historial. |
| RN8 | Si una ronda ya empezada pasa a no empezada, se le quitan los verbos desactivados que conservaba (E12-HU06). No vuelven aunque después se cambien otra vez las fechas. |
| RN9 | Una ronda que se queda sin verbos (E12-HU09) pierde sus prácticas y pruebas, y no se pueden recuperar. |
| RN10 | Si se guarda dos veces desde dos pestañas, el segundo guardado sustituye al primero sin avisar de que la ronda había cambiado, aunque con ello se borren pruebas enviadas entre los dos. |

## Criterios de aceptación

### CA1: Cambiar el nombre

- **Dado** una ronda mía con pruebas hechas
- **Cuando** cambio solo su nombre y guardo
- **Entonces** el nombre cambia, sin ningún aviso, y las pruebas se conservan

### CA2: Cambiar las fechas

- **Dado** una ronda activa con prácticas y pruebas
- **Cuando** alargo su fecha de fin y guardo
- **Entonces** la ronda sigue activa más días y se conservan las prácticas y las pruebas

### CA3: Reabrir una ronda pasada

- **Dado** una ronda pasada de un curso activo
- **Cuando** pongo una fecha de fin posterior a hoy
- **Entonces** la ronda vuelve a estar activa y los alumnos pueden volver a hacer pruebas

### CA4: Cambiar el máximo

- **Dado** una ronda con un máximo de 10 verbos
- **Cuando** lo cambio a 15 y guardo
- **Entonces** las pruebas siguientes usan 15 como máximo y las ya hechas conservan su nota

### CA5: Quitar el máximo

- **Dado** una ronda con máximo de verbos
- **Cuando** lo quito y guardo
- **Entonces** las pruebas siguientes incluyen todos los verbos de la ronda

### CA6: Nombre repetido

- **Dado** dos rondas de mi curso, «Semana 1» y «Semana 2»
- **Cuando** llamo a la segunda «Semana 1»
- **Entonces** se me indica que el nombre ya existe en el curso y no se guarda el cambio

### CA7: Fechas incoherentes

- **Dado** una ronda mía
- **Cuando** pongo un fin anterior a su inicio
- **Entonces** se me indica el error y no se guarda

### CA8: Curso finalizado

- **Dado** una ronda de un curso mío finalizado
- **Cuando** busco cambiar su nombre, sus fechas o su máximo
- **Entonces** no puedo

### CA9: Adelantar el inicio de una ronda con pruebas

- **Dado** una ronda activa con pruebas hechas
- **Cuando** cambio su fecha de inicio a un día posterior a hoy
- **Entonces** la ronda pasa a no empezada, no se borra ninguna práctica ni prueba, y los alumnos no pueden practicar ni hacer pruebas hasta que llegue la fecha

### CA10: Ronda de otro profesor

- **Dado** una ronda de un curso de otro profesor
- **Cuando** intento cambiar su nombre, sus fechas o su máximo, también conociendo su dirección
- **Entonces** no veo sus datos, no se cambia nada y se me responde igual que si la ronda no existiera

### CA11: Curso finalizado, sin pasar por la pantalla

- **Dado** una ronda de un curso mío finalizado
- **Cuando** intento cambiar su nombre, sus fechas o su máximo aunque la pantalla no me lo ofrezca
- **Entonces** no se cambia nada y se me indica que el curso está finalizado

### CA12: Máximo con una prueba empezada

- **Dado** un alumno con una prueba empezada en una ronda con un máximo de 10 verbos
- **Cuando** cambio el máximo a 5 y después el alumno la envía
- **Entonces** la prueba se corrige y se guarda con los verbos con que se empezó

### CA13: El alumno deja de ver una ronda no empezada

- **Dado** una ronda con pruebas de un alumno
- **Cuando** retraso su inicio a un día posterior a hoy
- **Entonces** el alumno no ve la ronda ni sus notas, tampoco en el historial

### CA14: Verbo desactivado en una ronda que pasa a no empezada

- **Dado** una ronda activa con pruebas y varios verbos, uno de ellos desactivado
- **Cuando** retraso su inicio a un día posterior a hoy y pido guardar
- **Entonces** se me avisa de qué verbo se quitará y, si confirmo, deja de estar en la ronda y se conservan sus prácticas y pruebas

### CA15: Cambiar mayúsculas o acentos de su propio nombre

- **Dado** una ronda mía llamada «semana 1»
- **Cuando** la llamo «Semana 1»
- **Entonces** el cambio se guarda

### CA16: Nombre repetido con acentos o espacios

- **Dado** dos rondas de mi curso, «Semana 1» y «Semana 2»
- **Cuando** llamo a la segunda « Sémana 1 »
- **Entonces** se me indica que el nombre ya existe en el curso y no se guarda

### CA17: Nombre no válido

- **Dado** una ronda mía
- **Cuando** dejo el nombre vacío, formado solo por espacios o con más de 100 caracteres
- **Entonces** se me indica el error y no se guarda

### CA18: Fecha sin indicar

- **Dado** una ronda mía
- **Cuando** dejo sin indicar la fecha de inicio o la de fin
- **Entonces** se me indica el error y no se guarda

### CA19: Máximo no válido

- **Dado** una ronda mía
- **Cuando** indico como máximo 0, un número negativo o uno con decimales
- **Entonces** se me indica el error y no se guarda

### CA20: Máximo mayor que la ronda

- **Dado** una ronda de 8 verbos sin máximo
- **Cuando** le pongo un máximo de 10
- **Entonces** se guarda y las pruebas siguientes incluyen los 8 verbos

### CA21: Ronda de un solo día que termina hoy

- **Dado** una ronda activa
- **Cuando** pongo hoy como fecha de inicio y de fin
- **Entonces** se guarda y la ronda sigue activa hasta el final del día

### CA22: Acortar una ronda activa

- **Dado** una ronda activa con prácticas y pruebas
- **Cuando** pongo como fecha de fin el día de ayer
- **Entonces** la ronda pasa a pasada y no se borra nada

### CA23: Cambian los verbos nuevos de otra ronda

- **Dado** «Semana 1» y una posterior «Semana 2», las dos con *eat*
- **Cuando** cambio el inicio de «Semana 1» a una fecha posterior al de «Semana 2»
- **Entonces** en «Semana 2» *eat* aparece como nuevo

### CA24: La ronda se queda sin verbos

- **Dado** una ronda activa con prácticas y pruebas cuyos verbos están todos desactivados
- **Cuando** retraso su inicio a un día posterior a hoy y confirmo el aviso, que me indica que se borrarán sus prácticas y pruebas
- **Entonces** la ronda queda sin verbos y sin prácticas ni pruebas

### CA25: Cancelar el aviso

- **Dado** una ronda activa con un verbo desactivado, en la que he cambiado el nombre y retrasado el inicio
- **Cuando** cancelo el aviso
- **Entonces** no se guarda ningún cambio

### CA26: Guardar desde dos pestañas

- **Dado** la misma ronda abierta en dos pestañas
- **Cuando** guardo en una y después en la otra
- **Entonces** queda lo guardado en la segunda, sin avisarme de que la ronda había cambiado

## Fuera de alcance

- Cambiar los verbos de la ronda (E04-HU05).
- Mover una ronda a otro curso.

## Decisiones relacionadas

- [ADR-N-0028: Rondas: edición, borrado con actividad, verbos desactivados y rondas sin verbos](../../adr-negocio.md#adr-n-0028-rondas-edición-borrado-con-actividad-verbos-desactivados-y-rondas-sin-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Qué puede hacer el profesor con una ronda que ya tiene prácticas o pruebas? | Responsable de producto | Puede cambiar el nombre y las fechas sin aviso; solo cambiar los verbos borra pruebas y exige confirmación (R4, E04-HU05). |
| ¿Se puede mover el inicio de una ronda ya empezada a una fecha futura? | Responsable de producto | Sí, sin borrar nada (CA9). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E13 (E13-HU08) por [ADR-N-0026](../../adr-negocio.md#adr-n-0026-la-gestión-de-cursos-se-aplaza-primera-fase-con-un-curso-de-pruebas), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el control de acceso a rondas ajenas (CA10) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadido el rechazo del cambio en un curso finalizado (CA11) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Precisado el alcance del nuevo máximo (RN2); añadidos el efecto de volver a no empezada (RN7, RN8, CA13, CA14) y los casos límite (CA8, CA12 a CA23) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Añadidos el aviso al quitarse verbos desactivados, el borrado si la ronda se queda sin verbos, la pantalla común y el guardado desde dos pestañas (R6 a R8, RN9, RN10, CA14, CA24 a CA26) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Historia validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Enlace actualizado a ADR-N-0028, que sustituye a ADR-N-0027, sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Implementada | Enric Miralles (redacción asistida por IA) |

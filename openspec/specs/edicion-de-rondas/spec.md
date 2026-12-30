# edicion-de-rondas Specification

## Purpose

Define cómo un profesor cambia el nombre, las fechas y el máximo de verbos de una ronda suya y qué efectos tiene. Origen: E04-HU04.

## Requirements

### Requirement: Cambiar los datos de una ronda
El profesor SHALL poder cambiar nombre, fecha de inicio, fecha de fin y máximo de una ronda de un curso suyo activo, y quitar el máximo (R1, R2). Cambiar solo estos datos SHALL NOT pedir aviso de pérdida ni borrar prácticas o pruebas, salvo los verbos desactivados (R4). SHALL NOT avisarse a los alumnos (RN6).

#### Scenario: CA1 Cambiar el nombre
- **GIVEN** una ronda mía con pruebas hechas
- **WHEN** cambio solo su nombre y guardo
- **THEN** el nombre cambia, sin ningún aviso, y las pruebas se conservan

#### Scenario: CA2 Cambiar las fechas
- **GIVEN** una ronda activa con prácticas y pruebas
- **WHEN** alargo su fecha de fin y guardo
- **THEN** la ronda sigue activa más días y se conservan las prácticas y las pruebas

#### Scenario: CA4 Cambiar el máximo
- **GIVEN** una ronda con un máximo de 10 verbos
- **WHEN** lo cambio a 15 y guardo
- **THEN** las pruebas siguientes usan 15 como máximo y las ya hechas conservan su nota

#### Scenario: CA5 Quitar el máximo
- **GIVEN** una ronda con máximo de verbos
- **WHEN** lo quito y guardo
- **THEN** las pruebas siguientes incluyen todos los verbos de la ronda

### Requirement: Validación de los datos
SHALL aplicarse las validaciones de la creación: nombre obligatorio, de 100 caracteres como máximo y único en el curso sin distinguir mayúsculas ni acentos, fechas obligatorias con el fin no anterior al inicio y máximo entero de 1 o más (R3). Si algo no es válido, SHALL NOT guardarse ningún cambio.

#### Scenario: CA6 Nombre repetido
- **GIVEN** dos rondas de mi curso, «Semana 1» y «Semana 2»
- **WHEN** llamo a la segunda «Semana 1»
- **THEN** se me indica que el nombre ya existe en el curso y no se guarda el cambio

#### Scenario: CA7 Fechas incoherentes
- **GIVEN** una ronda mía
- **WHEN** pongo un fin anterior a su inicio
- **THEN** se me indica el error y no se guarda

#### Scenario: CA15 Cambiar mayúsculas o acentos de su propio nombre
- **GIVEN** una ronda mía llamada «semana 1»
- **WHEN** la llamo «Semana 1»
- **THEN** el cambio se guarda

#### Scenario: CA16 Nombre repetido con acentos o espacios
- **GIVEN** dos rondas de mi curso, «Semana 1» y «Semana 2»
- **WHEN** llamo a la segunda « Sémana 1 »
- **THEN** se me indica que el nombre ya existe en el curso y no se guarda

#### Scenario: CA17 Nombre no válido
- **GIVEN** una ronda mía
- **WHEN** dejo el nombre vacío, formado solo por espacios o con más de 100 caracteres
- **THEN** se me indica el error y no se guarda

#### Scenario: CA18 Fecha sin indicar
- **GIVEN** una ronda mía
- **WHEN** dejo sin indicar la fecha de inicio o la de fin
- **THEN** se me indica el error y no se guarda

#### Scenario: CA19 Máximo no válido
- **GIVEN** una ronda mía
- **WHEN** indico como máximo 0, un número negativo o uno con decimales
- **THEN** se me indica el error y no se guarda

#### Scenario: CA20 Máximo mayor que la ronda
- **GIVEN** una ronda de 8 verbos sin máximo
- **WHEN** le pongo un máximo de 10
- **THEN** se guarda y las pruebas siguientes incluyen los 8 verbos

### Requirement: Situación según las fechas nuevas
La situación de la ronda SHALL recalcularse con las fechas nuevas (R5, RN3, RN7).

#### Scenario: CA3 Reabrir una ronda pasada
- **GIVEN** una ronda pasada de un curso activo
- **WHEN** pongo una fecha de fin posterior a hoy
- **THEN** la ronda vuelve a estar activa y los alumnos pueden volver a hacer pruebas

#### Scenario: CA9 Adelantar el inicio de una ronda con pruebas
- **GIVEN** una ronda activa con pruebas hechas
- **WHEN** cambio su fecha de inicio a un día posterior a hoy
- **THEN** la ronda pasa a no empezada, no se borra ninguna práctica ni prueba, y los alumnos no pueden practicar ni hacer pruebas hasta que llegue la fecha

#### Scenario: CA13 El alumno deja de ver una ronda no empezada
- **GIVEN** una ronda con pruebas de un alumno
- **WHEN** retraso su inicio a un día posterior a hoy
- **THEN** el alumno no ve la ronda ni sus notas, tampoco en el historial

#### Scenario: CA21 Ronda de un solo día que termina hoy
- **GIVEN** una ronda activa
- **WHEN** pongo hoy como fecha de inicio y de fin
- **THEN** se guarda y la ronda sigue activa hasta el final del día

#### Scenario: CA22 Acortar una ronda activa
- **GIVEN** una ronda activa con prácticas y pruebas
- **WHEN** pongo como fecha de fin el día de ayer
- **THEN** la ronda pasa a pasada y no se borra nada

### Requirement: Efecto del máximo en las pruebas
El máximo nuevo SHALL afectar solo a las pruebas que se empiecen después del cambio (RN2).

#### Scenario: CA12 Máximo con una prueba empezada
- **GIVEN** un alumno con una prueba empezada en una ronda con un máximo de 10 verbos
- **WHEN** cambio el máximo a 5 y después el alumno la envía
- **THEN** la prueba se corrige y se guarda con los verbos con que se empezó

### Requirement: Verbos nuevos tras cambiar fechas
Los verbos nuevos de las demás rondas SHALL reflejar las fechas cambiadas, sin borrar nada (RN5).

#### Scenario: CA23 Cambian los verbos nuevos de otra ronda
- **GIVEN** «Semana 1» y una posterior «Semana 2», las dos con *eat*
- **WHEN** cambio el inicio de «Semana 1» a una fecha posterior al de «Semana 2»
- **THEN** en «Semana 2» *eat* aparece como nuevo

### Requirement: Verbos desactivados al volver a no empezada
Si una ronda ya empezada pasa a no empezada, SHALL avisarse de los verbos desactivados que se quitarán y SHALL exigirse confirmación (R6, RN8). Si conserva alguno, SHALL conservar prácticas y pruebas (RN1). Si se queda sin verbos, el aviso SHALL indicarlo y al confirmar SHALL borrarse prácticas y pruebas (R7, RN9).

#### Scenario: CA14 Verbo desactivado en una ronda que pasa a no empezada
- **GIVEN** una ronda activa con pruebas y varios verbos, uno de ellos desactivado
- **WHEN** retraso su inicio a un día posterior a hoy y pido guardar
- **THEN** se me avisa de qué verbo se quitará y, si confirmo, deja de estar en la ronda y se conservan sus prácticas y pruebas

#### Scenario: CA24 La ronda se queda sin verbos
- **GIVEN** una ronda activa con prácticas y pruebas cuyos verbos están todos desactivados
- **WHEN** retraso su inicio a un día posterior a hoy y confirmo el aviso, que me indica que se borrarán sus prácticas y pruebas
- **THEN** la ronda queda sin verbos y sin prácticas ni pruebas

### Requirement: Guardado conjunto
Estos datos y los verbos SHALL guardarse juntos: si se cancela un aviso, SHALL NOT guardarse nada (R8). Un segundo guardado SHALL sustituir al anterior sin avisar de que la ronda había cambiado (RN10).

#### Scenario: CA25 Cancelar el aviso
- **GIVEN** una ronda activa con un verbo desactivado, en la que he cambiado el nombre y retrasado el inicio
- **WHEN** cancelo el aviso
- **THEN** no se guarda ningún cambio

#### Scenario: CA26 Guardar desde dos pestañas
- **GIVEN** la misma ronda abierta en dos pestañas
- **WHEN** guardo en una y después en la otra
- **THEN** queda lo guardado en la segunda, sin avisarme de que la ronda había cambiado

### Requirement: Permisos para cambiar una ronda
Solo el profesor del curso SHALL poder cambiar la ronda, y solo con el curso sin finalizar (RN4). Una ronda ajena SHALL responderse como inexistente.

#### Scenario: CA8 Curso finalizado
- **GIVEN** una ronda de un curso mío finalizado
- **WHEN** busco cambiar su nombre, sus fechas o su máximo
- **THEN** no puedo

#### Scenario: CA10 Ronda de otro profesor
- **GIVEN** una ronda de un curso de otro profesor
- **WHEN** intento cambiar su nombre, sus fechas o su máximo, también conociendo su dirección
- **THEN** no veo sus datos, no se cambia nada y se me responde igual que si la ronda no existiera

#### Scenario: CA11 Curso finalizado, sin pasar por la pantalla
- **GIVEN** una ronda de un curso mío finalizado
- **WHEN** intento cambiar su nombre, sus fechas o su máximo aunque la pantalla no me lo ofrezca
- **THEN** no se cambia nada y se me indica que el curso está finalizado

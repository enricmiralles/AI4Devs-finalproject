# borrado-de-rondas Specification

## Purpose

Define cómo un profesor borra una ronda suya, tenga o no actividad, y qué se pierde al hacerlo. Origen: E04-HU06.

## Requirements

### Requirement: Borrar una ronda
El profesor SHALL poder borrar una ronda de un curso suyo activo, sea cual sea su situación, tras confirmarlo (R1, R4). La ronda SHALL desaparecer para todos, su nombre SHALL quedar libre y SHALL NOT avisarse a los alumnos (R2, RN7).

#### Scenario: CA1 Borrar una ronda sin actividad
- **GIVEN** una ronda mía no empezada, sin prácticas ni pruebas
- **WHEN** la borro y confirmo
- **THEN** desaparece de la lista de rondas del curso

#### Scenario: CA2 Ronda activa sin actividad
- **GIVEN** una ronda activa en la que ningún alumno ha hecho nada
- **WHEN** la borro y confirmo
- **THEN** desaparece de la lista del curso y de lo que ven los alumnos

#### Scenario: CA6 Nombre libre
- **GIVEN** una ronda «Semana 4» que acabo de borrar
- **WHEN** creo otra ronda llamada «Semana 4» en el mismo curso
- **THEN** se crea sin problema

### Requirement: Advertencia con actividad
Con prácticas o pruebas, SHALL advertirse de cuántas se borrarán y de que se puede bloquear la ronda cambiando sus fechas, y SHALL exigirse confirmación (R3, R5).

#### Scenario: CA3 Advertencia con actividad
- **GIVEN** una ronda con doce prácticas y cinco pruebas
- **WHEN** pido borrarla
- **THEN** se me advierte de que tiene actividad y de que se borrarán doce prácticas y cinco pruebas, se me indica que puedo bloquearla cambiando sus fechas y se me pide confirmación

#### Scenario: CA5 Cancelar
- **GIVEN** que estoy borrando una ronda, con o sin actividad
- **WHEN** cancelo
- **THEN** la ronda sigue en la lista, con sus prácticas y pruebas

#### Scenario: CA9 Sin confirmación
- **GIVEN** una ronda mía con alguna práctica o prueba
- **WHEN** intento borrarla sin haber confirmado la advertencia
- **THEN** la ronda no se borra y se conservan sus prácticas y pruebas

### Requirement: Borrado de la actividad
Al confirmar SHALL borrarse la ronda con todas las prácticas y pruebas que haya en ese momento, sin advertir de nuevo (R6, RN5).

#### Scenario: CA4 Borrar una ronda con actividad
- **GIVEN** que estoy viendo la advertencia de borrado de una ronda con actividad
- **WHEN** confirmo
- **THEN** la ronda desaparece, con sus prácticas y pruebas, y los alumnos no la ven ni en el historial

#### Scenario: CA11 Actividad posterior a la advertencia
- **GIVEN** que estoy viendo la advertencia de borrado y un alumno envía otra prueba
- **WHEN** confirmo
- **THEN** se borra también esa prueba, sin una advertencia nueva

### Requirement: Actividad a medias
Una práctica o prueba a medias en una ronda borrada SHALL NOT poder enviarse ni guardarse (RN6).

#### Scenario: CA12 Prueba a medias en una ronda borrada
- **GIVEN** un alumno con una prueba empezada en una ronda
- **WHEN** borro la ronda y después el alumno intenta enviarla
- **THEN** no se corrige ni se guarda

### Requirement: El curso tras borrar sus rondas
Las rondas borradas SHALL NOT impedir borrar el curso.

#### Scenario: CA7 El curso se puede borrar
- **GIVEN** un curso mío sin alumnos, ni actuales ni dados de baja, con una sola ronda
- **WHEN** borro la ronda y busco la opción de borrar el curso
- **THEN** la tengo disponible

### Requirement: Permisos para borrar una ronda
Solo el profesor del curso, con el curso sin finalizar, SHALL poder borrarla (RN4). Una ronda ajena SHALL responderse como inexistente, sin revelar si tiene actividad.

#### Scenario: CA8 Ronda de otro profesor
- **GIVEN** una ronda de un curso de otro profesor
- **WHEN** intento borrarla, también conociendo su dirección
- **THEN** no se borra y se me responde igual que si la ronda no existiera, sin saber si tiene actividad

#### Scenario: CA10 Curso finalizado, sin pasar por la pantalla
- **GIVEN** una ronda de un curso mío finalizado
- **WHEN** intento borrarla aunque la pantalla no me lo ofrezca
- **THEN** no se borra y se me indica que el curso está finalizado

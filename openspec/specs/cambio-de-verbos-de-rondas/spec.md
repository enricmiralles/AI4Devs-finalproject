# cambio-de-verbos-de-rondas Specification

## Purpose

Define cómo un profesor cambia la lista de verbos de una ronda, cuándo se le avisa y qué se borra. Origen: E04-HU05.

## Requirements

### Requirement: Cambiar la lista de verbos
El profesor SHALL poder añadir y quitar verbos de una ronda de un curso suyo activo (R1). La ronda SHALL conservar al menos un verbo (R2) y solo SHALL poder añadirse verbos activos (RN4).

#### Scenario: CA8 Quitar el último verbo
- **GIVEN** una ronda con un solo verbo
- **WHEN** lo quito e intento guardar
- **THEN** se me indica que la ronda necesita al menos un verbo y no se guarda

#### Scenario: CA14 Añadir un verbo desactivado
- **GIVEN** una ronda mía y un verbo desactivado en el catálogo
- **WHEN** intento añadirlo aunque la pantalla no me lo ofrezca
- **THEN** no se guarda el cambio ni se borra ninguna prueba

### Requirement: Guardado sin aviso
Sin pruebas en la ronda, el cambio SHALL guardarse sin aviso, aunque tenga prácticas (R3).

#### Scenario: CA1 Cambio sin pruebas
- **GIVEN** una ronda mía que todavía no ha empezado
- **WHEN** añado dos verbos y quito uno y guardo
- **THEN** la ronda tiene la lista nueva, sin ningún aviso

#### Scenario: CA6 Ronda sin pruebas pero con prácticas
- **GIVEN** una ronda activa con prácticas pero sin ninguna prueba
- **WHEN** cambio sus verbos
- **THEN** se guarda sin aviso

### Requirement: Aviso y confirmación del borrado de pruebas
Con pruebas y la lista cambiada, SHALL avisarse de cuántas pruebas y de cuántos alumnos se borrarán, sea cual sea la situación de la ronda, y SHALL exigirse confirmación (R4, RN1, RN3). Sin ella SHALL NOT cambiar nada.

#### Scenario: CA2 Aviso con pruebas hechas
- **GIVEN** una ronda activa con cinco pruebas hechas por tres alumnos
- **WHEN** añado un verbo y pido guardar
- **THEN** se me avisa de que se borrarán las cinco pruebas de los tres alumnos y se me pide confirmación

#### Scenario: CA4 Cancelar
- **GIVEN** que estoy viendo el aviso de borrado de pruebas
- **WHEN** cancelo
- **THEN** la ronda conserva sus verbos y sus pruebas

#### Scenario: CA10 Ronda pasada con pruebas
- **GIVEN** una ronda pasada con pruebas hechas
- **WHEN** cambio sus verbos
- **THEN** se me muestra el mismo aviso y, si confirmo, se borran sus pruebas

#### Scenario: CA13 Sin confirmación
- **GIVEN** una ronda con pruebas hechas
- **WHEN** intento guardar otra lista de verbos sin haber confirmado el borrado
- **THEN** no se cambian los verbos ni se borra ninguna prueba

#### Scenario: CA16 Ronda no empezada con pruebas
- **GIVEN** una ronda con pruebas cuyo inicio he retrasado a un día posterior a hoy
- **WHEN** cambio sus verbos
- **THEN** se me avisa del borrado y se me pide confirmación

#### Scenario: CA20 Solo quitar verbos
- **GIVEN** una ronda con pruebas y varios verbos
- **WHEN** quito uno y pido guardar
- **THEN** se me avisa del borrado y se me pide confirmación

#### Scenario: CA21 Sustituir un verbo por otro
- **GIVEN** una ronda con pruebas
- **WHEN** quito un verbo, añado otro y pido guardar
- **THEN** se me avisa del borrado y se me pide confirmación

### Requirement: Borrado al confirmar
Al confirmar SHALL guardarse la lista y borrarse todas las pruebas que haya en ese momento, sin volver a avisar (R5, RN8), y SHALL conservarse las prácticas (R6).

#### Scenario: CA3 Confirmar
- **GIVEN** que estoy viendo el aviso de borrado de pruebas
- **WHEN** confirmo
- **THEN** la ronda tiene los verbos nuevos y ya no tiene ninguna prueba, y sus alumnos pueden hacer pruebas nuevas con la lista nueva

#### Scenario: CA5 Las prácticas se conservan
- **GIVEN** una ronda con diez prácticas de un alumno
- **WHEN** cambio sus verbos y confirmo
- **THEN** el alumno sigue teniendo diez prácticas en esa ronda

#### Scenario: CA18 Prueba enviada mientras veo el aviso
- **GIVEN** que estoy viendo el aviso de borrado de 5 pruebas y un alumno envía otra
- **WHEN** confirmo
- **THEN** se borran las 6 pruebas, sin un aviso nuevo

#### Scenario: CA22 Prácticas y pruebas en la misma ronda
- **GIVEN** una ronda con prácticas y pruebas
- **WHEN** cambio sus verbos y confirmo
- **THEN** se borran las pruebas y se conservan las prácticas

### Requirement: Qué cuenta como cambio
Solo SHALL contar la lista que se guarda: si queda igual, SHALL NOT avisarse ni borrarse nada (R7).

#### Scenario: CA7 Sin cambio real
- **GIVEN** una ronda con pruebas
- **WHEN** abro la lista de verbos, quito un verbo, lo vuelvo a poner y guardo
- **THEN** no se me avisa y no se borra ninguna prueba

#### Scenario: CA17 Quitar y volver a poner un verbo desactivado
- **GIVEN** una ronda con pruebas y un verbo desactivado
- **WHEN** lo quito, lo vuelvo a marcar antes de guardar y guardo
- **THEN** el verbo sigue en la ronda, no se me avisa y no se borra ninguna prueba

### Requirement: Prueba en curso
Una prueba en curso SHALL quedar descartada en cuanto se guarde un cambio de verbos (RN9).

#### Scenario: CA19 Volver a la lista anterior con una prueba en curso
- **GIVEN** un alumno con una prueba empezada en una ronda
- **WHEN** cambio sus verbos, guardo, vuelvo a dejarlos como estaban y guardo
- **THEN** el alumno no puede enviar esa prueba

### Requirement: Verbos desactivados de la ronda
Los verbos desactivados que la ronda conserva SHALL señalarse y poder quitarse; guardada la lista sin ellos, SHALL NOT poder añadirse (R8).

#### Scenario: CA9 Verbo desactivado en la ronda
- **GIVEN** una ronda activa con un verbo que el administrador ha desactivado
- **WHEN** abro su lista de verbos
- **THEN** el verbo aparece como desactivado y puedo quitarlo; una vez guardada la lista sin él, no puedo volver a añadirlo

### Requirement: Cancelar descarta todo
Si se cancela el aviso, SHALL NOT guardarse ningún cambio de la pantalla (R9).

#### Scenario: CA23 Cancelar descarta todo
- **GIVEN** una ronda con pruebas, en la que he cambiado el nombre y los verbos
- **WHEN** cancelo el aviso de borrado de pruebas
- **THEN** no se guarda ni el nombre ni los verbos

### Requirement: Permisos para cambiar los verbos
Solo el profesor del curso, con el curso sin finalizar, SHALL poder cambiar los verbos (RN6). Una ronda ajena SHALL responderse como inexistente, sin revelar verbos ni recuentos.

#### Scenario: CA11 Curso finalizado
- **GIVEN** una ronda de un curso mío finalizado
- **WHEN** busco cambiar sus verbos
- **THEN** no puedo

#### Scenario: CA12 Ronda de otro profesor
- **GIVEN** una ronda de un curso de otro profesor, con pruebas hechas
- **WHEN** intento ver o cambiar sus verbos, también conociendo su dirección
- **THEN** no veo sus verbos ni cuántas pruebas o alumnos tiene, no se cambia ni se borra nada y se me responde igual que si la ronda no existiera

#### Scenario: CA15 Curso finalizado, sin pasar por la pantalla
- **GIVEN** una ronda de un curso mío finalizado
- **WHEN** intento cambiar sus verbos aunque la pantalla no me lo ofrezca
- **THEN** no se cambia nada, no se borra ninguna prueba y se me indica que el curso está finalizado

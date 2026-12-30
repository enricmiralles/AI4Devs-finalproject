# consulta-de-rondas-alumno Specification

## Purpose

Qué puede consultar el alumno de las rondas de su curso activo: cuáles ve, en qué situación están y qué verbos tienen.

## Requirements

### Requirement: Lista de rondas del alumno
El alumno SHALL ver las rondas ya empezadas de su curso activo, separadas en activas y pasadas, cada grupo de la más
reciente a la más antigua (R1), con su nombre, fecha de inicio, fecha de fin y situación (R2, RN1). SHALL NOT ver las que
no han empezado ni las que no tienen verbos (R4).

#### Scenario: CA1 Lista de rondas
- **GIVEN** un alumno de un curso con una ronda activa, una pasada y una que empieza la semana próxima
- **WHEN** consulta las rondas de su curso
- **THEN** ve la activa y la pasada, con su nombre y sus fechas, y no ve la próxima

#### Scenario: CA5 Ronda sin verbos
- **GIVEN** una ronda que ha empezado pero se ha quedado sin verbos
- **WHEN** el alumno consulta las rondas de su curso
- **THEN** no aparece en su lista

#### Scenario: CA7 Sin rondas
- **GIVEN** un alumno cuyo curso todavía no tiene rondas empezadas
- **WHEN** consulta sus rondas
- **THEN** se le indica que todavía no tiene rondas

### Requirement: Verbos de una ronda para el alumno
Al abrir una ronda el alumno SHALL ver todos sus verbos actuales en orden alfabético del infinitivo, con infinitivo,
pasado simple, participio y traducción (R3, R5, RN2, RN5).

#### Scenario: CA2 Verbos de una ronda
- **GIVEN** una ronda activa con los verbos *go*, *be* y *take*
- **WHEN** el alumno la abre
- **THEN** ve *be*, *go* y *take*, en este orden, con su infinitivo, pasado simple, participio y traducción

#### Scenario: CA3 Ronda pasada
- **GIVEN** una ronda que terminó la semana pasada
- **WHEN** el alumno la consulta
- **THEN** la ve como pasada, con sus verbos

#### Scenario: CA4 Máximo de la prueba
- **GIVEN** una ronda de veinte verbos con un máximo de diez en la prueba
- **WHEN** el alumno abre la ronda
- **THEN** ve los veinte verbos

#### Scenario: CA6 Cambio de verbos por el profesor
- **GIVEN** que el profesor ha quitado un verbo de una ronda activa
- **WHEN** el alumno la consulta
- **THEN** ya no ve ese verbo

### Requirement: Curso finalizado
Las rondas empezadas de un curso finalizado SHALL considerarse pasadas, sin pruebas (RN3). Sin curso activo, el alumno
SHALL NOT ver rondas en esta consulta (R7).

#### Scenario: R7 Sin curso activo
- **GIVEN** un alumno cuyo único curso ha sido finalizado
- **WHEN** consulta las rondas como alumno
- **THEN** no ve ninguna

### Requirement: Solo las rondas del propio curso
El alumno SHALL ver solo las rondas de su curso (RN4).

#### Scenario: CA9 Rondas de otro curso
- **GIVEN** un alumno de un curso
- **WHEN** consulta rondas
- **THEN** solo ve las de su curso

#### Scenario: CA11 Abrir una ronda ajena
- **GIVEN** una persona que no es el profesor del curso de una ronda ni alumno en activo de ese curso
- **WHEN** intenta abrirla, también conociendo su dirección
- **THEN** no ve sus datos ni sus verbos y se le responde igual que si la ronda no existiera

#### Scenario: CA12 Abrir una ronda que todavía no puede ver
- **GIVEN** un alumno de un curso con una ronda que no ha empezado o que está sin verbos
- **WHEN** intenta abrirla conociendo su dirección
- **THEN** no ve sus datos ni sus verbos y se le responde igual que si la ronda no existiera

### Requirement: Campos de resultados
De cada ronda SHALL mostrarse los campos de número de prácticas, número de pruebas y nota máxima, sin valor (R8).

#### Scenario: CA10 Campos de resultados vacíos
- **GIVEN** una ronda de mi curso
- **WHEN** la consulto
- **THEN** veo los campos de prácticas, pruebas y nota máxima, todavía sin valor

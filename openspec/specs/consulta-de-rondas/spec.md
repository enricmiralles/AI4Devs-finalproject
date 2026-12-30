# consulta-de-rondas Specification

## Purpose

Define qué ve el profesor de las rondas de sus cursos y cómo se calculan su situación y sus verbos nuevos. Origen:
E04-HU03.

## Requirements

### Requirement: Lista de rondas del curso
El profesor SHALL ver las rondas de cada curso suyo, activo o finalizado, por fecha de inicio de la más reciente a la más
antigua (R1) y, con la misma fecha, la creada más tarde primero (R7). De cada una SHALL ver nombre, fechas, situación, número
de verbos y máximo de la prueba, o «todos» (R2).

#### Scenario: CA1 Lista de rondas
- **GIVEN** un curso mío con tres rondas
- **WHEN** abro el curso
- **THEN** veo las tres, de la más reciente a la más antigua, con su nombre, fechas, situación, número de verbos y máximo

#### Scenario: CA8 Máximo sin indicar
- **GIVEN** una ronda sin máximo
- **WHEN** consulto la lista
- **THEN** el máximo aparece como «todos»

#### Scenario: CA10 Misma fecha de inicio
- **GIVEN** dos rondas de mi curso con la misma fecha de inicio
- **WHEN** consulto la lista
- **THEN** aparece primero la que creé más tarde

#### Scenario: CA7 Curso sin rondas
- **GIVEN** un curso mío sin rondas
- **WHEN** lo abro
- **THEN** se me indica que no tiene rondas y se me ofrece crear la primera

### Requirement: Situación de una ronda
Una ronda SHALL estar no empezada antes de su inicio, activa entre sus fechas, ambas incluidas, y pasada después (RN1). En un
curso finalizado SHALL mostrarse como pasada, o como no abierta si no había empezado; sin verbos, como sin verbos (RN2).

#### Scenario: CA2 Situación de cada ronda
- **GIVEN** una ronda que empieza mañana, otra que termina hoy y otra que terminó ayer
- **WHEN** consulto la lista
- **THEN** aparecen como no empezada, activa y pasada

#### Scenario: CA9 Curso finalizado
- **GIVEN** un curso mío finalizado con rondas
- **WHEN** lo abro
- **THEN** veo sus rondas y sus verbos, sin opción de crearlas ni modificarlas

### Requirement: Verbos de una ronda
Al abrir una ronda el profesor SHALL ver todos sus verbos en orden alfabético del infinitivo (R3, R8), con pasado simple,
participio y solo la traducción principal (R9), distinguiendo las formas de dos palabras obligatorias de las alternativas
(R10).

#### Scenario: CA11 Cómo se ven los verbos
- **GIVEN** una ronda con *learn*, *be* y *go*
- **WHEN** la abro
- **THEN** veo *be*, *go* y *learn*, con su traducción principal, «was / were» en *be* y «learnt o learned» en *learn*

### Requirement: Verbos nuevos
Un verbo SHALL señalarse como nuevo si no está en ninguna ronda del curso con fecha de inicio anterior (R4, RN3); entre rondas
con la misma fecha ninguna es anterior (RN4). SHALL calcularse al consultar (RN5).

#### Scenario: CA3 Verbos nuevos
- **GIVEN** «Semana 1» con *go* y *see*, y «Semana 2» posterior con *go*, *see* y *eat*
- **WHEN** abro «Semana 2»
- **THEN** solo *eat* aparece como nuevo

#### Scenario: CA4 Primera ronda
- **GIVEN** la ronda más antigua del curso
- **WHEN** abro sus verbos
- **THEN** todos aparecen como nuevos

#### Scenario: CA5 Verbo que reaparece
- **GIVEN** un verbo que estaba en la «Semana 1», no en la «Semana 2» y sí en la «Semana 3»
- **WHEN** abro «Semana 3»
- **THEN** no aparece como nuevo

#### Scenario: CA6 Cambia lo que es nuevo
- **GIVEN** una «Semana 2» en la que *eat* es nuevo
- **WHEN** *eat* pasa a estar también en «Semana 1»
- **THEN** en «Semana 2» deja de aparecer como nuevo

### Requirement: Control de acceso a las rondas
El profesor SHALL ver solo las rondas de sus cursos (RN6). Las de otro profesor SHALL tratarse como inexistentes.

#### Scenario: CA12 Rondas de otro profesor
- **GIVEN** un curso de otro profesor, con rondas
- **WHEN** intento consultar como profesor sus rondas o una de ellas, también conociendo su dirección
- **THEN** no veo sus datos ni sus verbos y se me responde igual que si no existieran

# copia-de-rondas Specification

## Purpose

Define qué se copia al crear una ronda partiendo de otra del mismo curso. Origen: E04-HU02.

## Requirements

### Requirement: Punto de partida
Al crear una ronda, el profesor SHALL poder elegir otra del mismo curso, activa, pasada o no empezada, como punto de partida
(R1, RN1). SHALL cargar sus verbos y su máximo, que puede cambiar antes de guardar (R2). No se copian el nombre ni las fechas
(R4), y las reglas de creación se aplican igual (R5).

#### Scenario: CA1 Partir de la ronda anterior
- **GIVEN** una ronda «Semana 2» con ocho verbos
- **WHEN** creo «Semana 3» partiendo de ella
- **THEN** la lista ya contiene los ocho y puedo añadir más

#### Scenario: CA2 Quitar verbos antes de guardar
- **GIVEN** que he cargado los verbos de otra ronda
- **WHEN** quito dos y guardo
- **THEN** la ronda se crea con los restantes

#### Scenario: CA3 Se copia el máximo
- **GIVEN** una ronda de origen con máximo 10
- **WHEN** parto de ella
- **THEN** la nueva tiene máximo 10, que puedo cambiar o quitar

#### Scenario: CA6 Solo rondas del mismo curso
- **GIVEN** que estoy creando una ronda en un curso
- **WHEN** elijo el punto de partida
- **THEN** solo veo las rondas de ese curso

### Requirement: Sustitución de lo ya marcado
La copia SHALL sustituir los verbos y el máximo de la ronda nueva y, si ya había verbos marcados, SHALL pedir confirmación
antes (R6).

#### Scenario: CA7 Ya había verbos marcados
- **GIVEN** que he marcado algunos verbos
- **WHEN** elijo una ronda como punto de partida
- **THEN** se me avisa; si confirmo quedan solo los de la elegida y su máximo, y si cancelo no cambia nada

### Requirement: Verbos desactivados
Solo SHALL copiarse los verbos activos, avisando de cuántos no se han copiado (R3).

#### Scenario: CA4 Verbos desactivados
- **GIVEN** una ronda de origen con un verbo desactivado
- **WHEN** parto de ella
- **THEN** no se carga y se me avisa de que no se ha copiado

### Requirement: Rondas independientes
La ronda nueva SHALL NOT quedar enlazada con la de origen (RN2) ni copiar prácticas o pruebas (RN3).

#### Scenario: CA5 Independencia
- **GIVEN** una ronda creada a partir de otra
- **WHEN** cambian los verbos de una de las dos
- **THEN** la otra no cambia

### Requirement: Solo rondas propias como punto de partida
El profesor SHALL NOT obtener los datos ni los verbos de la ronda de otro profesor al elegir un punto de partida (RN1).

#### Scenario: CA8 Ronda de otro profesor como punto de partida
- **GIVEN** una ronda de un curso de otro profesor
- **WHEN** intento partir de ella, también conociendo su dirección
- **THEN** no veo sus datos ni sus verbos y se me responde igual que si la ronda no existiera

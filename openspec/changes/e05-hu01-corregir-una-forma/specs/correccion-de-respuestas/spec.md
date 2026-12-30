# Spec Delta

## Purpose

Define cómo se corrige y puntúa lo que responde el alumno sobre un verbo, con el mismo criterio en la práctica y en la
prueba. Origen: E05-HU01.

## ADDED Requirements

### Requirement: Corrección de una forma frente al catálogo
Cada forma que el alumno completa SHALL compararse con la del catálogo vigente (R1, RN5). Si es igual SHALL ser correcta y
valer 1 punto (R2, RN2); si no, SHALL ser incorrecta y valer 0 (R5). La respuesta correcta SHALL darse siempre (R7).

#### Scenario: CA1 Respuesta correcta
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «went»
- **THEN** la forma es correcta, vale 1 punto y la respuesta correcta es «went»

#### Scenario: CA3 Respuesta incorrecta
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «goed»
- **THEN** la forma es incorrecta, vale 0 y la respuesta correcta es «went»

### Requirement: Diferencias que no cuentan
Al comparar SHALL NOT tenerse en cuenta las mayúsculas ni los espacios de sobra (R3), ni los signos `. , ; : ! ?` del final
(R9). Los tipos de apóstrofo SHALL ser equivalentes (R10). Cualquier otra diferencia, también un acento, SHALL impedir que
sea correcta (RN3).

#### Scenario: CA2 Mayúsculas y espacios de sobra
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «  Went »
- **THEN** la forma es correcta y vale 1 punto

#### Scenario: CA11 Puntuación al final
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «went.»
- **THEN** la forma es correcta y vale 1 punto

### Requirement: Respuesta en blanco
Una respuesta en blanco SHALL valer 0 e indicarse como no respondida (R4).

#### Scenario: CA4 Sin respuesta
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno lo deja en blanco
- **THEN** la forma consta como no respondida, vale 0 y la respuesta correcta es «went»

### Requirement: Otra forma del mismo verbo
Si la respuesta no es la forma pedida y es otra forma del mismo verbo, o una de sus dos palabras, SHALL valer 0 e indicarse
qué forma se ha escrito. Si coincide con varias, SHALL indicarse la primera: infinitivo, pasado simple y participio (R6).

#### Scenario: CA5 Otra forma del mismo verbo
- **GIVEN** que hay que completar el participio de *sing*
- **WHEN** el alumno responde «sang»
- **THEN** la forma vale 0, consta que ha escrito el pasado y la respuesta correcta es «sung»

#### Scenario: CA9 Coincide con varias formas
- **GIVEN** que hay que completar el pasado de *come*
- **WHEN** el alumno responde «come»
- **THEN** la forma vale 0, consta que ha escrito el infinitivo y la respuesta correcta es «came»

#### Scenario: CA10 Una palabra de otra forma
- **GIVEN** que hay que completar el participio de *be*
- **WHEN** el alumno responde «was»
- **THEN** la forma vale 0, consta que ha escrito el pasado y la respuesta correcta es «been»

#### Scenario: CA6 Formas iguales en el verbo
- **GIVEN** que hay que completar el participio de *cut*, igual que su infinitivo y su pasado
- **WHEN** el alumno responde «cut»
- **THEN** la forma es correcta y vale 1 punto (RN4)

### Requirement: La pista no se corrige
La forma o la traducción que se da como pista SHALL NOT corregirse ni puntuar (R8).

#### Scenario: CA7 La pista no puntúa
- **GIVEN** un verbo con el infinitivo como pista
- **WHEN** el alumno completa el pasado, el participio y la traducción
- **THEN** solo se corrigen y puntúan esas tres respuestas

### Requirement: Mismo criterio en la práctica y en la prueba
La práctica y la prueba SHALL corregir con el mismo criterio (RN1).

#### Scenario: CA8 Mismo criterio en la práctica y en la prueba
- **GIVEN** que el alumno responde «goed» al pasado de *go* en la práctica y en una prueba
- **WHEN** se corrigen las dos respuestas
- **THEN** las dos son incorrectas, valen 0 y la respuesta correcta es «went»

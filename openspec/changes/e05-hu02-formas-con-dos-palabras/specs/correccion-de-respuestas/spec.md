# Spec Delta

## MODIFIED Requirements

### Requirement: Corrección de una forma frente al catálogo
Cada forma que el alumno completa SHALL compararse palabra a palabra con la del catálogo vigente (R1, RN5). Los puntos
SHALL ser las palabras del catálogo acertadas, una sola vez cada una, divididas por el mayor de: las palabras que pide la
forma (dos si son obligatorias; si no, una) o las escritas (E05-HU02 R5, RN1, RN2). Con 1 punto SHALL ser correcta, con 0
incorrecta, también si es otra forma del mismo verbo, y si no, parcialmente correcta.

#### Scenario: CA1 Respuesta correcta
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «went»
- **THEN** la forma es correcta, vale 1 punto y la respuesta correcta es «went»

#### Scenario: CA3 Respuesta incorrecta
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «goed»
- **THEN** la forma es incorrecta, vale 0 y la respuesta correcta es «went»

#### Scenario: CA5 Otra forma del mismo verbo
- **GIVEN** que hay que completar el participio de *sing*
- **WHEN** el alumno responde «sang»
- **THEN** la forma es incorrecta, vale 0 y la respuesta correcta es «sung»

#### Scenario: CA6 Formas iguales en el verbo
- **GIVEN** que hay que completar el participio de *cut*, igual que su infinitivo y su pasado
- **WHEN** el alumno responde «cut»
- **THEN** la forma es correcta y vale 1 punto (RN4)

#### Scenario: E05-HU02 CA1 Las dos palabras obligatorias
- **GIVEN** que hay que completar el pasado de *be* (*was / were*, las dos)
- **WHEN** el alumno responde «were, was»
- **THEN** la forma es correcta y vale 1 punto

#### Scenario: E05-HU02 CA2 Solo una de las dos palabras obligatorias
- **GIVEN** que hay que completar el pasado de *be* (*was / were*, las dos)
- **WHEN** el alumno responde «was»
- **THEN** la forma es parcialmente correcta, vale 1/2 y la respuesta correcta es «was / were», las dos

#### Scenario: E05-HU02 CA3 Una alternativa
- **GIVEN** que hay que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **WHEN** el alumno responde «learned»
- **THEN** la forma es correcta y vale 1 punto

#### Scenario: E05-HU02 CA4 Las dos alternativas
- **GIVEN** que hay que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **WHEN** el alumno responde «learnt / learned»
- **THEN** la forma es correcta y vale 1 punto

#### Scenario: E05-HU02 CA5 Palabras de más en una forma de una palabra
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «went goed»
- **THEN** la forma es parcialmente correcta, vale 1/2 y la respuesta correcta es «went»

#### Scenario: E05-HU02 CA6 Palabras de más en una forma de dos palabras
- **GIVEN** que hay que completar el pasado de *be* (*was / were*, las dos)
- **WHEN** el alumno responde «was were been»
- **THEN** la forma es parcialmente correcta y vale 2/3

#### Scenario: E05-HU02 CA7 Palabra repetida
- **GIVEN** que hay que completar el pasado de *be* (*was / were*, las dos)
- **WHEN** el alumno responde «was was»
- **THEN** la forma es parcialmente correcta y vale 1/2

#### Scenario: E05-HU02 CA9 Una alternativa bien y la otra con un error
- **GIVEN** que hay que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **WHEN** el alumno responde «learnt learnd»
- **THEN** la forma es parcialmente correcta y vale 1/2, sin puntuar los errores leves (E05-HU05)

#### Scenario: E05-HU02 CA10 Las dos alternativas y una palabra de más
- **GIVEN** que hay que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **WHEN** el alumno responde «learnt learned went»
- **THEN** la forma es parcialmente correcta y vale 2/3

### Requirement: Lo que devuelve la corrección
De cada respuesta SHALL darse su estado (correcta, parcialmente correcta, incorrecta o sin responder), sus puntos y la respuesta correcta (R7,
R11). SHALL NOT darse ningún mensaje que explique el resultado.

#### Scenario: Sin explicación del error
- **GIVEN** que hay que completar el participio de *sing*
- **WHEN** el alumno responde «sang»
- **THEN** se obtiene solo que es incorrecta, que vale 0 y que la respuesta correcta es «sung»

## ADDED Requirements

### Requirement: Varias palabras en una forma
En una forma, las palabras SHALL poder separarse con espacios, barras o comas y escribirse en cualquier orden. «o», «or»,
«y», «i» y «and» sueltas SHALL separar y SHALL NOT contar como palabras (E05-HU02 R1, RN3).

#### Scenario: E05-HU02 CA8 Las alternativas unidas con «o»
- **GIVEN** que hay que completar el pasado de *learn* (*learnt / learned*, cualquiera)
- **WHEN** el alumno responde «learnt o learned»
- **THEN** la forma es correcta y vale 1 punto

#### Scenario: E05-HU02 R1 Unidas con «y», «i» o «and»
- **GIVEN** que hay que completar el pasado de *be* (*was / were*, las dos)
- **WHEN** el alumno responde «was y were», «was i were» o «was and were»
- **THEN** la forma es correcta y vale 1 punto

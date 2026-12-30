# correccion-de-respuestas Specification

## Purpose

Define cómo se corrige y puntúa lo que responde el alumno sobre un verbo, con el mismo criterio en la práctica y en la
prueba. Origen: E05-HU01 a E05-HU03.

## Requirements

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

### Requirement: Diferencias que no cuentan
Al comparar SHALL NOT tenerse en cuenta las mayúsculas ni los espacios de sobra (R3), ni los signos `. , ; : ! ?` del final
(R9). Los tipos de apóstrofo SHALL ser equivalentes (R10) y, en la traducción, también el punto volado y el punto
(E05-HU03 R7). Cualquier otra diferencia, también un acento, SHALL impedir que sea correcta (RN3).

#### Scenario: CA2 Mayúsculas y espacios de sobra
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «  Went »
- **THEN** la forma es correcta y vale 1 punto

#### Scenario: CA11 Puntuación al final
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «went.»
- **THEN** la forma es correcta y vale 1 punto

#### Scenario: E05-HU03 CA8 Punto volado escrito como punto
- **GIVEN** el verbo *light*, con la traducción «il·luminar»
- **WHEN** el alumno responde «il.luminar»
- **THEN** la traducción es correcta y vale 1 punto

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

### Requirement: Respuesta en blanco
Una respuesta en blanco SHALL valer 0 y constar como sin responder (R4).

#### Scenario: CA4 Sin respuesta
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno lo deja en blanco
- **THEN** la forma consta como no respondida, vale 0 y la respuesta correcta es «went»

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

### Requirement: Corrección de la traducción frente al catálogo
La traducción SHALL ser correcta y valer 1 punto si coincide con cualquiera de las del catálogo, en castellano o en
catalán, sin tener en cuenta el idioma (E05-HU03 R1, RN1); si no, SHALL ser incorrecta y valer 0 (R5). La respuesta
entera SHALL compararse con cada traducción (R3).

#### Scenario: E05-HU03 CA1 Traducción en castellano
- **GIVEN** el verbo *take*, con las traducciones «coger» y «agafar»
- **WHEN** el alumno responde «coger»
- **THEN** la traducción es correcta y vale 1 punto

#### Scenario: E05-HU03 CA3 Traducción con varias palabras
- **GIVEN** el verbo *agree*, con la traducción «posar-se d'acord»
- **WHEN** el alumno responde «Posar-se  d'acord», con mayúscula y dos espacios
- **THEN** la traducción es correcta y vale 1 punto

#### Scenario: E05-HU03 CA5 Varias traducciones a la vez
- **GIVEN** el verbo *take*, con las traducciones «coger» y «agafar»
- **WHEN** el alumno responde «coger, agafar»
- **THEN** la traducción es incorrecta y vale 0

#### Scenario: E05-HU03 CA6 Sin el acento
- **GIVEN** el verbo *laugh*, con la traducción «reír»
- **WHEN** el alumno responde «reir»
- **THEN** la traducción es incorrecta y vale 0

#### Scenario: E05-HU03 CA9 Apóstrofo del móvil
- **GIVEN** el verbo *sit*, con la traducción «asseure's»
- **WHEN** el alumno responde «asseure’s»
- **THEN** la traducción es correcta y vale 1 punto

### Requirement: Traducción que se muestra como respuesta correcta
Si la traducción es correcta, la respuesta correcta SHALL ser la traducción del catálogo con la que coincide; si no lo
es, SHALL ser la principal (E05-HU03 R6).

#### Scenario: E05-HU03 CA2 Traducción en el otro idioma de la plataforma
- **GIVEN** que el alumno usa la plataforma en castellano y *take* tiene las traducciones «coger» y «agafar»
- **WHEN** responde «agafar»
- **THEN** la traducción es correcta, vale 1 punto y la respuesta correcta es «agafar»

#### Scenario: E05-HU03 CA4 Traducción incorrecta
- **GIVEN** el verbo *take*, con las traducciones «coger» (la principal) y «agafar»
- **WHEN** el alumno responde «comer»
- **THEN** la traducción es incorrecta, vale 0 y la respuesta correcta es «coger»

#### Scenario: E05-HU03 CA7 Sin respuesta
- **GIVEN** el verbo *take*, con «coger» como traducción principal
- **WHEN** el alumno deja la traducción en blanco
- **THEN** consta como sin responder, vale 0 y la respuesta correcta es «coger»

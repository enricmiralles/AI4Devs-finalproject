# Spec Delta

## ADDED Requirements

### Requirement: Errores de acento
Un acento o una diéresis que falta, que sobra o equivocado SHALL ser un error leve, en las formas y en la traducción, y
contar como el único admitido (E05-HU06 R1, R2, R4, R5). Las mayúsculas SHALL NOT cambiar nada (RN3).

#### Scenario: E05-HU06 CA1 Falta el acento
- **GIVEN** el verbo *laugh*, con la traducción «reír»
- **WHEN** el alumno responde «reir»
- **THEN** la traducción vale 1/2 y la respuesta correcta es «reír»

#### Scenario: E05-HU06 CA2 Sobra el acento
- **GIVEN** el verbo *take*, con las traducciones «coger» y «agafar»
- **WHEN** el alumno responde «cóger»
- **THEN** la traducción vale 1/2 y la respuesta correcta es «coger»

#### Scenario: E05-HU06 CA3 Acento equivocado
- **GIVEN** el verbo *know*, con la traducción «conèixer»
- **WHEN** el alumno responde «conéixer»
- **THEN** la traducción es parcialmente correcta y vale 1/2

#### Scenario: E05-HU06 CA4 Falta la diéresis
- **GIVEN** el verbo *argue*, con las traducciones «discutir» y «argüir»
- **WHEN** el alumno responde «arguir»
- **THEN** la traducción vale 1/2 y la respuesta correcta es «argüir»

#### Scenario: E05-HU06 CA5 Acento y otro error
- **GIVEN** el verbo *laugh*, con la traducción «reír»
- **WHEN** el alumno responde «rier»
- **THEN** la traducción es incorrecta, vale 0 y la respuesta correcta es «reír»

#### Scenario: E05-HU06 CA6 Acento en una forma
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «wént»
- **THEN** la forma es parcialmente correcta y vale 1/2

#### Scenario: E05-HU06 CA7 Mayúsculas
- **GIVEN** el verbo *laugh*, con la traducción «reír»
- **WHEN** el alumno responde «REÍR»
- **THEN** la traducción es correcta y vale 1 punto

## MODIFIED Requirements

### Requirement: Corrección de la traducción frente al catálogo
La traducción SHALL ser correcta y valer 1 punto si coincide con cualquiera de las del catálogo, en castellano o en
catalán, sin tener en cuenta el idioma (E05-HU03 R1, RN1). Si no, pero tiene un error leve respecto de alguna, SHALL ser
parcialmente correcta y valer 1/2; en otro caso, incorrecta y valer 0 (R5). La respuesta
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
- **THEN** la traducción no es correcta: es parcialmente correcta y vale 1/2

#### Scenario: E05-HU03 CA9 Apóstrofo del móvil
- **GIVEN** el verbo *sit*, con la traducción «asseure's»
- **WHEN** el alumno responde «asseure’s»
- **THEN** la traducción es correcta y vale 1 punto

### Requirement: Letra cambiada que es un error leve
Una letra cambiada por otra SHALL ser un error leve solo si sus teclas son vecinas en el teclado QWERTY de castellano y
catalán (la de al lado en la misma fila o las dos que la tocan en la fila de arriba y en la de abajo) o si se confunden
por su forma (*b/d*, *p/q*, *b/p* y *n/u*, en los dos sentidos) o por su sonido (E05-HU05 R1, R12, R13), o si es la
misma letra con otro acento o diéresis (E05-HU06 R1).

#### Scenario: E05-HU05 CA1 Tecla de al lado
- **GIVEN** que hay que completar el participio de *give*
- **WHEN** el alumno responde «giben»
- **THEN** la forma vale 1/2 y la respuesta correcta es «given»

#### Scenario: E05-HU05 CA2 Tecla de la fila de abajo
- **GIVEN** que hay que completar el pasado de *go*
- **WHEN** el alumno responde «wdnt»
- **THEN** la forma vale 1/2 y la respuesta correcta es «went»

#### Scenario: E05-HU05 CA16 Letras que se confunden por su forma
- **GIVEN** que hay que completar el pasado de *build*
- **WHEN** el alumno responde «duilt»
- **THEN** la forma vale 1/2 y la respuesta correcta es «built»

#### Scenario: E05-HU05 CA17 Otra letra cambiada
- **GIVEN** que hay que completar el pasado de *send*
- **WHEN** el alumno responde «sant»
- **THEN** la forma es incorrecta y vale 0

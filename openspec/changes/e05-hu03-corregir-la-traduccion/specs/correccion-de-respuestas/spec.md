# Spec Delta

## ADDED Requirements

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

## MODIFIED Requirements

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

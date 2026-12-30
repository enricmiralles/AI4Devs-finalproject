# correccion-de-respuestas Specification

## Purpose

Define cómo se corrige y puntúa lo que responde el alumno sobre un verbo, con el mismo criterio en la práctica y en la
prueba. Origen: E05-HU01 a E05-HU03.

## Requirements

### Requirement: Corrección de una forma frente al catálogo
Cada forma que el alumno completa SHALL compararse palabra a palabra con la del catálogo vigente (R1, RN5). Los puntos
SHALL ser la suma de lo que vale cada palabra del catálogo acertada, una sola vez cada una (1 bien escrita, 1/2 con un
error leve), dividida por el mayor de: las palabras que pide la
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
- **THEN** la forma es parcialmente correcta y vale 3/4, porque «learnd» tiene un error leve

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

### Requirement: Traducción que se muestra como respuesta correcta
Si la traducción es correcta o tiene un error leve, la respuesta correcta SHALL ser la traducción del catálogo con la
que coincide o a la que se parece; si es incorrecta, SHALL ser la principal (E05-HU03 R6). Si se parece a varias, SHALL
ser la principal si está entre ellas y, si no, la primera que se añadió (E05-HU05 R7, R10).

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

### Requirement: Errores leves de escritura
Una palabra o traducción que no es correcta SHALL ser parcialmente correcta y valer la mitad si tiene un solo error
leve: una letra cambiada, una que falta, una que sobra o dos seguidas cambiadas de orden. Con dos o más SHALL ser
incorrecta (E05-HU05 R1 a R3, R5). Se muestra la respuesta correcta, sin explicar el error (R4).

#### Scenario: E05-HU05 CA3 Letra que falta
- **GIVEN** que hay que completar el pasado de *stand*
- **WHEN** el alumno responde «stod»
- **THEN** la forma vale 1/2 y la respuesta correcta es «stood»

#### Scenario: E05-HU05 CA4 Letra que sobra
- **GIVEN** que hay que completar el pasado de *teach*
- **WHEN** el alumno responde «taughtt»
- **THEN** la forma es parcialmente correcta y vale 1/2

#### Scenario: E05-HU05 CA5 Letras cambiadas de orden
- **GIVEN** que hay que completar el participio de *bring*
- **WHEN** el alumno responde «brougth»
- **THEN** la forma es parcialmente correcta y vale 1/2

#### Scenario: E05-HU05 CA6 Dos errores en la misma palabra
- **GIVEN** que hay que completar el participio de *bring*
- **WHEN** el alumno responde «brogth»
- **THEN** la forma es incorrecta, vale 0 y la respuesta correcta es «brought»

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

### Requirement: Grafías que se confunden por su sonido
Confundir *c*, *ç*, *s* y *ss* entre sí, o *ñ* con *ny* o *n*, en los dos sentidos, SHALL ser un solo error leve aunque
cambie el número de letras (E05-HU05 R13).

#### Scenario: E05-HU05 CA18 «ny» por «ñ»
- **GIVEN** el verbo *dream*, con la traducción «soñar»
- **WHEN** el alumno responde «sonyar»
- **THEN** la traducción vale 1/2 y la respuesta correcta es «soñar»

#### Scenario: E05-HU05 CA19 «n» por «ñ»
- **GIVEN** el verbo *teach*, con la traducción «enseñar»
- **WHEN** el alumno responde «ensenar»
- **THEN** la traducción vale 1/2 y la respuesta correcta es «enseñar»

#### Scenario: E05-HU05 CA22 «c» por «ç»
- **GIVEN** el verbo *begin*, con la traducción «començar»
- **WHEN** el alumno responde «comencar»
- **THEN** la traducción es parcialmente correcta y vale 1/2

#### Scenario: E05-HU05 CA20 «ss» por «ç»
- **GIVEN** el verbo *begin*, con la traducción «començar»
- **WHEN** el alumno responde «comenssar»
- **THEN** la traducción vale 1/2 y la respuesta correcta es «començar»

#### Scenario: E05-HU05 CA21 «c» por «s»
- **GIVEN** que hay que completar el pasado de *send*
- **WHEN** el alumno responde «cent»
- **THEN** la forma vale 1/2 y la respuesta correcta es «sent»

### Requirement: Respuestas que no son un error leve
SHALL NOT ser un error leve una palabra que sea exactamente otra forma del mismo verbo (E05-HU05 RN2), ni una palabra o
traducción respondida con una sola letra (R9).

#### Scenario: E05-HU05 CA7 Parece un error leve, pero es otra forma
- **GIVEN** que hay que completar el infinitivo de *choose*
- **WHEN** el alumno responde «chose»
- **THEN** la forma es incorrecta y vale 0

#### Scenario: E05-HU05 CA13 Respuesta de una sola letra
- **GIVEN** el verbo *go*, con la traducción «ir»
- **WHEN** el alumno responde «r»
- **THEN** la traducción es incorrecta y vale 0

### Requirement: Errores leves en formas con dos palabras
En una forma con dos palabras, cada palabra SHALL comprobarse por separado y la proporción SHALL aplicarse sobre lo que
vale cada una (E05-HU05 R6).

#### Scenario: E05-HU05 CA8 Error leve en una forma de dos palabras
- **GIVEN** que hay que completar el pasado de *be* (*was / were*, las dos)
- **WHEN** el alumno responde «was wre»
- **THEN** la forma es parcialmente correcta y vale 3/4

#### Scenario: E05-HU05 CA15 Falta una palabra y además hay un error
- **GIVEN** que hay que completar el pasado de *be* (*was / were*, las dos)
- **WHEN** el alumno responde «wre»
- **THEN** la forma es parcialmente correcta y vale 1/4

### Requirement: Errores leves en la traducción
La traducción SHALL compararse entera y admitir un solo error leve en toda la respuesta, frente a cualquiera de las del
catálogo. Los espacios, guiones, apóstrofos y puntos volados SHALL contar como letras: uno que falta, que sobra o
cambiado por otro de ellos es un error leve (E05-HU05 R7, R8).

#### Scenario: E05-HU05 CA9 Error leve en la traducción
- **GIVEN** el verbo *get*, con las traducciones «conseguir» y «obtener»
- **WHEN** el alumno responde «conseguri»
- **THEN** la traducción vale 1/2 y la respuesta correcta es «conseguir»

#### Scenario: E05-HU05 CA10 Dos errores en la traducción
- **GIVEN** el verbo *agree*, con la traducción «posar-se d'acord»
- **WHEN** el alumno responde «posra-se d'acrod»
- **THEN** la traducción es incorrecta y vale 0

#### Scenario: E05-HU05 CA11 Signo que falta en la traducción
- **GIVEN** el verbo *light*, con la traducción «il·luminar»
- **WHEN** el alumno responde «illuminar»
- **THEN** la traducción es parcialmente correcta y vale 1/2

#### Scenario: E05-HU05 CA12 Espacio que falta
- **GIVEN** el verbo *hurt*, con la traducción «fer mal»
- **WHEN** el alumno responde «fermal»
- **THEN** la traducción vale 1/2

#### Scenario: E05-HU05 CA14 Parecida a dos traducciones
- **GIVEN** el verbo *learn*, con las traducciones «aprendre» (la principal) y «aprender»
- **WHEN** el alumno responde «aprende»
- **THEN** la traducción vale 1/2 y la respuesta correcta es «aprendre»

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

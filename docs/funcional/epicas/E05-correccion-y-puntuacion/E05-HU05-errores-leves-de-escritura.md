# E05-HU05 — Errores leves de escritura

| Campo | Valor |
|---|---|
| Épica | [E05 — Corrección y puntuación](epica.md) |
| Estado | Pendiente de validar |
| Prioridad | Media (prioridad 2 del plazo) |
| Perfil | Alumno |
| Validada por | — |

## Historia

**Como** alumno, **quiero** que un despiste al escribir (una tecla de al lado, una letra que falta o que sobra, dos
letras cambiadas de orden) cuente en parte y se me explique, **para** distinguir un despiste de no saberme el verbo.

## Descripción

Es el elemento diferencial del producto: un error leve de escritura (*b* por *v*, una *o* en lugar de *oo*) no
significa que el alumno no se sepa el verbo. En lugar de dar la respuesta por mala, se da por parcialmente correcta,
con un aviso que explica el error y un descuento
([ADR-N-0002](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)).

Solo se comprueba si la respuesta no es correcta, después de compararla con el catálogo y antes de la corrección con IA (E09)
([ADR-N-0005](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)). Los acentos se
tratan aparte (E05-HU06). Es de prioridad 2 del plazo: si no cabe, el resto de la corrección funciona igual y estas
respuestas valen 0.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Son errores leves de escritura: una letra cambiada por la de una tecla vecina, una letra que falta, una letra que sobra o dos letras seguidas cambiadas de orden. Las teclas vecinas son, en el teclado habitual de castellano y catalán, las de al lado en la misma fila y las dos que la tocan en la fila de arriba y en la de abajo. |
| R2 | Una palabra con un solo error leve es parcialmente correcta y vale la mitad de lo que valdría bien escrita: medio punto en una forma de una palabra. |
| R3 | Una palabra con dos o más errores leves es incorrecta y vale 0. |
| R4 | Se muestra un aviso que explica el error (p. ej. «Error de escritura: has cambiado el orden de dos letras») y la respuesta correcta. |
| R5 | Se aplica a las tres formas y a la traducción. |
| R6 | En una forma con dos palabras, cada palabra se comprueba por separado y la proporción de E05-HU02 se aplica sobre lo que vale cada una (p. ej. «was wre» en *was / were* vale 1/2 + 1/4 = 3/4 de punto). |
| R7 | La traducción se comprueba entera: admite un solo error leve en toda la respuesta, frente a cualquiera de las traducciones del catálogo. Como respuesta correcta se muestra la traducción a la que se parece. |
| R8 | En la traducción, los espacios, guiones, apóstrofos y puntos volados cuentan como letras: uno que falta, que sobra o cambiado por otro (p. ej. «despertar se» por «despertar-se») es un error leve. |
| R9 | Una palabra o traducción respondida con una sola letra no se considera un error leve: es incorrecta. |
| R10 | Si el error leve se parece por igual a varias traducciones, se muestra la principal si es una de ellas y, si no, la primera que se añadió. |
| R11 | El aviso de error de escritura se muestra junto con los de palabras que faltan o sobran (E05-HU02) cuando se dan a la vez. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se comprueba si una respuesta es un error leve cuando no es correcta (E05-HU01 y E05-HU03). |
| RN2 | Si la respuesta es exactamente otra forma del mismo verbo, no es un error leve aunque lo parezca: es incorrecta (E05-HU01, R6). Por ejemplo, «chose» en el infinitivo de *choose*. |
| RN3 | Un error leve vale la mitad: se descuenta medio punto en una forma de una palabra. |
| RN4 | El criterio es el mismo en la práctica y en la prueba. |
| RN5 | Puntuar en parte una confusión real es un riesgo asumido: por eso siempre se muestra el error y se descuenta una parte ([ADR-N-0002](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)). |
| RN6 | Las mayúsculas y los espacios de sobra no son errores (E05-HU01, R3). |

## Criterios de aceptación

### CA1: Tecla de al lado

- **Dado** que tengo que completar el participio de *give*
- **Cuando** respondo «giben»
- **Entonces** la forma vale medio punto, se me avisa de que he pulsado una tecla de al lado y veo «given» como respuesta correcta

### CA2: Tecla de la fila de abajo

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «wdnt» (la *d* está debajo de la *e*)
- **Entonces** la forma vale medio punto, se me avisa de que he pulsado una tecla de al lado y veo «went» como respuesta correcta

### CA3: Letra que falta

- **Dado** que tengo que completar el pasado de *stand*
- **Cuando** respondo «stod»
- **Entonces** la forma vale medio punto, se me avisa de que falta una letra y veo «stood» como respuesta correcta

### CA4: Letra que sobra

- **Dado** que tengo que completar el pasado de *teach*
- **Cuando** respondo «taughtt»
- **Entonces** la forma vale medio punto y se me avisa de que sobra una letra

### CA5: Letras cambiadas de orden

- **Dado** que tengo que completar el participio de *bring*
- **Cuando** respondo «brougth»
- **Entonces** la forma vale medio punto y se me avisa de que he cambiado el orden de dos letras

### CA6: Dos errores en la misma palabra

- **Dado** que tengo que completar el participio de *bring*
- **Cuando** respondo «brogth» (falta una letra y hay dos cambiadas de orden)
- **Entonces** la forma es incorrecta, vale 0 y veo «brought» como respuesta correcta

### CA7: Parece un error leve, pero es otra forma

- **Dado** que tengo que completar el infinitivo de *choose*
- **Cuando** respondo «chose»
- **Entonces** la forma es incorrecta, vale 0 y se me indica que he escrito el pasado

### CA8: Error leve en una forma de dos palabras

- **Dado** que tengo que completar el pasado de *be* (*was / were*, las dos)
- **Cuando** respondo «was wre»
- **Entonces** la forma vale 3/4 de punto y se me avisa del error de escritura en «were»

### CA9: Error leve en la traducción

- **Dado** el verbo *get*, con las traducciones «conseguir» y «obtener»
- **Cuando** respondo «conseguri»
- **Entonces** la traducción vale medio punto, se me avisa de que he cambiado el orden de dos letras y veo «conseguir» como respuesta correcta

### CA10: Dos errores en la traducción

- **Dado** el verbo *agree*, con la traducción «posar-se d'acord»
- **Cuando** respondo «posra-se d'acrod» (dos pares de letras cambiadas de orden, en palabras distintas)
- **Entonces** la traducción es incorrecta y vale 0

### CA11: Signo que falta en la traducción

- **Dado** el verbo *light*, con la traducción «il·luminar»
- **Cuando** respondo «illuminar»
- **Entonces** la traducción vale medio punto y se me avisa de que falta un signo

### CA12: Espacio que falta

- **Dado** el verbo *hurt*, con la traducción «fer mal»
- **Cuando** respondo «fermal»
- **Entonces** la traducción vale medio punto

### CA13: Respuesta de una sola letra

- **Dado** el verbo *go*, con la traducción «ir»
- **Cuando** respondo «r»
- **Entonces** la traducción es incorrecta y vale 0

### CA14: Parecida a dos traducciones

- **Dado** el verbo *learn*, con las traducciones «aprendre» (la principal) y «aprender»
- **Cuando** respondo «aprende»
- **Entonces** la traducción vale medio punto y veo «aprendre» como respuesta correcta

### CA15: Falta una palabra y además hay un error

- **Dado** que tengo que completar el pasado de *be* (*was / were*, las dos)
- **Cuando** respondo «wre»
- **Entonces** la forma vale 1/4 de punto, se me indica que falta una palabra y se me avisa del error de escritura

## Fuera de alcance

- Los acentos que faltan o que sobran (E05-HU06).
- Otros errores (letras que suenan igual sin ser teclas vecinas, varias letras de menos...).
- Que el profesor ajuste el descuento o los tipos de error.
- Otros teclados distintos del habitual en castellano y catalán.

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0005: Corrección por pasos con la IA como último recurso](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)
- [ADR-N-0019: Criterios de corrección: proporción de palabras, errores leves y corrección con IA](../../adr-negocio.md#adr-n-0019-criterios-de-corrección-proporción-de-palabras-errores-leves-y-corrección-con-ia)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Cuánto se descuenta por un error leve? | Responsable de producto | La mitad: la palabra vale medio punto (R2, RN3). |
| ¿Cuántos errores leves se admiten en una misma palabra? | Responsable de producto | Uno solo (R2, R3). |
| Si el error leve coincide con otra forma del mismo verbo, ¿cómo se trata? | Responsable de producto | Es incorrecta (RN2). |
| En la traducción, que puede tener varias palabras, ¿se admite un error leve por palabra o uno en toda la respuesta? | Responsable de producto | Uno en toda la respuesta (R7). |
| ¿«Tecla de al lado» es solo la de la misma fila o también la de arriba y la de abajo? | Responsable de producto | La de al lado en la misma fila y las dos que la tocan en la fila de arriba y en la de abajo (R1). |
| ¿Un espacio, guion o punto volado mal puesto es un error leve? | Responsable de producto | Sí, en la traducción (R8). |
| ¿Se admite un error leve en una respuesta de una sola letra? | Responsable de producto | No (R9). |
| Si se parece a dos traducciones, ¿cuál se muestra? | Responsable de producto | La principal, si es una de ellas (R10). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Casos límite: signos y espacios de la traducción, respuestas de una letra, empates entre traducciones y avisos combinados (R8 a R11, CA11 a CA15) | Enric Miralles (redacción asistida por IA) |

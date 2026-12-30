# E05-HU05 — Errores leves de escritura

| Campo | Valor |
|---|---|
| Épica | [E05 — Corrección y puntuación](epica.md) |
| Estado | Implementada |
| Prioridad | Media (prioridad 2 del plazo) |
| Perfil | Alumno |
| Validada por | Enric Miralles |

## Historia

**Como** alumno, **quiero** que un despiste al escribir (una tecla de al lado, una letra que se confunde con otra
por su forma, una letra que falta o que sobra, dos letras cambiadas de orden) cuente en parte, **para** distinguir un despiste de no saberme el verbo.

## Descripción

Es el elemento diferencial del producto: un error leve de escritura (*b* por *v*, *b* por *d*, una *o* en lugar de *oo*) no
significa que el alumno no se sepa el verbo. En lugar de dar la respuesta por mala, se da por parcialmente correcta,
con un descuento
([ADR-N-0002](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)).

También se tienen en cuenta las letras que se confunden por su forma, como *b* y *d*, una confusión habitual en personas
con dislexia. Se aplica a todos los alumnos
([ADR-N-0031](../../adr-negocio.md#adr-n-0031-las-letras-que-se-confunden-por-su-forma-son-un-error-leve)).
También las grafías que se confunden por su sonido
([ADR-N-0032](../../adr-negocio.md#adr-n-0032-las-grafías-que-se-confunden-por-su-sonido-son-un-error-leve)).

Solo se comprueba si la respuesta no es correcta, después de compararla con el catálogo y antes de la corrección con IA (E09)
([ADR-N-0005](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)). Los acentos se
tratan aparte (E05-HU06). Es de prioridad 2 del plazo: si no cabe, el resto de la corrección funciona igual y estas
respuestas valen 0.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Son errores leves de escritura: una letra cambiada por la de una tecla vecina, una letra cambiada por otra con la que se confunde por su forma (R12) o por su sonido (R13), una letra que falta, una letra que sobra o dos letras seguidas cambiadas de orden. Las teclas vecinas son, en el teclado habitual de castellano y catalán, las de al lado en la misma fila y las dos que la tocan en la fila de arriba y en la de abajo. |
| R2 | Una palabra con un solo error leve es parcialmente correcta y vale la mitad de lo que valdría bien escrita: medio punto en una forma de una palabra. |
| R3 | Una palabra con dos o más errores leves es incorrecta y vale 0. |
| R4 | Una respuesta con un error leve consta como parcialmente correcta y se muestra la respuesta correcta, sin explicar el error. |
| R5 | Se aplica a las tres formas y a la traducción. |
| R6 | En una forma con dos palabras, cada palabra se comprueba por separado y la proporción de E05-HU02 se aplica sobre lo que vale cada una (p. ej. «was wre» en *was / were* vale 1/2 + 1/4 = 3/4 de punto). |
| R7 | La traducción se comprueba entera: admite un solo error leve en toda la respuesta, frente a cualquiera de las traducciones del catálogo. Como respuesta correcta se muestra la traducción a la que se parece. |
| R8 | En la traducción, los espacios, guiones, apóstrofos y puntos volados cuentan como letras: uno que falta, que sobra o cambiado por otro (p. ej. «despertar se» por «despertar-se») es un error leve. |
| R9 | Una palabra o traducción respondida con una sola letra no se considera un error leve: es incorrecta. |
| R10 | Si el error leve se parece por igual a varias traducciones, se muestra la principal si es una de ellas y, si no, la primera que se añadió. |
| R11 | *Eliminado: la corrección no devuelve mensajes.* |
| R12 | Las letras que se confunden por su forma son *b* y *d*, *p* y *q*, *b* y *p*, y *n* y *u*, en los dos sentidos. |
| R13 | Las grafías que se confunden por su sonido son *c*, *ç*, *s* y *ss* entre sí, y *ñ* con *ny* o con *n*, en los dos sentidos. Cambiar una por otra es un solo error leve, aunque cambie el número de letras. Las parejas *n*/*ñ* y *c*/*ç* proceden de E05-HU06 (R6). |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se comprueba si una respuesta es un error leve cuando no es correcta (E05-HU01 y E05-HU03). |
| RN2 | Si la respuesta es exactamente otra forma del mismo verbo, no es un error leve aunque lo parezca: es incorrecta (E05-HU01, R6). Por ejemplo, «chose» en el infinitivo de *choose*. |
| RN3 | Un error leve vale la mitad: se descuenta medio punto en una forma de una palabra. |
| RN4 | El criterio es el mismo en la práctica y en la prueba. |
| RN5 | Puntuar en parte una confusión real es un riesgo asumido: por eso siempre se muestra la respuesta correcta y se descuenta una parte ([ADR-N-0002](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)). |
| RN6 | Las mayúsculas y los espacios de sobra no son errores (E05-HU01, R3). |

## Criterios de aceptación

### CA1: Tecla de al lado

- **Dado** que tengo que completar el participio de *give*
- **Cuando** respondo «giben»
- **Entonces** la forma vale medio punto y veo «given» como respuesta correcta

### CA2: Tecla de la fila de abajo

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «wdnt» (la *d* está debajo de la *e*)
- **Entonces** la forma vale medio punto y veo «went» como respuesta correcta

### CA3: Letra que falta

- **Dado** que tengo que completar el pasado de *stand*
- **Cuando** respondo «stod»
- **Entonces** la forma vale medio punto, veo «stood» como respuesta correcta

### CA4: Letra que sobra

- **Dado** que tengo que completar el pasado de *teach*
- **Cuando** respondo «taughtt»
- **Entonces** la forma es parcialmente correcta y vale medio punto

### CA5: Letras cambiadas de orden

- **Dado** que tengo que completar el participio de *bring*
- **Cuando** respondo «brougth»
- **Entonces** la forma es parcialmente correcta y vale medio punto

### CA6: Dos errores en la misma palabra

- **Dado** que tengo que completar el participio de *bring*
- **Cuando** respondo «brogth» (falta una letra y hay dos cambiadas de orden)
- **Entonces** la forma es incorrecta, vale 0 y veo «brought» como respuesta correcta

### CA7: Parece un error leve, pero es otra forma

- **Dado** que tengo que completar el infinitivo de *choose*
- **Cuando** respondo «chose»
- **Entonces** la forma es incorrecta y vale 0

### CA8: Error leve en una forma de dos palabras

- **Dado** que tengo que completar el pasado de *be* (*was / were*, las dos)
- **Cuando** respondo «was wre»
- **Entonces** la forma es parcialmente correcta y vale 3/4 de punto

### CA9: Error leve en la traducción

- **Dado** el verbo *get*, con las traducciones «conseguir» y «obtener»
- **Cuando** respondo «conseguri»
- **Entonces** la traducción vale medio punto, veo «conseguir» como respuesta correcta

### CA10: Dos errores en la traducción

- **Dado** el verbo *agree*, con la traducción «posar-se d'acord»
- **Cuando** respondo «posra-se d'acrod» (dos pares de letras cambiadas de orden, en palabras distintas)
- **Entonces** la traducción es incorrecta y vale 0

### CA11: Signo que falta en la traducción

- **Dado** el verbo *light*, con la traducción «il·luminar»
- **Cuando** respondo «illuminar»
- **Entonces** la traducción es parcialmente correcta y vale medio punto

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
- **Entonces** la forma es parcialmente correcta y vale 1/4 de punto

### CA16: Letras que se confunden por su forma

- **Dado** que tengo que completar el pasado de *build*
- **Cuando** respondo «duilt» (*d* por *b*)
- **Entonces** la forma vale medio punto y veo «built» como respuesta correcta

### CA17: Otra letra cambiada

- **Dado** que tengo que completar el pasado de *send*
- **Cuando** respondo «sant» (la *a* no es vecina de la *e* ni se confunde con ella por su forma)
- **Entonces** la forma es incorrecta y vale 0

### CA18: «ny» por «ñ»

- **Dado** el verbo *dream*, con la traducción «soñar»
- **Cuando** respondo «sonyar»
- **Entonces** la traducción vale medio punto y veo «soñar» como respuesta correcta

### CA19: «n» por «ñ»

- **Dado** el verbo *teach*, con la traducción «enseñar»
- **Cuando** respondo «ensenar»
- **Entonces** la traducción vale medio punto y veo «enseñar» como respuesta correcta

### CA22: «c» por «ç»

Procede de E05-HU06 (CA9).

- **Dado** el verbo *begin*, con la traducción «començar»
- **Cuando** respondo «comencar»
- **Entonces** la traducción es parcialmente correcta y vale medio punto

### CA20: «ss» por «ç»

- **Dado** el verbo *begin*, con la traducción «començar»
- **Cuando** respondo «comenssar»
- **Entonces** la traducción vale medio punto y veo «començar» como respuesta correcta

### CA21: «c» por «s»

- **Dado** que tengo que completar el pasado de *send*
- **Cuando** respondo «cent»
- **Entonces** la forma vale medio punto y veo «sent» como respuesta correcta

## Fuera de alcance

- Los acentos que faltan o que sobran (E05-HU06).
- Otros errores (letras que suenan igual o vocales parecidas, si no son teclas vecinas ni están en R12 o R13; varias letras de menos...).
- Que el profesor ajuste el descuento o los tipos de error.
- Otros teclados distintos del habitual en castellano y catalán.

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0005: Corrección por pasos con la IA como último recurso](../../adr-negocio.md#adr-n-0005-corrección-por-pasos-con-la-ia-como-último-recurso)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)
- [ADR-N-0031: Las letras que se confunden por su forma son un error leve](../../adr-negocio.md#adr-n-0031-las-letras-que-se-confunden-por-su-forma-son-un-error-leve)
- [ADR-N-0032: Las grafías que se confunden por su sonido son un error leve](../../adr-negocio.md#adr-n-0032-las-grafías-que-se-confunden-por-su-sonido-son-un-error-leve)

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
| ¿Qué letras no vecinas se admiten por ser una confusión habitual (p. ej. en la dislexia)? | Responsable de producto | Las que se confunden por su forma: *b/d*, *p/q*, *b/p* y *n/u* (R12). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Casos límite: signos y espacios de la traducción, respuestas de una letra, empates entre traducciones y avisos combinados (R8 a R11, CA11 a CA15) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | La corrección ya no devuelve mensajes que expliquen el resultado (R4, R11 eliminado, RN5 y criterios de aceptación) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Las letras que se confunden por su forma son un error leve (R1, R12, CA16 y CA17), [ADR-N-0031](../../adr-negocio.md#adr-n-0031-las-letras-que-se-confunden-por-su-forma-son-un-error-leve) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Validada | Enric Miralles |
| 2026-12-30 | Las confusiones entre *c*, *ç*, *s* y *ss*, y entre *ñ*, *ny* y *n*, son un error leve (R1, R13, CA18 a CA21). Cambio validado | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Recibe de E05-HU06 el R6 y los criterios CA8 y CA9 (R13, CA19 y CA22), [ADR-N-0032](../../adr-negocio.md#adr-n-0032-las-grafías-que-se-confunden-por-su-sonido-son-un-error-leve). Validada | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Implementada | Enric Miralles |

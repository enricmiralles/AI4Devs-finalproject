# E12-HU03 — Formas con dos palabras o dos alternativas

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** indicar que una forma de un verbo tiene dos palabras que hay que dar las dos, o dos
alternativas de las que vale cualquiera, **para** que la corrección sepa qué tiene que responder el alumno.

## Descripción

Algunas formas no son una sola palabra. Hay dos casos, que el catálogo tiene que distinguir:

- **Dos palabras obligatorias:** hay que dar las dos, como el pasado de *be*, *was / were*.
- **Dos alternativas opcionales:** vale cualquiera de las dos, como el pasado de *learn*, *learnt / learned*.

Esta historia amplía el alta (E12-HU02) y la modificación (E12-HU05) de un verbo. Cómo se puntúa cada caso lo decide
la corrección (E05): si en una forma de dos palabras obligatorias el alumno solo da una, puntúa en proporción; en una
forma con dos alternativas, vale cualquiera y dar las dos no resta.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | En cualquiera de las tres formas de un verbo (infinitivo, pasado simple o participio), el administrador puede indicar una segunda palabra. |
| R2 | Si indica una segunda palabra, tiene que elegir si las dos son obligatorias o si son dos alternativas de las que vale cualquiera. |
| R3 | En el listado y en la ficha del verbo se distingue a simple vista si una forma tiene dos palabras obligatorias o dos alternativas (p. ej. «was / were (las dos)» y «learnt / learned (cualquiera)»). |
| R4 | La búsqueda del catálogo encuentra el verbo por cualquiera de las dos palabras de una forma. |
| R5 | Una forma con dos palabras puede volver a tener una sola, quitando la segunda. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Una forma tiene como máximo dos palabras: una sola, dos obligatorias o dos alternativas ([ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)). |
| RN2 | Las dos palabras de una forma tienen que ser distintas entre sí, sin distinguir mayúsculas. |
| RN3 | Cada palabra cumple las mismas reglas que una forma de una sola palabra (E12-HU02, RN3, RN5 y RN6). |
| RN4 | Cada forma de un mismo verbo puede ser de un tipo distinto (p. ej. un pasado con dos alternativas y un participio con una sola palabra). |
| RN5 | En el infinitivo, la segunda palabra no cuenta para la regla del infinitivo único (E12-HU02, RN1): solo se compara la primera. |

## Criterios de aceptación

### CA1: Dos palabras obligatorias

- **Dado** que estoy dando de alta el verbo *be*
- **Cuando** indico el pasado *was* y *were* como dos palabras obligatorias
- **Entonces** el verbo se guarda y su ficha muestra que en el pasado hay que dar las dos

### CA2: Dos alternativas

- **Dado** que estoy dando de alta el verbo *learn*
- **Cuando** indico el pasado *learnt* y *learned* como dos alternativas
- **Entonces** el verbo se guarda y su ficha muestra que en el pasado vale cualquiera de las dos

### CA3: Sin elegir el tipo

- **Dado** que he indicado una segunda palabra en una forma
- **Cuando** intento guardar sin elegir si son obligatorias o alternativas
- **Entonces** veo un mensaje junto a esa forma y no se guarda

### CA4: Una tercera palabra

- **Dado** que una forma ya tiene dos palabras
- **Cuando** intento añadir una tercera
- **Entonces** no puedo hacerlo

### CA5: Palabras repetidas

- **Dado** que estoy indicando una forma con dos palabras
- **Cuando** escribo la misma palabra dos veces, aunque con otras mayúsculas
- **Entonces** veo un mensaje junto a esa forma y no se guarda

### CA6: Distinción en el listado

- **Dado** que el catálogo tiene *be* (pasado *was / were*, obligatorias) y *learn* (pasado *learnt / learned*, alternativas)
- **Cuando** veo el listado
- **Entonces** distingo a simple vista cuál de los dos pasados exige las dos palabras y cuál admite cualquiera

### CA7: Buscar por la segunda palabra

- **Dado** el verbo *learn* con el pasado *learnt / learned*
- **Cuando** busco «learned»
- **Entonces** el verbo *learn* aparece en el listado

### CA8: Volver a una sola palabra

- **Dado** un verbo con un participio de dos alternativas
- **Cuando** quito la segunda palabra y guardo
- **Entonces** el participio pasa a tener una sola palabra

## Fuera de alcance

- Cómo se puntúan las formas con dos palabras o con dos alternativas (E05).
- Formas con más de dos palabras o con más de dos alternativas.

## Decisiones relacionadas

- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Puede una forma tener más de dos palabras obligatorias o más de dos alternativas? | Responsable de producto | No: como máximo dos (RN1). |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E02-HU03 a E12-HU03: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |

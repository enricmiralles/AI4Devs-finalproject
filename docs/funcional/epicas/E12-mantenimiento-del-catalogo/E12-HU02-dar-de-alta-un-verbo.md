# E12-HU02 — Dar de alta un verbo

| Campo | Valor |
|---|---|
| Épica | [E12 — Mantenimiento del catálogo](epica.md) |
| Estado | Pendiente de revisar |
| Prioridad | Alta |
| Perfil | Administrador |
| Validada por | — |

## Historia

**Como** administrador, **quiero** dar de alta un verbo con sus tres formas y sus traducciones **para** que los
profesores puedan incluirlo en sus rondas y los alumnos practicarlo.

## Descripción

El catálogo llega precargado (E02-HU09), pero el administrador puede añadir los verbos que falten. Un verbo tiene su
infinitivo, su pasado simple, su participio, una o varias traducciones válidas y, opcionalmente, una imagen
(E12-HU04). Esta historia cubre las formas de una sola palabra; las formas con dos palabras obligatorias o con dos
alternativas se añaden en E12-HU03.

Las traducciones se aceptan en castellano o en catalán, indistintamente, sin indicar a qué idioma pertenece cada una
([ADR-N-0001](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)). La principal es la
que se muestra como respuesta correcta y como pista cuando la pista es la traducción; en la corrección vale cualquiera
(E05).

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Para dar de alta un verbo hay que indicar su infinitivo, su pasado simple y su participio. Los tres son obligatorios. |
| R2 | Hay que indicar al menos una traducción. Se pueden añadir tantas como se quiera, y cada una puede tener varias palabras (p. ej. «darse cuenta», «adonar-se»). |
| R3 | Una sola de las traducciones es la principal, la que se muestra como respuesta correcta. Por defecto es la primera que se añade; el administrador puede marcar otra antes de guardar. El orden de las demás no importa. |
| R4 | No se indica a qué idioma pertenece cada traducción. |
| R5 | El verbo se puede guardar sin imagen; la imagen se añade en el alta o después (E12-HU04). |
| R6 | El verbo nuevo queda activo: aparece en el catálogo y se puede incluir en las rondas. |
| R7 | Si algún dato no es válido, se muestra un mensaje junto al dato que falla y no se guarda nada. |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | No puede haber dos verbos con el mismo infinitivo, aunque se escriban con otras mayúsculas o con espacios al principio o al final ([ADR-N-0014](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)). Se tienen en cuenta también los verbos desactivados. |
| RN2 | Un verbo no puede tener dos traducciones iguales, aunque difieran en mayúsculas o en espacios al principio o al final. |
| RN3 | Cada forma es una sola palabra, solo con letras (sin acentos, números ni signos). Las formas con dos palabras se indican como se describe en E12-HU03. |
| RN4 | Las traducciones admiten letras, también con acentos, espacios, guiones, apóstrofos y el punto volado de la ela geminada (p. ej. «adonar-se», «posar-se d'acord», «col·locar»). |
| RN5 | Cada forma admite hasta 50 caracteres y cada traducción, hasta 100. |
| RN6 | Se quitan los espacios del principio y del final de las formas y las traducciones antes de guardarlas. |
| RN7 | Solo el administrador da de alta verbos. |

## Criterios de aceptación

### CA1: Alta correcta

- **Dado** que soy administrador y el catálogo no tiene el verbo *swim*
- **Cuando** doy de alta *swim – swam – swum* con las traducciones «nadar» y «nedar»
- **Entonces** el verbo aparece activo en el catálogo, con «nadar» como traducción principal

### CA2: Sin traducción

- **Dado** que estoy dando de alta un verbo
- **Cuando** intento guardarlo sin ninguna traducción
- **Entonces** veo un mensaje que indica que hace falta al menos una traducción y no se guarda

### CA3: Infinitivo repetido

- **Dado** que el catálogo ya tiene el verbo *go*, activo o desactivado
- **Cuando** intento dar de alta otro verbo con el infinitivo «Go»
- **Entonces** veo un mensaje que indica que ya existe un verbo con ese infinitivo y no se guarda

### CA4: Traducción repetida

- **Dado** que estoy dando de alta un verbo con la traducción «nadar»
- **Cuando** añado otra vez «Nadar»
- **Entonces** veo un mensaje que indica que la traducción está repetida y no se guarda

### CA5: Cambiar la traducción principal

- **Dado** que estoy dando de alta un verbo con las traducciones «nedar», que es la principal por ser la primera añadida, y «nadar»
- **Cuando** marco «nadar» como principal y guardo
- **Entonces** la ficha del verbo muestra «nadar» como la traducción que se muestra como respuesta correcta

### CA6: Dato obligatorio vacío

- **Dado** que estoy dando de alta un verbo
- **Cuando** dejo el pasado simple sin rellenar
- **Entonces** veo un mensaje junto al pasado simple y no se guarda

### CA7: Forma no válida

- **Dado** que estoy dando de alta un verbo
- **Cuando** escribo una forma con un número, un signo o más de 50 caracteres
- **Entonces** veo un mensaje junto a esa forma y no se guarda

### CA8: Alta sin imagen

- **Dado** que estoy dando de alta un verbo con sus formas y una traducción
- **Cuando** lo guardo sin añadir ninguna imagen
- **Entonces** el verbo se guarda y aparece entre los verbos sin imagen

## Fuera de alcance

- Formas con dos palabras obligatorias o con dos alternativas (E12-HU03).
- Añadir, cambiar o quitar la imagen (E12-HU04).
- Indicar a qué idioma pertenece cada traducción.
- Dar de alta varios verbos a la vez o importarlos desde un fichero: el catálogo inicial llega precargado (E02-HU09).

## Decisiones relacionadas

- [ADR-N-0001: Traducción válida en cualquier idioma de la plataforma](../../adr-negocio.md#adr-n-0001-traducción-válida-en-cualquier-idioma-de-la-plataforma)
- [ADR-N-0014: Catálogo precargado y ciclo de vida de sus verbos](../../adr-negocio.md#adr-n-0014-catálogo-precargado-y-ciclo-de-vida-de-sus-verbos)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Puede haber dos verbos con el mismo infinitivo (p. ej. *hang – hung – hung* y *hang – hanged – hanged*)? | Responsable de producto | No: el infinitivo es único; los casos especiales se resuelven con alternativas (E12-HU03) (RN1). |
| ¿Son adecuadas las longitudes máximas propuestas (50 caracteres por forma y 100 por traducción)? | Responsable de producto | |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Movida de E02-HU02 a E12-HU02: la consulta y la edición del catálogo se aplazan a después de E09 ([ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado)). Pasa a «Pendiente de revisar» | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones admiten la ela geminada (RN4) | Enric Miralles (redacción asistida por IA) |
| 2026-12-24 | Las traducciones no tienen orden: una es la principal, la que se muestra (Descripción, R3, CA1, CA5) | Enric Miralles (redacción asistida por IA) |

# E05-HU06 — Acentos que faltan o sobran

| Campo | Valor |
|---|---|
| Épica | [E05 — Corrección y puntuación](epica.md) |
| Estado | Implementada |
| Prioridad | Media (prioridad 2 del plazo) |
| Perfil | Alumno |
| Validada por | Enric Miralles |

## Historia

**Como** alumno, **quiero** que un acento o una diéresis olvidados, puestos de más o equivocados cuenten en parte,
**para** aprender a escribir bien la traducción sin que cuente como no saberla.

## Descripción

La corrección distingue las palabras con acento de las que no lo llevan: «reir» no es igual a «reír»
([ADR-N-0016](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)). Un acento mal puesto
es una falta de ortografía, no un desconocimiento del verbo, así que se trata como un error leve de escritura: la
respuesta es parcialmente correcta, con el mismo descuento que E05-HU05.

Los acentos aparecen sobre todo en las traducciones, porque las formas en inglés no llevan (E12-HU02). Es de prioridad 2
del plazo: si no cabe, una respuesta con un acento mal puesto vale 0.

## Requerimientos

| ID | Requerimiento |
|---|---|
| R1 | Es un error leve de acento: un acento que falta (p. ej. «reir» por «reír»), uno que sobra (p. ej. «cóger» por «coger») o uno equivocado (p. ej. «conéixer» por «conèixer»). La diéresis se trata igual que un acento (p. ej. «arguir» por «argüir»). |
| R2 | Una respuesta con un solo error de acento es parcialmente correcta y vale la mitad, como un error leve de escritura (E05-HU05). |
| R3 | *Eliminado: la corrección no devuelve mensajes.* |
| R4 | El error de acento cuenta como el único error leve admitido (E05-HU05): si además hay otro error leve en la misma palabra de una forma, o en cualquier parte de la traducción, la respuesta es incorrecta. |
| R5 | Se aplica a la traducción y a las formas: una forma no lleva acentos, así que un acento en una forma es un acento que sobra. |
| R6 | *Movido a E05-HU05 (R13).* |

## Reglas de negocio

| ID | Regla |
|---|---|
| RN1 | Solo se comprueba si la respuesta no es correcta (E05-HU01 y E05-HU03). |
| RN2 | Un error de acento descuenta lo mismo que un error leve de escritura: la mitad. |
| RN3 | Las mayúsculas no cambian nada: «REÍR» es correcta y «REIR» tiene un acento que falta. |
| RN4 | El criterio es el mismo en la práctica y en la prueba. |

## Criterios de aceptación

### CA1: Falta el acento

- **Dado** el verbo *laugh*, con la traducción «reír»
- **Cuando** respondo «reir»
- **Entonces** la traducción vale medio punto, veo «reír» como respuesta correcta

### CA2: Sobra el acento

- **Dado** el verbo *take*, con las traducciones «coger» y «agafar»
- **Cuando** respondo «cóger»
- **Entonces** la traducción vale medio punto, veo «coger» como respuesta correcta

### CA3: Acento equivocado

- **Dado** el verbo *know*, con la traducción «conèixer»
- **Cuando** respondo «conéixer»
- **Entonces** la traducción es parcialmente correcta y vale medio punto

### CA4: Falta la diéresis

- **Dado** el verbo *argue*, con las traducciones «discutir» y «argüir»
- **Cuando** respondo «arguir»
- **Entonces** la traducción vale medio punto, veo «argüir» como respuesta correcta

### CA5: Acento y otro error

- **Dado** el verbo *laugh*, con la traducción «reír»
- **Cuando** respondo «rier» (falta el acento y hay dos letras cambiadas de orden)
- **Entonces** la traducción es incorrecta, vale 0 y veo «reír» como respuesta correcta

### CA6: Acento en una forma

- **Dado** que tengo que completar el pasado de *go*
- **Cuando** respondo «wént»
- **Entonces** la forma es parcialmente correcta y vale medio punto

### CA7: Mayúsculas

- **Dado** el verbo *laugh*, con la traducción «reír»
- **Cuando** respondo «REÍR»
- **Entonces** la traducción es correcta y vale 1 punto

### CA8: Eñe

*Movido a E05-HU05 (CA19).*

### CA9: Ce trencada

*Movido a E05-HU05 (CA22).*

## Fuera de alcance

- Las búsquedas de la plataforma, que no distinguen los acentos (ADR-N-0016).
- Otros errores leves de escritura (E05-HU05).
- Cualquier cambio que no sea la corrección de las palabras de las formas y de las traducciones.

## Decisiones relacionadas

- [ADR-N-0002: Puntuación parcial de los errores leves de escritura](../../adr-negocio.md#adr-n-0002-puntuación-parcial-de-los-errores-leves-de-escritura)
- [ADR-N-0016: Los acentos en las búsquedas y en la corrección](../../adr-negocio.md#adr-n-0016-los-acentos-en-las-búsquedas-y-en-la-corrección)
- [ADR-N-0030: Criterios de corrección sin mensajes que expliquen el resultado](../../adr-negocio.md#adr-n-0030-criterios-de-corrección-sin-mensajes-que-expliquen-el-resultado)

## Dudas abiertas

| Duda | Responde | Respuesta |
|---|---|---|
| ¿Un acento que falta o que sobra es un error leve de escritura o una respuesta incorrecta? | Responsable de producto | Un error leve, con el mismo descuento (R2, RN2). Sin la prioridad 2 del plazo, la respuesta es incorrecta. |
| ¿Un acento equivocado (abierto por cerrado, como «conéixer» por «conèixer») cuenta igual? | Responsable de producto | Sí, como un acento que falta o que sobra (R1). |
| ¿La diéresis (p. ej. «argüir») se trata como un acento? | Responsable de producto | Sí (R1). |
| ¿Cómo se tratan «n» por «ñ» y «c» por «ç»? | Responsable de producto | Como un error leve de E05-HU05 (R13), adonde se ha movido R6. |

## Historial

| Fecha | Cambio | Autor |
|---|---|---|
| 2026-12-10 | Creación | Enric Miralles (redacción asistida por IA) |
| 2026-12-21 | Referencias actualizadas a las historias movidas a E12 (E12-HU02) por [ADR-N-0025](../../adr-negocio.md#adr-n-0025-el-mantenimiento-del-catálogo-se-aplaza-primera-fase-con-un-catálogo-fijo-precargado), sin cambiar su contenido | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Casos límite: «ñ» y «ç» se tratan como un error de acento (R6, CA8, CA9) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | La corrección ya no devuelve mensajes que expliquen el resultado (R3 eliminado, R6 y criterios de aceptación) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | R6, CA8 y CA9 («ñ» y «ç») se mueven a E05-HU05 (R13, CA19 y CA22), [ADR-N-0032](../../adr-negocio.md#adr-n-0032-las-grafías-que-se-confunden-por-su-sonido-son-un-error-leve) | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Alcance precisado: los acentos solo cambian la corrección de palabras y traducciones | Enric Miralles (redacción asistida por IA) |
| 2026-12-30 | Validada | Enric Miralles |
| 2026-12-30 | Implementada | Enric Miralles |

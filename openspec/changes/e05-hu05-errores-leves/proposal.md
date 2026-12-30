# Proposal

## Why

La corrección da por mala cualquier palabra que no coincida con el catálogo, también cuando es un despiste al escribir.
Distinguirlo es el elemento diferencial del producto. Parte de
[E05-HU05](../../../docs/funcional/epicas/E05-correccion-y-puntuacion/E05-HU05-errores-leves-de-escritura.md).

## What Changes

- Una palabra o traducción con un solo error leve pasa a ser parcialmente correcta y vale la mitad.
- También es un error leve confundir *c*, *ç*, *s* y *ss*, o *ñ* con *ny* o *n*.
- Las teclas vecinas se deducen de la posición de las teclas del teclado QWERTY, no de una lista de casos.
- En las formas, los puntos pasan a sumar lo que vale cada palabra acertada, también las que tienen un error leve.

Fuera del alcance de este cambio:

- Los acentos y la diéresis que faltan, sobran o están equivocados (E05-HU06).
- La corrección con IA (E09).
- Que el profesor ajuste el descuento o los tipos de error, y otros teclados.
- Cómo se presenta la corrección, sus textos, su API y lo que se guarda (E06 y E07).

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `correccion-de-respuestas`: se añaden los errores leves de escritura y cambia la puntuación de formas y traducciones.

## Impact

- `IrregularVerbs.Domain/Correccion`, con sus unit tests.
- Sin cambios en la base de datos, la API, el cliente ni la versión del cliente.

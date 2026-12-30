# Proposal

## Why

La corrección ya puntúa las formas de una palabra, pero no la traducción, que la práctica (E06) y la prueba (E07)
también necesitan. Parte de
[E05-HU03](../../../docs/funcional/epicas/E05-correccion-y-puntuacion/E05-HU03-corregir-la-traduccion.md).

## What Changes

- Corrección de la traducción frente a las del catálogo, con su estado, sus puntos y la respuesta correcta que se
  muestra.
- Al comparar traducciones, el punto volado y el punto son equivalentes.

Fuera del alcance de este cambio:

- Los errores leves y los acentos que faltan o sobran (E05-HU05 y E05-HU06).
- Las traducciones que no están en el catálogo, con la corrección con IA (E09-HU01).
- Las formas con dos palabras (E05-HU02) y la nota (E05-HU04).
- Cómo se presenta la corrección, sus textos, su API y lo que se guarda (E06 y E07).

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `correccion-de-respuestas`: se añade la corrección de la traducción y la equivalencia del punto volado.

## Impact

- `IrregularVerbs.Domain/Correccion`, con sus unit tests. Cambia la forma del resultado de la corrección, que todavía
  no consume ningún caso de uso.
- Sin cambios en la base de datos, la API, el cliente ni la versión del cliente.

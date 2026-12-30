# Proposal

## Why

La corrección no admite las formas con dos palabras (p. ej. *was / were*) y da por incorrecta cualquier respuesta con
palabras de más, así que la práctica (E06) y la prueba (E07) no pueden corregir todo el catálogo. Parte de
[E05-HU02](../../../docs/funcional/epicas/E05-correccion-y-puntuacion/E05-HU02-formas-con-dos-palabras-y-palabras-de-mas.md).

## What Changes

- Una forma admite varias palabras, con los separadores de la historia (R1).
- Se corrigen las formas con dos palabras obligatorias y con dos alternativas.
- Los puntos son proporcionales a las palabras acertadas y las palabras de más restan, también en las formas de una
  palabra, que dejan de ser solo correctas o incorrectas.

Fuera del alcance de este cambio:

- Los errores leves (E05-HU05): una palabra mal escrita vale 0, así que «learnt learnd» (CA9) vale 1/2 y no 3/4.
- Los acentos (E05-HU06) y la nota (E05-HU04).
- Cómo se presenta la respuesta correcta de dos palabras (R7), sus textos, su API y lo que se guarda (E06 y E07). La
  corrección solo devuelve las dos palabras y si hay que dar las dos o vale cualquiera.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `correccion-de-respuestas`: cambia la corrección de una forma (varias palabras y puntuación parcial) y se añaden los
  separadores.

## Impact

- `IrregularVerbs.Domain/Correccion`, con sus unit tests. Ningún caso de uso consume todavía la corrección.
- Sin cambios en la base de datos, la API, el cliente ni la versión del cliente.

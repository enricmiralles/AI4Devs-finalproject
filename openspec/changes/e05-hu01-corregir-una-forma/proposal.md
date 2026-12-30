# Proposal

## Why

La práctica (E06) y la prueba (E07) necesitan decidir si cada forma que completa el alumno es correcta, cuánto vale y
cuál era la respuesta. [E05-HU01](../../../docs/funcional/epicas/E05-correccion-y-puntuacion/E05-HU01-corregir-una-forma-del-verbo.md)
es la base de esa corrección: las demás historias de E05 la amplían.

> La historia está en «Pendiente de validar», y la regla de `openspec/config.yaml` pide partir de una `Validada`. La
> propuesta se ha preparado a petición del responsable de producto; la historia debería validarse antes de implementar.

## What Changes

- Corrección de una forma de una sola palabra (infinitivo, pasado simple o participio) frente al catálogo, con su
  resultado, sus puntos, la forma del verbo que se ha escrito por error y la respuesta correcta.
- Campos que se corrigen según la pista.

Fuera del alcance de este cambio:

- Las formas con dos palabras o dos alternativas como forma pedida (E05-HU02).
- La traducción (E05-HU03), la nota (E05-HU04) y los errores leves y acentos (E05-HU05 y E05-HU06).
- Cómo se presenta la corrección, sus textos, su API y lo que se guarda (E06 y E07). CA8 se cumple aquí al haber una
  sola corrección; su recorrido por la práctica y la prueba se comprueba en esas épicas.

## Capabilities

### New Capabilities

- `correccion-de-respuestas`: cómo se corrige y puntúa lo que responde el alumno.

### Modified Capabilities

Ninguna.

## Impact

- `IrregularVerbs.Shared` (tipo de resultado) e `IrregularVerbs.Domain` (corrección), con sus unit tests.
- Sin cambios en la base de datos, la API, el cliente ni la versión del cliente.

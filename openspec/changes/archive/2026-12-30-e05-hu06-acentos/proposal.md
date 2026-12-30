# Proposal

## Why

Un acento o una diéresis mal puestos hoy dan la respuesta por mala, aunque es una falta de ortografía y no un
desconocimiento del verbo. Parte de
[E05-HU06](../../../docs/funcional/epicas/E05-correccion-y-puntuacion/E05-HU06-acentos-que-faltan-o-sobran.md).

## What Changes

- Un acento o una diéresis que falta, que sobra o equivocado es un error leve: la respuesta vale la mitad y cuenta como
  el único admitido.

Fuera del alcance de este cambio:

- Cualquier cosa que no sea la corrección de las palabras de las formas y de las traducciones.
- Las búsquedas de la plataforma, que siguen sin distinguir los acentos.
- Los demás errores leves, ya resueltos en E05-HU05 (también «ñ» y «ç»).

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `correccion-de-respuestas`: un error de acento pasa a ser un error leve.

## Impact

- `IrregularVerbs.Domain/Correccion`, con sus unit tests.
- Sin cambios en la base de datos, la API, el cliente ni la versión del cliente.

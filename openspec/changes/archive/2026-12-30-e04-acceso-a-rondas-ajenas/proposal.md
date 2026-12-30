## Why

Las historias de creación, copia y consulta de rondas han ganado un criterio de control de acceso que las specs vivas no
recogen o recogen solo en parte: qué pasa al intentar alcanzar un curso o una ronda de otro profesor conociendo su
dirección. Parte de las historias, ya implementadas,
[E04-HU01](../../../docs/funcional/epicas/E04-rondas/E04-HU01-crear-una-ronda.md) (CA13),
[E04-HU02](../../../docs/funcional/epicas/E04-rondas/E04-HU02-crear-una-ronda-a-partir-de-otra.md) (CA8) y
[E04-HU03](../../../docs/funcional/epicas/E04-rondas/E04-HU03-consultar-las-rondas-de-mi-curso.md) (CA12).

## What Changes

- Las specs vivas recogen esos tres criterios.
- El comportamiento no cambia: el código ya lo cumple. Solo se completan las pruebas que falten.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities
- `creacion-de-rondas`: el curso ajeno se trata como inexistente.
- `copia-de-rondas`: no se puede partir de la ronda de otro profesor.
- `consulta-de-rondas`: el control de acceso cubre la lista y el detalle, también por dirección directa.

## Impact

- Specs y, si hace falta, tests. Sin cambios de API, de base de datos ni de versión del cliente.

## Fuera de alcance

- El resto de cada historia, ya recogido en las specs vivas.
- Los criterios de acceso de E04-HU04, HU05, HU06 y HU08, que van con el cambio de cada historia.

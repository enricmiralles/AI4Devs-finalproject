## Why

Las listas suelen acumular las semanas anteriores y marcarlas de nuevo es trabajo repetido. Parte de la historia
[E04-HU02](../../../docs/funcional/epicas/E04-rondas/E04-HU02-crear-una-ronda-a-partir-de-otra.md) (Validada).

## What Changes

- En «Nueva ronda», elegir una ronda del curso como punto de partida de los verbos y el máximo.

## Capabilities

### New Capabilities
- `copia-de-rondas`: qué se copia al partir de otra ronda.

### Modified Capabilities

Ninguna en `openspec/specs/`.

## Impact

- Solo cliente: usa la lista y el detalle de rondas. Sin cambios de API ni de base de datos.
- Depende de `e04-hu01-crear-una-ronda` y `e04-hu03-consultar-las-rondas`.

## Fuera de alcance de la historia

- CA5 en su parte de «cambiar los verbos» (E04-HU05): se comprueba que las dos rondas son independientes en los datos.
- CA4 se prueba con un verbo desactivado preparado: la plataforma todavía no permite desactivarlos (E12).

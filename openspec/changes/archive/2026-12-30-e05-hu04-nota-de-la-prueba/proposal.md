# Proposal

## Why

La corrección puntúa cada respuesta, pero no calcula la nota de una prueba, que la prueba (E07) y el seguimiento (E08)
necesitan. Parte de
[E05-HU04](../../../docs/funcional/epicas/E05-correccion-y-puntuacion/E05-HU04-nota-de-la-prueba.md).

## What Changes

- Cálculo de la nota a partir de las respuestas corregidas: puntos obtenidos y posibles, nota exacta y nota que se
  muestra.

Fuera del alcance de este cambio:

- Mostrar la nota (R4) y guardarla (R5): no hay todavía prueba, pantalla, API ni datos (E07). Aquí se calculan los dos
  valores que se mostrarán y guardarán.
- Qué verbos entran en la prueba y volver a corregirla (E07); la nota máxima de la ronda (E08).

## Capabilities

### New Capabilities

- `nota-de-la-prueba`: cómo se calcula y se redondea la nota de una prueba.

### Modified Capabilities

Ninguna.

## Impact

- `IrregularVerbs.Domain/Correccion`, con sus unit tests. Ningún caso de uso lo consume todavía.
- Sin cambios en la base de datos, la API, el cliente ni la versión del cliente.

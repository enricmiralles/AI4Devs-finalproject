# Proposal

## Why

El profesor puede crear y consultar rondas, pero no corregirlas ni quitarlas. Parte de las historias `Validada`
[E04-HU04](../../../docs/funcional/epicas/E04-rondas/E04-HU04-cambiar-nombre-fechas-y-maximo-de-una-ronda.md),
[E04-HU05](../../../docs/funcional/epicas/E04-rondas/E04-HU05-cambiar-los-verbos-de-una-ronda.md) y
[E04-HU06](../../../docs/funcional/epicas/E04-rondas/E04-HU06-borrar-una-ronda.md).

## What Changes

- El profesor edita en una sola pantalla el nombre, las fechas, el máximo y los verbos de una ronda, y todo se guarda o
  nada.
- El profesor borra una ronda desde su pantalla, con confirmación.
- Los cambios que pierden datos se avisan antes y exigen confirmación.
- Quedan preparados los puntos de enganche para las prácticas y las pruebas, que todavía no existen: el recuento de
  actividad de una ronda (cero mientras E06 y E07 no lo aporten) y los avisos internos de que una ronda se borra, cambia
  de verbos o se queda sin ellos.

## Capabilities

### New Capabilities

- `edicion-de-rondas`: cambiar el nombre, las fechas y el máximo de una ronda (E04-HU04).
- `cambio-de-verbos-de-rondas`: cambiar los verbos de una ronda (E04-HU05).
- `borrado-de-rondas`: borrar una ronda (E04-HU06).

### Modified Capabilities

Ninguna.

## Fuera de alcance

- Lo que cada historia declara fuera de alcance.
- Guardar, contar y borrar prácticas (E06) y pruebas (E07). Los avisos y recuentos se construyen y se prueban con
  actividad simulada.
- Criterios que **no se pueden verificar de extremo a extremo** con este cambio y que las épicas indicadas MUST cubrir:

| Criterio | Qué queda pendiente | Épica |
|---|---|---|
| E04-HU04 CA1, CA2, CA4, CA22; E04-HU05 CA5, CA22 | Que las prácticas y pruebas reales se conserven | E06, E07 |
| E04-HU04 CA3, CA9; E04-HU05 CA3 | Que el alumno pueda o no practicar y hacer pruebas | E06, E07 |
| E04-HU04 CA12; E04-HU05 CA19; E04-HU06 CA12 | La prueba empezada antes del cambio o del borrado | E07 |
| E04-HU04 CA13 | Las notas en el historial (que la ronda se oculta sí se verifica) | E08 |
| E04-HU04 CA14, CA24; E04-HU05 CA9, CA17 | Desactivar verbos desde la plataforma (se prueba con datos preparados) | E12 |
| E04-HU05 CA2, CA18; E04-HU06 CA3, CA4, CA11; E04-HU04 CA24 | Recuentos y borrado de actividad real | E06, E07 |
| E04-HU06 CA7 | Borrar el curso | E13 |

Por ello las tres historias no quedan completas solo con este cambio. Como solo se archiva con las historias de origen
en `Implementada`, una persona decidirá si las da por implementadas con estos pendientes.

## Impact

- Dominio, aplicación, infraestructura, DTO, textos, API (`RondasController`) y cliente (rondas). Sin cambios de base de
  datos.
- Cambia la API: hay que subir la versión del cliente.
- Se aparta de `readme.md` (un solo `PUT` y borrado con actividad); ver `design.md`.

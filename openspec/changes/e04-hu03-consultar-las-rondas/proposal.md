## Why

El profesor necesita ver qué tienen que estudiar sus alumnos y qué verbos son nuevos. Parte de la historia
[E04-HU03](../../../docs/funcional/epicas/E04-rondas/E04-HU03-consultar-las-rondas-de-mi-curso.md) (Validada).

## What Changes

- Lista de rondas en la página del curso, con situación, fechas, número de verbos y máximo.
- Detalle de ronda con sus verbos y los nuevos señalados.

## Capabilities

### New Capabilities
- `consulta-de-rondas`: qué ve el profesor de sus rondas y cómo se calculan la situación y los verbos nuevos.

### Modified Capabilities

Ninguna en `openspec/specs/`.

## Impact

- API: `GET /api/cursos/{id}/rondas`, `GET /api/rondas/{id}`; sube la versión del cliente.
- Cliente: apartado «Rondas» del profesor y página de detalle. Sin cambios de base de datos.
- Depende de `e04-hu01-crear-una-ronda`.

## Fuera de alcance de la historia

- La consulta del alumno (E04-HU08) y las prácticas, pruebas y notas (E08).
- R6 y la parte de RN2 sobre cursos finalizados o rondas sin verbos se implementan y se prueban con datos preparados: la
  plataforma todavía no permite provocarlos (E13-HU08, E12-HU09).

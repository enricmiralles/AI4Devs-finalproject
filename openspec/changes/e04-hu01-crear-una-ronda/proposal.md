## Why

El profesor no puede decir a sus alumnos qué verbos estudiar. Parte de la historia
[E04-HU01](../../../docs/funcional/epicas/E04-rondas/E04-HU01-crear-una-ronda.md) (Validada).

## What Changes

- El profesor crea rondas en sus cursos: nombre, fechas, verbos del catálogo y máximo opcional.
- Zona horaria de la plataforma configurable, que decide qué día es «hoy».
- «Mis cursos» muestra el número de rondas (E04-HU09 R2).

## Capabilities

### New Capabilities
- `creacion-de-rondas`: datos, reglas y permisos para crear una ronda.

### Modified Capabilities

Ninguna en `openspec/specs/`.

## Impact

- Dominio y base de datos: `Ronda` y `RondaVerbo`, con migración.
- API: `GET /api/verbos`, `POST /api/cursos/{id}/rondas`; sube la versión del cliente.
- Configuración: `Plataforma:ZonaHoraria` en `appsettings.json`.
- Cliente: página «Nueva ronda».
- Depende de `e04-hu09-mis-cursos`.

## Fuera de alcance de la historia

- La lista de rondas (R6) la muestra `e04-hu03-consultar-las-rondas`.
- Partir de otra ronda (E04-HU02) y cambiarla (E04-HU04, E04-HU05).

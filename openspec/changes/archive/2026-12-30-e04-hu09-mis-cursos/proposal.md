## Why

Sin gestión de cursos, nadie puede llegar a las rondas: falta la pantalla desde la que entrar en un curso. Parte de la
historia [E04-HU09](../../../docs/funcional/epicas/E04-rondas/E04-HU09-mis-cursos.md) (Validada).

## What Changes

- Opción «Mis cursos» en el menú y destino por defecto tras iniciar sesión.
- Lista de solo lectura de los cursos de la persona y entrada a la página de cada curso, con su apartado «Rondas».
- Salto directo a su curso para el alumno sin perfiles que solo tiene uno.

## Capabilities

### New Capabilities
- `mis-cursos`: qué cursos ve cada persona, cómo entra en ellos y a dónde llega al iniciar sesión.

### Modified Capabilities

Ninguna. `cursos` no cambia: sigue sin haber gestión de cursos.

## Impact

- API: nuevos `GET /api/cursos/mios` y `GET /api/cursos/{id}`; sube la versión del cliente.
- Cliente: página de cursos, página de curso, menú; redirección por defecto del inicio de sesión.
- Sin cambios de base de datos.

## Fuera de alcance de la historia

- El número de rondas de cada curso (R2) lo incorpora `e04-hu01-crear-una-ronda`, que crea las rondas.
- El contenido del apartado «Rondas» del profesor (R6) es de `e04-hu03-consultar-las-rondas`; el del alumno queda vacío
  hasta E04-HU08.

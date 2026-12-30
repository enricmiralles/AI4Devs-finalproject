## Context

Hay catálogo (`Verbo`, `ListarVerbosActivosQuery`, sin controller) y cursos. No existe la ronda. El modelo de datos y las
rutas son los de `readme.md` (3 y 4.2). Prototipo de Stitch: pantalla «Nueva ronda».

## Goals / Non-Goals

**Goals:** crear rondas. **Non-Goals:** editar, borrar, copiar; prácticas y pruebas.

## Decisions

- **`Ronda` es agregado raíz** (`Domain/Rondas`), con `RondaVerbo` como entidad propia y `VersionVerbos = 1`. Columnas,
  índices y FK, los de `readme.md`. Sin eventos de dominio: crear una ronda no modifica otro agregado.
- **Reglas en el dominio:** nombre (recorte, longitud, `TextoBusqueda.Normalizar`), fechas, máximo y al menos un verbo (ids
  repetidos se ignoran). El command comprueba curso propio (`CursoNoEncontrado`), no finalizado (`CursoFinalizado`), verbos
  existentes y activos (`RondaVerboNoDisponible`) y nombre libre (`RondaNombreRepetido`).
- **Nombre repetido concurrente:** la violación del índice único (`SqlState` 23505) se traduce en Infrastructure a
  `RondaNombreRepetido`, para que no salga como error 500.
- **«Hoy»:** `IFechaPlataforma.Hoy()` (`DateOnly`) convierte la hora del `TimeProvider` a `Plataforma:ZonaHoraria`
  (`Europe/Madrid` en `appsettings.json`). Si la zona no existe, la app no arranca. El dominio recibe la fecha. Alternativa
  descartada: la zona del servidor. **Propuesta de ADR técnico** (no se registra sin confirmación).
- **Catálogo en el cliente:** `GET /api/verbos` devuelve los activos, sin parámetros; es un dato maestro con caché en
  `IVerbosService` y la búsqueda por infinitivo se hace en el navegador con `TextoBusqueda.Contiene`. `readme.md` prevé
  búsqueda en formas y traducciones para E12; no se adelanta.
- **Página dedicada** `/mis-cursos/{CursoId}/rondas/nueva`, no `Modal`: la elección entre muchos verbos no cabe bien.
  `frontend.md` pide `Modal` para las altas; se propone al usuario añadir esta excepción.
- **Fechas** `DateOnly` en DTO, dominio y columnas `date`.
- **Máximo con decimales:** mensaje de conversión de `InputNumber` traducido; la API rechaza el JSON no entero.

## Risks / Trade-offs

- [La imagen Docker sin datos de zonas horarias] → comprobar en el contenedor que `Europe/Madrid` se resuelve.
- [Los curso finalizados no se pueden provocar desde la app] → los tests marcan `Finalizado` directamente en la BD o por
  reflexión; no se añade `Finalizar` (E13).

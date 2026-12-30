## Context

Las rondas se crean con `e04-hu01-crear-una-ronda`. Rutas de `readme.md` (4.2). Prototipo de Stitch: «Rondas del curso» y
«Detalle de ronda».

## Goals / Non-Goals

**Goals:** consulta del profesor. **Non-Goals:** consulta del alumno, edición y seguimiento.

## Decisions

- **Cálculos en el dominio, nada guardado:** `Ronda.Situacion(hoy, cursoFinalizado)` devuelve `SituacionRonda`
  (`NoEmpezada`, `Activa`, `Pasada`, `NoAbierta`, `SinVerbos`, en `Shared`); los verbos nuevos se calculan con las rondas del
  curso de fecha anterior. `hoy` sale de `IFechaPlataforma`.
- **Orden:** `FechaInicio` descendente y, a igualdad, `Id` descendente (la identidad crece con la creación; el modelo no tiene
  fecha de creación).
- **Autorización** `[AuthorizeActions(Rol.Profesor)]` y filtro por profesor: `CursoNoEncontrado` o `RondaNoEncontrada`.
- **`GET /api/rondas/{id}`** devuelve cada verbo con `EsNuevo` y `Activo`. El indicador de prácticas o pruebas que prevé
  `readme.md` llega con E04-HU05, E06 y E07.
- **Formas de dos palabras:** se componen en el cliente según `CombinacionPalabras`; la «o» es una clave de `Textos`.
- **Cliente:** `[PersistentState]` y `[StreamRendering]` en la lista y el detalle (`/mis-cursos/rondas/{RondaId:int}`, bajo `/mis-cursos` para que el menú lo marque). La tabla se apila
  en móvil. Las fechas se muestran en el formato de la cultura.

## Risks / Trade-offs

- [Calcular los nuevos carga todas las rondas del curso] → son decenas; una sola consulta con sus verbos.

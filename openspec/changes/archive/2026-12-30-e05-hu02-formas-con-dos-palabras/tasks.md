# Tasks

## 1. Domain (docs/dev-standards/backend.md y tests.md)

- [x] 1.1 Corregir en `CorrectorRespuestas.CorregirForma` las tres combinaciones con varias palabras y puntos proporcionales (design.md), sustituir el test de `NotSupportedException` y añadir un test por cada escenario de E05-HU02 de la spec y por cada ejemplo de RN4; se verifica ejecutando los tests de Domain.

## 2. Comprobación final

- [x] 2.1 Ejecutar `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y comprobar que pasa.

# Tasks

## 1. Domain (docs/dev-standards/backend.md y tests.md)

- [ ] 1.1 Separar `CorreccionRespuesta` en base, `CorreccionForma` y `CorreccionTraduccion` (design.md), sin cambiar la corrección de las formas; se verifica ejecutando los tests de Domain existentes.
- [ ] 1.2 Añadir `CorrectorRespuestas.CorregirTraduccion` con la equivalencia del punto volado y un test por cada criterio CA1 a CA9 de E05-HU03; se verifica ejecutando los tests de Domain.

## 2. Comprobación final

- [ ] 2.1 Ejecutar `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y comprobar que pasa.

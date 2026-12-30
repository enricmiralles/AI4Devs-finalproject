# Tasks

## 1. Domain: detección del error leve (docs/dev-standards/backend.md y tests.md)

- [ ] 1.1 Añadir `TecladoQwerty` (vecinas calculadas por la posición de las teclas y pares de R12 y grupos de R13) con unit tests de vecinas en la misma fila, en filas contiguas, no vecinas, simetría, pares de R12 y grupos de R13; se verifica ejecutando los tests de Domain.
- [ ] 1.2 Añadir `ErrorLeve` (sustitución, falta, sobra, trasposición, grafías de distinta longitud, signos, una sola letra) con unit tests de cada caso y de dos errores; se verifica ejecutando los tests de Domain.

## 2. Domain: puntuación (docs/dev-standards/backend.md y tests.md)

- [ ] 2.1 Puntuar el error leve en `CorrectorRespuestas.CorregirForma` (asignación de palabras y RN2) con un test por CA1 a CA8, CA15 a CA17 y CA21 de E05-HU05, y actualizar E05-HU02 CA9 a 3/4; se verifica ejecutando los tests de Domain.
- [ ] 2.2 Puntuar el error leve en `CorregirTraduccion` con un test por CA9 a CA14, CA18 a CA20 y CA22; se verifica ejecutando los tests de Domain.

## 3. Comprobación final

- [ ] 3.1 Ejecutar `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y comprobar que pasa.

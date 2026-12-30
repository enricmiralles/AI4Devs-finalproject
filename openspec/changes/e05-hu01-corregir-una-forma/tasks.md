# Tasks

## 1. Shared (docs/dev-standards/backend.md)

- [ ] 1.1 Añadir `ResultadoRespuesta` a `IrregularVerbs.Shared` con los valores de `readme.md` (3.2); se verifica con `dotnet build IrregularVerbs.slnx`.

## 2. Domain (docs/dev-standards/backend.md y tests.md)

- [ ] 2.1 Crear en `IrregularVerbs.Domain/Correccion` la normalización de respuestas, con tests de mayúsculas, espacios, puntuación final, apóstrofos, respuesta que solo tiene signos y acentos que sí cuentan (CA2, CA11); se verifica ejecutando los tests de Domain.
- [ ] 2.2 Crear la corrección de una forma (correcta, sin responder, otra forma, incorrecta) con un test por CA1, CA3, CA4, CA5, CA6, CA8, CA9 y CA10, y para la forma pedida doble y el campo traducción (se rechazan); se verifica ejecutando los tests de Domain.
- [ ] 2.3 Añadir los campos a completar según la pista, con un test para cada una de las cuatro pistas (CA7); se verifica ejecutando los tests de Domain.

## 3. Comprobación final

- [ ] 3.1 Ejecutar `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y comprobar que pasa, incluido `ReferenciasProyectosTests`.

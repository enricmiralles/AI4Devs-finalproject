# Tasks

## 1. Domain (docs/dev-standards/backend.md y tests.md)

- [ ] 1.1 Admitir en `ErrorLeve` el cambio de acento o diéresis, con los grupos de vocales en `TecladoQwerty` y sus unit tests; se verifica ejecutando los tests de Domain.
- [ ] 1.2 Añadir un test de corrección por CA1 a CA7 de E05-HU06 y ajustar los de E05-HU01 («wént») y E05-HU03 CA6 («reir»), que pasan a valer 1/2; se verifica ejecutando los tests de Domain.

## 2. Comprobación final

- [ ] 2.1 Ejecutar `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y comprobar que pasa.

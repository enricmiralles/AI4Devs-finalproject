## 1. Dominio (docs/dev-standards/backend.md)

- [x] 1.1 `Situacion` y verbos nuevos; unit tests con los límites de fecha, curso finalizado, sin verbos y misma fecha de inicio

## 2. Aplicación y API (backend.md, api-cliente.md)

- [x] 2.1 `ListarRondasCursoQuery` y `ObtenerRondaQuery` `[AuthorizeActions(Rol.Profesor)]` con sus DTO; unit tests de orden y de ajenos
- [x] 2.2 `GET /api/cursos/{id}/rondas` y `GET /api/rondas/{id}`; tests de integración (curso finalizado preparado en la BD)
- [x] 2.3 Comprobar que `VersionCliente.Actual` y `Version` están subidas para este despliegue

## 3. Cliente (docs/dev-standards/frontend.md, localizacion.md)

- [x] 3.1 `IRondasService` (listar y obtener); compila en host y WebAssembly
- [x] 3.2 Lista en la pestaña «Rondas», con estado vacío y botón «Nueva ronda» (no en curso finalizado)
- [x] 3.3 Detalle de ronda según el prototipo; comprobar en móvil
- [x] 3.4 Claves en `Textos` (`es`, `ca`, Designer); `RecursoTextosTests`

## 4. Verificación

- [x] 4.1 E2E: crear dos rondas, ver el orden y el verbo nuevo en la segunda

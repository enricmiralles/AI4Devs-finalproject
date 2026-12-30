## 1. DTO y aplicación (backend.md, api-cliente.md)

- [x] 1.1 Campos `NumeroPracticas`, `NumeroPruebas` y `NotaMaxima` en `RondaResumenDTO` y DTO de las tarjetas
- [x] 1.2 `ListarRondasCursoQuery` `[RequiereUsuario]` con la rama del alumno; unit tests: no empezada, sin verbos, pasada, curso finalizado, ajeno, baja y orden
- [x] 1.3 `ObtenerTarjetasRondaQuery` `[RequiereUsuario]`; unit tests: orden de verbos, máximo, ronda no empezada, sin verbos y ajena

## 2. API (api-cliente.md)

- [x] 2.1 `GET /api/rondas/{id}/tarjetas` y documentación de Swagger de los dos endpoints
- [x] 2.2 Subir `VersionCliente.Actual` y añadirla a `Version`
- [x] 2.3 Tests de integración del alumno y del profesor (curso finalizado preparado en la BD)
- [x] 2.4 Tests de integración de CA11 y CA12: otro curso, baja, sin curso, otro profesor, ronda no empezada y sin verbos

## 3. Cliente (frontend.md, localizacion.md)

- [x] 3.1 `IRondasService.ObtenerTarjetasAsync`; compila en host y WebAssembly
- [x] 3.2 Panel del alumno según el prototipo: saludo, activas, pasadas y sin rondas; comprobar en móvil
- [x] 3.3 Página de verbos de la ronda, compartiendo la tabla con `DetalleRonda`
- [x] 3.4 Claves en `Textos` (`es`, `ca`, Designer); `RecursoTextosTests`

## 4. Verificación

- [x] 4.1 E2E: el alumno ve una ronda activa y una pasada, no la próxima, y abre los verbos; actualizar `MisCursosTests`

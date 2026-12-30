## 1. DTO y aplicación (backend.md, api-cliente.md)

- [ ] 1.1 Campos `NumeroPracticas`, `NumeroPruebas` y `NotaMaxima` en `RondaResumenDTO` y DTO de las tarjetas
- [ ] 1.2 `ListarRondasCursoQuery` `[RequiereUsuario]` con la rama del alumno; unit tests: no empezada, sin verbos, pasada, curso finalizado, ajeno, baja y orden
- [ ] 1.3 `ObtenerTarjetasRondaQuery` `[RequiereUsuario]`; unit tests: orden de verbos, máximo, ronda no empezada, sin verbos y ajena

## 2. API (api-cliente.md)

- [ ] 2.1 `GET /api/rondas/{id}/tarjetas` y documentación de Swagger de los dos endpoints
- [ ] 2.2 Subir `VersionCliente.Actual` y añadirla a `Version`
- [ ] 2.3 Tests de integración del alumno y del profesor (curso finalizado preparado en la BD)
- [ ] 2.4 Tests de integración de CA11 y CA12: otro curso, baja, sin curso, otro profesor, ronda no empezada y sin verbos

## 3. Cliente (frontend.md, localizacion.md)

- [ ] 3.1 `IRondasService.ObtenerTarjetasAsync`; compila en host y WebAssembly
- [ ] 3.2 Panel del alumno según el prototipo: saludo, activas, pasadas y sin rondas; comprobar en móvil
- [ ] 3.3 Página de verbos de la ronda, compartiendo la tabla con `DetalleRonda`
- [ ] 3.4 Claves en `Textos` (`es`, `ca`, Designer); `RecursoTextosTests`

## 4. Verificación

- [ ] 4.1 E2E: el alumno ve una ronda activa y una pasada, no la próxima, y abre los verbos; actualizar `MisCursosTests`

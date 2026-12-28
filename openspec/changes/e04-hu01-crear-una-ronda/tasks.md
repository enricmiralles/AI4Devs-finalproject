## 1. Dominio (docs/dev-standards/backend.md)

- [ ] 1.1 `Ronda` y `RondaVerbo` con sus reglas y claves de error; unit tests de nombre, fechas, máximo y verbos

## 2. Persistencia (docs/dev-standards/backend.md)

- [ ] 2.1 Configuración EF, `IRepositoryRonda` y migración de `DbContext`; verificar restricciones con tests de integración
- [ ] 2.2 Traducir la violación del índice único a `RondaNombreRepetido`; test de integración

## 3. Aplicación y configuración (docs/dev-standards/backend.md)

- [ ] 3.1 `IFechaPlataforma` y `Plataforma:ZonaHoraria` (arranque falla si no existe); unit tests en los cambios de día y de hora, y comprobación en Docker
- [ ] 3.2 `CrearRondaCommand` `[AuthorizeActions(Rol.Profesor)]`; unit tests de curso ajeno, finalizado, verbo no disponible y nombre repetido
- [ ] 3.3 Añadir `NumeroRondas` a `ListarMisCursosQuery`; test

## 4. API (docs/dev-standards/api-cliente.md)

- [ ] 4.1 `CrearRondaRequest` con DataAnnotations y claves de `Errores` en `es` y `ca`
- [ ] 4.2 `VerbosController` (`GET`) y `POST /api/cursos/{id}/rondas`; tests de integración de permisos y errores
- [ ] 4.3 Comprobar que `VersionCliente.Actual` y `Version` están subidas para este despliegue

## 5. Cliente (docs/dev-standards/frontend.md, localizacion.md)

- [ ] 5.1 `IVerbosService` con caché y `IRondasService.CrearAsync`; compila en host y WebAssembly
- [ ] 5.2 Página «Nueva ronda» según el prototipo, con buscador y elegidos; número de rondas en «Mis cursos»
- [ ] 5.3 Claves en `Textos` (`es`, `ca`, Designer); `RecursoTextosTests`

## 6. Verificación

- [ ] 6.1 E2E: crear una ronda buscando y marcando verbos, en móvil y escritorio

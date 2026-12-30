# Tasks

## 1. Dominio ([backend](../../../docs/dev-standards/backend.md))

- [ ] 1.1 `Ronda.Editar`: validaciones comunes con el constructor, detección del cambio de
  lista, retirada de desactivados al volver a no empezada y `VersionVerbos`; verificar con unit tests de cada regla.
- [ ] 1.2 Eventos `VerbosRondaCambiadosEvent`, `RondaSinVerbosEvent` y `RondaBorradaEvent` (`IHasDomainEvents`, ignorados
  por EF); verificar con unit tests cuándo se registra cada uno y que `dotnet ef migrations has-pending-model-changes`
  no informa cambios.

## 2. DTO y textos ([API](../../../docs/dev-standards/api-cliente.md), [localización](../../../docs/dev-standards/localizacion.md))

- [ ] 2.1 `GuardarRondaRequest`, `ResultadoRondaDTO`, `AvisoRondaDTO` y actividad en `RondaDetalleDTO`; verificar que
  compila y que las validaciones de atributos tienen recursos.
- [ ] 2.2 Claves de textos y errores en español y catalán (botones, avisos con recuentos y alternativa de las fechas,
  verbo desactivado); verificar con `RecursoTextosTests`.

## 3. Aplicación e infraestructura ([backend](../../../docs/dev-standards/backend.md))

- [ ] 3.1 `IProveedorActividadRonda` y lectura de la actividad en `ObtenerRondaQuery`; verificar con unit tests (sin
  proveedores, cero; con varios, suma).
- [ ] 3.2 Repositorio: ronda con seguimiento, nombre repetido excluyendo la propia, guardado y borrado; verificar con los
  tests de integración de 4.2.
- [ ] 3.3 `EditarRondaCommand` (`[AuthorizeActions(Rol.Profesor)]`); verificar con unit tests: propiedad, curso
  finalizado, confirmación, verbos no disponibles y nombre repetido.
- [ ] 3.4 `BorrarRondaCommand` (`[AuthorizeActions(Rol.Profesor)]`); verificar con unit tests: propiedad, curso
  finalizado y confirmación con actividad; `CoberturaAutorizacionTests` pasa.

## 4. API ([API](../../../docs/dev-standards/api-cliente.md), [tests](../../../docs/dev-standards/tests.md))

- [ ] 4.1 `PUT` y `DELETE` en `RondasController`, con su documentación y la subida de `VersionCliente.Actual` y
  `Version`; verificar que la app arranca y `ContratoApiConvencionTests` pasa.
- [ ] 4.2 Tests de integración de los escenarios de las tres specs, con proveedor de actividad y manejadores de prueba y
  verbos desactivados preparados en la BD; verificar con `dotnet test tests/IntegrationTests/...`.

## 5. Cliente ([frontend](../../../docs/dev-standards/frontend.md))

- [ ] 5.1 `IRondasService`: guardar y borrar; verificar que compila.
- [ ] 5.2 Extraer el selector de verbos de `NuevaRonda` a un componente común; verificar que `NuevaRondaTests` y
  `CopiaRondaTests` siguen pasando.
- [ ] 5.3 Página de edición con sus avisos; verificar con un E2E: cambiar nombre, fechas y verbos, y curso ajeno.
- [ ] 5.4 Borrado desde `DetalleRonda` con su confirmación; verificar con un E2E: cancelar y borrar.

## 6. Integración

- [ ] 6.1 `dotnet build IrregularVerbs.slnx` y la batería completa (unit, integración y E2E) sin fallos.

## Workflow follow-up

- Proponer al usuario la actualización de `readme.md` indicada en `design.md`.
- Una persona valida el resultado y decide el paso de las historias a `Implementada`, con los pendientes de la propuesta.
- Archivar el cambio y lanzar el PR.

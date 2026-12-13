# Tasks

Historia: E01-HU03. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[api-cliente.md](../../../docs/dev-standards/api-cliente.md), [tests.md](../../../docs/dev-standards/tests.md).

## 1. Aplicación (backend.md, autenticacion.md)

- [x] 1.1 `CambiarPasswordObligatorioHandler`: quitar la comprobación de contraseña igual a la actual y `MismaPassword` de `CambiarPasswordObligatorioResult` (design, decisión 3). Mantiene `[SinReglasAcceso]`. Verificación: unit test de que repetir la contraseña actual la acepta y quita la marca.
- [x] 1.2 `CambiarPasswordObligatorioHandler` y `ValidarTokenCambioPasswordQuery`: con una cuenta que no puede entrar (`CanSignInAsync` falso: inactiva o sin confirmar si se exige) o bloqueada, responder como token no válido **antes** de cambiar la contraseña (design, decisión 4). Mantienen `[SinReglasAcceso]`. Verificación: unit tests de cuenta inactiva y bloqueada (no se llama a `ResetPasswordAsync` y la query devuelve `false`).

## 2. Host y textos (autenticacion.md, localizacion.md)

- [x] 2.1 `CambioPasswordObligatorio.razor`: quitar la rama de `MismaPassword`. Verificación: compila y el test de integración de CA4 con la misma contraseña pasa.
- [x] 2.2 Retirar la clave `CambioPasswordIgualALaActual` de `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`. Verificación: sin referencias (`grep`) y `RecursoTextosTests` en verde.

## 3. Tests (tests.md)

- [x] 3.1 Unit de Application (`ManagePassword/CambiarPasswordObligatorioHandlerTests`): token no válido o cuenta sin marca, contraseña rechazada por Identity (conserva la marca), cambio correcto (quita la marca e inicia la sesión), misma contraseña aceptada, cuenta inactiva y bloqueada. Verificación: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"`.
- [x] 3.2 Integración (`Cuentas/CambioPasswordObligatorioTests`), por el formulario real: CA1 (entra con la marca → página de cambio, sin sesión), CA2 (pantalla protegida → login; volver a entrar → página de cambio; la marca sigue), CA3 (menos de 6 caracteres y confirmación distinta → mensaje y la marca sigue), CA4 (cambio correcto → entra; siguiente acceso sin cambio), CA5 (sin marca → entra directo) y cuenta desactivada con el token (no cambia la contraseña). Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~CambioPasswordObligatorioTests"`.
- [x] 3.3 Integración de CA8: sesión abierta en otro cliente, marca puesta con `UserManager` sin renovar el sello, cambio por el formulario → el refresh token de la otra sesión se rechaza al instante y su cookie cae tras avanzar el reloj más de 1 minuto (`factory.Reloj`). Verificación: el test pasa.
- [x] 3.4 Comprobar que los tests existentes del flujo siguen en verde (`UsuariosApiTests`, `CredencialesPorCorreoTests`, `InicioSesionTests`). Verificación: suite de integración completa en verde.

## 4. Documentación

- [x] 4.1 Anotar en `docs/dev-standards/autenticacion.md` el flujo del cambio obligatorio (sin sesión hasta cambiarla, solo 6 caracteres, rechazo de cuentas que no pueden entrar, cierre de sesiones ≤ 1 minuto), con confirmación del usuario. Verificación: revisión del diff.

## Workflow follow-up

- Sin propuesta de ADR (design: las decisiones 1 y 2 aplican comportamientos ya documentados).
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

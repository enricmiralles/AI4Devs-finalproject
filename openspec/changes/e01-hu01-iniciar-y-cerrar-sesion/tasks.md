# Tasks

Historia: E01-HU01. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[frontend.md](../../../docs/dev-standards/frontend.md), [tests.md](../../../docs/dev-standards/tests.md).

## 1. Dominio y persistencia (backend.md → EF Core)

- [ ] 1.1 Añadir `Activa` (por defecto `true`) a `Usuario` y a su configuración de EF. Verificación: compila y `ReferenciasProyectosTests` en verde.
- [ ] 1.2 Crear la migración `AnadirCuentaActiva` de `DbContext` con `defaultValue: true`. Verificación: `dotnet ef migrations add` sin cambios pendientes y los tests de integración arrancan aplicándola.

## 2. Aplicación (backend.md, autenticacion.md)

- [ ] 2.1 `LoginCommand`/`LoginHandler`: recortar el correo, comprobar la contraseña antes de revelar nada y devolver `CuentaInactiva` en `LoginResult` solo con la contraseña correcta. Mantiene `[SinReglasAcceso]`. Verificación: unit tests de CA5, CA9, CA13.
- [ ] 2.2 Aplicar RN6: con contraseña incorrecta siempre acceso no válido (contando el intento salvo cuenta ya bloqueada); con la correcta, inactiva > sin confirmar > bloqueo. Verificación: unit tests de CA11, CA12 y CA14; `BloqueoCuentaTests` y `CorreoSinConfirmarTests` siguen en verde.
- [ ] 2.3 Comprobar que un correo con espacios supera la validación de `LoginInputModel` (`IrregularVerbs.DTO`); si no, recortarlo en la página antes de validar. Verificación: test de CA9 por el formulario real.

## 3. Host (autenticacion.md)

- [ ] 3.1 Registrar un `SignInManager` propio con `CanSignIn` que rechace cuentas inactivas (`AddSignInManager<T>` en `Program.cs`). Verificación: test de integración: una cuenta desactivada con sesión abierta o refresh token deja de entrar.
- [ ] 3.2 `Login.razor`: mantener el enlace de registro condicionado a `UserRegistration` (sin cambios) y mostrar el mensaje de cuenta inactiva. Verificación: test de integración de CA4 con `UserRegistration = false` (sin enlace; la factoría lo fuerza a `true`, así que el test lo sobrescribe con `WithWebHostBuilder`) y E2E contra la app de `docker-compose.tests.yml`.
- [ ] 3.3 Middleware `Cache-Control: no-store` para respuestas de páginas con usuario autenticado. Verificación: test de integración sobre las cabeceras y E2E de CA7 (cerrar sesión, Atrás).
- [ ] 3.4 Verificar «recordarme» (R10, CA10) con un test de integración; corregir solo si falla.

## 4. Textos (localizacion.md)

- [ ] 4.1 Añadir la clave del mensaje de cuenta inactiva en `Auth`/`Textos` (`.resx`, `.ca.resx` y `Designer.cs`), con `nameof`. Verificación: `RecursoTextosTests` en verde.

## 5. Tests (tests.md)

- [ ] 5.1 Unit de Application (`LoginHandlerTests`) para CA2, CA3, CA5, CA9, CA11, CA12, CA13, CA14. Verificación: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"`.
- [ ] 5.2 Integración (`Cuentas/`) para CA1, CA4, CA6, CA7, CA8, CA10. Verificación: `dotnet test tests/IntegrationTests/...`.
- [ ] 5.3 E2E: entrar, rechazo, sin registro, cerrar sesión + Atrás, catalán. Verificación: `dotnet test tests/E2E/...` con `docker-compose.tests.yml`.

## 6. Documentación

- [ ] 6.1 Actualizar `docs/dev-standards/autenticacion.md` (estado inactiva, orden RN6, no-caché), con confirmación del usuario. Verificación: revisión del diff.

## Workflow follow-up

- E01-HU02 (CA1, CA2b), E01-HU13 (R1, CA1) y ADR-N-0024 ya alinean los documentos funcionales con la nueva RN6; los tests de HU02 deben reflejar que el intento que activa el bloqueo muestra acceso no válido.
- Propuesta de ADR-T (decisión 2 del diseño): pendiente de que el usuario decida si se registra.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

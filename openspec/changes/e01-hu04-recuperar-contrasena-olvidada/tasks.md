# Tasks

Historia: E01-HU04. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[api-cliente.md](../../../docs/dev-standards/api-cliente.md), [tests.md](../../../docs/dev-standards/tests.md).
Sin cambios en `/api/*`: no se sube `VersionCliente.Actual` ni `Version` (design, decisión 9). Los cambios en `docs/` se
proponen y se aplican con la confirmación del usuario (AGENTS.md).

## 1. Duración del enlace (backend.md, autenticacion.md)

- [ ] 1.1 Aplicación: `RecuperacionPasswordSettings` con `MinutosEnlace` (30 por defecto) en `AutenticacionSettings.RecuperacionPassword` y la clave `Autenticacion:RecuperacionPassword:MinutosEnlace` en `appsettings.json` (sin tocar los cambios locales del usuario en ese fichero). Verificación: compila y el valor por defecto es 30 sin la clave.
- [ ] 1.2 Host: `ProveedorTokenRecuperacionPassword` (+ sus opciones) en `IrregularVerbsWeb/Infrastructure`, registrado con `AddTokenProvider` y asignado a `Tokens.PasswordResetTokenProvider`, con `TokenLifespan` de la configuración y el `TimeProvider` de la app; `ComprobarConfiguracionObligatoria` rechaza `MinutosEnlace` ≤ 0 (design, decisión 1). Verificación: test de integración en `Cuentas/RecuperacionPasswordTests` — un enlace usado tras avanzar `factory.Reloj` más de 30 minutos no vale (CA5, caducado) y uno usado antes, sí; `UsuariosApiTests` y `CambioPasswordObligatorioTests` siguen en verde.
- [ ] 1.3 Docs: añadir la clave a la tabla de `Autenticacion` en `docs/dev-standards/autenticacion.md` ("Configuración de la autenticación"). Verificación: revisión del diff con el usuario.

## 2. Pedir el enlace (backend.md, autenticacion.md, localizacion.md)

- [ ] 2.1 Aplicación: `IDireccionPublica` en `Application/Interfaces`; implementación en el host con `UrlsServidor.Publica`, registrada en DI (design, decisión 4). Verificación: compila y `ReferenciasProyectosTests` en verde.
- [ ] 2.2 Aplicación: `ForgotPasswordCommand` devuelve `ForgotPasswordResult(EnlaceVigente)`; construye el enlace con `IDireccionPublica`; registra el envío (fecha UTC con `TimeProvider` + sello) en `AspNetUserTokens` después de enviar, y no reenvía mientras el enlace siga vigente (design, decisiones 2 y 3). Mantiene `[SinReglasAcceso]`. Verificación: unit tests en `PasswordRecovery/ForgotPasswordHandlerTests` — sin cuenta y pendiente de confirmar no envían ni registran; con cuenta envía con la URL de `IDireccionPublica`; con registro vigente no envía; con registro caducado o con otro sello vuelve a enviar.
- [ ] 2.3 Host y textos: `ForgotPassword.razor` muestra el aviso de enlace vigente (clave nueva en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`); nuevo texto de `Auth.CheckEmailToResetPassword` (es y ca) que dice que, si el correo tiene cuenta, se recibirán las instrucciones. Verificación: `RecursoTextosTests` en verde.
- [ ] 2.4 Integración (`Cuentas/RecuperacionPasswordTests`), por el formulario real: CA2 (mensaje y correo con enlace a `Server:BaseURL`), CA3 (sin cuenta: mismo mensaje, sin correo), CA8 (pendiente de confirmar con `RequiereConfirmarEmail`: mismo mensaje, sin correo), CA7 (segunda petición: aviso y un solo correo), R9 (tras avanzar el reloj más de la duración: se envía otro), petición con cabecera `Host` distinta: el enlace sigue siendo el de `Server:BaseURL`, y R7 (con la cookie de cultura `ca`, el correo sale en el idioma por defecto). Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~RecuperacionPasswordTests"`.

## 3. Fijar la contraseña nueva (backend.md, autenticacion.md, localizacion.md)

- [ ] 3.1 Aplicación: `ResetPasswordCommand` comprueba el token con `VerifyUserTokenAsync` antes de cambiar nada y devuelve `ResetPasswordResult(EnlaceValido, Succeeded, Errors)`; si acierta, quita la marca (`PasswordCambiada` + `UpdateAsync`), levanta el bloqueo y borra el registro de envío (design, decisiones 5 y 6). Mantiene `[SinReglasAcceso]`. Verificación: unit tests en `ResetPasswordHandlerTests` (ampliar) — cuenta inexistente y token no válido → `EnlaceValido = false` sin llamar a `ResetPasswordAsync`; contraseña rechazada conserva marca y bloqueo; cambio correcto quita la marca, levanta el bloqueo, borra el registro y no toca `Activa`.
- [ ] 3.2 Host y textos: `ResetPassword.razor` redirige a `InvalidPasswordReset` con el enlace no válido y con `code` ausente o mal formado (sin excepción); nuevo texto de `Auth.InvalidPasswordResetMessage` (es y ca: el enlace no es válido o ha caducado) con enlace a pedir otro. Verificación: `RecursoTextosTests` en verde y la página con `code=%%%` no da error 500 (test de integración).
- [ ] 3.3 Integración (`Cuentas/RecuperacionPasswordTests`): CA4 (entra con la nueva, la anterior no sirve), CA5 (enlace ya usado → «no válido», la contraseña no cambia), CA9 (restablecimiento del administrador después del enlace → «no válido»), cambio de correo con `ChangeEmailAsync` después del enlace → «no válido» (R10), RN2 (menos de 6 caracteres → mensaje, sin cambio), RN3 (cuenta con la marca → entra sin que se le pida el cambio), RN4 (cuenta inactiva → al entrar, mensaje de cuenta inactiva), tras usar el enlace se puede pedir otro al momento. Verificación: el filtro de 2.4 en verde.
- [ ] 3.4 Integración de CA10: sesión abierta en otro cliente; fijar la contraseña con el enlace → el refresh token de la otra sesión se rechaza al instante y su cookie cae tras avanzar el reloj más de 1 minuto (design, decisión 7). Verificación: el test pasa.
- [ ] 3.5 Docs: anotar en `docs/dev-standards/autenticacion.md` el flujo de recuperación (duración, enlace vigente por cuenta en `AspNetUserTokens`, enlace con `Server:BaseURL`, «enlace no válido», quita la marca). Verificación: revisión del diff con el usuario.

## 4. Comprobación de conjunto

- [ ] 4.1 CA1 y RN1: comprobar que `ProveedorCorreoTests` cubre que el enlace «¿Has olvidado tu contraseña?» aparece solo con proveedor de correo real; si falta un caso, añadirlo. Verificación: el test pasa.
- [ ] 4.2 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde (incluidos `BloqueoCuentaTests`, `CredencialesPorCorreoTests`, `UsuariosApiTests`, `CambioPasswordObligatorioTests`).

## Workflow follow-up

- Propuesta de ADR técnico pendiente de decisión del usuario: enlaces de los correos con `Server:BaseURL` (design, decisión 4).
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

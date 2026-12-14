# Tasks

Historia: E01-HU15. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [api-cliente.md](../../../docs/dev-standards/api-cliente.md),
[frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md). Los cambios en `docs/` se proponen y se aplican con la confirmación del
usuario (AGENTS.md). Todos los commands de `AdministracionUsuarios` llevan `[AuthorizeActions(Rol.Administrador)]`.

## 1. DTO (api-cliente.md "DTO compartidos y validación")

- [x] 1.1 `FijarPasswordUsuarioRequest` en `IrregularVerbs.DTO/Usuarios`: `Password` (`Required`, `StringLength(100, MinimumLength = 6)`), `ConfirmarPassword` (`Compare`, `[JsonIgnore]`) y `ExigirCambio`, con `Display` y mensajes de `Textos`/`Errores` por `nameof` (decisión 1). Verificación: build.

## 2. Aplicación (backend.md, autenticacion.md)

- [x] 2.1 `FijarPasswordUsuarioCommand` (decisión 2): cuenta propia, usuarios locales, longitud, `ResetPasswordAsync`, marca según `ExigirCambio` (`ExigirCambioPassword`/`PasswordCambiada`), `LevantarBloqueo.AplicarAsync`; sin correo ni cambio de `EmailConfirmed`/`Activa`. Verificación: unit tests en `FijarPasswordUsuarioCommandTests` — con y sin cambio obligatorio (CA6, quita una marca anterior), longitud menor de 6 (CA7), cuenta propia (CA8), levanta el bloqueo (CA9), sin usuarios locales, inexistente (`UsuarioNoEncontrado`), cuenta inactiva sigue inactiva; `CoberturaAutorizacionTests` en verde.
- [x] 2.2 `RestablecerPasswordUsuarioCommand` y `ExigirCambioPasswordCommand` rechazan la cuenta propia con `UsuarioNoPuedeGestionarSuCuenta` (decisión 3). Verificación: unit tests en `RestablecerPasswordUsuarioCommandTests` y `ExigirCambioPasswordCommandTests` (nuevos: cuenta propia, otro administrador sí, exigir no levanta el bloqueo, restablecer lo levanta, fallo del envío deja la contraseña intacta CA10). *Descubierto al aplicar: un fallo del sender salía como 500; ahora `RestablecerPasswordUsuarioCommand` lo traduce a `UsuarioPasswordCorreoNoEnviado` (400) con `CorreoCuenta.EnviarAsync`, dentro de la transacción (design, decisión 6).*
- [x] 2.3 Idioma: las claves nuevas (textos del modal, mensaje de éxito) en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`; `UsuarioNoPuedeGestionarSuCuenta` y `UsuarioPasswordLongitud` ya existen; se añade `UsuarioPasswordCorreoNoEnviado` (decisión 6). Verificación: `RecursoTextosTests` en verde.

## 3. API (api-cliente.md)

- [x] 3.1 `UsuariosController`: `POST /api/usuarios/{id}/password` con `RespuestaApi`, `ProducesResponseType` 200/400/500 y la documentación de sus errores. Verificación: `ContratoApiConvencionTests` en verde.
- [x] 3.2 Versión del cliente: subir `VersionCliente.Actual` a la fecha de implementación y sustituir `20261214` en `Version` de `appsettings.json` (decisión 5). Verificación: la app arranca (`ComprobarVersionClienteAdmitida`). *`VersionCliente.Actual` y `Version` ya valen `20261214`, la fecha de esta implementación (subida por E01-HU14 el mismo día), y el endpoint es nuevo y aditivo: no se cambia el valor. Si E01-HU14 ya se hubiera desplegado, habría que subirlo.*
- [x] 3.3 Integración (`Usuarios/ContrasenaCuentasApiTests`, aprovechando `UsuariosApiTests`, `BloqueoCuentaTests` y `RevocacionSesionTests` en lo que ya cubran): CA1 (la temporal llega por `factory.Correo`, la anterior no sirve y se pide el cambio), CA2 (entra con la de siempre y se pide una nueva), CA3 (refresh token da `invalid_grant` y la cookie deja de valer tras la revalidación, con las tres acciones), CA6 y CA7 (por API: sin correo enviado, la anterior no sirve, mínimo 6), CA8 (las tres dan `UsuarioNoPuedeGestionarSuCuenta` sobre la propia y funcionan sobre otro administrador), CA9 (restablecer y fijar entran enseguida; exigir sigue bloqueada), CA10 (`factory.Correo.FallarEnviosA`: la contraseña no cambia), enlace de recuperación anterior no válido, cuenta inactiva sigue inactiva, CA11 (restablecer confirma el correo de una cuenta pendiente y entra con la temporal hasta el cambio; fijar y exigir no lo confirman), 403 sin el rol. Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~Usuarios|FullyQualifiedName~Cuentas"`.

## 4. Cliente (frontend.md, localizacion.md)

- [x] 4.1 `IUsuariosService`/`UsuariosService`: `FijarPasswordAsync(int, FijarPasswordUsuarioRequest)`. Verificación: build.
- [x] 4.2 `Usuarios.razor` (decisión 4): «Restablecer», «Exigir cambio» y «Fijar contraseña» ocultos en la cuenta propia (CA8); «Fijar contraseña» con `ModalBootstrap` y `EditForm` (dos contraseñas e interruptor, activado por defecto), visible con `Datos.UsuariosLocales` aunque no haya envío de correo (CA4); errores del servidor dentro del modal y mensaje de éxito en la página. Verificación: revisión manual en `dotnet run` con y sin proveedor de correo, sobre la cuenta propia y sobre otra. *Hecho compilando y leyendo la página (acciones ocultas con `EsCuentaPropia`, «Fijar contraseña» con `UsuariosLocales`, «Restablecer» con `EnvioCorreoDisponible`); la pantalla no se ha ejecutado en `dotnet run`.*
- [x] 4.3 Idioma: textos de la pantalla en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`. Verificación: `RecursoTextosTests` en verde.

## 5. Documentación y comprobación de conjunto

- [x] 5.1 Docs: `backend.md` ("Administración de usuarios y roles": fijar contraseña a mano y que las tres acciones no se aplican a la cuenta propia). Verificación: revisión del diff con el usuario. *Aplicado solo lo que es convención de implementación, sin detalle funcional: la comprobación de cuenta propia con `CuentaAdministrada.RechazarCuentaPropiaAsync` (también en `EditarUsuarioCommand` y `ReenviarConfirmacionCorreoUsuarioCommand`, de E01-HU14) y el envío de correo con `CorreoCuenta.EnviarAsync`.*
- [x] 5.2 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- Validación humana: la historia pasa a `Implementada` a mano antes de archivar.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

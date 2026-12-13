# Design

Reglas de código aplicables: [autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Revocación de sesiones",
"Disponibilidad de las páginas de cuenta", "Doble factor (2FA)"), [backend.md](../../../docs/dev-standards/backend.md)
(CQRS, autorización, EF Core y migraciones, administración de usuarios), [api-cliente.md](../../../docs/dev-standards/api-cliente.md)
(DTO y "Versión del cliente"), [frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md)
y [tests.md](../../../docs/dev-standards/tests.md). Motivación y alcance: `proposal.md`; requisitos: `specs/mi-cuenta`.

## Context

- **«Mi cuenta» hoy.** El enlace del menú (`NavMenu`, nombre de la persona) lleva a `/Account/Manage` (`Manage/Index.razor`:
  nombre de usuario y teléfono, `GetUserProfileQuery`/`UpdateProfileCommand`). `ManageLayout` pinta `ManageNavMenu` con
  Perfil, Correo, Contraseña, Logins externos (si hay proveedores), Verificación en dos pasos y Datos personales (descarga con
  el endpoint `/Account/Manage/DownloadPersonalData` y borrado de la cuenta con `DeletePersonalData`). Son páginas estáticas
  de Identity (`[ExcludeFromInteractiveRouting]`), con sesión obligatoria.
- **Cambio de contraseña.** `Manage/ChangePassword.razor` (`ChangePasswordInputModel`: actual, nueva con mínimo 6 y
  confirmación) envía `ChangePasswordCommand`: `UserManager.ChangePasswordAsync` (comprueba la actual, valida la nueva con
  `RequiredLength = 6` y renueva el sello de seguridad) y `SignInManager.RefreshSignInAsync` (la cookie actual se reemite con el
  sello nuevo). Una contraseña actual incorrecta sale como `IdentityPasswordMismatch` traducido. **No** quita
  `Usuario.DebeCambiarPassword` (RN5). Si la cuenta no tiene contraseña redirige a `SetPassword`.
- **Sesiones.** Con el sello renovado, los refresh tokens de otras sesiones se rechazan al instante y su cookie cae en la
  siguiente revalidación (≤ 1 minuto); la sesión actual sigue (autenticacion.md, "Revocación de sesiones"). R8/CA11 ya se
  cumplen; falta fijarlo con tests.
- **Teléfono.** `Usuario` recibe `telefono` en el constructor y lo guarda en `PhoneNumber` (columna de Identity). Lo usan
  `Manage/Index`, `EditarUsuarioRequest.Telefono`/`EditarUsuarioCommand`, `UsuarioAdministracionDTO.Telefono`
  (`ListarUsuariosAdministracionQuery`, `RepositoryUsuario`) y el modal de edición de `Usuarios.razor`.
- **2FA.** Hoy una persona puede tenerla activada; `LoginWith2fa`/`LoginWithRecoveryCode` la piden al entrar.
- Tests que usan páginas de `Account/Manage`: `UsuariosLocalesYRegistroTests` (`ChangePassword`, `SetPassword`,
  `TwoFactorAuthentication`, `EnableAuthenticator`), `ProveedorCorreoTests` (`Email`), `CookieApiTests` y
  `ResolucionIdiomaTests` (`/Account/Manage`).

## Goals / Non-Goals

**Goals:** cumplir la spec `mi-cuenta` reutilizando `ChangePassword` y el mecanismo de sello de seguridad; eliminar el código
que deja de tener uso; dejar de guardar el teléfono, también los ya guardados.

**Non-Goals:** cambiar la página `SetPassword` ni los logins externos (E10); tocar el resto de la gestión de cuentas del
administrador (E01-HU13, E01-HU14); revocar access tokens ya emitidos; quitar la columna `PhoneNumber` de Identity.

## Decisions

1. **«Mi cuenta» es la página de cambio de contraseña.** `ChangePassword.razor` declara también `@page "/Account/Manage"`
   (conserva `/Account/Manage/ChangePassword`, al que ya apuntan tests y redirecciones), con el título «Mi cuenta». El enlace
   del menú no cambia. `ManageLayout` deja de pintar `ManageNavMenu`, que se elimina: con una sola opción, el menú lateral no
   aporta nada.
   - Alternativa descartada: conservar `Manage/Index` y redirigir a `ChangePassword` — una petición más sin ventaja.
2. **Las opciones retiradas se eliminan, no se ocultan.** Se borran las páginas `Manage/Index`, `Email`,
   `TwoFactorAuthentication`, `EnableAuthenticator`, `ResetAuthenticator`, `GenerateRecoveryCodes`, `Disable2fa`,
   `PersonalData` y `DeletePersonalData`, el endpoint `DownloadPersonalData` y los commands/queries que solo ellas usan
   (`ManageProfile`, `ManageEmail`, `ManageTwoFactor`, `ManagePersonalData`; se comprueba al implementar que ningún otro flujo
   los use), con sus DTO (`ProfileInputModel`...) y sus tests. Sus direcciones responden 404 por no existir (R5). Se quitan
   de `DisponibilidadPaginasCuenta.PaginasGestionLocal` las páginas borradas.
   - Alternativa descartada: ocultarlas del menú y responder 404 en `DisponibilidadPaginasCuenta` — deja código muerto que
     hay que mantener y probar; la historia las excluye de forma permanente y la rama de la base las conserva.
   - **Logins externos** (`Manage/ExternalLogins` y el endpoint `LinkExternalLogin`): no se borran porque E10-HU03 los
     necesitará; se quitan del menú y `DisponibilidadPaginasCuenta` responde 404 en ellos hasta E10-HU03 (lista nueva de
     páginas «pendientes de E10»).
   - `SetPassword` y `ConfirmEmailChange` se conservan: no se ofrecen en «Mi cuenta» (solo se llega por redirección o por un
     enlace) y son de E10 y E01-HU14 respectivamente.
3. **RN5: quitar la marca.** `ChangePasswordHandler`, tras `ChangePasswordAsync` correcto, llama a `Usuario.PasswordCambiada()`
   y `UpdateAsync` antes de `RefreshSignInAsync`, como `CambiarPasswordObligatorioHandler` y `ResetPasswordHandler`. Mantiene
   `[SinReglasAcceso]` (la página exige sesión y el command recibe el `ClaimsPrincipal`).
4. **Teléfono (R6), decisión del usuario: entero en esta historia.** Se quita el parámetro `telefono` del constructor de
   `Usuario` (y sus llamadas), `Telefono` de `EditarUsuarioRequest` y `UsuarioAdministracionDTO`, de `EditarUsuarioCommand`, de
   la consulta del listado y del modal de edición. Una migración de datos de `DbContext` (`Sql`) deja `PhoneNumber = NULL` y
   `PhoneNumberConfirmed = false` en todas las cuentas. La columna de Identity se conserva (siempre vacía).
   - Alternativa descartada: `Ignore(u => u.PhoneNumber)` en la configuración y borrar la columna — `UserStore` sigue
     exponiendo la propiedad y el cambio de esquema no aporta nada frente a dejarla vacía.
5. **Verificación en dos pasos existente.** La misma migración deja `TwoFactorEnabled = false` y borra las claves del
   autenticador y los códigos de recuperación (`AspNetUserTokens` del proveedor `[AspNetUserStore]`): sin las páginas de 2FA,
   una cuenta que la tuviera activada no podría desactivarla ni regenerar sus códigos. `LoginWith2fa` y
   `LoginWithRecoveryCode` se conservan (no las alcanza ninguna cuenta); quitarlas queda fuera de alcance.
   - Alternativa descartada: dejar los datos de 2FA — la persona dependería de una opción que la plataforma ya no ofrece.
6. **CA11: «al momento» = revalidación de ≤ 1 minuto.** Misma interpretación aceptada en E01-HU03 y E01-HU04. Sin cambio de
   código; se fija con un test.
7. **API y versión del cliente.** Quitar `Telefono` cambia los DTO de `/api/usuarios`: se sube `VersionCliente.Actual` a la
   fecha del despliegue y se añade a `Version` (api-cliente.md, "Versión del cliente"). La versión anterior se puede retirar:
   un cliente antiguo enviaría un `Telefono` que el servidor ignora, pero mostraría un campo que ya no se guarda.
8. **Textos.** El título de «Mi cuenta» va en `Textos` (es, ca). Las claves que quedan sin uso (`ManagePerfil`, `ManageCorreo`,
   `ManageDosFactores`, `ManageDatosPersonales`, `ManageLoginsExternos`, `UsuariosTelefonoEtiqueta` y las de `Auth` de las
   páginas borradas) se eliminan de `.resx`, `.ca.resx` y `Designer.cs`.

## Risks / Trade-offs

- [Se pierden los teléfonos y la 2FA de las cuentas existentes] → exigido por R5/R6; no hay instalaciones en producción.
- [CA11 admite hasta 1 minuto y los access tokens siguen hasta caducar] → aceptado, igual que en E01-HU03 y E01-HU04.
- [Un cliente WebAssembly anterior muestra el teléfono hasta recargar] → la subida de versión le obliga a recargar.
- [Borrar los commands de las páginas retiradas puede romper un uso no evidente] → se compila la solución y se pasan las
  suites completas; los commands se buscan por referencias antes de borrarlos.

## Migration Plan

1. Desplegar con la migración de datos (la aplica `DatabaseInitializer` al arrancar) y la versión nueva del cliente en
   `Version`.
2. Rollback: desplegar la versión anterior. Los teléfonos y la 2FA borrados no se recuperan (no se necesitan).

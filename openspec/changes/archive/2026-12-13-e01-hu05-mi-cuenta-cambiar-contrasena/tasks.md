# Tasks

Historia: E01-HU05. Reglas: [autenticacion.md](../../../docs/dev-standards/autenticacion.md),
[backend.md](../../../docs/dev-standards/backend.md), [api-cliente.md](../../../docs/dev-standards/api-cliente.md),
[frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md). Los cambios en `docs/` se proponen y se aplican con la confirmación del
usuario (AGENTS.md).

## 1. Cambio de contraseña en «Mi cuenta» (backend.md, autenticacion.md)

- [x] 1.1 Aplicación: `ChangePasswordHandler` quita la marca (`PasswordCambiada` + `UpdateAsync`) tras un cambio correcto y antes de `RefreshSignInAsync` (design, decisión 3). Mantiene `[SinReglasAcceso]`. Verificación: unit tests nuevos en `Tests.IrregularVerbs.UnitTests.Application/Usuario/Auth/ManagePassword/ChangePasswordHandlerTests.cs` — cambio correcto quita la marca y refresca la sesión; contraseña actual incorrecta no toca la marca ni la sesión; sin cuenta devuelve `UserFound = false`.
- [x] 1.2 Integración (`Cuentas/MiCuentaTests`, nuevo), por el formulario real: CA2 (mensaje de confirmación; entra con la nueva y no con la anterior), CA3 (actual incorrecta: mensaje, la contraseña no cambia), RN3 (nueva de 5 caracteres: mensaje, sin cambio), RN5 (cuenta con la marca y sesión: tras cambiarla, entra sin que se pida el cambio), RN7 (el administrador del seed cambia la suya). Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~MiCuentaTests"`.
- [x] 1.3 Integración de CA11 en `MiCuentaTests`: otra sesión abierta (cookie y refresh token); al cambiar la contraseña, el refresh token de la otra se rechaza al instante, su cookie cae tras avanzar `factory.Reloj` más de 1 minuto y la sesión desde la que se cambia sigue sirviendo (design, decisión 6). Verificación: el test pasa.

## 2. «Mi cuenta» solo con la contraseña (autenticacion.md, frontend.md, localizacion.md)

- [x] 2.1 Host: `ChangePassword.razor` responde también en `/Account/Manage` con el título «Mi cuenta» (clave nueva en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`); `ManageLayout` sin `ManageNavMenu`, que se elimina (design, decisión 1). Verificación: `RecursoTextosTests` en verde y test de integración CA1 en `MiCuentaTests` — `/Account/Manage` muestra el formulario de contraseña y ningún enlace a otras opciones de la cuenta.
- [x] 2.2 Host y aplicación: eliminar las páginas `Manage/Index`, `Email`, `TwoFactorAuthentication`, `EnableAuthenticator`, `ResetAuthenticator`, `GenerateRecoveryCodes`, `Disable2fa`, `PersonalData`, `DeletePersonalData`, el endpoint `DownloadPersonalData`, los commands/queries de `ManageProfile`, `ManageEmail`, `ManageTwoFactor` y `ManagePersonalData` que queden sin referencias, sus DTO, sus textos sin uso (es, ca, `Designer.cs`) y sus tests; quitar las páginas borradas de `DisponibilidadPaginasCuenta` (design, decisiones 2 y 8). Verificación: `dotnet build IrregularVerbs.slnx` sin errores ni avisos nuevos; test de integración R5 en `MiCuentaTests` — con sesión, cada dirección retirada responde 404.
- [x] 2.3 Host: `DisponibilidadPaginasCuenta` responde 404 en `Manage/ExternalLogins` y `Manage/LinkExternalLogin` hasta E10-HU03 (lista nueva, con comentario); el menú ya no los enlaza (design, decisión 2). Verificación: test en `MiCuentaTests` con un proveedor externo configurado (`WithWebHostBuilder`): la página responde 404.
- [x] 2.4 Tests existentes: adaptar `UsuariosLocalesYRegistroTests` (páginas de 2FA borradas), `ProveedorCorreoTests` (casos de `Manage/Email`, que se eliminan), `CookieApiTests` y `ResolucionIdiomaTests` (`/Account/Manage` sigue existiendo, ahora con el formulario de contraseña). Verificación: esas clases en verde.
- [x] 2.5 Docs: en `docs/dev-standards/autenticacion.md`, «Mi cuenta» solo cambia la contraseña (quita la marca y cierra las demás sesiones), se retira "Doble factor (2FA)" y las menciones a `Manage/Email`, y se añade la lista de páginas pendientes de E10 a "Disponibilidad de las páginas de cuenta"; en `backend.md`, la cuenta propia ya no se borra desde "Datos personales". Verificación: revisión del diff con el usuario.

## 3. Sin teléfono (backend.md, api-cliente.md, frontend.md)

- [x] 3.1 Dominio: quitar el parámetro `telefono` del constructor de `Usuario` y actualizar sus llamadas (`CrearUsuarioCommand`, registro, alta externa, seed, tests) (design, decisión 4). Verificación: `dotnet build IrregularVerbs.slnx` y unit tests de Domain en verde.
- [x] 3.2 Aplicación, DTO y cliente: quitar `Telefono` de `EditarUsuarioRequest`, `UsuarioAdministracionDTO`, `EditarUsuarioCommand`, `ListarUsuariosAdministracionQuery`/`RepositoryUsuario` y del modal de edición de `Usuarios.razor`; quitar `UsuariosTelefonoEtiqueta` (es, ca, `Designer.cs`). Verificación: `EdicionYBorradoUsuariosApiTests` adaptado y en verde; test de integración R6 — `GET /api/usuarios` no devuelve `telefono` y `PUT /api/usuarios/{id}` con un `telefono` en el cuerpo no lo guarda (`PhoneNumber` sigue vacío).
- [x] 3.3 Persistencia: migración de datos de `DbContext` (`dotnet ef migrations add VaciarTelefonoYDosFactores --context DbContext ...`) que deja `PhoneNumber = NULL`, `PhoneNumberConfirmed = false`, `TwoFactorEnabled = false` y borra de `AspNetUserTokens` las claves del autenticador y los códigos de recuperación (design, decisiones 4 y 5). Verificación: test de integración que crea una cuenta con teléfono y 2FA, aplica la migración sobre una BD anterior (o ejecuta su SQL) y comprueba los valores vacíos; el resto de la suite arranca con la migración aplicada.
- [x] 3.4 Versión del cliente: subir `VersionCliente.Actual` a la fecha del despliegue y añadirla a `Version` de `appsettings.json` (api-cliente.md, "Versión del cliente"; design, decisión 7). Verificación: la app arranca (`ComprobarVersionClienteAdmitida`) y `VersionClienteTests` (o equivalente) en verde.
- [x] 3.5 Docs: en `docs/dev-standards/backend.md` ("Administración de usuarios y roles"), la edición de cuentas sin teléfono y la plataforma no guarda teléfonos. Verificación: revisión del diff con el usuario.

## 4. Comprobación de conjunto

- [x] 4.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde (incluidos `CambioPasswordObligatorioTests`, `RevocacionSesionTests`, `UsuariosApiTests`).
- [x] 4.2 E2E: comprobar que ningún test de `tests/E2E` usa las páginas retiradas; si alguno lo hace, adaptarlo. Verificación: `docker compose -f docker-compose.tests.yml up -d --build --wait` y `dotnet test tests/E2E/Tests.IrregularVerbs.E2E` en verde.

## Workflow follow-up

- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

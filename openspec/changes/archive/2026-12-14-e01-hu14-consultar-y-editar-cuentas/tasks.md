# Tasks

Historia: E01-HU14. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [api-cliente.md](../../../docs/dev-standards/api-cliente.md),
[frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md). Los cambios en `docs/` se proponen y se aplican con la confirmación del
usuario (AGENTS.md). Todos los commands y queries de `AdministracionUsuarios` llevan `[AuthorizeActions(Rol.Administrador)]`.

## 1. Shared: búsqueda sin acentos (AGENTS.md "Arquitectura")

- [x] 1.1 `TextoBusqueda.Contiene` en `IrregularVerbs.Shared` (design, decisión 5). Verificación: unit tests `TextoBusquedaTests` — «nuria» encuentra «Núria» y al revés, mayúsculas, texto parcial, vacío o nulo; `ReferenciasProyectosTests` en verde.

## 2. DTO (api-cliente.md "DTO compartidos y validación")

- [x] 2.1 `EditarUsuarioRequest`: `Email` con los atributos de `CrearUsuarioRequest`; `Nombre` y `Apellidos` con `Required` y `MaxLength(200)` (decisión 1). `AdministracionUsuariosDTO.ExigeConfirmarEmail` (decisión 6). Verificación: build.

## 3. Aplicación: edición y cambio de correo (backend.md, autenticacion.md)

- [x] 3.1 Utilidad interna `CorreoCuenta` en `AdministracionUsuarios` (normalizar, validar formato y caracteres, comprobar que está libre excluyendo una cuenta, enviar la confirmación con `UsuarioCorreoNoEnviado`), usada por `CrearUsuarioCommand` (decisión 2). Verificación: los tests existentes de `CrearUsuarioCommandTests` siguen en verde.
- [x] 3.2 `EditarUsuarioCommand` (decisiones 2 y 3): rechaza la cuenta propia (`UsuarioNoPuedeGestionarSuCuenta`), nombre y apellidos obligatorios y ≤ 200, cambio de correo solo si es distinto, `SetEmailAsync`/`SetUserNameAsync`, `EmailConfirmed` según `ExigeConfirmarEmail` y envío de la confirmación. Verificación: unit tests en `EditarUsuarioCommandTests` — cuenta propia, datos no válidos (CA16), sin cambio de correo no envía ni toca `EmailConfirmed` (CA12), cambio sin confirmación (CA6), con confirmación y envío (CA7), correo de otra cuenta con otras mayúsculas (CA9), formato no válido, fallo del envío lanza `UsuarioCorreoNoEnviado` (CA15), otro administrador sí.
- [x] 3.3 `ListarUsuariosAdministracionQuery` informa `ExigeConfirmarEmail`. Verificación: unit test de la query.
- [x] 3.4 Idioma: `UsuarioNoPuedeGestionarSuCuenta` y `UsuarioDatosObligatorios` en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`. Verificación: `RecursoTextosTests` en verde.

## 4. Aplicación: reenvío de la confirmación (backend.md, autenticacion.md)

- [x] 4.1 `ReenviarConfirmacionCorreoUsuarioCommand` (decisión 4): rechaza la cuenta propia y la que no está pendiente (`UsuarioCorreoNoPendiente`), renueva el sello, envía con `CorreoCuenta`. Verificación: unit tests en `ReenviarConfirmacionCorreoUsuarioCommandTests` — reenvía a una pendiente (también inactiva), rechaza confirmada, instalación sin confirmación, cuenta propia, inexistente (`UsuarioNoEncontrado`), fallo del envío; `CoberturaAutorizacionTests` en verde.
- [x] 4.2 Idioma: `UsuarioCorreoNoPendiente` en `Textos` (es, ca, Designer). Verificación: `RecursoTextosTests` en verde.

## 5. API (api-cliente.md)

- [x] 5.1 `UsuariosController`: `POST /api/usuarios/{id}/confirmacion-correo` con `RespuestaApi` y `ProducesResponseType`; `PUT /api/usuarios/{id}` con el DTO nuevo. Verificación: `ContratoApiConvencionTests` en verde.
- [x] 5.2 Versión del cliente: subir `VersionCliente.Actual` a la fecha de implementación y sustituir `20261213` en `Version` de `appsettings.json` (decisión 7). Verificación: la app arranca (`ComprobarVersionClienteAdmitida`).
- [x] 5.3 Integración (`Usuarios/DatosCuentasApiTests`, ajustando `EdicionYBorradoUsuariosApiTests` o el test que hoy cubra la edición): CA4, CA16, CA11 (editar y reenviar la propia dan `UsuarioNoPuedeGestionarSuCuenta`; otro administrador sí), CA6 (login con el correo nuevo y no con el anterior, sin confirmación vía `factory.WithWebHostBuilder`, y `factory.Correo` sin ningún envío), CA7 (pendiente, `factory.Correo` recibe la confirmación en el correo nuevo y el login no entra hasta confirmarla), CA9, CA12 (sin correo enviado ni cambio de `EmailConfirmed`), CA13 (refresh token da `invalid_grant` tras el cambio y la cookie deja de valer tras la revalidación), CA14 (el enlace de confirmación y el de recuperación anteriores no valen), CA15 (con `factory.Correo.FallarEnviosA` el correo no cambia), CA10 (el enlace anterior deja de valer y el nuevo confirma y permite entrar), fallo del reenvío, 403 sin el rol. Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~Usuarios"`.

## 6. Cliente (frontend.md, localizacion.md)

- [x] 6.1 `IUsuariosService`/`UsuariosService`: `ReenviarConfirmacionCorreoAsync`; `EditarAsync` con el DTO nuevo. Verificación: build.
- [x] 6.2 `Usuarios.razor` (decisiones 5 y 6): búsqueda con `TextoBusqueda` sobre correo, nombre y apellidos (CA2, CA17); modal de edición con el correo y aviso de confirmación cuando la instalación la exige; sin «Editar» ni «Reenviar confirmación» en la cuenta propia (CA11); «Reenviar confirmación» en las cuentas pendientes; sin teléfono (CA5). Verificación: revisión manual en `dotnet run` de la búsqueda con y sin acentos, la edición con y sin cambio de correo y el reenvío.
- [x] 6.3 Idioma: textos de la pantalla (campo y aviso del correo, botón y mensaje de éxito del reenvío, mensaje de éxito con cambio de correo pendiente) en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`. Verificación: `RecursoTextosTests` en verde.

## 7. Documentación y comprobación de conjunto

- [x] 7.1 Docs: `backend.md` ("Administración de usuarios y roles": edición con cambio de correo y reenvío de la confirmación por el administrador, sin edición de la cuenta propia) y `autenticacion.md` ("Revocación de sesiones": el cambio de correo por el administrador; "Mi cuenta" sigue sin cambio de correo). Verificación: revisión del diff con el usuario.
- [x] 7.2 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- Validación humana: la historia pasa a `Implementada` a mano antes de archivar.
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

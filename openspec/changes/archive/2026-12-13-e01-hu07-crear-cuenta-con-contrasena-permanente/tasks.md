# Tasks

Historia: E01-HU07. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [api-cliente.md](../../../docs/dev-standards/api-cliente.md),
[frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md). Requiere implementado `e01-hu06-crear-cuenta-por-invitacion`. Los cambios
en `docs/` se proponen y se aplican con la confirmación del usuario (AGENTS.md). El `CrearUsuarioCommand` mantiene
`[AuthorizeActions(Rol.Administrador)]`.

## 1. Contraseña permanente sin marca (api-cliente.md, backend.md, frontend.md, localizacion.md)

- [x] 1.1 DTO y aplicación: quitar `ExigirCambioPassword` de `CrearUsuarioRequest` y de `CrearUsuarioCommand`; la cuenta con contraseña escrita nunca lleva la marca (design, decisión 1). Verificación: unit tests en `CrearUsuarioCommandTests` — con contraseña permanente, `DebeCambiarPassword = false`, sin llamadas a `ICorreoCredenciales` y sin roles; contraseña vacía o de 5 caracteres → `UsuarioPasswordObligatoria`/`UsuarioPasswordLongitud` sin crear la cuenta.
- [x] 1.2 Cliente: quitar del modal de `Usuarios.razor` la casilla «exigir el cambio» y su lógica; la opción «Con contraseña permanente» (E01-HU06, tarea 3.1) muestra la contraseña y su confirmación; quitar `UsuariosExigirCambioEtiqueta` de `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`. Verificación: `dotnet build IrregularVerbs.slnx` y `RecursoTextosTests` en verde.
- [x] 1.3 Integración (`Usuarios/AltaCuentasApiTests`): CA1 (la cuenta aparece en `GET /api/usuarios`, sin roles, y `factory.Correo` no recibe ninguna contraseña), CA2 (con una instalación sin confirmación obligatoria, `WithWebHostBuilder`: entra con la contraseña sin pasar por `CambioPasswordObligatorio`), CA3 (contraseña de 5 caracteres → 400, sin cuenta), CA4 (correo existente → `UsuarioEmailEnUso` y la cuenta existente sigue entrando con su contraseña), RN5 (con `EmailProvider:Provider = None` y sin confirmación obligatoria se crea), R5/RN6 (los datos obligatorios y el correo en minúsculas de E01-HU06 también se aplican). Adaptar `UsuariosApiTests` a la eliminación de `ExigirCambioPassword`. Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~AltaCuentasApiTests|FullyQualifiedName~UsuariosApiTests"`.

## 2. Confirmación del correo (backend.md, autenticacion.md)

- [x] 2.1 Aplicación: con `ExigeConfirmarEmail`, `CrearUsuarioCommand` envía la confirmación también en el alta con contraseña permanente, con `EnlaceConfirmacionCorreo` y el tratamiento de error de E01-HU06 (design, decisión 2). Verificación: unit tests en `CrearUsuarioCommandTests` — con `ExigeConfirmarEmail` llama a `SendConfirmationLinkAsync` y la cuenta queda sin confirmar; sin él no envía nada; si el envío lanza → `UsuarioCorreoNoEnviado`.
- [x] 2.2 Integración en `AltaCuentasApiTests`: R2 (con `RequiereConfirmarEmail` de la factoría llega la confirmación, ningún correo contiene la contraseña, entrar antes de confirmar lleva a `CorreoSinConfirmar` y después de confirmar entra sin que se le pida cambiarla) y CA6 (con `CorreoDePrueba` fallando para ese destinatario: 400 `UsuarioCorreoNoEnviado` y la cuenta no existe). Verificación: el filtro de 1.3 en verde.
- [x] 2.3 Docs: en `docs/dev-standards/backend.md` ("Administración de usuarios y roles"), solo dos formas de alta (invitación y contraseña permanente, sin «exigir el cambio») y la confirmación del correo en ambas. Verificación: revisión del diff con el usuario.

## 3. Comprobación de conjunto

- [x] 3.1 Versión del cliente: comprobar que la subida única de la rama (E01-HU05 3.4 / E01-HU06 3.2) está hecha y cubre este cambio de `CrearUsuarioRequest`. Verificación: `VersionCliente.Actual` está en `Version` y la app arranca.
- [x] 3.2 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- Archivar después de `e01-hu06-crear-cuenta-por-invitacion` (misma capacidad `alta-de-cuentas`).
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

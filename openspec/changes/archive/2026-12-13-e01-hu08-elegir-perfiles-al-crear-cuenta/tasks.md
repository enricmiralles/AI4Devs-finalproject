# Tasks

Historia: E01-HU08. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[api-cliente.md](../../../docs/dev-standards/api-cliente.md), [frontend.md](../../../docs/dev-standards/frontend.md),
[localizacion.md](../../../docs/dev-standards/localizacion.md), [tests.md](../../../docs/dev-standards/tests.md). Los cambios en
`docs/` se proponen y se aplican con la confirmación del usuario (AGENTS.md). `CrearUsuarioCommand` mantiene
`[AuthorizeActions(Rol.Administrador)]` (RN4).

## 1. Perfil de profesor en el catálogo (backend.md, localizacion.md)

- [x] 1.1 Shared e Idioma: añadir `Rol.Profesor` y la clave `RolProfesor` («Profesor» / «Professor») en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs` (design, decisión 1). Verificación: `RecursoTextosTests` y `ConvencionesAutorizacionTests` en verde; integración: tras arrancar existe el rol `Profesor` en Identity y `GET /api/usuarios` lo devuelve en `RolesDisponibles`.
- [x] 1.2 Integración del listado (`perfiles-de-cuenta`, CA9): una cuenta con el rol `Profesor` sale con ese rol en `GET /api/usuarios`, y el filtro por rol de la página solo deja las que lo tienen. Verificación: test en `UsuariosApiTests` (rol en la respuesta) y E2E o test del filtro si la página filtra en cliente (revisar `Usuarios.razor`).

## 2. Perfiles en el alta (api-cliente.md, backend.md)

- [x] 2.1 DTO: `CrearUsuarioRequest.Roles` (`List<string>`, vacía por defecto) con su `[Display]` (design, decisión 2). Verificación: `dotnet build IrregularVerbs.slnx`.
- [x] 2.2 Aplicación: extraer la normalización de roles de `ActualizarRolesUsuarioCommand` a un helper de `AdministracionUsuarios`; `CrearUsuarioCommand` lo usa para rechazar un rol desconocido con `RolDesconocido` antes de crear la cuenta y asigna los roles con `AddToRolesAsync` tras crearla, dentro de la transacción. Verificación: unit tests en `CrearUsuarioCommandTests` — sin roles no llama a `AddToRolesAsync`; con `Profesor` y `Administrador` asigna los dos; rol desconocido → `RolDesconocido` sin llamar a `CreateAsync`; correo existente con roles → `UsuarioEmailEnUso` sin crear ni asignar nada. `ActualizarRolesUsuarioCommandTests` sigue en verde.
- [x] 2.3 Integración (`Usuarios/AltaCuentasApiTests`): CA1 (con `Profesor`, la cuenta sale con ese rol en el listado), CA6 (con `Administrador`), CA7 (sin roles, sin perfiles), R1 (los dos), CA2 (correo existente con roles → `UsuarioEmailEnUso`; la cuenta existente conserva sus roles, su nombre y su contraseña, y `factory.Correo` no recibe nada), CA4 (la persona inicia sesión y `GET /api/mi-cuenta` devuelve `Profesor` en `Roles`), CA8 (con `RequiereConfirmarEmail` de la factoría, la cuenta de profesor no entra hasta confirmar), rol desconocido → 400 `RolDesconocido` sin cuenta, y el alta por invitación con roles también los asigna. Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~AltaCuentasApiTests|FullyQualifiedName~UsuariosApiTests"`.

## 3. Cliente (frontend.md, localizacion.md)

- [x] 3.1 Modal de alta de `Usuarios.razor`: una casilla por cada rol de `RolesDisponibles`, con su texto `Rol<Nombre>`, enlazada a `formulario.Roles`; se vacía al abrir el modal; la forma de alta no cambia (RN6). Clave de la etiqueta del grupo (p. ej. `UsuariosPerfilesEtiqueta`) en es, ca y `Textos.Designer.cs`. Verificación: `dotnet build IrregularVerbs.slnx`, `RecursoTextosTests` y prueba manual o E2E del alta de un profesor.
- [x] 3.2 Versión del cliente: el cambio de `CrearUsuarioRequest` es compatible (design, decisión 3); comprobar si en la rama ya se subió `VersionCliente.Actual` y, si no, subirla y añadirla a `Version` según "Versión del cliente". Verificación: `VersionCliente.Actual` está en `Version` y la app arranca.

## 4. Documentación y comprobación de conjunto

- [x] 4.1 Docs: en `docs/dev-standards/backend.md` ("Administración de usuarios y roles"), el catálogo de roles con `Profesor` y la elección de roles en el alta. Verificación: revisión del diff con el usuario.
- [x] 4.2 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- E01-HU09 (`e01-hu09-dar-y-quitar-perfil-de-profesor`) se implementa después en la misma rama y ajusta el modal «Roles».
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

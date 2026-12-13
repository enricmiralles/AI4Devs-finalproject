# Tasks

Historia: E01-HU09. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [frontend.md](../../../docs/dev-standards/frontend.md),
[localizacion.md](../../../docs/dev-standards/localizacion.md), [tests.md](../../../docs/dev-standards/tests.md). Requiere
implementado `e01-hu08-elegir-perfiles-al-crear-cuenta`. Los cambios en `docs/` se proponen y se aplican con la confirmación
del usuario (AGENTS.md). `ActualizarRolesUsuarioCommand` mantiene `[AuthorizeActions(Rol.Administrador)]`.

## 1. Cierre de sesiones al cambiar los perfiles (backend.md, autenticacion.md)

- [x] 1.1 Aplicación: `ActualizarRolesUsuarioCommand` llama a `UpdateSecurityStampAsync` tras aplicar los cambios solo si hay roles que asignar o retirar (design, decisiones 1 a 3); actualizar su comentario XML. Verificación: unit tests en `ActualizarRolesUsuarioCommandTests` — dar `Profesor` renueva el sello; quitarlo, también; el mismo conjunto de roles no llama a `AddToRolesAsync`, `RemoveFromRolesAsync` ni `UpdateSecurityStampAsync`; quitarse `Administrador` sigue dando `RolAdministradorPropio` sin escribir nada.
- [x] 1.2 Integración (`Usuarios/PerfilesCuentaApiTests`): CA1 y CA5 (dar y quitar `Profesor` por `PUT /api/usuarios/{id}/roles`; el listado lo refleja), R2 (conserva nombre, contraseña y `DebeCambiarPassword`), CA4/CA5 (tras el cambio, el refresh token de la cuenta se rechaza con `invalid_grant` y la cookie deja de valer tras la revalidación, como en `RevocacionSesionTests`), CA2 (al volver a entrar, `GET /api/mi-cuenta` ya no devuelve `Profesor`), CA7 (mismo conjunto: el sello no cambia y la cookie sigue valiendo), CA3/CA6 (el administrador se da y se quita `Profesor`: conserva `Administrador` y su sello cambia), CA8 (cuenta inactiva: se le da `Profesor` y sigue sin poder entrar). Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~PerfilesCuentaApiTests|FullyQualifiedName~UsuariosApiTests"`.

## 2. Ventana de perfiles (frontend.md, localizacion.md)

- [x] 2.1 Idioma: nuevos valores de `UsuariosRoles`, `RolesModalTitulo`, `UsuariosRolesGuardados` y `RolesModalAviso` en `Textos.resx` y `Textos.ca.resx` (design, decisión 4); `Textos.Designer.cs` si cambian sus comentarios. Verificación: `RecursoTextosTests` en verde y revisión visual de la ventana.
- [x] 2.2 Cliente: comprobar que `Usuarios.razor` no ofrece otra acción de perfiles que el botón de la ventana (R1) y actualizar el comentario de `RolesUsuarioModal`. Verificación: `dotnet build IrregularVerbs.slnx`.

## 3. Documentación y comprobación de conjunto

- [x] 3.1 Docs: `docs/dev-standards/backend.md` ("Roles": los cambios cierran las sesiones de la cuenta, ya no esperan al siguiente inicio de sesión) y `docs/dev-standards/autenticacion.md` ("Revocación de sesiones": añadir el cambio de roles a las acciones que renuevan el sello). Verificación: revisión del diff con el usuario.
- [x] 3.2 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- Archivar después de `e01-hu08-elegir-perfiles-al-crear-cuenta` (misma capacidad `perfiles-de-cuenta`).
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

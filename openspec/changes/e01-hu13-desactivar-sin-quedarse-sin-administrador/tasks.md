# Tasks

Historia: E01-HU13 (RN5, CA12) y E01-HU18 (RN7). Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[localizacion.md](../../../docs/dev-standards/localizacion.md), [tests.md](../../../docs/dev-standards/tests.md). Los cambios en
`docs/` se proponen y se aplican con la confirmación del usuario (AGENTS.md).

## 1. Aplicación (backend.md)

- [x] 1.1 `CuentaAdministrada.ComprobarQuedaAdministradorActivoAsync` y su uso en `ActualizarRolesUsuarioCommand` y `DesactivarUsuarioCommand` (decisión 1); `[TransactionLevel(Level = TransactionLevel.Serializable)]` en `DesactivarUsuarioCommand` (decisión 2). Verificación: unit tests en `DesactivarUsuarioCommandTests` — con otro administrador activo se desactiva, sin otro o con el otro inactivo se rechaza sin escribir (CA12), una cuenta que no es administradora o ya inactiva no consulta nada, la cuenta propia sigue dando `UsuarioNoPuedeDesactivarseASiMismo`; los de `ActualizarRolesUsuarioCommandTests` siguen en verde.
- [x] 1.2 Idioma: texto general de `SinAdministradorActivo` en `Textos.resx` y `Textos.ca.resx` (decisión 4). Verificación: `RecursoTextosTests` en verde.

## 2. Tests de integración (tests.md)

- [x] 2.1 `Usuarios/PerfilAdministradorApiTests`: CA12 (A desactiva a B, B con la sesión abierta intenta desactivar a A: rechazado y A sigue activa), una desactivación válida cuando hay otro activo, y desactivación y retirada del perfil simultáneas (al menos una cuenta sigue siendo administradora activa; sin `Serializable` en `DesactivarUsuarioCommand` el test debe fallar). *Comprobado: sin `Serializable` en `DesactivarUsuarioCommand` la mezcla de las dos vías falla (3 de 3 ejecuciones); con él pasa.* Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~Usuarios"`.

## 3. Cierre

- [x] 3.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

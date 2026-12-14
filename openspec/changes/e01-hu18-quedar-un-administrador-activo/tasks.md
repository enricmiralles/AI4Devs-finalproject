# Tasks

Historia: E01-HU18 (RN7, CA9, CA10). Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[localizacion.md](../../../docs/dev-standards/localizacion.md), [tests.md](../../../docs/dev-standards/tests.md). Los cambios en
`docs/` se proponen y se aplican con la confirmación del usuario (AGENTS.md).

## 1. Aplicación y host (backend.md)

- [x] 1.1 `ActualizarRolesUsuarioCommand`: al retirar `Administrador`, exigir otra cuenta administradora activa (`SinAdministradorActivo`) antes de escribir; `[TransactionLevel(Level = TransactionLevel.Serializable)]` (decisiones 1 y 2). Verificación: unit tests en `ActualizarRolesUsuarioCommandTests` — con otro administrador activo se retira (CA3), sin otro o con el otro inactivo se rechaza sin escribir (CA9), la cuenta propia sigue dando `RolAdministradorPropio`, dar el perfil o retirar `Profesor` no consultan nada.
- [x] 1.2 `FiltroErroresApi`: el fallo de serialización de PostgreSQL se traduce como `SQL_Error_Timeout` (decisión 3). Verificación: la prueba de retiradas simultáneas de la tarea 2.1. *Comprobado quitando el aislamiento serializable: sin él las dos retiradas tienen éxito (3 de 3 ejecuciones) y con él el test pasa.*
- [x] 1.3 Idioma: `SinAdministradorActivo` en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`. Verificación: `RecursoTextosTests` en verde.

## 2. Tests de integración (tests.md)

- [x] 2.1 `Usuarios/PerfilAdministradorApiTests`: CA9 (rechazo cuando el otro administrador está inactivo y cuando no hay otro, con la cuenta intacta), CA10 (A quita el perfil a B y B, con su sesión abierta, intenta quitárselo a A: rechazado y A conserva el perfil), retiradas simultáneas (al menos una conserva el perfil). Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~Usuarios"`.

## 3. Cierre

- [x] 3.1 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Aparte: contraseña fijada en el log de errores (revisión del PR #19, A2)

No es comportamiento de la historia, así que no lleva spec. `FijarPasswordUsuarioCommand` lleva `[LogPerformanceExcludeContent]` para que
una petición rechazada no deje la contraseña en `LogPerformance`; `ContrasenaCuentasApiTests` lo comprueba (el test falla sin el
atributo). Los demás commands con contraseña (alta, login...) tienen el mismo patrón anterior y no se tocan aquí.

## Workflow follow-up

- Archivar con `openspec-archive-change` antes de volver a lanzar la revisión del PR.

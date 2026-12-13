# Tasks

Historia: E01-HU13. Reglas: [backend.md](../../../docs/dev-standards/backend.md),
[autenticacion.md](../../../docs/dev-standards/autenticacion.md), [api-cliente.md](../../../docs/dev-standards/api-cliente.md),
[frontend.md](../../../docs/dev-standards/frontend.md), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[tests.md](../../../docs/dev-standards/tests.md). Los cambios en `docs/` se proponen y se aplican con la confirmación del
usuario (AGENTS.md). Todos los commands y queries de `AdministracionUsuarios` llevan `[AuthorizeActions(Rol.Administrador)]`.

## 1. Aplicación: desactivar y reactivar (backend.md, autenticacion.md)

- [ ] 1.1 `DesactivarUsuarioCommand` (design, decisiones 1 y 2): `[AuthorizeActions(Rol.Administrador)]`, rechaza la cuenta propia con `UsuarioNoPuedeDesactivarseASiMismo`, llama a `Usuario.Desactivar()` y `UpdateAsync`, sin renovar el sello. Verificación: unit tests en `DesactivarUsuarioCommandTests` — desactiva otra cuenta (también de administrador), rechaza la propia sin escribir, cuenta inexistente da `UsuarioNoEncontrado`, idempotente.
- [ ] 1.2 `ReactivarUsuarioCommand` (decisión 1): `Usuario.Reactivar()`, `UpdateAsync` y `LevantarBloqueo.AplicarAsync`. Verificación: unit tests en `ReactivarUsuarioCommandTests` — reactiva, levanta el bloqueo y pone a cero el recuento, cuenta inexistente da `UsuarioNoEncontrado`.
- [ ] 1.3 Retirar `BloquearUsuarioCommand`, `EliminarUsuarioCommand`, `EliminarUsuarioCommandTests`, `Usuario.PrepararBorrado` y `UsuarioEliminadoEvent` (decisiones 4 y 5). Verificación: `dotnet build IrregularVerbs.slnx` y `CoberturaAutorizacionTests` en verde.

## 2. Listado: situación de la cuenta (backend.md, api-cliente.md)

- [ ] 2.1 DTO: enum `SituacionCuenta` y `UsuarioAdministracionDTO.Situacion` en lugar de `Bloqueado` (decisión 6). Verificación: build.
- [ ] 2.2 Infraestructura y aplicación: `UsuarioParaAdministracion.Activa` (`RepositoryUsuario.ListarParaAdministracion`) y cálculo de la situación en `ListarUsuariosAdministracionQuery` con el orden inactiva → pendiente de confirmar (solo con `ExigeConfirmarEmail`) → bloqueada → activa; quitar `AnyoBloqueoIndefinido`. Verificación: unit tests de la query para cada situación y las combinaciones de R7/CA8.

## 3. Persistencia: migración de datos (backend.md "EF Core")

- [ ] 3.1 Migración `BloqueoIndefinidoAInactiva` de `DbContext` (decisión 4): cuentas con `LockoutEnd` del año 9000 en adelante → `Activa = false`, sin bloqueo ni recuento; `Down` vacío. Verificación: test de integración que crea una cuenta con `LockoutEnd = MaxValue`, ejecuta el SQL de la migración y comprueba el resultado, o revisión del SQL generado con `dotnet ef migrations script`.

## 4. API (api-cliente.md)

- [ ] 4.1 `UsuariosController`: `POST` y `DELETE /api/usuarios/{id}/desactivacion` con `RespuestaApi` y `ProducesResponseType`; retirar `POST .../bloqueo` y `DELETE /api/usuarios/{id}` (decisión 3). Verificación: `ContratoApiConvencionTests` en verde.
- [ ] 4.2 Versión del cliente: subir `VersionCliente.Actual` a la fecha de implementación y sustituir la entrada de `Version` en `appsettings.json` (decisión 8). Verificación: la app arranca (`ComprobarVersionClienteAdmitida`).
- [ ] 4.3 Integración (`Usuarios/EstadoCuentasApiTests`, ajustando `UsuariosApiTests`, `EdicionYBorradoUsuariosApiTests`, `Cuentas/BloqueoCuentaTests` y `Cuentas/RevocacionSesionTests`): CA1 (desactivar; login con contraseña correcta da cuenta inactiva y con incorrecta, acceso no válido), CA2 (tras desactivar, el refresh token da `invalid_grant` y la cookie deja de valer tras la revalidación), RN1/CA5 (desactivarse da `UsuarioNoPuedeDesactivarseASiMismo`; otro administrador sí), CA3 (reactivar y entrar conservando los datos), CA9 (reactivar una inactiva y bloqueada temporalmente permite entrar enseguida), CA4 (desbloquear), CA8 y R5 (`Situacion` en el listado), CA11 (`DELETE /api/usuarios/{id}` y `POST .../bloqueo` ya no existen), 403 sin el rol. Verificación: `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests --filter "FullyQualifiedName~Usuarios|FullyQualifiedName~Cuentas"`.

## 5. Cliente (frontend.md, localizacion.md)

- [ ] 5.1 `IUsuariosService`/`UsuariosService`: `DesactivarAsync` y `ReactivarAsync`; quitar `BloquearAsync` y `EliminarAsync`. Verificación: build.
- [ ] 5.2 `Usuarios.razor` (decisión 7): insignia por situación, filtro por situación con «Todas» por defecto (CA6, CA7), botones «Desactivar» (no en la cuenta propia, CA5), «Reactivar» y «Desbloquear»; sin «Bloquear» ni «Eliminar» (CA11). Verificación: revisión manual en `dotnet run` de cada situación y del filtro.
- [ ] 5.3 Idioma: claves nuevas (`UsuariosDesactivar`, `UsuariosReactivar`, `UsuariosEstadoInactiva`, `UsuariosEstadoBloqueadaTemporalmente`, `UsuariosEstadoPendienteConfirmar`, filtros por situación, mensajes de éxito, `UsuarioNoPuedeDesactivarseASiMismo`) en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs`; retirar las de bloquear y eliminar que queden sin uso. Verificación: `RecursoTextosTests` en verde.

## 6. Documentación y comprobación de conjunto

- [ ] 6.1 Docs: `backend.md` ("Administración de usuarios y roles": desactivar/reactivar, sin bloqueo indefinido ni eliminación, sin `UsuarioEliminadoEvent`; "Trazabilidad de usuario" si cita el borrado) y `autenticacion.md` ("Revocación de sesiones" y "Cuenta inactiva": ya no es «solo al entrar»). Verificación: revisión del diff con el usuario.
- [ ] 6.2 Suites completas: `dotnet test IrregularVerbs.slnx --filter "Category!=Integration&Category!=E2E"` y `dotnet test tests/IntegrationTests/Tests.IrregularVerbs.IntegrationTests` en verde.

## Workflow follow-up

- Propuesta de ADR técnico pendiente de decisión del usuario: sustitución del bloqueo indefinido por la cuenta inactiva (design, decisión 4).
- Al cerrar la unidad de trabajo: `openspec-archive-change`, PR y `adversarial-reviewer` (AGENTS.md → Reglas de proceso).

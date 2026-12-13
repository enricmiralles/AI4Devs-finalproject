# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("EF Core", "Arquitectura del servidor",
"Administración de usuarios y roles"), [autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Revocación de
sesiones", "Cuenta inactiva y orden de los mensajes de acceso"), [api-cliente.md](../../../docs/dev-standards/api-cliente.md)
("Versión del cliente"), [frontend.md](../../../docs/dev-standards/frontend.md),
[localizacion.md](../../../docs/dev-standards/localizacion.md) y [tests.md](../../../docs/dev-standards/tests.md).
Motivación y alcance: `proposal.md`; requisitos: `specs/estado-de-cuentas` y `specs/bloqueo-temporal-de-acceso`.

## Context

- **Cuenta inactiva ya respetada.** `Usuario.Activa` (ADR-T-0005) existe con `Desactivar()`/`Reactivar()`, pero nada los
  llama. `SignInManagerPlataforma` rechaza una cuenta inactiva en `CanSignInAsync` (login y refresh tokens) y en
  `ValidateSecurityStampAsync` (revalidación de la cookie, ≤ 1 minuto); `IdentityRevalidatingAuthenticationStateProvider`
  hace lo mismo con el circuito de Server. `LoginHandler` ya da `LoginCuentaInactiva` solo con la contraseña correcta.
- **Bloqueo indefinido del administrador.** `BloquearUsuarioCommand` (`POST /api/usuarios/{id}/bloqueo`) fija
  `LockoutEnd = DateTimeOffset.MaxValue` y renueva el sello. `DesbloquearUsuarioCommand` (`DELETE .../bloqueo`) usa
  `LevantarBloqueo.AplicarAsync` y vale para los dos bloqueos. La query distingue el indefinido por el año (≥ 9000).
- **Eliminar.** `EliminarUsuarioCommand` (`DELETE /api/usuarios/{id}`) llama a `Usuario.PrepararBorrado`
  (`UsuarioEliminadoEvent`, sin handlers) y a `UserManager.DeleteAsync`.
- **Listado.** `ListarUsuariosAdministracionQuery` → `UsuarioAdministracionDTO` (`Bloqueado`, `BloqueadoHasta`,
  `EmailConfirmado`, `DebeCambiarPassword`...). `Usuarios.razor` pinta varias insignias y filtra en la página por «Activos»
  (por defecto), «Bloqueados» y «Todos». `UsuarioParaAdministracion` no lleva `Activa`.

## Goals / Non-Goals

**Goals:** desactivar y reactivar desde el listado; una única situación por cuenta con el orden de R7; filtro por situación
con «todas» por defecto; retirar el bloqueo indefinido y la eliminación.

**Non-Goals:** acciones del profesor (E03-HU07); vinculación con Google (E10-HU04); cambiar el inicio de sesión.

## Decisions

1. **Commands nuevos.** `DesactivarUsuarioCommand` y `ReactivarUsuarioCommand` en `AdministracionUsuarios/Commands`, con
   `[AuthorizeActions(Rol.Administrador)]`, `CuentaAdministrada.ObtenerAsync` (`UsuarioNoEncontrado`) y `UserManager.UpdateAsync`.
   - Desactivar rechaza la cuenta propia con `UsuarioNoPuedeDesactivarseASiMismo` (RN1); otro administrador sí se puede.
   - Reactivar llama a `Usuario.Reactivar()` y después a `LevantarBloqueo.AplicarAsync` (R3, CA9), como exige
     autenticacion.md para todo flujo que reactive una cuenta.
   - Ambos son idempotentes: desactivar una cuenta ya inactiva (o reactivar una activa) no da error ni cambia nada más.
2. **Desactivar no renueva el sello.** El cierre de sesiones de R2 ya lo dan `SignInManagerPlataforma` y el proveedor de
   revalidación: refresh tokens al instante, cookie y circuito en ≤ 1 minuto, access tokens hasta que caducan. Es lo que fija
   ADR-T-0005 («mismo efecto que un bloqueo, pero sin renovar el sello»); así, al reactivar, una sesión «recordarme» que no
   haya llegado a revalidarse sigue valiendo.
   - Alternativa descartada: renovar el sello también — no añade nada al plazo de R2 y se aparta de ADR-T-0005.
3. **Endpoints.** `POST /api/usuarios/{id}/desactivacion` (desactivar) y `DELETE /api/usuarios/{id}/desactivacion`
   (reactivar), con el mismo patrón recurso/estado que `.../bloqueo`. `DELETE .../bloqueo` se conserva para desbloquear.
   Devuelven `RespuestaApi` sin datos.
4. **Retirar el bloqueo indefinido.** Se borran `BloquearUsuarioCommand`, `POST .../bloqueo`, `IUsuariosService.BloquearAsync`,
   el botón y sus textos (`UsuariosBloquear`, `UsuarioNoPuedeBloquearseASiMismo`...). Una migración de datos de `DbContext`
   (`BloqueoIndefinidoAInactiva`) pasa a inactivas las cuentas con `LockoutEnd` en el año 9000 o posterior y les quita el
   bloqueo y el recuento (`UPDATE "Usuarios" SET "Activa" = false, "LockoutEnd" = NULL, "AccessFailedCount" = 0 WHERE ...`),
   para que nadie bloqueado por el administrador recupere el acceso. El `Down` no se revierte (no se sabe qué cuentas eran
   inactivas antes). Con ello desaparece `AnyoBloqueoIndefinido` de la query.
   - Alternativa descartada: conservar «Bloquear» junto a «Desactivar» — dos acciones casi iguales, contrario a RN2 y a R5,
     que no contempla esa situación.
   - Registrada en [ADR-T-0007](../../../docs/dev-standards/adr-tecnico.md#adr-t-0007-el-bloqueo-indefinido-del-administrador-se-sustituye-por-la-cuenta-inactiva)
     (confirmada por el usuario el 2026-12-13).
5. **Retirar la eliminación.** Se borran `EliminarUsuarioCommand`, `DELETE /api/usuarios/{id}`, `IUsuariosService.EliminarAsync`,
   el botón con su confirmación, sus textos y `EliminarUsuarioCommandTests`. También `Usuario.PrepararBorrado` y
   `UsuarioEliminadoEvent`, que solo servían a ese borrado; backend.md deja de describirlos.
   - Alternativa descartada: conservar el command sin exponerlo — código muerto que contradice R9.
   - Confirmada por el usuario el 2026-12-13.
6. **Situación calculada en el servidor.** Nuevo enum `SituacionCuenta` en `IrregularVerbs.DTO/Usuarios` (`Activa`, `Inactiva`,
   `BloqueadaTemporalmente`, `PendienteConfirmarCorreo`) y propiedad `UsuarioAdministracionDTO.Situacion`. La query la calcula
   con el mismo orden que el inicio de sesión (autenticacion.md): inactiva → pendiente de confirmar → bloqueada → activa.
   «Pendiente de confirmar» solo cuenta si la instalación exige confirmar el correo (`ExigeConfirmarEmail`): sin esa
   exigencia no impide entrar. `UsuarioParaAdministracion` añade `Activa`. Se conservan `BloqueadoHasta` (para mostrar hasta
   cuándo) y `DebeCambiarPassword` (insignia informativa, no es una situación); `Bloqueado` se sustituye por `Situacion`.
   - El orden entre «pendiente de confirmar» y «bloqueada» no lo fija la historia (solo R7 para «inactiva»); se toma el del
     inicio de sesión, igual que el criterio de «pendiente de confirmar». Confirmado por el usuario el 2026-12-13.
7. **Listado.** `Usuarios.razor` muestra una insignia por situación (más la de cambio obligatorio de contraseña), el filtro
   «Todas» (por defecto), «Activas», «Inactivas», «Bloqueadas temporalmente» y «Pendientes de confirmar el correo», y por fila:
   «Desactivar» (activa y no propia) o «Reactivar» (inactiva), y «Desbloquear» solo si está bloqueada temporalmente. Sin
   confirmación en la fila: desactivar es reversible y la historia no la pide.
8. **Versión del cliente.** Cambian rutas y DTO: se sube `VersionCliente.Actual` a la fecha de implementación y se añade a
   `Version` de `appsettings.json`, retirando la anterior (los clientes viejos llamarían a endpoints que ya no existen).

## Risks / Trade-offs

- [Los access tokens ya emitidos siguen valiendo hasta caducar tras desactivar] → comportamiento ya documentado en
  "Revocación de sesiones"; el cliente Blazor usa la cookie (≤ 1 minuto).
- [La migración convierte en inactiva toda cuenta con bloqueo de año ≥ 9000] → solo el bloqueo del administrador usa ese
  valor; el temporal dura minutos.
- [Retirar endpoints rompe a un cliente externo que los usara] → no hay clientes de servicio dados de alta (autenticacion.md).

## Migration Plan

1. Desplegar con la migración `BloqueoIndefinidoAInactiva` (la aplica `DatabaseInitializer` al arrancar) y la versión nueva
   del cliente en `Version`.
2. Rollback: volver a la versión anterior deja las cuentas convertidas como inactivas y bloqueables de nuevo a mano; no se
   recuperan cuentas eliminadas porque no las hay.

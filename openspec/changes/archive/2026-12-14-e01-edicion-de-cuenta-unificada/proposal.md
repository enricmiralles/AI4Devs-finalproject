# Proposal

Parte de las historias [E01-HU09](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU09-quitar-perfil-de-profesor.md),
[E01-HU14](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU14-consultar-y-editar-cuentas.md) (R13, RN6, CA11, CA18) y
[E01-HU18](../../../docs/funcional/epicas/E01-acceso-y-cuentas/E01-HU18-dar-y-quitar-perfil-de-administrador.md), cuya
redacción se ha ajustado: los perfiles se cambian desde la **edición de la cuenta**, junto con sus datos y en una sola acción.

## Why

Hoy cada fila de `/usuarios` tiene una hilera de botones sueltos y los perfiles son un modal aparte con su propio guardado,
distinto del de los datos. Las historias describen ya la edición de la cuenta como un único sitio (datos, correo y perfiles)
que se guarda de una vez. Reunirlo deja el listado legible y evita guardados parciales.

## What Changes

- El botón de edición de la fila abre un único modal de edición de la cuenta (`ModalBootstrap`, `Grande`):
  - pestaña **Cuenta**: correo, nombre, apellidos y perfiles (profesor y administrador) en un solo formulario con un único
    «Guardar»; sustituye al modal de edición actual y a `RolesUsuarioModal`;
  - pestaña **Situación**: desactivar, reactivar, desbloquear y reenviar la confirmación del correo;
  - pestaña **Contraseña**: fijar, restablecer y exigir el cambio.
  Las acciones de Situación y Contraseña actúan al pulsarlas, como hoy.
- **Una sola acción contra el servidor para datos y perfiles.** `EditarUsuarioCommand` pasa a aplicar también los perfiles
  (con las reglas de hoy de `ActualizarRolesUsuarioCommand`) y todo se valida antes de escribir. Desaparece el command de
  perfiles y su `PUT /api/usuarios/{id}/roles`. **BREAKING (API):** hay que subir `VersionCliente.Actual` y seguir el
  procedimiento de «Versión del cliente».
- **Edición de la cuenta propia.** La fila del administrador también abre el modal, solo con la pestaña Cuenta: puede
  corregir su nombre y apellidos y darse o quitarse el perfil de profesor (E01-HU14 RN6, E01-HU09 RN4); el correo se ve pero
  no se cambia, y el perfil de administrador no se puede quitar. El servidor lo acepta igual (cambio en HU14 RN6: antes
  rechazaba cualquier edición propia).
- La fila deja solo el botón de edición. No hay acción de eliminar: las cuentas se desactivan (épica E01).
- Fuera de alcance: crear cuentas, el filtro del listado y cualquier regla nueva distinta de las historias citadas.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `perfiles-de-cuenta`: «Cambio de perfiles de una cuenta existente», «Dar el perfil de administrador», «Quitar el perfil de
  administrador a otro administrador» y «Perfil de profesor del propio administrador» sitúan el cambio en la edición de la
  cuenta (y el primero, en una sola acción con los datos); «Cierre de sesiones al cambiar los perfiles» y «Siempre queda un
  administrador» solo cambian la redacción de un escenario. Las reglas de negocio no cambian.
- `datos-de-cuentas`: nuevo requisito «Datos y perfiles en una sola acción» y el requisito sobre la propia cuenta pasa a
  permitir corregir el propio nombre y apellidos (se renombra a «Gestión limitada de la propia cuenta»).

## Impact

- **Servidor:** `EditarUsuarioCommand` y su DTO/`EditarUsuarioRequest` (nuevo campo de perfiles), retirada de
  `ActualizarRolesUsuarioCommand` y de su endpoint y servicio de cliente, regla de la cuenta propia en
  `CuentaAdministrada.RechazarCuentaPropiaAsync`, tests unitarios y de integración.
- **Cliente:** `Usuarios.razor`, `RolesUsuarioModal.razor` (su contenido pasa a sección del formulario), `IUsuariosService`,
  textos (`Textos.resx`, `.ca.resx`, `Designer.cs`), `VersionCliente.Actual` y la lista `Version` de `appsettings.json`.
- **Documentación:** `docs/dev-standards/backend.md` (Roles) y, al archivar, las specs vivas. Las historias HU09, HU14 y HU18,
  `epica.md` y el PRD ya están ajustados; al estar HU09, HU14 y HU18 `Implementada`, hay que anotar su nueva validación antes
  de archivar.

# Design

## Context

Ver [proposal.md](proposal.md). Estado actual:

- `/usuarios` (`IrregularVerbsWeb.Client/Pages/Usuarios.razor`): hasta ocho botones por fila condicionados por la situación
  y `EsCuentaPropia`; modales de alta, edición (`EditarUsuarioRequest`: correo, nombre, apellidos) y fijar contraseña, más
  `RolesUsuarioModal`, con su propio `ModalBootstrap` y guardado.
- Servidor (`IrregularVerbs.Application/AdministracionUsuarios/Commands`): `EditarUsuarioCommand` llama a
  `CuentaAdministrada.RechazarCuentaPropiaAsync` y rechaza cualquier edición propia. `ActualizarRolesUsuarioCommand` (serializable)
  ya permite que el administrador cambie sus perfiles, excepto quitarse el de administrador (`RolAdministradorPropio`), y exige
  que quede otro administrador activo (E01-HU18 RN7).
- Reglas de cliente: [frontend.md](../../../docs/dev-standards/frontend.md) (modales y pestañas),
  [api-cliente.md](../../../docs/dev-standards/api-cliente.md) (DTO, versión del cliente) y
  [backend.md](../../../docs/dev-standards/backend.md) (Administración de usuarios y roles).

## Goals / Non-Goals

**Goals:**
- Un único punto de entrada por cuenta y un único guardado para correo, nombre, apellidos y perfiles.
- Las acciones inmediatas (situación, contraseña, reenvío) conservan reglas, endpoints y mensajes.

**Non-Goals:**
- Cambiar las reglas de Situación y Contraseña, el alta de cuentas o el filtro del listado.

## Decisions

1. **Un solo command para datos y perfiles.** `EditarUsuarioRequest` incorpora los perfiles y `EditarUsuarioCommand` los aplica
   en la misma transacción que los datos y el cambio de correo, tras validar todo antes de escribir (un rechazo no deja nada
   a medias, y `TransactionPipeline` deshace el resto). Pasa a `TransactionLevel.Serializable`, porque la comprobación de
   «queda otro administrador activo» lee y escribe. La lógica de roles de `ActualizarRolesUsuarioCommand` se extrae a una clase
   de apoyo (junto a `CuentaAdministrada`, p. ej. `RolesCuenta`) que reutiliza el command; después se elimina
   `ActualizarRolesUsuarioCommand`, su `PUT /roles`, `RolesUsuarioDTO` si queda sin uso y la llamada del servicio del cliente.
   - Alternativa descartada: que el cliente encadene dos llamadas (datos y perfiles). Permite guardados parciales, que es lo
     que HU14 R13 prohíbe.
2. **Sesiones.** Se renueva el sello de seguridad una sola vez si cambia algún perfil o el correo (E01-HU09 R3, E01-HU14 R9);
   guardar sin cambios no cierra nada.
3. **Cuenta propia.** `RechazarCuentaPropiaAsync` deja de aplicarse a la edición completa; en su lugar `EditarUsuarioCommand`
   rechaza, con `UsuarioNoPuedeGestionarSuCuenta`, un correo distinto del actual si la cuenta es la propia, y conserva
   `RolAdministradorPropio` para el perfil de administrador. El resto de commands (desactivar, contraseñas, reenvío) siguen
   rechazando la cuenta propia.
4. **Modal con pestañas de Bootstrap** (`nav nav-tabs`, estado de Blazor, sin JS interop):
   - *Cuenta*: un `EditForm` con correo, nombre, apellidos y los switches de perfiles; guarda con el botón del pie
     (`form="<id>"`). En la cuenta propia el correo va desactivado y el switch de administrador, marcado y desactivado.
   - *Situación* y *Contraseña*: botones que actúan al pulsar; el restablecimiento conserva su confirmación en dos pasos, y
     «fijar contraseña» pasa de modal a formulario de la pestaña. No se ofrecen en la cuenta propia ni, según hoy, cuando la
     configuración no las admite (`UsuariosLocales`, `EnvioCorreoDisponible`, `TienePassword`...).
   - Tras cada acción se refresca la fila y la cuenta mostrada en el modal, para que las pestañas reflejen la situación nueva.
5. **Perfiles como sección, no como modal.** El contenido de `RolesUsuarioModal` (switches y su estado) pasa a un componente
   sin `ModalBootstrap` y sin guardado propio, enlazado al formulario de la pestaña Cuenta (Bootstrap no admite bien modales
   anidados).
6. **Versión del cliente.** Quitar el endpoint de perfiles y cambiar el DTO de edición rompe a los clientes antiguos: se sigue
   «Versión del cliente» de api-cliente.md (subir `VersionCliente.Actual`, añadirla a `Version` y retirar la anterior).

Propuesta de ADR: ninguna; son decisiones de las historias y de interfaz.

## Risks / Trade-offs

- [Formulario único con muchos campos] → el modal es `Grande` y los errores del servidor salen dentro del modal; los de
  validación, junto al campo.
- [Acciones inmediatas y guardado conviven en el mismo modal] → solo la pestaña Cuenta usa el pie; las otras indican en su
  texto que actúan al pulsar.
- [Quitar `PUT /roles` rompe a quien lo use] → solo lo usa el cliente propio; se cubre con el cambio de versión.
- [El administrador único edita su propio perfil de profesor y su sesión se cierra] → es el comportamiento ya definido en
  HU09 R3/RN4.
- [Tests E2E o de integración que pulsan los botones de la fila o llaman a `PUT /roles`] → localizarlos y actualizarlos.

## Open Questions

- Si se prefiere una sola página de acciones sin pestañas (secciones apiladas): solo afecta a la presentación.

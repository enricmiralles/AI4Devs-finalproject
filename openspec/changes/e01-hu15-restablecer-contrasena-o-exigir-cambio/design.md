# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) ("Arquitectura del servidor",
"Administración de usuarios y roles"), [autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Revocación de
sesiones", "Cambio obligatorio de contraseña", "Recuperación de la contraseña olvidada"),
[api-cliente.md](../../../docs/dev-standards/api-cliente.md) ("DTO compartidos y validación", "Versión del cliente"),
[frontend.md](../../../docs/dev-standards/frontend.md) ("Formularios en modal y pestañas"),
[localizacion.md](../../../docs/dev-standards/localizacion.md) y [tests.md](../../../docs/dev-standards/tests.md).
Motivación y alcance: `proposal.md`; requisitos: `specs/contrasena-de-cuentas-por-administrador`.

## Context

- **Restablecer.** `RestablecerPasswordUsuarioCommand` (`POST /api/usuarios/{id}/restablecimiento-password`) exige usuarios
  locales y proveedor de correo real, genera la contraseña con `GeneradorPassword`, la fija con `ResetPasswordAsync` (o
  `AddPasswordAsync` si no tenía), pone `EmailConfirmed = true` (RN8) y `ExigirCambioPassword()`, renueva el sello, levanta el bloqueo
  con `LevantarBloqueo.AplicarAsync` y envía con `ICorreoCredenciales` dentro de la transacción: un fallo del envío deshace todo
  (R9). No rechaza la cuenta propia.
- **Exigir el cambio.** `ExigirCambioPasswordCommand` (`POST /api/usuarios/{id}/cambio-password`) pone la marca y renueva el
  sello; no toca el bloqueo (R8). No rechaza la cuenta propia.
- **Sesiones y enlaces.** El sello renovado cierra las sesiones según "Revocación de sesiones" (refresh tokens al instante,
  cookie y circuito en ≤ 1 minuto) y deja sin valor el enlace de recuperación (`ProveedorTokenRecuperacionPassword`) y el registro
  `EnlaceRecuperacionVigente` (R3, R10).
- **Cuenta propia.** `EditarUsuarioCommand` y `ReenviarConfirmacionCorreoUsuarioCommand` (E01-HU14) ya comparan
  `request.IdUsuario` con `ICurrentUser.GetUserId` y lanzan `UsuarioNoPuedeGestionarSuCuenta`; `Usuarios.razor` oculta esas
  acciones con `usuario.EsCuentaPropia`.
- **Pantalla.** `Usuarios.razor` ofrece «Exigir cambio» (si hay contraseña y no tiene ya la marca) y «Restablecer» (solo con
  `Datos.EnvioCorreoDisponible`, con confirmación en la fila) en todas las filas, también la propia.
- **Contraseña mínima.** `options.Password.RequiredLength = 6` en `Program.cs`; los DTO de contraseña usan
  `StringLength(100, MinimumLength = 6)` y `CrearUsuarioCommand` repite la regla con `UsuarioPasswordLongitud`.
- **Versión del cliente.** `VersionCliente.Actual` y `Version` están en `20261214`.

## Goals / Non-Goals

**Goals:** fijar una contraseña a mano; rechazar la cuenta propia en las tres acciones, en el servidor y en la pantalla; dejar
las tres acciones cubiertas por spec y por tests.

**Non-Goals:** cambiar cómo se genera o envía la contraseña temporal; permitir que el profesor las use; cambiar lo que se pide a
la persona al entrar con la marca (E01-HU03).

## Decisions

1. **Command nuevo `FijarPasswordUsuarioCommand`** (`[AuthorizeActions(Rol.Administrador)]`),
   `POST /api/usuarios/{id}/password`, `RespuestaApi` sin datos, con `FijarPasswordUsuarioRequest` en `IrregularVerbs.DTO`:
   `Password` (`Required`, `StringLength(100, MinimumLength = 6)`), `ConfirmarPassword` (`Compare`, `[JsonIgnore]`, solo valida el
   formulario) y `ExigirCambio` (booleano). El servidor repite la longitud con `UsuarioPasswordLongitud` y la coincidencia no
   viaja, por lo que la API no la comprueba (api-cliente.md).
2. **Orden del handler**, todo dentro de la transacción de `TransactionPipeline`:
   1. Cuenta propia → `UsuarioNoPuedeGestionarSuCuenta`, antes de validar nada más.
   2. Sin usuarios locales → `UsuarioSinPasswordLocal` (como `ExigirCambioPasswordCommand`).
   3. Longitud → `UsuarioPasswordLongitud`.
   4. `ResetPasswordAsync` con un token generado en el momento (como restablecer; si la cuenta no tuviera contraseña,
      `AddPasswordAsync`), que renueva el sello (R3, R10).
   5. Marca: `ExigirCambioPassword()` si `ExigirCambio`; si no, `PasswordCambiada()` (quita una marca anterior, R7).
   6. `LevantarBloqueo.AplicarAsync` (R8). El comentario de esa clase ya prevé este uso.
   7. No se envía correo (RN4) ni se toca `EmailConfirmed` ni `Activa` (RN3).
3. **Cuenta propia en los tres commands.** `RestablecerPasswordUsuarioCommand` y `ExigirCambioPasswordCommand` inyectan
   `ICurrentUser` y aplican la misma comprobación que HU14, antes que nada. Se extrae a `CuentaAdministrada` (p. ej.
   `RechazarCuentaPropiaAsync`) si el cuarto uso lo justifica, sin tocar el comportamiento de HU14.
4. **Pantalla.** Las tres acciones se ocultan con `usuario.EsCuentaPropia` (CA8). «Fijar contraseña» abre un `ModalBootstrap`
   con `EditForm` sobre `FijarPasswordUsuarioRequest`, las dos contraseñas y un interruptor «Que la cambie en su siguiente
   acceso» (activado por defecto: lo seguro cuando la conoce el administrador). Se ofrece con `Datos.UsuariosLocales`, sin
   depender del correo (CA4). Los errores del servidor se ven dentro del modal.
5. **Versión del cliente.** Hay un endpoint nuevo y un DTO nuevo: se sube `VersionCliente.Actual` a la fecha de implementación y se
   sustituye `20261214` en `Version` (api-cliente.md, "Versión del cliente").

6. **Fallo del envío al restablecer (R9, CA10).** El sender lanzaba cualquier excepción sin traducir (500 genérico). El handler
   envía con `CorreoCuenta.EnviarAsync`, que registra la causa y lanza `ValidationException` con una clave propia,
   `UsuarioPasswordCorreoNoEnviado` («…así que la contraseña no ha cambiado»), porque la del alta dice que la cuenta no se ha
   creado. Como el envío va dentro de la transacción, el rollback conserva la contraseña anterior. *(Añadido al aplicar.)*

## Risks / Trade-offs

- **Restablecer confirma el correo (decidido).** `RestablecerPasswordUsuarioCommand` pone `EmailConfirmed = true` («quien
  entra con ella demuestra que el email es suyo») y la historia lo recoge ahora como RN8, excepción a RN3 (E01-HU17 RN8). No se
  toca el código; se añade el escenario a la spec y el test. Fijar una contraseña **no** confirma el correo, porque la
  contraseña no pasa por el buzón, ni exigir el cambio.
- **Contraseña fijada conocida por el administrador.** Con el interruptor desactivado, la persona conserva una contraseña que
  conoce el administrador. Es una elección explícita de la historia (R7); por eso el valor por defecto es exigir el cambio.
- **Propuesta de ADR: ninguna.** No hay decisión técnica con alternativas valoradas; no se registra nada.

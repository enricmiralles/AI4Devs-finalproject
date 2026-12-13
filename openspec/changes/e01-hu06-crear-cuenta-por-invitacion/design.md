# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) (CQRS, autorización, transacciones,
"Administración de usuarios y roles", correo), [autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Configuración
de la autenticación", "Restricción del nombre de usuario"), [api-cliente.md](../../../docs/dev-standards/api-cliente.md) (DTO,
validación, errores y "Versión del cliente"), [frontend.md](../../../docs/dev-standards/frontend.md) (formularios en modal),
[localizacion.md](../../../docs/dev-standards/localizacion.md) y [tests.md](../../../docs/dev-standards/tests.md). Motivación y
alcance: `proposal.md`; requisitos: `specs/alta-de-cuentas`.

## Context

- **Alta hoy.** El modal «Nuevo usuario» de `Usuarios.razor` usa `CrearUsuarioRequest` como modelo y llama a
  `POST /api/usuarios` (`CrearUsuarioCommand`, `[AuthorizeActions(Rol.Administrador)]`). Con usuarios locales y proveedor de
  correo real (`AdministracionUsuariosDTO.EnvioCorreoDisponible`) muestra la casilla «Generar una contraseña aleatoria y
  enviarla por correo» (`EnviarCredencialesPorCorreo`); si no, pide la contraseña y la casilla «exigir el cambio».
- **`CrearUsuarioCommand`.** Recorta el correo (no lo pasa a minúsculas), lo valida con `ValidadorEmail` y
  `NombreUsuario.CaracteresValidos`, rechaza un correo con cuenta (`FindByEmailAsync`/`FindByNameAsync`, sin distinguir
  mayúsculas: `UsuarioEmailEnUso`, sin tocar nada). En la invitación genera la contraseña (`GeneradorPassword`), marca
  `ExigirCambioPassword` y **siempre** `EmailConfirmed = true`; crea la cuenta y envía `ICorreoCredenciales.EnviarCuentaCreadaAsync`
  dentro de la transacción. No envía el correo de confirmación. La cuenta se crea sin roles.
- **DTO.** `Nombre` sin `[Required]` y con `MaxLength(200)`; `Apellidos` opcional con `MaxLength(500)` (la columna admite 500);
  `Email` con `Required`, `EmailAddress` y `NombreUsuario.Patron`, sin longitud máxima.
- **Correo.** `CorreoCredenciales` construye los textos con `CulturaCorreo.PorDefecto()` (R5 ya se cumple) y el enlace al
  inicio de sesión con el host de la petición. Los proveedores reales (`SmtpEmailSender`, `MsGraphEmailSender`) lanzan una
  excepción si el envío falla: hoy acaba en un 500 `errorInesperado` y `TransactionPipeline` hace rollback (R10 se cumple a
  medias: la cuenta no se crea, pero el mensaje es genérico).
- **Confirmación.** `ReenviarConfirmacionCorreoCommand` y `RegisterUserCommand` generan el token
  (`GenerateEmailConfirmationTokenAsync`) y el enlace a `Account/ConfirmEmail` con `NavigationManager`, que en una petición de
  API no tiene dirección base fiable. `IDireccionPublica` (E01-HU04, ADR-T-0006) da `Server:BaseURL`.
- `LoginHandler` ya rechaza la cuenta sin confirmar si `ExigeConfirmarEmail` (E01-HU01) y pide el cambio de contraseña con la
  marca (E01-HU03).

## Goals / Non-Goals

**Goals:** cumplir la spec `alta-de-cuentas` (la parte de E01-HU06) sobre `CrearUsuarioCommand`; reglas comunes de datos y
correo válidas para cualquier forma de alta; error de envío comprensible y atómico.

**Non-Goals:** el perfil de profesor (E01-HU08); la contraseña permanente y la casilla «exigir el cambio» (E01-HU07); la página
de cuenta pendiente y el reenvío de la confirmación (E01-HU17); cambiar la longitud de `Apellidos` en la edición
(`EditarUsuarioRequest`, E01-HU14) o en la columna.

## Decisions

1. **Forma de alta elegida en el modal.** El modal muestra un grupo de opciones «Por invitación» / «Con contraseña
   permanente» en lugar de la casilla, con la invitación marcada por defecto; sin envío de correo no se muestra la invitación
   (CA5). En el DTO se conserva `EnviarCredencialesPorCorreo` (true = invitación) para no cambiar más el contrato. El servidor
   sigue rechazando la invitación sin proveedor real (`UsuarioEnvioCorreoNoDisponible`).
2. **Datos obligatorios (R1, R9).** `CrearUsuarioRequest`: `Nombre` y `Apellidos` con `[Required]` y `MaxLength(200)`; `Email`
   con `MaxLength(200)`. `CrearUsuarioCommand` repite las reglas (la API puede llamarse sin el cliente) con
   `ValidationException` y claves nuevas en `Textos` (`UsuarioNombreObligatorio`, `UsuarioApellidosObligatorios`,
   `UsuarioDatoDemasiadoLargo`). Las comprobaciones se hacen sobre los valores recortados.
3. **Correo en minúsculas (RN7).** El command usa `email.Trim().ToLowerInvariant()` como `Email` y `UserName`. La comprobación
   de cuenta existente ya no distingue mayúsculas (columnas normalizadas de Identity). Las cuentas que ya existan con
   mayúsculas no se migran: no hay instalaciones en producción y la comparación ya es insensible.
4. **Confirmación del correo (R7, CA8).** Con `ExigeConfirmarEmail`, la cuenta invitada queda con `EmailConfirmed = false` y, tras
   crearla y enviar la invitación, el command genera el token de confirmación y envía `IEmailSender<Usuario>.SendConfirmationLinkAsync`
   con el enlace `<BaseURL>/Account/ConfirmEmail?userId=...&code=...&returnUrl=/` construido con `IDireccionPublica`. Sin
   `ExigeConfirmarEmail` se conserva `EmailConfirmed = true` (la contraseña solo llega a ese buzón). La construcción del enlace
   se extrae a una utilidad de `Application/Usuario` (`EnlaceConfirmacionCorreo`) para que la reutilice E01-HU07.
   - Alternativa descartada: no enviar la confirmación y dejar que la pida la persona al entrar (E01-HU17) — R7 exige que la
     reciba.
   - Alternativa descartada: un solo correo con la contraseña y el enlace — la historia habla de dos correos y el de
     confirmación es el mismo para todas las formas de alta.
5. **Error de envío (R10, CA9).** El command envuelve cada envío en `try`/`catch`: registra la excepción con `ILogger` y lanza
   `ValidationException("UsuarioCorreoNoEnviado")` sin excepción interna (api-cliente.md). `TransactionPipeline` hace rollback:
   la cuenta no se crea y el modal muestra el mensaje. Se aplica también al correo de confirmación: **hueco señalado** en la
   historia (R10 solo habla del de invitación; E01-HU07 R2 sí lo dice para la confirmación); se aplica igual por coherencia y
   se pide al usuario que lo confirme en la historia.
6. **Enlaces con la dirección pública.** `CorreoCredenciales` construye el enlace al inicio de sesión con `IDireccionPublica` en
   lugar del host de la petición, como el correo de confirmación de la decisión 4. Aplica el criterio de ADR-T-0006 a los correos
   de alta; no hace falta un ADR nuevo (la decisión ya es esa; su consecuencia «por ahora solo recuperación» queda ampliada).
7. **Advertencia de correo existente (RN1, CA3).** Se conserva `UsuarioEmailEnUso`, que ya se comprueba antes de crear nada ni
   enviar ningún correo; el modal lo muestra y sigue abierto. La excepción del perfil de profesor la añade E01-HU08.
8. **Versión del cliente.** Cambian las reglas de `CrearUsuarioRequest`: se sube `VersionCliente.Actual` y se añade a `Version`
   (api-cliente.md). Como E01-HU05 y E01-HU07 van en la misma rama, basta una subida para las tres.
9. **RN9 (riesgo aceptado):** la contraseña temporal no caduca; no se implementa nada.

## Risks / Trade-offs

- [Se envía la invitación y falla la confirmación (o el `commit`): la persona recibe una contraseña de una cuenta que no
  existe] → poco probable y sin datos expuestos; el administrador ve el error y repite el alta.
- [El envío ocurre dentro de la transacción y la alarga lo que tarde el servidor de correo] → ya era así; el
  `TimeoutSegundos` de SMTP lo acota.
- [Cuentas existentes con el correo en mayúsculas] → la comparación ya es insensible; no se migran.
- [La contraseña temporal no caduca y un correo mal escrito llega a otro buzón] → riesgo aceptado en la historia (RN9).

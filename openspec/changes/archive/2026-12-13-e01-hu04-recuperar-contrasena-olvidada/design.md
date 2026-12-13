# Design

Reglas de código aplicables: [backend.md](../../../docs/dev-standards/backend.md) (CQRS, autorización, fecha y hora,
configuración), [autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Revocación de sesiones", "Configuración
de la autenticación", "Disponibilidad de las páginas de cuenta"), [localizacion.md](../../../docs/dev-standards/localizacion.md),
[api-cliente.md](../../../docs/dev-standards/api-cliente.md) (DTO como modelo del formulario) y
[tests.md](../../../docs/dev-standards/tests.md). Motivación y alcance: `proposal.md`; requisitos: `specs/recuperacion-de-contrasena`.

## Context

- **Pedir el enlace.** `ForgotPassword.razor` (página estática de Identity, `EmailInputModel`) envía `ForgotPasswordCommand`
  y siempre redirige a `ForgotPasswordConfirmation` (texto `Auth.CheckEmailToResetPassword`). `ForgotPasswordHandler`
  busca la cuenta con `FindByEmailAsync` (sin distinguir mayúsculas), no envía nada si no existe o, con
  `RequireConfirmedAccount`, si no ha confirmado el correo, y si no genera el token con `GeneratePasswordResetTokenAsync`,
  construye el enlace con `NavigationManager.ToAbsoluteUri` (host de la petición; `AllowedHosts` es `*`) y lo envía con
  `IEmailSender<Usuario>.SendPasswordResetLinkAsync`. Las cuentas inactivas reciben el enlace (R3 solo excluye las
  pendientes de confirmar).
- **Token.** `AddDefaultTokenProviders` usa `DataProtectorTokenProvider` para el restablecimiento, con **1 día** de validez
  (compartida con los enlaces de confirmación y cambio de correo). El token incluye el sello de seguridad, así que deja de
  valer en cuanto el sello cambia: al usarlo (`ResetPasswordAsync`), al restablecer el administrador
  (`RestablecerPasswordUsuarioCommand`), en el cambio obligatorio (E01-HU03) y al cambiar el correo (`ChangeEmailAsync`). R5
  (un solo uso) y R10 ya se cumplen así; falta la caducidad corta.
- **Fijar la contraseña.** `ResetPassword.razor` (`ResetPasswordInputModel`: correo, contraseña con mínimo 6 y confirmación)
  decodifica `code` (Base64Url, sin controlar un valor mal formado) y envía `ResetPasswordCommand`. `ResetPasswordHandler`
  responde «correcto» si la cuenta no existe (para no revelarlo) y, si `ResetPasswordAsync` falla, la página muestra los
  errores de Identity (un enlace usado o caducado sale como «El token no es válido»). Si acierta, levanta el bloqueo
  (`LevantarBloqueo.AplicarAsync`, E01-HU02) pero **no** quita `Usuario.DebeCambiarPassword` (RN3).
- **Correo.** `IdentityEmailSender` construye los textos con `CulturaCorreo.PorDefecto()` (`CulturasPlataforma.PorDefecto`,
  `es`): R7 ya se cumple, con «idioma configurado en la instalación» = idioma por defecto de la plataforma, como el resto de
  correos.
- **Disponibilidad.** Sin proveedor de correo real, `Login.razor` no muestra el enlace y `DisponibilidadPaginasCuenta`
  redirige las páginas de recuperación (R1, RN1). `ProveedorCorreoTests` ya lo cubre en parte.
- Tests existentes del flujo: `ResetPasswordHandlerTests` (unit, bloqueo) y `BloqueoCuentaTests.Recuperar_la_contrasena_...`
  (integración, CA7 de E01-HU02). `CorreoDePrueba` captura el enlace de `SendPasswordResetLinkAsync`.

## Goals / Non-Goals

**Goals:** cumplir la spec `recuperacion-de-contrasena` reutilizando el flujo existente de Identity; enlace de 30 minutos
configurable; estado «enlace vigente» por cuenta sin migración; enlace construido con la dirección pública.

**Non-Goals:** cambiar los demás enlaces de correo (confirmación, cambio de correo) ni su duración; restringir
`AllowedHosts`; limitar peticiones por IP; revocar access tokens ya emitidos; hacer configurable el idioma de los correos.

## Decisions

1. **Duración del enlace: proveedor de tokens propio, 30 minutos configurables.** Decisión del usuario (30 minutos,
   ajustable por instalación). Se registra un proveedor de tokens de recuperación
   (`ProveedorTokenRecuperacionPassword : DataProtectorTokenProvider<Usuario>`, en `IrregularVerbsWeb/Infrastructure`, con
   sus propias opciones derivadas de `DataProtectionTokenProviderOptions`) y se asigna a
   `IdentityOptions.Tokens.PasswordResetTokenProvider`. Su `TokenLifespan` sale de
   `Autenticacion:RecuperacionPassword:MinutosEnlace` (`AutenticacionSettings.RecuperacionPassword.MinutosEnlace`, por
   defecto 30) y su reloj, del `TimeProvider` de la app (`DataProtectionTokenProviderOptions.TimeProvider`; comprobar al
   implementar que la versión lo expone), para que los tests de integración la prueben con `factory.Reloj`.
   `ComprobarConfiguracionObligatoria` rechaza un valor ≤ 0.
   - Alternativa descartada: cambiar `TokenLifespan` del proveedor por defecto, porque acortaría también los enlaces de
     confirmación y cambio de correo.
   - El restablecimiento del administrador y el cambio obligatorio (E01-HU03) también generan su token con este proveedor,
     pero lo consumen al momento: no les afecta.
2. **«Enlace vigente» (R9): fecha de envío y sello en `AspNetUserTokens`.** Tras enviar el correo, `ForgotPasswordHandler`
   guarda con `UserManager.SetAuthenticationTokenAsync` (proveedor `[IrregularVerbs]`, nombre `RecuperacionPassword`) la
   fecha UTC del envío (`TimeProvider.GetUtcNow`) y el sello de seguridad de ese momento. El enlace está vigente si
   `ahora < envío + duración` **y** el sello actual es el guardado: así cubre a la vez la caducidad, el uso y cualquier otra
   invalidación de R10 (todas renuevan el sello) sin tocar los demás flujos. `ResetPasswordHandler` borra el registro al
   fijar la contraseña. Sin migración: la tabla es de Identity.
   - Alternativa descartada: columna en `Usuario` con la fecha del envío — migración y cada flujo que cambia la contraseña o
     el correo tendría que limpiarla.
   - Alternativa descartada: guardar el propio token y verificarlo con `VerifyUserTokenAsync` — exacto, pero deja en la BD un
     token utilizable en claro durante 30 minutos.
   - Alternativa descartada: límite de peticiones por IP o en memoria — no es «por cuenta hasta que caduque el enlace» y se
     pierde al reiniciar.
   - El correo se envía antes de guardar el registro: si el envío falla, no queda un enlace «vigente» que nadie ha recibido.
3. **Resultado de pedir el enlace.** `ForgotPasswordCommand` devuelve `ForgotPasswordResult` con `EnlaceVigente`. Orden: sin
   cuenta o pendiente de confirmar → `false` sin enviar (RN5); enlace vigente → `true` sin enviar; si no, envía → `false`. La
   página muestra en sí misma el aviso de enlace vigente (RN6) y, en otro caso, redirige a `ForgotPasswordConfirmation`,
   cuyo texto pasa a decir que, si el correo tiene cuenta, se recibirán las instrucciones (CA2). Mantiene `[SinReglasAcceso]`.
4. **Enlace con la dirección pública.** Decisión del usuario, solo para este flujo. `Application` declara
   `IDireccionPublica` (`Application/Interfaces`, la URL base pública) y el host la implementa con
   `UrlsServidor.Publica` (`Server:BaseURL`). `ForgotPasswordHandler` deja de usar `NavigationManager` y construye
   `<BaseURL>/Account/ResetPassword?code=...`.
   - Alternativa descartada: leer `IConfiguration["Server:BaseURL"]` en el handler — la clave es del host; una interfaz deja
     la decisión fuera de `Application` y es sustituible en los tests.
   - **Propuesta de ADR técnico (no registrada):** «Los enlaces de los correos se construyen con `Server:BaseURL`, no con el
     host de la petición», que fijaría el criterio para los demás correos con enlace. Lo registra el usuario si lo acepta.
5. **Enlace no válido (CA5, CA9).** `ResetPasswordHandler` comprueba primero el token con `VerifyUserTokenAsync`
   (proveedor de `PasswordResetTokenProvider`, propósito `UserManager.ResetPasswordTokenPurpose`); si la cuenta no existe o
   el token no vale, devuelve `EnlaceValido = false` sin tocar nada. Si vale, `ResetPasswordAsync`: sus errores son ya solo de
   la contraseña (se muestran como hoy). `ResetPasswordResult` pasa de `UserFound` a `EnlaceValido`. La página redirige a
   `InvalidPasswordReset` (texto que dice que el enlace no es válido o ha caducado y enlaza a pedir otro) cuando el enlace no
   vale y también cuando `code` falta o no se puede decodificar (hoy una excepción). Un correo que no es el del enlace da
   «enlace no válido»: no revela nada, porque el enlace es de una sola cuenta.
6. **Al fijar la contraseña (RN3, RN4, R11).** Tras `ResetPasswordAsync` correcto: `Usuario.PasswordCambiada()` +
   `UpdateAsync` (quita la marca), `LevantarBloqueo.AplicarAsync` (ya existe) y borrado del registro de la decisión 2. No se
   toca `Activa` (RN4): la página de confirmación lleva al inicio de sesión, que muestra la cuenta inactiva por el orden de
   E01-HU01.
7. **CA10: «al momento» = revalidación de ≤ 1 minuto.** Misma interpretación que el usuario aceptó en E01-HU03: el sello
   renovado por `ResetPasswordAsync` rechaza al instante los refresh tokens y la cookie de otro dispositivo cae en la
   siguiente revalidación. Sin cambio de código; se fija con un test.
8. **Textos.** Los nuevos van en `Textos` (localizacion.md): aviso de enlace vigente. Se cambian en `Auth` (es y ca) los
   existentes `CheckEmailToResetPassword` e `InvalidPasswordResetMessage`.
9. Sin cambios en `/api/*` (las páginas son de Identity): no se sube `VersionCliente.Actual` ni `Version`. Sin migraciones.

## Risks / Trade-offs

- [El aviso de enlace vigente revela que el correo tiene cuenta] → excepción aceptada en la historia (RN6).
- [Dos peticiones simultáneas para la misma cuenta pueden enviar dos correos] → aceptado: ambos enlaces valen hasta que uno se
  use; no compensa un bloqueo entre peticiones HTTP.
- [Los enlaces enviados antes del despliegue dejan de valer (otro proveedor de tokens)] → muestran «enlace no válido» y, sin
  registro de envío, se puede pedir otro al momento.
- [El sello de seguridad se duplica en `AspNetUserTokens`] → el valor ya está en `AspNetUsers`; no añade exposición.
- [Los demás correos con enlace siguen usando el host de la petición y `AllowedHosts` sigue en `*`] → fuera de alcance por
  decisión del usuario; queda señalado en la propuesta de ADR.
- [CA10 admite hasta 1 minuto y los access tokens siguen hasta caducar] → aceptado, igual que en E01-HU03.

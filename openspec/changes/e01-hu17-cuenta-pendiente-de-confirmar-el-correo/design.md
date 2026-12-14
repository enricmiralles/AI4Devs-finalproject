# Design

Reglas de código aplicables: [autenticacion.md](../../../docs/dev-standards/autenticacion.md) ("Cuentas de usuario",
"Cuenta inactiva y orden de los mensajes de acceso", "Recuperación de la contraseña olvidada", "Disponibilidad de las páginas de
cuenta"), [backend.md](../../../docs/dev-standards/backend.md) ("Arquitectura del servidor", "Configuración e integraciones"),
[localizacion.md](../../../docs/dev-standards/localizacion.md) y [tests.md](../../../docs/dev-standards/tests.md). Motivación y
alcance: `proposal.md`; requisitos: `specs/confirmacion-de-correo`.

## Context

- **Página de cuenta pendiente.** `LoginHandler` devuelve un `TokenCorreoSinConfirmar` (con la contraseña correcta, tras la
  comprobación de cuenta inactiva) y `CorreoSinConfirmar.razor` (estática, `/Account/CorreoSinConfirmar?t=...`) lo lee con
  `ObtenerCorreoSinConfirmarQuery` y reenvía con `ReenviarConfirmacionCorreoCommand`. Hoy ofrece **siempre** el botón de reenvío,
  con un único texto, y un fallo del envío no llega a la persona.
- **Enlace.** Lo generan tres sitios con `GenerateEmailConfirmationTokenAsync`: `EnlaceConfirmacionCorreo` (alta y cambio de
  correo por el administrador, vía `CorreoCuenta`), `RegisterUserCommand` (autorregistro) y `ReenviarConfirmacionCorreoCommand`.
  El token usa el proveedor por defecto de Identity (1 día, incluye el sello de seguridad). Reenviar no renueva el sello: el
  enlace anterior sigue valiendo.
- **Confirmar.** `ConfirmEmail.razor` confirma en el `OnInitializedAsync` de una petición `GET`; no hay botón. `ConfirmEmailCommand`
  llama a `ConfirmEmailAsync`, que no renueva el sello, así que el enlace usado puede repetirse (no cambia nada, pero no «da
  enlace no válido»).
- **Vigencia del enlace de recuperación** (E01-HU04): `EnlaceRecuperacionVigente` guarda en `AspNetUserTokens` la fecha del envío
  y el sello; está vigente mientras no caduque y el sello no cambie; `ProveedorTokenRecuperacionPassword` fija la duración
  (`Autenticacion:RecuperacionPassword:MinutosEnlace`, 30 por defecto) con el `TimeProvider` de la app.
- **Ya cumple:** RN1, RN2, RN3 (orden de mensajes de `LoginHandler`), RN5 (`OpenIddctWorker` crea el administrador con
  `EmailConfirmed = true`), RN7 (`ConfirmEmailCommand` no toca `Activa`) y R6 (el sender usa el idioma de la instalación).

## Goals / Non-Goals

**Goals:** que solo el botón confirme; un único enlace vigente, con caducidad, de un solo uso; que la página ofrezca el reenvío
solo sin enlace vigente y con el texto que corresponde; que un fallo del envío se vea.

**Non-Goals:** cambiar el correo desde la página (E01-HU14); el acceso con Google (E10-HU01); un flujo nuevo de reenvío para el
administrador (E01-HU14, que ya renueva el sello).

## Decisions

1. **Duración del enlace configurable, en la sección `Autenticacion:ConfirmarEmail` (decidido por el usuario).** La historia
   habla de «caduca pasado un tiempo» y «en unos minutos podré reenviarlo», así que 1 día no encaja con el texto. Se añade
   `Autenticacion:ConfirmarEmail:MinutosEnlace` con el mismo formato que `Autenticacion:RecuperacionPassword:MinutosEnlace`
   (`ConfirmarEmailSettings.MinutosEnlace`, 30 por defecto, el arranque falla si es 0 o menos) y un proveedor de token con el
   mismo mecanismo que `ProveedorTokenRecuperacionPassword` (se extrae la parte común) asignado a
   `Tokens.EmailConfirmationTokenProvider`.
   - Efecto: afecta a todos los correos de confirmación (alta, cambio de correo, autorregistro y reenvío); quien tarde más de
     ese tiempo pide otro desde la página de cuenta pendiente, que es el camino de la historia.
   - El valor por defecto (30) es solo una cifra de `appsettings.json`; el usuario puede ajustarla al revisar el cambio.
2. **Renombrado de `RequiereConfirmarEmail` (decidido por el usuario).** `Autenticacion:RequiereConfirmarEmail` pasa a
   `Autenticacion:ConfirmarEmail:RequiereConfirmarEmail`, en la misma sección que `MinutosEnlace`. `AutenticacionSettings`
   gana `ConfirmarEmail` (`ConfirmarEmailSettings`: `RequiereConfirmarEmail`, `MinutosEnlace`) y `ExigeConfirmarEmail` lee de ahí.
   El valor por defecto (`true`) y el comportamiento no cambian. Sin alias de la clave antigua: un entorno (Docker, `.env`,
   User Secrets) que fije `Autenticacion__RequiereConfirmarEmail` debe renombrarla; si no, la clave se ignora y rige el valor por
   defecto, y sin proveedor de correo real el arranque falla con el mensaje de configuración incoherente (que ya cita la clave).
3. **Registro del último enlace enviado**, como en la recuperación: `EnlaceConfirmacionVigente` (`Usuario/Auth/Registration`) guarda
   en `AspNetUserTokens` la fecha y el sello, y `EstaVigenteAsync` compara con la duración configurada y el sello actual. Se
   registra **después** de enviar el correo, en los tres sitios que lo envían (los dos que construyen el enlace pasan por un
   método común en `EnlaceConfirmacionCorreo`/`CorreoCuenta` o por una llamada explícita), para que un envío fallido no deje un
   enlace «vigente» que nadie ha recibido (R7). Una cuenta sin registro (anterior a exigir la confirmación) no tiene enlace
   vigente (R2, CA9).
4. **Reenvío** (`ReenviarConfirmacionCorreoCommand`): si hay un enlace vigente, no envía nada y devuelve que sigue vigente; si no,
   renueva el sello con `UpdateSecurityStampAsync` (invalida el anterior, R4), genera el token, envía y registra. Un fallo del
   sender se registra en el log y se devuelve como resultado de error (`FalloEnvio`; la página muestra
   `CorreoSinConfirmarErrorEnvio`). *(Corregido al aplicar: se pensó en lanzar `ValidationException` para que la transacción
   deshiciera la renovación del sello, pero las páginas estáticas de cuenta no recogen esa excepción; con el resultado, el
   enlace anterior queda sin valor aunque el envío falle, y como no se registra ningún enlace vigente la persona puede pedir
   otro enseguida.)* El resultado deja de ser `bool` y pasa a un enumerado (`ReenvioConfirmacionResultado`: enviado, ya
   vigente, ya confirmado, fallo, token no válido).
5. **La página sabe si hay enlace vigente.** `CorreoSinConfirmarDto` añade `EnlaceVigente`. `CorreoSinConfirmar.razor` muestra el
   texto «ya enviado» sin botón o el texto «pide el correo» con el botón «Enviar el correo de confirmación», según el caso
   (claves nuevas en lugar de `CorreoSinConfirmarExplicacion` y `CorreoSinConfirmarAyudaReenvio`).
6. **Confirmar con un botón (R5).** `ConfirmEmail.razor` en `GET` no confirma: muestra un formulario `POST` con el token
   antifalsificación (`@formname`, como `CorreoSinConfirmar.razor`) y un botón. Al enviarlo llama a `ConfirmEmailCommand`. El
   `returnUrl` sigue pasando por `DireccionLocal`. Se conserva la lectura previa de `userId`/`code` (si faltan, redirige al inicio).
7. **Un solo uso (CA8).** `ConfirmEmailHandler`, tras `ConfirmEmailAsync` correcto, renueva el sello (`UpdateSecurityStampAsync`):
   el mismo enlace da después «enlace no válido». No hay sesiones que cerrar (la cuenta estaba pendiente). Borra el registro de
   `EnlaceConfirmacionVigente`.
8. **Sin cambios en `LoginHandler`**: el orden de los mensajes de acceso ya cumple RN2 y RN3 y no se toca.

## Risks / Trade-offs

- **Enlaces ya enviados.** Al cambiar el proveedor de token, los enlaces emitidos antes del despliegue con el proveedor por
  defecto dejan de validar (otro nombre de propósito): esas cuentas piden otro desde la página de cuenta pendiente, y sin registro
  de vigencia se les ofrece enseguida. Se asume como aceptable y se deja constancia en la documentación.
- **Cuentas recién creadas por el administrador.** Su correo de invitación y el de confirmación caducan en 30 minutos por
  defecto: si la persona tarda más, tiene que entrar con la contraseña y pedir otro. Es la consecuencia directa de la decisión 1; un despliegue con otra necesidad sube
  `MinutosEnlace`.
- **Renombrado sin alias** (decisión 2): se prefiere a mantener dos claves para lo mismo; si se olvida en un entorno, el fallo
  solo es ruidoso en instalaciones sin correo real.
- **Propuesta de ADR: ninguna.** La duración es un ajuste de configuración dentro de una decisión que la historia ya fija.

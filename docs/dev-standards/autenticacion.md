# Instrucciones de autenticación

Autenticación y cuentas de usuario: ASP.NET Core Identity (cookie y páginas de cuenta), OpenIddict (servidor de
autorización y login externo), sesiones y claims, y configuración de las cuentas. Las indicaciones generales están en
[AGENTS.md](../../AGENTS.md); el resto del servidor (autorización de commands y queries, administración de usuarios y roles),
en [backend.md](backend.md); la API y el cliente, en [api-cliente.md](api-cliente.md); los textos, en
[localizacion.md](localizacion.md); el cliente Blazor, en [frontend.md](frontend.md), y los tests, en [tests.md](tests.md).

## Autenticación y sesiones

**Doble autenticación.** Están registradas la cookie (`Identity.Application`, Identity) y JWT bearer (esquema `"Bearer"`,
validado contra el discovery document OpenID Connect de esta misma app); los controllers usan
`[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]`. OpenIddict admite `authorization_code`,
`client_credentials` y refresh token y, con `AddClient`, actúa como cliente OIDC para el login externo con Microsoft/Google
(según `Microsoft:Authentication:ClientId` / `Google:Authentication:ClientId`).
- Los botones de login externo salen de la lista fija `ProveedoresLoginExterno` (`Usuario/Auth/Login`), no de los esquemas
  registrados. Un proveedor nuevo se añade a esa lista con la misma clave de configuración que lo registra en `Program.cs`.
- Los esquemas JWT comparten opciones en `ConfigurarJwtBearer` (`Program.cs`): un esquema nuevo las reutiliza y solo cambia lo
  suyo (p. ej. la audiencia). Solo admite access tokens (`ValidTypes` = `at+jwt`): un ID token no autentica. `"Bearer"` no
  comprueba la audiencia y exige el scope `api` (`OnTokenValidated`); sin él, 401.
- El callback de login externo es `/callback/login/{provider}` (`AuthenticationController`). Un middleware de `Program.cs` quita el
  parámetro `iss` solo en `/callback/login/google` (corrección para Google). Si el proveedor no entrega identidad, vuelve al
  login con el error (`/Account/ExternalLogin?RemoteError=...`), sin excepción.

**Correo verificado del proveedor externo.** El email de una identidad externa solo sirve para vincularla a una cuenta
(`ExternalLoginSignInHandler`) o crear una (`CompleteExternalRegistrationCommand`) si el proveedor lo ha verificado
(`ProveedoresLoginExterno.CorreoVerificado`): Google con `email_verified = true` y Microsoft solo con `xms_edov = true` (claim
opcional que hay que activar en el registro de Entra ID; sin él, Microsoft nunca vincula ni da de alta por email).
`AuthenticationController` copia a la cookie externa solo el claim de cada proveedor. Un proveedor nuevo declara su claim en la
lista. Los tokens del proveedor se guardan sin cifrar en `AspNetUserTokens`; un proyecto que los use SHOULD cifrarlos.

**Claims de la persona.** Además de identidad y roles, la cookie (y WebAssembly) y el access token llevan datos de la persona que
reúne `ClaimsUsuario` (`IrregularVerbsWeb/Infrastructure`) de dos orígenes:
- los **guardados en la cuenta** (`AspNetUserClaims`, `UserManager.AddClaimAsync`/`RemoveClaimAsync`);
- los **calculados** por `IProveedorClaimsUsuario` (`IrregularVerbs.Application/Interfaces`, 0..n implementaciones scoped),
  normalmente desde relaciones de `Usuario` en el dominio.

Se obtienen de nuevo al iniciar sesión, al renovar el token (`Exchange` reconstruye la identidad y solo conserva los claims
`oi_*`) y en la revalidación de la cookie (`CustomClaimsPrincipalFactory`). No van en el ID token ni en `/connect/userinfo` ni en
`client_credentials`. `ClaimsUsuario` descarta los claims de tipo reservado (`sub`, `name`, `preferred_username`, `email`,
`email_verified`, `role`, `amr`, los de `ClaimTypes` de Identity, el sello de seguridad y los de prefijo `oi_`) y deja un aviso en
el log: los roles salen solo de la asignación de roles de la cuenta.
- Un claim puede estar desactualizado hasta la siguiente revalidación (1 minuto) o la caducidad del access token: una regla
  relativa a un recurso concreto MUST resolverse en el handler leyendo el dato con `ICurrentUser.ObtenerClaim`/`ObtenerClaims` y
  filtrando con él (un registro ajeno es inexistente, `<Entidad>NoEncontrada`); si necesita el valor al instante, lo consulta en
  el dominio. Los claims deben ser pocos y pequeños (identificadores): viajan en la cookie y en cada token.
- No hay catálogo de claims ni pantalla para gestionarlos: cada proyecto decide cuáles usa.

**Revocación de sesiones.** Bloquear una cuenta, exigir el cambio de contraseña, restablecerla, cambiarle los roles (solo si cambia alguno), cambiarle el correo (el Administrador, solo si cambia) y todo lo que renueva el sello de
seguridad (cambio de contraseña, 2FA, quitar un login externo...) cierra sus sesiones:
- **Cuenta inactiva** (`Usuario.Activa = false`, ver "Cuenta inactiva y orden de los mensajes de acceso"): mismo efecto que un
  bloqueo, pero sin renovar el sello; la rechaza `SignInManagerPlataforma`, de modo que la cookie cae en la siguiente
  revalidación y los refresh tokens al instante (`Exchange` usa `CanSignInAsync`).
- **Refresh tokens y códigos de autorización: al instante.** `ConstruirIdentidadAsync` (`AuthorizationController`) guarda el sello
  solo en el código y el refresh token (nunca en access ni ID tokens). `Exchange` rechaza con `invalid_grant` un código o refresh
  token con sello distinto (o sin él), o de una cuenta que no puede iniciar sesión o está bloqueada, también por intentos fallidos.
- **Cookie y circuito de Blazor Server: como mucho en 1 minuto** (`IdentityRevalidatingAuthenticationStateProvider.Intervalo`,
  también usado por `SecurityStampValidatorOptions` en `Program.cs`). Cada revalidación consulta la BD.
- **Access tokens ya emitidos: hasta que caducan** (JWT validados sin consultar la BD).

Restablecer la contraseña también **levanta el bloqueo temporal** de la cuenta y reinicia su recuento de intentos,
para que la persona entre enseguida con la nueva: lo hacen el Administrador (`RestablecerPasswordUsuarioCommand`) y el enlace de
recuperación (`ResetPasswordCommand`, solo si la contraseña nueva se acepta). Todos usan `LevantarBloqueo.AplicarAsync`
(`IrregularVerbs.Application/Usuario`), igual que `DesbloquearUsuarioCommand`.

**Páginas con sesión sin caché.** `UseSinCachePaginasAutenticadas` (`IrregularVerbsWeb/Infrastructure`, justo después de
`UseAuthentication`) añade `Cache-Control: no-store` a las respuestas HTML de una persona con sesión, para que tras cerrar la
sesión el botón Atrás no muestre una pantalla protegida desde la caché del navegador. No afecta a las anónimas, a la API ni a
los recursos estáticos (no son HTML).

Vincular un proveedor externo (`LinkExternalLoginCallbackCommand`) cierra solo la cookie externa (`IdentityConstants.ExternalScheme`):
la sesión de la aplicación sigue abierta.

## OpenIddict

**Clientes de OpenIddict.** `OpenIddctWorker` crea al arrancar, si no existe, el scope `api` (recurso `resource_server`), y crea o
actualiza dos clientes públicos con consentimiento implícito, `authorization_code` + PKCE y refresh token:

| ClientId | Uso | URI de redirección | Scopes |
|---|---|---|---|
| `irregularverbs-wasm` | Cliente Blazor (WebAssembly) con tokens | `{ClientBaseURL}/authentication/login-callback` (logout: `/authentication/logout-callback`) | `email`, `profile`, `roles`, `api` |
| `irregularverbs` | Pruebas interactivas (Swagger, Postman) | `{BaseURL}/swagger/oauth2-redirect.html`, `https://oauth.pstmn.io/v1/callback` | `email`, `profile`, `roles`, `api` |

`{BaseURL}` es `Server:BaseURL`; `{ClientBaseURL}`, `Server:ClientBaseURL` (un cliente WebAssembly con tokens desplegado aparte),
que sin valor es `Server:BaseURL` (`UrlsServidor.Cliente`). Cada cliente del seed se actualiza en cada arranque con su definición
actual (`CrearOActualizarClienteAsync`); los que no son del seed no se consultan ni modifican.

Inicialmente no hay clientes de servicio (`client_credentials`). `OpenIddctWorker` incluye uno comentado,
`EjemploAplicacionCliente` (confidencial, con permiso para el `endpoint` de token y el scope `api`), que se crea solo si existen
`EjemploAplicacionCliente:ClientId` y `:ClientSecret` (User Secrets o variables de entorno, nunca `appsettings*.json`). Un cliente
de servicio real se añade a partir de él, con su propia sección de configuración.

**Scopes.** Llamar a `/api/*` con Bearer exige el scope `api`: el cliente Blazor lo tiene permitido y MUST pedirlo, igual que
cualquier cliente de servicio. Todas las acciones exigen `api`.

**PKCE.** El servidor no lo exige a todos los clientes (`RequireProofKeyForCodeExchange` no está activado), para mantener la
compatibilidad con clientes externos sin PKCE. Cada cliente SHOULD exigirlo con `Requirements.Features.ProofKeyForCodeExchange`
en su alta, como los del seed, y un cliente público nuevo SHOULD llevarlo siempre. Si todos lo admiten, se puede activar
`RequireProofKeyForCodeExchange` globalmente.

**Consentimiento OAuth.** `AuthorizationController.Authorize` respeta el `ConsentType` de cada cliente. Los implícitos (los del
seed) no ven pantalla; uno con `ConsentType.Explicit` o `Systematic` pasa por `/Account/Consentimiento`
(`Components/Account/Pages/Consentimiento.razor`, estática y con `AuthLayout`).
- El controller redirige con un token cifrado de 10 minutos (`TokenConsentimientoOAuth`, como `TokenCuenta`) con cliente, cuenta,
  scopes y parámetros; la página lo lee con `ObtenerConsentimientoOAuthQuery` y muestra los permisos traducidos (claves
  `Consentimiento*` y `Scope*` de `Textos`; un scope nuevo necesita su clave `Scope<Nombre>` y su rama en `DescripcionScope`).
- El formulario reenvía a `/connect/authorize` con la decisión (`consentimiento = permitir/denegar`) y un token antifalsificación
  comprobado a mano (el endpoint ignora el antiforgery global, porque OpenIddict recibe `POST` de otros orígenes).
- Al permitir, se guarda una autorización permanente (persona + cliente + scopes) y no se vuelve a preguntar salvo scopes nuevos
  (`prompt=consent` la fuerza; `Systematic` pregunta siempre). Denegar devuelve `access_denied`; `prompt=none` sin consentimiento,
  `consent_required`.
- La página no se puede enmarcar (`X-Frame-Options: DENY`, `frame-ancestors 'none'`) ni guardar en caché.

## Cuentas de usuario

**Configuración de la autenticación.** La sección `Autenticacion` (`AutenticacionSettings`) decide:
- `ConfirmarEmail:RequiereConfirmarEmail`: exige confirmar el email para iniciar sesión (solo con usuarios locales). Si se exige
  y no hay proveedor de correo real (`INoOpEmailSender`), la app **no arranca**. `ConfirmarEmail:MinutosEnlace`: minutos que vale
  el enlace de confirmación (30 por defecto; el arranque falla si es 0 o menos).
- `LocalUsers`: si existen usuarios locales. Sin ellos solo se entra con proveedores externos y la app **no arranca** si no hay
  ninguno configurado.
- `UserRegistration`: si las personas pueden darse de alta por sí mismas. Por defecto `false`
  ([ADR-T-0004](adr-tecnico.md#adr-t-0004-alta-de-cuentas-sin-autorregistro-con-la-autenticación-existente)): las cuentas las crea
  el Administrador. La factoría de integración lo fuerza a `true` para probar el registro (ver [tests.md](tests.md)).
- `Bloqueo:IntentosMaximos` y `Bloqueo:MinutosBloqueo`: bloqueo temporal por intentos fallidos (5 y 15 por defecto). El intento
  que lo activa muestra el acceso no válido, como cualquier contraseña incorrecta; el mensaje de bloqueo solo se ve con la
  contraseña correcta. Lo levantan el paso del tiempo, el desbloqueo del Administrador o una contraseña nueva.
  Todo flujo nuevo que fije la contraseña de otra persona o reactive su cuenta MUST llamar a
  `LevantarBloqueo.AplicarAsync` tras el cambio.
- `RecuperacionPassword:MinutosEnlace`: minutos que vale el enlace de recuperación de contraseña (30 por defecto; el arranque
  falla si es 0 o menos). Solo afecta a ese enlace: el de confirmación tiene la suya (`ConfirmarEmail:MinutosEnlace`) y el de cambio de correo sigue con la
  duración de Identity.

"Hay proveedor de correo real" significa que el `IEmailSender<Usuario>` registrado no es `INoOpEmailSender` (mismo criterio que la
comprobación de arranque). Las páginas de Identity son estáticas en el servidor, así que lo comprueban inyectando ese servicio y
`IOptions<AutenticacionSettings>`, sin pasar por la API. Sin proveedor real, "Iniciar sesión" no ofrece "¿Has olvidado tu
contraseña?". «Mi cuenta» ya no ofrece cambiar el correo (ver "Mi cuenta").

**Cuenta inactiva y orden de los mensajes de acceso.** ([ADR-T-0005](adr-tecnico.md#adr-t-0005-estado-de-la-cuenta-activainactiva-separado-del-bloqueo-de-identity))
`Usuario.Activa` (por defecto `true`) es el estado «inactiva», distinto del bloqueo de Identity (`LockoutEnd`); se cambia con
`Usuario.Desactivar`/`Reactivar`. `SignInManagerPlataforma`
(`AddSignInManager<T>` en `Program.cs`) rechaza las cuentas inactivas en `CanSignInAsync` (login y refresh tokens) y en
`ValidateSecurityStampAsync` (revalidación de la cookie, también la de «recordarme»); el circuito de Blazor Server lo comprueba en
`IdentityRevalidatingAuthenticationStateProvider`. `LoginHandler` aplica este orden:
- El correo se recorta (sin espacios al principio ni al final) y se compara sin distinguir mayúsculas.
- Con la contraseña **incorrecta**, o sin cuenta, siempre el acceso no válido, sin detallar el estado de la cuenta. El intento
  cuenta para el bloqueo salvo que la cuenta ya esté bloqueada, y el que lo activa también muestra el acceso no válido.
- Con la contraseña **correcta** y varias situaciones a la vez, solo la primera: 1) inactiva (`LoginResult.CuentaInactiva`, mensaje
  `LoginCuentaInactiva`), 2) correo sin confirmar (solo si `ExigeConfirmarEmail`), 3) bloqueo temporal; después, el cambio
  obligatorio de contraseña y, si no, la sesión (o 2FA). Una situación nueva que impida entrar MUST respetar esta regla y su lugar
  en la lista.

**Cambio obligatorio de contraseña.** `Usuario.DebeCambiarPassword` marca las cuentas que deben cambiarla; lo ponen la
alta por invitación, el restablecimiento y la orden del Administrador, y solo se quita cambiando la contraseña.
- Con la contraseña correcta, `LoginHandler` no inicia la sesión: devuelve un `TokenCambioPassword` (30 minutos) y `Login.razor`
  lleva a `/Account/CambioPasswordObligatorio?t=...`. Hasta cambiarla no hay sesión, así que ninguna pantalla protegida se
  puede usar (pide iniciar sesión) y al volver a entrar con contraseña se vuelve a pedir el cambio. Con Google no se pide.
- Las reglas de la contraseña nueva son comportamiento: spec `cambio-obligatorio-de-contrasena` de `openspec/specs/`.
- `CambiarPasswordObligatorioHandler` y `ValidarTokenCambioPasswordQuery` tratan como token no válido una cuenta sin la marca o
  que ya no puede entrar (inactiva, sin confirmar si se exige, o bloqueada), antes de tocar la contraseña
  (`CambioPasswordObligatorio.PuedeCambiarAsync`). La página muestra «enlace no válido» y vuelve al inicio de sesión, que da el
  mensaje que corresponde por el orden de "Cuenta inactiva y orden de los mensajes de acceso".
- Al cambiarla, `ResetPasswordAsync` renueva el sello de seguridad: se cierran las demás sesiones según "Revocación de
  sesiones" (refresh tokens al instante, cookies en ≤ 1 minuto).

**Recuperación de la contraseña olvidada.** `ForgotPassword` y `ResetPassword` (páginas estáticas de Identity, con
`ForgotPasswordCommand` y `ResetPasswordCommand`; sin `/api/*`).
- **Duración.** El token del enlace lo genera `ProveedorTokenRecuperacionPassword` (`IrregularVerbsWeb/Infrastructure`, asignado a
  `Tokens.PasswordResetTokenProvider`): una sola vez, caduca a los `MinutosEnlace` y usa el `TimeProvider` de la app, que el
  proveedor de Identity no admite. Deja de valer al cambiar el sello de seguridad (usarlo, restablecer el Administrador, cambio
  obligatorio de contraseña o cambio de correo).
- Los tokens con duración propia (recuperación de contraseña y confirmación del correo) heredan de `ProveedorTokenConDuracion`
  (`IrregularVerbsWeb/Infrastructure`); uno nuevo hereda de ella, se registra con `AddTokenProvider` y se asigna en
  `Tokens.<Uso>TokenProvider`. El de confirmación es `ProveedorTokenConfirmacionCorreo`.
- **Enlace vigente.** Tras enviar el correo, `ForgotPasswordHandler` guarda en `AspNetUserTokens` (`EnlaceRecuperacionVigente`) la
  fecha del envío y el sello. Mientras no haya caducado y el sello sea el mismo, no se envía otro y la página avisa (revela que
  el correo tiene cuenta: excepción aceptada). `ResetPasswordHandler` borra el registro al fijar la contraseña. Sin
  cuenta o con la cuenta pendiente de confirmar no se envía ni se registra nada y el mensaje es el mismo.
- Todo envío de un enlace de confirmación del correo MUST registrar `EnlaceConfirmacionVigente` **después** de enviar (así un
  fallo no deja vigente un enlace que nadie recibió). Hoy lo hacen `CorreoCuenta.EnviarConfirmacionAsync`, `RegisterUserCommand`
  y `ReenviarConfirmacionCorreoCommand`; un envío nuevo los imita.
- **Dirección del enlace.** Se construye con `IDireccionPublica` (`Server:BaseURL`), no con el host de la petición
  ([ADR-T-0006](adr-tecnico.md#adr-t-0006-los-enlaces-de-los-correos-se-construyen-con-serverbaseurl-no-con-el-host-de-la-petición)).
- **Enlace no válido.** `ResetPasswordHandler` comprueba el token antes de cambiar nada; un enlace usado, caducado o invalidado,
  una cuenta inexistente o un `code` ausente o mal formado llevan a `InvalidPasswordReset` sin distinguirse.
- **Al fijar la contraseña** se quita `DebeCambiarPassword`, se levanta el bloqueo y se cierran las demás sesiones (ver
  "Revocación de sesiones"); `Activa` no cambia, así que una cuenta inactiva sigue sin poder entrar.

**Mi cuenta.** `/Account/Manage` y `Manage/ChangePassword.razor` solo ofrecen cambiar la contraseña: `ChangePasswordHandler`
quita la marca `DebeCambiarPassword` y refresca la cookie de la sesión actual (`RefreshSignInAsync`); el sello renovado cierra
las demás sesiones según "Revocación de sesiones". La plataforma no guarda el teléfono ni ofrece 2FA, cambio de correo ni
descarga o borrado de datos de la cuenta. `LoginWith2fa`, `LoginWithRecoveryCode` y `Manage/ExternalLogins` se conservan sin
enlazar: `DisponibilidadPaginasCuenta` responde 404 en las de `PaginasPendientesDeAccesoExterno`. Qué ve la persona en «Mi
cuenta» es comportamiento: spec `mi-cuenta` de `openspec/specs/`.

**Disponibilidad de las páginas de cuenta.** `DisponibilidadPaginasCuenta` (`Components/Account`), un middleware previo a la
autenticación, redirige al login o responde 404 en las páginas que no tienen sentido con la configuración; sin proveedor de correo
real, también redirige las de recuperación de contraseña. Las páginas de «Mi cuenta» que solo sirven a usuarios locales
(contraseña) responden 404 sin ellos. Una página de cuenta nueva que solo sirva a usuarios locales, al
registro o que necesite enviar correo MUST añadirse a sus listas. Los commands (`LoginCommand`, `RegisterUserCommand`,
`CompleteExternalRegistrationCommand`) comprueban la configuración también. Al entrar con un proveedor externo no vinculado, si
existe una cuenta con el email del proveedor se vincula (`ExternalLoginSignInHandler`).

**Redirecciones de las páginas de cuenta.** Las direcciones de vuelta (`ReturnUrl`) solo pueden ser del propio sitio
(`DireccionLocal`, `Components/Account`): resuelta contra la dirección base, MUST tener el mismo esquema, host y puerto y quedar
dentro del `PathBase`; si no, se va al inicio, sin error. La usan `IdentityRedirectManager.RedirectTo`, el cierre de sesión
(`/Account/Logout`) y `ConfirmEmail`. Todo enlace de confirmación del correo lleva `returnUrl` (la del registro o, si no hay, `/`,
también en `ReenviarConfirmacionCorreoCommand` y `SendEmailVerificationCommand`). No se usa
`Uri.IsWellFormedUriString(..., UriKind.Relative)`: da por relativa `//otro.com`. Las aplicaciones cliente vuelven por
`/connect/authorize` (local), así que sus URI MUST NOT admitirse como `ReturnUrl`. Una página de cuenta nueva que redirija a una
dirección recibida MUST pasar por `DireccionLocal`.

Una página estática a la que se llega por un enlace de un correo y que cambia algo (p. ej. `ConfirmEmail`) MUST NOT hacerlo con
la petición `GET`: la página muestra un formulario `POST` con el token antifalsificación y es el `POST` el que actúa.

**Restricción del nombre de usuario.** El nombre de usuario es el correo y solo admite letras sin acentos, dígitos y `- . _ @ +`
(`IrregularVerbs.Shared.NombreUsuario`, los de Identity por defecto, fijados en `AllowedUserNameCharacters`). El registro
(`RegisterInputModel`, `RegisterUserCommand`), el alta con proveedor externo (`CompleteExternalRegistrationCommand`) y el alta del
Administrador (`CrearUsuarioRequest`, `CrearUsuarioCommand`, clave `UsuarioEmailConAcentos`) lo comprueban antes de llegar a
Identity: el DTO con `[RegularExpression(NombreUsuario.Patron)]` y el command con `NombreUsuario.CaracteresValidos`. Una página o
un command nuevo que cree cuentas MUST hacer lo mismo.

Si el email está confirmado es un asunto exclusivo de la autenticación: el resto de la aplicación MUST NOT comprobar
`EmailConfirmed`.

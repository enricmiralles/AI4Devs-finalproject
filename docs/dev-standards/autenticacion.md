# Instrucciones de autenticación

Instrucciones sobre la autenticación y las cuentas de usuario: ASP.NET Core Identity (cookie y páginas de cuenta),
OpenIddict (servidor de autorización y login externo), sesiones y claims, y la configuración de las cuentas. Las
indicaciones generales están en [AGENTS.md](../../AGENTS.md); el resto del servidor (incluidas la autorización de
commands y queries, la administración de usuarios y los roles), en [backend.md](backend.md); la comunicación entre el cliente y la API, en
[api-cliente.md](api-cliente.md); los textos y el idioma, en [localizacion.md](localizacion.md); el cliente Blazor, en
[frontend.md](frontend.md), y los tests, en [tests.md](tests.md).

## Autenticación y sesiones

**Doble autenticación.** Están registradas tanto la autenticación por cookie (`Identity.Application`, ASP.NET Core
Identity) como la JWT bearer (esquema llamado literalmente `"Bearer"`, validado contra el discovery document OpenID
Connect de esta misma app); los controllers usan `[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]`.
OpenIddict está configurado para los flujos `authorization_code` + `client_credentials` + refresh token y, mediante
`AddClient`, puede actuar como cliente OIDC para login externo con Microsoft/Google, según estén o no configurados
`Microsoft:Authentication:ClientId` / `Google:Authentication:ClientId`. Los botones de login externo (login, registro y
`/Account/Manage/ExternalLogins`) salen de la lista fija de `ProveedoresLoginExterno` (`Usuario/Auth/Login`), no de los
esquemas de autenticación registrados: cualquier esquema registrado con nombre visible (p. ej. por una librería) aparecería
como proveedor de login. Un proveedor nuevo se añade a esa lista con la misma clave de configuración que lo registra en
`Program.cs`. Los esquemas JWT bearer comparten sus opciones en `ConfigurarJwtBearer` (`Program.cs`): un esquema nuevo las
reutiliza y solo cambia lo suyo (p. ej. la validación de la audiencia). `ConfigurarJwtBearer` solo admite access tokens
(`ValidTypes` = `at+jwt`, RFC 9068): un ID token del mismo emisor, firmado con la misma clave, no autentica. El esquema
`"Bearer"` no comprueba la audiencia y exige el scope `api` (`OnTokenValidated`): un access token sin él no autentica y
la API responde 401. El callback de login externo es
`/callback/login/{provider}` (`AuthenticationController`); un middleware de `Program.cs` quita el parámetro `iss` de la
consulta solo en `/callback/login/google`, antes de que lo procese el cliente de OpenIddict (corrección para el login con
Google). Si el proveedor no entrega una identidad autenticada, el callback vuelve al inicio de sesión con el error (por
`/Account/ExternalLogin?RemoteError=...`), sin lanzar una excepción.

**Correo verificado del proveedor externo.** El email de una identidad externa solo sirve para vincularla a una cuenta
existente (`ExternalLoginSignInHandler`) o para crear una (`CompleteExternalRegistrationCommand`) si el proveedor indica
que lo ha verificado (`ProveedoresLoginExterno.CorreoVerificado`): Google con `email_verified = true` y Microsoft solo con
`xms_edov = true`, un claim opcional que hay que activar en el registro de la aplicación de Entra ID (sin él, Microsoft
nunca vincula ni da de alta por email). Cada proveedor solo cuenta con su propio claim, que `AuthenticationController`
copia a la cookie externa. Sin esa garantía, quien registrara en el proveedor el email de otra persona entraría en su
cuenta. Un proveedor nuevo declara su claim en la lista de `ProveedoresLoginExterno`. Los tokens del proveedor se
guardan sin cifrar en `AspNetUserTokens` de la cuenta con su email, para usarlos después en nombre de la persona (Microsoft
Graph, Google Workspace); un proyecto que los use SHOULD cifrarlos.

**Claims de la persona.** Además de los claims de identidad y los roles, la cookie (y por tanto WebAssembly) y el access
token llevan los datos de la persona de dos orígenes, que reúne `ClaimsUsuario` (`IrregularVerbsWeb/Infrastructure`):
- los **guardados en la cuenta**: tabla estándar `AspNetUserClaims` (`UserManager.AddClaimAsync`/`RemoveClaimAsync`);
- los **calculados** por el punto de extensión `IProveedorClaimsUsuario` (`IrregularVerbs.Application/Interfaces`, 0..n
  implementaciones scoped registradas en DI), normalmente a partir de relaciones de `Usuario` en el dominio.

Se obtienen de nuevo al iniciar sesión, al renovar el token (`Exchange` reconstruye la identidad desde cero y solo
conserva los claims privados `oi_*` de OpenIddict, así que un dato que desaparece de la cuenta o del proveedor desaparece
del token renovado) y en la revalidación periódica de la cookie (`CustomClaimsPrincipalFactory`, que no llama a la
factoría base). No van en el token de identidad ni en `/connect/userinfo`, ni se emiten en `client_credentials`.
`ClaimsUsuario` descarta, vengan del origen que vengan, los claims de tipo reservado (`sub`, `name`, `preferred_username`,
`email`, `email_verified`, `role`, `amr`, los de `ClaimTypes` que usa Identity, el sello de seguridad y los de prefijo
`oi_`) y deja un aviso en el log: los roles salen solo de la asignación de roles de la cuenta.
- Riesgos: un claim puede estar desactualizado hasta la siguiente revalidación de la cookie (1 minuto, ver "Revocación de sesiones") o la
  caducidad del access token, así que una regla relativa al recurso concreto MUST resolverse en el handler leyendo el
  dato con `ICurrentUser.ObtenerClaim`/`ObtenerClaims` y filtrando con él (un registro ajeno se trata como inexistente,
  `<Entidad>NoEncontrada`), y si necesita el valor al instante lo consulta en el dominio. Los claims deben ser pocos y
  pequeños (identificadores, no listas largas): viajan en la cookie y en cada token.
- Sin catálogo de claims, ni pantalla para gestionarlos: cada proyecto decide qué claims usa y cómo rellena la tabla.

**Revocación de sesiones.** Bloquear una cuenta, exigir el cambio de su contraseña, restablecerla y, en general, todo lo
que renueva el sello de seguridad de la cuenta (cambio de contraseña, 2FA, quitar un login externo...) cierra sus
sesiones:
- **Refresh tokens y códigos de autorización: al instante.** `ConstruirIdentidadAsync` (`AuthorizationController`) guarda
  el sello en la identidad sin destino, así que solo viaja en el código y en el refresh token, nunca en los access ni en
  los ID tokens. `Exchange` rechaza con `invalid_grant` un código o refresh token cuyo sello ya no es el de la cuenta (o
  que no lo lleva) y el de una cuenta que no puede iniciar sesión o está bloqueada, también por intentos fallidos (que no
  renuevan el sello).
- **Cookie y circuito de Blazor Server: en la siguiente revalidación, como mucho 1 minuto.** El intervalo es
  `IdentityRevalidatingAuthenticationStateProvider.Intervalo`, que usan el circuito y `SecurityStampValidatorOptions`
  (`Program.cs`). Cada revalidación consulta la cuenta en la BD.
- **Access tokens ya emitidos: hasta que caducan.** Son JWT que el esquema `Bearer` valida sin consultar la BD.

Vincular un proveedor externo (`LinkExternalLoginCallbackCommand`) cierra solo la cookie externa del proveedor
(`IdentityConstants.ExternalScheme`): la sesión de la aplicación sigue abierta.

## OpenIddict

**Clientes de OpenIddict.** `OpenIddctWorker` crea al arrancar, si no existe, el scope `api` (recurso
`resource_server`), y crea o actualiza dos clientes públicos con consentimiento implícito, `authorization_code` + PKCE y
refresh token:

| ClientId | Uso | URI de redirección | Scopes |
|---|---|---|---|
| `irregularverbs-wasm` | Cliente Blazor (WebAssembly) con tokens | `{ClientBaseURL}/authentication/login-callback` (logout: `/authentication/logout-callback`) | `email`, `profile`, `roles`, `api` |
| `irregularverbs` | Pruebas interactivas (Swagger, Postman) | `{BaseURL}/swagger/oauth2-redirect.html`, `https://oauth.pstmn.io/v1/callback` | `email`, `profile`, `roles`, `api` |

`{BaseURL}` es `Server:BaseURL` (Swagger lo sirve esta app) y `{ClientBaseURL}`, `Server:ClientBaseURL`, la dirección de
un cliente WebAssembly con tokens desplegado aparte; si no se informa (`null` en `appsettings.json`), es `Server:BaseURL`
(`UrlsServidor.Cliente`). Cada cliente del seed se crea si no existe y, si existe, se actualiza en
cada arranque con su definición actual (`CrearOActualizarClienteAsync`: URI de redirección y de logout, permisos,
requisitos, tipo y nombre visible), así que un cambio de configuración se aplica al reiniciar. Los clientes de
`OpenIddictApplications` que no son del seed no se consultan ni se modifican (ni se borran).

**Scopes.** Llamar a la API (`/api/*`) con un token Bearer exige el scope `api`, así que el cliente Blazor
(`irregularverbs-wasm`) lo tiene permitido y MUST pedirlo, igual que cualquier cliente de servicio que llame a la API. Queda
**pendiente de decidir qué scopes exigirá cada acción** (p. ej. scopes de lectura y escritura por recurso, comprobados con
una política): hoy todas exigen el mismo scope `api`.

**PKCE.** El servidor no exige PKCE a todos los clientes (`RequireProofKeyForCodeExchange` no está activado en
`Program.cs`): se deja opcional para mantener la compatibilidad con clientes externos que no lo admiten. Se recomienda
(SHOULD) que cada cliente lo exija con `Requirements.Features.ProofKeyForCodeExchange` en su alta, como hacen los dos del
seed, y un cliente público nuevo SHOULD llevarlo siempre. Si todos los clientes lo admiten, se puede activar
`RequireProofKeyForCodeExchange` para exigirlo a nivel global.

Inicialmente no hay clientes de servicio (`client_credentials`). `OpenIddctWorker` incluye uno comentado como ejemplo,
`EjemploAplicacionCliente`: cliente confidencial con permiso para el `endpoint` de token y el scope `api`, que se crea
solo si existen `EjemploAplicacionCliente:ClientId` y `EjemploAplicacionCliente:ClientSecret` (en User Secrets o
variables de entorno, nunca en `appsettings*.json`) y, como los del seed, se actualiza en cada arranque. Un cliente de servicio real se añade a partir de él, con su propia
sección de configuración.

**Consentimiento OAuth.** `AuthorizationController.Authorize` respeta el `ConsentType` de cada cliente de OpenIddict. Los
implícitos (`irregularverbs`, `irregularverbs-wasm`, los del seed) no ven ninguna pantalla; un cliente dado de alta con
`ConsentType.Explicit` (o `Systematic`) pasa por la página de cuenta `/Account/Consentimiento`
(`Components/Account/Pages/Consentimiento.razor`, estática y con `AuthLayout`, como el login). Hoy ningún cliente del
seed lo es: se activa al dar de alta uno así.
- El controller redirige a la página con un token cifrado de 10 minutos (`TokenConsentimientoOAuth`,
  `IrregularVerbs.Application/Usuario/Auth/Consentimiento`, como `TokenCuenta`) con el cliente, la cuenta, los scopes y los
  parámetros de la autorización; la página lo lee con `ObtenerConsentimientoOAuthQuery` y muestra los permisos traducidos
  (claves `Consentimiento*` y `Scope*` de `Textos`; un scope nuevo necesita su clave `Scope<Nombre>` y su rama en
  `DescripcionScope` de la página).
- Su formulario reenvía la petición a `/connect/authorize` con la decisión (`consentimiento = permitir/denegar`) y un
  token antifalsificación que se comprueba a mano (el endpoint ignora el antiforgery global, porque OpenIddict recibe
  `POST` de otros orígenes).
- Al permitir, se guarda una autorización permanente de OpenIddict (persona + cliente + scopes) y no se vuelve a preguntar
  mientras no se pidan scopes nuevos (`prompt=consent` fuerza la pregunta; `Systematic` pregunta siempre). Denegar devuelve
  `access_denied` y `prompt=none` sin consentimiento, `consent_required`.
- La página no se puede enmarcar (`X-Frame-Options: DENY`, `frame-ancestors 'none'`) ni guardar en caché.

## Cuentas de usuario

**Configuración de la autenticación.** La sección `Autenticacion` (`AutenticacionSettings`) decide:
- `RequiereConfirmarEmail`: si se exige confirmar el email para iniciar sesión (solo con usuarios locales). Si se exige y
  el emisor de correos de cuenta es el que no envía nada (`INoOpEmailSender`, sin proveedor de correo real), la app
  **no arranca**.
- `LocalUsers`: si existen usuarios locales (usuario y contraseña). Sin ellos solo se entra con proveedores externos y la
  app **no arranca** si no hay ninguno configurado.
- `UserRegistration`: si las personas pueden darse de alta por sí mismas (con contraseña o con un proveedor externo). Por
  defecto es `false` ([ADR-T-0003](adr-tecnico.md#adr-t-0003-alta-de-cuentas-sin-autorregistro-con-la-autenticación-existente)):
  no hay autorregistro y las cuentas las crea quien tiene permiso para ello (hoy el Administrador). La factoría de los tests
  de integración lo fuerza a `true` para poder probar el registro (ver "Tests de integración" en [tests.md](tests.md)).
- `Bloqueo:IntentosMaximos` y `Bloqueo:MinutosBloqueo`: bloqueo temporal por intentos fallidos.

El proveedor de correo (`EmailProvider:Provider`) también condiciona las páginas de cuenta: "hay proveedor de correo
real" significa que el `IEmailSender<Usuario>` registrado no es `INoOpEmailSender` (el mismo criterio que la comprobación
de arranque, que respeta las sustituciones de los tests). Las páginas de Identity son de render estático en el servidor,
así que lo comprueban inyectando ese servicio y `IOptions<AutenticacionSettings>`, sin pasar por la API. Sin proveedor
real, "Iniciar sesión" no ofrece "¿Has olvidado tu contraseña?" y `Manage/Email` no ofrece cambiar el correo (el enlace
no llegaría); el botón "Enviar correo de verificación" solo aparece con proveedor real y `ExigeConfirmarEmail`. Los
manejadores de `Manage/Email` repiten la comprobación, porque el formulario se puede enviar sin verlo.

**Doble factor (2FA).** Las páginas de Identity de `/Account/Manage` permiten activar una app de autenticación (TOTP),
generar códigos de recuperación y desactivarla. `EnableAuthenticator.razor` muestra la clave y un código QR del URI
`otpauth://`, generado en el servidor como SVG con `Net.Codecrete.QrCodeGenerator` (sin JS).

Las páginas de cuenta que dejan de tener sentido con esa configuración las filtra `DisponibilidadPaginasCuenta`
(`Components/Account`), un middleware que va antes de la autenticación: redirige al login o responde 404. Sin proveedor de
correo real, también redirige al login las páginas de recuperación de la contraseña. Una página de cuenta nueva que solo
sirva a usuarios locales, al registro o que necesite enviar un correo MUST añadirse a sus listas. Los commands afectados
(`LoginCommand`, `RegisterUserCommand`, `CompleteExternalRegistrationCommand`) comprueban la configuración también, como
defensa adicional. Al entrar con un proveedor externo no vinculado, si existe una cuenta con el email del proveedor se
vincula automáticamente (`ExternalLoginSignInHandler`).

**Redirecciones de las páginas de cuenta.** Las direcciones de vuelta (`ReturnUrl`) solo pueden ser del propio sitio
(`DireccionLocal`, `Components/Account`): resuelta contra la dirección base, la dirección MUST tener el mismo esquema,
host y puerto y quedar dentro del `PathBase`. Si no, se va a la página de inicio, sin error. La usan
`IdentityRedirectManager.RedirectTo` (login, 2FA, código de recuperación, registro, login externo, cambio de contraseña
obligatorio), el cierre de sesión (`/Account/Logout`) y la confirmación del correo (`ConfirmEmail`, que ofrece
"Continuar" hacia la `returnUrl` del enlace). Todo enlace de confirmación del correo lleva `returnUrl`: la del registro
(`RegisterUserCommand`) o, si no hay, `/` (también en el reenvío, `ReenviarConfirmacionCorreoCommand`, y en
`SendEmailVerificationCommand`). No se usa `Uri.IsWellFormedUriString(..., UriKind.Relative)`: da por
relativa `//otro.com`, que el navegador abre en otro dominio. Las aplicaciones cliente vuelven a través de
`/connect/authorize` (local) y OpenIddict las redirige a su URI registrada, así que esas URI MUST NOT admitirse como
`ReturnUrl`. Una página de cuenta nueva que redirija a una dirección recibida MUST pasar por `DireccionLocal`.

**Restricción del nombre de usuario.** El nombre de usuario es el correo y solo admite letras sin acentos, dígitos y
`- . _ @ +` (`IrregularVerbs.Shared.NombreUsuario`, los mismos caracteres que Identity por defecto, fijados en
`AllowedUserNameCharacters`). El registro (`RegisterInputModel`, `RegisterUserCommand`), el alta con proveedor externo
(`CompleteExternalRegistrationCommand`) y el alta del Administrador (`CrearUsuarioRequest`, `CrearUsuarioCommand`, clave
`UsuarioEmailConAcentos`) lo comprueban antes de llegar a Identity, con un mensaje propio: el DTO con
`[RegularExpression(NombreUsuario.Patron)]` y el command con `NombreUsuario.CaracteresValidos`. Una página o un command
nuevo que cree cuentas MUST hacer lo mismo.

Si el email está confirmado o no es un asunto exclusivo de la autenticación: el resto de la aplicación (roles,
administración de usuarios y cualquier módulo futuro) MUST NOT comprobar `EmailConfirmed`.

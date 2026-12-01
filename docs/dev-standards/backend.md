# Instrucciones de backend

Instrucciones para trabajar en el servidor: `IrregularVerbs.Domain`, `IrregularVerbs.Application`, `IrregularVerbs.Infrastructure`,
`IrregularVerbs.DTO`, `IrregularVerbs.Shared` y el host `IrregularVerbsWeb` (controllers, Identity, OpenIddict,
configuración). Las indicaciones generales (comandos, estructura y capas) están en [AGENTS.md](../../AGENTS.md); el cliente
Blazor, en [frontend.md](frontend.md), y los tests, en [tests.md](tests.md).

## EF Core
Hay **dos contextos** independientes, cada uno con su cadena de conexión y sus migraciones (hay que indicar siempre `--context`):

| Contexto | Contenido | Connection string | Migraciones |
|---|---|---|---|
| `DbContext` | Identity, OpenIddict, dominio (`Usuario`, `Cliente`, `Tarea`) | `DefaultConnection` | `Persistence/DBContext/Migrations` |
| `LogDbContext` | `MensajeLog`, `EstadisticaUso`, `LogPerformanceEntity` | `LogConnection` (si no existe, usa `DefaultConnection`) | `Persistence/LogDBContext/Migrations` |

`LogConnection` puede apuntar a la misma base de datos que `DefaultConnection` o a otra. Cada contexto tiene su propia tabla de
historial de migraciones (`__EFMigrationsHistory` y `__EFMigrationsHistory_Log`), así que pueden convivir en la misma BD.

Crear migraciones de EF Core (PostgreSQL) — ejecutar desde `src/` (`--output-dir` con `/`, que funciona en Windows y en
Linux; con `\` en Linux se crearía una carpeta con ese nombre literal):
```powershell
dotnet ef migrations add "<Name>" --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --output-dir Persistence/DBContext/Migrations --context DbContext
dotnet ef migrations add "<Name>" --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --output-dir Persistence/LogDBContext/Migrations --context LogDbContext
```

Aplicar migraciones de EF Core (PostgreSQL) — ejecutar desde `src/`:
```powershell
dotnet ef database update --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context DbContext
dotnet ef database update --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context LogDbContext
```

Borrar la última migración de EF Core (PostgreSQL) — ejecutar desde `src/`:
```powershell
dotnet ef migrations remove --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context DbContext
dotnet ef migrations remove --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context LogDbContext
```



**Proveedor (PostgreSQL).** Ambos contextos usan Npgsql (`UseNpgsql`), configurado en un único sitio,
`ConfiguracionPostgreSql.UsarPostgreSql` (`IrregularVerbs.Infrastructure/Persistence`), que usan el registro en DI y las
factorías de diseño. Se necesita PostgreSQL con la extensión pgvector (imagen `pgvector/pgvector`, PostgreSQL 19, ver
"Entorno Docker" en `AGENTS.md`). Las tablas van en el esquema `public` y los nombres de tablas y columnas se conservan
tal cual (EF los entrecomilla: en SQL a mano hay que escribirlos entre comillas dobles, p. ej. `"Usuarios"`).
- **pgvector.** Los dos modelos declaran la extensión `vector` (`HasPostgresExtension`, `CREATE EXTENSION IF NOT EXISTS`) y
  Npgsql tiene activado el tipo (`UseVector`, paquete `Pgvector.EntityFrameworkCore`): una propiedad `Pgvector.Vector`
  se mapea a `vector(n)` con `HasColumnType("vector(<dimensiones>)")`.
- **Fechas.** Npgsql guarda `DateTime` como `timestamp with time zone` y solo admite fechas UTC. Las fechas locales del
  dominio y de los logs (`Usuario.CreationDate` y todas las de `LogDbContext`, que se toman con `DateTime.Now` o
  `TimeProvider.GetLocalNow()`) se guardan en `timestamp without time zone` con `ConversorFechaSinZona`, que las guarda tal
  cual (como el `datetime` de SQL Server). Una fecha nueva MUST decidir una de las dos opciones: UTC
  (`timestamp with time zone`, por defecto) o local (`ConfiguracionPostgreSql.TipoFechaSinZona` + `ConversorFechaSinZona`).
- **Errores de la BD.** Se reconocen por el `SqlState` de `PostgresException` (`PostgresErrorCodes`), nunca por el texto
  del mensaje (p. ej. `ForeignKeyViolation` en `RepositoryTarea`).

**Collation y búsquedas por texto.** Las columnas de texto no declaran collation: usan la de la base de datos, la que
crea la imagen por defecto (`en_US.utf8`, proveedor libc). Es determinista, así que las comparaciones y los índices únicos
distinguen mayúsculas, acentos y la ñ (`'José' <> 'jose'`, `'JOSE' <> 'jose'`). Reglas:
- Una búsqueda por texto que no deba distinguir mayúsculas (email, nombre de usuario, nombre...) MUST aplicar `lower()` a
  ambos lados (`u.UserName.ToLower() == userName.ToLower()` en LINQ, que Npgsql traduce a `lower()`) o usar `ILIKE`
  (`EF.Functions.ILike(c.Nombre, $"%{texto}%")`) para búsquedas parciales. Ejemplo: `RepositoryUsuario.Get`.
- Identity no lo necesita: busca por sus columnas normalizadas (`NormalizedEmail`, `NormalizedUserName`, en mayúsculas),
  así que el login y la unicidad del email no distinguen mayúsculas.
- Los acentos sí se distinguen. En los emails no hay ambigüedad, porque el nombre de usuario (el email) no admite acentos
  (ver "Restricción del nombre de usuario").
- Si una búsqueda con `lower()` se hace sobre una tabla grande, se añade un índice de expresión en la migración
  (`CREATE INDEX ... ON "Tabla" (lower("Columna"))`), porque el índice normal de la columna no sirve.

**Migraciones.** Cada contexto tiene una única migración `EstructuraInicial`: la de `DbContext` crea solo
las tablas de Identity, OpenIddict (`OpenIddictApplications`, `OpenIddictAuthorizations`, `OpenIddictScopes`,
`OpenIddictTokens`), `Usuarios` y las de demostración `Clientes` y `Tareas`. Sin ella la app arranca, pero falla con `relation "OpenIddictScopes" does not exist`
al hacer el seed de OpenIddict. **Las BD de desarrollo creadas antes de esta migración hay que recrearlas** (borrar la BD
local, o `docker compose down` y `docker volume rm irregularverbs-postgresql-pgdata`). Las migraciones de la época de SQL Server se
eliminaron al pasar a PostgreSQL: una BD de SQL Server no se migra, se crea de nuevo.

Normalmente `dotnet ef database update` no hace falta: `DatabaseInitializer` aplica las migraciones pendientes de ambos contextos
(primero `DbContext`, después `LogDbContext`) y hace el seed de los datos automáticamente al arrancar la app (ver `Program.cs` → `InitializeDatabasesAsync`).

## Arquitectura del servidor

**CQRS con MediatR.** Cada caso de uso es un par `IRequest`/`IRequestHandler` de MediatR (ver
`IrregularVerbs.Application/AdministracionUsuarios/Commands`, `AdministracionUsuarios/Queries`, `Usuario/Auth/*`). Normalmente el command/query vive en
el mismo fichero que su handler. Las páginas Blazor y los controllers no acceden directamente a `DbContext` ni a
`UserManager`: solo inyectan `IMediator` (el constructor de los controllers `/api/*` pide únicamente `IMediator`; ver "Errores entre la
API y el cliente"). La única excepción es `AuthorizationController` (los endpoints propios de
OpenIddict authorize/token/userinfo), que es infraestructura de protocolo y usa `UserManager`/`SignInManager`
directamente, igual que todos los ejemplos oficiales de OpenIddict.

**Pipeline behaviours** (registrados en `IrregularVerbs.Application.DependencyInjection.AddApplication`, en
`IrregularVerbs.Application/Behaviours`), aplicados a toda request en este orden:
1. `LogPerformanceBehaviour` (`Behaviours/LogPerformance`) — registra en el log el tiempo de ejecución de cada request.
2. `TransactionPipeline` (`Behaviours/Transaction`) — envuelve el handler en una transacción de BD mediante
   `IGenericApplicationDbContext.BeginTransactionAsync`; el nivel de aislamiento viene de un atributo opcional
   `[TransactionLevel]` en la request. Solo la request más externa (raíz) hace commit/rollback y ejecuta las
   acciones post-commit encoladas (`IAccionesPostCommit`): las llamadas anidadas a MediatR dentro de un handler se
   unen a la transacción existente en lugar de abrir una nueva. Dos requests raíz del mismo scope (el `DbContext` es
   scoped: una petición HTTP o un circuito de Blazor Server) nunca se ejecutan a la vez: `CoordinadorTransacciones`
   (scoped) da el turno al primero y el segundo espera a que termine (ver "Requests concurrentes").
3. `AuthorizationBehaviour` (`IrregularVerbs.Application`) — comprueba las reglas de acceso que declara la request (ver
   "Autorización de commands y queries").

Para usar un nivel de aislamiento de transacción distinto del predeterminado, usar `[TransactionLevel(...)]`.

**Requests concurrentes.** En el render estático, los componentes de una misma página (la página y su layout, como
`ManageNavMenu`) ejecutan su `OnInitializedAsync` a la vez, y en un circuito de Blazor Server varios eventos pueden
solaparse; todos comparten el `DbContext` scoped. Antes, el segundo request veía la transacción del primero, se unía a
ella y consultaba después de su commit (Npgsql: `Transaction is already completed`), o usaba el `DbContext` a la vez que
el primero. `TransactionPipeline` lo impide con `CoordinadorTransacciones` (`Behaviours/Transaction`):
- Un request raíz espera su turno (`SemaphoreSlim` por scope) y marca su flujo asíncrono (`AsyncLocal`). Los requests que
  envía su handler, sus eventos de dominio o sus behaviours heredan la marca: son anidados, no esperan y se unen a su
  transacción.
- El turno se cede antes de ejecutar las acciones post-commit, así que una acción que envía un request abre una
  transacción nueva sin bloquearse. Una tarea lanzada sin esperarla que siga viva cuando termina el raíz ya no se
  considera anidada.
- Un handler MUST NOT esperar a un request que se ejecute en otro flujo asíncrono sin la marca (p. ej. lanzado con
  `ExecutionContext.SuppressFlow` o desde un hilo sin contexto): esperaría su propio turno y se bloquearía.
- Consecuencia: los requests de un mismo scope se ejecutan de uno en uno; un request lento retrasa a los demás del mismo
  circuito. Entre peticiones HTTP distintas no hay espera (cada una tiene su scope).
- Un request que no accede a `DbContext` (solo lee configuración, llama a un servicio externo...) SHOULD llevar
  `[TransactionLevel(Level = TransactionLevel.None)]` (p. ej. `GetExternalLoginProvidersQuery`) para no abrir una
  transacción inútil.

**Autorización de commands y queries.** Todo `IRequest` de `IrregularVerbs.Application` MUST declarar una de estas marcas
(las comprueba `AuthorizationBehaviour` a través de `ICurrentUser`; un unit test por reflexión,
`CoberturaAutorizacionTests`, falla e indica el tipo si falta alguna):
- `[AuthorizeActions(Rol.X)]` (atajo: la política del rol) o `[AuthorizeActions(Politicas.X)]` (política con nombre).
  Varios atributos sobre el mismo request se combinan con AND; un OR se expresa dentro de la política. Sin sesión
  responde 401 y si una política no se cumple, 403 (incluido un token de `client_credentials`, que no tiene
  roles ni datos de persona).
- `[RequiereUsuario]`: sin rol ni política, pero la sesión debe identificar a una persona con cuenta (cookie o token de
  un flujo con persona). Sin sesión responde 401 y con la de una aplicación (token de `client_credentials`), 403. Es la
  marca de cualquier request que lea la cuenta actual (`ICurrentUser.GetUserId`) o sus datos. Ejemplos:
  `ObtenerMiCuentaQuery`, las queries de clientes y tareas y los commands de tareas (agregados de demostración).
- `[RequiereSesion]`: basta con una sesión, sea de una persona o de una aplicación (401 sin ella). Para operaciones que
  también puede llamar un cliente de servicio y que no dependen de la cuenta. Hoy ningún request la usa.
- `[SinReglasAcceso("motivo")]`: no se comprueba nada y el motivo es obligatorio (flujos de cuenta de `Usuario/Auth`,
  que llaman las páginas de Identity, y commands de log, que se lanzan desde procesos internos). No se combina con las
  otras marcas.

`ICurrentUser.EstaAutenticado` indica que hay una sesión (persona o aplicación) y `ICurrentUser.EsUsuario`, que es de una
persona. `CurrentUser` la distingue por el id de la cuenta: la cookie lo lleva en `NameIdentifier` y un token con persona,
en `sub`; un token de `client_credentials` lleva en `sub` el `client_id` de la aplicación, igual que su claim `client_id`.
`GetUserId` lanza 401 sin sesión y 403 con la de una aplicación (si no, buscaría una cuenta con el nombre de la
aplicación).

Las políticas se definen una sola vez, en `IrregularVerbsWeb.Client/Autorizacion/PoliticasPlataforma.cs`
(`AddPoliticasPlataforma`), y la usan los `Program.cs` del host y del cliente WebAssembly, así que se comportan igual en
el servidor, en el prerender y en el navegador. Cada valor de `Rol` genera su política con el nombre del rol
(`nameof(Rol.X)`); las políticas basadas en claims (`RequireClaim`, `RequireAssertion`) las escribe cada proyecto en el
bloque marcado de esa clase y sus nombres son constantes de `IrregularVerbs.Shared.Politicas`. Un nombre de `Politicas` no
puede coincidir con el de un rol (lo comprueba `ConvencionesAutorizacionTests`, que también exige que toda política
nombrada en un `[AuthorizeActions]` esté registrada). En el cliente se usan con `[Authorize(Policy = nameof(Rol.X))]` y
`<AuthorizeView Policy="...">`, nunca con cadenas de rol (`Roles="..."`).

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

**Errores entre la API y el cliente.** Toda respuesta con cuerpo de `/api/*` es un envoltorio común
(`IrregularVerbs.DTO.Respuestas`): `RespuestaApi` (`success`, `requestId`, `error`) y `RespuestaApi<T>` (añade `data`). El
`requestId` es el identificador de la petición que `LogPerformanceBehaviour` guarda en el log
(`ILogPerformanceRequestIdentifier`), en toda respuesta y no solo en los errores, para poder cruzarla con su traza.
`error` es polimórfico con discriminador `type`: `peticionInvalida` (`RespuestaPeticionInvalida`: `codigoError`,
`mensaje`, `accion`) o `errorInesperado` (`RespuestaError`, sin detalle técnico).

Los controllers `/api/*` heredan de `BaseAPIController` (`IrregularVerbsWeb/Controllers`), cuyo constructor no pide nada (los
controllers solo inyectan `IMediator`). Reglas de las acciones:
- Declaran el tipo final: `Task<RespuestaApi<T>>` o `Task<RespuestaApi>` (sin datos), y lo construyen con los helpers
  `this.Respuesta(datos)` / `this.Respuesta()`, que informan `requestId`. Nada se envuelve de forma implícita.
- MUST NOT llevar `try`/`catch`: `FiltroErroresApi` (`IAsyncExceptionFilter`, aplicado a `BaseAPIController`) convierte
  cualquier excepción en la respuesta del contrato. No se devuelven errores de otra forma (ni `BadRequest(...)` a mano ni
  `StatusCode(...)`).
- Una operación sin datos responde 200 con `RespuestaApi` (`success = true`, sin `data`), nunca 204.
- Documentan con `[ProducesResponseType<RespuestaApi<T>>(200)]` (o `<RespuestaApi>`) y `[ProducesResponseType<RespuestaApi>]` en
  400/500: ApiExplorer ignora el tipo de la firma en cuanto hay algún `ProducesResponseType`.
- `ContratoApiConvencionTests` (en `Tests.IrregularVerbs.IntegrationTests`, corre con los unit tests) falla e indica
  controller y acción si una acción de un `BaseAPIController` sin `[SinContratoApi]` no devuelve el envoltorio.
- **Comprobación de la versión del cliente.** `BaseAPIController` aplica también `FiltroVersionCliente`: toda llamada a
  una acción de `/api/*` que lleve la cabecera `X-Version-Cliente` se rechaza, antes de ejecutar la acción, si esa versión
  no está en la entrada `Version` de la configuración. Un controller nuevo que herede de `BaseAPIController` la tiene sin
  hacer nada. Solo quedan fuera las llamadas sin la cabecera (tokens Bearer, prerender) y las acciones con
  `[SinComprobarVersion]` o `[SinContratoApi]`. Cualquier cambio de la API (DTO, rutas o reglas) MUST seguir el
  procedimiento de despliegue de "Versión del cliente" en `docs/dev-standards/frontend.md`.

`LogPerformanceBehaviour` registra cualquier excepción de una request y la envuelve en `RegisterdException`;
`FiltroErroresApi` la desenvuelve con `GetBaseException()` y responde así (todas con `success = false` y `requestId`, salvo
401 y 403, que no llevan cuerpo):

| Excepción de origen | Código HTTP | Cuerpo |
|---|---|---|
| `UnauthorizedAccessException` | 401 | ninguno |
| `IrregularVerbs.Shared.Exceptions.ForbidenException` (la lanza `AuthorizationBehaviour`) | 403 | ninguno |
| `IrregularVerbs.Shared.Exceptions.ValidationException` | 400 | `error.type = "peticionInvalida"`: `codigoError`, `mensaje`, `accion` (`Mensaje` o `Recargar`) |
| Timeout (de la conexión, del comando o `statement_timeout`) o interbloqueo de PostgreSQL | 400 | `error.type = "peticionInvalida"` con `codigoError = "SQL_Error_Timeout"` |
| Cliente WebAssembly de una versión no admitida (no es una excepción: lo responde `FiltroVersionCliente` antes de ejecutar la acción) | 400 | `error.type = "peticionInvalida"` con `codigoError = "VersionClienteObsoleta"` y `accion = "Recargar"` (ver "Versión del cliente" en `docs/dev-standards/frontend.md`) |
| Cualquier otra | 500 | `error.type = "errorInesperado"`; el `requestId` es el de la petición registrada (si no pasó por MediatR, el filtro la registra con `LogPerformanceAdd`) |

`[SinContratoApi]` (`IrregularVerbsWeb/Controllers`, en una acción o en un controller) excluye una operación del contrato: el filtro
no actúa sobre ella y responde con su propio formato. Solo para un consumidor que no puede leer el envoltorio (un fichero
servido a un `<img>` o un enlace de descarga; el webhook de un sistema externo con su propio formato, p. ej. la validación
de suscripciones de Microsoft Graph). La acción excluida MUST tratar sus propios errores y cada uso MUST documentarse
aquí. Los endpoints de OpenIddict, Identity, los callbacks de proveedores externos y
`/Culture/Set` no heredan de `BaseAPIController`, así que no cambian de formato.

Reglas:
- Las reglas de negocio, tanto en las entidades de dominio como en los handlers, MUST lanzar `ValidationException` con
  `Codigo` igual a la **clave del recurso a traducir** (no un texto) y `Mensaje` vacío, salvo que haga falta un texto
  alternativo para cuando la clave no exista o un detalle que no se puede expresar con una clave (los errores de Identity
  de `UsuarioNoCreado` y `UsuarioNoActualizado`): ese texto se genera ya traducido, en el idioma de la petición. La excepción MUST NOT llevar excepción interna: `GetBaseException()`
  devolvería la interna y se perdería la clave.
- Para un recurso que no existe o que no pertenece al usuario se lanza `ValidationException` con una clave del tipo
  `<Entidad>NoEncontrada` (400), igual en ambos casos para no revelar la existencia de datos ajenos (p. ej.
  `UsuarioNoEncontrado`). No se responde 404. Si algún día hace falta un endpoint público que sirva un fichero a un
  `<img>` (que no puede interpretar un cuerpo de error), se marca con `[SinContratoApi]`, se responde 404 con el cuerpo
  vacío usando `Response.StatusCode` y `EmptyResult` (ni `NotFound()` ni `StatusCode(404)`: `[ApiController]` los convierte
  en un `ProblemDetails` con cuerpo; por eso `FiltroErroresApi` responde así los 401 y 403) y se documenta aquí.
- El servidor no traduce las claves de error: **traduce el cliente**. Los servicios del cliente devuelven a la página el
  envoltorio (`RespuestaApi<T>` / `RespuestaApi`) y tratan las respuestas no correctas de forma común: 400 traduce
  `codigoError` con el localizer del recurso y le añade `mensaje` como detalle si llega (usa solo `mensaje` si la clave no
  existe o viene vacía; si `accion` es
  `Recargar`, recarga la página); 401 lleva al inicio de sesión; 403 muestra un mensaje de falta de permiso; 500 muestra un
  mensaje genérico con el `requestId`. `ApiServiceBase` informa `StatusCode` y `Mensaje` (ya traducido), dos propiedades
  de `RespuestaApi` con `[JsonIgnore]` que no viajan por la red, y construye la respuesta cuando el servidor no envía cuerpo
  (401, 403) o la llamada no llega (`StatusCode = null`). Las páginas leen `Success`, `Data` y `Mensaje`.
- **Idioma de la API.** Lo que el servidor genera en texto para una respuesta de `/api/*` (el `mensaje` de detalle, los
  errores de Identity) sale en el idioma de la cabecera `X-Idioma` (`CulturasPlataforma.CabeceraIdioma`; `es`, `ca` o
  una variante como `ca-ES`). Sin ella, o con un idioma no soportado, en español (`CulturasPlataforma.PorDefecto`): en la
  API no se usan la cookie de cultura ni `Accept-Language` (`CulturaApiRequestCultureProvider`, el primer proveedor de
  `UseRequestLocalization`). Los servicios del cliente la envían siempre con el idioma de la persona
  (`IdiomaClienteHandler`, en el `"ApiClient"` de WebAssembly y del host); un cliente externo que quiera las respuestas
  en catalán la añade.
- **Errores de Identity traducidos.** `IdentityErrorDescriberTraducido` (`IrregularVerbsWeb/Infrastructure`, registrado con
  `AddErrorDescriber`) da los mensajes de Identity en el idioma de la petición (claves `Identity<Método>` de `Textos`),
  conservando el código de Identity (`DuplicateEmail`, `PasswordTooShort`...). Los textos de los commands de cuenta
  también salen de `Textos` (p. ej. `RegistroNoDisponible`): ningún mensaje que vea la persona se escribe en inglés.
- Toda clave que pueda devolver la API (incluida `SQL_Error_Timeout`) MUST existir en el `.resx` por defecto y en el
  `.ca.resx` del recurso que use el cliente.
- `SuppressModelStateInvalidFilter` está activado: `[ApiController]` no responde por su cuenta a un modelo inválido, y
  la validación MUST hacerse con `ValidationException`.
- La cookie de Identity MUST NOT redirigir las peticiones a `/api/*`: sin sesión responde 401 y sin permiso 403, sin
  cabecera `Location` (eventos `OnRedirectToLogin` y `OnRedirectToAccessDenied` en `AddIdentityCookies`). Las páginas
  de cuenta y las páginas Blazor conservan la redirección a `/Account/Login` y `/Account/AccessDenied`.

**Persistencia.** Dos contextos independientes sobre PostgreSQL (`UseNpgsql`, ver "Proveedor (PostgreSQL)"):
- `DbContext` (`IrregularVerbs.Infrastructure/Persistence/DBContext`) aloja juntos Identity, OpenIddict y las entidades de dominio
  (connection string `DefaultConnection`). Sus configuraciones de entidades están en `Persistence/DBContext/EntitiesConfiguration`.
- `LogDbContext` (`Persistence/LogDBContext`) aloja `MensajeLog`, `EstadisticaUso` y `LogPerformanceEntity` (connection string
  `LogConnection`, con `DefaultConnection` como valor por defecto). Sus configuraciones están en
  `Persistence/LogDBContext/EntitiesConfiguration`: cada contexto solo aplica las de su namespace, así que una entidad nueva de
  log se configura ahí y se añade como `DbSet` en `LogDbContext`.

Los repositorios están en `Persistence/Repositories/<Aggregate>`, e implementan las interfaces `I*Repository` declaradas en
`IrregularVerbs.Application/<Aggregate>/IRepositories`. `IUnitOfWork` e `IGenericApplicationDbContext` resuelven a la misma instancia
de `DbContext`. `LogDbContext` **no** participa en `TransactionPipeline`: los logs se escriben con su propia
conexión y sobreviven a un rollback de la operación de negocio; los commands que solo escriben en él (`MensajeLogAdd`,
`EstadisticaUsoAdd`, `LogPerformanceAdd`...) llevan `[TransactionLevel(Level = TransactionLevel.None)]` para no abrir una
transacción inútil sobre la BD principal.

**Trazabilidad de usuario.** Una entidad que guarda quién hizo algo con ella (quién la creó, quién la
modificó por última vez...) MUST guardarlo como el `UserName` de la cuenta (el email), en una columna de texto sin
clave foránea a `Usuarios` (p. ej. `CreadoPor`, `ModificadoPor`), y MUST NOT guardar el identificador de la cuenta ni
una navegación a `Usuario`. Así una cuenta se puede eliminar y lo que hizo conserva el nombre de quien lo hizo. El valor
se toma de `ICurrentUser.GetUserName()` en el handler. Solo una relación real con la cuenta (que forme parte de las
reglas de negocio, no de la trazabilidad) lleva FK; en ese caso el agregado decide si la cuenta puede borrarse
atendiendo `UsuarioEliminadoEvent` (ver "Administración de usuarios").

**Eventos de dominio entre agregados.** En la implementación actual de DDD, una acción sobre un `IAggregateRoot` que
deba afectar a otras entidades que no sean hijas de ese mismo agregado (otra raíz de agregado y sus hijas) MUST
hacerse siempre mediante eventos de dominio: el handler del command no carga ni modifica el otro agregado ni recibe su
repositorio.
- **Excepción:** un borrado en cascada sin reglas de negocio (los dependientes se borran siempre, sin comprobar nada)
  se resuelve con una FK `OnDelete(DeleteBehavior.Cascade)` en la BD, sin evento.
  Si hay que comprobar algo o decidir qué se borra, se usa un evento.
- La entidad que lanza la acción implementa `IHasDomainEvents` (`IrregularVerbs.Domain.Common.Events`, con `Cliente` y `Tarea` como
  ejemplo: lista privada, `Events`, `AddDomainEvent`, `ClearEvents`) y su configuración de EF ignora `Events`. Un
  método de dominio registra el evento (p. ej. un método de preborrado antes de `Remove`, como `Cliente.PrepararBorrado`).
- El evento hereda de `DomainEvent` y vive en el dominio de quien lo lanza (`IrregularVerbs.Domain/<Aggregate>/Events`).
- El `DbContext` publica los eventos al guardar (`SaveChanges`/`SaveChangesAsync`) a través de `IDomainEventService`,
  que los envuelve en `DomainEventNotification<T>` y los publica con MediatR. Orden de publicación al guardar:
  1. Los eventos de las entidades **borradas** se recogen con `GetEventsForDeletedEntries()` y se publican **antes** de
     `base.SaveChanges` (`PublishDeletedEntriesEvents`): la entidad todavía existe en la BD, así que su handler puede
     rechazar el borrado (no llega a ejecutarse ningún `DELETE`) o limpiar las referencias que lo impedirían (FK
     `Restrict`).
  2. Los eventos del resto de entidades se publican **después** de `base.SaveChanges` (`DispatchEvents`).
- El handler (`INotificationHandler<DomainEventNotification<T>>`) vive en la capa `Application` del agregado afectado
  (`IrregularVerbs.Application/<Aggregate>/EventHandlers`). Hace allí las comprobaciones; si la acción no se puede
  realizar, lanza `ValidationException` con su clave (mismas reglas que en "Errores entre la API y el cliente"): la
  excepción sale del `SaveChanges` en curso y `TransactionPipeline` hace rollback de toda la operación.
- El handler usa la misma instancia scoped de `DbContext` y la misma transacción que el command que originó el evento.
  En los eventos de borrado (paso 1) el handler MUST NOT llamar a `SaveChanges`: sus cambios los guarda la llamada en
  curso, en el mismo lote que el borrado. En los del paso 2 el handler sí guarda sus propios cambios con `SaveChanges`.
- Los agregados de demostración traen un ejemplo de cada caso (ver "Agregados de demostración"):
  `ClienteEliminadoEvent` (paso 1: `ClienteEliminadoEventHandler`, en `Tareas/EventHandlers`, rechaza el borrado de un
  cliente con tareas con `ClienteConTareas`) y `TareaCreadaEvent` (paso 2: `TareaCreadaEventHandler`, en
  `Clientes/EventHandlers`, activa el cliente de la tarea si era potencial y guarda su cambio).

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

**CORS.** `Program.cs` registra una política (`_myAllowSpecificOrigins`) que admite cualquier origen, cabecera y método
(`AllowAnyOrigin`/`AllowAnyHeader`/`AllowAnyMethod`) y la aplica a todo con `app.UseCors`. Es cómodo para probar la API
desde otros orígenes, pero un proyecto real SHOULD restringirla a los orígenes que la necesitan (`WithOrigins(...)`).

**Swagger.** En `Development`, `/swagger` muestra el documento `api` con todos los endpoints. Fuera de desarrollo,
`/swagger-info` solo muestra el documento `public`: los endpoints de un controller o acción marcados con
`[ApiExplorerSettings(GroupName = "public")]`. Hoy ninguno lo está, así que en producción ese documento sale vacío. Para
publicar toda la API en producción hay que ajustar `Program.cs` (servir también el documento `api` en `UseSwaggerUI` o
cambiar el filtro `DocInclusionPredicate`). El botón "Authorize" usa el flujo `authorization_code` con el cliente
`irregularverbs` del seed, PKCE y el scope `api` (`ConfigurarOAuthSwagger` en `Program.cs`).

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

**Agregados de demostración (`Cliente` y `Tarea`).** CRUD de ejemplo que muestra el recorrido completo con dos agregados
relacionados. No es dominio de la plataforma: se elimina al empezar un proyecto real.
- Dominio: `IrregularVerbs.Domain/Clientes` (`Cliente`: nombre y `EstadoCliente` `Activo`/`Potencial`/`Obsoleto`) y
  `IrregularVerbs.Domain/Tareas` (`Tarea`: nombre, `EstadoTarea` `Pendiente`/`EnCurso`/`Completado` y el cliente asignado). Las
  reglas lanzan `ValidationException` con claves de `Textos` (`ClienteNombreObligatorio`, `TareaEstadoNoValido`...). La FK
  de `Tarea` a `Cliente` es `Restrict`.
- Aplicación: `IrregularVerbs.Application/Clientes` y `IrregularVerbs.Application/Tareas` (commands crear/actualizar/eliminar,
  queries listar/obtener, repositorios y mapeo a DTO). Los commands de clientes exigen `Rol.Administrador`; los de tareas y
  todas las queries, una persona con sesión (`[RequiereUsuario]`).
- Eventos de dominio: un cliente con tareas no se puede borrar (`ClienteEliminadoEvent`) y crear una tarea activa un
  cliente potencial (`TareaCreadaEvent`). Ver "Eventos de dominio entre agregados".
- API: `ClientesController` (`/api/clientes`) y `TareasController` (`/api/tareas`), con `GET`, `GET {id}`, `POST`,
  `PUT {id}` y `DELETE {id}`.
- Cliente: páginas `/clientes` y `/tareas` (`[Authorize]`, `[StreamRendering]`, `[PersistentState]`, formularios en
  `ModalBootstrap`), servicios `IClientesService`/`ITareasService` y entradas del menú en `NavMenu`.
- Tests: `Tests.IrregularVerbs.UnitTests.Domain/{Clientes,Tareas}`, `Tests.IrregularVerbs.UnitTests.Application/{Clientes,Tareas}` y
  `Tests.IrregularVerbs.IntegrationTests/{Clientes,Tareas}`.

Para eliminarlos se borran esas carpetas, ficheros y entradas, `EstadoCliente`/`EstadoTarea` de `IrregularVerbs.Shared`, los
DTO de `IrregularVerbs.DTO/Clientes` y `Tareas`, los repositorios de `Persistence/Repositories/{Clientes,Tareas}` con sus
configuraciones de EF y su registro en `DependencyInjection`, el registro de los servicios del cliente en los
`Program.cs` del host y del cliente, los `DbSet`, las claves `Cliente*`/`Tarea*`/`Menu*` de
`Textos` y se regenera la migración `EstructuraInicial` de `DbContext` (o se añade una que borre las tablas `Clientes` y
`Tareas`).

**Configuración de `appsettings.json`** (sin valores sensibles; los sensibles están en "Configuración sensible" (`AGENTS.md`)):

| Sección | Para qué | Valor por defecto |
|---|---|---|
| `Server` | `BaseURL`, `Issuer`, `InternalURL`, `InternalAllowUntrustedCertificate`, `ForwardedHeaders` (ver "Direcciones del servidor" (`AGENTS.md`)) y `ClientBaseURL` (ver "Clientes de OpenIddict") | `https://localhost:7087`; `ClientBaseURL` `null` (la misma); `InternalAllowUntrustedCertificate` `false` (`true` en `appsettings.Development.json`) |
| `EmailProvider:Provider` | Proveedor de correo: `None` (no envía nada), `Microsoft` (Microsoft Graph) o `SMTP` (ver "Integraciones externas") | `None` |
| `Autenticacion` | Ver "Configuración de la autenticación" | locales y registro activados, sin confirmar email |
| `Microsoft:Authentication` | Login externo con Microsoft (`TenantID`, `ClientId`, `ClientSecret`, `RedirectURL`). Sin `ClientId` no se registra | vacío |
| `Google:Authentication` | Login externo con Google (`ClientId`, `ClientSecret`, `RedirectURL`). No está en `appsettings.json`: se añade (o se define en User Secrets/variables de entorno) para activarlo | sin definir |
| `Microsoft:MailSender` | Aplicación de Entra ID que envía el correo por Microsoft Graph | vacío |
| `Smtp` | Servidor SMTP con el que se envía el correo si `EmailProvider:Provider` es `SMTP` (ver "Integraciones externas"). `Usuario` y `Password` son `<UserSecret>` | puerto `587` con `StartTls`, con autenticación |
| `LogPerformance` | `Success`/`Errors` → `Enabled` (registrar las requests correctas/con error en `LogPerformanceEntity`) y `SaveContent` (guardar también el contenido de la request) | correctas sin contenido; errores con contenido |
| `SignalR:Enabled` | Registra SignalR y el hub `/IrregularVerbsHub` | `true` |
| `LogsCliente:PeticionesPorMinuto` | Límite de `/api/logs-cliente` (ver "Errores y navegación del cliente" (`docs/dev-standards/frontend.md`)) | `60` |
| `Version` | Versiones admitidas del cliente WebAssembly (ver "Versión del cliente" en `docs/dev-standards/frontend.md`) | `[ "20261030" ]` |

**Feature toggles.** Algunas funcionalidades (SignalR, proveedor de correo) se activan o desactivan con secciones de
`appsettings.json` (`SignalR:Enabled`, `EmailProvider:Provider`) y solo se registran en DI cuando están habilitadas. SignalR
(`IrregularVerbsHub`, `UserHubClientsService`, `INotificacionesRealtimeSender`) se conserva para proyectos que requieran comunicación
en tiempo real.

**Fecha y hora.** El código que necesita la hora actual inyecta `TimeProvider` (registrado como `TimeProvider.System` en
`IrregularVerbs.Infrastructure`), nunca `DateTime.Now`/`UtcNow`. Los tests de integración lo sustituyen por `RelojDePrueba` y
los unit tests lo simulan con `Substitute.For<TimeProvider>()` (`GetUtcNow` y `LocalTimeZone`). Los registros de log
(`MensajeLog`, `EstadisticaUso`) guardan la hora local (`GetLocalNow().DateTime`).

**Logging.** Se usa `ILogger<T>` de `Microsoft.Extensions.Logging`, configurado en la sección `Logging`. No hay otro
framework de logging.

**Configuración de la autenticación.** La sección `Autenticacion` (`AutenticacionSettings`) decide:
- `RequiereConfirmarEmail`: si se exige confirmar el email para iniciar sesión (solo con usuarios locales). Si se exige y
  el emisor de correos de cuenta es el que no envía nada (`INoOpEmailSender`, sin proveedor de correo real), la app
  **no arranca**.
- `LocalUsers`: si existen usuarios locales (usuario y contraseña). Sin ellos solo se entra con proveedores externos y la
  app **no arranca** si no hay ninguno configurado.
- `UserRegistration`: si las personas pueden darse de alta por sí mismas (con contraseña o con un proveedor externo).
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

**Administración de usuarios.** La pantalla `/usuarios` (solo Administrador) y `UsuariosController` (`/api/usuarios`) listan
todas las cuentas y permiten dar de alta (con contraseña inicial si hay usuarios locales; sin ella si no), editar los
datos personales (nombre, apellidos y teléfono: `EditarUsuarioCommand`, `PUT /api/usuarios/{id}`), bloquear,
desbloquear, eliminar (`EliminarUsuarioCommand`, `DELETE /api/usuarios/{id}`), exigir el cambio de contraseña
(`Usuario.DebeCambiarPassword`) y restablecerla. Bloquear y eliminar son independientes: bloquear conserva la cuenta y
eliminar la borra (con sus roles, claims, logins externos y tokens de Identity, en cascada); el Administrador no puede
bloquearse ni eliminarse a sí mismo. Antes de borrar una cuenta (también al borrar la propia desde "Datos personales"),
`Usuario.PrepararBorrado` registra `UsuarioEliminadoEvent`, que se publica antes del `DELETE` (ver "Eventos de dominio
entre agregados"): inicialmente no hay ningún handler y un agregado con una relación real con la cuenta lo atiende
para rechazar el borrado con su propia clave. El listado se filtra en la página por estado ("Activos", por defecto, son
las cuentas no bloqueadas; "Bloqueados"; "Todos"), por rol y por texto. `IRepositoryUsuario` solo tiene las consultas que
no ofrece `UserManager` (`Get` por nombre de usuario y `ListarParaAdministracion`): las altas, modificaciones y borrados
se hacen con `UserManager`. Las contraseñas que se
envían por correo (alta y restablecimiento) las genera siempre `GeneradorPassword` y las envía `ICorreoCredenciales`
(solo con proveedor de correo real; los tests usan `factory.Correo`, que captura la contraseña y la devuelve con
`UltimaPasswordEnviada`). Los commands están en
`IrregularVerbs.Application/AdministracionUsuarios` y usan `UserManager`. Las páginas de cuenta a las que se llega tras
demostrar ser titular de la cuenta ("Confirma tu correo electrónico", "Cambia tu contraseña") se identifican con un token
cifrado de 30 minutos que hereda de `TokenCuenta`, con un propósito distinto por página.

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

**Roles de las cuentas.** Los roles (el catálogo es el enum `IrregularVerbs.Shared.Rol`; hoy solo `Administrador`) se gestionan solo desde `/usuarios`: el
botón "Roles" de cada cuenta abre un modal (`RolesUsuarioModal`, sobre el componente compartido `ModalBootstrap`, que se
controla con el estado de Blazor y sin JS interop) con un switch por rol. Guarda el conjunto final con
`PUT /api/usuarios/{idUsuario}/roles` (`ActualizarRolesUsuarioCommand`): comprueba todas las reglas antes de escribir nada
y, si alguna rechaza, la cuenta conserva todos sus roles. Los cambios se aplican en el siguiente inicio de sesión o
renovación de token de la persona. Reglas: quien opera no puede retirarse el rol Administrador a sí mismo
(`RolAdministradorPropio`, y el switch aparece desactivado en la cuenta propia), con lo que siempre queda al menos un
administrador. Un rol desconocido rechaza todo el conjunto (`RolDesconocido`).

Para añadir un rol nuevo: un valor en el enum `Rol` (`IrregularVerbs.Shared`; su nombre es el del rol de Identity) y la clave
`Rol<Nombre>` en `Textos.resx`, `Textos.ca.resx` y `Textos.Designer.cs` (la lee `TextosRol`; `RecursoTextosTests` falla,
con el rol y el idioma, si falta). Nada más: el seed de roles (`OpenIddctWorker`), `RolesConocidos` de
`ActualizarRolesUsuarioCommand`, `RolesDisponibles` de `ListarUsuariosAdministracionQuery` y la política del rol salen de
`RolesPlataforma.Todos` y del enum. `Rol.Administrador` es obligatorio (la regla de no retirarse el propio rol y el
administrador inicial dependen de él). Quitar un valor del enum no borra el rol de la BD: ya no se ofrece ni se acepta en
la gestión de roles y se retira al guardar los roles de una cuenta que lo tenga. Si un rol no puede retirarse mientras la cuenta tenga
datos de otro agregado, la regla se comprueba en `ActualizarRolesUsuarioCommand` con una lectura directa del repositorio
de ese agregado (no hace falta un evento: no se modifica el otro agregado).

Si el email está confirmado o no es un asunto exclusivo de la autenticación: el resto de la aplicación (roles,
administración de usuarios y cualquier módulo futuro) MUST NOT comprobar `EmailConfirmed`.

**Integraciones externas.** El envío de correo (`IEmailClient`, en `IrregularVerbs.Infrastructure/Mail`) depende de
`EmailProvider:Provider`; con `None` (por defecto) no se envía nada:
- `Microsoft`: Microsoft Graph (`MsGraphEmailSender`) con el flujo `client_credentials` de la aplicación registrada en
  `Microsoft:MailSender`.
- `SMTP`: cualquier servidor SMTP (`SmtpEmailSender`, con MailKit), configurado en la sección `Smtp` (`SmtpSettings`):
  `Host`, `Port`, `Seguridad` (`StartTls` por defecto, `SslOnConnect`, `StartTlsWhenAvailable`, `Auto` o `None`, este
  último solo para un servidor de pruebas local), `RequiereAutenticacion`, `EmailFrom`, `NombreFrom` y `TimeoutSegundos`.
  `Usuario` y `Password` son sensibles: en `appsettings.json` llevan `<UserSecret>` y se definen en User Secrets o en el
  `.env` (`Smtp__Usuario`, `Smtp__Password`). Con `RequiereAutenticacion = false` se envía sin autenticarse (relay
  interno) y no se piden. Abre una conexión por correo. `ComprobarConfiguracionObligatoria` (`Program.cs`) no deja
  arrancar si falta `Host`, `EmailFrom`, el usuario o la contraseña (cuando hay autenticación) o `Seguridad` no es válida.

Los dos proveedores reales registran el mismo `IEmailSender<Usuario>` (`IdentityEmailSender`) y `ICorreoCredenciales`:
para las páginas de cuenta y la comprobación de arranque ambos cuentan como "proveedor de correo real". Un proveedor
nuevo implementa `IEmailClient` y se registra en la misma rama de `Program.cs`.

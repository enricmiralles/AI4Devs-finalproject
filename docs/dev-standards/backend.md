# Instrucciones de backend

Instrucciones para trabajar en el servidor: `IrregularVerbs.Domain`, `IrregularVerbs.Application`, `IrregularVerbs.Infrastructure`,
`IrregularVerbs.DTO`, `IrregularVerbs.Shared` y el host `IrregularVerbsWeb` (controllers, Identity, OpenIddict,
configuración). Las indicaciones generales (comandos, estructura y capas) están en [AGENTS.md](../../AGENTS.md); la
comunicación con el cliente (DTO, validación, `RespuestaApi`, errores), en [api-cliente.md](api-cliente.md); los textos y
el idioma, en [localizacion.md](localizacion.md); la autenticación y las cuentas, en [autenticacion.md](autenticacion.md);
el cliente Blazor, en [frontend.md](frontend.md), y los tests, en [tests.md](tests.md).

## EF Core

Hay **dos contextos** independientes, cada uno con su cadena de conexión y sus migraciones (hay que indicar siempre `--context`):

| Contexto | Contenido | Connection string | Migraciones |
|---|---|---|---|
| `DbContext` | Identity, OpenIddict y las entidades propias del dominio de la aplicación | `DefaultConnection` | `Persistence/DBContext/Migrations` |
| `LogDbContext` | `MensajeLog`, `EstadisticaUso`, `LogPerformanceEntity` | `LogConnection` (si no existe, `DefaultConnection`) | `Persistence/LogDBContext/Migrations` |

Cada contexto tiene su propia tabla de historial (`__EFMigrationsHistory` y `__EFMigrationsHistory_Log`), así que pueden
convivir en la misma BD. Comandos, desde `src/` (`--output-dir` con `/`, que sirve en Windows y Linux):
```powershell
dotnet ef migrations add "<Name>" --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --output-dir Persistence/DBContext/Migrations --context DbContext
#   (LogDbContext: --output-dir Persistence/LogDBContext/Migrations --context LogDbContext)
dotnet ef database update --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context DbContext
dotnet ef migrations remove --project IrregularVerbs.Infrastructure --startup-project IrregularVerbsWeb --context DbContext
```

**Catálogo de verbos.** Se carga y se corrige con migraciones de datos (`migrationBuilder.Sql`), nunca al arrancar. Una
migración ya publicada no se edita: una corrección es otra migración que hace `UPDATE` del verbo, localizado por su
infinitivo actual, sin cambiar su `Id`. Para cambiar la traducción principal, primero se desmarca la anterior y después se
marca la nueva.

Normalmente `database update` no hace falta: `DatabaseInitializer` aplica las migraciones pendientes de ambos contextos al
arrancar (`InitializeDatabasesAsync`, primero `DbContext`). El seed (scope `api`, clientes de OpenIddict, roles y cuenta
administradora) lo hace el servicio hospedado `OpenIddctWorker`. Cada contexto parte de una migración `EstructuraInicial`;
`EliminarAgregadosDemostracion` borra las tablas de demostración. Las BD de desarrollo creadas antes hay que recrearlas
(`docker compose down` y `docker volume rm irregularverbs-postgresql-pgdata`).

**Proveedor (PostgreSQL).** Ambos contextos usan Npgsql, configurado en un único sitio, `ConfiguracionPostgreSql.UsarPostgreSql`
(`IrregularVerbs.Infrastructure/Persistence`). Se necesita la extensión pgvector (imagen `pgvector/pgvector`).
- Esquema `public`; nombres de tablas y columnas tal cual (en SQL a mano, entre comillas dobles: `"Usuarios"`).
- **pgvector:** los modelos declaran la extensión `vector`; una propiedad `Pgvector.Vector` se mapea con
  `HasColumnType("vector(<dimensiones>)")`.
- **Fechas:** Npgsql guarda `DateTime` como `timestamp with time zone` y solo admite UTC. Las fechas locales (`Usuario.CreationDate`
  y las de `LogDbContext`, tomadas con `TimeProvider.GetLocalNow().DateTime`) usan `timestamp without time zone` con
  `ConversorFechaSinZona`. Una fecha nueva MUST decidir una de las dos opciones: UTC (por defecto) o local
  (`ConfiguracionPostgreSql.TipoFechaSinZona` + `ConversorFechaSinZona`).
- **Errores de la BD:** se reconocen por el `SqlState` de `PostgresException` (`PostgresErrorCodes`), nunca por el texto.

**Collation y búsquedas por texto.** Las columnas no declaran collation (la de la BD, `en_US.utf8`, determinista: distingue
mayúsculas, acentos y la ñ). Una búsqueda por texto que no deba distinguir mayúsculas MUST aplicar `lower()` a ambos lados
(`u.UserName.ToLower() == userName.ToLower()`, como `RepositoryUsuario.Get`) o `EF.Functions.ILike` para las parciales. Los
acentos sí se distinguen. Sobre una tabla grande se añade en la migración un índice de expresión
(`CREATE INDEX ... ON "Tabla" (lower("Columna"))`). Identity no lo necesita (busca por columnas normalizadas).

## Arquitectura del servidor

**CQRS con MediatR.** Cada caso de uso es un par `IRequest`/`IRequestHandler` (ver `IrregularVerbs.Application/AdministracionUsuarios`
y `Usuario/Auth/*`), normalmente en el mismo fichero. Pueden declararse con las marcadoras `ICommand`/`ICommand<T>`/`IQuery<T>`
(`IrregularVerbs.Application/Interfaces`), que no cambian el comportamiento. Las páginas Blazor y los controllers no acceden a
`DbContext` ni a `UserManager`: solo inyectan `IMediator` (los controllers `/api/*` solo piden `IMediator`). Excepciones:
`AuthorizationController` (authorize/token/userinfo de OpenIddict) y `AuthenticationController` (callback del login externo),
que usan `UserManager`/`SignInManager` por ser infraestructura de protocolo.

**Pipeline behaviours** (`AddApplication`, en `IrregularVerbs.Application/Behaviours`), en este orden:
1. `LogPerformanceBehaviour` — registra el tiempo de cada request.
2. `TransactionPipeline` — envuelve el handler en una transacción (`IGenericApplicationDbContext.BeginTransactionAsync`; nivel
   de aislamiento con `[TransactionLevel]`). Solo la request raíz hace commit/rollback y ejecuta las acciones post-commit
   (`IAccionesPostCommit`); las llamadas anidadas a MediatR se unen a la transacción existente.
3. `AuthorizationBehaviour` — comprueba las reglas de acceso de la request.

**Requests concurrentes.** Los componentes de una página (y varios eventos de un circuito de Blazor Server) pueden lanzar
requests a la vez sobre el mismo `DbContext` scoped. `CoordinadorTransacciones` (`Behaviours/Transaction`) lo serializa:
- Un request raíz espera su turno (`SemaphoreSlim` por scope) y marca su flujo asíncrono (`AsyncLocal`); los requests que
  envían su handler, sus eventos de dominio o sus behaviours heredan la marca (anidados: no esperan).
- El turno se cede antes de las acciones post-commit, así que una acción que envía un request abre una transacción nueva.
- Un handler MUST NOT esperar a un request que se ejecute en otro flujo sin la marca (`ExecutionContext.SuppressFlow`, hilo sin
  contexto): esperaría su propio turno y se bloquearía.
- Los requests de un mismo scope se ejecutan de uno en uno; entre peticiones HTTP distintas no hay espera.
- Un request que no accede a `DbContext` SHOULD llevar `[TransactionLevel(Level = TransactionLevel.None)]`.

**Autorización de commands y queries.** Todo `IRequest` de `IrregularVerbs.Application` MUST declarar una de estas marcas
(las comprueba `AuthorizationBehaviour` con `ICurrentUser`; `CoberturaAutorizacionTests` falla si falta):
- `[AuthorizeActions(Rol.X)]` (política del rol) o `[AuthorizeActions(Politicas.X)]` (política con nombre). Varios atributos
  se combinan con AND (un OR va dentro de la política). Sin sesión, 401; si no se cumple, 403 (incluido `client_credentials`).
- `[RequiereUsuario]`: sin rol ni política, pero la sesión debe ser de una persona con cuenta. Es la marca de cualquier request
  que lea la cuenta actual (`ICurrentUser.GetUserId`). Sin sesión, 401; con la de una aplicación, 403.
- `[RequiereSesion]`: basta una sesión, de persona o de aplicación.
- `[SinReglasAcceso("motivo")]`: no se comprueba nada y el motivo es obligatorio (flujos de `Usuario/Auth`, commands de log,
  `ObtenerVersionQuery`). No se combina con las otras.

`ICurrentUser.EstaAutenticado` indica sesión (persona o aplicación) y `EsUsuario`, que es de una persona. La cookie lleva el id
de la cuenta en `NameIdentifier`; un token con persona, en `sub`; un token de `client_credentials` lleva en `sub` el `client_id`.
`GetUserId` lanza 401 sin sesión y 403 con la de una aplicación.

Las políticas se definen una sola vez en `IrregularVerbsWeb.Client/Autorizacion/PoliticasPlataforma.cs` (`AddPoliticasPlataforma`),
usada por los `Program.cs` del host y del cliente. Cada valor de `Rol` genera su política con `nameof(Rol.X)`; las políticas
basadas en claims las escribe cada proyecto en el bloque marcado de esa clase y sus nombres son constantes de
`IrregularVerbs.Shared.Politicas` (no pueden coincidir con un rol; lo comprueba `ConvencionesAutorizacionTests`, que también
exige que toda política nombrada en un `[AuthorizeActions]` esté registrada). En el cliente se usan con
`[Authorize(Policy = nameof(Rol.X))]` y `<AuthorizeView Policy="...">`, nunca con `Roles="..."`.

**Comunicación con el cliente.** Envoltorio `RespuestaApi`, `BaseAPIController`, `FiltroErroresApi`, errores con
`ValidationException` y versión del cliente: [api-cliente.md](api-cliente.md). Idioma de las respuestas y errores de Identity:
[localizacion.md](localizacion.md). Autenticación (cookie, JWT, OpenIddict, claims, sesiones): [autenticacion.md](autenticacion.md).

**Persistencia.**
- `DbContext` (`Persistence/DBContext`) aloja Identity, OpenIddict y el dominio; sus configuraciones de entidades están en
  `Persistence/DBContext/EntitiesConfiguration`.
- `LogDbContext` (`Persistence/LogDBContext`) aloja los logs; sus configuraciones, en `Persistence/LogDBContext/EntitiesConfiguration`
  (cada contexto solo aplica las de su namespace: una entidad nueva de log se configura ahí y se añade como `DbSet`).
- Los repositorios están en `Persistence/Repositories/<Aggregate>`, se llaman `Repository<Agregado>` e implementan
  `IRepository<Agregado>` (declaradas en `IrregularVerbs.Application/<Aggregate>/IRepositories`). `IUnitOfWork` e
  `IGenericApplicationDbContext` resuelven a la misma instancia de `DbContext`.
- `LogDbContext` **no** participa en `TransactionPipeline`: los logs sobreviven a un rollback, y los commands que solo escriben
  en él (`MensajeLogAdd`, `EstadisticaUsoAdd`, `LogPerformanceAdd`...) llevan `[TransactionLevel(Level = TransactionLevel.None)]`.

**Trazabilidad de usuario.** Una entidad que guarda quién hizo algo con ella (`CreadoPor`, `ModificadoPor`...) MUST guardar el
`UserName` de la cuenta (el email, de `ICurrentUser.GetUserName()`) en una columna de texto sin FK a `Usuarios`, y MUST NOT
guardar el id ni una navegación a `Usuario`: así la cuenta se puede eliminar sin perder el nombre. Solo una relación real con
la cuenta (parte de las reglas de negocio) lleva FK; entonces el agregado decide si la cuenta puede borrarse atendiendo
`UsuarioEliminadoEvent`.

**Eventos de dominio entre agregados.** Una acción sobre un `IAggregateRoot` que deba afectar a entidades de otro agregado MUST
hacerse con eventos de dominio: el handler del command no carga ni modifica el otro agregado ni recibe su repositorio.
- **Excepción:** un borrado en cascada sin reglas de negocio se resuelve con FK `OnDelete(DeleteBehavior.Cascade)`, sin evento.
- La entidad implementa `IHasDomainEvents` (`IrregularVerbs.Domain.Common.Events`; ejemplo: `Usuario`: lista privada, `Events`,
  `AddDomainEvent`, `ClearEvents`) y su configuración de EF ignora `Events`. Un método de dominio registra el evento (p. ej.
  `Usuario.PrepararBorrado` antes de `Remove`).
- El evento hereda de `DomainEvent` y vive en `IrregularVerbs.Domain/<Aggregate>/Events`.
- El `DbContext` los publica al guardar con `IDomainEventService` (`DomainEventNotification<T>`, vía MediatR):
  1. Los de entidades **borradas** se publican **antes** de `base.SaveChanges` (`PublishDeletedEntriesEvents`): el handler puede
     rechazar el borrado o limpiar las referencias que lo impedirían (FK `Restrict`).
  2. Los del resto, **después** (`DispatchEvents`).
- El handler (`INotificationHandler<DomainEventNotification<T>>`) vive en `IrregularVerbs.Application/<Aggregate>/EventHandlers`
  del agregado afectado; si la acción no es posible, lanza `ValidationException` (ver [api-cliente.md](api-cliente.md)) y
  `TransactionPipeline` hace rollback de todo. Usa el mismo `DbContext` y transacción que el command de origen. En los eventos de
  borrado (paso 1) MUST NOT llamar a `SaveChanges`; en los del paso 2 sí.
- Ejemplos completos de cada caso (`ClienteEliminadoEvent`, `TareaCreadaEvent`, `ClienteCambiadoEvent`) en la
  [rama de referencia](#rama-de-referencia-con-los-agregados-de-demostración).

**Fecha y hora.** El código inyecta `TimeProvider` (`TimeProvider.System` en Infrastructure), nunca `DateTime.Now`/`UtcNow`. Los
tests de integración usan `RelojDePrueba` y los unit tests `Substitute.For<TimeProvider>()` (`GetUtcNow` y `LocalTimeZone`). Los
logs y las altas de cuentas guardan la hora local (`GetLocalNow().DateTime`). El dominio y los DTO no leen el reloj: quien los
crea o publica informa la fecha (p. ej. `DomainEventService` con `DomainEvent.MarcarFecha`).

**Logging.** `ILogger<T>` de `Microsoft.Extensions.Logging`, sección `Logging`. No hay otro framework.
Un request que recibe una contraseña o un código de acceso MUST llevar `[LogPerformanceExcludeContent]`: sin él, si falla,
`LogPerformanceBehaviour` guarda el cuerpo de la petición y el request en claro en `LogPerformance`
(`LogPerformance:Errors:SaveContent`). `ConvencionLogContenidoTests` falla si un request con un miembro `*Password*`,
`TwoFactorCode`, `RecoveryCode` o `*Secret*` (también dentro de su DTO) no lo lleva.

**Feature toggles.** SignalR (`SignalR:Enabled`) y el proveedor de correo (`EmailProvider:Provider`) solo se registran en DI si
están habilitados. SignalR (`IrregularVerbsHub`, `INotificacionesRealtimeSender`) lo usa la sincronización de la caché (ver
[frontend.md](frontend.md)); el hub exige sesión (cookie o Bearer). Con `SignalR:Enabled = false` el hub no existe y solo se
avisa a los circuitos de Server.

**CORS y Swagger.** `Program.cs` registra `_myAllowSpecificOrigins`, que admite cualquier origen, cabecera y método; un proyecto
real SHOULD restringirla con `WithOrigins(...)`. En `Development`, `/swagger` muestra el documento `api` (todos los endpoints);
fuera, `/swagger-info` solo muestra el documento `public` (controllers o acciones con
`[ApiExplorerSettings(GroupName = "public")]`). El botón "Authorize" usa `authorization_code` con el cliente
`irregularverbs`, PKCE y el scope `api` (`ConfigurarOAuthSwagger`).

## Administración de usuarios y roles

**Usuarios.** `/usuarios` (solo Administrador) y `UsuariosController` (`/api/usuarios`) listan las cuentas y permiten crear (con
contraseña inicial si hay usuarios locales), editar la cuenta (`EditarUsuarioCommand`: datos, correo y perfiles, ver "Roles"),
desactivar, reactivar, desbloquear, exigir el cambio de contraseña (`Usuario.DebeCambiarPassword`) y restablecerla o fijarla.
Las cuentas no se eliminan: se desactivan. Todo ello se hace desde la edición de la cuenta (`EdicionUsuarioModal`, un
`Modal` con pestañas: «Cuenta» guarda con el botón del pie y «Situación» y «Contraseña» actúan al pulsarlas).
- El Administrador no puede desactivarse a sí mismo; en su propia cuenta solo corrige el nombre y los apellidos y cambia sus
  perfiles (nunca se quita el de Administrador), y no cambia su correo.
- El listado se filtra en la página por estado ("Activos" por defecto, "Bloqueados", "Todos"), rol y texto.
  `IRepositoryUsuario` solo tiene lo que no ofrece `UserManager` (`Get` por nombre de usuario y `ListarParaAdministracion`);
  altas, modificaciones y borrados usan `UserManager`. Los commands están en `IrregularVerbs.Application/AdministracionUsuarios`.
- Un command de `AdministracionUsuarios` que no deba aplicarse a la cuenta propia llama primero a
  `CuentaAdministrada.RechazarCuentaPropiaAsync` (`UsuarioNoPuedeGestionarSuCuenta`), antes de cualquier otra regla.
- Un envío de correo dentro de un command pasa por `CorreoCuenta.EnviarAsync`, que registra la causa y lanza un
  `ValidationException` con la clave de error indicada (por defecto `UsuarioCorreoNoEnviado`): la excepción del sender no
  sale sin traducir, y la transacción deshace el cambio.
- Las contraseñas enviadas por correo (alta y restablecimiento) las genera `GeneradorPassword` y las envía `ICorreoCredenciales`
  (solo con proveedor de correo real; los tests usan `factory.Correo`, `UltimaPasswordEnviada` y `FallarEnviosA`).
- **Alta de cuentas** (`CrearUsuarioCommand`): el command repite con `ValidationException` las reglas del DTO; el correo se
  recorta y se guarda en minúsculas; uno que ya tiene cuenta (también inactiva) da `UsuarioEmailEnUso` sin cambiar ni enviar
  nada. Los perfiles solicitados (`CrearUsuarioRequest.Roles`) se normalizan con `RolesSolicitados` (rol desconocido →
  `RolDesconocido` antes de crear nada) y se asignan tras crear la cuenta, en la misma transacción. Los envíos de correo (el de
  confirmación, con el enlace construido con `IDireccionPublica`, y el de credenciales) van dentro de la transacción: un fallo
  se registra y sale como `UsuarioCorreoNoEnviado`, y la cuenta no se crea. Las formas de alta y sus reglas son
  comportamiento: están en la spec `alta-de-cuentas` de `openspec/specs/`.
- Las páginas a las que se llega tras demostrar ser titular de la cuenta ("Confirma tu correo", "Cambia tu contraseña") usan un
  token cifrado de 30 minutos que hereda de `TokenCuenta`, con un propósito distinto por página.

**Roles.** El catálogo es el enum `IrregularVerbs.Shared.Rol` (en la interfaz se llaman «perfiles»). Se gestionan solo desde `/usuarios`: la
pestaña «Cuenta» de la edición de la cuenta (`EdicionUsuarioModal`) tiene un switch por rol (`PerfilesUsuarioSeccion`), y los perfiles
se guardan **junto con los datos de la cuenta, en una sola acción**: `PUT /api/usuarios/{idUsuario}` (`EditarUsuarioCommand`, con
`EditarUsuarioRequest.Roles`, el conjunto final; `null` los deja como están). El command, serializable, comprueba todas las reglas
antes de escribir (`PerfilesCuenta.PrepararAsync`) y, si alguna rechaza, no guarda nada. Si cambia algún rol renueva el sello de
seguridad y cierra las sesiones de la cuenta (ver "Revocación de sesiones" en [autenticacion.md](autenticacion.md)); sin cambios no
toca nada. Vale también para la cuenta propia.
- Quien opera no puede retirarse el rol Administrador (`RolAdministradorPropio`; el switch sale desactivado), así que siempre
  queda un administrador. Un rol desconocido rechaza todo el conjunto (`RolDesconocido`).
- **Añadir un rol:** un valor en `Rol` (su nombre es el del rol de Identity) y la clave `Rol<Nombre>` en `Textos.resx`,
  `Textos.ca.resx` y `Textos.Designer.cs` (`RecursoTextosTests` falla si falta). Nada más: el seed (`OpenIddctWorker`),
  `RolesConocidos`, `RolesDisponibles` y la política salen de `RolesPlataforma.Todos` y del enum. `Rol.Administrador` es
  obligatorio. Quitar un valor del enum no borra el rol de la BD: deja de ofrecerse y se retira al guardar los roles de una
  cuenta que lo tenga.
- Si un rol no puede retirarse mientras la cuenta tenga datos de otro agregado, se comprueba en `PerfilesCuenta.PrepararAsync`
  con una lectura directa del repositorio de ese agregado (sin evento: no se modifica el otro agregado).

## Configuración e integraciones

**`appsettings.json`** (sin valores sensibles; esos, en "Configuración sensible" de `AGENTS.md`):

| Sección | Para qué |
|---|---|
| `Server` | `BaseURL`, `Issuer`, `InternalURL`, `InternalAllowUntrustedCertificate`, `ForwardedHeaders` (ver "Direcciones del servidor" en `AGENTS.md`) y `ClientBaseURL` (ver [autenticacion.md](autenticacion.md)) |
| `EmailProvider:Provider` | `None`, `Microsoft` (Graph) o `SMTP` |
| `Autenticacion` | Ver [autenticacion.md](autenticacion.md) |
| `Microsoft:Authentication` | Login externo con Microsoft (`TenantID`, `ClientId`, `ClientSecret`, `RedirectURL`). Sin `ClientId` no se registra; al activarlo, informar `RedirectURL` (`https://<host>/callback/login/microsoft`) |
| `Google:Authentication` | Login externo con Google (`ClientId`, `ClientSecret`, `RedirectURL`); no está en `appsettings.json` |
| `Microsoft:MailSender` | Aplicación de Entra ID que envía el correo por Graph (`Instance`, `TenantID`, `ClientId`, `ClientSecret`, `EmailFrom`); al activarlo, informar `Instance` (`https://login.microsoftonline.com/{0}`) y `EmailFrom` |
| `Smtp` | Servidor SMTP (ver abajo); `Usuario` y `Password` sensibles; `Host` y `EmailFrom` son configuración de secretos (ver [AGENTS.md](../../AGENTS.md)) |
| `LogPerformance` | `Success`/`Errors` → `Enabled` y `SaveContent` |
| `SignalR:Enabled` | Registra SignalR y el hub `/IrregularVerbsHub` |
| `LogsCliente:PeticionesPorMinuto` | Límite de `/api/logs-cliente` (ver [frontend.md](frontend.md)) |
| `Version` | Versiones admitidas del cliente WebAssembly (ver [api-cliente.md](api-cliente.md)) |

**Correo.** `IEmailClient` (en `IrregularVerbs.Application/Interfaces`, implementado en `IrregularVerbs.Infrastructure/Mail`)
depende de `EmailProvider:Provider`; con `None` no se envía nada:
- `Microsoft`: Microsoft Graph (`MsGraphEmailSender`) con `client_credentials` de la aplicación de `Microsoft:MailSender`.
- `SMTP`: `SmtpEmailSender` (MailKit), sección `Smtp` (`SmtpSettings`): `Host`, `Port`, `Seguridad` (`StartTls`,
  `SslOnConnect`, `StartTlsWhenAvailable`, `Auto` o `None`, este último solo para pruebas locales), `RequiereAutenticacion`,
  `EmailFrom`, `NombreFrom` y `TimeoutSegundos`. `Host` y `EmailFrom` van en `.env` (`Smtp__Host`, `Smtp__EmailFrom`) o en User Secrets, y `NombreFrom` es opcional. `Usuario` y `Password` van en User Secrets o `.env` (`Smtp__Usuario`,
  `Smtp__Password`) y no se piden con `RequiereAutenticacion = false`. `ComprobarConfiguracionObligatoria` impide arrancar si
  falta algo.

Ambos proveedores reales registran el mismo `IEmailSender<Usuario>` (`IdentityEmailSender`) y `ICorreoCredenciales`. Un proveedor
nuevo implementa `IEmailClient` y se registra en la misma rama de `Program.cs`.

## Rama de referencia con los agregados de demostración

La base de código traía dos agregados de demostración, `Cliente` y `Tarea` (CRUD de ejemplo con dos agregados relacionados),
ya eliminados de `main`. Se conservan en la rama
[`Estructura-código-inicial---Carga-brownfield`](https://github.com/enricmiralles/AI4Devs-finalproject/tree/Estructura-c%C3%B3digo-inicial---Carga-brownfield),
que MUST NOT borrarse ni reescribirse: la documentación remite a ella. Se consulta sin cambiar de rama con
`git show "Estructura-código-inicial---Carga-brownfield:<ruta>"` o con un `git worktree add`.

Qué contiene (rutas de esa rama):
- **Dominio y aplicación:** `Domain/Clientes` y `Domain/Tareas`, y `Application/Clientes` y `Application/Tareas` (commands, queries,
  repositorios y mapeo a DTO). Los commands de clientes exigen `Rol.Administrador`; los de tareas y las queries, `[RequiereUsuario]`.
- **Eventos entre agregados:** `ClienteEliminadoEvent` (paso 1: `ClienteEliminadoEventHandler` rechaza borrar un cliente con
  tareas con `ClienteConTareas`) y `TareaCreadaEvent` (paso 2: `TareaCreadaEventHandler` activa el cliente potencial de la tarea).
- **Sincronización de la caché** (ver [frontend.md](frontend.md) y ADR-T-0003): `ClienteCambiadoEvent` y su handler, que encola el
  aviso como acción post-commit; `IClientesService` vacía su caché al recibirlo.
- **DTO y formularios** (ver [api-cliente.md](api-cliente.md)): `GuardarClienteRequest` y `GuardarTareaRequest` con DataAnnotations
  y recursos, como entrada de `POST`/`PUT` y modelo de los formularios en `ModalBootstrap` (en esa rama; el equivalente de `Modal`).
- **API y cliente:** `ClientesController` y `TareasController` (`GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}`); páginas
  `/clientes` y `/tareas` (`[StreamRendering]`), servicios `IClientesService` (ejemplo de dato maestro con caché) e `ITareasService`.
- **Tests:** unit de Domain y Application, de integración y el E2E `SincronizacionCacheTests`.

En `main` se conserva la infraestructura genérica que usaban (eventos de dominio, `IServicioConCache`, sincronización de la caché
por SignalR).
